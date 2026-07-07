using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class bal_add_customer
{
    BAL_GetPara obpara = new BAL_GetPara();

    public bal_add_customer()
    {
        //
    }
    public void UpdateJffInvoiceNumberbyINvoiceno(string _mode, Int32 _invoiceno)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@invoiceno", _invoiceno);
        
        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_ShopInvoice(string _mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] Para = new SqlParameter[24];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@datetime", objacc.Datetime);
        Para[2] = obpara.GetPara("@portofloading", objacc.Portid);
        Para[3] = obpara.GetPara("@portofdestination", objacc.Portofdestination);
        Para[4] = obpara.GetPara("@regid", objacc.Regid);
        Para[5] = obpara.GetPara("@totalqty", objacc.Invoiceqty);
        Para[6] = obpara.GetPara("@totalamt", objacc.Totalamt);
        Para[7] = obpara.GetPara("@AmountInWord", objacc.AmountInWord);
        Para[8] = obpara.GetPara("@TTLGW", objacc.TTLGW);
        Para[9] = obpara.GetPara("@TTLNW", objacc.TTLNW);
        Para[10] = obpara.GetPara("@lastupdateddatetime", DateTime.Now);
        Para[11] = obpara.GetPara("@invoicedate", objacc.Invoicedate1);
        Para[12] = obpara.GetPara("@shipbyon", objacc.Shipbyon);
        Para[13] = obpara.GetPara("@awbno", objacc.Awbno);
        Para[14] = obpara.GetPara("@containerno", objacc.Containernumber);
        Para[15] = obpara.GetPara("@size", objacc.Containersize);
        Para[16] = obpara.GetPara("@voy", objacc.Voy);
        Para[17] = obpara.GetPara("@vessel", objacc.Vessel);
        Para[18] = obpara.GetPara("@remark", objacc.Remark);
        Para[19] = obpara.GetPara("@hscodeid", objacc.Hscodeid);
        Para[20] = obpara.GetPara("@ttlvolumn", objacc.Ttlvolumn);
        Para[21] = obpara.GetPara("@invoicepattern", objacc.Invoicepattern);
        Para[22] = obpara.GetPara("@shipby", objacc.Shipby);
        Para[23] = obpara.GetPara("@paymentid", objacc.Paymentid);

        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Update_Shopinvoicenobyzerobyregid(string _mode, Int32 _Invoiceno, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@invoiceno", _Invoiceno);
        Para[2] = obpara.GetPara("@regid", _regid);
        
        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public void Insert_ShopInvoiceItemList(string _mode, Int32 _Invoiceno, DateTime _datetime, Int32 _balancepcsid, Int32 _shopitemid, string _invoicetype, Int32 _regid, DateTime _lastupdatedatetime,Int32 _Delqty,decimal _unitprice)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@invoiceno", _Invoiceno);
        Para[2] = obpara.GetPara("@datetime", _datetime);
        Para[3] = obpara.GetPara("@balancepcsid", _balancepcsid);
        Para[4] = obpara.GetPara("@shopitemid", _shopitemid);
        Para[5] = obpara.GetPara("@invoicetype", _invoicetype);
        Para[6] = obpara.GetPara("@regid", _regid);
        Para[7] = obpara.GetPara("@lastupdatedate", _lastupdatedatetime);
        Para[8] = obpara.GetPara("@deleverqty", _Delqty);
        Para[9] = obpara.GetPara("@unitprice", _unitprice);
        
        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CheckDeleverqty_PRODUCTIONPCS(string _mode, Int32 _shopitemid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@shopitemid", _shopitemid);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public DataTable CheckDeleverqty_balancePCS(string _mode, Int32 _Balancepcsid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@balancepcsid", _Balancepcsid);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public DataTable GetInvoiceJFFDetailsbyInvoiceZero(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public DataTable GetshopinglistbyBOOKNO(string _mode, Int32 _shopbookno)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@shopbookno", _shopbookno);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public DataTable Getshoppinglistbyregid(string _mode, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@regid", _regid);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_ShopItem(string _mode, string _buyerstyleno, string _etfno, string _color, Int32 _etno, Int32 _qty, Int32 _currencyid, Int32 _regid,string _Season,decimal _UnitPrice,Int32 _donumber)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@buyerstyleno", _buyerstyleno);
        Para[2] = obpara.GetPara("@etfno", _etfno);
        Para[3] = obpara.GetPara("@color", _color);
        Para[4] = obpara.GetPara("@etno", _etno);
        Para[5] = obpara.GetPara("@qty", _qty);
        Para[6] = obpara.GetPara("@currencyid", _currencyid);
        Para[7] = obpara.GetPara("@regid", _regid);
        Para[8] = obpara.GetPara("@season", _Season);
        Para[9] = obpara.GetPara("@unitprice", _UnitPrice);
        Para[10] = obpara.GetPara("@donumber", _donumber);

        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_ShopBooking(string _mode, Int32 _BrandID, Int32 _regid, string _productname)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@brandid", _BrandID);
        Para[2] = obpara.GetPara("@regid", _regid);
        Para[3] = obpara.GetPara("@productname", _productname);

        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateShopBooknubyzeroandregid(string _mode, Int32 _ShopBookno, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@shopbookno", _ShopBookno);
        Para[2] = obpara.GetPara("@regid", _regid);


        try
        {
            dal.IUD("IU_customeinvoiceJE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatecustomeinvoicenobyid(string _mode, Int32 _customeinvoiceno, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@customeinvoiceno", _customeinvoiceno);
        Para[2] = obpara.GetPara("@regid", _regid);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpodetailsbypono(string _mode, string _pono)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@pono", _pono);
        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_customeitemlist(string _mode, BO_ADD_CUSTOMEINVOICE objcus)
    {

        SqlParameter[] Para = new SqlParameter[18];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@customeinvoiceno", objcus.Customeinvoiceno);
        Para[2] = obpara.GetPara("@datetime", objcus.Datetime);
        Para[3] = obpara.GetPara("@poid", objcus.Poid);
        Para[4] = obpara.GetPara("@styleorderitemid", objcus.Styleorderitemid);
        Para[5] = obpara.GetPara("@qty", objcus.Qty);
        Para[6] = obpara.GetPara("@regid", objcus.Regid);
        Para[7] = obpara.GetPara("@lastupdate", objcus.Lastmodifieddate);
        Para[8] = obpara.GetPara("@dono", objcus.Dono);
        Para[9] = obpara.GetPara("@pcsbaseon", objcus.Pcsbaseon);
        Para[10] = obpara.GetPara("@from1", objcus.From1);
        Para[11] = obpara.GetPara("@to1", objcus.To1);
        Para[12] = obpara.GetPara("@percentage", objcus.Percentage);

        Para[13] = obpara.GetPara("@gwperctn", objcus.Gwpercrtn);
        Para[14] = obpara.GetPara("@nwperctn", objcus.Nwpercrtn);
        Para[15] = obpara.GetPara("@packtype", objcus.Packtype);
        Para[16] = obpara.GetPara("@ttlpack", objcus.Ttlpack);

        Para[17] = obpara.GetPara("@customeinvoicetype", objcus.Custometype);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable cutstomeinvoice(string _mode, BO_ADD_CUSTOMEINVOICE objcus)
    {

        SqlParameter[] Para = new SqlParameter[46];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@customeinvoicepattern", objcus.Customeinvoicepattern);
        Para[2] = obpara.GetPara("@customeinvoiceno", objcus.Customeinvoiceno);
        Para[3] = obpara.GetPara("@customedate", objcus.Customedate);

        Para[4] = obpara.GetPara("@bankid", objcus.Bankid);
        Para[5] = obpara.GetPara("@customerid", objcus.Customerid);
        Para[6] = obpara.GetPara("@byseadate", objcus.Byseadate);

        Para[7] = obpara.GetPara("@paymentid", objcus.Paymentid);
        Para[8] = obpara.GetPara("@containerno", objcus.Containerno);
        Para[9] = obpara.GetPara("@containersize", objcus.Containersize);

        Para[10] = obpara.GetPara("@vessel", objcus.Vessel);
        Para[11] = obpara.GetPara("@voy", objcus.Voy);
        Para[12] = obpara.GetPara("@portofloading", objcus.Portofloading);

        Para[13] = obpara.GetPara("@year", objcus.Year);
        Para[14] = obpara.GetPara("@hscodeid", objcus.Hscodeid);
        Para[15] = obpara.GetPara("@bookitemid", objcus.Bookitemid);
        Para[16] = obpara.GetPara("@poid", objcus.Poid);



        Para[17] = obpara.GetPara("@totalpcs", objcus.Totalpcs);
        Para[18] = obpara.GetPara("@totalamt", objcus.Totalamt);
        Para[19] = obpara.GetPara("@totalpacking", objcus.Totalpacking);
        Para[20] = obpara.GetPara("@packtype", objcus.Packtype);


        Para[21] = obpara.GetPara("@shipmode", objcus.Shipmode);
        Para[22] = obpara.GetPara("@totalgrosswgt", objcus.Totalgrosswgt);
        Para[23] = obpara.GetPara("@totalnetwgt", objcus.Totalnetwgt);
        Para[24] = obpara.GetPara("@oprvalue", objcus.Oprvalue);



        Para[25] = obpara.GetPara("@regid", objcus.Regid);
        Para[26] = obpara.GetPara("@lastmodifieddate", objcus.Lastmodifieddate);
        Para[27] = obpara.GetPara("@remark", objcus.Remark);
        Para[28] = obpara.GetPara("@fcyid", objcus.Fcyid);


        Para[29] = obpara.GetPara("@awbno", objcus.Awbno);
        Para[30] = obpara.GetPara("@totalaminword", objcus.Totalaminword);
        Para[31] = obpara.GetPara("@discount", objcus.Discount);
        Para[32] = obpara.GetPara("@finaltotalamt", objcus.Finaltotalamt);


        Para[33] = obpara.GetPara("@portofdestination", objcus.Portofdestination);
        Para[34] = obpara.GetPara("@totalpallat", objcus.Totalpallat);
        Para[35] = obpara.GetPara("@IGGBUYERORDERNO", objcus.IGGBUYERORDERNO);
        Para[36] = obpara.GetPara("@discountvalue", objcus.Discountvalue);


        Para[37] = obpara.GetPara("@challenno", objcus.Challenno);
        Para[38] = obpara.GetPara("@totalvolumn", objcus.Totalvolumn);
        Para[39] = obpara.GetPara("@asnno", objcus.Asnno);
        Para[40] = obpara.GetPara("@discountchargename", objcus.Discountchargename);

        Para[41] = obpara.GetPara("@isdeleverwarehouse", objcus.Isdeleverwarehouse);
        Para[42] = obpara.GetPara("@revisedcomment", objcus.Revisedcomment);
        Para[43] = obpara.GetPara("@isactive", objcus.Isactive);
        Para[44] = obpara.GetPara("@isfinal", objcus.Isfinal);
        Para[45] = obpara.GetPara("@datetime", objcus.Datetime);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcustominvoicedetailsbyinvoiceno(string _mode, Int32 _invoiceno)
    {

        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);
        Para[1] = obpara.GetPara("@customeinvoiceno", _invoiceno);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUSTOMEDETAILSBYZERO(string _mode)
    {

        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = obpara.GetPara("@mode", _mode);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }



}

