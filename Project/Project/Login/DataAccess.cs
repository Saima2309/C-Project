using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Login
{ 
    static class DataAccess
    {
        static string _connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\Project\Database.mdf;Integrated Security=True;Connect Timeout=30";

       
        public static DataTable GetData(string query)
        {
            try 
            {
                var con = new SqlConnection(_connectionstring);
                con.Open();

                var cmd = new SqlCommand(query, con);
                var adp = new SqlDataAdapter(cmd);

                var ds = new DataSet();
                adp.Fill(ds);

                return ds.Tables[0];

            }
            catch(Exception ex)
            {
                return null;
            }

        }
        public static bool ExecuteData(string query)
        {
            try
            {
                var con = new SqlConnection(_connectionstring);
                con.Open();

                var cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static SqlDataReader GetCombo(String query)
        {
            var con = new SqlConnection(_connectionstring);
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd = new SqlCommand(query, con);
            SqlDataReader sdr = cmd.ExecuteReader();
            return sdr;
        }
    }
}
