using API_BE_HF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_BE_HF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientController : ControllerBase
    {
        private IConfiguration _config;

        public ClientController(IConfiguration config)
        {
            _config = config;
        }


        [HttpPost("Client")]
        public ActionResult<Return>Client(ME_Client ae_inputMessage)
        {
            return Core.Dalc.fns_cliente(_config, ae_inputMessage.name, ae_inputMessage.ci, ae_inputMessage.channel, 
                                        ae_inputMessage.companyCode, 
                                        ae_inputMessage.language,
                                        ae_inputMessage.key);
        }

        [HttpPost("InsertUpdateClient")]
        public ActionResult<Return> fns_insertUpdateClient(ME_IU_Client ae_inputMessage)
        {
            return Core.Dalc.fns_insertUpdateClient(_config, ae_inputMessage.language, ae_inputMessage.name, ae_inputMessage.surName, 
                                                    ae_inputMessage.email, ae_inputMessage.birthDate, ae_inputMessage.ci, 
                                                    ae_inputMessage.channel, ae_inputMessage.documentTypeId, ae_inputMessage.direction, 
                                                    ae_inputMessage.cellPhone, ae_inputMessage.companyCode, ae_inputMessage.key);
        }

        [HttpPost("IdentificationType")]
        public ActionResult<Return> fns_identificationType()
        {
            return Core.Dalc.fns_identificationType(_config);
        }
    }
}
