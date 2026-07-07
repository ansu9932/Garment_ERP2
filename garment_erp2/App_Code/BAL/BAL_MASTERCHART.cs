using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using garment_erp2;

public class BAL_MASTERCHART
{
    BAL_GetPara objPara = new BAL_GetPara();

    public BAL_MASTERCHART()
    {

    }
    public DataTable GetCheckInvoiceRegisterORNotbyBuyerEnquiryID(string mode, Int32 _BuyerEnquiryID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@BUYERENQUIRYID", _BuyerEnquiryID);

        try
        {
            dt = dal.SelectByPara("IU_INVOICEREPORT", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETCHILDINVOICENOBYDHL(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        
        try
        {
            dt = dal.SelectByPara("IU_BuyerProfile", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetInvoiceDetailsbyInvoiceno(string mode, Int32 _Invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@Invoiceno1", _Invoiceno);

        try
        {
            dt = dal.SelectByPara("IU_ReturnGoods", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ReturnGoodsPrintbyID(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@ID", _id);

        try
        {
            dt = dal.SelectByPara("IU_ReturnGoods", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetInvoiceDetailsbyStyleno(string mode, string _buyerstyleno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@buyerstyleno", _buyerstyleno);

        try
        {
            dt = dal.SelectByPara("IU_ReturnGoods", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Insert_Packingitem(string mode, Int32 _pono, Int32 _poid, Int32 _markerid, Int32 _tempshiftqty
        , Int32 _actualshiftqty, string _status, Int32 _unitperbox, decimal _nw, decimal _gw, string _size, string _waist
        , string _inseam, string _updatebywhomedate, Int32 _ctnfrom, Int32 _ctnto, string _ctndimention,
        Int32 _hitid, string _packingwaytype, Int32 _partywisecuttingid)
    {
        SqlParameter[] para = new SqlParameter[21];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@poid", _poid);
            para[3] = objPara.GetPara("@markerid", _markerid);
            para[4] = objPara.GetPara("@partycuttingid", _partywisecuttingid);
            para[5] = objPara.GetPara("@tempshiftqty", _tempshiftqty);
            para[6] = objPara.GetPara("@actualshiftqty", _actualshiftqty);
            para[7] = objPara.GetPara("@packtype", _status);
            para[8] = objPara.GetPara("@unitperbox", _unitperbox);
            para[9] = objPara.GetPara("@netweight", _nw);
            para[10] = objPara.GetPara("@grossweight", _gw);
            para[11] = objPara.GetPara("@size", _size);
            para[12] = objPara.GetPara("@waist", _waist);
            para[13] = objPara.GetPara("@inseam", _inseam);
            para[14] = objPara.GetPara("@updatebywhomdate", _updatebywhomedate);

            para[15] = objPara.GetPara("@cartonfrom", _ctnfrom);
            para[16] = objPara.GetPara("@cartonto", _ctnto);
            para[17] = objPara.GetPara("@cartondimention", _ctndimention);
            para[18] = objPara.GetPara("@hitid", _hitid);
            para[19] = objPara.GetPara("@datetime", DateTime.Now);
            para[20] = objPara.GetPara("@packingwaytype", _packingwaytype);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara1("PackingList_New", para);
            return dt;
            //obj.IUD("PackingList_New", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdatePartywisewisePackedQty(string mode, Int32 _totalpackqty, Int32 _partycuttingid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@totalpackqty", _totalpackqty);
            para[2] = objPara.GetPara("@partycuttingid", _partycuttingid);

            obj.IUD("PackingList_New", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_PackingListNumber(string mode, bool _isactive, Int32 _number, Int32 _pkitemid, string _status,
                                    Int32 _qty, string _packtype, Int32 _mergekey, Int32 _poid, DateTime _dattime, decimal _gw,
                                    Int32 _shadnumber, Int32 _partycuttingid, DateTime _lastdatetime,
                                    Int32 _pkkid, Int32 _invoiceno, Int32 _invoicedonumber, bool _isloading, string _mdanumber, Int32 _Locationid,string _shipmode)
    {
        SqlParameter[] para = new SqlParameter[22];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkitemid", _pkitemid);
            para[2] = objPara.GetPara("@datetime", _dattime);
            para[3] = objPara.GetPara("@grossweight", _gw);
            para[4] = objPara.GetPara("@isactive", _isactive);
            para[5] = objPara.GetPara("@number", _number);
            para[6] = objPara.GetPara("@qty", _qty);
            para[7] = objPara.GetPara("@status", _status);
            para[8] = objPara.GetPara("@lastupdatedate", _lastdatetime);
            para[9] = objPara.GetPara("@PKKID", _pkkid);
            para[10] = objPara.GetPara("@poid", _poid);
            para[11] = objPara.GetPara("@mergekey", _mergekey);
            para[12] = objPara.GetPara("@mdanumber", _mdanumber);
            para[13] = objPara.GetPara("@invoiceno", _invoiceno);
            para[14] = objPara.GetPara("@PACKTYPE", _packtype);

            para[15] = objPara.GetPara("@partycuttingid", _partycuttingid);
            para[16] = objPara.GetPara("@invoicedonumber", _invoicedonumber);
            para[17] = objPara.GetPara("@SHADNUMBER", _shadnumber);
            para[18] = objPara.GetPara("@PACKINGSTATUS", _status);
            para[19] = objPara.GetPara("@isinvoicegenerated", false);
            para[20] = objPara.GetPara("@locationid", _Locationid);
            para[21] = objPara.GetPara("@shipmode", _shipmode);


            obj.IUD("PackingList_New", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Checkpointbypackinglistnewformate(string mode, Int32 _pkid, string _shipmode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _pkid);
            para[2] = objPara.GetPara("@shipmode", _shipmode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpkidbyinvoicefalse(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepkkidbypkid(string mode, Int32 _pkkid, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkkid", _pkkid);
            para[2] = objPara.GetPara("@poid", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable POPROCESS(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_emtweekclosingitemlist(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[18];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtid", objmaster.Emtid);
            para[2] = objPara.GetPara("@isactive", objmaster.ISACTIVE);
            para[3] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[4] = objPara.GetPara("@regid", objmaster.REGID);
            para[5] = objPara.GetPara("@balanceqty", objmaster.Balqty);
            para[6] = objPara.GetPara("@stylename", objmaster.Stylename);
            para[7] = objPara.GetPara("@emtinvoiceno", objmaster.Emtinvoiceno);
            para[8] = objPara.GetPara("@taskin", objmaster.Taskin);
            para[9] = objPara.GetPara("@taskout", objmaster.Taskout);
            para[10] = objPara.GetPara("@storegecharge", objmaster.Storegevalue);
            para[11] = objPara.GetPara("@weekstatus", objmaster.Weekstatus);
            para[12] = objPara.GetPara("@day", objmaster.Day);
            para[13] = objPara.GetPara("@month", objmaster.Month);
            para[14] = objPara.GetPara("@year", objmaster.Year);
            para[15] = objPara.GetPara("@emtitemlist", objmaster.Emtitemist);
            para[16] = objPara.GetPara("@monthname", objmaster.Monthname);
            para[17] = objPara.GetPara("@dayname", objmaster.Dayname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable UPDATEGOODSCONFORMATIONBYMDANUMBER1(string mode, string mdanumber, Int32 _DANNO, Int32 _BOOKNO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", mdanumber);
            para[2] = objPara.GetPara("@DANNO", _DANNO);
            para[3] = objPara.GetPara("@emtbookno", _BOOKNO);

            DataTable ds = new DataTable();
            obj.IUD("IU_UK_SERVICEPROVIDER", para);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEGOODSCONFORMATIONBYMDANUMBER11(string mode, string mdanumber, Int32 _DANNO, Int32 _BOOKNO,Int32 _LocationID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", mdanumber);
            para[2] = objPara.GetPara("@DANNO", _DANNO);
            para[3] = objPara.GetPara("@emtbookno", _BOOKNO);
            para[4] = objPara.GetPara("@locationid", _LocationID);

            DataTable ds = new DataTable();
            obj.IUD("IU_UK_SERVICEPROVIDER", para);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEGOODSCONFORMATIONBYMDANUMBER(string mode, string mdanumber, Int32 _DANNO, Int32 _BOOKNO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", mdanumber);
            para[2] = objPara.GetPara("@DANNO", _DANNO);
            para[3] = objPara.GetPara("@emtbookno", _BOOKNO);

            DataTable ds = new DataTable();
            obj.IUD("IU_UK_SERVICEPROVIDER", para);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CHECKMDANUMBER(string mode, string mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getserviceprovidername(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable tmsinvoicelistbyinvoiceno(string mode, Int32 _TMINVOICE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tminvoice", _TMINVOICE);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable tmsinvoicelist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //Created by JP.
    public DataTable LPOlist(string mode,string year=null)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@year", year);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable LPOlist_search(string mode,string txtlpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", txtlpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbyhitid(string mode, string _pono, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@hitid", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalldata_sizeid(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsizeidbyponoandcolorandsize(string mode, string _pono, string _color, string _size)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@size", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateinvoiceqtybypkid(string mode, decimal _receivedqty, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@receivedqty", _receivedqty);
            para[2] = objPara.GetPara("@pklistuploadid", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepartycuttingidbypkitemid(string mode, Int32 _pkitemid, Int32 _partycuttingid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkitemid", _pkitemid);
            para[2] = objPara.GetPara("@partycuttingid", _partycuttingid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatemarkerplanningitemlistbyponoandcolorandsize(string mode, string _pono, string _color, string _size, Int32 _sizeid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@size", _size);
            para[4] = objPara.GetPara("@sizeid_m", _sizeid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepricevaliditybytaskid(string mode, Int32 _taskid, string _pricevalidity)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@taskid", _taskid);
            para[2] = objPara.GetPara("@pricevaliditydate", _pricevalidity);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable INSERT_TASKDETAILS(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tasktype", objmaster.Tasktype);
            para[2] = objPara.GetPara("@unitprice", objmaster.Unitprice);
            para[3] = objPara.GetPara("@DATETIME", objmaster.Datetime);
            para[4] = objPara.GetPara("@pricevaliditydate", objmaster.Pricevaliditytime);
            para[5] = objPara.GetPara("@isactive", objmaster.ISACTIVE);
            para[6] = objPara.GetPara("@regid", objmaster.REGID);
            para[7] = objPara.GetPara("@serviceproviderid", objmaster.Serviceproviderid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable INSER_SERVICEPROVIDERPROFILE(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@serviceprovidername", objmaster.Serviceprovidername);
            para[2] = objPara.GetPara("@emailid", objmaster.Emailid);
            para[3] = objPara.GetPara("@address", objmaster.Address);
            para[4] = objPara.GetPara("@website", objmaster.Website);
            para[5] = objPara.GetPara("@isactive", objmaster.ISACTIVE);
            para[6] = objPara.GetPara("@regid", objmaster.REGID);
            para[7] = objPara.GetPara("@contactperson", objmaster.Contactperson);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //UPDATEGMTDATEANDVALUE

    public DataTable UPDATEGMTDATEANDVALUE(string mode, decimal _GMTVALUE, string _currencyname, string _GMTDATE, string _INTODATE, string _PLANDATE, string _ACTUALFBINHOUSEDATE, Int32 _STYLEORDERITEMID)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLEORDERITEMID", _STYLEORDERITEMID);
            para[2] = objPara.GetPara("@ACTUALFABRICINHOUSEDATE", _ACTUALFBINHOUSEDATE);
            para[3] = objPara.GetPara("@PLANDATE", _PLANDATE);
            para[4] = objPara.GetPara("@INTODATE", _INTODATE);
            para[5] = objPara.GetPara("@GMTDATE", _GMTDATE);
            para[6] = objPara.GetPara("@GMTVALUE", _GMTVALUE);
            para[7] = objPara.GetPara("@currencyname", _currencyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkenquiryclosedornobyid1(string mode, Int32 _buyerenquiryid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _buyerenquiryid);
            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkenquiryclosedornobyid(string mode, Int32 _sid, Int32 _buyerenquiryid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _sid);
            para[2] = objPara.GetPara("@buyerenquiryid", _buyerenquiryid);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcontainersizedetailsbyid(string mode, Int32 _cid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@containerid", _cid);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkpostatus(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PRODUCTIONPROCESS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbranddeleverylist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gethscodelist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcontainerdetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable gethscodedetailsbyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hscodenumber", _name);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_paymentdetails(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@paymentandterms", objmaster.PAYMENTTERMS);
            para[2] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[3] = objPara.GetPara("@regid", objmaster.REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insertcontainerdetails(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@containerno", objmaster.CONTAINERNO);
            para[2] = objPara.GetPara("@size", objmaster.CONTAINERSIZE);
            para[3] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[4] = objPara.GetPara("@containertype", objmaster.CONTAINERTYPE);
            para[5] = objPara.GetPara("@regid", objmaster.REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable readytoshipgoodsdetailsbypoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable readytoshipgoodsdetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfromandtobymergekey(string mode, string _MKEY, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@MERGEKEY", _MKEY);
            para[2] = objPara.GetPara("@POID", _POID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_portmaster(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@portofloading", objmaster.Portofloading.ToUpper());
            para[2] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[3] = objPara.GetPara("@regid", objmaster.REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable sizeprofile(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_waist(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@waist", objmaster.Waist);
            para[2] = objPara.GetPara("@regid", objmaster.REGID);
            para[3] = objPara.GetPara("@date", objmaster.Datetime);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_inseam(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@inseam", objmaster.Inseam);
            para[2] = objPara.GetPara("@regid", objmaster.REGID);
            para[3] = objPara.GetPara("@date", objmaster.Datetime);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insertbrandwiseuserallocation(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[2] = objPara.GetPara("@regid", objmaster.REGID);
            para[3] = objPara.GetPara("@brandid", objmaster.Brandid);
            para[4] = objPara.GetPara("@allocationregid", objmaster.Allocationregid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getfactorywisedailyissueddetails(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@inhousedate", _date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalllaynobyid1(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BIND_BRANDNAME1(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_BRANDNAME(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insercustomer(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[2] = objPara.GetPara("@buyername", objmaster.Buyername);
            para[3] = objPara.GetPara("@brandname", objmaster.Brandname);
            para[4] = objPara.GetPara("@address", objmaster.Address);
            para[5] = objPara.GetPara("@mobileno", objmaster.Mobileno);
            para[6] = objPara.GetPara("@emailid", objmaster.Emailid);
            para[7] = objPara.GetPara("@countryname", objmaster.Countryname);
            para[8] = objPara.GetPara("@regid", objmaster.REGID);
            para[9] = objPara.GetPara("@brandid", objmaster.Brandid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insertbrandname(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", objmaster.Brandname);
            para[2] = objPara.GetPara("@regid", objmaster.REGID);
            para[3] = objPara.GetPara("@datetime", objmaster.Datetime);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getproductionmasterchartduration(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SEWINGLINEREPORT(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbyetfnoonstockbyperiod(string mode, string _factoryname, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@factoryname", _factoryname);
            para[2] = objPara.GetPara("@from", _from);
            para[3] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatetotalqtybyemtid(string mode, Int32 _id, Int32 _regid, Int32 _totalqty)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);
            para[2] = objPara.GetPara("@regid", _regid);
            para[3] = objPara.GetPara("@totalqty", _totalqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateCRTNBYINVOICEANDPOID(string mode, Int32 _INVOICENO, Int32 _PKID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _INVOICENO);
            para[2] = objPara.GetPara("@PKID", _PKID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UpdateCRTNBYINVOICEANDPOID1DIRECTSHIPED(string mode, Int32 _PKID, string _inv)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PKID", _PKID);
            para[2] = objPara.GetPara("@INVOICENO", _inv);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updateemtitemlist(string mode, Int32 _id, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);
            para[2] = objPara.GetPara("@regid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //EMTSTOCKCHARTDETAILSsizewise_ISSUED
    public Int32 GetInvoicenobymdanumber(string mode, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber1", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return Convert.ToInt32(ds.Rows[0][0].ToString());
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public Int32 Getpkidbyemtitemid(string mode, Int32 _emtitemlist)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtitemlist", _emtitemlist);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return Convert.ToInt32(ds.Rows[0][0].ToString());
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UpdateInvoiceAmtbyTminvoiceno(string mode, decimal _totalamt, decimal _netamt, string _ttlamtword, Int32 _tminvoiceno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@totalamt", _totalamt);
            para[2] = objPara.GetPara("@totalfinalamt", _netamt);
            para[3] = objPara.GetPara("@totalamtinword", _ttlamtword);
            para[4] = objPara.GetPara("@tminvoice", _tminvoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable uPDATEBLANKMDANUBER(string mode, string _MDANUMBER)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber1", _MDANUMBER);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UpdateCRTNBYPKID1(string mode, Int32 _pk, Int32 _pcs, Int32 _mdanumber, string _remark, string _username)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pk);
            para[2] = objPara.GetPara("@pcs", _pcs);
            para[3] = objPara.GetPara("@mdanumber", _mdanumber);
            para[4] = objPara.GetPara("@remarkpcs", _remark);
            para[5] = objPara.GetPara("@username", _username);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateCRTNBYPKID(string mode, Int32 _pk)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pk);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable EMTSTOCKCHARTDETAILSsizewise_ISSUED_dcdate(string mode, Int32 _emtitemlist, DateTime dccollection)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@dccollection", dccollection);
            para[2] = objPara.GetPara("@ID", _emtitemlist);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void EMTSTOCKCHARTDETAILSsizewise_ISSUED_ratiopack1(string mode, Int32 _issuedqty, Int32 _emtid, Int32 _ratioqty)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issuedqty", _issuedqty);
            para[2] = objPara.GetPara("@ID", _emtid);
            para[3] = objPara.GetPara("@ratioqty", _ratioqty);

            DataTable ds = new DataTable();
            obj.IUD("IU_masterchart", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_ISSUED_ratiopack(string mode, Int32 _issuedqty, Int32 _emtid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issuedqty", _issuedqty);
            para[2] = objPara.GetPara("@ID", _emtid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_ISSUED_mdanumber(string mode, Int32 _emtitemlist, Int32 _issuedqty,string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issuedqty", _issuedqty);
            para[2] = objPara.GetPara("@ID", _emtitemlist);
            para[2] = objPara.GetPara("@ID", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_ISSUED_mdanumber1(string mode, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_ISSUED(string mode, Int32 _emtitemlist, Int32 _issuedqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issuedqty", _issuedqty);
            para[2] = objPara.GetPara("@ID", _emtitemlist);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable factorywisepolicetrssummary(string mode, string _mdanumber, string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", _mdanumber);
            para[2] = objPara.GetPara("@FCYNAME", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable emtdispatchtodcprint(string mode, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_issuedqtylistprint11(string mode, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_issuedqtylistprint1(string mode, Int32 _emtid, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtid", _emtid);
            para[2] = objPara.GetPara("@mdanumber", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_issuedqtylistprint(string mode, Int32 _emtid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtid", _emtid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable EMTSTOCKCHARTDETAILSsizewise_issuedqty(string mode, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _stylename);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable DisplayBoxWisePcsbyStyleNo(string mode, string _stylename, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerstyleno", _stylename);
            para[2] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise_stylename(string mode, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@stylename", _stylename);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTSTOCKCHARTDETAILSsizewise(string mode, Int32 _markerid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _markerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getgmtvaluebyponoandcolor(string mode, string pono, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", pono);
            para[2] = objPara.GetPara("@color", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable packedqtybyponoandmarkerid(string mode, string pono, Int32 _markerid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", pono);
            para[2] = objPara.GetPara("@id", _markerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_color(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@color", objmaster.Color);
            para[2] = objPara.GetPara("@regid", Common.UserID);
            para[3] = objPara.GetPara("@datetime", objmaster.Datetime);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackedqtysummary(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@partycuttingid", objmaster.Partycuttingid);
            para[2] = objPara.GetPara("@qty", objmaster.Qty);
            para[3] = objPara.GetPara("@gw", objmaster.Gw);
            para[4] = objPara.GetPara("@poid", objmaster.Poid);
            para[5] = objPara.GetPara("@from1", objmaster.From);
            para[6] = objPara.GetPara("@to1", objmaster.To);
            para[7] = objPara.GetPara("@pkkid", objmaster.Pkkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_stylename(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerstylename", objmaster.Buyerstylename);
            para[2] = objPara.GetPara("@regid", Common.UserID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_productname(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@productsubname", objmaster.Productname);
            para[2] = objPara.GetPara("@regid", Common.UserID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable ITEMWISEAVAILABELSTOCKLISTbyfcyname(string mode, string _factoryname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fcyname", _factoryname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpackedqtysummary(string mode, Int32 _BANKID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkkid", _BANKID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getlpohistry(string mode, string _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETACCOUNTNOBYBANKID(string mode, Int32 _BANKID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _BANKID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CHECKEMTINVOICEEXIST(string mode, string _emtinvoice)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@EMTINVOICENO", _emtinvoice);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSummarybystylename(string mode, string _STYLENAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerstyleno", _STYLENAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SEARCHEMTSTOCKCHARTDETAILS(string mode, string _STYLENAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _STYLENAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTBookinglISTbymdanumber11(string mode, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber1", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetReadyToPackedGoodsFromStock(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable EMTBookinglISTbymdanumber(string mode, Int32 _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mdanumber", _mdanumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable EMTBookinglIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable ITEMWISEAVAILABELSTOCKLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getemtDETAILinvoicebyunpaid(string mode, string _EMTINVOICE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@EMTINVOICENO", _EMTINVOICE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPRODUCTNAMENAMELIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable FINALCUTTINGQTYBYPONO(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEFINALCUTTINGQTYBYPONO(string mode, Int32 _partycuttingid, Int32 _updateqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _partycuttingid);
            para[2] = objPara.GetPara("@QTY", _updateqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getgmtcostbyid_Fbaric(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getgmtcostbyid(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateitemidbystock(string mode, Int32 _itemid, Int32 _grvitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@itemid", _itemid);
            para[2] = objPara.GetPara("@grvitemid", _grvitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getwaistdetailsbypoid(string mode, Int32 _poID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinseamdetailsbypoid(string mode, Int32 _poID, string _mkey)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poID);
            para[2] = objPara.GetPara("@mergekey", _mkey);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinseamwisemergekyqty(string mode, Int32 _poID, string _inseam)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poID);
            para[2] = objPara.GetPara("@inseam", _inseam);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getponoandcolorandmarkeridbypartycuttingid1(string mode, string _pono, string _color, string _size)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@size", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateponoandcolorandmarkeridbyid(string mode, string _pono, string _color, Int32 _mid, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);
            para[2] = objPara.GetPara("@pono", _pono);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@markerid", _mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable costsheetbyenquiryid_copy(string mode, Int32 _enquiryid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _enquiryid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetTrimsCstListByEnquiryID_TABLE(string mode, Int32 _enquiryid, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);
            para[2] = objPara.GetPara("@buyerenquiryid", _enquiryid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable costsheetbyenquiryid_TABLE(string mode, Int32 _enquiryid, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);
            para[2] = objPara.GetPara("@buyerenquiryid", _enquiryid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable deletedroppolistbyuserid(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckEnquiryNumberClosed(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable deletefrombomlistbybomitemid(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable updateemtinvoiceno(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@accountno", objmaster.Accountno);
            para[2] = objPara.GetPara("@emtdate", objmaster.Emtdate);
            para[3] = objPara.GetPara("@paymentdate", objmaster.Paymentdate);
            para[4] = objPara.GetPara("@tallyno", objmaster.Tallyno);
            para[5] = objPara.GetPara("@remark", objmaster.Paymentremark);
            para[6] = objPara.GetPara("@paymenttype", objmaster.Paymenttype);
            para[7] = objPara.GetPara("@chequeno", objmaster.Chequeno);
            para[8] = objPara.GetPara("@bankid", objmaster.Bankid);
            para[9] = objPara.GetPara("@emtinvoiceno", objmaster.Emtinvoiceno);
            para[10] = objPara.GetPara("@REGID", objmaster.REGID);
            para[11] = objPara.GetPara("@PAIDBY", objmaster.Paidby);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CHECKGETSTYLENAMELIST(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BUYERSTYLENAME", objmaster.Buyerstylename);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETSTYLENAMELIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETISSUEDDELEVERMONTHANDYEAR(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable DHLLocationOnly(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getdaysLISTBYMONTHANDYEAR(string mode, string _MONTHYEAR)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@MONTH", _MONTHYEAR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlocationwiselistbylocationid(string mode, string _buyerorderno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerorderno", _buyerorderno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void update_tminvoice(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[2] = objPara.GetPara("@totalqty", objmaster.Issuedqty);
            para[3] = objPara.GetPara("@totalamt", objmaster.Ttlamt);
            para[4] = objPara.GetPara("@discount", objmaster.Discount);
            para[5] = objPara.GetPara("@totalfinalamt", objmaster.Ttfnlamt);
            para[6] = objPara.GetPara("@totalamtinword", objmaster.Amtinword);
            para[7] = objPara.GetPara("@regid", objmaster.REGID);
            para[8] = objPara.GetPara("@tminvoice", objmaster.Tmsinv);
            para[9] = objPara.GetPara("@discountvalue", objmaster.Discountvalue);

            DataTable ds = new DataTable();
            obj.IUD("IU_masterchart", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_tminvoice(string mode, BO_MASTERCHART objmaster)
    {
        SqlParameter[] para = new SqlParameter[15];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objmaster.Datetime);
            para[2] = objPara.GetPara("@totalqty", objmaster.Issuedqty);
            para[3] = objPara.GetPara("@totalamt", objmaster.Ttlamt);
            para[4] = objPara.GetPara("@discount", objmaster.Discount);
            para[5] = objPara.GetPara("@totalfinalamt", objmaster.Ttfnlamt);
            para[6] = objPara.GetPara("@totalamtinword", objmaster.Amtinword);
            para[7] = objPara.GetPara("@regid", objmaster.REGID);
            para[8] = objPara.GetPara("@discountvalue", objmaster.Discountvalue);
            para[9] = objPara.GetPara("@remark", objmaster.Remark);
            para[10] = objPara.GetPara("@invoicecode", objmaster.Invoicecode);
            para[11] = objPara.GetPara("@ChildInvoiceno", objmaster.ChildInvoiceno);
            para[12] = objPara.GetPara("@ttlnw", objmaster.Ttlnw);
            para[13] = objPara.GetPara("@ttlgw", objmaster.Ttlgw);
            para[14] = objPara.GetPara("@ttlcrtn", objmaster.Ttlcrtn);

            DataTable ds = new DataTable();
            dt=obj.SelectByPara("IU_masterchart", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatetminvoicenumber(string mode, Int32 _mdadnumber, Int32 _tminvoiceno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tminvoice", _tminvoiceno);
            para[2] = objPara.GetPara("@mdanumber", _mdadnumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatetminvoicenumber_NEWemtstockissuedid(string mode, Int32 _mdadnumber, Int32 _tminvoiceno, Int32 _emtstockissuedid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tminvoice", _tminvoiceno);
            para[2] = objPara.GetPara("@mdanumber", _mdadnumber);
            para[3] = objPara.GetPara("@EMTSTOCKISSUEDID", _emtstockissuedid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettmsinvoicegenerated(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getsizewisebalsizeqtylist(string mode, string _sz, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@stylename", _stylename);
            para[2] = objPara.GetPara("@size", _sz);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpartycuttingidbysize11NEW(string mode, string _sz, string _color, string _pono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@size", _sz);
            para[3] = objPara.GetPara("@color", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpartycuttingidbysize11NEWPOID(string mode, string _sz, string _color, string _pono,Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@size", _sz);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@POID", _POID);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

}

