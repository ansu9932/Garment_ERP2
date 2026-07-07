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

