// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RevitMCPAddin
{
    /// <summary>
    /// Pont thread-safe entre le WebSocket et la Revit API.
    /// Toute action sur le modèle passe par ExternalEvent (thread principal Revit).
    /// </summary>
    public class ExternalEventBridge : IExternalEventHandler
    {
        private readonly ExternalEvent _externalEvent;
        private UIApplication _uiApp;

        private ICommandHandler _pendingHandler;
        private JObject _pendingParams;
        private TaskCompletionSource<object> _tcs;

        public ExternalEventBridge()
        {
            _externalEvent = ExternalEvent.Create(this);
        }

        public void SetUiApp(UIApplication uiApp) => _uiApp = uiApp;

        public Task<object> ExecuteOnRevitThread(ICommandHandler handler, JObject parameters)
        {
            _pendingHandler = handler;
            _pendingParams = parameters ?? new JObject();
            _tcs = new TaskCompletionSource<object>();
            _externalEvent.Raise();
            return _tcs.Task;
        }

        public void Execute(UIApplication app)
        {
            _uiApp = app;
            var doc = app.ActiveUIDocument?.Document;

            try
            {
                var result = _pendingHandler.ExecuteAsync(_pendingParams, doc)
                    .GetAwaiter().GetResult();
                _tcs.SetResult(result);
            }
            catch (Exception ex)
            {
                _tcs.SetException(ex);
            }
        }

        public string GetName() => "RevitMCPBridge";
    }
}
