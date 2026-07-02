// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class CalculateMepNetworkHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            string systemName = parameters["system_name"]?.ToString() ?? throw new ArgumentException("system_name requis.");

            var system = new FilteredElementCollector(doc)
                .OfClass(typeof(MEPSystem))
                .Cast<MEPSystem>()
                .FirstOrDefault(s => s.Name.Equals(systemName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"MEPSystem '{systemName}' introuvable.");

            int elementCount = system.Elements?.Size ?? 0;

            double totalLengthM = 0.0;
            if (system.Elements != null)
            {
                foreach (Element el in system.Elements)
                {
                    if (el is MEPCurve curve)
                    {
                        var locCurve = curve.Location as LocationCurve;
                        if (locCurve != null)
                            totalLengthM += locCurve.Curve.Length * 0.3048;
                    }
                }
            }

            return Task.FromResult<object>(new
            {
                system_name = system.Name,
                system_type = system.GetType().Name,
                element_count = elementCount,
                total_length_m = Math.Round(totalLengthM, 3)
            });
        }
    }
}
