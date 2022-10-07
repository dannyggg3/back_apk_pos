using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace API_BE_HF.WebSockets
{
    public class WebSocketManagerMiddleware
    {
        private readonly RequestDelegate _next;
        private WebSocketHandler _webSocketHandler { get; set; }

        public WebSocketManagerMiddleware(RequestDelegate next,
                                          WebSocketHandler webSocketHandler)
        {
            _next = next;
            _webSocketHandler = webSocketHandler;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.WebSockets.IsWebSocketRequest)
                return;

            string sl_accion = "";

            try
            {
                sl_accion = context.Request.Query["acc"].ToString();
            }
            catch
            {
                sl_accion = "";
            }

            string sl_idOrigen = "";

            try
            {
                sl_idOrigen = context.Request.Query["ido"].ToString();
            }
            catch
            {
                sl_idOrigen = "";
            }

            string sl_idDestino = "";

            try
            {
                sl_idDestino = context.Request.Query["idd"].ToString();
            }
            catch
            {
                sl_idDestino = "";
            }



            if (sl_idOrigen.Trim().Length <= 0)
                return;


            var socket = await context.WebSockets.AcceptWebSocketAsync();

            int li_origen = 0;
            try
            {
                li_origen = Convert.ToInt32(sl_idOrigen);
            }
            catch
            {
                return;
            }
            int li_destino = 0;
            try
            {
                li_destino = Convert.ToInt32(sl_idDestino);
            }
            catch
            {
                return;
            }

            if (li_origen == li_destino || li_destino < 0 || li_origen < 0)
                return;

            string ls_codigo = "";
            if (li_origen < li_destino)
                ls_codigo = li_origen.ToString() + "_" + li_destino.ToString();
            else
                ls_codigo = li_destino.ToString() + "_" + li_origen.ToString();


            await _webSocketHandler.OnConnected(socket, ls_codigo);

            await Receive(socket, async (result, buffer) =>
            {
                if (result.MessageType == WebSocketMessageType.Text)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                   /* if (!sl_idDestino.Trim().Equals("T"))
                    {
                        if (sl_idOrigen.Trim().Length > 0)
                            await _webSocketHandler.SendMessageAsync(sl_idOrigen, message);

                        if (sl_idDestino.Trim().Length > 0)
                            await _webSocketHandler.SendMessageAsync(sl_idDestino, message);
                    }
                    else
                    {
                        if (!sl_idDestino.Trim().Equals("T"))*/
                            await _webSocketHandler.ReceiveAsync(socket, result, buffer, sl_idOrigen, sl_idDestino);
                   // }
                    return;
                }

                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    await _webSocketHandler.OnDisconnected(socket);
                    return;
                }

            });

            //TODO - investigate the Kestrel exception thrown when this is the last middleware
            //await _next.Invoke(context);
        }

        async Task procesaDatos()
        {

        }

        private async Task Receive(WebSocket socket, Action<WebSocketReceiveResult, byte[]> handleMessage)
        {
            try
            {
                var buffer = new byte[1024 * 4];

                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(buffer: new ArraySegment<byte>(buffer),
                                                           cancellationToken: CancellationToken.None);

                    handleMessage(result, buffer);
                }
            }
            catch (Exception ex)
            {

            }

        }
    }
}
