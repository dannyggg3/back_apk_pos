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
using System.IO;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using MySql.Data.MySqlClient;

namespace API_BE_HF.Core
{
    public static partial class Dalc
    {

        /// <summary>
        /// Inserta Log en la Base 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_language"></param>
        /// <param name="as_method"></param>
        /// <param name="as_parameters"></param>
        /// <param name="as_log"></param>
        public static void fns_insertLog(IConfiguration ao_config, string as_method, string as_parameters, string as_log, string as_key)
        {
            as_parameters = as_parameters == null ? "" : as_parameters;
            as_log = as_log == null ? "" : as_log;
            as_method = as_method == null ? "" : as_method;

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_insertLog";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_parameters: " + as_parameters.ToString()+
                                  " || as_log: " + as_log.ToString();

            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`IU_LOG`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PST_METHOD".ToLower(), as_method).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_LOG".ToLower(), as_log.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_PARAMETERS".ToLower(), as_parameters.Trim()).Direction = ParameterDirection.Input;

                MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if (lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se pudo registrar";
                    return;
                }
            }
            catch (Exception lo_excepcion)
            {
                //return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, lo_excepcion, true, 0);
                writeLogInFile( "ERROR : " +
                                " | MSM: " + lo_excepcion.Message +  
                                " | Source: " + lo_excepcion.Source +
                                " | StackTrace: " + lo_excepcion.StackTrace);
            }
            finally
            {
                lo_command.Dispose();
            }

        }

        /// <summary>
        /// Escribir un log en un Archivo
        /// </summary>
        /// <param name="as_log"></param>
        public static void writeLogInFile(string as_log)
        {
            // Specify the directory you want to manipulate.
            string basePath = Environment.CurrentDirectory;
            string path = System.IO.Path.Combine(basePath,"Logs");

            try
            {
                // Determine whether the directory exists.
                if (!Directory.Exists(path))
                {
                    // Try to create the directory.
                    DirectoryInfo di = Directory.CreateDirectory(path);
                }

                string ls_file = System.IO.Path.Combine(path, "LogFD_"+ DateTime.Now.ToString("dd-MM-yyyy") + ".txt");
                //Open the File
                StreamWriter sw = new StreamWriter(ls_file, true, Encoding.ASCII);

                //Write out the numbers 1 to 10 on the same line.
                sw.WriteLine("[+]Log ("+ (DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")) + ") | "+as_log);
                
                //close the file
                sw.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("The process failed: {0}", e.ToString());
            }
            finally { }
        }


    }
}