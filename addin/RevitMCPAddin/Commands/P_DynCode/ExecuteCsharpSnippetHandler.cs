// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.P_DynCode
{
    public class ExecuteCsharpSnippetHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var code = parameters["code_snippet"]?.ToString() ?? throw new ArgumentException("code_snippet requis.");

            try
            {
                // Exécution via Microsoft.CodeAnalysis.CSharp.Scripting (Roslyn)
                // Le snippet a accès à la variable 'doc' de type Document
                var scriptOptions = Microsoft.CodeAnalysis.Scripting.ScriptOptions.Default
                    .AddReferences(typeof(Document).Assembly)
                    .AddReferences(typeof(object).Assembly)
                    .AddImports("Autodesk.Revit.DB", "System", "System.Linq", "System.Collections.Generic");

                var globals = new ScriptGlobals { doc = doc };
                var result = await Microsoft.CodeAnalysis.CSharp.Scripting.CSharpScript
                    .EvaluateAsync(code, scriptOptions, globals);

                return new { status = "ok", result = result?.ToString() ?? "null" };
            }
            catch (Exception ex)
            {
                return new { status = "error", error = ex.Message };
            }
        }
    }

    public class ScriptGlobals
    {
        public Document doc;
    }
}
