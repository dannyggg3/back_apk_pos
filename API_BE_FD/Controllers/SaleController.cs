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
    public class SaleController : ControllerBase
    {
        private IConfiguration _config;

        public SaleController(IConfiguration config)
        {
            _config = config;
        }


        [HttpPost("InsertTransaction")]
        public ActionResult<Return> fns_insertProductsIntoSale(ME_Transaction ae_inputMessage)
        {
            return Core.Dalc.fns_insertProductsIntoSale(_config, ae_inputMessage.userCode,
                                                        ae_inputMessage.clientCode, ae_inputMessage.customerDefaultCode,
                                                        ae_inputMessage.invoice, 
                                                        ae_inputMessage.boxUserCode, ae_inputMessage.storeCode,
                                                        ae_inputMessage.companyCode, ae_inputMessage.boxCode,
                                                        ae_inputMessage.products, ae_inputMessage.language,
                                                        ae_inputMessage.key);
        }

        [HttpPost("activeTransaction")]
        public ActionResult<Return> fns_activeTransaction(ME_FilterActiveTransaction ae_inputMessage)
        {
            return Core.Dalc.fns_activeTransaction(_config, ae_inputMessage.code,
                                                        ae_inputMessage.userCode,
                                                        ae_inputMessage.storeCode,
                                                        ae_inputMessage.boxCode, 
                                                        ae_inputMessage.language,
                                                        ae_inputMessage.tokenized,
                                                        ae_inputMessage.key,
                                                        "");
        }

        [HttpPost("deleteTransaction")]
        public ActionResult<Return> deleteTransaction(ME_FilterActiveTransaction ae_inputMessage)
        {
            return Core.Dalc.fns_deleteSale(_config, ae_inputMessage.userCode,
                                                        ae_inputMessage.storeCode,
                                                        ae_inputMessage.boxCode,
                                                        ae_inputMessage.language,
                                                        ae_inputMessage.key);
        }

        [HttpPost("validatePayTransaction")]
        public ActionResult<Return> fns_validatePayTransaction(ME_LogActiveTransaction ae_inputMessage)
        {
            return Core.Dalc.fns_validatePayTransaction(_config, ae_inputMessage.codeTransaction,
                                                        ae_inputMessage.userCode,
                                                        ae_inputMessage.transactionActive,
                                                        ae_inputMessage.language,
                                                        ae_inputMessage.key);
        }

        [HttpPost("insertLogPayTransaction")]
        public ActionResult<Return> fns_insertLogPayTransaction(ME_InsertLogActiveTransaction ae_inputMessage)
        {
            return Core.Dalc.fns_insertLogPayTransaction(_config, ae_inputMessage.codeTransaction,
                                                        ae_inputMessage.userCode,
                                                        ae_inputMessage.boxCode,
                                                        ae_inputMessage.storeCode,
                                                        ae_inputMessage.transactionActive,
                                                        ae_inputMessage.log,
                                                        ae_inputMessage.methodPayment,
                                                        ae_inputMessage.methodPaymentCode,
                                                        ae_inputMessage.codeTransactionHistory,
                                                        ae_inputMessage.language,
                                                        ae_inputMessage.key);
        }

        [HttpPost("reportSales")]
        public ActionResult<Return> fns_reportSales(ME_FilterRepor ae_inputMessage)
        {
            return Core.Dalc.fns_reportSales(_config, ae_inputMessage.starDate,
                                                        ae_inputMessage.endDate,
                                                        ae_inputMessage.filterClient,
                                                        ae_inputMessage.filterInvoice,
                                                        ae_inputMessage.language,
                                                        ae_inputMessage.key);
        }

        
    }
}
