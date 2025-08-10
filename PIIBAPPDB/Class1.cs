using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;

namespace PIIBAPPDB
{
    internal class DataAccess
    {
        // Nueva cadena de conexión para la base de datos Guayaquil
        static string strConn = "Data Source=192.168.43.78;Initial Catalog=Guayaquil;User ID=sa;Password=P@ssw0rd";
        public static SqlConnection conn = new SqlConnection(strConn);

        public static SqlConnection getConn()
        {
            return conn;
        }

        public static SqlCommand getComm(string strComm)
        {
            SqlCommand comm = new SqlCommand(strComm, conn);
            return comm;
        }
    }
}
