// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.J_Families
{
    public class GetSystemFamiliesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var wallTypes  = new FilteredElementCollector(doc).OfClass(typeof(WallType)).Cast<WallType>()
                .Select(t => t.Name).ToList();
            var floorTypes = new FilteredElementCollector(doc).OfClass(typeof(FloorType)).Cast<FloorType>()
                .Select(t => t.Name).ToList();
            var roofTypes  = new FilteredElementCollector(doc).OfClass(typeof(RoofType)).Cast<RoofType>()
                .Select(t => t.Name).ToList();

            return Task.FromResult<object>(new
            {
                walls  = new { count = wallTypes.Count, types = wallTypes },
                floors = new { count = floorTypes.Count, types = floorTypes },
                roofs  = new { count = roofTypes.Count, types = roofTypes }
            });
        }
    }
}
