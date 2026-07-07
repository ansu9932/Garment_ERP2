using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class BAL_ADD_PURCHASEOUTSIDESMPL
{
    public BAL_ADD_PURCHASEOUTSIDESMPL()
    {

    }
    BAL_GetPara ObjGetPara = new BAL_GetPara();
    public void insert_purchaseitem(string _mode, BO_ADD_PURCHASEOUTSIDE objpurchase)
    {
        SqlParameter[] Para = new SqlParameter[21];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            Para[1] = ObjGetPara.GetPara("@purchaseid", objpurchase.PURCHASEID);
            Para[2] = ObjGetPara.GetPara("@master_brandid", objpurchase.MASTER_BRANDID);
            Para[3] = ObjGetPara.GetPara("@datetime", objpurchase.DATETIME);
            Para[4] = ObjGetPara.GetPara("@purchasedate", objpurchase.Purchasedate);
            Para[5] = ObjGetPara.GetPara("@productid", objpurchase.PRODUCTID);
            Para[6] = ObjGetPara.GetPara("@fitname", objpurchase.FITNAME);
            Para[7] = ObjGetPara.GetPara("@fabriccomposition", objpurchase.FBCOMPOSITION);
            Para[8] = ObjGetPara.GetPara("@fabricdetails", objpurchase.FBDETAILS);
            Para[9] = ObjGetPara.GetPara("@qty", objpurchase.QTY);
            Para[10] = ObjGetPara.GetPara("@unitprice", objpurchase.UNITPRICE);
            Para[11] = ObjGetPara.GetPara("@totalvalue", objpurchase.TOTALVALUE);
            Para[12] = ObjGetPara.GetPara("@purchasebywhom", objpurchase.PURCHASEBYWHOME);
            Para[13] = ObjGetPara.GetPara("@regid", objpurchase.REGID);
            Para[14] = ObjGetPara.GetPara("@season", objpurchase.SEASON);
            Para[15] = ObjGetPara.GetPara("@status", objpurchase.STATUS);
            Para[16] = ObjGetPara.GetPara("@passqty", objpurchase.PASSQTY);
            Para[17] = ObjGetPara.GetPara("@isactive", objpurchase.ISACTIVE);
            Para[18] = ObjGetPara.GetPara("@styledetails", objpurchase.Styledetails);
            Para[19] = ObjGetPara.GetPara("@sex", objpurchase.Sex);
            Para[20] = ObjGetPara.GetPara("@color", objpurchase.Color);

            dal.IUD("IU_outsidepurchase", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable purchaseoutsideitemlist(string _mode)
    {
        //
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            dt = dal.GetTable("IU_outsidepurchase", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert(string _mode, BO_ADD_PURCHASEOUTSIDE objpurchase)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            Para[1] = ObjGetPara.GetPara("@master_brandid", objpurchase.MASTER_BRANDID);
            Para[2] = ObjGetPara.GetPara("@datetime", objpurchase.DATETIME);
            Para[3] = ObjGetPara.GetPara("@regid", objpurchase.REGID);

            dt = dal.SelectByPara("IU_outsidepurchase", Para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void updatepurchasenobyzero(string _mode, Int32 _pid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            Para[1] = ObjGetPara.GetPara("@purchaseid", _pid);

            dal.IUD("IU_outsidepurchase", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable purchaseoutsideitemlist_viewbyid(string _mode, Int32 _pid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        try
        {
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            Para[1] = ObjGetPara.GetPara("@purchaseid", _pid);

            dt = dal.GetTable("IU_outsidepurchase", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
}
