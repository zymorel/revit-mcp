// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.H_Structure
{
    public class GetAnalyticalModelHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int elementId = parameters["element_id"]?.Value<int>() ?? throw new ArgumentException("element_id requis.");

            var el = doc.GetElement(new ElementId(elementId))
                ?? throw new Exception($"Élément id={elementId} introuvable.");

            // Revit 2023+ uses GetAnalyticalElement
            AnalyticalElement analyticalEl = null;
            try
            {
                var analyticalModel = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(doc);
                var analyticalId = analyticalModel?.GetAssociatedElementId(el.Id);
                if (analyticalId != null && analyticalId != ElementId.InvalidElementId)
                    analyticalEl = doc.GetElement(analyticalId) as AnalyticalElement;
            }
            catch
            {
                // Analytical model may not be available
            }

            if (analyticalEl == null)
            {
                return Task.FromResult<object>(new
                {
                    element_id = elementId,
                    has_analytical_model = false,
                    note = "Pas de modèle analytique associé ou non disponible."
                });
            }

            var curves = new List<object>();
            try
            {
                var options = new Options { DetailLevel = ViewDetailLevel.Fine };
                var geomElem = analyticalEl.get_Geometry(options);
                if (geomElem != null)
                {
                    foreach (GeometryObject obj in geomElem)
                    {
                        if (obj is Curve c)
                        {
                            curves.Add(new
                            {
                                length_m  = c.Length * 0.3048,
                                start_x_m = c.GetEndPoint(0).X * 0.3048,
                                start_y_m = c.GetEndPoint(0).Y * 0.3048,
                                start_z_m = c.GetEndPoint(0).Z * 0.3048,
                                end_x_m   = c.GetEndPoint(1).X * 0.3048,
                                end_y_m   = c.GetEndPoint(1).Y * 0.3048,
                                end_z_m   = c.GetEndPoint(1).Z * 0.3048
                            });
                        }
                    }
                }
            }
            catch { }

            return Task.FromResult<object>(new
            {
                element_id = elementId,
                analytical_element_id = analyticalEl.Id.Value,
                has_analytical_model = true,
                curves
            });
        }
    }
}
