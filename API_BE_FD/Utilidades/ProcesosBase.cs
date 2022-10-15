using API_BE_HF.Utilidades;
using Microsoft.Extensions.Configuration;
using MySql;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace API_BE_HF.Utilidades
{
    public class ProcesosBase
    {

        /// <summary>
        /// Procesa funciones con retorno RETURNS SETOF refcursor 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ae_command"></param>
        /// <param name="ae_conexion"></param>
        /// <param name="ab_cerrarConeion"></param>
        /// <param name="ai_codigoUsuario"></param>
        /// <returns></returns>
        public static DataSet procesaCommand(IConfiguration ao_config, MySqlCommand ae_command, MySqlConnection ae_conexion,
            bool ab_cerrarConeion, int ai_codigoUsuario, long al_idEmpresa, string as_key)
        {
            #region Identidicador del Método
            String ls_nombreFuncion = "procesaCommand";
            String ls_parametros = "";
            String ls_idioma = "";
            #endregion 

            MySqlTransaction transaction = null;
            DataSet lo_dataSet = new DataSet();

            try
            {

                if (ae_command == null || ae_conexion == null)
                    return null;

                ae_command.Connection = ae_conexion;

                if (ae_conexion.State != ConnectionState.Open)
                    ae_conexion.Open();

                transaction = ae_conexion.BeginTransaction();
                ae_command.Transaction = transaction;


              //  MySqlDataReader dr_cursores = ae_command.ExecuteReader();

                 
                using (MySqlDataAdapter sda = new MySqlDataAdapter(ae_command))
                {
                    sda.Fill(lo_dataSet);
                }

                transaction.Commit();

                if (ab_cerrarConeion)
                    ae_conexion.Close();

                return lo_dataSet;
            }
            catch (Exception lo_excepcion)
            {
                if (transaction != null) transaction.Rollback();

                if(as_key == null || as_key.Trim().Length <= 0)
                {
                    Core.Dalc.writeLogInFile("ERROR : " +
                                     " | MSM: No se Reconoce la Base de Datos" );
                }

                if(!ae_command.CommandText.Contains("iu_log"))
                    Utilidad.fn_excepcion(ao_config, ls_idioma, ls_nombreFuncion, ls_parametros, lo_excepcion, true, al_idEmpresa, as_key);
                else
                {
                    Core.Dalc.writeLogInFile("ERROR : " +
                                     " | MSM: " + ae_command.Parameters["PST_LOG"].Value +
                                     " | Method: " + ae_command.Parameters["PST_METHOD"].Value +
                                     " | Parameters: " + ae_command.Parameters["PST_PARAMETERS"].Value);

                    Core.Dalc.writeLogInFile("ERROR : " +
                                      " | MSM: " + lo_excepcion.Message +
                                      " | Source: " + lo_excepcion.Source +
                                      " | StackTrace: " + lo_excepcion.StackTrace);
                }
                return null;
            }
            finally
            {
                ae_command.Dispose();
                if (ab_cerrarConeion && ae_conexion != null && ae_conexion.State != ConnectionState.Closed)
                    ae_conexion.Close();

            }

        }

    }
}
