// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetLoGeoRef10Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var address = doc.ProjectInformation.Address;
            return Task.FromResult<object>(new
            {
                address = address,
                conformant = !string.IsNullOrEmpty(address)
            });
        }
    }
}
