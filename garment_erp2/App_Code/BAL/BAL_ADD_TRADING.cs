using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data;



public class BAL_ADD_TRADING
{
    BAL_GetPara ObjPara = new BAL_GetPara();
    public BAL_ADD_TRADING()
    {

    }
    public void Insert_BuyingTermsListbyTradingID(string _mode, Int32 _tradingitemid, Int32 _tradid, Int32 _regid, DateTime _datetime)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradingbuyingtermsid", _tradingitemid);
        Para[2] = ObjPara.GetPara("@tradid", _tradid);
        Para[3] = ObjPara.GetPara("@regid", _regid);
        Para[4] = ObjPara.GetPara("@datetime", _datetime);

        dal.IUD("IU_Trading", Para);

    }

    public void InsertMastertradinglist(string _mode, Int32 _tradingitemid, string _type, Int32 _donumber, Int32 _regid, DateTime _datetime)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradingitemlist", _tradingitemid);
        Para[2] = ObjPara.GetPara("@type", _type);
        Para[3] = ObjPara.GetPara("@donumber", _donumber);
        Para[4] = ObjPara.GetPara("@regid", _regid);
        Para[5] = ObjPara.GetPara("@entrydatetime", _datetime);

        dal.IUD("IU_Trading", Para);

    }

    public void Insert_buyingTermsAndCondition(string _mode, BO_ADD_TRADING objtr)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@paymentterms", objtr.Buyingtermsandcondition);
        Para[2] = ObjPara.GetPara("@datetime", objtr.Datetime);
        Para[3] = ObjPara.GetPara("@regid", objtr.Regid);

        dal.IUD("IU_Trading", Para);

    }

    public void Insert_TradingSupplier(string _mode, BO_ADD_TRADING objtr)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@suppliername", objtr.Tradingsupplier);
        Para[2] = ObjPara.GetPara("@datetime", objtr.Datetime);
        Para[3] = ObjPara.GetPara("@regid", objtr.Regid);

        dal.IUD("IU_Trading", Para);

    }
    public DataTable gettradingsupplierdetails(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);

        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }
    public DataTable gettradingbuyingterms(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);

        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }
    public DataTable getsamplesummary(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = ObjPara.GetPara("@mode", mode);
            para[1] = ObjPara.GetPara("@from", _from);
            para[2] = ObjPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_Trading", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_PRODUCTNAME(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }
    public DataTable getitemlistbyzero(string _mode, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", _regid);
        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }
    public DataTable getalldetailsbymasterid(string _mode, Int32 _tradid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@masterid", _tradid);
        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }

    public DataTable GETTRADINGDETAILSBYUNAPPROVEDBYID(string _mode, Int32 _tradid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@TRADID", _tradid);
        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }
    public DataTable BIND_BRANDNAME(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        dt = dal.GetTable("IU_Trading", Para, true);
        return dt;
    }
    public void insert_item(string _mode, BO_ADD_TRADING objtrad)
    {
        SqlParameter[] Para = new SqlParameter[26];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objtrad.Datetime);
        Para[2] = ObjPara.GetPara("@color", objtrad.Color);
        Para[3] = ObjPara.GetPara("@size", objtrad.Size);
        Para[4] = ObjPara.GetPara("@qty", objtrad.Qty);
        Para[5] = ObjPara.GetPara("@buyingprice", objtrad.Buyingprice);
        Para[6] = ObjPara.GetPara("@sellingprice", objtrad.Sellingprice);
        Para[7] = ObjPara.GetPara("@totalamt", objtrad.Ttlamt);
        Para[8] = ObjPara.GetPara("@regid", objtrad.Regid);
        Para[9] = ObjPara.GetPara("@lastupdatedate", objtrad.Lastupdatedate);
        Para[10] = ObjPara.GetPara("@itemdescription", objtrad.Itemdescription);
        Para[11] = ObjPara.GetPara("@tradid", objtrad.Tradingid);
        Para[12] = ObjPara.GetPara("@buyingcurrencyid", objtrad.Buyingcurrencyid);
        Para[13] = ObjPara.GetPara("@sellingcurrencyid", objtrad.Sellingcurrencyid);
        Para[14] = ObjPara.GetPara("@uom", objtrad.Uom);

        Para[15] = ObjPara.GetPara("@supplierdeleverydate", objtrad.Supplierdeleverydate);
        Para[16] = ObjPara.GetPara("@buyingshipmode", objtrad.Buyingshipmode);
        Para[17] = ObjPara.GetPara("@tradingbuyingtermsid", objtrad.Tradingbuyingtermsid);
        Para[18] = ObjPara.GetPara("@supplierintodate", objtrad.Supplierintodate);

        Para[19] = ObjPara.GetPara("@sellingpaymenttermsid", objtrad.Sellingpaymenttermsid);
        Para[20] = ObjPara.GetPara("@sellingdeleverydate", objtrad.Sellingdeleverydate);
        Para[21] = ObjPara.GetPara("@sellingsihpmode", objtrad.Sellingsihpmode);
        Para[22] = ObjPara.GetPara("@sellingintodate", objtrad.Sellingintodate);

        Para[23] = ObjPara.GetPara("@supplierid", objtrad.Supplierid);
        Para[24] = ObjPara.GetPara("@shipmode", objtrad.Shpmode);
        Para[25] = ObjPara.GetPara("@portofdischarge", objtrad.Portofdischarge);

        //Para[23] = ObjPara.GetPara("@donumber", objtrad.Donumber);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void insert_brandname(string _mode, BO_ADD_TRADING objtrad)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objtrad.Datetime);
        Para[2] = ObjPara.GetPara("@companyname", objtrad.Master_brandid);
        Para[3] = ObjPara.GetPara("@brandname", objtrad.Productid);
        Para[4] = ObjPara.GetPara("@regid", objtrad.Status);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert(string _mode, BO_ADD_TRADING objtrad)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objtrad.Datetime);
        Para[2] = ObjPara.GetPara("@master_brandid", objtrad.Master_brandid);
        Para[3] = ObjPara.GetPara("@productionid", objtrad.Productid);
        Para[4] = ObjPara.GetPara("@status", objtrad.Status);
        Para[5] = ObjPara.GetPara("@Generalterms", objtrad.Generateinstruction);
        Para[6] = ObjPara.GetPara("@PackingInstruction", objtrad.Packinginstruction);
        Para[7] = ObjPara.GetPara("@SpecialInstruction", objtrad.Specialinstruction);


        try
        {
            dt = dal.SelectByPara("IU_Trading", Para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updatetradingnumber(string _mode, BO_ADD_TRADING objtrad)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradid", objtrad.Tradingid);
        Para[2] = ObjPara.GetPara("@regid", objtrad.Regid);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateMasterID(string _mode, Int32 _masterid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@masterid", _masterid);
        
        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updatetradingconfirmation_admin11(string _mode, Int32 _tradingitemlist, decimal _sellingprice, decimal _buyingprice, Int32 _SellingCurr)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradingitemlist", _tradingitemlist);
        Para[2] = ObjPara.GetPara("@sellingprice", _sellingprice);
        Para[3] = ObjPara.GetPara("@buyingprice", _buyingprice);
        Para[4] = ObjPara.GetPara("@sellingcurrencyid", _SellingCurr);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updatetradingconfirmation_admin11(string _mode, Int32 _tradingitemlist, decimal _sellingprice, decimal _buyingprice, Int32 _SellingCurr,DateTime _supplierdeleverydate,DateTime _supplierintodate)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradingitemlist", _tradingitemlist);
        Para[2] = ObjPara.GetPara("@sellingprice", _sellingprice);
        Para[3] = ObjPara.GetPara("@buyingprice", _buyingprice);
        Para[4] = ObjPara.GetPara("@sellingcurrencyid", _SellingCurr);
        Para[5] = ObjPara.GetPara("@supplierdeleverydate", _supplierdeleverydate);
        Para[6] = ObjPara.GetPara("@supplierintodate", _supplierintodate);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void updatetradingconfirmation_admin1(string _mode, Int32 _tradingitemlist, decimal _sellingprice, decimal _buyingprice,Int32 _SellingCurr)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradingitemlist", _tradingitemlist);
        Para[2] = ObjPara.GetPara("@sellingprice", _sellingprice);
        Para[3] = ObjPara.GetPara("@buyingprice", _buyingprice);
        Para[4] = ObjPara.GetPara("@sellingcurrencyid", _SellingCurr);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updatetradingconfirmation_admin(string _mode, BO_ADD_TRADING objtrad)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tradid", objtrad.Tradingid);
        Para[2] = ObjPara.GetPara("@confirmdatetime", objtrad.Confirdatetime);
        Para[3] = ObjPara.GetPara("@confirmedusername", objtrad.Confirmusername);

        try
        {
            dal.IUD("IU_Trading", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
}

