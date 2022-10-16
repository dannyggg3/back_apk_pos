using System;
using System.Collections.Generic;

namespace API_BE_HF.Models
{
    public class IdentificationType
    {
        public long CODE { get; set; }
        public string TYPE { get; set; }
    }
    public class Client
    {
        public long CODE { get; set; }
        public string NAME { get; set; }
        public string SURNAME { get; set; }
        public string PROFILEIMAGE { get; set; }
        public long DOCUMENTTYPEID { get; set; }
        public string ID { get; set; }
        public string DIRECTION { get; set; }
        public DateTime BIRTHDATE { get; set; }
        public string EMAIL { get; set; }
        public string CELLPHONE { get; set; }

        public Client()
        {

        }

    }

    public class Tax    {
         
        public long CODETXA { get; set; }
        public decimal PORCTAXA { get; set; }
        public string DESCRIPTIONTXA { get; set; }

        public Tax()
        {

        }

    }

    public class Product
    {
        public long ID { get; set; }
        public string NAME { get; set; }
        public long EAN { get; set; }
        public decimal PRICE { get; set; }
        public decimal STOCK { get; set; }
        public long CATEGORYCODE { get; set; }
        public decimal SALEPRICE { get; set; }
        public string IMAGE { get; set; }
        public string SHORTDETAILS { get; set; }
        public string DESCRIPTION { get; set; }
         
        public Boolean REQUESTPRICE { get; set; }
        public long CODETAXA { get; set; }
        public decimal PORCTAXA { get; set; }
        public string DESCRIPTIONTAXA { get; set; }


        public int REQUESTPRICE_TEM
        {
            get { return REQUESTPRICE?1:0; }   // get method
            set { REQUESTPRICE = value == 1; }  // set method
        }

        public Product()
        {

        }

    }

    public class Category
    {
        public long CODE { get; set; }
        public string NAME { get; set; } 
        public string GROUP { get; set; }
        public long GROUPCODE { get; set; }
        public Category()
        {

        }

    }


    public class ProductTransaction
    {
    
        public Decimal QUANTITY { get; set; }

        public ProductTransactionEntity product { get; set; }

        public ProductTransaction()
        {

        }

    }


    public class ProductTransactionEntity
    {
        public long CODE { get; set; } /*iD TRANSACCION */
        public long ID { get; set; }  /*Id de producto*/
        public string NAME { get; set; }
        public string EAN { get; set; }
        public Decimal PRICE { get; set; }
        public decimal SALEPRICE { get; set; }
        public string IMAGE { get; set; }
        public string SHORTDETAILS { get; set; }
        public string DESCRIPTION { get; set; }
        public Decimal QUANTITY { get; set; }


        public ProductTransactionEntity()
        {

        }

    }


    public class Transaction
    {
        public long CODE { get; set; }
        public Int64 CLIENTCODE { get; set; }
        public string CLIENTNAME { get; set; }
        public string CLIENTSURNAME { get; set; }
        public string CLIENTID { get; set; }
        public string INVOICE { get; set; }
        public long BOXUSERCODE { get; set; }
        public long CLIENTDEFAULTCODE { get; set; }
        public long CLIENTDEFAULTTYPEID { get; set; }
        public string CLIENTDEFAULTID { get; set; }
        public List<ProductTransaction> products { get; set; }
        public string TOKENPP { get; set; }  //Token PayPhone
        public string totalInvoices { get; set; }  //Token PayPhone


        public Transaction()
        {

        }

    }

    public class HeaderActiveTransaction
    {
        public Int64 CODE { get; set; }
        public Int64 USERCODE { get; set; }
        public Int64 CLIENTCODE { get; set; }
        public Int64 USERBOXCODE { get; set; }
        public Int64 BOXCODE { get; set; }
        public Int64 STORECODE { get; set; }
        public Int64 CUSTOMERCODE { get; set; }
        public String TOKENPP { get; set; }


        public HeaderActiveTransaction()
        {

        }

    }

    public class TransactionPay
    {
        public String clientTransactionId { get; set; }
        public Int64 transactionId { get; set; }
        public String document { get; set; }
        public String currency { get; set; }
        public String reference { get; set; }
        public String phoneNumber { get; set; }
        public String email { get; set; } 
        public String message { get; set; }
        public int amount { get; set; }
        public int errorCode { get; set; }
        public int statusCode { get; set; }
        public String transactionStatus { get; set; }



        public TransactionPay()
        {

        }

    }


    public class ReportSales
    {
        public String INVOICE { get; set; }
        public String NAME { get; set; }
        public String DOCUMENT_TYPE { get; set; }
        public String DOCUMENT_ID { get; set; }
        public String DATE { get; set; }
        public decimal TOTAL { get; set; }
        public String ACCESS_KEY { get; set; }
          

        public ReportSales()
        {

        }

    }

    public class OtherTransactionPay
    {
        public String method { get; set; }
        public int amount { get; set; }
        public Boolean finish{ get; set; }


        public OtherTransactionPay()
        {

        }

    }

    public class MS_PayPhoneResponseConfirm
    {
        public string email { get; set; }
        public string cardType { get; set; }
        public string bin { get; set; }
        public string lastDigits { get; set; }
        public string deferredCode { get; set; }
        public bool deferred { get; set; }
        public string cardBrand { get; set; }
        public int amount { get; set; }
        public string clientTransactionId { get; set; }
        public string phoneNumber { get; set; }
        public int statusCode { get; set; }
        public string transactionStatus { get; set; }
        public string authorizationCode { get; set; }
        public int messageCode { get; set; }
        public Int64 transactionId { get; set; }
        public string document { get; set; }
        public string currency { get; set; }
        public string storeName { get; set; }
        public string date { get; set; }
        public string regionIso { get; set; }
        public string transactionType { get; set; }
        public string reference { get; set; }
        public string message { get; set; }
        public int errorCode { get; set; }

    }

}
