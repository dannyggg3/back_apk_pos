using API_BE_HF.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using QRCoder;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using static QRCoder.PayloadGenerator;

namespace API_BE_HF.Utilidades
{
    public static partial class Utilidad
    {

        #region Enumeradores
        public enum Accesos { Venta = 5, Web = 3 }
        public enum OrdenesProceso { TodasLasOrdenes = -9999 }
        public enum RetornoSP { Error = -9999, Ok = -9009 }
        public enum TiposLogs { APP = 1, WS = 2, WEB = 2, Impresion = 21 }

        public static string MSM_NoSePudoProcesar() { return "No se pudo procesar "; }
        public static string VL_Inicio() { return "||FD||"; }

        #endregion


        /// <summary>
        /// Conviente en Mayusclas las columans de la Primera Tabla
        /// </summary>
        /// <param name="ad_dataSet"></param>
        /// <param name="as_mayusculas"></param>
        public static void ColumnasCambioNombre(DataSet ad_dataSet, bool as_mayusculas)
        {
            if (!(ad_dataSet != null && ad_dataSet.Tables != null && ad_dataSet.Tables.Count > 0))
                return;


            foreach (DataColumn item in ad_dataSet.Tables[0].Columns)
            {
                if (as_mayusculas)
                    item.ColumnName = item.ColumnName.ToUpper();
                else
                    item.ColumnName = item.ColumnName.ToLower();
            }
        }

        /// <summary>
        /// Convierte los nombres de las cabeceras en mayuscula y minusculas 
        /// </summary>
        /// <param name="ad_dataTable"></param>
        /// <param name="as_mayusculas"></param>
        public static void ColumnasCambioNombre(DataTable ad_dataTable, bool as_mayusculas)
        {
            if (!(ad_dataTable != null && ad_dataTable.Columns.Count > 0))
                return;

            foreach (DataColumn item in ad_dataTable.Columns)
            {
                if (as_mayusculas)
                    item.ColumnName = item.ColumnName.ToUpper();
                else
                    item.ColumnName = item.ColumnName.ToLower();
            }
        }

        /// <summary>
        /// Valida si la Primara Tabla del Dataset Posee Registros
        /// </summary>
        /// <param name="ad_dataaset"></param>
        /// <returns></returns>
        public static bool DataSetConDatos(DataSet ad_dataaset)
        {

            return (ad_dataaset != null && ad_dataaset.Tables != null && ad_dataaset.Tables.Count > 0 && ad_dataaset.Tables[0].Rows.Count > 0);

        }

        /// <summary>
        /// Valida que el DataTable Posea Datos
        /// </summary>
        /// <param name="ad_dataTable"></param>
        /// <returns></returns>
        public static bool DataTableConDatos(DataTable ad_dataTable)
        {

            return (ad_dataTable != null && ad_dataTable.Rows.Count > 0);

        }

        /// <summary>
        /// Valida si el parametro es nulo o esta vacio 
        /// </summary>
        /// <param name="as_valor"></param>
        /// <returns></returns>
        public static bool EstaVacio(string as_valor)
        {

            return (as_valor == null || as_valor.Trim().Length <= 0);

        }

        /// <summary>
        /// Valida si el parametro de entrada es un Número
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool EsNumero(string as_valor)
        {
            if (as_valor == null || as_valor.Trim().Length <= 0)
                return false;

            return as_valor.All(char.IsNumber);
        }



