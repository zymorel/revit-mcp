// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.L_Clash
{
    public class RunInterferenceCheckAllDisciplinesHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var handler = new RunInterferenceCheckHandler();

            var archStruct = await handler.ExecuteAsync(JObject.FromObject(new
            {
                set_a = new[] { "Walls", "Floors" },
                set_b = new[] { "Structural Columns", "Beams" }
            }), doc);

            var archMep = await handler.ExecuteAsync(JObject.FromObject(new
            {
                set_a = new[] { "Walls", "Floors", "Roofs" },
                set_b = new[] { "Ducts", "Pipes", "Cable Trays", "Conduits" }
            }), doc);

            var structMep = await handler.ExecuteAsync(JObject.FromObject(new
            {
                set_a = new[] { "Structural Columns", "Beams" },
                set_b = new[] { "Ducts", "Pipes", "Cable Trays" }
            }), doc);

            return new { arch_struct = archStruct, arch_mep = archMep, struct_mep = structMep };
        }
    }
}
