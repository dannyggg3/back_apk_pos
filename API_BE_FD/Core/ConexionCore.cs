using Microsoft.Extensions.Configuration;
using MySql;
using MySql.Data.MySqlClient;
using System;

namespace API_BE_HF.Core
{
    public static partial class Dalc
    {
         
        public static string dameConexionBDD(IConfiguration _config)
        {

            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
            builder.Server = _config.GetSection("ConexionDB:Host").Value.ToString();
            builder.Database = _config.GetSection("ConexionDB:DataSource").Value.ToString();
            try
            {
                builder.Port = Convert.ToUInt32(_config.GetSection("ConexionDB:Puerto").Value.ToString());
            }
            catch (Exception)
            {
                builder.Port = 3306;
            }

            builder.UserID = _config.GetSection("ConexionDB:Usuario").Value.ToString();
            builder.PersistSecurityInfo = true;
            if (_config.GetSection("ConexionDB:Clave").Value.ToString().Trim().Length > 0)
                builder.Password = _config.GetSection("ConexionDB:Clave").Value.ToString();

            UInt32 li_timeOut = 250;
            try
            {
                li_timeOut = Convert.ToUInt32(_config.GetSection("ConexionDB:TimeOut").Value.ToString());
            }
            catch
            {
                li_timeOut = 250;
            }

           // builder.ConnectionTimeout = li_timeOut;
            //Console.WriteLine(builder.ConnectionString);

            return builder.ConnectionString;
        }

    }
}
