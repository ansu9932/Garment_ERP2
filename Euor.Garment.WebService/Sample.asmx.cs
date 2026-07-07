using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Diagnostics;

namespace Euor.Garment.WebService
{
    /// <summary>
    /// Summary description for Service1
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class Service1 : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public DataTable GetTable(string SPName, System.Data.SqlClient.SqlParameter[] para, Boolean ispara)
        {
            DataSet ds = new DataSet();
            using (SqlCommand cmd = GetCommand())
            {
                cmd.CommandText = SPName.ToString();

                if (ispara)
                {
                    cmd.Parameters.AddRange(para);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                try
                {
                    da.Fill(ds);
                    if (null != ds && ds.Tables.Count > 0)
                        return ds.Tables[0];
                    else
                        return null;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public SqlCommand GetCommand()
        {
            string connString = string.Empty;
            SqlConnection conn = new SqlConnection(@"Data Source=192.168.1.21;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro1;Password=euro");
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();

            }
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandTimeout = 1000;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            return cmd;
        }
        [WebMethod]
        public void GETCONNECTION()
        {

            //proc.StartInfo.FileName = @"Data Source=192.168.1.21;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro1;Password=euro";
            System.Diagnostics.ProcessStartInfo startInfo = new ProcessStartInfo();
            System.Diagnostics.Process pStart = new Process();
            startInfo = new ProcessStartInfo(@"Data Source=192.168.1.21;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro1;Password=euro"); //System.Diagnostics.ProcessStartInfo("C:\Inetpub\wwwroot\KPIMi\Annotation Editor\Annotation_Console.exe")
            //startInfo.Arguments = strServerName & "-" & strPrimaryKey & "-" & txtStart.Text
            //startInfo.UseShellExecute = False;

            pStart.StartInfo = startInfo;
            pStart.Start();

        }
    }
}
