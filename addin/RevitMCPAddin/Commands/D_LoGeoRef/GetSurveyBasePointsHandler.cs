// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetSurveyBasePointsHandler : ICommandHandler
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

            object MakePointData(BasePoint bp)
            {
                if (bp == null) return null;
                var pos = bp.Position;
                return new
                {
                    id = bp.Id.Value,
                    x_m = pos.X * 0.3048,
                    y_m = pos.Y * 0.3048,
                    z_m = pos.Z * 0.3048,
                    is_shared = bp.IsShared
                };
            }

            return Task.FromResult<object>(new
            {
                survey_point = MakePointData(surveyPoint),
                base_point = MakePointData(basePoint)
            });
        }
    }
}
