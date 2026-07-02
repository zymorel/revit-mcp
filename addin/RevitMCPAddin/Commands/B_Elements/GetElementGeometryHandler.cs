// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class GetElementGeometryHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>()
                ?? throw new ArgumentException("element_id requis.");
            var detailStr = parameters["detail_level"]?.ToString() ?? "Medium";
            var detail = Enum.TryParse<ViewDetailLevel>(detailStr, out var dl) ? dl : ViewDetailLevel.Medium;

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");

            var opts = new Options { DetailLevel = detail, ComputeReferences = false };
            var geom = el.get_Geometry(opts);

            double volume = 0, area = 0;
            var vertices = new List<object>();

            if (geom != null)
            {
                foreach (GeometryObject obj in geom)
                {
                    if (obj is Solid solid && solid.Volume > 0)
                    {
                        volume += solid.Volume * Math.Pow(0.3048, 3);
                        area   += solid.SurfaceArea * Math.Pow(0.3048, 2);

                        foreach (Face face in solid.Faces)
                        {
                            var mesh = face.Triangulate();
                            foreach (var pt in mesh.Vertices)
                                vertices.Add(new { x = pt.X * 0.3048, y = pt.Y * 0.3048, z = pt.Z * 0.3048 });
                        }
                    }
                }
            }

            var bbox = el.get_BoundingBox(null);
            return Task.FromResult<object>(new
            {
                element_id = idVal,
                volume_m3  = Math.Round(volume, 6),
                area_m2    = Math.Round(area, 6),
                bounding_box = bbox != null ? new
                {
                    min = new { x = bbox.Min.X * 0.3048, y = bbox.Min.Y * 0.3048, z = bbox.Min.Z * 0.3048 },
                    max = new { x = bbox.Max.X * 0.3048, y = bbox.Max.Y * 0.3048, z = bbox.Max.Z * 0.3048 },
                } : null,
                vertex_count = vertices.Count,
                vertices     = vertices.Count <= 500 ? vertices : vertices.Take(500).ToList()
            });
        }
    }
}
