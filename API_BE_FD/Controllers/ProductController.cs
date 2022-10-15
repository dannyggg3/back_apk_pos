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
    public class ProductController : ControllerBase
    {
        private IConfiguration _config;

        public ProductController(IConfiguration config)
        {
            _config = config;
        }


        [HttpPost("Product")]
        public ActionResult<Return> fns_product(ME_FilterProduct ae_inputMessage)
        {
            return Core.Dalc.fns_product(_config, ae_inputMessage.filter, ae_inputMessage.company, ae_inputMessage.storeCode, ae_inputMessage.businessCode, ae_inputMessage.numberOfRecords, ae_inputMessage.startIn, ae_inputMessage.language, ae_inputMessage.key);
        }


        [HttpPost("insertUpdateProduct")]
        public ActionResult<Return> fns_insertUpdateProduct(ME_InsertProduct ae_inputMessage)
        {
            return Core.Dalc.fns_insertUpdateProduct(_config, ae_inputMessage.language, ae_inputMessage.code, 
                                ae_inputMessage.ean, ae_inputMessage.name, ae_inputMessage.shortDetail, ae_inputMessage.description,
                                ae_inputMessage.businessCode, ae_inputMessage.categoryCode, ae_inputMessage.price, ae_inputMessage.stock, 
                                ae_inputMessage.requestPrice, ae_inputMessage.codeTax, ae_inputMessage.key);
        }

        [HttpPost("category")]
        public ActionResult<Return> fns_category(ME_StoreCode ae_inputMessage)
        {
            return Core.Dalc.fns_category(_config, ae_inputMessage.language, ae_inputMessage.storeCode, ae_inputMessage.key);
        }

        [HttpPost("tax")]
        public ActionResult<Return> fns_tax(ME_TacCode ae_inputMessage)
        {
            return Core.Dalc.fns_tax(_config, ae_inputMessage.company, ae_inputMessage.language, ae_inputMessage.key);
        }
    }
}
