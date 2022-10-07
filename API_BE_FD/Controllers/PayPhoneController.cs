using Microsoft.AspNetCore.Mvc;
using API_BE_HF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace API_BE_HF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayPhoneController : Controller
    {
        private IConfiguration _config;

        public PayPhoneController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("receivePayData")]
        public ActionResult<MS_PayPhone> receivePayData(ME_PayPhone ae_inputMessage)
        {
            return Core.PayPhoneCore.receivePayData(_config, ae_inputMessage);
        }
    }
}
