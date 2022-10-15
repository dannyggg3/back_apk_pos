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
        /// Busqueda de productos en base a los filtros 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_filter"></param>
        /// <param name="ai_storeCode"></param>
        /// <param name="ai_businessCode"></param>
        /// <param name="ai_companyCode"></param>
        /// <param name="ai_numberOfRecords"></param>
        /// <param name="ai_startIn"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_product(IConfiguration ao_config, string as_filter,
           int ai_companyCode, int ai_storeCode, int ai_businessCode, int ai_numberOfRecords, int ai_startIn, string as_language, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_product";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || as_filter: " + as_filter.ToString() +
                                  " || ai_storeCode: " + ai_storeCode.ToString() +
                                  " || ai_companyCode: " + ai_companyCode.ToString() +
                                  " || ai_businessCode: " + ai_businessCode.ToString() +
                                  " || ai_numberOfRecords: " + ai_numberOfRecords.ToString()+
                                  " || ai_startIn: " + ai_startIn.ToString();
            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`SEL_PRODUCT`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PST_FILTER".ToLower(), as_filter.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_STORE_CODE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_ID_BSN_UN".ToLower(), ai_businessCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_BUSINESS_CODE".ToLower(), ai_companyCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_NUMBER_OF_RECORDS".ToLower(), ai_numberOfRecords).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_START_IN".ToLower(), ai_startIn).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron resultados";
                    return lo_retorno;
                }

                lo_retorno.correctProcess = true;

                lo_retorno.value = System.Text.Json.JsonSerializer.Deserialize<List<Product>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));
                 
                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, as_key);
            }
            finally
            {
                lo_command.Dispose();
            }

        }


        /// <summary>
        /// Inserta o Actualiza un Producto 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_language"></param>
        /// <param name="ai_code"></param>
        /// <param name="ai_ean"></param>
        /// <param name="as_name"></param>
        /// <param name="as_shortDetail"></param>
        /// <param name="as_description"></param>
        /// <param name="ai_businessCode"></param>
        /// <param name="ai_categoryCode"></param>
        /// <param name="ad_price"></param>
        /// <param name="ad_stock"></param>
        /// <param name="ab_requestPrice"></param>
        /// <param name="ai_codeTax"></param>
        /// <returns></returns>
        public static Return fns_insertUpdateProduct(IConfiguration ao_config, string as_language, int ai_code,
          Int64 ai_ean, string as_name, string as_shortDetail, string as_description, int ai_businessCode, int ai_categoryCode, 
          decimal ad_price, decimal ad_stock, bool ab_requestPrice, int ai_codeTax, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_insertUpdateProduct";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || ai_code: " + ai_code.ToString()+
                                  " || as_ean: " + ai_ean.ToString() +
                                  " || as_name: " + as_name.ToString() +
                                  " || as_shortDetail: " + as_shortDetail.ToString() +
                                  " || as_description: " + as_description.ToString() +
                                  " || ai_businessCode: " + ai_businessCode.ToString() +
                                  " || ai_categoryCode: " + ai_categoryCode.ToString() +
                                  " || ad_price: " + ad_price.ToString() +
                                  " || ad_stock: " + ad_stock.ToString() +
                                  " || ab_requestPrice: " + ab_requestPrice.ToString() +
                                  " || ai_codeTax: " + ai_codeTax.ToString() +
                                  " || as_idioma: " + (as_language == null ? "NULL" : as_language.Trim());

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`IU_PRODUCT`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PID_CODE".ToLower(), ai_code).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_EAN".ToLower(), ai_ean).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_NAME".ToLower(), as_name.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_SHORTDETAIL".ToLower(), as_shortDetail.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_DESCRIPTION".ToLower(), as_description.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_ID_BSN_UN".ToLower(), ai_businessCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_CATEGORY".ToLower(), ai_categoryCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PID_PRICE".ToLower(), ad_price).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PID_STOCK".ToLower(), ad_stock).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PBL_REQUESTPRICE".ToLower(), ab_requestPrice).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PID_CODE_TAX".ToLower(), ai_codeTax).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se pudo registrar el Producto";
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
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, as_key);
            }
            finally
            {
                lo_command.Dispose();
            }

        }

        /// <summary>
        /// Retorna las Categorias 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_category(IConfiguration ao_config, string as_language, int ai_storeCode, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_category";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " ai_storeCode: " + ai_storeCode.ToString() +
                                  " || as_idioma: " + (as_language == null ? "NULL" : as_language.Trim());

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`SEL_CATEGORY`".ToLower();
                lo_command.Parameters.AddWithValue("PIN_CODESTORE".ToLower(), ai_storeCode).Direction = ParameterDirection.Input;
                lo_command.CommandType = CommandType.StoredProcedure;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se pudo encontrar resultados";
                    return lo_retorno;
                }
                 

                lo_retorno.correctProcess = true;
                lo_retorno.value = System.Text.Json.JsonSerializer.Deserialize<List<Category>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, as_key);
            }
            finally
            {
                lo_command.Dispose();
            } 
        }

        /// <summary>
        /// Devuelve una lista de los Impuestos por empresa 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ai_companyCode"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_tax(IConfiguration ao_config, int ai_companyCode, string as_language, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_tax";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || ai_companyCode: " + ai_companyCode.ToString();

            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`SEL_TAX`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PIN_BUSINESS_CODE".ToLower(), ai_companyCode).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron resultados";
                    return lo_retorno;
                }

                lo_retorno.correctProcess = true;

                lo_retorno.value = System.Text.Json.JsonSerializer.Deserialize<List<Tax>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));

                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, as_key);
            }
            finally
            {
                lo_command.Dispose();
            }

        }


    }
}