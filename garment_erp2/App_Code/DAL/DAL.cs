using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;

public class DAL
{
    SqlConnection conn;

   
    public DAL()
    {
        try
        {
            string connString = string.Empty;

            //198.38.83.36
            //conn = new SqlConnection(@"Data Source=192.168.1.101  ;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro;Password=euro");

            //conn = new SqlConnection(@"Data Source=SERVEREURO\SQLEXPRESS;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro1;Password=euro1");
            //conn = new SqlConnection(@"Data Source=SERVEREURO\SQLEXPRESS;Initial Catalog=eurotrouser;Integrated Security=True"); 

            // conn = new SqlConnection(@"Data Source=192.168.2.21\sqlexpress;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro");
            // conn = new SqlConnection(@"Data Source=192.168.2.21\sqlexpress;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro");
            conn = new SqlConnection(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            // conn = new SqlConnection(@"Data Source=ERP-PC\ERP;Initial Catalog=te2;Persist Security Info=True;User ID=euro;Password=euro");
            //conn = new SqlConnection(@"Data Source=EUROSERVER\SQLEXPRESS;Initial Catalog=te25thapril;User ID=euro");

            // conn = new SqlConnection(@"Data Source = JUNED-PC; Initial Catalog = te; Integrated Security = True;");

            //conn = new SqlConnection(@"Data Source=SOHEL-PC;Initial Catalog=indiadb;Integrated Security=True;");
            //Data Source=SOHEL-PC;Initial Catalog=TEMP;Integrated Security=True
            // India Factory 

          // conn = new SqlConnection(@"Data Source=192.168.1.101\SQLEXPRESS2;Initial Catalog=indiadb;Persist Security Info=True;User ID=euro1;Password=euro123");
           // conn = new SqlConnection(@"Data Source=PRAKASH\SQLEXPRESS2;Initial Catalog=indiadb;Persist Security Info=True;User ID=euro1;Password=euro123");
            //conn = new SqlConnection(@"Data Source=SOHEL-PC;Initial Catalog=indiadb;Persist Security Info=True;User ID=euro;Password=euro");
            //conn = new SqlConnection(@"Data Source=SOHEL-PC;Initial Catalog=indiadb;Persist Security Info=True;");


            //conn = new SqlConnection(@"Data Source=SOHELPC\SQLEXPRESS;Initial Catalog=test1;Persist Security Info=True;User ID=euro;Password=euro");

            //conn = new SqlConnection(@"Data Source=SOHELPC\SQLEXPRESS;Initial Catalog=test1;Integrated Security=True;");

            //conn = new SqlConnection(@"Data Source=SOHEL-PC\SQLEXPRESS2;Initial Catalog=test2;Integrated Security=True;");

            // ugf db connection
            //conn = new SqlConnection(@"Data Source=192.168.1.21\SQLEXPRESS;Initial Catalog=te;Persist Security Info=True;User ID=euro1;Password=euro1");

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            conn.Open();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetTable(string SPName, SqlParameter[] para, Boolean ispara)
    {
        DataTable dt = new DataTable();

        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        if (ispara)
            cmd.Parameters.AddRange(para);
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        try
        {
            da.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }
    public DataTable GetTable1(string SPName)
    {
        DataTable dt = new DataTable();
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();
        SqlDataAdapter da = new SqlDataAdapter(cmd);

        try
        {
            da.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public DataTable SelectByPara1(string SPName, SqlParameter[] para)
    {
        DataTable dt = new DataTable();
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();
        cmd.Parameters.AddRange(para);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            return dt;
        }
        catch (Exception e)
        {
            throw e;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }
    public DataTable SelectByPara(string SPName, SqlParameter[] para)
    {
        DataTable dt = new DataTable();
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();
        cmd.Parameters.AddRange(para);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            return dt;
        }
        catch (Exception e)
        {
            throw e;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }
    public SqlCommand GetCommand()
    {
        SqlCommand cmd = new SqlCommand();

        cmd.CommandTimeout = 1000;
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Connection = conn;

        return cmd;
    }

    public void Insert(string SPName, SqlParameter[] para)
    {

        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();
        cmd.Parameters.AddRange(para);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public void UploadExcel(string csvPath)
    {
        try
        {
            SqlDataAdapter da = new SqlDataAdapter("BULK INSERT tbl_student_data FROM '" + csvPath + "' WITH(FIELDTERMINATOR = '|',ROWTERMINATOR = '\n')", conn);
            da.SelectCommand.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
        }
    }

    public void Delete(string SPName, SqlParameter[] para)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public void IUD(string SPName, SqlParameter[] para)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public void Update(string SPName, SqlParameter[] para)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public int Update(string SPName, SqlParameter[] para, int returnIndex)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();
            return int.Parse(cmd.Parameters[returnIndex].Value.ToString());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public long Update(string SPName, SqlParameter[] para, int returnIndex, string islong)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();
            return long.Parse(cmd.Parameters[returnIndex].Value.ToString());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public int Insert(string SPName, SqlParameter[] para, int returnindex)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();
            return int.Parse(cmd.Parameters[returnindex].Value.ToString());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public void Insert(string SPName)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }
    public void OnlyQuery(string Query)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        cmd.CommandText = Query;

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public string InsertS(string SPName, SqlParameter[] para, int returnindex)
    {
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        cmd.Parameters.AddRange(para);

        try
        {
            cmd.ExecuteNonQuery();
            return cmd.Parameters[returnindex].Value.ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            conn.Close();
            cmd.Dispose();
        }
    }
    public DataSet GetDataSet(string SPName, SqlParameter para, Boolean ispara)
    {
        DataSet ds = new DataSet();


        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        if (ispara)
        {
            cmd.Parameters.Add(para);
        }

        SqlDataAdapter da = new SqlDataAdapter(cmd);

        try
        {
            da.Fill(ds);
            return ds;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }


    }
    public DataSet GetDataSet(string SPName, SqlParameter[] para, Boolean ispara)
    {
        DataSet ds = new DataSet();
        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        if (ispara)
        {
            cmd.Parameters.AddRange(para);
        }
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        try
        {
            da.Fill(ds);
            return ds;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

    public DataTable GetTable(string SPName, SqlParameter para, Boolean ispara)
    {
        DataTable dt = new DataTable();

        SqlCommand cmd = GetCommand();
        cmd.CommandText = SPName.ToString();

        if (ispara)
        {
            cmd.Parameters.Add(para);
        }

        SqlDataAdapter da = new SqlDataAdapter(cmd);

        try
        {
            da.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            conn.Close();
            cmd.Dispose();
        }
    }

}