        /// <summary>
        /// Método Para procesar las Excepciones
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_lenguage"></param>
        /// <param name="as_metodo"></param>
        /// <param name="ao_exception"></param>
        /// <returns></returns>
        public static Return fn_excepcion(IConfiguration ao_config, string as_lenguage, string as_metodo, string as_parametros, Exception ao_exception, 
            bool ab_registrarEnBase, long ai_codigoEmpresa, string as_key)
        {

            String ls_idioma = (EstaVacio(as_lenguage) ? "ES" : as_lenguage);

            Return lo_retorno = new Return();
            lo_retorno.correctProcess = false;


            if (ao_exception == null)
                lo_retorno.value =  "Error: (" + as_metodo.Trim().ToUpper() + ") : Excepción Nula" ;
            else
                lo_retorno.value = "ERROR (" + as_metodo.Trim().ToUpper() + ") : " +
                                    " DATE: " + DateTime.Now.ToString(pr_formatoFechaHora(ao_config)) +
                                    " | MSM: " + ao_exception.Message + (ao_exception.GetType() == typeof(MySqlException) ? " || " + ((MySqlException)ao_exception).Message : "") +
                                    " | Source: " + ao_exception.Source +
                                    " | StackTrace: " + ao_exception.StackTrace; ;

            //Validar si se presenta todo el error  
            bool ab_resgistraTodosLosLogs = false;
            try
            {
                //Registro del error  
                ab_resgistraTodosLosLogs = ao_config.GetSection("Parametros:RegistraTodosLosLogs").Value.ToString().Trim().Equals("1");
            }
            catch
            {
                ab_resgistraTodosLosLogs = false;
            }

            //Validar si se presenta todo el error  
            bool ab_presentaLogReal = false;
            try
            {
                //Registro del error  
                if (ab_registrarEnBase || ab_resgistraTodosLosLogs)
                {
                    try
                    {
                        if (as_key != null && as_key.Trim().Length > 0)
                        {
                            Core.Dalc.fns_insertLog(ao_config, as_metodo.Trim().ToUpper(), as_parametros.Trim().ToUpper(), lo_retorno.value.ToString(), as_key);//fn_registraLog(ao_config, 0, 0, as_metodo, "S/P", lo_retorno.value.ToString());
                        }
                        else
                        {
                            Core.Dalc.writeLogInFile("Error ["+ as_metodo.Trim().ToUpper() + " | Parámetros: "+ as_parametros.Trim().ToUpper() + "] : " +
                                       " | MSM: " + lo_retorno.value.ToString());
                        }
                    }
                    catch (Exception lo_excepcion)
                    {
                        //return Utilidad.fn_excepcion(ao_config, ls_language, ls_nombreFuncion, lo_excepcion, true, 0);
                        Core.Dalc.writeLogInFile("ERROR : " +
                                        " | MSM: " + lo_excepcion.Message +
                                        " | Source: " + lo_excepcion.Source +
                                        " | StackTrace: " + lo_excepcion.StackTrace);
                    }
                }
                ab_presentaLogReal = ao_config.GetSection("Parametros:PresentaLogReal").Value.ToString().Trim().Equals("1");
            }
            catch
            {
                ab_presentaLogReal = false;
            }

            if (!ab_presentaLogReal)
                lo_retorno.value = "Error al Procesar";


            return lo_retorno;
        }


          
        /// <summary>
        /// Formato de Fecha
        /// </summary>
        /// <returns></returns>
        public static string pr_formatoFecha(IConfiguration ao_config)
        {
            try
            {
                return ao_config.GetSection("Formatos:Fecha").Value.ToString();
            }
            catch
            {
                return "dd/MM/yyyy";
            }
        }

        /// <summary>
        /// Formato de Fecha con la Hora
        /// </summary>
        /// <returns></returns>
        public static string pr_formatoFechaHora(IConfiguration ao_config)
        {
            try
            {
                return ao_config.GetSection("Formatos:FechaH").Value.ToString();
            }
            catch
            {
                return "dd/MM/yyyy HH:mm";
            }
        }


        /// <summary>
        /// Devuelve el ZPL de la Etqiueta 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ev_objeto"></param>
        /// <returns></returns>
        public static string ZPLGrupo(IConfiguration ao_config, IHostEnvironment ev_objeto)
        {
            try
            {
                string ls_path = Path.Combine(ev_objeto.ContentRootPath, "Etiqueta", "Etiqueta.prn");

                return System.IO.File.ReadAllText(ls_path);
            }
            catch (Exception err)
            {
                return err.Message;
            }
        }


        /// <summary>
        /// Convierte cualquier objeto en codigo QR
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ev_objeto"></param>
        /// <param name="ai_orden"></param>
        /// <returns></returns>
        public static string GeneraQR(IConfiguration ao_config, IHostEnvironment ev_objeto, object ai_orden, bool ab_incluirImagen)
        {
            try
            {

                // Para ver la imagen directamente en la web se coloca <img src="@String.Format("data:image/jpg;base64,{0}", <retorno del servicio>)">

                string objSerializado = JsonConvert.SerializeObject(ai_orden);

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(objSerializado, QRCodeGenerator.ECCLevel.Q);
                Base64QRCode qrCode = new Base64QRCode(qrCodeData);

                var lv_tipoImagen = Base64QRCode.ImageType.Jpeg;

                string qrCodeImageBase64 = string.Empty;

                if (ab_incluirImagen)
                {
                    try
                    {
                        ab_incluirImagen = ao_config.GetSection("Parametros:ImagenEnQR").Value.ToString().Trim().Equals("1");
                    }
                    catch
                    {
                        ab_incluirImagen = false;
                    }
                }

                if (ab_incluirImagen)
                {
                    string path = Path.Combine(ev_objeto.ContentRootPath, "img", "FDQR.jpg");

                    qrCodeImageBase64 = qrCode.GetGraphic(8,
                                        Color.Black,
                                        Color.White,
                                        (Bitmap)Bitmap.FromFile(path));
                }
                else
                {
                    qrCodeImageBase64 = qrCode.GetGraphic(50,
                                    Color.Black,
                                    Color.White,
                                    true,
                                    lv_tipoImagen);
                }





                return qrCodeImageBase64;
            }
            catch (Exception err)
            {
                return err.Message;
            }
        }

