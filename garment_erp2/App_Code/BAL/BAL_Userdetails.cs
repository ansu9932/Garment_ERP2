using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;


public class BAL_Userdetails
{
    public BAL_Userdetails()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();

    public DataTable searchusername(string mode, string _username)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@username", _username);

            dt = obj.SelectByPara("IU_Registrationxx", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable getroldetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Registrationxx", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable getusername(string mode, BO_Add_Userdetails objuser)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", objuser.RegID);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable menuright(string mode, Int32 _roleid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@roleid", _roleid);

            dt = obj.SelectByPara("BindDDL2", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable selectall_grvdetails(string mode, BO_Add_Userdetails objuser)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", objuser.IPaddress);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable selectall(string mode, BO_Add_Userdetails objuser)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IUD_UserDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }

    public void insert(string mode, BO_Add_Userdetails objuser)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@regid", objuser.RegID);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@isactive", objuser.IsActive);
            para[3] = objPara.GetPara("@logged", objuser.Logged);
            para[4] = objPara.GetPara("@logintime", objuser.LoginTime);
            para[5] = objPara.GetPara("@ipaddress", objuser.IPaddress);

            obj.IUD("IUD_UserDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void insert_registration(string mode, BO_Add_Regi  objuser)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fname", objuser.Fname);
            para[2] = objPara.GetPara("@lname", objuser.Lname);
            para[3] = objPara.GetPara("@companyid", objuser.CompanyID);
            para[4] = objPara.GetPara("@roleid", objuser.RoleID);
            para[5] = objPara.GetPara("@department", objuser.Department);
            para[6] = objPara.GetPara("@username", objuser.UserName);
            para[7] = objPara.GetPara("@password", objuser.Password);
            para[8] = objPara.GetPara("@fcyid", objuser.FactoryID);

            obj.IUD("IU_Registrationxx", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void update(string mode, BO_Add_Userdetails objuser)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@regid", objuser.RegID);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@isactive", objuser.IsActive);
            para[3] = objPara.GetPara("@logged", objuser.Logged);
              
            obj.IUD("IUD_UserDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

}

