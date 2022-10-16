using System;
using System.Collections.Generic;

namespace API_BE_HF.Models
{

    #region Empresa

    /// <summary>
    /// Parametros de entrada para Listar las empresas
    /// </summary>
    public class ME_Empresa
    {
        /// <summary>
        /// Codigo de usuario logueado
        /// </summary>
        public long CodigoUsuario { get; set; }
        /// <summary>
        /// Nombre de la Empresa
        /// </summary>
        public string Empresa { get; set; }
        /// <summary>
        /// Registros activos o Inactivos
        /// </summary>
        public bool EstaActivo { get; set; }
        /// <summary>
        /// Idioma con el que se este trabajando
        /// </summary>
        public string Idioma { get; set; }
    }


    public class Empresa
    {
        public string Idioma { get; set; }
        public long CodigoUsuario { get; set; }
        public long Codigo { get; set; }
        public string Nombre { get; set; }
        public bool EstaActivo { get; set; }
        public int CadaCuantosVienes { get; set; }
        public bool CadaFinDeMes { get; set; }
        public long CodigoPefilDefectoUsuario { get; set; }
    }

    public class MS_Empresa
    {
        public long CODIGO { get; set; }
        public string NOMBRE { get; set; }
        public bool ESTAACTIVO { get; set; }
        public DateTime CREADO { get; set; }
        public DateTime MODIFICADO { get; set; }
        public int CADA_VIERNES { get; set; }
        public long PERFIL_DEFECTO_USUARIO { get; set; }
        public bool CORTE_FIN_MES { get; set; }
    }
    #endregion

    #region Idioma
    public class ME_Idioma
    {
        /// <summary>
        /// Codigo de usaurio Logueado
        /// </summary>
        public long CodigoUsuario { get; set; }
        /// <summary>
        /// Codigo de Empresa del usuario logueado
        /// </summary>
        public long CodigoEmpresa { get; set; }
        /// <summary>
        /// Codigo de Usuario a Modificar o 0 para crear un nuevo
        /// </summary>
        public string Calve { get; set; }
        public string TextoEspaniol { get; set; }
        public string TextoIngles { get; set; }
        public bool ParaWeb { get; set; }
        public bool ParaVentas { get; set; }
        public string Idioma { get; set; }
    }

    public class MB_idioma
    {
        /// <summary>
        /// Codigo de usaurio Logueado
        /// </summary>
        public long CodigoUsuario { get; set; }
        /// <summary>
        /// Codigo de Empresa del usuario logueado
        /// </summary>
        public long CodigoEmpresa { get; set; }
        /// <summary>
        /// Codigo de Usuario a Modificar o 0 para crear un nuevo
        /// </summary>
        public bool CodigoParaWeb { get; set; }
        public bool ParaFuerzaVentas { get; set; }
        /// <summary>
        /// Idioma en el que se este trabajando
        /// </summary>
        public string Idioma { get; set; }
    }

    public class MB_idiomas
    {

        /// <summary>
        /// Codigo de Empresa del usuario logueado
        /// </summary>
        public long CodigoEmpresa { get; set; }

    }

    public class MS_Idioma
    {
        public string CLAVE { get; set; }
        public string VALOR { get; set; }
    }
    public class MS_Idiomas
    {
        public string CODIGO { get; set; }
        public string NOMBRE { get; set; }
        public string DEFAULT { get; set; }

    }

    #endregion

    #region MQTT
    public class MS_MQTT
    {
        public string Codigo { get; set; }
        public string Mensaje { get; set; }
        public string Origen { get; set; }
    }


    public class MS_MQTTMensaje
    {
        public object Mensaje { get; set; }
        public string Topico { get; set; }
    }

    #endregion

    #region Sistema
    /// <summary>
    /// Descripción: Tabla que almacena los usuarios para para conexión y generación de Token
    /// Creación: 14/04/2020
    /// Plantilla Npgsql
    /// </summary>
    public class ObjetoUsuarioGeneraTocken
    {
        public int id { get; set; }
        public int companyCode { get; set; }
        public string name { get; set; }
        public string email { get; set; }
    }


