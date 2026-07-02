// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetLoGeoRef50Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var basePoints = new FilteredElementCollector(doc)
                .OfClass(typeof(BasePoint))
                .Cast<BasePoint>()
                .ToList();

            var surveyPoint = basePoints.FirstOrDefault(bp => bp.IsShared);
            var basePoint = basePoints.FirstOrDefault(bp => !bp.IsShared);

            object surveyData = null;
            object baseData = null;

            if (surveyPoint != null)
            {
                var spPos = surveyPoint.Position;
                surveyData = new
                {
                    id = surveyPoint.Id.Value,
                    x_m = spPos.X * 0.3048,
                    y_m = spPos.Y * 0.3048,
                    z_m = spPos.Z * 0.3048
                };
            }

            if (basePoint != null)
            {
                var bpPos = basePoint.Position;
                baseData = new
                {
                    id = basePoint.Id.Value,
                    x_m = bpPos.X * 0.3048,
                    y_m = bpPos.Y * 0.3048,
                    z_m = bpPos.Z * 0.3048
                };
            }

            return Task.FromResult<object>(new
            {
                survey_point = surveyData,
                base_point = baseData
            });
        }
    }
}
