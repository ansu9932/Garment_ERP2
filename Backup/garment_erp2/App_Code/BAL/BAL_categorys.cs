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


public class BAL_categorys
{
    public BAL_categorys()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();


    //deletebysubcategoryid
    public DataTable deletebysubcategoryid(string mode, BO_Add_Categorys objc)
    {
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        SqlParameter[] para = new SqlParameter[2];

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@categoryid", objc.CategoryID);

            dt = dal.SelectByPara("IU_Suppliercategory", para);
            return dt;
        }
        catch (Exception ex)
        { throw ex; }
    }

    public DataTable bindcategory(string mode, BO_Add_Categorys objc)
    {
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        SqlParameter[] para = new SqlParameter[1];

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = dal.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception ex)
        { throw ex; }
    }
    public DataTable deletecategorybyid(string mode, BO_Add_Categorys objc)
    {
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        SqlParameter[] para = new SqlParameter[2];

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", objc.CategoryID);

            dt = dal.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception ex)
        { throw ex; }
    }

    public bool checkifexis_category(string mode, BO_Add_Categorys objc)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@categoryname", objc.CategoryName);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            if (dt.Rows.Count > 0) { return true; } else { return false; }

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insertc(string mode, BO_Add_Categorys objc)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@categoryname", objc.CategoryName);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //subcategorynamebyid
    public DataTable subcategorynamebyid(string mode, BO_Add_Categorys objc)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@categoryid", objc.CategoryID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //searchcategoryname

    public DataTable searchcategoryname(string mode, BO_Add_Categorys objc)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@categoryname", objc.CategoryName);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getcategorys(string mode, BO_Add_Categorys objc)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable inserts(string mode, BO_Add_Categorys objc)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            para[1] = objPara.GetPara("@categoryid", objc.CategoryID);
            para[2] = objPara.GetPara("@subcategoryname", objc.SubCategoryName);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_SampleReqPlan_UpdateTbl(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleinchargeid", objreq.SampleIncharge);
            para[2] = objPara.GetPara("@sampleid", objreq.SampleID);
            para[3] = objPara.GetPara("@status", objreq.Status1);
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleupdatetbl", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetAllData(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[25];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@buyername", objreq.BuyerName);
            para[3] = objPara.GetPara("@buyerreqdate", objreq.BuyerReqDate);
            para[4] = objPara.GetPara("@buyeremref", objreq.BuyerEMRef);
            para[5] = objPara.GetPara("@oldsamplereqno ", objreq.BuyerReqDate);
            para[6] = objPara.GetPara("@sampletype", objreq.BuyerEMRef);
            para[7] = objPara.GetPara("@fabric", objreq.BuyerEMRef);
            para[8] = objPara.GetPara("@color", objreq.BuyerEMRef);
            para[9] = objPara.GetPara("@etno", objreq.BuyerEMRef);
            para[10] = objPara.GetPara("@size", objreq.BuyerEMRef);
            para[11] = objPara.GetPara("@factoryname", objreq.BuyerEMRef);
            para[12] = objPara.GetPara("@searson", objreq.IsActive);
            para[13] = objPara.GetPara("@qty", objreq.IsActive);
            para[14] = objPara.GetPara("@fabricupdate", objreq.IsActive);
            para[15] = objPara.GetPara("@trimsupdate", objreq.IsActive);
            para[16] = objPara.GetPara("@styleupdate", objreq.IsActive);
            para[17] = objPara.GetPara("@fitupdate", objreq.IsActive);
            para[18] = objPara.GetPara("@targetdate", objreq.IsActive);
            para[19] = objPara.GetPara("@plandate", objreq.IsActive);
            para[20] = objPara.GetPara("@remark", objreq.IsActive);
            para[21] = objPara.GetPara("@isactive", objreq.IsActive);
            para[22] = objPara.GetPara("@isplanned", objreq.IsActive);
            para[23] = objPara.GetPara("@fabricupdatedate", objreq.IsActive);
            para[24] = objPara.GetPara("@totalqty", objreq.TotalQty);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public bool checkifexits_subcategoryperid(string mode, BO_Add_Categorys objcate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@categoryid", objcate.CategoryID);
            para[1] = objPara.GetPara("@subcategoryname", objcate.SubCategoryName);
            para[2] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_Suppliercategory", para);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else { return false; }
        }
        catch (Exception exp)
        {
            throw exp;
        }
        return true;

    }
    public bool Checkifexits(string mode, BO_Add_Regi objreg)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@username", objreg.UserName);
            para[1] = objPara.GetPara("@isactive", objreg.IsActive);
            para[2] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_Registrationxx", para);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else { return false; }
        }
        catch (Exception exp)
        {
            throw exp;
        }
        return true;

    }
}


