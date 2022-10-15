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
        /// Lista los clientes en base a los parámetros de búsqueda
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_name"></param>
        /// <param name="as_ci"></param>
        /// <param name="ai_channel"></param>
        /// <param name="ai_companyCode"></param>
        /// <param name="as_language"></param>
        /// <returns></returns>
        public static Return fns_cliente(IConfiguration ao_config, string as_name,
           string as_ci, int ai_channel, int ai_companyCode, string as_language, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_cliente";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_language: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || as_name: " + as_name.ToString() +
                                  " || ai_channel: " + ai_channel.ToString() +
                                  " || ai_companyCode: " + ai_companyCode.ToString() +
                                  " || as_ci: " + as_ci.ToString();
            String ls_language = (as_language == null || as_language.Trim().Length <= 0 ? "ES" : as_language);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`SEL_CLIENTS`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PST_NAME".ToLower(), as_name.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_CI".ToLower(), as_ci.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_CHANNEL".ToLower(), ai_channel).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_COMPANYCODE".ToLower(), ai_companyCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_LANGAGE".ToLower(), ls_language.Trim()).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = new DataSet();
                lo_dataAdapter.Fill(lo_dataSet);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();
                 
                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se encontraron coincidencias";
                    return lo_retorno;
                }
                lo_retorno.correctProcess = true;

                lo_retorno.value = System.Text.Json.JsonSerializer.Deserialize<List<Client>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));
                 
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
        /// Inserta o Actualiza un Cliente para venta por APK
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_language"></param>
        /// <param name="as_name"></param>
        /// <param name="as_surName"></param>
        /// <param name="as_email"></param>
        /// <param name="ad_birthDate"></param>
        /// <param name="as_ci"></param>
        /// <param name="ai_channel"></param>
        /// <param name="ai_documentTypeId"></param>
        /// <param name="as_direction"></param>
        /// <param name="as_cellPhone"></param>
        /// <param name="ai_companyCode"></param>
        /// <returns></returns>
        public static Return fns_insertUpdateClient(IConfiguration ao_config, string as_language,
          string as_name, string as_surName, string as_email, DateTime ad_birthDate, string as_ci, int ai_channel, int ai_documentTypeId, string as_direction,
          string as_cellPhone, int ai_companyCode, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_insertUpdateClient";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_idioma: " + (as_language == null ? "NULL" : as_language.Trim()) +
                                  " || as_name: " + as_name.ToString()+
                                  " || as_surName: " + as_surName.ToString() +
                                  " || as_email: " + as_email.ToString() +
                                  " || ad_birthDate: " + ad_birthDate.ToString() +
                                  " || as_ci: " + as_ci.ToString() +
                                  " || ai_channel: " + ai_channel.ToString() +
                                  " || ai_documentTypeId: " + ai_documentTypeId.ToString() +
                                  " || as_direction: " + as_direction.ToString() +
                                  " || as_cellPhone: " + as_cellPhone.ToString() +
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
                lo_command.CommandText = "`"+ as_key + "`.`IU_CLIENT`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PST_NAME".ToLower(), as_name.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_SURNAME".ToLower(), as_surName.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_EMAIL".ToLower(), as_email.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_CI".ToLower(), as_ci.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_CHANNEL".ToLower(), ai_channel).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_DOCUMENTTYPEID".ToLower(), ai_documentTypeId).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_DIRECTION".ToLower(), as_direction.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_CELLPHONE".ToLower(), as_cellPhone.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PIN_COMPANYCODE".ToLower(), ai_companyCode).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PDT_BIRTHDATE".ToLower(), ad_birthDate).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_LANGAGE".ToLower(), ls_language.Trim()).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se pudo registrar el Usuario";
                    return lo_retorno;
                }

                lo_retorno.correctProcess = true;

                lo_retorno.value = System.Text.Json.JsonSerializer.Deserialize<List<Client>>(JsonConvert.SerializeObject(lo_dataSet.Tables[0]));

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
        /// Retorna los típos de Identificación para el Clinte
        /// </summary>
        /// <param name="ao_config"></param>
        /// <returns></returns>
        public static Return fns_identificationType(IConfiguration ao_config)
        {
            Return lo_retorno = new Return();
            lo_retorno.correctProcess = true;

            List<IdentificationType> ls_list = new List<IdentificationType>();
            IdentificationType lo_type = new IdentificationType();

            try
            {
                lo_type.CODE = Convert.ToInt32(ao_config["IdentificationType:Cedula"]);
            }
            catch
            {
                lo_type.CODE = 5;
            }

            lo_type.TYPE = "Cédula";


            ls_list.Add(lo_type);

            lo_type = new IdentificationType();

            try
            {
                lo_type.CODE = Convert.ToInt32(ao_config["IdentificationType:RUC"]);
            }
            catch
            {
                lo_type.CODE = 4;
            }

            lo_type.TYPE = "RUC";


            ls_list.Add(lo_type);

            lo_type = new IdentificationType();

            try
            {
                lo_type.CODE = Convert.ToInt32(ao_config["IdentificationType:Pasaporte"]);
            }
            catch
            {
                lo_type.CODE = 6;
            }

            lo_type.TYPE = "Pasaporte";


            ls_list.Add(lo_type);

            lo_type = new IdentificationType();

            try
            {
                lo_type.CODE = Convert.ToInt32(ao_config["IdentificationType:Exterior"]);
            }
            catch
            {
                lo_type.CODE = 8;
            }

            lo_type.TYPE = "Identificación del Exterior";


            ls_list.Add(lo_type);

            lo_retorno.value = ls_list;

            return lo_retorno;
        }

    }
}