using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace API_BE_HF.WebSockets
{
    public class ChatRoomHandler : WebSocketHandler
    {
        public ChatRoomHandler(WebSocketConnectionManager webSocketConnectionManager) : base(webSocketConnectionManager)
        {

        }

        //Recibe Mensajes
        public override async Task ReceiveAsync(WebSocket socket, WebSocketReceiveResult result, byte[] buffer, string as_origen, string as_destino)
        {
            string message = Encoding.UTF8.GetString(buffer, 0, result.Count);

            int li_origen = 0;
            try
            {
                li_origen = Convert.ToInt32(as_origen);
            }
            catch
            {
                return;
            }
            int li_destino = 0;
            try
            {
                li_destino = Convert.ToInt32(as_destino);
            }
            catch
            {
                return;
            }

            if (li_origen == li_destino)
                return;

            string ls_codigo = "";
            if (li_origen < li_destino)
                ls_codigo = li_origen.ToString() + "_" + li_destino.ToString();
            else
                ls_codigo = li_destino.ToString() + "_" + li_origen.ToString();

            await SendMessageToAllAsync(message, ls_codigo);
        }
    }
}
