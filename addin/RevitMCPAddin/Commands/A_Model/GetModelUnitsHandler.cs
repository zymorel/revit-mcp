// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class GetModelUnitsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var units = doc.GetUnits();
            var lengthFmt = units.GetFormatOptions(SpecTypeId.Length);
            var areaFmt   = units.GetFormatOptions(SpecTypeId.Area);
            var angleFmt  = units.GetFormatOptions(SpecTypeId.Angle);

            return Task.FromResult<object>(new
            {
                length = lengthFmt.GetUnitTypeId().TypeId,
                area   = areaFmt.GetUnitTypeId().TypeId,
                angle  = angleFmt.GetUnitTypeId().TypeId,
            });
        }
    }
}
