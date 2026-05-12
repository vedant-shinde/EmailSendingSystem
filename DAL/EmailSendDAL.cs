using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class EmailSendDAL
    {
        public List<EmailSendModel> EmailNames()
        {
            String str = @"Data Source=LAPTOP-H80OGAMT\SQLEXPRESS;Initial Catalog=OfficeTasks;Integrated Security=true";
            SqlConnection con = new SqlConnection(str);
            SqlCommand cmd = new SqlCommand("BindEmailSend", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            List<EmailSendModel> sp = new List<EmailSendModel>();
            foreach (DataRow item in dt.Rows)
            {
                sp.Add(new EmailSendModel()
                {
                    Id = Convert.ToInt32(item["Id"]),
                    Sname = item["Sname"].ToString(),
                });
            }
            return sp;
        }

        public string GetEmailById(int id)
        {
            String str = @"Data Source=LAPTOP-H80OGAMT\SQLEXPRESS;Initial Catalog=OfficeTasks;Integrated Security=true";
            SqlConnection con = new SqlConnection(str);
            con.Open();
            SqlCommand cmd = new SqlCommand("GetEmailById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id",id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            string email = dt.Rows[0]["EmailAdd"].ToString();
            return email;
        }
    }
}
