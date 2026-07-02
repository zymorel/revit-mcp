// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class GetMepConnectorsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int elementId = parameters["element_id"]?.Value<int>() ?? throw new ArgumentException("element_id requis.");

            var el = doc.GetElement(new ElementId(elementId))
                ?? throw new Exception($"Élément id={elementId} introuvable.");

            ConnectorManager connMgr = null;
            if (el is MEPCurve mepCurve)
                connMgr = mepCurve.ConnectorManager;
            else if (el is FamilyInstance fi)
                connMgr = fi.MEPModel?.ConnectorManager;

            if (connMgr == null)
                return Task.FromResult<object>(new { error = "Cet élément n'a pas de ConnectorManager." });

            var disconnected = new List<object>();
            foreach (Connector conn in connMgr.Connectors)
            {
                if (!conn.IsConnected)
                {
                    disconnected.Add(new
                    {
                        connector_id = conn.Id,
                        origin_x = conn.Origin.X * 0.3048,
                        origin_y = conn.Origin.Y * 0.3048,
                        origin_z = conn.Origin.Z * 0.3048,
                        direction = conn.CoordinateSystem?.BasisZ != null
                            ? new { x = conn.CoordinateSystem.BasisZ.X, y = conn.CoordinateSystem.BasisZ.Y, z = conn.CoordinateSystem.BasisZ.Z }
                            : null
                    });
                }
            }

            return Task.FromResult<object>(new
            {
                element_id = elementId,
                disconnected_connectors_count = disconnected.Count,
                disconnected_connectors = disconnected
            });
        }
    }
}
