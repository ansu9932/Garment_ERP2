using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.SqlClient;


public class IGG_Bal_Master
{
    BAL_GetPara objpara = new BAL_GetPara();
    public IGG_Bal_Master()
    {

    }
    public void UpdateProductionDt(string mode, DateTime _productionstartingdate, DateTime _handoverdate,Int32 _poid,Int32 _Planningid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        para[0] = objpara.GetPara("@mode", mode);
        para[1] = objpara.GetPara("@productionstartingdate", _productionstartingdate);
        para[2] = objpara.GetPara("@handoverdate", _handoverdate);
        para[3] = objpara.GetPara("@poid", _poid);
        para[4] = objpara.GetPara("@planningid", _Planningid);

        try
        {
            dal.IUD("IU_IGGDemo", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateSampleRequisitionID(string mode, Int32 _SampleID, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        para[0] = objpara.GetPara("@mode", mode);
        para[1] = objpara.GetPara("@sampleid", _SampleID);
        para[2] = objpara.GetPara("@requisitionid", _id);
        
        try
        {
            dal.IUD("IU_IGGDemo", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetSampleRequisitionSheetbyid(string mode, Int32 _ID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@requisitionid", _ID);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CHECKFABRICREFExistOrNo(string mode, string _FabRef)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@NEWETFNO1", _FabRef);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetProductListByItemCode(string mode, Int32 _ItemCode)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@itemcode", _ItemCode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Bind_IGGStyleNoList(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Bind_GhqStyleNoList(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            
            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SearchGetProductListbyFABRef(string mode, string _iggfabref)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@iggfabref", _iggfabref);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SearchGetProductListbyIGGStyleno(string mode, string _IGGStyleno)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@iggstyleno", _IGGStyleno);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SearchGetProductListbyGHQStyleno(string mode, string _GHQStyleno)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@ghqstyleno", _GHQStyleno);
            
            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SearchGetProductListbyDateWise(string mode, string _From, string _To)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@from", _From);
            Para[2] = objpara.GetPara("@to", _To);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_Register_Product(string mode, IGGBO_Master obj)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        para[0] = objpara.GetPara("@mode", mode);
        para[1] = objpara.GetPara("@entrydatetime", obj.Datetime);
        para[2] = objpara.GetPara("@itemdescription", obj.Itemdescription);
        para[3] = objpara.GetPara("@iggfabref", obj.Iggfabref);
        para[4] = objpara.GetPara("@ghqstyleno", obj.Ghqstyleno);
        para[5] = objpara.GetPara("@iggstyleno", obj.Iggstyleno);
        para[6] = objpara.GetPara("@IGGSubcategoryid", obj.Subcategoryid);
        para[7] = objpara.GetPara("@regid", obj.Regid);
        para[8] = objpara.GetPara("@colorid", obj.COLORID);
        para[9] = objpara.GetPara("@ProductID", obj.ProductID);

        try
        {
            dal.IUD("IU_IGGDemo", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Master_Category(string mode,IGGBO_Master obj)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        para[0] = objpara.GetPara("@mode", mode);
        para[1] = objpara.GetPara("@CategoryName", obj.Categoryname);
        para[2] = objpara.GetPara("@Datetime", obj.Datetime);
        para[3] = objpara.GetPara("@regid", obj.Regid);

        try
        {
            dal.IUD("IU_IGGDemo", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_SubcategoryList(string mode, IGGBO_Master obj)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        para[0] = objpara.GetPara("@mode", mode);
        para[1] = objpara.GetPara("@SubCategoryName", obj.Subcategoryname);
        para[2] = objpara.GetPara("@IGGCategoryId", obj.CategoryId);
        para[3] = objpara.GetPara("@Datetime", obj.Datetime);
        para[4] = objpara.GetPara("@regid", obj.Regid);

        try
        {
            dal.IUD("IU_IGGDemo", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetProductListFirst(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetProductList(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetMasterProduct(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetCategoryListIGG(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SIZEBREAKDOWNBYBOOKNO(string mode, Int32 Bookno)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@STYLEORDERID", Bookno);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckGetSubCategoryListbyCategoryID(string mode, Int32 _ID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@IGGCategoryId", _ID);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckGetCategoryListIGG(string mode,string _Categoryname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@categoryname", _Categoryname);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckGetSubCategoryListIGG(string mode, string _SubCategoryname, Int32 _CategoryID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@IGGCategoryId", _CategoryID);
            Para[2] = objpara.GetPara("@Subcategoryname", _SubCategoryname);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSubCategoryListIGG(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_IGGDemo", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
}

