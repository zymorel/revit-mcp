// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportIfcHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var outputPath  = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");
            var ifcVersion  = parameters["ifc_version"]?.ToString() ?? "IFC4";
            var exportQto   = parameters["export_base_quantities"]?.Value<bool>() ?? true;
            var georef      = parameters["georeference"]?.Value<bool>() ?? true;
            // Défaut "internal" = géométrie près de l'origine + décalage dans IfcMapConversion
            // (format géoréf standard attendu par QGIS/FME/viewers ; évite les coords géantes).
            var coordBase   = (parameters["coordinate_base"]?.ToString() ?? "internal").ToLowerInvariant();
            var revitPsets  = parameters["export_revit_psets"]?.Value<bool>() ?? true;
            var commonPsets = parameters["export_common_psets"]?.Value<bool>() ?? true;
            var epsg        = parameters["epsg_code"]?.ToString();   // ex "EPSG:2154"
            var crsName     = parameters["crs_name"]?.ToString();    // ex "RGF93 / Lambert-93"
            var crsDatum    = parameters["crs_datum"]?.ToString();   // ex "RGF93"
            var crsDesc     = parameters["crs_desc"]?.ToString();

            var dir = Path.GetDirectoryName(outputPath);
            // Revit ajoute l'extension .ifc : on transmet le nom sans extension.
            var filename = Path.GetFileNameWithoutExtension(outputPath);
            Directory.CreateDirectory(dir);

            var opts = new IFCExportOptions
            {
                FileVersion            = ifcVersion == "IFC2x3" ? IFCVersion.IFC2x3CV2 : IFCVersion.IFC4,
                ExportBaseQuantities   = exportQto,
                WallAndColumnSplitting = false,
            };

            // Jeux de propriétés + portée
            opts.AddOption("ExportInternalRevitPropertySets", revitPsets ? "true" : "false");
            opts.AddOption("ExportIFCCommonPropertySets",     commonPsets ? "true" : "false");
            opts.AddOption("VisibleElementsOfCurrentView",    "false");  // tout le modèle
            opts.AddOption("StoreIFCGUID",                    "true");

            // Géoréférencement
            if (georef)
            {
                // SitePlacement : 0=Coordonnées partagées, 1=Point topo, 2=Point de base projet, 3=Origine interne
                string sp = coordBase == "survey"   ? "1"
                          : coordBase == "project"  ? "2"
                          : coordBase == "internal" ? "3"
                          : "0";
                opts.AddOption("SitePlacement", sp);

                // CRS projeté explicite (EPSG) → IfcProjectedCRS + IfcMapConversion
                if (!string.IsNullOrWhiteSpace(epsg))
                {
                    var name = string.IsNullOrWhiteSpace(crsName) ? epsg : crsName;
                    opts.AddOption("GeoRefCRSName", name);
                    opts.AddOption("GeoRefCRSDesc", string.IsNullOrWhiteSpace(crsDesc) ? name : crsDesc);
                    opts.AddOption("GeoRefEPSGCode", epsg);
                    if (!string.IsNullOrWhiteSpace(crsDatum)) opts.AddOption("GeoRefGeodeticDatum", crsDatum);
                    opts.AddOption("GeoRefMapUnit", "METRE");
                }
            }

            using var tx = new Transaction(doc, "MCP: Export IFC");
            tx.Start();
            doc.Export(dir, filename, opts);
            tx.Commit();

            return Task.FromResult<object>(new
            {
                status          = "ok",
                output_path     = Path.Combine(dir, filename + ".ifc"),
                ifc_version     = ifcVersion,
                georeferenced   = georef,
                coordinate_base = georef ? coordBase : "n/a",
                crs             = string.IsNullOrWhiteSpace(epsg) ? "(non déclaré)" : epsg
            });
        }
    }
}
