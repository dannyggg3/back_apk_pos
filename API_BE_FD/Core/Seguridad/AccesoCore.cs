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
        /// Devuelve los paremtros para configuracion de Multimedia
        /// </summary>
        /// <param name="ao_config"></param>
        /// <returns></returns>
        public static Return fn_multimedia(IConfiguration ao_config)
        {
            #region Identidicador del Método
            String ls_nombreFuncion = "fn_multimedia";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK");
            String ls_idioma = "ES";
            #endregion

            Return ms_retorno = new Return();
            ms_retorno.correctProcess = true;
            try
            {
                ColorReturn ms_colores = new ColorReturn();
                try
                {
                    ms_colores.PrimaryColor = ao_config["Parametros:colorPrimario"].ToString().Trim();
                }
                catch  
                {
                     
                }

                try
                {
                    ms_colores.SecondaryColor = ao_config["Parametros:colorSecundario"].ToString().Trim();
                }
                catch 
                {

                }

                try
                {
                    ms_colores.TitleColor = ao_config["Parametros:colorTitulo"].ToString().Trim();
                }
                catch
                {

                }

                try
                {
                    ms_colores.SubTitleColor = ao_config["Parametros:colorSubTitulo"].ToString().Trim();
                }
                catch
                {

                }

                try
                {
                    ms_colores.ButtoTextColor = ao_config["Parametros:colorTextBotones"].ToString().Trim();
                }
                catch
                {

                }

                try
                {
                    ms_colores.UrlImgBusiness = ao_config["Parametros:urlImgEmpresa"].ToString().Trim();
                }
                catch
                {

                }

                try
                {
                    ms_colores.UrlImgDefault = ao_config["Parametros:urlImgDefault"].ToString().Trim();
                }
                catch
                {

                }

                try
                {
                    ms_colores.UrlImgProducts = ao_config["Parametros:urlImgProducts"].ToString().Trim();
                }
                catch
                {

                }

                try
                {
                    ms_colores.RegistrationUrl = ao_config["Parametros:registrationUrl"].ToString();
                }
                catch
                {
                    ms_colores.RegistrationUrl = "https://www.facdata.net/";
                }

                try
                {
                    ms_colores.UrlImage = ao_config["Parametros:urlImg"].ToString();
                }
                catch
                {
                    ms_colores.UrlImage = "https://www.facdata.net/";
                }

                ms_retorno.value = ms_colores;

                return ms_retorno;
            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_idioma, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, "");
            }
        }

        /// <summary>
        /// Metodo para validar el Aceeso de Usuario 
        /// </summary>
        /// <param name="ao_config"></param>
        /// <param name="as_idioma"></param>
        /// <param name="as_login"></param>
        /// <param name="ls_clave"></param>
        /// <param name="ls_idDispositivo"></param>
        /// <param name="ls_versionAPK"></param>
        /// <returns></returns>
        public static Return fns_login(IConfiguration ao_config, string as_idioma,
           string as_login, string ls_clave, string ls_idDispositivo, string ls_versionAPK, string as_key)
        {

            #region Identidicador del Método
            String ls_nombreFuncion = "fns_login";
            String ls_parametros = "IConfiguration: " + (ao_config == null ? " NULL " : "OK") +
                                  " || as_idioma: " + (as_idioma == null ? "NULL" : as_idioma.Trim()) +
                                  " || as_login: " + as_login.ToString();
            String ls_idioma = (as_idioma == null || as_idioma.Trim().Length <= 0 ? "ES" : as_idioma);
            #endregion

            MySqlCommand lo_command = new MySqlCommand();
            MySqlConnection lo_conexion = new MySqlConnection(dameConexionBDD(ao_config));

            try
            {
                Return lo_retorno = new Return();
                lo_retorno.correctProcess = false;

                string ls_countryCode = "";

                try
                {
                    ls_countryCode = ao_config["Parametros:Counrty"];
                }
                catch
                {
                    ls_countryCode = "";
                }

                lo_command.Connection = lo_conexion;
                lo_command.CommandText = "`"+ as_key + "`.`SEL_AUTENTICATION`".ToLower();
                lo_command.CommandType = CommandType.StoredProcedure;
                lo_command.Parameters.AddWithValue("PST_USER".ToLower(), as_login.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_PASSWORD".ToLower(), ls_clave.Trim()).Direction = ParameterDirection.Input;
                lo_command.Parameters.AddWithValue("PST_COUNTRY_CODE".ToLower(), ls_countryCode.Trim()).Direction = ParameterDirection.Input;

               // MySqlDataAdapter lo_dataAdapter = new MySqlDataAdapter(lo_command);
                DataSet lo_dataSet = ProcesosBase.procesaCommand(ao_config, lo_command, lo_conexion, true, 0, 0, as_key);

                Utilidad.ColumnasCambioNombre(lo_dataSet, true);

                AuthenticatedUser lo_usuario = new AuthenticatedUser();

                if(lo_dataSet == null || lo_dataSet.Tables.Count <= 0 || lo_dataSet.Tables[0].Rows.Count <= 0)
                {
                    lo_retorno.value = "No se reconoce el Usuario";
                    return lo_retorno;
                }

                bool bl_login = BCrypt.Net.BCrypt.Verify(ls_clave.Trim(), lo_dataSet.Tables[0].Rows[0]["CLAVE"].ToString().Trim());

                if (!bl_login)
                {
                    lo_retorno.value = "La clave no es Correcta";
                    return lo_retorno;
                }

                if (lo_dataSet.Tables[0].Rows[0]["ESTADO"].ToString().Trim() == "0" || lo_dataSet.Tables[0].Rows[0]["ESTADO"].ToString().ToUpper().Trim() == "FALSE")
                {
                    lo_retorno.value = "El Usuario no está Activo, no se puede proceder";
                    return lo_retorno;
                }

                lo_usuario.code = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["ID"].ToString());
                lo_usuario.storeCode = 0;
                lo_usuario.codeDesClave = "";
                lo_usuario.storeName = "";
                
                lo_usuario.storeCode = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["COD_TIENDA"].ToString());
                lo_usuario.codeDesClave = lo_dataSet.Tables[0].Rows[0]["DES_CLAVE"].ToString();
                lo_usuario.storeName = lo_dataSet.Tables[0].Rows[0]["DES_TIENDA"].ToString();

                lo_usuario.email = lo_dataSet.Tables[0].Rows[0]["EMAIL"].ToString();
                lo_usuario.isActive = true;
                lo_usuario.name = lo_dataSet.Tables[0].Rows[0]["NOMBRE"].ToString();
                lo_usuario.userName = lo_dataSet.Tables[0].Rows[0]["CUENTA"].ToString();
                lo_usuario.companyCode = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["COD_EMPRESA"].ToString());

                lo_usuario.boxUserCode = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["CODIGO_USUARIO_CAJA"].ToString());
                lo_usuario.boxCode = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["CODIGO_CAJA"].ToString());
                lo_usuario.businessTypeCode = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["CODIGO_TIPO_NEGOCIO"].ToString());
                lo_usuario.boxNumber = lo_dataSet.Tables[0].Rows[0]["NUMERO_CAJA"].ToString();
                lo_usuario.businessType = lo_dataSet.Tables[0].Rows[0]["TIPO_NEGOCIO"].ToString();
                lo_usuario.businessTypeImage = lo_dataSet.Tables[0].Rows[0]["IMAGEN_LOGO_TNG"].ToString();
                lo_usuario.businessTypeBackground = lo_dataSet.Tables[0].Rows[0]["IMAGEN_FONDO_TNG"].ToString();
                lo_usuario.businessCode = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["BUSINESSCODE"].ToString());

                try
                {
                    lo_usuario.serverAPI = ao_config["Parametros:ServerService"];
                }
                catch
                {
                    lo_usuario.serverAPI = "";
                }

                CustomerFinal lo_customerFinal = new CustomerFinal();
                try
                {
                    lo_customerFinal.idConsumerFinal = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["ID_CONSUMER_FINAL"].ToString());
                }
                catch
                {
                    lo_customerFinal.idConsumerFinal = 0;
                }
                try
                {
                    lo_customerFinal.typeDniConsumerFinal = Convert.ToInt32(lo_dataSet.Tables[0].Rows[0]["TYPE_DNI_CONSUMER_FINAL"].ToString());
                }
                catch
                {
                    lo_customerFinal.typeDniConsumerFinal = 0;
                }

                lo_customerFinal.dniConsumerFinal = lo_dataSet.Tables[0].Rows[0]["DNI_CONSUMER_FINAL"].ToString();

                lo_usuario.customerFinal = lo_customerFinal;



                try
                {
                    lo_usuario.channel = Convert.ToInt32(ao_config["Parametros:CanalCliente"]);
                }
                catch
                {
                    lo_usuario.channel = 0;
                }

                try
                {
                    lo_usuario.urlPayPhone = ao_config["Parametros:urlPayPhone"];
                }
                catch
                {
                    lo_usuario.urlPayPhone = "";
                }

                try
                {
                    lo_usuario.PayPhoneCode = Convert.ToInt32(ao_config["Parametros:idPayPhone"]);
                }
                catch
                {
                    lo_usuario.PayPhoneCode = 0;
                }

                try
                {
                    //Metodos de Pago
                    List<PaymentType> lo_transaction = System.Text.Json.JsonSerializer.Deserialize<List<PaymentType>>(JsonConvert.SerializeObject(lo_dataSet.Tables[1]));
                    lo_usuario.paymentType = lo_transaction;
                }
                catch
                {
                    lo_usuario.paymentType = new List<PaymentType>(); ;
                }

                #region Genera Token
                UserApiModel ao_usuario = new UserApiModel();

                ao_usuario.Name = lo_usuario.name;
                ao_usuario.Email = lo_usuario.email;

                lo_usuario.token = GenerarJSONWebToken(ao_config, ao_usuario);
                lo_retorno.correctProcess = true;
                #endregion

                int li_tiempoHoras = 24;

                try
                {
                    li_tiempoHoras = Convert.ToInt32(ao_config["Jwt:timeHours"]);
                }
                catch
                {
                    li_tiempoHoras = 24;
                }

                lo_usuario.HoursOfTokenValidity = DateTime.Now.AddHours(li_tiempoHoras);

                lo_retorno.value = lo_usuario;


                return lo_retorno;

            }
            catch (Exception lo_excepcion)
            {
                return Utilidad.fn_excepcion(ao_config, ls_idioma, ls_nombreFuncion, ls_parametros, lo_excepcion, true, 0, as_key);
            }
            finally
            {
                lo_command.Dispose();
            }

        }

        private static string GenerarJSONWebToken(IConfiguration ao_config, UserApiModel ao_usuario)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ao_config["Jwt:Key"]));
            var credenciales = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, ao_usuario.Name),
                new Claim(JwtRegisteredClaimNames.Email, ao_usuario.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            int li_tiempoHoras = 24;

            try
            {
                li_tiempoHoras = Convert.ToInt32(ao_config["Jwt:timeHours"]);
            }
            catch  
            {
                li_tiempoHoras = 24;
            }

            var token = new JwtSecurityToken(
                    issuer: ao_config["Jwt:Issuer"],
                    audience: ao_config["Jwt:Issuer"],
                    claims,
                    expires: DateTime.Now.AddHours(li_tiempoHoras), //Fecha de Expiración
                    signingCredentials: credenciales
                );

            var encodeToken = new JwtSecurityTokenHandler().WriteToken(token);
            return encodeToken;
        }


    }
}