// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.S_Extra
{
    // ---------------------------------------------------------------------
    public class CreateArrayHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var id = p["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            int count = p["count"]?.Value<int>() ?? throw new ArgumentException("count requis.");
            if (count < 2) throw new ArgumentException("count doit être >= 2.");
            double dx = (p["dx"]?.Value<double>() ?? 0) / 0.3048;
            double dy = (p["dy"]?.Value<double>() ?? 0) / 0.3048;
            double dz = (p["dz"]?.Value<double>() ?? 0) / 0.3048;

            var src = doc.GetElement(new ElementId(id)) ?? throw new Exception($"Élément {id} introuvable.");
            var newIds = new List<long>();
            using (var tx = new Transaction(doc, "MCP: Create Array"))
            {
                tx.Start();
                var fho = tx.GetFailureHandlingOptions(); fho.SetForcedModalHandling(false); tx.SetFailureHandlingOptions(fho);
                for (int k = 1; k < count; k++)
                {
                    var v = new XYZ(dx * k, dy * k, dz * k);
                    var copies = ElementTransformUtils.CopyElement(doc, src.Id, v);
                    newIds.AddRange(copies.Select(c => c.Value));
                }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", source = id, created = newIds.Count, new_ids = newIds });
        }
    }

    // ---------------------------------------------------------------------
    public class ChangeElementTypeHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var ids = (p["element_ids"] as JArray)?.Select(t => new ElementId(t.Value<long>())).ToList()
                      ?? throw new ArgumentException("element_ids (liste) requis.");

            ElementId typeId;
            var tIdVal = p["type_id"]?.Value<long>();
            if (tIdVal.HasValue) typeId = new ElementId(tIdVal.Value);
            else
            {
                var tname = p["type_name"]?.ToString() ?? throw new ArgumentException("type_id ou type_name requis.");
                var et = new FilteredElementCollector(doc).OfClass(typeof(ElementType)).Cast<ElementType>()
                    .FirstOrDefault(x => string.Equals(x.Name, tname, StringComparison.OrdinalIgnoreCase));
                typeId = et?.Id ?? throw new Exception($"Type '{tname}' introuvable.");
            }

            int n = 0;
            using (var tx = new Transaction(doc, "MCP: Change Element Type"))
            {
                tx.Start();
                var fho = tx.GetFailureHandlingOptions(); fho.SetForcedModalHandling(false); tx.SetFailureHandlingOptions(fho);
                foreach (var id in ids)
                {
                    try { doc.GetElement(id)?.ChangeTypeId(typeId); n++; } catch { }
                }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", changed = n, type_id = typeId.Value });
        }
    }

    // ---------------------------------------------------------------------
    public class MatchElementPropertiesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var sid = p["source_id"]?.Value<long>() ?? throw new ArgumentException("source_id requis.");
            var targets = (p["target_ids"] as JArray)?.Select(t => new ElementId(t.Value<long>())).ToList()
                          ?? throw new ArgumentException("target_ids (liste) requis.");
            var src = doc.GetElement(new ElementId(sid)) ?? throw new Exception($"Source {sid} introuvable.");
            var srcType = src.GetTypeId();

            // paramètres d'instance inscriptibles de la source
            var srcParams = src.Parameters.Cast<Parameter>()
                .Where(pa => !pa.IsReadOnly && pa.Definition != null).ToList();

            int matched = 0, paramsCopied = 0;
            using (var tx = new Transaction(doc, "MCP: Match Properties"))
            {
                tx.Start();
                var fho = tx.GetFailureHandlingOptions(); fho.SetForcedModalHandling(false); tx.SetFailureHandlingOptions(fho);
                foreach (var tid in targets)
                {
                    var tgt = doc.GetElement(tid); if (tgt == null) continue;
                    try { if (srcType != ElementId.InvalidElementId) tgt.ChangeTypeId(srcType); } catch { }
                    foreach (var sp in srcParams)
                    {
                        var tp = tgt.get_Parameter(sp.Definition);
                        if (tp == null || tp.IsReadOnly || tp.StorageType != sp.StorageType) continue;
                        try
                        {
                            switch (sp.StorageType)
                            {
                                case StorageType.Double:    tp.Set(sp.AsDouble()); paramsCopied++; break;
                                case StorageType.Integer:   tp.Set(sp.AsInteger()); paramsCopied++; break;
                                case StorageType.String:    tp.Set(sp.AsString() ?? ""); paramsCopied++; break;
                                case StorageType.ElementId: tp.Set(sp.AsElementId()); paramsCopied++; break;
                            }
                        }
                        catch { }
                    }
                    matched++;
                }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", source = sid, matched, parameters_copied = paramsCopied });
        }
    }

    // ---------------------------------------------------------------------
    public class GetCompoundStructureHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var idv = p["type_id"]?.Value<long>() ?? throw new ArgumentException("type_id requis (type de mur/sol/toit).");
            var hoa = doc.GetElement(new ElementId(idv)) as HostObjAttributes
                      ?? throw new Exception("type_id n'est pas un type composé (mur/sol/toit/plafond).");
            var cs = hoa.GetCompoundStructure();
            if (cs == null) return Task.FromResult<object>(new { status = "ok", type = (hoa as ElementType)?.Name, layers = new object[0] });

            var layers = cs.GetLayers().Select((l, i) => new
            {
                index = i,
                function = l.Function.ToString(),
                material = (doc.GetElement(l.MaterialId) as Material)?.Name ?? "(aucun)",
                thickness_m = Math.Round(l.Width * 0.3048, 4)
            }).ToList();

            return Task.FromResult<object>(new
            {
                status = "ok",
                type = (hoa as ElementType)?.Name,
                total_thickness_m = Math.Round(cs.GetWidth() * 0.3048, 4),
                layer_count = layers.Count,
                layers
            });
        }
    }

    // ---------------------------------------------------------------------
    public class SectionBoxFromSelectionHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var ids = (p["element_ids"] as JArray)?.Select(t => new ElementId(t.Value<long>())).ToList()
                      ?? throw new ArgumentException("element_ids (liste) requis.");
            double pad = (p["padding_m"]?.Value<double>() ?? 0.5) / 0.3048;

            var view3d = doc.ActiveView as View3D
                         ?? new FilteredElementCollector(doc).OfClass(typeof(View3D)).Cast<View3D>()
                            .FirstOrDefault(v => !v.IsTemplate)
                         ?? throw new Exception("Aucune vue 3D disponible pour la boîte de coupe.");

            XYZ min = null, max = null;
            foreach (var id in ids)
            {
                var bb = doc.GetElement(id)?.get_BoundingBox(null);
                if (bb == null) continue;
                min = min == null ? bb.Min : new XYZ(Math.Min(min.X, bb.Min.X), Math.Min(min.Y, bb.Min.Y), Math.Min(min.Z, bb.Min.Z));
                max = max == null ? bb.Max : new XYZ(Math.Max(max.X, bb.Max.X), Math.Max(max.Y, bb.Max.Y), Math.Max(max.Z, bb.Max.Z));
            }
            if (min == null) throw new Exception("Aucune géométrie exploitable dans la sélection.");

            using (var tx = new Transaction(doc, "MCP: Section Box"))
            {
                tx.Start();
                var box = new BoundingBoxXYZ
                {
                    Min = new XYZ(min.X - pad, min.Y - pad, min.Z - pad),
                    Max = new XYZ(max.X + pad, max.Y + pad, max.Z + pad)
                };
                view3d.SetSectionBox(box);
                try { view3d.IsSectionBoxActive = true; } catch { }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", view = view3d.Name, elements = ids.Count });
        }
    }

    // ---------------------------------------------------------------------
    public class MeasureBetweenElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var id1 = p["element_id_1"]?.Value<long>() ?? throw new ArgumentException("element_id_1 requis.");
            var id2 = p["element_id_2"]?.Value<long>() ?? throw new ArgumentException("element_id_2 requis.");

            XYZ Pt(long id)
            {
                var e = doc.GetElement(new ElementId(id)) ?? throw new Exception($"Élément {id} introuvable.");
                if (e.Location is LocationPoint lp) return lp.Point;
                if (e.Location is LocationCurve lc) return lc.Curve.Evaluate(0.5, true);
                var bb = e.get_BoundingBox(null);
                if (bb != null) return (bb.Min + bb.Max) * 0.5;
                throw new Exception($"Élément {id} sans position exploitable.");
            }
            var a = Pt(id1); var b = Pt(id2);
            double d = a.DistanceTo(b) * 0.3048;
            return Task.FromResult<object>(new
            {
                status = "ok",
                distance_m = Math.Round(d, 4),
                dx_m = Math.Round((b.X - a.X) * 0.3048, 4),
                dy_m = Math.Round((b.Y - a.Y) * 0.3048, 4),
                dz_m = Math.Round((b.Z - a.Z) * 0.3048, 4)
            });
        }
    }
}