    /// <summary>
    /// Objeto para Autenticar el usuario
    /// </summary>
    public class UserAuthentication
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Language { get; set; }
        public string VersionAPK { get; set; }
        public string Device { get; set; }
        public string key { get; set; }
    }

    public class UserApiModel
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }

    public class CustomerFinal
    {
        public int idConsumerFinal { get; set; }
        public int typeDniConsumerFinal { get; set; }
        public String dniConsumerFinal { get; set; }

        public CustomerFinal()
        {

        }
    }
    /// <summary>
    /// Entidad Usuario
    /// </summary>
    public class AuthenticatedUser
    {
        public int code { get; set; }
        public int storeCode { get; set; }
        public string codeDesClave { get; set; }
        public string storeName { get; set; }
        public string name { get; set; }
        public string userName { get; set; }
        public bool isActive { get; set; }
        public string email { get; set; }
        public string token { get; set; }
        public int boxUserCode { get; set; }
        public int boxCode { get; set; }
        public string boxNumber { get; set; }
        public int businessTypeCode { get; set; }
        public int businessCode { get; set; }
        public String businessType { get; set; }
        public String businessTypeImage { get; set; }
        public String businessTypeBackground { get; set; }
        public int companyCode { get; set; }
        public int channel { get; set; }
        public DateTime HoursOfTokenValidity { get; set; }
        public String serverAPI { get; set; }

        public CustomerFinal customerFinal { get; set; }
        public List<PaymentType> paymentType { get; set; }

        public String urlPayPhone { get; set; }
        public int PayPhoneCode { get; set; }
        public AuthenticatedUser()
        {

        }

    }


    /// <summary>
    /// Retorno de los Servicos
    /// </summary>
    public class Return
    {
        /// <summary>
        /// Si el proceso es correcto posee un valor de True de lo contrario False y en la variable retorno posee la descripción del error
        /// </summary>
        public bool correctProcess { get; set; }

        /// <summary>
        /// Retorna los objetos dependiendo del servicio y en caso de haber error retona el texto del mismo
        /// </summary>
        public object value { get; set; }

        public Return()
        {
            //msm = "";
            correctProcess = false;
        }

    }

    public class ColorReturn
    {

        public string PrimaryColor { get; set; }
        public string SecondaryColor { get; set; }
        public string TitleColor { get; set; }
        public string SubTitleColor { get; set; }
        public string ButtoTextColor { get; set; }
        public string UrlImgBusiness { get; set; }
        public string UrlImgDefault { get; set; }
        public string UrlImgProducts { get; set; }
        public string RegistrationUrl { get; set; }
        public string UrlImage { get; set; }


        public ColorReturn()
        {
            //msm = "";
            PrimaryColor = "#0cc6de";
            SecondaryColor = "#19313d";
            TitleColor = "#fff";
            SubTitleColor = "#fff";
            ButtoTextColor = "#fff";
        }

    }



    #endregion


    #region Client
    public class ME_Client
    {
        public string name { get; set; }
        public string ci { get; set; }
        public int channel { get; set; }
        public int companyCode { get; set; }
        public string language { get; set; }
        public string key { get; set; }
    }

    public class ME_IU_Client
    {
        public string name { get; set; }
        public string surName { get; set; }
        public string email { get; set; }
        public string ci { get; set; }
        public int documentTypeId { get; set; }
        public DateTime birthDate { get; set; }
        public string direction { get; set; }
        public string cellPhone { get; set; }
        public int channel { get; set; }
        public int companyCode { get; set; }
        public string language { get; set; }
        public string key { get; set; }
    }
    #endregion

    #region Product

    public class ME_StoreCode
    {
        public int storeCode { get; set; }
        public String language { get; set; }
        public String key { get; set; }

    }

    public class ME_TacCode
    {
        public int company { get; set; }
        public String language { get; set; }
        public String key { get; set; }

    }

    public class ME_FilterActiveTransaction
    {
        public int code { get; set; }
        public int userCode { get; set; }
        public int storeCode { get; set; }
        public int boxCode { get; set; }
        public bool tokenized { get; set; }
        public String language { get; set; }
        public String key { get; set; }


    }

    public class ME_FilterProduct
    {
        public string filter { get; set; }
        public int storeCode { get; set; }
        public int businessCode { get; set; }  //id_bsn_un 
        public int company { get; set; }  //idEmpresa
        public int numberOfRecords { get; set; }
        public int startIn { get; set; }
        public String language { get; set; }
        public String key { get; set; }

    }

    public class ME_InsertProduct
    {
        public string language { get; set; }
        public int code { get; set; }
        public Int64 ean { get; set; }
        public string name { get; set; }
        public string shortDetail { get; set; }
        public string description { get; set; }
        public int businessCode { get; set; }
        public int categoryCode { get; set; }
        public decimal price { get; set; }
        public decimal stock { get; set; }
        public bool requestPrice { get; set; }
        public int codeTax { get; set; }
        public string key { get; set; }

    }

    public class ME_Product
    {
        public int code { get; set; }
        public decimal amount { get; set; }
        public decimal price { get; set; }
        public string name { get; set; }
        public Int64 barCode { get; set; }
        public String language { get; set; }

    }

    public class ME_Transaction
    {
        public int userCode { get; set; }
        public int clientCode { get; set; }
        public int customerDefaultCode { get; set; }
        public String invoice { get; set; }
        public int boxUserCode { get; set; }
        public int storeCode { get; set; }
        public int companyCode { get; set; }
        public int boxCode { get; set; }
        public List<ME_Product> products { get; set; }
        public String language { get; set; }
        public String key { get; set; }

    }

    #endregion

    #region Sale

    public class TransactionFinish
    {
        public bool finalized { get; set; }
        public string message { get; set; }
    }

    public class PaymentType
    {
        public int CODE { get; set; }
        public string PAYMENTTYPE { get; set; }
    }
    public class ME_LogActiveTransaction
    {
        public int codeTransaction { get; set; }
        public int userCode { get; set; }
        public bool transactionActive { get; set; }
        public String language { get; set; }
        public String key { get; set; }

    }

    public class ME_InsertLogActiveTransaction
    {
        public int codeTransaction { get; set; }
        public int userCode { get; set; }
        public int boxCode { get; set; }
        public int storeCode { get; set; }
        public bool transactionActive { get; set; }
        public string log { get; set; }
        public int methodPaymentCode { get; set; }
        public string methodPayment { get; set; }
        public int codeTransactionHistory { get; set; }
        public String language { get; set; }
        public String key { get; set; }

    }

    public class ME_FilterRepor
    {
        public DateTime starDate { get; set; }
        public DateTime endDate { get; set; }
        public String filterClient { get; set; }
        public String filterInvoice { get; set; }
        public String key { get; set; }
        public String language { get; set; }

    }
    #endregion

    #region PayPhone

    public class ME_PayPhone
    {
        public int Amount { get; set; }
        public string AuthorizationCode { get; set; }
        public string ClientTransactionId { get; set; }
        public int StatusCode { get; set; }
        public String TransactionStatus { get; set; }
        public String StoreId { get; set; }
        public String PhoneNumber { get; set; }
        public String Email { get; set; }
        public String CardType { get; set; }
        public String Bin { get; set; }
        public String DeferredCode { get; set; }
        public String DeferredMessage { get; set; }
        public String Deferred { get; set; }
        public String CardBrandCode { get; set; }
        public String CardBrand { get; set; }
        public String Document { get; set; }
        public String Currency { get; set; }
        public List<ME_PayPhoneTax> Taxes { get; set; }
        public String Reference { get; set; }
        public String AdditionalData { get; set; }
        public String key { get; set; }
    }

    public class ME_PayPhoneTax
    {
        public string Name { get; set; }
        public int Amount { get; set; }
        public int Value { get; set; }
        public int Tax { get; set; }
    }

    public class MS_PayPhone
    {
        public Boolean Response { get; set; }
        public String ErrorCode { get; set; }
    }



    public static class MS_PayPhoneCodeResponse
    {
        //Consumo exitoso
        public static String ProcessOK()
        { return "000"; }

        //Transacción fallida: no se pudo deserializar el objeto
        public static String ConvertError()
        { return "111"; }

        //Transacción fallida: Error genérico.
        public static String OtherError()
        { return "222"; }
    }


    #endregion

}
