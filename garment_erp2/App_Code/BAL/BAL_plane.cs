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


public class BAL_plane
{
    public BAL_plane()
    {

    }

    BAL_GetPara objPara = new BAL_GetPara();


    public DataTable getcommentbysampleid(string mode,Int32 ID)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", ID);
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable Daily_report_Sample(string mode)
    {

        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("searchinchargedept", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Bind_Searson(string mode)
    {

        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable etnopendingbyid(string mode, BO_Add_PlanReq objplan)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objplan.RegID);
            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Bind_Grid_ADMIN(string mode, BO_Add_PlanReq objplan)
    {

        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_BuyerProfile", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Bind_Grid(string mode, BO_Add_PlanReq objplan)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objplan.RegID);
            dt = obj.SelectByPara("IU_BuyerProfile", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Bind_Grid1(string mode, BO_Add_PlanReq objplan)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objplan.RegID);
            dt = obj.SelectByPara("IU_Registrationxx", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable IU_SampleReqPlna(string mode, BO_Add_PlanReq objplan)
    {

        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@buyername",  objplan.BuyerName);
            para[1] = objPara.GetPara("@brandname", objplan.BrandName);
            para[2] = objPara.GetPara("@mode", mode);
            para[3] = objPara.GetPara("@address", objplan.Address);
            para[4] = objPara.GetPara("@mobileno", objplan.MobileNO);
            para[5] = objPara.GetPara("@emailid", objplan.EmailID);
            para[6] = objPara.GetPara("@countryname", objplan.CountryName);
            para[7] = objPara.GetPara("@regid", objplan.RegID );
            dt = obj.SelectByPara("IU_BuyerProfile", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
     
    }
    public DataTable IU_SampleReqPlna1(string mode, BO_Add_PlanReq objplan)
    {

        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@buyername", objplan.BuyerName);
            para[1] = objPara.GetPara("@brandname", objplan.BrandName);
            para[2] = objPara.GetPara("@mode", mode);
            para[3] = objPara.GetPara("@address", objplan.Address);
            para[4] = objPara.GetPara("@mobileno", objplan.MobileNO);
            para[5] = objPara.GetPara("@emailid", objplan.EmailID);
            para[6] = objPara.GetPara("@countryname", objplan.CountryName);
            para[7] = objPara.GetPara("@buyerid", objplan.RegID);
            dt = obj.SelectByPara("IU_BuyerProfile", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
}

