using System;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;
using MQTTnet.Client.Options;
using MQTTnet.Client.Receiving;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Protocol;
using MQTTnet;
using System.Threading;
using MQTTnet.Client;
using System.Text;
using Microsoft.Extensions.Configuration;
using API_BE_HF.Core;
using API_BE_HF.Utilidades;
using API_BE_HF.Models;
using API_BE_HF.WebSockets;
//using Google.Type;

namespace API_BE_HF.MQTT
{
    public class MQTT
    {
        static IConfiguration _iconfig;
        static IMqttClient _mqttClientPasoTurno = null;
        static string _topicoPasoTurno = "FD_TEST";
        static ChatRoomHandler _handlerChat;

        /// <summary>
        /// Iniciar Escucha
        /// </summary>
        /// <param name="iconfig"></param>
        /// <returns></returns>
        public static async Task IniciarEscucha(IConfiguration iconfig, string as_key)
        {
            return; // Desactivar si se va usar MQTT
            await IniciaTopicoPasoTurno(iconfig, as_key);
        }

        public static void SeteaManejadorHat(ChatRoomHandler ae_handlerChat)
        {
            if (_handlerChat == null)
                _handlerChat = ae_handlerChat;
        }



        /// <summary>
        /// Inicia el Lisstener de Pasa Turno 
        /// </summary>
        /// <param name="iconfig"></param>
        /// <returns></returns>
        public static async Task IniciaTopicoPasoTurno(IConfiguration iconfig, string as_key)
        {
            try
            {
                _iconfig = iconfig;

                // Create a new MQTT client.
                var factory = new MqttFactory();
                _mqttClientPasoTurno = factory.CreateMqttClient();

                int li_puerto = 1883;


                _topicoPasoTurno = iconfig.GetSection("MQTT:topicoPasaTurno").Value.ToString().Trim();

                string ls_bienvenida = iconfig.GetSection("MQTT:bienvenida").Value.ToString().Trim();

                try
                {
                    li_puerto = Convert.ToInt32(iconfig.GetSection("MQTT:puerto").Value.ToString().Trim());
                }
                catch
                {
                    li_puerto = 1883;
                }


                // Use TCP connection.
                var options = new MqttClientOptionsBuilder()
                    .WithTcpServer(iconfig.GetSection("MQTT:server").Value.ToString().Trim(), li_puerto) // 1883 Port is optional
                    .Build();

                await _mqttClientPasoTurno.ConnectAsync(options, CancellationToken.None);


                _mqttClientPasoTurno.UseDisconnectedHandler(async e =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(5));

                    try
                    {
                        await _mqttClientPasoTurno.ConnectAsync(options, CancellationToken.None); // Since 3.0.5 with CancellationToken
                    }
                    catch (Exception error)
                    {
                        Dalc.fns_insertLog(iconfig, "IniciaTopicoPasoTurno", "li_puerto: "+ li_puerto.ToString()+" | Server: "+ iconfig.GetSection("MQTT:server").Value.ToString().Trim(),
                                           error.Message, as_key);
                    }
                });


                _mqttClientPasoTurno.UseApplicationMessageReceivedHandler(e =>
                {
                    if (!e.ApplicationMessage.Topic.Trim().Equals(iconfig.GetSection("MQTT:topicoPasaTurno").Value.ToString().Trim()))
                        return;

                    string ls_mensajeTopic = ($"+ Topic = {e.ApplicationMessage.Topic}");
                    string ls_mensaje = ($"+ Payload = {Encoding.UTF8.GetString(e.ApplicationMessage.Payload)}");
                    string ls_mensajeObjeto = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);


                    Task.Run(() => _mqttClientPasoTurno.PublishAsync(_topicoPasoTurno));
                });

                await _mqttClientPasoTurno.SubscribeAsync(new TopicFilterBuilder().WithTopic(_topicoPasoTurno).Build());


                _mqttClientPasoTurno.UseConnectedHandler(async e =>
                {
                    // Subscribe to a topic
                    await _mqttClientPasoTurno.SubscribeAsync(new TopicFilterBuilder().WithTopic(_topicoPasoTurno).Build());
                });

                MS_MQTT meBienvenida = new MS_MQTT();
                meBienvenida.Codigo = "API";
                meBienvenida.Mensaje = ls_bienvenida;
                meBienvenida.Origen = "API";

                MS_MQTTMensaje me_mensaje = new MS_MQTTMensaje();

                me_mensaje.Topico = _topicoPasoTurno;
                me_mensaje.Mensaje = meBienvenida;

                await EnviarMensaje(me_mensaje);
            }
            catch (Exception lo_excepcion)
            {
                Utilidad.fn_excepcion(iconfig, "", "IniciaTopicoPasoTurno", "", lo_excepcion, true, 0, as_key);
            }
        }

        /// <summary>
        /// Enviar Mensaje MQTT
        /// </summary>
        /// <param name="ao_mensajeEntrada"></param>
        /// <returns></returns>
        public static async Task EnviarMensaje(MS_MQTTMensaje ao_mensajeEntrada)
        {
            try
            {
                if (_mqttClientPasoTurno == null)
                    return;

                if (ao_mensajeEntrada == null)
                    return;

                string ls_enviar = "";
                
                if(ao_mensajeEntrada.Mensaje == null)
                    ls_enviar = "";
                else
                    ls_enviar = JsonConvert.SerializeObject(ao_mensajeEntrada.Mensaje);

                if (ls_enviar.Trim().Length <= 0)
                    return;

                var message = new MqttApplicationMessageBuilder()
               .WithTopic(ao_mensajeEntrada.Topico)
               .WithPayload(ls_enviar)
               .WithExactlyOnceQoS()
               .WithRetainFlag()
               .Build();

                await _mqttClientPasoTurno.PublishAsync(message, CancellationToken.None);
            }
            catch (Exception lo_excepcion)
            {
                Utilidad.fn_excepcion(_iconfig, "", "IniciaTopicoPasoTurno", "", lo_excepcion, true, 0, "");
            }
        }


    }

}
