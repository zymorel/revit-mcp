// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetLoGeoRef40Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            return Task.FromResult<object>(new
            {
                epsg_code = "Non défini natif",
                note = "Lire depuis paramètre partagé EPSG_CODE si défini"
            });
        }
    }
}
