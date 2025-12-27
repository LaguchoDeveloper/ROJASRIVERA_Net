using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace webCinestar_webForms_6N_JP.Controllers
{
    public class Db
    {
        SqlConnection cn = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;

        public Db(string cnn)
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings[ cnn ].ConnectionString );
            cmd = new SqlCommand("", cn);
            da = new SqlDataAdapter(cmd);
        }

        internal void Sentencia(string sql)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = sql;
        }

        internal DataTable getDataTable()
        {
            if (cn == null) return null;

            DataTable dt = new DataTable();
            da.Fill(dt);

            if ( dt.Rows.Count == 0 ) return null;

            return dt;
        }

        
    }
}