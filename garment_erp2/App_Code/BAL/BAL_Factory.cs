using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;


public class BAL_Factory
{
    public BAL_Factory()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();

    public DataTable selectallnyfacyid(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fcyid", objfcy.Fcyid);

            dt = obj.SelectByPara("IU_Factoryname", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Factoryname", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable getallcurrency(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_currencyname", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    
    public void IU_Factory(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@fcyid", objfcy.Fcyid);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@factoryname", objfcy.Factoryname);
            para[3] = objPara.GetPara("@productioncapacity", objfcy.Productioncapacity);
            para[4] = objPara.GetPara("@productionplan", objfcy.Productionplan);
            para[5] = objPara.GetPara("@portofdischarge1", objfcy.Departureport1);
            para[6] = objPara.GetPara("@portofdischarge2", objfcy.Departureport2);
            para[7] = objPara.GetPara("@portofdischarge3", objfcy.Departureport3);

            obj.IUD("IU_Factoryname", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void IU_Currency(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@currencyid", objfcy.Currencyid);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@currencyname",objfcy.Currencyname);

            obj.IUD("IU_currencyname", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Deletebyid(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@fcyid", objfcy.Fcyid);
            para[1] = objPara.GetPara("@mode", mode);

            obj.IUD("IU_Factoryname", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Deletebyid_currency(string mode, BO_Add_Factory objfcy)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@currencyid", objfcy.Currencyid);
            para[1] = objPara.GetPara("@mode", mode);

            obj.IUD("IU_currencyname", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
}