        public static string GeneraQRDString(IConfiguration ao_config, IHostEnvironment ev_objeto, string ai_orden, bool ab_incluirImagen)
        {
            try
            {

                // Para ver la imagen directamente en la web se coloca <img src="@String.Format("data:image/jpg;base64,{0}", <retorno del servicio>)">

                string objSerializado = ai_orden;

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(objSerializado, QRCodeGenerator.ECCLevel.Q);
                Base64QRCode qrCode = new Base64QRCode(qrCodeData);

                var lv_tipoImagen = Base64QRCode.ImageType.Jpeg;

                string qrCodeImageBase64 = string.Empty;


                if (ab_incluirImagen)
                {
                    try
                    {
                        ab_incluirImagen = ao_config.GetSection("Parametros:ImagenEnQR").Value.ToString().Trim().Equals("1");
                    }
                    catch
                    {
                        ab_incluirImagen = false;
                    }
                }

                if (ab_incluirImagen)
                {
                    string path = Path.Combine(ev_objeto.ContentRootPath, "img", "FDQR.jpg");

                    qrCodeImageBase64 = qrCode.GetGraphic(8,
                                        Color.Black,
                                        Color.White,
                                        (Bitmap)Bitmap.FromFile(path));
                }
                else
                {
                    qrCodeImageBase64 = qrCode.GetGraphic(50,
                                    Color.Black,
                                    Color.White,
                                    true,
                                    lv_tipoImagen);
                }





                return qrCodeImageBase64;
            }
            catch (Exception err)
            {
                return err.Message;
            }
        }

        /// <summary>
        /// Genera Codigo QR con una URL
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="ev_objeto"></param>
        /// <param name="ai_orden"></param>
        /// <param name="ab_incluirImagen"></param>
        /// <returns></returns>
        public static string GeneraURLQR(IConfiguration ao_config, IHostEnvironment ev_objeto,
            int ai_orden, bool ab_incluirImagen)
        {
            try
            {

                // Para ver la imagen directamente en la web se coloca <img src="@String.Format("data:image/jpg;base64,{0}", <retorno del servicio>)">

                //con PayloadGenerator
                Url url = new Url(ao_config.GetSection("Parametros:URLPago").Value.ToString() + ai_orden);

                string objSerializado = url.ToString();

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(objSerializado, QRCodeGenerator.ECCLevel.Q);
                Base64QRCode qrCode = new Base64QRCode(qrCodeData);

                var lv_tipoImagen = Base64QRCode.ImageType.Jpeg;
                string qrCodeImageBase64 = string.Empty;

                if (ab_incluirImagen)
                {
                    try
                    {
                        ab_incluirImagen = ao_config.GetSection("Parametros:ImagenEnQR").Value.ToString().Trim().Equals("1");
                    }
                    catch
                    {
                        ab_incluirImagen = false;
                    }
                }

                if (ab_incluirImagen)
                {
                    string path = Path.Combine(ev_objeto.ContentRootPath, "img", "FDQR.jpg");

                    qrCodeImageBase64 = qrCode.GetGraphic(50,
                                        Color.Black,
                                        Color.White,
                                        (Bitmap)Bitmap.FromFile(path));
                }
                else
                {
                    qrCodeImageBase64 = qrCode.GetGraphic(30,
                                   Color.Black,
                                   Color.White,
                                   true,
                                   lv_tipoImagen);
                }

                return qrCodeImageBase64;
            }
            catch (Exception err)
            {
                return err.Message;
            }
        }




        public static string ImagenBase64(string ls_path)
        {
            try
            {
                var lv_imagen = System.IO.File.ReadAllBytes(ls_path);

                return Convert.ToBase64String(lv_imagen);
            }
            catch
            {
                return "dd/MM/yyyy HH:mm";
            }
        }


    }
}
