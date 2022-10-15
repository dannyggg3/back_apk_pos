using API_BE_HF.Models;
using API_BE_HF.Utilidades;
using API_BE_HF.WebSockets;
using API_BE_HF.MQTT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using CryptSharp;


namespace API_BE_HF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccessController : ControllerBase
    {
        private IConfiguration _config;

        private ChatRoomHandler _soketChat { get; set; }
        public AccessController(IConfiguration config, ChatRoomHandler handler)
        {
            _config = config;
            _soketChat = handler;
           // MQTT.SeteaManejadorHat(_soketChat);
        }


        [HttpPost("Multimedia")]
        public ActionResult<Return> Multimedia()
        {
            return Core.Dalc.fn_multimedia(_config);
        }

        /// <summary>
        /// Autenticación de Usuario mediante Usuario y clave
        /// </summary>
        /// <param name="ao_autentica"></param>
        /// <returns></returns>
        [HttpPost("Autentica")]
        public ActionResult<Return> Acceso(UserAuthentication   ao_autentica)
        {

            Return lo_usuario = AutenticaUsuario(ao_autentica);
            Return lo_retorno;
            if (lo_usuario != null && lo_usuario.correctProcess)
            {
                var lv_token = GenerarJSONWebToken((AuthenticatedUser)lo_usuario.value);

                lo_retorno = new Return();
                lo_retorno.correctProcess = true;
                lo_retorno.value = lo_usuario.value;
                 
                return lo_retorno;
            }

            lo_retorno = lo_usuario;
            return lo_retorno;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        private Return AutenticaUsuario(UserAuthentication   ao_usuario)
        {
            Return lo_retorno;

            try
            {

                /*string salt = BlowfishCrypter.Blowfish.GenerateSalt(
                        new CrypterOptions()
                        {
                        {CrypterOption.Variant,BlowfishCrypterVariant.Corrected },
                        {CrypterOption.Rounds,10 }
                        });*/

                 
                lo_retorno = Core.Dalc.fns_login(_config, ao_usuario.Language ?? "", ao_usuario.Login, ao_usuario.Password, ao_usuario.Device, ao_usuario.VersionAPK, ao_usuario.key);

                return lo_retorno;
            }
            catch(Exception err)
            {
                lo_retorno = new Return();
                lo_retorno.correctProcess = false;
                lo_retorno.value = "Error: No se pudo Procesar | "+err.Message;
                return lo_retorno;
            }
        }

        /// <summary>
        /// Genera Tocken de acceso 
        /// </summary>
        /// <param name="ao_usuario"></param>
        /// <returns></returns>
        [ApiExplorerSettings(IgnoreApi = true)]
        private string GenerarJSONWebToken(AuthenticatedUser ao_usuario)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credenciales = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, ao_usuario.name),
                new Claim(JwtRegisteredClaimNames.Email, (ao_usuario.name??"").Trim().Length <= 0 ? "facturas@facdataec.net" : ao_usuario.name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Issuer"],
                    claims,
                    expires: DateTime.Now.AddDays(1), //Fecha de Expiración
                    signingCredentials: credenciales
                );

            var encodeToken = new JwtSecurityTokenHandler().WriteToken(token);
            return encodeToken;
        }
         
    }
}