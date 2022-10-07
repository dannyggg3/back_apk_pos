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
using MySql.Data.MySqlClient;

namespace API_BE_HF.Core
{
    public static partial class Dalc
    {
 
         

        /// <summary>
        /// Insertar producto en transaccion de venta 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_userCode"></param>
        /// <param name="ai_clientCode"></param>
        /// <param name="ai_customerDefaultCode"></param>
        /// <param name="ai_invoice"></param>
        /// <param name="ai_boxUserCode"></param>
        /// <param name="ai_storeCode"></param>
        /// <param name="ai_companyCode"></param>
        /// <param name="ai_boxCode"></param>
        /// <param name="ao_products"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_insertProductsIntoSale(IConfiguration ao_config, int ai_userCode,
          int ai_clientCode, int ai_customerDefaultCode, String ai_invoice, int ai_boxUserCode, int ai_storeCode, 
          int ai_companyCode, int ai_boxCode, List<ME_Product> ao_products, string as_language)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_insertProductsIntoSale";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || ai_userCode: " + ai_userCode.ToString() +
                                  " || ai_customerCode: " + ai_customerDefaultCode.ToString() +
                                  " || ai_invoice: " + ai_invoice.ToString() +
                                  " || ai_boxUserCode: " + ai_boxUserCode.ToString() +
                                  " || ai_companyCode: " + ai_companyCode.ToString() +
                                  " || ai_boxCode: " + ai_boxCode.ToString() +
                                  " || ao_products: " + JsonConvert.SerializeObject(ao_products).ToString() +
                                  " || as_language: " + as_language.ToString();

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`IU_TRANSACTION_HEADER`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_USER_CODE".ToLower(), ai_userCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_CLIENT_CODE".ToLower(), ai_clientCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_CUSTOMER_CODE".ToLower(), ai_customerDefaultCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_INVOICE".ToLower(), ai_invoice).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_BOX_USER_CODE".ToLower(), ai_boxUserCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_STORE_CODE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_COMPANY_CODE".ToLower(), ai_companyCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_BOX_CODE".ToLower(), ai_boxCode).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron resultados";
                    return lo_retorno;
                }
                else
                {
                    if (lo_dataSet.Tables.Count > 0 && lo_dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (lo_dataSet.Tables[0].Rows[0][0].ToString().Equals("-9999"))
                        {
                            lo_retorno.correctProcess = false;
                            lo_retorno.value = lo_dataSet.Tables[0].Rows[0][1].ToString();
                            return lo_retorno;
                        }
                    }
                }

                int li_codeTransaction = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["header_transaction_id"]); //Código de Transacción
                int li_invoiceSale = 0;
                try
                {
                    li_invoiceSale = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["invoice_sale"]); //Factura
                }
                catch
                {
                    li_invoiceSale = 0;
                }
                
                int li_maxPriceConsumer = 0;
                try
                {
                    li_maxPriceConsumer = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["max_price_consumer"]); //Máximo de Venta
                }
                catch
                {
                    li_maxPriceConsumer = 0;
                }
                

                lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

                foreach (ME_Product item in ao_products)
                {
                    lo_command = new MySqlCommand();
                    lo_command.Connection = lo_conexion;
                    lo_command.CommandText = "`0503804320001`.`IUP_WS_BOX_TRANSACTION`".ToLower();
                    lo_command.CommandType = CommandType.StoredProcedure;

                    lo_dataSet = new DataSet();
                    lo_command.Parameters.AddWithValue("PI_CODIGO_CTC".ToLower(), li_codeTransaction).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PI_ID_IDTM".ToLower(), item.code).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PI_CANTIDAD_TSC".ToLower(), item.amount).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PI_PRECIO_TSC".ToLower(), item.price).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PI_NOMBRE_PRODUCTO_TSC".ToLower(), item.name.Trim()).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PI_BARCODE".ToLower(), item.barCode).Direction = ParameterDirection.Input;

                    lo_dataAdapter = new MySqlDataAdapter(lo_command);
                    lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, false, 0, 0);

                    if (lo_dataSet == null)
                    {
                        lo_retorno.correctProcess = false;
                        lo_retorno.value = "No se pudo procesar el producto " + item.name.Trim() + ", por favor comunicarse con el Administrador.";
                        return lo_retorno;
                    }
                    else
                    {
                        if(lo_dataSet.Tables.Count > 0 && lo_dataSet.Tables[0].Rows.Count > 0)
                        {
                            if(lo_dataSet.Tables[0].Rows[0][0].ToString().Equals("-9999"))
                            {
                                lo_retorno.correctProcess = false;
                                lo_retorno.value = lo_dataSet.Tables[0].Rows[0][1].ToString();
                                return lo_retorno;
                            }
                        }
                    }
                    //Utilidad.ColumnasCambioNombre(lo_dataSet, true);
                }


                //Inactiva productos q ya no va a usuar el cliente

                try
                {

                    lo_command = new MySqlCommand();
                    lo_command.Connection = lo_conexion;
                    lo_command.CommandText = "`0503804320001`.`UP_DEACTIVATE_TRANSACTION_PRODUCTS`".ToLower();
                    lo_command.CommandType = CommandType.StoredProcedure;

                    lo_dataSet = new DataSet();
                    lo_command.Parameters.AddWithValue("PIN_USER_CODE".ToLower(), ai_userCode).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PIN_STORE_CODE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;
                    lo_command.Parameters.AddWithValue("PIN_BOX_CODE".ToLower(), ai_boxCode).Direction = ParameterDirection.Input;


                    lo_dataAdapter = new MySqlDataAdapter(lo_command);
                    lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, false, 0, 0);
                }
                catch
                {

                }

                lo_conexion.Close();

                lo_retorno = fns_activeTransaction(ao_config, li_codeTransaction, ai_userCode, ai_storeCode, ai_boxCode, as_language, true);

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }

        /// <summary>
        /// Devuleve la transaccion Activa 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_userCode"></param>
        /// <param name="ai_storeCode"></param>
        /// <param name="ai_boxCode"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_activeTransaction(IConfiguration ao_config, int ai_code,
          int ai_userCode, int ai_storeCode, int ai_boxCode, string as_language, bool ab_returnToken)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_activeTransaction";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || ai_code: " + ai_code.ToString() +
                                  " || ai_userCode: " + ai_userCode.ToString() +
                                  " || ai_storeCode: " + ai_storeCode.ToString() +
                                  " || ai_boxCode: " + ai_boxCode.ToString();

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`SEL_TRANSACTION`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_CODE".ToLower(), ai_code).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_USER_CODE".ToLower(), ai_userCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_BOX_CODE".ToLower(), ai_boxCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_STORE_CODE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron resultados";
                    return lo_retorno;
                }
                else
                {
                    if (lo_dataSet.Tables.Count > 0 && lo_dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (lo_dataSet.Tables[0].Rows[0][0].ToString().Equals("-9999"))
                        {
                            lo_retorno.correctProcess = false;
                            lo_retorno.value = lo_dataSet.Tables[0].Rows[0][1].ToString();
                            return lo_retorno;
                        }
                    }
                }

                lo_retorno.correctProcess = true;

                List<Transaction> lo_transaction = System.Text.Json.JsonSerializer.Deserialize<List<Transaction>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));
                List<ProductTransactionEntity> lo_productsEntity = System.Text.Json.JsonSerializer.Deserialize<List<ProductTransactionEntity>>(JsonConvert.SerializeObject(lo_dataSet.Tables[1]));

                List<ProductTransaction> lo_products = new List<ProductTransaction>();
                ProductTransaction lo_product = null;

                foreach (ProductTransactionEntity item in lo_productsEntity)
                {
                    lo_product = new ProductTransaction();
                    lo_product.QUANTITY = item.QUANTITY;
                    lo_product.product = item;

                    lo_products.Add(lo_product);
                }
                
                
                lo_transaction[0].products = lo_products;

                if (!ab_returnToken)
                {
                    lo_transaction[0].TOKENPP = "";
                }

                lo_retorno.value = lo_transaction[0];

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }

        /// <summary>
        /// Eliina una transacción activa
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_userCode"></param>
        /// <param name="ai_clientCode"></param>
        /// <param name="ai_storeCode"></param>
        /// <param name="ai_boxCode"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_deleteSale(IConfiguration ao_config, int ai_userCode,
         int ai_storeCode, int ai_boxCode, string as_language)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_deleteSale";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || ai_userCode: " + ai_userCode.ToString() +
                                  " || ai_boxCode: " + ai_boxCode.ToString() +
                                  " || ai_storeCode: " + ai_storeCode.ToString();

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`IU_DELETE_TRANSACTION`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_USER_CODE".ToLower(), ai_userCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_STORE_CODE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_BOX_CODE".ToLower(), ai_boxCode).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron resultados";
                    return lo_retorno;
                }
                else
                {
                    if (lo_dataSet.Tables.Count > 0 && lo_dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (lo_dataSet.Tables[0].Rows[0][0].ToString().Equals("-9999"))
                        {
                            lo_retorno.correctProcess = false;
                            lo_retorno.value = lo_dataSet.Tables[0].Rows[0][1].ToString();
                            return lo_retorno;
                        }
                    }
                }

                lo_retorno.correctProcess = true;
                lo_retorno.value = lo_dataSet.Tables[0].Rows[0][1].ToString();

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }


        /// <summary>
        /// Devuelve el Ultimo Estado de la transaccion de Pago 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_codeTransaction"></param>
        /// <param name="ai_userCode"></param>
        /// <param name="ab_transactionActive"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_validatePayTransaction(IConfiguration ao_config, int ai_codeTransaction,
          int ai_userCode, bool ab_transactionActive, string as_language)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_validatePayTransaction";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || ai_codeTransaction: " + ai_codeTransaction.ToString() +
                                  " || ai_userCode: " + ai_userCode.ToString() +
                                  " || ab_transactionActive: " + ab_transactionActive.ToString();

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`SEL_GET_LAST_RECORD_PAY`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_CODE_TRANSACTION".ToLower(), ai_codeTransaction).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_IN_HISTORY".ToLower(), !ab_transactionActive).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron resultados";
                    return lo_retorno;
                }

                lo_retorno.correctProcess = true;
                TransactionPay lo_transaction = System.Text.Json.JsonSerializer.Deserialize<TransactionPay>(lo_dataSet.Tables[0].Rows[0]["LOG_LPT"].ToString());

                lo_retorno.value = lo_transaction;

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }


        /// <summary>
        /// Resgistra el log de Pago y Procesa el Fin de la Transaccion en caso de q sea Aprobada 
        /// </summary>
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_codeTransaction"></param>
        /// <param name="ai_userCode"></param>
        /// <param name="ai_boxCode"></param>
        /// <param name="ai_storeCode"></param>
        /// <param name="ab_transactionActive"></param>
        /// <param name="as_log"></param>
        /// <param name="as_methodPayment"></param>
        /// <param name="as_idMethodPayment"></param>
        /// <param name="ai_codeTransactionHistory"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_insertLogPayTransaction(IConfiguration ao_config, Int64 ai_codeTransaction,
         Int64 ai_userCode, Int64 ai_boxCode, Int64 ai_storeCode, bool ab_transactionActive, string as_log, string as_methodPayment, 
         int as_idMethodPayment, int ai_codeTransactionHistory, string as_language)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_insertLogPayTransaction";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || ai_codeTransaction: " + ai_codeTransaction.ToString() +
                                  " || ai_userCode: " + ai_userCode.ToString() +
                                  " || as_log: " + as_log.ToString() +
                                  " || as_method: " + as_methodPayment.ToString() +
                                  " || as_idMethodPayment: " + as_idMethodPayment.ToString() +
                                  " || ai_codeTransactionHistory: " + ai_codeTransactionHistory.ToString() +
                                  " || ab_transactionActive: " + ab_transactionActive.ToString();

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion


            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`IU_LOG_PAY`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_CODE_TRANSACTION".ToLower(), ai_codeTransaction).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_USER_CODE".ToLower(), ai_userCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_IN_HISTORY".ToLower(), !ab_transactionActive).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_LOG".ToLower(), as_log).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_METHOD".ToLower(), as_methodPayment).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_CODE_TRANS_HISTORY".ToLower(), ai_codeTransactionHistory).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se podo Procesar";
                    return lo_retorno;
                }

                bool lb_finishTransaction = false;
                int li_amount = 0;
                if(as_methodPayment.ToUpper().Equals("PayPhone".ToUpper()) || as_idMethodPayment == Convert.ToInt32(ao_config["Parametros:idPayPhone"]))
                {
                    TransactionPay lo_transaction = System.Text.Json.JsonSerializer.Deserialize<TransactionPay>(as_log);

                    //Transacción Aprobada - Se finaliza la transacción
                    if (lo_transaction.statusCode == 3)
                    {
                        lb_finishTransaction = true;
                        li_amount = lo_transaction.amount;
                    }
                     
                }
                else
                {
                    //OtherTransactionPay
                    OtherTransactionPay lo_transaction = System.Text.Json.JsonSerializer.Deserialize<OtherTransactionPay>(as_log);

                    //Transacción Aprobada - Se finaliza la transacción
                    if (lo_transaction.finish)
                    {
                        lb_finishTransaction = true;
                        li_amount = lo_transaction.amount; 
                    }
                }
                string ls_msm = "";

                if (lb_finishTransaction)
                {
                    Return lo_retornoTemp = fns_finishTransaction(ao_config, ai_codeTransaction,
                                          ai_userCode, ai_boxCode, ai_storeCode,
                                          as_idMethodPayment, (Convert.ToDecimal(li_amount) / 100.00M),
                                          ls_language);

                    if (!lo_retornoTemp.correctProcess)
                        ls_msm = "[FT => " + lo_retornoTemp.value.ToString()+"]";
                }

                lo_retorno.correctProcess = true;
                TransactionFinish vl_message = new TransactionFinish();
                vl_message.finalized = lb_finishTransaction;
                vl_message.message = lo_dataSet.Tables[0].Rows[0][1].ToString() + " " + ls_msm; ;

                lo_retorno.value = vl_message;


                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }
 
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_codeTransaction"></param>
        /// <param name="ai_userCode"></param>
        /// <param name="ai_boxCode"></param>
        /// <param name="ai_storeCode"></param>
        /// <param name="ai_paymentTypeCode"></param>
        /// <param name="ad_valuePayment"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_finishTransaction(IConfiguration ao_config, Int64 ai_codeTransaction,
         Int64 ai_userCode, Int64 ai_boxCode, Int64 ai_storeCode, int ai_paymentTypeCode, decimal ad_valuePayment, string as_language)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_finishTransaction";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || ai_codeTransaction: " + ai_codeTransaction.ToString() +
                                  " || ai_boxCode: " + ai_boxCode.ToString() +
                                  " || ai_storeCode: " + ai_storeCode.ToString() +
                                  " || ai_paymentTypeCode: " + ai_paymentTypeCode.ToString() +
                                  " || ad_valuePayment: " + ad_valuePayment.ToString() +
                                  " || ai_userCode: " + ai_userCode.ToString() +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim());

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`FINISH_TRANSACTION`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_CODE".ToLower(), ai_codeTransaction).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_USER_CODE".ToLower(), ai_userCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_BOX_CODE".ToLower(), ai_boxCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_STORE_CODE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_PAYMENT_TYPE_CODE".ToLower(), ai_paymentTypeCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PDC_PAY_VALUE".ToLower(), ad_valuePayment).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se pudo Procesar";
                    return lo_retorno;
                }
                else
                {
                    if (lo_dataSet.Tables.Count > 0 && lo_dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (lo_dataSet.Tables[0].Rows[0][0].ToString().Equals("-9999"))
                        {
                            lo_retorno.correctProcess = false;
                            lo_retorno.value = lo_dataSet.Tables[0].Rows[0][1].ToString();
                            return lo_retorno;
                        }
                    }
                }


                lo_retorno.correctProcess = true;
                
                lo_retorno.value = "OK";

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }


        /// <summary>
        /// Devuelve una transaccion Activa
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_codeTransaction"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_ActiveTransaction(IConfiguration ao_config, int ai_codeTransaction, string as_language, bool ab_tokenized)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_ActiveTransaction";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || ai_codeTransaction: " + ai_codeTransaction.ToString() +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim());

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`0503804320001`.`SEL_TRANSACTION_ACTIVE`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_CODE".ToLower(), ai_codeTransaction).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron Datos";
                    return lo_retorno;
                }

                lo_retorno.correctProcess = true;
                List<HeaderActiveTransaction> lo_transaction = System.Text.Json.JsonSerializer.Deserialize<List<HeaderActiveTransaction>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));

                if (!ab_tokenized)
                    lo_transaction[0].TOKENPP = "";

                lo_retorno.value = lo_transaction[0];

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0);
            }
            finally
            {
                lo_command.Dispose();
            }

        }

    }
}