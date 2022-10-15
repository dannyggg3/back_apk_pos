using API_BE_HF.Models;
using API_BE_HF.Utilidades;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using MySql;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using RestSharp;

namespace API_BE_HF.Core
{
    public static class PayPhoneCore
    {
         
        /// <summary>
        /// Registra el pago de Payphone con la llamda desde PayPhone mismo
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ae_inputMessage"></param>
        /// <returns></returns>
        public static MS_PayPhone receivePayData(IConfiguration ao_config, ME_PayPhone ae_inputMessage)
        {
            #region Identidicador del Método
            String ls_nombreFuncion = "receivePayData";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") + " | ME_PayPhone: " + System.Text.Json.JsonSerializer.Serialize<ME_PayPhone>(ae_inputMessage);
            String ls_idioma = "ES";
            #endregion

            MS_PayPhone ms_retorno = new MS_PayPhone();
            Int64 li_idTransaction = 0; 
            try
            {
                li_idTransaction = Int64.Parse(ae_inputMessage.ClientTransactionId);
            }
            catch
            {
                li_idTransaction = 0;
            }

            if(ae_inputMessage == null || ae_inputMessage.ClientTransactionId == "" || li_idTransaction <= 0)
            {
                ms_retorno.ErrorCode = MS_PayPhoneCodeResponse.ConvertError();
                ms_retorno.Response = false;
                return ms_retorno;
            }
          
            try
            {
                Return rt_retornoTransaction = Core.Dalc.fns_ActiveTransaction(ao_config, int.Parse(ae_inputMessage.ClientTransactionId), ls_idioma, false, ae_inputMessage.key);

                if (rt_retornoTransaction.correctProcess)
                {
                    HeaderActiveTransaction ol_activeTransaction = (HeaderActiveTransaction)rt_retornoTransaction.value;

                    Core.Dalc.fns_insertLogPayTransaction(ao_config, ol_activeTransaction.CODE,
                                                             ol_activeTransaction.USERCODE,
                                                             ol_activeTransaction.BOXCODE,
                                                             ol_activeTransaction.STORECODE,
                                                             true,
                                                             System.Text.Json.JsonSerializer.Serialize<ME_PayPhone>(ae_inputMessage),
                                                             "PayPhone",
                                                             Convert.ToInt32(ao_config["Parametros:idPayPhone"]),
                                                             0,
                                                             ls_idioma,
                                                             ae_inputMessage.key);
                }
            }
            catch (Exception lo_excepcion)
            {
                Utilidad.fn_excepcion(ao_config, ls_idioma, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, ae_inputMessage.key);
            }
            ms_retorno.ErrorCode = MS_PayPhoneCodeResponse.ProcessOK();
            ms_retorno.Response = true;
            return ms_retorno;
        }

        /// <summary>
        /// Procesa los datos enviados por PayPhone
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_idTransaccion"></param>
        /// <param name="as_clientTransactionId"></param>
        /// <returns></returns>
        public static Return ConfirmPay(IConfiguration ao_config, int ai_idTransaccion, string as_clientTransactionId, string as_key)
        {
            string ls_language = "ES";
            string ls_nombreFuncion = "ConfirmPay";
            as_clientTransactionId = as_clientTransactionId ?? "";

            string ls_parametros = "ai_idTransaccion: " + ai_idTransaccion.ToString() +
                                   " | as_clientTransactionId: " + as_clientTransactionId.Trim();

            string ls_lladaPayPhone = "";

            try
            {
                Return lo_retorno = new Return();

                string sl_url = "https://pay.payphonetodoesposible.com/api/button/V2/Confirm";
                try
                {
                    sl_url = ao_config["PayPhone:urlconfirmPaymment"].ToString();
                }
                catch
                {
                    sl_url = "https://pay.payphonetodoesposible.com/api/button/V2/Confirm";
                }

                Core.Dalc.fns_insertLog(ao_config, ls_nombreFuncion.Trim().ToUpper(), ls_parametros.Trim().ToUpper(), "Llamada de PayPhone [Orden " + as_clientTransactionId + "]", as_key);


                //Valida la Transaccion 
                Return rt_retornoTransaction = Core.Dalc.fns_ActiveTransaction(ao_config, int.Parse(as_clientTransactionId), ls_language, true, as_key);

                if (!rt_retornoTransaction.correctProcess)
                {
                    Core.Dalc.fns_insertLog(ao_config, ls_nombreFuncion.Trim().ToUpper(), ls_parametros.Trim().ToUpper(), "Error al Validar Transacción Activa: " + rt_retornoTransaction.value.ToString(), as_key);
                    lo_retorno.value = "Error al Validar Transacción Activa: " + rt_retornoTransaction.value.ToString();
                    return lo_retorno;
                }


                HeaderActiveTransaction ol_headerActiveTransaction = (HeaderActiveTransaction)rt_retornoTransaction.value;

                if (ol_headerActiveTransaction.TOKENPP == null || ol_headerActiveTransaction.TOKENPP.Trim().Length <= 0)
                {
                    Core.Dalc.fns_insertLog(ao_config, ls_nombreFuncion.Trim().ToUpper(), ls_parametros.Trim().ToUpper(), "Error: El Cliente no Posee un Token PayPhone Asociado", as_key);
                    lo_retorno.value = "Error: El Cliente no Posee un Token PayPhone Asociado";
                    return lo_retorno;
                }

                var client = new RestClient(sl_url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", "Bearer " + ol_headerActiveTransaction.TOKENPP);
                request.AddHeader("Content-Type", "application/json");
                var body = "{ " +
                              " \"id\":" + ai_idTransaccion.ToString() + ", " +
                              " \"clientTxId\": \"" + as_clientTransactionId + "\"}";

                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                ls_lladaPayPhone = response.Content;

                MS_PayPhoneResponseConfirm lo_retornoPayPhone = System.Text.Json.JsonSerializer.Deserialize<MS_PayPhoneResponseConfirm>(ls_lladaPayPhone);

                Core.Dalc.fns_insertLogPayTransaction(ao_config, ol_headerActiveTransaction.CODE,
                                                                 ol_headerActiveTransaction.USERCODE,
                                                                 ol_headerActiveTransaction.BOXCODE,
                                                                 ol_headerActiveTransaction.STORECODE,
                                                                 true,
                                                                 response.Content,
                                                                 "PayPhone",
                                                                 Convert.ToInt32(ao_config["Parametros:idPayPhone"]),
                                                                 0,
                                                                 ls_language, as_key);
                lo_retorno.correctProcess = true;
                lo_retorno.value = lo_retornoPayPhone;
                return lo_retorno;
            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros + " | Respuesta PayPhone: " + ls_lladaPayPhone, lo_excepcion, true, 0, as_key);
            }

        }
    }
}