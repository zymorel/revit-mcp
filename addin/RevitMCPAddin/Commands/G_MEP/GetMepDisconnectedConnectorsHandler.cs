// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class GetMepDisconnectedConnectorsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var mepCategories = new[]
            {
                BuiltInCategory.OST_DuctCurves,
                BuiltInCategory.OST_PipeCurves,
                BuiltInCategory.OST_CableTray,
                BuiltInCategory.OST_Conduit,
                BuiltInCategory.OST_MechanicalEquipment,
                BuiltInCategory.OST_PlumbingFixtures,
                BuiltInCategory.OST_ElectricalEquipment
            };

            var disconnected = new List<object>();

            foreach (var bic in mepCategories)
            {
                var elements = new FilteredElementCollector(doc)
                    .OfCategory(bic)
                    .WhereElementIsNotElementType()
                    .ToElements();

                foreach (var el in elements)
                {
                    ConnectorManager connMgr = null;
                    if (el is MEPCurve mepCurve)
                        connMgr = mepCurve.ConnectorManager;
                    else if (el is FamilyInstance fi)
                        connMgr = fi.MEPModel?.ConnectorManager;

                    if (connMgr == null) continue;

                    foreach (Connector conn in connMgr.Connectors)
                    {
                        if (!conn.IsConnected)
                        {
                            disconnected.Add(new
                            {
                                element_id = el.Id.Value,
                                element_name = el.Name,
                                category = el.Category?.Name ?? string.Empty,
                                connector_id = conn.Id,
                                origin_x_m = conn.Origin.X * 0.3048,
                                origin_y_m = conn.Origin.Y * 0.3048,
                                origin_z_m = conn.Origin.Z * 0.3048
                            });
                        }
                    }
                }
            }

            return Task.FromResult<object>(new
            {
                disconnected_count = disconnected.Count,
                disconnected_connectors = disconnected
            });
        }
    }
}
