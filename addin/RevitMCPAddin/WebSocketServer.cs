// Auteur : Morel Zeulieu
using Newtonsoft.Json;
using RevitMCPAddin.Models;
using System;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Autodesk.Revit.UI;

namespace RevitMCPAddin
{
    public class WebSocketServer
    {
        private readonly CommandDispatcher _dispatcher;
        private readonly ExternalEventBridge _eventBridge;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private HttpListener _listener;

        public WebSocketServer(CommandDispatcher dispatcher, ExternalEventBridge eventBridge)
        {
            _dispatcher = dispatcher;
            _eventBridge = eventBridge;
        }

        public void Start()
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add("http://localhost:8765/");
            _listener.Start();

            Task.Run(() => AcceptLoop(_cts.Token), _cts.Token);
        }

        public void Stop()
        {
            _cts.Cancel();
            _listener?.Stop();
        }

        private async Task AcceptLoop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var ctx = await _listener.GetContextAsync();
                    if (ctx.Request.IsWebSocketRequest)
                        _ = HandleClient(ctx, ct);
                    else
                    {
                        ctx.Response.StatusCode = 426;
                        ctx.Response.Close();
                    }
                }
                catch (Exception) when (ct.IsCancellationRequested) { break; }
                catch (Exception ex)
                {
                    RevitLogger.Log($"[WS] AcceptLoop error: {ex.Message}");
                }
            }
        }

        private async Task HandleClient(HttpListenerContext ctx, CancellationToken ct)
        {
            var wsCtx = await ctx.AcceptWebSocketAsync(null);
            var ws = wsCtx.WebSocket;
            var buffer = new byte[1024 * 256];

            try
            {
                while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
                {
                    var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", ct);
                        break;
                    }

                    var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    var response = await ProcessMessage(json);
                    var responseBytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(response));
                    await ws.SendAsync(new ArraySegment<byte>(responseBytes),
                        WebSocketMessageType.Text, true, ct);
                }
            }
            catch (Exception ex)
            {
                RevitLogger.Log($"[WS] Client error: {ex.Message}");
            }
        }

        private async Task<McpResponse> ProcessMessage(string json)
        {
            McpRequest request;
            try
            {
                request = JsonConvert.DeserializeObject<McpRequest>(json);
                if (request == null || string.IsNullOrEmpty(request.Command))
                    return McpResponse.Error("?", "Invalid request: missing command");
            }
            catch (Exception ex)
            {
                return McpResponse.Error("?", $"JSON parse error: {ex.Message}");
            }

            if (!_dispatcher.TryGetHandler(request.Command, out var handler))
                return McpResponse.Error(request.Id, $"Unknown command: {request.Command}");

            try
            {
                var result = await _eventBridge.ExecuteOnRevitThread(
                    handler, request.Params);
                return McpResponse.Ok(request.Id, result);
            }
            catch (Exception ex)
            {
                return McpResponse.Error(request.Id, ex.Message);
            }
        }
    }
}
