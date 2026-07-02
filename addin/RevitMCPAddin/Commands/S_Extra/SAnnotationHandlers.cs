// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.S_Extra
{
    internal static class SGraphics
    {
        public static ElementId SolidFillId(Document doc)
        {
            var fp = new FilteredElementCollector(doc).OfClass(typeof(FillPatternElement))
                .Cast<FillPatternElement>().FirstOrDefault(f => f.GetFillPattern()?.IsSolidFill == true);
            return fp?.Id ?? ElementId.InvalidElementId;
        }

        public static View ResolveView(Document doc, JObject p)
        {
            var vid = p["view_id"]?.Value<long>();
            View v = vid.HasValue ? doc.GetElement(new ElementId(vid.Value)) as View : doc.ActiveView;
            if (v == null) throw new Exception("Vue introuvable.");
            if (v.ViewType == ViewType.Schedule || v is ViewSheet)
                throw new Exception("La vue active n'accepte pas les remplacements graphiques (nomenclature/feuille).");
            return v;
        }

        public static List<ElementId> Ids(JObject p)
        {
            var arr = p["element_ids"] as JArray ?? throw new ArgumentException("element_ids (liste) requis.");
            return arr.Select(t => new ElementId(t.Value<long>())).ToList();
        }
    }

    // ---------------------------------------------------------------------
    public class CreateTextNoteHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var text = p["text"]?.ToString() ?? throw new ArgumentException("text requis.");
            double x = (p["x"]?.Value<double>() ?? 0) / 0.3048;
            double y = (p["y"]?.Value<double>() ?? 0) / 0.3048;
            double z = (p["z"]?.Value<double>() ?? 0) / 0.3048;
            var view = SGraphics.ResolveView(doc, p);

            var typeId = doc.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
            if (typeId == ElementId.InvalidElementId)
                typeId = new FilteredElementCollector(doc).OfClass(typeof(TextNoteType)).FirstElementId();

            long noteId;
            using (var tx = new Transaction(doc, "MCP: Create Text Note"))
            {
                tx.Start();
                var note = TextNote.Create(doc, view.Id, new XYZ(x, y, z), text, typeId);
                noteId = note.Id.Value;
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", text_note_id = noteId, view = view.Name });
        }
    }

    // ---------------------------------------------------------------------
    public class ColorElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var ids = SGraphics.Ids(p);
            byte r = (byte)(p["r"]?.Value<int>() ?? 255);
            byte g = (byte)(p["g"]?.Value<int>() ?? 0);
            byte b = (byte)(p["b"]?.Value<int>() ?? 0);
            var view = SGraphics.ResolveView(doc, p);

            var color = new Color(r, g, b);
            var solid = SGraphics.SolidFillId(doc);
            int n = 0;
            using (var tx = new Transaction(doc, "MCP: Color Elements"))
            {
                tx.Start();
                var ogs = new OverrideGraphicSettings();
                if (solid != ElementId.InvalidElementId)
                {
                    ogs.SetSurfaceForegroundPatternVisible(true);
                    ogs.SetSurfaceForegroundPatternId(solid);
                    ogs.SetSurfaceForegroundPatternColor(color);
                    ogs.SetCutForegroundPatternVisible(true);
                    ogs.SetCutForegroundPatternId(solid);
                    ogs.SetCutForegroundPatternColor(color);
                }
                ogs.SetProjectionLineColor(color);
                foreach (var id in ids)
                {
                    try { view.SetElementOverrides(id, ogs); n++; } catch { }
                }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", colored = n, rgb = new[] { (int)r, (int)g, (int)b }, view = view.Name });
        }
    }

    // ---------------------------------------------------------------------
    public class OverrideGraphicsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var ids = SGraphics.Ids(p);
            var view = SGraphics.ResolveView(doc, p);
            int? transparency = p["transparency"]?.Value<int>();
            bool? halftone = p["halftone"]?.Value<bool>();
            bool reset = p["reset"]?.Value<bool>() ?? false;

            int n = 0;
            using (var tx = new Transaction(doc, "MCP: Override Graphics"))
            {
                tx.Start();
                var ogs = new OverrideGraphicSettings();
                if (!reset)
                {
                    if (p["r"] != null && p["g"] != null && p["b"] != null)
                    {
                        var color = new Color((byte)p["r"].Value<int>(), (byte)p["g"].Value<int>(), (byte)p["b"].Value<int>());
                        ogs.SetProjectionLineColor(color);
                        var solid = SGraphics.SolidFillId(doc);
                        if (solid != ElementId.InvalidElementId)
                        {
                            ogs.SetSurfaceForegroundPatternVisible(true);
                            ogs.SetSurfaceForegroundPatternId(solid);
                            ogs.SetSurfaceForegroundPatternColor(color);
                        }
                    }
                    if (transparency.HasValue) ogs.SetSurfaceTransparency(Math.Max(0, Math.Min(100, transparency.Value)));
                    if (halftone.HasValue) ogs.SetHalftone(halftone.Value);
                }
                foreach (var id in ids)
                {
                    try { view.SetElementOverrides(id, ogs); n++; } catch { }
                }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", overridden = n, reset, view = view.Name });
        }
    }
}
