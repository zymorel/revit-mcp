// Auteur : Morel Zeulieu
using Autodesk.Revit.UI;
using System;
using System.Threading;

namespace RevitMCPAddin
{
    public class App : IExternalApplication
    {
        private WebSocketServer _wsServer;
        private ExternalEventBridge _eventBridge;

        public Result OnStartup(UIControlledApplication app)
        {
            try
            {
                RevitLogger.Log("RevitMCPAddin starting...");
                RevitLogger.Log("RevitMCPAddin — Auteur : Morel Zeulieu");

                _eventBridge = new ExternalEventBridge();
                var dispatcher = new CommandDispatcher();
                _wsServer = new WebSocketServer(dispatcher, _eventBridge);

                // Démarrage du serveur WebSocket dans un thread background
                var thread = new Thread(() => _wsServer.Start())
                {
                    IsBackground = true,
                    Name = "RevitMCP-WebSocket"
                };
                thread.Start();

                RevitLogger.Log("RevitMCPAddin started. WebSocket listening on ws://localhost:8765");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                RevitLogger.Log($"OnStartup error: {ex}");
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            try
            {
                _wsServer?.Stop();
                RevitLogger.Log("RevitMCPAddin stopped.");
            }
            catch (Exception ex)
            {
                RevitLogger.Log($"OnShutdown error: {ex.Message}");
            }
            return Result.Succeeded;
        }
    }
}
