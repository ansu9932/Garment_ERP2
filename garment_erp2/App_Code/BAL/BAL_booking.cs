using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;


public class BAL_booking
{
    public BAL_booking()
    {
        //Constructor :  
    }

    public void Insert_OtherFactoryPriceConfirmation(string mode, string _pono,string _color,Int32 _opid,string _createby,decimal _unitprice,Int32 _fcyid,Int32 _layerid)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);

            para[3] = objPara.GetPara("@opid", _opid);
            para[4] = objPara.GetPara("@createby", _createby);
            para[5] = objPara.GetPara("@UnitPrice", _unitprice);
            para[6] = objPara.GetPara("@FCYID", _fcyid);
            para[7] = objPara.GetPara("@LAYERID", _layerid);
            DataTable dt = new DataTable();

            obj.IUD("PRODUCTION_Planning", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getbuerInitialCstBYBRANDNAMEANDETNO1(string mode, string _brandname, string _Season, Int32 _etno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BRANDNAME", _brandname);
            para[2] = objPara.GetPara("@season", _Season);
            para[3] = objPara.GetPara("@etno", _etno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbuerInitialCstBYBRANDNAMEANDETFNO1(string mode, string _brandname, string _Season,string _etfno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BRANDNAME", _brandname);
            para[2] = objPara.GetPara("@season", _Season);
            para[3] = objPara.GetPara("@etfno", _etfno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbuerInitialCstBYBRANDNAMEANDETFNO(string mode, string _brandname,string _Season)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BRANDNAME", _brandname);
            para[2] = objPara.GetPara("@season", _Season);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetTrimsCstListbyid(string mode, Int32 _InitialID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@intialcstid", _InitialID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBuyerCostingBriefDetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetBuyerCostingBriefDetailsListbyBrandname(string mode, string _brandname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _brandname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBuyerCostingBriefDetailsListbySeason(string mode, string _Season)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@Season", _Season);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBuyerCostingBriefDetailsListbyetfno(string mode,string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", _etfno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetSumTrimsCstListbyid(string mode, Int32 _InitialID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@intialcstid", _InitialID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_BuyerInitialCst(string mode, string _Brandname,string _season,string _Productname,string _Description, DateTime _entrydatetime, Int32 _regid,string _merchandisername,string _etfno)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _Brandname);
            para[2] = objPara.GetPara("@season", _season);
            para[3] = objPara.GetPara("@productname", _Productname);
            para[4] = objPara.GetPara("@description", _Description);
            para[5] = objPara.GetPara("@datetime", _entrydatetime);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@Merchandisername", _merchandisername);
            para[8] = objPara.GetPara("@etfno", _etfno);

            DataTable dt = new DataTable();

            obj.IUD("IU_ValidationSP", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateReceiverFcybyfbdonumber(string mode, Int32 _buyerenquiryid, string _receiverfcy)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@receiverfcy", _receiverfcy);
            para[2] = objPara.GetPara("@buyerenquiryid", _buyerenquiryid);

            DataTable dt = new DataTable();

            obj.IUD("Sp_Report", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateCmValueOnly(string mode, Int32 _buyerenquiryid,string _fcycurrency,string _fcycmvalue)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fcycurrency", _fcycurrency);
            para[2] = objPara.GetPara("@fcycmvalue", _fcycmvalue);
            para[3] = objPara.GetPara("@buyerenquiryid", _buyerenquiryid);

            DataTable dt = new DataTable();

            obj.IUD("Sp_Report", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void Insert_AddingTrims(string mode, decimal _trimsvalue, string _trimsdescription, Int32 _initialcst, DateTime _entrydatetime, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@trimsvalue", _trimsvalue);
            para[2] = objPara.GetPara("@trimsdescription", _trimsdescription);
            para[3] = objPara.GetPara("@intialcstid", _initialcst);
            para[4] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[5] = objPara.GetPara("@regid", _regid);

            DataTable dt = new DataTable();

            obj.IUD("IU_ValidationSP", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateClosedCostingBYID(string mode, Int32 _initialcstid )
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@intialcstid", _initialcstid);


            DataTable dt = new DataTable();

            obj.IUD("IU_ValidationSP", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_InitialCstList(string mode, string _etfno, decimal _gsm, decimal _width, decimal _fabperkg, decimal _fabpermtr, decimal _frtclear, decimal _fabcst, decimal _usage, decimal _gmtfab, decimal _cm, decimal _sampling, decimal _testing, decimal _ttltrimsvalue,
        decimal _handlingchg, decimal _fobcst, decimal _quote, Int32 _moqpercolor, Int32 _moqperorder, decimal _ddpfreight, decimal _cnfvalue, decimal _dutyvalue, decimal _finalquote,
        decimal _exchangevalue, string _currencyname, decimal _emtvalue, decimal _ncrvalue, decimal _ttlvalue, decimal _discountvalue,
        decimal _ttlddpvalue, decimal _finalcfm, Int32 _initialcst, DateTime _entrydatetime, Int32 _regid,string _operator
        ,string _Description,string _Productname,string _Searson,string _Brandname,string _merchandiser,bool _ismtr
        ,string _Phase,Int32 _sampleid,Int32 _etno,decimal _trimscstval,string _articleno)
    {
        SqlParameter[] para = new SqlParameter[46];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@gsm", _gsm);
            para[2] = objPara.GetPara("@width", _width);
            para[3] = objPara.GetPara("@fabperkg", _fabperkg);
            para[4] = objPara.GetPara("@fabpermtr", _fabpermtr);
            para[5] = objPara.GetPara("@frtclear", _frtclear);

            para[6] = objPara.GetPara("@fabcst", _fabcst);
            para[7] = objPara.GetPara("@usage", _usage);
            para[8] = objPara.GetPara("@gmtfab", _gmtfab);
            para[9] = objPara.GetPara("@cm", _cm);


            para[10] = objPara.GetPara("@sampling", _sampling);
            para[11] = objPara.GetPara("@testing", _testing);
            para[12] = objPara.GetPara("@ttltrimsvalue", _ttltrimsvalue);
            para[13] = objPara.GetPara("@handlingchg", _handlingchg);


            para[14] = objPara.GetPara("@fobcst", _fobcst);
            para[15] = objPara.GetPara("@quote", _quote);
            para[16] = objPara.GetPara("@moqpercolor", _moqpercolor);
            para[17] = objPara.GetPara("@moqperorder", _moqperorder);

            para[18] = objPara.GetPara("@ddpfreight", _ddpfreight);
            para[19] = objPara.GetPara("@cnfvalue", _cnfvalue);
            para[20] = objPara.GetPara("@dutyvalue", _dutyvalue);
            para[21] = objPara.GetPara("@finalquote", _finalquote);

            para[22] = objPara.GetPara("@exchangevalue", _exchangevalue);
            para[23] = objPara.GetPara("@currencyname", _currencyname);
            para[24] = objPara.GetPara("@emtvalue", _emtvalue);
            para[25] = objPara.GetPara("@ncrvalue", _ncrvalue);


            para[26] = objPara.GetPara("@ttlvalue", _ttlvalue);
            para[27] = objPara.GetPara("@discountvalue", _discountvalue);
            para[28] = objPara.GetPara("@ttlddpvalue", _ttlddpvalue);
            para[29] = objPara.GetPara("@finalcfm", _finalcfm);

            para[30] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[31] = objPara.GetPara("@regid", _regid);
            para[32] = objPara.GetPara("@operator", _operator);
            para[33] = objPara.GetPara("@intialcstid", _initialcst);

            para[34] = objPara.GetPara("@etfno", _etfno);

            para[35] = objPara.GetPara("@description", _Description);
            para[36] = objPara.GetPara("@productname", _Productname);
            para[37] = objPara.GetPara("@season", _Searson);
            para[38] = objPara.GetPara("@brandname", _Brandname);
            para[39] = objPara.GetPara("@username", _merchandiser);

            para[40] = objPara.GetPara("@ismtr", _ismtr);

            para[41] = objPara.GetPara("@phase", _Phase);
            para[42] = objPara.GetPara("@sampleid", _sampleid);
            para[43] = objPara.GetPara("@etno", _etno);

            para[44] = objPara.GetPara("@trimscstval", _trimscstval);
            para[45] = objPara.GetPara("@articalno", _articleno);



            DataTable dt = new DataTable();

            obj.IUD("IU_ValidationSP", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateBuyerInitialCstbyInitialCstID(string mode, string _etfno, decimal _gsm, decimal _width, decimal _fabperkg, decimal _fabpermtr, decimal _frtclear, decimal _fabcst, decimal _usage, decimal _gmtfab, decimal _cm, decimal _sampling, decimal _testing, decimal _ttltrimsvalue,
        decimal _handlingchg, decimal _fobcst, decimal _quote, Int32 _moqpercolor, Int32 _moqperorder, decimal _ddpfreight, decimal _cnfvalue, decimal _dutyvalue, decimal _finalquote,
        decimal _exchangevalue, string _currencyname, decimal _emtvalue, decimal _ncrvalue, decimal _ttlvalue, decimal _discountvalue,
        decimal _ttlddpvalue, decimal _finalcfm, Int32 _initialcst, Int32 _regid, string _operator
        , string _Description, string _Productname, string _Searson, string _Brandname, string _merchandiser, bool _ismtr
        , string _Phase, Int32 _sampleid, Int32 _etno, decimal _trimscstval,Int32 _ID,string _ArticleNo)
    {
        SqlParameter[] para = new SqlParameter[46];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@gsm", _gsm);
            para[2] = objPara.GetPara("@width", _width);
            para[3] = objPara.GetPara("@fabperkg", _fabperkg);
            para[4] = objPara.GetPara("@fabpermtr", _fabpermtr);
            para[5] = objPara.GetPara("@frtclear", _frtclear);

            para[6] = objPara.GetPara("@fabcst", _fabcst);
            para[7] = objPara.GetPara("@usage", _usage);
            para[8] = objPara.GetPara("@gmtfab", _gmtfab);
            para[9] = objPara.GetPara("@cm", _cm);


            para[10] = objPara.GetPara("@sampling", _sampling);
            para[11] = objPara.GetPara("@testing", _testing);
            para[12] = objPara.GetPara("@ttltrimsvalue", _ttltrimsvalue);
            para[13] = objPara.GetPara("@handlingchg", _handlingchg);


            para[14] = objPara.GetPara("@fobcst", _fobcst);
            para[15] = objPara.GetPara("@quote", _quote);
            para[16] = objPara.GetPara("@moqpercolor", _moqpercolor);
            para[17] = objPara.GetPara("@moqperorder", _moqperorder);

            para[18] = objPara.GetPara("@ddpfreight", _ddpfreight);
            para[19] = objPara.GetPara("@cnfvalue", _cnfvalue);
            para[20] = objPara.GetPara("@dutyvalue", _dutyvalue);
            para[21] = objPara.GetPara("@finalquote", _finalquote);

            para[22] = objPara.GetPara("@exchangevalue", _exchangevalue);
            para[23] = objPara.GetPara("@currencyname", _currencyname);
            para[24] = objPara.GetPara("@emtvalue", _emtvalue);
            para[25] = objPara.GetPara("@ncrvalue", _ncrvalue);


            para[26] = objPara.GetPara("@ttlvalue", _ttlvalue);
            para[27] = objPara.GetPara("@discountvalue", _discountvalue);
            para[28] = objPara.GetPara("@ttlddpvalue", _ttlddpvalue);
            para[29] = objPara.GetPara("@finalcfm", _finalcfm);

            para[30] = objPara.GetPara("@regid", _regid);
            para[31] = objPara.GetPara("@operator", _operator);
            para[32] = objPara.GetPara("@intialcstid", _initialcst);

            para[33] = objPara.GetPara("@etfno", _etfno);

            para[34] = objPara.GetPara("@description", _Description);
            para[35] = objPara.GetPara("@productname", _Productname);
            para[36] = objPara.GetPara("@season", _Searson);
            para[37] = objPara.GetPara("@brandname", _Brandname);
            para[38] = objPara.GetPara("@username", _merchandiser);

            para[39] = objPara.GetPara("@ismtr", _ismtr);

            para[40] = objPara.GetPara("@phase", _Phase);
            para[41] = objPara.GetPara("@sampleid", _sampleid);
            para[42] = objPara.GetPara("@etno", _etno);

            para[43] = objPara.GetPara("@trimscstval", _trimscstval);
            para[44] = objPara.GetPara("@id", _ID);

            para[45] = objPara.GetPara("@articalno", _ArticleNo);
            


            DataTable dt = new DataTable();

            obj.IUD("IU_ValidationSP", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertPropertyDetails(string mode, string _PropertyName, string _AreaName, decimal _Squarefeet, decimal _Carpet, decimal _Gross, decimal _SuperBuiltUp, string _CityName, string _CarParkingNo, Int32 _TotalKey, string _ownername, decimal _purchaseamt, string _countryname, string _flateno, string _typeofflate, string _flateview, string _balcony)
    {
        SqlParameter[] para = new SqlParameter[17];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@AreaName", _AreaName);
            para[2] = objPara.GetPara("@Squarefeet", _Squarefeet);
            para[3] = objPara.GetPara("@Carpet", _Carpet);
            para[4] = objPara.GetPara("@Gross", _Gross);
            para[5] = objPara.GetPara("@SuperBuiltUp", _SuperBuiltUp);
            para[6] = objPara.GetPara("@CarParkingNo", _CarParkingNo);
            para[7] = objPara.GetPara("@TotalKey", _TotalKey);
            para[8] = objPara.GetPara("@CityName", _CityName);
            para[9] = objPara.GetPara("@PropertyName", _PropertyName);
            para[10] = objPara.GetPara("@ownername", _ownername);
            para[11] = objPara.GetPara("@purchaseamt", _purchaseamt);
            para[12] = objPara.GetPara("@countryname", _countryname);
            para[13] = objPara.GetPara("@flateno", _flateno);
            para[14] = objPara.GetPara("@typeofflate", _typeofflate);
            para[15] = objPara.GetPara("@flateview", _flateview);
            para[16] = objPara.GetPara("@balcony", _balcony);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_Real_EstatePropertyPaymentProcess_Maintance(string mode, Int32 _unitno, decimal _chequeamt, string _remark, DateTime _entrydatetime, Int32 _REGID, DateTime _MaintanceFrom, DateTime _Maintanceto)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@chequeamt", _chequeamt);
            para[3] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[4] = objPara.GetPara("@regid", _REGID);
            para[5] = objPara.GetPara("@MaintanceFrom", _MaintanceFrom);
            para[6] = objPara.GetPara("@Maintanceto", _Maintanceto);
            para[7] = objPara.GetPara("@remark", _remark);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_PaymentProperty(string mode, Int32 _unitno, string _paymenttype, string _chequeno, string _chequedate, decimal _chequeamt, Int32 _bankid, DateTime _entrydatetime, Int32 _REGID, string _PaymentMode)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@paymenttype", _paymenttype);
            para[3] = objPara.GetPara("@chequeno", _chequeno);
            para[4] = objPara.GetPara("@chequedate", _chequedate);
            para[5] = objPara.GetPara("@chequeamt", _chequeamt);
            para[6] = objPara.GetPara("@bankid", _bankid);
            para[7] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[8] = objPara.GetPara("@regid", _REGID);
            para[9] = objPara.GetPara("@paymentmode", _PaymentMode);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_TetantImage(string mode, Int32 _TatentID, string _AttachmentName, DateTime _EntryDate, Int32 _Regid, byte[] _Attachment, string _FileName, string _FileType)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tatentid", _TatentID);
            para[2] = objPara.GetPara("@DocName", _AttachmentName);
            para[3] = objPara.GetPara("@EntryDate", _EntryDate);
            para[4] = objPara.GetPara("@Regid", _Regid);
            para[5] = objPara.GetPara("@Image", _Attachment);
            para[6] = objPara.GetPara("@FileName", _FileName);
            para[7] = objPara.GetPara("@FileType", _FileType);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertPropertyAttachment(string mode, Int32 _unitno, string _AttachmentName, DateTime _EntryDate, Int32 _Regid, byte[] _Attachment, string _FileName, string _FileType)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@AttachmentName", _AttachmentName);
            para[3] = objPara.GetPara("@EntryDate", _EntryDate);
            para[4] = objPara.GetPara("@Regid", _Regid);
            para[5] = objPara.GetPara("@Attachment", _Attachment);
            para[6] = objPara.GetPara("@FileName", _FileName);
            para[7] = objPara.GetPara("@FileType", _FileType);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertStyleAttachment(string mode, Int32 _etno, string _AttachmentName, DateTime _EntryDate, Int32 _Regid, byte[] _Attachment, string _FileName, string _FileType)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", _etno);
            para[2] = objPara.GetPara("@AttachmentName", _AttachmentName);
            para[3] = objPara.GetPara("@EntryDate", _EntryDate);
            para[4] = objPara.GetPara("@Regid", _Regid);
            para[5] = objPara.GetPara("@Attachment", _Attachment);
            para[6] = objPara.GetPara("@FileName", _FileName);
            para[7] = objPara.GetPara("@FileType", _FileType);

            DataTable dt = new DataTable();

            obj.IUD("IU_styledetails", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void Insert_RealStatePropertyDepositeAccount(string mode, Int32 _unitno, string _titledeadno, decimal _DepositeAmount, DateTime _EntryDate, DateTime _DepositeEntryDate, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@titledeadno", _titledeadno);
            para[3] = objPara.GetPara("@DepositeAmount", _DepositeAmount);
            para[4] = objPara.GetPara("@EntryDate", _EntryDate);
            para[5] = objPara.GetPara("@DepositeEntryDate", _DepositeEntryDate);
            para[6] = objPara.GetPara("@REGID", _regid);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_TetantImage(string mode, Int32 _TATENTID, DateTime _entrydatetime, Int32 _BankID, Int32 _regid, string _PaymentType, DateTime _Chequedate, decimal _ChequeAmt, string _PaymentMode)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tatentid", _TATENTID);
            para[2] = objPara.GetPara("@PaymentType", _PaymentType);
            para[3] = objPara.GetPara("@ChequeDate", _Chequedate);
            para[4] = objPara.GetPara("@ChequeAmt", _ChequeAmt);
            para[5] = objPara.GetPara("@BankID", _BankID);
            para[6] = objPara.GetPara("@EntryDatetime", _entrydatetime);
            para[7] = objPara.GetPara("@Regid", _regid);
            para[8] = objPara.GetPara("@Paymenmode", _PaymentMode);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void Insert_Tetant_PaymentProcess(string mode, Int32 _TATENTID, DateTime _entrydatetime, Int32 _BankID, Int32 _regid, string _PaymentType, DateTime _Chequedate, decimal _ChequeAmt, string _cHEQUENO, string _PaymentMode)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tatentid", _TATENTID);
            para[2] = objPara.GetPara("@PaymentType", _PaymentType);
            para[3] = objPara.GetPara("@ChequeDate", _Chequedate);
            para[4] = objPara.GetPara("@ChequeAmt", _ChequeAmt);
            para[5] = objPara.GetPara("@BankID", _BankID);
            para[6] = objPara.GetPara("@EntryDatetime", _entrydatetime);
            para[7] = objPara.GetPara("@Regid", _regid);
            para[8] = objPara.GetPara("@Paymenmode", _PaymentMode);
            para[9] = objPara.GetPara("@chequeno", _cHEQUENO);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_TetantContract(string mode, Int32 _TATENTID, decimal _AnnualRentAmount, DateTime _From, DateTime _To, string _Remark, DateTime _entrydatetime, Int32 _regid, Int32 _TotalCheqForRent)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tatentid", _TATENTID);
            para[2] = objPara.GetPara("@AnnualRentAmount", _AnnualRentAmount);
            para[3] = objPara.GetPara("@AnnualRentFrom", _From);
            para[4] = objPara.GetPara("@AnnualRentTo", _To);
            para[5] = objPara.GetPara("@Remark", _Remark);
            para[6] = objPara.GetPara("@EntryDatetime", _entrydatetime);
            para[7] = objPara.GetPara("@Regid", _regid);
            para[8] = objPara.GetPara("@TotalChequeAnnualRent", _TotalCheqForRent);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_Tentant_Profile(string mode, Int32 _unitno, DateTime _entrydatetime, string _TatentName, string _PlaceOfWork, string _MobileNO, string _EmailID, string _AgentName, string _AgentMobileNO, string _AgentEmailID, Int32 _regid, string _PaymentTermsAndCondition)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[3] = objPara.GetPara("@TatentName", _TatentName);
            para[4] = objPara.GetPara("@PlaceOfWork", _PlaceOfWork);
            para[5] = objPara.GetPara("@MobileNO", _MobileNO);
            para[6] = objPara.GetPara("@EmailID", _EmailID);
            para[7] = objPara.GetPara("@AgentName", _AgentName);
            para[8] = objPara.GetPara("@AgentMobileNO", _AgentMobileNO);
            para[9] = objPara.GetPara("@AgentEmailID", _AgentEmailID);
            para[10] = objPara.GetPara("@Regid", _regid);
            para[11] = objPara.GetPara("@PaymentTermsCondition", _PaymentTermsAndCondition);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertOwnerShip(string mode, Int32 _unitno, string _OwnerShipname, string _PassportNo)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@OwnerShipname", _OwnerShipname);
            para[3] = objPara.GetPara("@PassportNo", _PassportNo);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetRealEstatePrintbyTatentID(string mode, Int32 _TatentID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TatentID", _TatentID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataSet getPropertyAttachmentListbyunitnobyid(string mode, Int32 _unitno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@propertyattachmentID", _unitno);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getStyleImageAttachmentList(string mode, Int32 _etno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", _etno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getPropertyAttachmentList(string mode, Int32 _unitno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetOwnerShipbyunitno(string mode, Int32 _unitno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_Snaggin(string mode, Int32 _unitno, DateTime _datetime, string _notificationtobuilder, bool _isclearance)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);
            para[2] = objPara.GetPara("@datetime", _datetime);
            para[3] = objPara.GetPara("@notificationtobuilder", _notificationtobuilder);
            para[4] = objPara.GetPara("@isclearance", _isclearance);

            DataTable dt = new DataTable();

            obj.IUD("IU_RealState", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetsnagginProperytList(string mode, Int32 _unitno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@unitno", _unitno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }



    public DataTable GetPropertyList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_RealState", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetHandOverListbyBuyerName1(string mode, string _BUYERNAME, string _Handoverdate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyername", _BUYERNAME);
            para[2] = objPara.GetPara("@handoverdate", _Handoverdate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleChart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable SampleDispatchDetailsList(string mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleChart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetHandOverListbyBuyerName(string mode, string _BUYERNAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyername", _BUYERNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleChart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATESAMPLEDISPATCHSTATUS(string mode, Int32 _id1, string _SendingType, string _AwbNo, string _WithDriver)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _id1);
            para[2] = objPara.GetPara("@samplesendingtype", _SendingType);
            para[3] = objPara.GetPara("@awbno", _AwbNo);
            para[4] = objPara.GetPara("@bydriver", _WithDriver);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleChart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet getcolorwiseqtylistbystyleorderid1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBomPrintByBooking(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderid", _bookno);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_bomlist_new", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SelectedPOAlreadyRaiseMarkerPlanning(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetWeekViewByPlanningID_new1(string mode, Int32 _poid, string _BOOKINGSTATUS)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@BOOKINGSTATUS", _BOOKINGSTATUS);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_IGGDemo", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPackingView(string mode)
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
    public DataTable LandmarkPlanningbypono(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetsizewiselistbyponoandmarkeridandcolorASCBaseOnOrderqty(string mode, string _pono, string _color, Int32 _mid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@markerid", _mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPowiseAllColorDetailsDropWiseByPono(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckPincodewithsize(string mode, string _size, string _pincode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@size", _size);
            para[2] = objPara.GetPara("@pincode", _pincode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdatePincodebypkid(string mode, Int32 _pkid, string _pincode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pkid);
            para[2] = objPara.GetPara("@pincode", _pincode);

            DataTable dt = new DataTable();

            obj.IUD("IU_accountinvoice_REPORT", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_EachPcsScanning(string mode, Int32 _pkid, Int32 _qty, string _remark, Int32 _regid, string _size)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pkid);
            para[2] = objPara.GetPara("@qty", _qty);
            para[3] = objPara.GetPara("@remark", _remark);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@size", _size);

            DataTable dt = new DataTable();

            obj.IUD("IU_accountinvoice_REPORT", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void DeleteMultipleFabricbyID(string mode, Int32 _BuyerEnquiryID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _BuyerEnquiryID);
            DataTable dt = new DataTable();

            obj.IUD("IU_BOMCONTROL", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_MultipleFabricCst(string mode, Int32 _BuyerEnquiryID, Int32 _etfno, string _color, decimal _buyusage, decimal _cstusage, decimal _fbprice, Int32 _width, Int32 _weight, decimal _kgrate, string _username, string _placement, Int32 _Trimssubcategoryid)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _BuyerEnquiryID);
            para[2] = objPara.GetPara("@etfno", _etfno);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@buyusage", _buyusage);
            para[5] = objPara.GetPara("@cstusage", _cstusage);
            para[6] = objPara.GetPara("@fbprice", _fbprice);
            para[7] = objPara.GetPara("@width", _width);
            para[8] = objPara.GetPara("@weigth", _weight);
            para[9] = objPara.GetPara("@kgrate", _kgrate);
            para[10] = objPara.GetPara("@username", _username);
            para[11] = objPara.GetPara("@placement", _placement);
            para[12] = objPara.GetPara("@trimssubcategoryid", _Trimssubcategoryid);

            DataTable dt = new DataTable();

            obj.IUD("IU_BOMCONTROL", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    BAL_GetPara objPara = new BAL_GetPara();

    public DataTable GetMultipleFabricbyEnquiryID(string mode, Int32 _ENQUIRYID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BUYERENQUIRYID", _ENQUIRYID);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetTrimsCstListByEnquiryID(string mode, Int32 _ENQUIRYID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BUYERENQUIRYID", _ENQUIRYID);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void UpdateMOqbybomitemid(string mode, Int32 _bomitemid, decimal _balqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@moq", _balqty);
            para[2] = objPara.GetPara("@bomitemid", _bomitemid);

            DataTable dt = new DataTable();

            obj.IUD("SP_MAIN", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Getsizeandlpowiserow(string mode, string _lpono, string _size)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono1", _lpono);
            para[2] = objPara.GetPara("@size", _size);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetSizewiselistbylpono(string mode, string _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono1", _lpono);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable SearchOrderDetailsbyBuyerorderno(string mode, string _BuyerOrderno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerorderno", _BuyerOrderno);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Getlastrowbyid(string mode, Int32 _sampleid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _sampleid);

            DataTable dt = new DataTable();
            dt = obj.GetTable("_bomlist", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable SearchOrderDetailsbyBuyerStylename(string mode, string _BuyerStylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerstylename", _BuyerStylename);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void DeactivePocontrolChartbyid(string mode, Int32 _balancepcsid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _balancepcsid);
            DataTable dt = new DataTable();

            obj.IUD("IU_REPORT", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CheckExitsOrNotBarcodeNewCollectionList(string mode, Int32 _supplieretfid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplieretfid", _supplieretfid);
            DataTable dt = new DataTable();

            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateOrderqtybysampleid1(string mode, Int32 _balancepcsid, Int32 _deleverqty, Int32 _invoiceno, string _username)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@balancepcsid", _balancepcsid);
            para[2] = objPara.GetPara("@deleverqty", _deleverqty);
            para[3] = objPara.GetPara("@invoiceno", _invoiceno);
            para[4] = objPara.GetPara("@username", _username);


            obj.IUD("SP_MAIN", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void insert_deleveritemlistfrompocontrolchart(string mode, Int32 _balancepcsid, Int32 _deleverqty, Int32 _invoiceno, string _username)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@balancepcsid", _balancepcsid);
            para[2] = objPara.GetPara("@deleverqty", _deleverqty);
            para[3] = objPara.GetPara("@invoiceno", _invoiceno);
            para[4] = objPara.GetPara("@username", _username);


            obj.IUD("SP_MAIN", para);


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable pocontrolchart(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getsupplieretflistbyid(string mode, string _USERNAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@USERNAME", _USERNAME);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETNCLISTSENDTOCUSTOMERBYNCID(string mode, Int32 _ncid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ncid", _ncid);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getnclistsendtocustomer(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getinvoiceitemlistbypocontrolchart(string mode, string _username)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@username", _username);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpocontrolchartlistbypono(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAIN", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETBOMLIST(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderid", _bookno);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void styleorderitemdetailsprocessApproval(string mode, Int32 _lpoitemid, Int32 _ID, string _REMARK, DateTime _APPROVALCUTTOFDATE, string _USERNAME)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpoitemid", _lpoitemid);
            para[2] = objPara.GetPara("@processid", _ID);
            para[3] = objPara.GetPara("@datetime", DateTime.Now);
            para[4] = objPara.GetPara("@username", _USERNAME);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_ApprovalProcessHistry(string mode, Int32 _ID, string _REMARK, DateTime _APPROVALCUTTOFDATE, string _USERNAME)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _ID);
            para[2] = objPara.GetPara("@remark", _REMARK);
            para[3] = objPara.GetPara("@approvalcuttofdate", _APPROVALCUTTOFDATE);
            para[4] = objPara.GetPara("@username", _USERNAME);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UPDATEAPPROVALPROCESS(string mode, Int32 _ID, string _REMARK, DateTime _APPROVALCUTTOFDATE, string _APPROVALSTATUS)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _ID);
            para[2] = objPara.GetPara("@remark", _REMARK);
            para[3] = objPara.GetPara("@approvalcuttofdate", _APPROVALCUTTOFDATE);
            para[4] = objPara.GetPara("@APPROVALSTATUS", _APPROVALSTATUS);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getfabriccolorwiseqty(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }

        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_HISTRYaPPROVALpROCESSBYID(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }

        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable pendingapprovalgetbookinglistbyprocessid(string mode, Int32 _processid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@processid", _processid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable bind_brandnameandseasonandusername(string mode)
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


    public DataTable getbookinglist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);


            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void insert_samplebuyercp(string mode, BO_Add_booking OBJ)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", OBJ.DATETIME);
            para[2] = objPara.GetPara("@commentlist", OBJ.Commentlist);
            para[3] = objPara.GetPara("@commenttype", OBJ.Commenttype);
            para[4] = objPara.GetPara("@sampleid", OBJ.Sampleid);
            para[5] = objPara.GetPara("@moqperqty", OBJ.Moqperqty);
            para[6] = objPara.GetPara("@moqpercolor", OBJ.Moqpercolor);
            para[7] = objPara.GetPara("@leadtime", OBJ.Leadtime);
            para[8] = objPara.GetPara("@fbprice", OBJ.Fbprice);
            para[9] = objPara.GetPara("@username", OBJ.Username);
            para[10] = objPara.GetPara("@companytargetprice", OBJ.Companytargetprice);
            para[11] = objPara.GetPara("@buyertargetprice", OBJ.Buyertargetprice);


            obj.IUD("_bomlist", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateenquirynobysampleid1(string mode, Int32 _sampleid, Int32 _enquiryno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _sampleid);
            para[2] = objPara.GetPara("@enquiryno", _enquiryno);

            obj.IUD("_bomlist", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updateenquirynobysampleid(string mode, Int32 _sampleid, Int32 _enquiryno, Int32 _smplecpid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _sampleid);
            para[2] = objPara.GetPara("@enquiryno", _enquiryno);
            para[3] = objPara.GetPara("@smplecpid", _smplecpid);

            obj.IUD("_bomlist", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcommentlicpbysmapleid(string mode, Int32 _sampleid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _sampleid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable lpolistbyunapproved(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable checklpoapprovedornot(string mode, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatefactorynamebyplanningsection(string mode, string _factoryname, string _plannedfactoryname, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _factoryname);
            para[2] = objPara.GetPara("@name1", _plannedfactoryname);
            para[3] = objPara.GetPara("@id", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatejobworkdetailsbybomitemid(string mode, string _itemname, decimal _needbiascut, decimal _noofrunningyardperyard, string _size, decimal _runningyard, decimal _ttlrunningyard, string _fabricwidthinmm, string _etfno, string _color, Int32 _bomitemid, decimal _trimsunitprice)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ITEMNAME", _itemname);
            para[2] = objPara.GetPara("@needbiascut", _needbiascut);
            para[3] = objPara.GetPara("@noofrunningyardperyard", _noofrunningyardperyard);
            para[4] = objPara.GetPara("@size", _size);
            para[5] = objPara.GetPara("@runningyard", _runningyard);
            para[6] = objPara.GetPara("@ttlrunningyard", _ttlrunningyard);
            para[7] = objPara.GetPara("@fabricwidhinmm", _fabricwidthinmm);
            para[8] = objPara.GetPara("@etfno", _etfno);
            para[9] = objPara.GetPara("@COLOR", _color);
            para[10] = objPara.GetPara("@BOMITEMID", _bomitemid);
            para[11] = objPara.GetPara("@trimsunitprice", _trimsunitprice);


            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable maindetails_booking(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable viewplanninglistbyfactorysummary(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updateshipmodebyplanningsection(string mode, string _shipmode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _shipmode);
            para[2] = objPara.GetPara("@id", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallrollpowise1byfbdonumber(string mode, string _pono, string _etfno, string _color, string lpono,string _fbdonumber)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@etfno", _etfno);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@lpono", lpono);
            para[5] = objPara.GetPara("@fbdonumber", _fbdonumber);


            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getallrollpowise1(string mode, string _pono, string _etfno, string _color, string lpono)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@etfno", _etfno);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@lpono", lpono);


            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallrollpowise1(string mode, string _pono, string _senderfcy)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@senderfcy", _senderfcy);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallrollpowisebyfbdonumber(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallrollpowise(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Balanceqtybypocontrolchart(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable portofdischarge_garmentcstg(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);


            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlaywiseqtyallocationeachoperation1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebuyerorderqtybyplanningcutting(string mode, string _pono, string _color, string _size, Int32 _mid, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _size);
            para[4] = objPara.GetPara("@id", _mid);
            para[5] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID_SUM(string mode, string _name, string _name1, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@id1", _id);
            para[3] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID(string mode, string _name, string _name1, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@id1", _id);
            para[3] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EachMakerBaseLayerwiseTotalCutqty(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable EachMakerBaseLayerwiseTotalCutqty_mID(string mode, string _name,Int32 _mID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@MARKERID", _mID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPartycuttingidbysizeandponoandcolorandmarkerid(string mode, string _name, string _sz, Int32 _mid, string _color)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@markerid", _mid);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@size", _sz);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CheckLayeridbaseoperationbaseexistornot(string mode, Int32 _LayerID, Int32 _OperationID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@layerid", _LayerID);
            para[2] = objPara.GetPara("@productionopid", _OperationID);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable EachMakerBaseLayerwiseTotalCutqty_Sizewise(string mode, string _name,Int32 _mid,Int32 _layno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@markerid", _mid);
            para[3] = objPara.GetPara("@layno", _layno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlaywiseqtyallocationeachoperation(string mode, string _name, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfromandtobypkkid1(string mode, Int32 _id, string _inseam)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _inseam);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfromandtobypkkid(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable xlspackinglistformate(string mode, Int32 _mid, string pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _mid);
            para[2] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable createbundleno1(string mode, Int32 _mid, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _mid);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable createbundleno(string mode, Int32 _mid, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _mid);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable ACHIVECMVALUE(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable dailyreport_productiondashboard_datewise(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable FABRICISSUEDBYPONOANDCOLOR(string mode, string _from, string _to, string _ETFNO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);
            para[3] = objPara.GetPara("@name2", _ETFNO);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable trimsitemnamesearch(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable dailyreport_productiondashboard(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetCategorylistbypocontrolchartlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable check_getproductname(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbypono(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable polistbrifdetails_COLORWISE(string mode, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@NAME1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsizeidandwaistandinseambymarkeridandsizeandcolor(string mode, Int32 _markerid, string _pono, string _COLOR, string _SIZE)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@COLOR", _COLOR);
            para[2] = objPara.GetPara("@SIZE", _SIZE);
            para[3] = objPara.GetPara("@id1", _markerid);
            para[4] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpoidandhitidbyponoandcolor(string mode, Int32 _markerid, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@NAME1", _color);
            para[3] = objPara.GetPara("@id1", _markerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetRelationshipqty(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable packinglistsummaryreport1(string mode, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@color", _color);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable packinglistsummaryreport(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPOLISTBYPONO(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETMONTHOFWEEKLIST(string mode, string START_date, string END_date)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STARTdateofmonth", START_date);
            para[2] = objPara.GetPara("@ENDdateofmonth", END_date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbypoid1byfcylineid(string mode, Int32 _poid, Int32 _fcylineid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@id1", _fcylineid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbypoid1(string mode, Int32 _poid, string name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable viewdetails_billofentry_EXPORTLIST_ISSSUEDLIST(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPO_fcynameinmasterchart(string mode, string _fcyname, Int32 _HITID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _fcyname);
            para[2] = objPara.GetPara("@SAMPLEID", _HITID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPO_SHIPPED(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_POSTATUS(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpoprocesschart(string mode, Int32 _poid, Int32 _frontqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@id1", _frontqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getidbyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPOLISTBYWID111(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbypoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfactorywiseweeklyplanlist(string mode, Int32 _wid, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _wid);
            para[2] = objPara.GetPara("@NAME", _FCYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updategethitwiseqtybyhitid(string mode, Int32 _sizeid, Int32 _balqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _sizeid);
            para[2] = objPara.GetPara("@id", _balqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gethitwiseqtybyhitid(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateweekidbypoid_gmt(string mode, Int32 _poid, Int32 _wid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _wid);
            para[2] = objPara.GetPara("@lpono", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateweekidbypoid(string mode, Int32 _poid, Int32 _wid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _wid);
            para[2] = objPara.GetPara("@lpono", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallpolist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPRODUCTION_MONTH(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable MonthwiseYearwise_QtyList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable MonthwiseYearwise_QtyListbybrandname(string mode,string _brandname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _brandname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GETBRANDNAME_PRODUCTION(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getmonthwisebrandwisetotalqtybyyear1(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_MF(string mode, string date, string _factoryname, string _username)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _username);
            para[3] = objPara.GetPara("@NAME3", _factoryname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_BMF(string mode, string date, string _BRANDNAME, string _merch, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _BRANDNAME);
            para[3] = objPara.GetPara("@NAME2", _merch);
            para[4] = objPara.GetPara("@NAME3", _FCYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_FB(string mode, string date, string _BRANDNAME, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _BRANDNAME);
            para[3] = objPara.GetPara("@NAME3", _FCYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_SM(string mode, string date, string _season, string _merch)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _season);
            para[3] = objPara.GetPara("@NAME2", _merch);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_BSMF(string mode, string date, string name2, string _NAME, string _NAME3, string _name4)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _NAME);
            para[3] = objPara.GetPara("@NAME3", _NAME3);
            para[4] = objPara.GetPara("@NAME2", name2);
            para[5] = objPara.GetPara("@NAME4", _name4);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_SMF(string mode, string date, string name2, string _NAME, string _name)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME1", _name);
            para[2] = objPara.GetPara("@NAME3", _NAME);
            para[3] = objPara.GetPara("@NAME2", name2);
            para[4] = objPara.GetPara("@NAME", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UPDATESEQPOID(string mode, Int32 id, Int32 _id1, Int32 _pf1, Int32 _pf11)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PF1", _pf1);
            para[2] = objPara.GetPara("@PF11", _pf11);
            para[3] = objPara.GetPara("@id", id);
            para[4] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_BSM(string mode, string date, string name2, string _NAME, string _NAME3)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _NAME);
            para[3] = objPara.GetPara("@NAME3", _NAME3);
            para[4] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear11(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear_chklist(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear_CHECKLIST(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getyearlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth1(string mode, string date, string _brandname, string _season)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _brandname);
            para[3] = objPara.GetPara("@NAME2", _season);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth(string mode, string date, string _brandname, string _season)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _brandname);
            para[3] = objPara.GetPara("@NAME2", _season);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetMonthlywisefabqty(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETWKPLLISTBYMONTHANDYEAR(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETWKPLLISTBYMONTHANDYEAR1(string mode, Int32 _monthid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _monthid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getdatewiselpolist

    public DataTable bind_IMPORTLISTbyimportbillofentry(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdatewiselpolist1(string mode, string date, string date1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", date);
            para[2] = objPara.GetPara("@name1", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdatewiselpolist(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateissuedqty(string mode, Int32 _id, decimal _QTY)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _id);
            para[2] = objPara.GetPara("@qty", _QTY);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepocontrolchart(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackedqty(string mode, Int32 _id, Int32 _packedqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@id", _packedqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATECARTONFROMANDTOBYID(string mode, string _FINAL_FROM, string _FINAL_TO, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _FINAL_FROM);
            para[2] = objPara.GetPara("@NAME1", _FINAL_TO);
            para[3] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist1(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist_PARTCLOSING(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist_FINALCLOSING(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable update_importitemlist(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_SUPPLIERLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public Int32 getpoidbybookitemid(string mode, Int32 _bookitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@bookitemid", _bookitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            Int32 _poid = 0;
            if (ds.Rows.Count > 0)
            {
                _poid = Convert.ToInt32(ds.Rows[0][0].ToString());
            }
            return _poid;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getstartdate_month(string mode, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@dateofmonth", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPACKINGLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetDispatchbyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDispatchby_username(string mode, string _username)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@username", _username);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetDispatchbyid(string mode, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetTrimsMasterItemname(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getitemreferebyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable Getsubcategorynamebyid1(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@id2", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategorynamebyid22(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsampledetailsnotpendingbysampletype(string mode,string _SampleType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampletype", _SampleType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetcuttingReport_SummaryList_DATE_FROM_TO(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbysizewithqty1(string mode, string _pono, string _color,string _layerstatus,Int32 _opid,Int32 _Layno, Int32 _Mid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@layerstatus", _layerstatus);
            para[4] = objPara.GetPara("@opid", _opid);
            para[5] = objPara.GetPara("@layno", _Layno);
            para[6] = objPara.GetPara("@markerid", _Mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable getdetailsbysizewithqtybymarkeridandcolor(string mode, string _pono, Int32 _Mid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@markerid", _Mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbysizewithqty11(string mode, string _pono, string _color, Int32 _Layno, Int32 _mid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@layno", _Layno);
            para[4] = objPara.GetPara("@markerid", _mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbysizewithqty111(string mode, string _pono, string _color, Int32 _Layno, Int32 _mid, Int32 _opid)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);
            para[3] = objPara.GetPara("@layno", _Layno);
            para[4] = objPara.GetPara("@markerid", _mid);
            para[5] = objPara.GetPara("@opid", _opid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbysizewithqty_new(string mode, string _pono, Int32 _Mid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@markerid", _Mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbysizewithqty_new_layerChecked(string mode, string _pono, Int32 _Mid, Int32 _layno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@markerid", _Mid);
            para[3] = objPara.GetPara("@layno", _layno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetWaistListbypono(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getallitemdetailsbyname_itemmaster(string mode, string _itemname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable SUMMARYOFPOWISECUTTINGQTY(string mode, string _itemname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategorynamebyid2(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcutbalanceqtylist(string mode, string _pono, string _color, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatefactoryname_production(string mode, string _pono, string _color, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsizelistbymarkeridandponoandcolor(string mode, string _pono, string _color, Int32 _id, Int32 _layerno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);
            para[4] = objPara.GetPara("@id2", _layerno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategorynamebyid(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPURCHASEORDERLISTBYLPONO(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id111", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPURCHASEORDERLISTBYLPONO_APPROVAL(string mode, Int32 _id, string _uname)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id111", _id);
            para[2] = objPara.GetPara("@Approvedbywhome", _uname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategoryname(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getpodetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getfabricontheway(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable billofentrycheck(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebomlist1(string mode, Int32 _lpono, string _vdate, string _lpodate, string _status, Int32 _bomitemid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name1", _lpodate);
            para[2] = objPara.GetPara("@name", _vdate);
            para[3] = objPara.GetPara("@name2", _status);
            para[4] = objPara.GetPara("@id1", _lpono);
            para[5] = objPara.GetPara("@id2", _bomitemid);
            para[6] = objPara.GetPara("@id3", 0);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebomlist(string mode, Int32 _lpono, string _vdate, string _lpodate, string _status, Int32 _bomitemid, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name1", _lpodate);
            para[2] = objPara.GetPara("@name", _vdate);
            para[3] = objPara.GetPara("@name2", _status);
            para[4] = objPara.GetPara("@id1", _lpono);
            para[5] = objPara.GetPara("@id2", _bomitemid);
            para[6] = objPara.GetPara("@id3", _lpoitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomdetailsbybookandpowise(string mode, string _bookno, string _pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name1", _bookno);
            para[2] = objPara.GetPara("@name", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemdetailsbybomitemid(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmerchantnamebylpono(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getbombybookno(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETfabricbom(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //IU_fabricdetails

    public DataTable IU_fabricdetails_hit(string mode, string _a1, Int32 _a2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _a1);
            para[2] = objPara.GetPara("@sampleid", _a2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETALLTRIMSLISTBYLpono(string mode, Int32 _Lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _Lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_TrimsDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETALLTRIMSLISTBYSUPPLIERWISE(string mode, string _Suppliername)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", _Suppliername);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_TrimsDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable trimsstock_new(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_TrimsDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_fabricdetails1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_fabricdetails12(string mode,string @from,string @to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", @from);
            para[2] = objPara.GetPara("@to", @to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable merghitwiseqtypoqtyBYSTYLEWISE1(string mode, Int32 _bookno, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLEORDERID", _bookno);
            para[2] = objPara.GetPara("@hitid", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAIN", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetDispatchDetailsbyID(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SampleDispatchID", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleChart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails3(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getcolorwiseqty1_NEW1(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_Fabrisendingdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist4(string mode, Int32 _smpleid, Int32 _itemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fabricreqid", _smpleid);
            para[2] = objPara.GetPara("@sampleid", _itemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist3(string mode, string name, string issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist101(string mode, string name, string issueddate, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);
            para[3] = objPara.GetPara("@sampleid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist10(string mode, string name, string issueddate, string _SIZE)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);
            para[3] = objPara.GetPara("@SIZE", _SIZE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist11(string mode, string name, string issueddate, string _SIZE, string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);
            para[3] = objPara.GetPara("@SIZE", _SIZE);
            para[4] = objPara.GetPara("@name1", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_onthewayfabric1(string mode, string name, string issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@name2", issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_onthewayfabric(string mode, string name, string issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@name2", issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist2(string mode, string size)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@size", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSampleDetailsbyID1(string mode, Int32 _SMPLEID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable ds = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _SMPLEID);

            ds = obj.GetTable("IU_auditreport", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable MASTERfinalplanlist1cpBYsampleid(string mode, Int32 _SMPLEID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable ds = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _SMPLEID);

            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SAMPLEREPORTselectallwithouthandoverBYID(string mode, Int32 _SMPLEID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _SMPLEID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSampleDetailsbyETFNOID(string mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", _etfno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_auditreport", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable MASTERfinalplanlist1cpBYETFNO(string mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", _etfno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable MASTERfinalplanlist1cpBYsampleid1(string mode, Int32 _Sampleid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _Sampleid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable MASTERfinalplanlist1cp(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetInvoicenobySupplierid(string mode,string _Suppliername)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", _Suppliername);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_INVOICEREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gETORDERSIZEWISETOTALQTYBYPONO(string mode, string _cmproll)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@size", _cmproll);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist1(string mode, string _cmproll)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@size", _cmproll);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //

    public DataTable IU_bomlistfarahposheet(string mode, Int32 _bookno, string name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails111(string mode, Int32 _bookno, string pono, Int32 _layno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", pono);
            para[3] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateoperationwiseqty1(string mode, Int32 _sizeid, Int32 _regid, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);
            para[2] = objPara.GetPara("@id1", _regid);
            para[3] = objPara.GetPara("@datetime", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateRunningLayerbyLayerid(string mode, Int32 _layerid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@layerid", _layerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updateoperationwiseqty(string mode, Int32 _sizeid, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);
            para[2] = objPara.GetPara("@id1", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestitchqtybypartycuttingid1(string mode, Int32 _sizeid, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);
            para[2] = objPara.GetPara("@datetime", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestitchqtybypartycuttingid(string mode, Int32 _sizeid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestitchqtybypartycuttingid(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETLAYWAISTQTYLIST(string mode, string _pono, Int32 _mid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@id", _mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getdashboardbypono(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable barcodelist_sewingsection(string mode, Int32 _bookno, string pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            para[2] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails11(string mode, Int32 _bookno, string pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails_get(string mode, Int32 _bookno, string _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails_get2(string mode, string name, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@name1", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails1(string mode, Int32 _bookno, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@fabricreqid", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails(string mode, Int32 _bookno, Int32 _hitid, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@fabricreqid", _hitid);
            para[3] = objPara.GetPara("@NAME", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_trimsissuedqty(string mode, decimal _issuedqty, decimal _totalamt, decimal _totalaedamt, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@issuedqtytrims", _issuedqty);
            para[3] = objPara.GetPara("@totalamtissued", _totalamt);
            para[4] = objPara.GetPara("@totalamtaedamt", _totalaedamt);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataSet GetSampleMakerBaseReportbyDuration1(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("IU_SampleLibrary", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BalanceSampleList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleLibrary", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSampleMakerBaseReportbyDuration(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleLibrary", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_samplemakerreport(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETSTYLE(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalletadatewiselistbyetadate1(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalletadatewiselistbyetadate(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getgmtcostbyid(string mode, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _styleorderitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalletadatewiselist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable packinglistplannedsummary(string mode, string from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_jobworkbyzero(string mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistby_unplannedbysearch(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbyplanneddatewise(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT2(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_commonstock1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetShowroomSampleLengthByEtfNo(string etfno)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        para[0] = objPara.GetPara("@etfno", etfno);
        return obj.GetTable("GetShowroomSampleLengthByEtfNo", para, true);
    }

    public DataTable GetShowroomHandloomLabdipsByEtfNo(string etfno)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        para[0] = objPara.GetPara("@etfno", etfno);
        return obj.GetTable("GetShowroomHandloomLabdipsByEtfNo", para, true);
    }

    public DataTable GetShowroomHangerByEtfNo(string etfno)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        para[0] = objPara.GetPara("@etfno", etfno);
        return obj.GetTable("GetShowroomHangerByEtfNo", para, true);
    }


    public DataTable DISPLYPOCONTROLCHART1(string mode, Int32 _markerid, string _pono, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable DISPLYPOCONTROLCHART(string mode, Int32 _markerid, string _pono, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable livepackinggoodslistbycrtnowthpoid(string mode, Int32 _lpono, string _name, string _clor, Int32 _crtno, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _clor);
            para[4] = objPara.GetPara("@id", _crtno);
            para[5] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable livepackinggoodslistbycrtno(string mode, Int32 _lpono, string _name, string _clor, Int32 _crtno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _clor);
            para[4] = objPara.GetPara("@id", _crtno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable livepackinggoodslist(string mode, Int32 _lpono, string _name, string _clor, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _clor);
            para[4] = objPara.GetPara("@ID2", _POID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_commonstock(string mode, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT1_Cuttinglayno(string mode, Int32 _markerid, Int32 _layno, string from)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@id2", _layno);
            para[3] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable SUMMARYREPORT1_Cuttinglayno1(string mode, Int32 _markerid, Int32 _layno, Int32 _LPONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@id2", _layno);
            para[3] = objPara.GetPara("@lpono", _LPONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT1_new(string mode, Int32 _lpono, string from, string to, string color)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);
            para[2] = objPara.GetPara("@name", from);
            para[3] = objPara.GetPara("@name1", to);
            para[4] = objPara.GetPara("@name2", color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT1(string mode, Int32 _lpono, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);
            para[2] = objPara.GetPara("@name", from);
            para[3] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_stocklist(string mode, string from, string to, string to1, string _size)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@NAME3", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemidlist(string mode, string from, string to, string to1, string to11)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@name3", to11);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_1(string mode, string from, string to, string to1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable updatesectionqty(string mode, Int32 _ID, string _testcomposition)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID);
            para[2] = objPara.GetPara("@name", _testcomposition);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatetestcomposition(string mode, Int32 _ID, string _testcomposition)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID);
            para[2] = objPara.GetPara("@name", _testcomposition);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateitemidtoBOMLIST(string mode, Int32 _ID, Int32 _ID1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _ID);
            para[2] = objPara.GetPara("@id1", _ID1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CHECKITEMEXIST(string mode, Int32 _ID1, Int32 _ID2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID1);
            para[2] = objPara.GetPara("@id2", _ID2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateitemidtostocklist(string mode, string from, string to, string to1, string to11, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@name3", to11);
            para[5] = objPara.GetPara("@SAMPLEID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getitemidbyallitemlist1(string mode, string from, string to, string to1, string to11)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@name3", to11);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getitemidbyallitemlist(string mode, string from, string to, string to1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getitemlistinwordduration(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable fabrictemphistryreportbyfactoryname(string mode, string etfno, string color, string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@name2", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstockdetailsbyitemwise(string mode, string _etfno, string _color, string _invoino)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _invoino);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPLANNINGID1(string mode, Int32 _ID, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _ID);
            para[2] = objPara.GetPara("@ID1", _POID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatecmvalbuyerenquiryid(string mode, Int32 _ID, decimal _cmvale)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID);
            para[2] = objPara.GetPara("@cmvale", _cmvale);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPLANNINGID(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATE_PLANNING_NEWPLNDATE(string mode, string fcyname, Int32 _poid, string _USERNAME, Int32 _WID, Int32 _fcyline)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _USERNAME);
            para[2] = objPara.GetPara("@name1", fcyname);
            para[3] = objPara.GetPara("@SAMPLEID", _poid);
            para[4] = objPara.GetPara("@LPONO", _WID);
            para[5] = objPara.GetPara("@id1", _fcyline);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATE_PLANNING(string mode, string fcyname, Int32 _poid, string _USERNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _USERNAME);
            para[2] = objPara.GetPara("@name1", fcyname);
            para[3] = objPara.GetPara("@SAMPLEID", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepoplanningfactorynamebyhitid(string mode, string _etfno, string _color, Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@ID1", _qty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatefabricstock_issued(string mode, string _etfno, string _color, string _invoino, decimal _qty)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _invoino);
            para[4] = objPara.GetPara("@qty", _qty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETALL(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepocontrolchartbyid(string mode, Int32 _goodpcs, Int32 _a, Int32 _b, Int32 _c, Int32 _linemissing, Int32 _balancemissing, Int32 _partycuttngid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _partycuttngid);
            para[2] = objPara.GetPara("@goodpcs", _goodpcs);
            para[3] = objPara.GetPara("@gradeA", _a);
            para[4] = objPara.GetPara("@gradeB", _b);
            para[5] = objPara.GetPara("@linedamange", _linemissing);
            para[6] = objPara.GetPara("@balancemissing", _balancemissing);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getposummarylist_search(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getposummarylist_search(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcartno_containue(string mode, string pono, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", pono);
            para[2] = objPara.GetPara("@markerid", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcartno1(string mode, string pono, Int32 _id, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _id);
            para[3] = objPara.GetPara("@id2", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcartno(string mode, string pono, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateshipqty(string mode, Int32 _shipqty, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@id2", _shipqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateinvoiceqty(string mode, decimal _qty, Int32 _id, string _name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@qty", _qty);
            para[3] = objPara.GetPara("@NAME", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateactualfabricinhousedatebyenquiryno(string mode, string name, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebybuyerenquirybyplanner(string mode, string _plannerfacotryname, string _handoverdt, string _fabricinhousedate, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _plannerfacotryname);
            para[2] = objPara.GetPara("@name2", _handoverdt);
            para[3] = objPara.GetPara("@name1", _fabricinhousedate);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updategmcost(string mode, decimal _trimval, decimal _shipping, decimal _overhead, decimal _finance, decimal _wastage, decimal _testing, Int32 _styleorderitemid, decimal _margin, decimal _ttlgmcost)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@trimsval", _trimval);
            para[2] = objPara.GetPara("@shipping", _shipping);
            para[3] = objPara.GetPara("@overhead", _overhead);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);
            para[5] = objPara.GetPara("@finance", _finance);
            para[6] = objPara.GetPara("@wastage", _wastage);
            para[7] = objPara.GetPara("@testing", _testing);
            para[8] = objPara.GetPara("@margin", _margin);
            para[9] = objPara.GetPara("@ttlgmcost", _ttlgmcost);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebuyerenquiryPRICEBYADMIN_ALLCOLOR(string mode, decimal _id, decimal _id1, decimal _id3, decimal _id4, Int32 _styleorderitemid, string _currencyname, string _gmtdate, string _plndate, decimal _indiaprice)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyusage", _id);
            para[2] = objPara.GetPara("@costusage", _id1);
            para[3] = objPara.GetPara("@cmvalue", _id3);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);
            para[5] = objPara.GetPara("@GMTVALUE", _id4);
            para[6] = objPara.GetPara("@currency", _currencyname);
            para[7] = objPara.GetPara("@name", _gmtdate);
            para[8] = objPara.GetPara("@name1", _plndate);
            para[9] = objPara.GetPara("@indiagarmentvalue", _indiaprice);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebuyerenquiryPRICEBYADMIN(string mode, decimal _id, decimal _id1, decimal _id3, decimal _id4, Int32 _styleorderitemid, string _currencyname, string _gmtdate, string _plndate, decimal _indiaprice)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyusage", _id);
            para[2] = objPara.GetPara("@costusage", _id1);
            para[3] = objPara.GetPara("@cmvalue", _id3);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);
            para[5] = objPara.GetPara("@GMTVALUE", _id4);
            para[6] = objPara.GetPara("@currency", _currencyname);
            para[7] = objPara.GetPara("@name", _gmtdate);
            para[8] = objPara.GetPara("@name1", _plndate);
            para[9] = objPara.GetPara("@indiaprice", _indiaprice);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid_new(string mode, Int32 _id, Int32 _id1, string name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);
            para[3] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid(string mode, Int32 _id, Int32 _id1, string name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);
            para[3] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid_powise1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid_powise(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbuyerenquiryhistryreportlist11(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbuyerenquiryhistryreportlist1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable gettrimsstocklistbyitemnameandrefandshadandsize(string mode, string _itemname, string _ref, string _shad, string _size)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);
            para[2] = objPara.GetPara("@name1", _ref);
            para[3] = objPara.GetPara("@name2", _shad);
            para[4] = objPara.GetPara("@name3", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATACTUALQTYLISTandsize(string mode, Int32 _pkitemid, string _sz)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id2", _pkitemid);
            para[2] = objPara.GetPara("@name", _sz);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATACTUALQTYLIST(string mode, Int32 _pkitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id2", _pkitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEQTYANDFINALCARTONBYPKITEMID(string mode, Int32 _pkitemid, Int32 _qty, Int32 _from, Int32 _to)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _qty);
            para[2] = objPara.GetPara("@id2", _from);
            para[3] = objPara.GetPara("@id", _pkitemid);
            para[4] = objPara.GetPara("@sampleid", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackinggoods11_chklist(string mode, Int32 _id, Int32 _id1, decimal _GW, Int32 _number)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);
            para[4] = objPara.GetPara("@id3", _number);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackinggoods11(string mode, Int32 _id, Int32 _id1, decimal _GW, Int32 _number)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);
            para[4] = objPara.GetPara("@id3", _number);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatepackinggoods_shd(string mode, Int32 _id, Int32 _id1, decimal _GW, string _shadnumber)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);
            para[4] = objPara.GetPara("@shadnumber", _shadnumber);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatepackinggoods1(string mode, Int32 _id, Int32 _id1, decimal _GW)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackinggoods(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable NEWfabrictemphistryreport_PRINT(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //_bomlist

    public DataTable getbookinglistbyid_powise__bomlist(string mode, string _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookinglistbyid_powise(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookinglistbyid_powise_dt(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet getbookinglistbyid_powise_ds(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookinglistbyid(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updateponobypoissuedid(string mode, Int32 _id,string _pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poissuedid", _id);
            para[2] = objPara.GetPara("@pono", _pono);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims11(string mode, string _etfno, string _color, Int32 _id1, string _inseam, string _COL)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _inseam);
            para[5] = objPara.GetPara("@name3", _COL);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims111(string mode, string _etfno, string _size, string _color, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpartycuttingidbysize11ANDPOID(string mode, string _etfno, string _size, string _color, string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _size);
            para[4] = objPara.GetPara("@factoryname", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatepocontrolchart(string mode, string _etfno, string _color, Int32 _id1, string _inseam, string _color1)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _inseam);
            para[5] = objPara.GetPara("@name3", _color1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims1(string mode, string _etfno, string _color, Int32 _id1, string _inseam)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _inseam);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims(string mode, string _etfno, string _color, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstocklistbyetfnoandcolor(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateponobyitemid(string mode, string from, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPENDINGDETAILSBYITEM(string mode, string from, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsummaryreport_packinglist(string mode, string from, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbasicetfdetailsbyetfno(string mode, string from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_waist(string mode, string from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getcartnofromandto(string mode, string fromandto)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", fromandto);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //packinglistsummaryprint_FRHMTL

    public DataTable PackingSummary_FRHMTL(string mode, Int32 _MID, string _PONO, string _COLOR, Int32 _hdi)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _MID);
            para[2] = objPara.GetPara("@NAME", _PONO);
            para[3] = objPara.GetPara("@NAME1", _COLOR.Trim());
            para[4] = objPara.GetPara("@ID1", _hdi);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable PackingSummary(string mode, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _MID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cardboard1(string mode, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _MID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cardboard(string mode, string _PONO, string _COLOR, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@NAME1", _COLOR);
            para[3] = objPara.GetPara("@ID1", _MID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getrationtotal11(string mode, string pono, Int32 _layno, Int32 _hitid, string _color)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);
            para[3] = objPara.GetPara("@id2", _layno);
            para[4] = objPara.GetPara("@name2", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getrationtotal(string mode, string pono, Int32 _layno, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);
            para[3] = objPara.GetPara("@id2", _layno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getcutpcslayorder(string mode, string pono, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_gettotalcutpcs(string mode, string pono, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepoplandetailscutqty(string mode, Int32 _cutpcs, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _cutpcs);
            para[2] = objPara.GetPara("@id2", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_inseam(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalanceqtyfromsizeperpono1(string mode, string pono, string size, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@sampleid", _hitid);
            para[3] = objPara.GetPara("@name1", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalanceqtyfromsizeperpono(string mode, string pono, string size, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@sampleid", _hitid);
            para[3] = objPara.GetPara("@name1", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettrimsitemstockdetails_STOCKID(string mode, Int32 _STOCKID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _STOCKID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettrimsitemstockdetails_itemname(string mode, string pono, string size)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@name1", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalanceqty(string mode, string pono, string size, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", size);
            para[2] = objPara.GetPara("@sampleid", _hitid);
            para[3] = objPara.GetPara("@name1", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateReceivedQty(string mode, decimal _rxdqty, Int32 _grvitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@receivedqty", _rxdqty);
            para[2] = objPara.GetPara("@grvitemid", _grvitemid);

            obj.IUD("IU_CUTTINGDEPT", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATELOADINGDATEBYINVOICEANDBARCODE_Buyerbarcode(string mode, Int32 _invoiceno, string _barcode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);
            para[2] = objPara.GetPara("@buyerbarcode", _barcode);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UPDATELOADINGDATEBYINVOICEANDBARCODE1(string mode, string _barcode)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LOADINGBARCODE", _barcode.Trim());

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void Updatedoraisedbywhomepoid(string mode, Int32 _Poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _Poid);

            obj.IUD("PRODUCTION_Planning", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATELOADINGDATEBYINVOICEANDBARCODE(string mode, Int32 _invoiceno, Int32 _barcode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);
            para[2] = objPara.GetPara("@pkid", _barcode);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETTOTALINVOICELISTBYSTYLENAME_aLL(string mode)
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

    public DataTable GETTOTALINVOICELISTBYSTYLENAME(string mode, string _STYELNAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _STYELNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETMOTHERTOCHLIDRELATIONDETAILSBYINVOICENO_aLL(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETMOTHERTOCHLIDRELATIONDETAILSBYINVOICENO(string mode, string _STYELNAME, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _STYELNAME);
            para[2] = objPara.GetPara("@INVOICENO", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable EMTPRINT_LADGE(string mode, string _STYELNAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _STYELNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetINVOICELISTBYINVOICENO(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPobaseReadyGoodsQtyReadyToMakeDonumber(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UpdateDeleveryNotebyDonumber(string mode,Int32 _Donumber,string _ApprovalComment,string _ApprovalByWhome)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoicedonumber", _Donumber);
            para[2] = objPara.GetPara("@ApprovalComment", _ApprovalComment);
            para[3] = objPara.GetPara("@Approvedbywhome", _ApprovalByWhome);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPobaseReadyGoodsQtybypono(string mode, string _Pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _Pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetBarcodeListBYINVOICENO_Buyerbarcode(string mode, Int32 _invoiceno, string _barcode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);
            para[2] = objPara.GetPara("@buyerbarcode", _barcode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBarcodeListBYINVOICENO1(string mode, string _barcode)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LOADINGBARCODE", _barcode.Trim());

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBarcodeListBYINVOICENO(string mode, Int32 _invoiceno, Int32 _barcode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);
            para[2] = objPara.GetPara("@pkid", _barcode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_cuttingdept_pocontrolchart(string mode, string pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_pocontrolchart1(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_pocontrolchart11(string mode, Int32 _layno, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@sampleid", _layno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_pocontrolchart11_new(string mode, Int32 _layno, string _etfno, string _color, Int32 _markerid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@sampleid", _layno);
            para[4] = objPara.GetPara("@fabricreqid", _markerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_PRESSING_DEPT(string mode, Int32 _bookno, Int32 _CNT)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fabricreqid", _CNT);
            para[2] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getid(string mode, Int32 _bookno, string pono, string color, string size)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name2", pono);
            para[3] = objPara.GetPara("@name1", color);
            para[4] = objPara.GetPara("@name", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getid(string mode, Int32 _bookno, string name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept2(string mode, string pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept1(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept11(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable availablestocklist_trims(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable availablestocklist_trims_grvitemid_inword(string mode, Int32 _grvitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@grvitemid", _grvitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatelpoitemidBYBOMITEMID(string mode, Int32 _lpono, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@id1", _lpoitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatelpoitemid(string mode, Int32 _lpono, string _etfno, string _color, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@name1", _etfno);
            para[3] = objPara.GetPara("@name2", _color);
            para[4] = objPara.GetPara("@id1", _lpoitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstocklistbylponoandetfnoandcolor_bomlist(string mode, Int32 _lpono, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@name1", _etfno);
            para[3] = objPara.GetPara("@name2", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlpoitemidbylponoandetfnoandcolor_bomlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebookingAUTO(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable _bookingConfirmation(string mode, Int32 _bookno, string _CONFIRMREMARK, string _CMVALUE, Int32 _CONFIRMREG)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", _CONFIRMREMARK);
            para[3] = objPara.GetPara("@ID1", _CONFIRMREG);
            para[4] = objPara.GetPara("@NAME1", _CMVALUE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _bookingview(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable exporttoexcellbasicdetails(string mode, Int32 _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _getsummaryreport_cuttingdept(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsummaryreportbypono1(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IUD_AccountSection", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Layerwise_output_Print(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetLayerwiseCuttingQtybypono(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PRODUCTIONPROCESS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetLayerwiseCuttingQtybypono_newLayerbase(string mode, string _name,Int32 _Mid, Int32 _Layno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _name);
            para[2] = objPara.GetPara("@Layno", _Layno);
            para[3] = objPara.GetPara("@markerid", _Mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PRODUCTIONPROCESS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetLayerwiseCuttingQtybypono_newLayerbase1(string mode, string _name, Int32 _Mid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _name);
            para[2] = objPara.GetPara("@markerid", _Mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PRODUCTIONPROCESS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalllaynobyid1_MarkerID(string mode, string _pono,Int32 _mid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _pono);
            para[2] = objPara.GetPara("@id", _mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_MASTER_NEW", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUTTINGREPORT1(string mode, string _name, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _name);
            para[2] = objPara.GetPara("@COLOR", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETCUTTINGREPORT(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable fabricviewlistbybuyerenquiry(string mode, Int32 _bookno, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _bookno);
            para[2] = objPara.GetPara("@sampleid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable sizewiseupdatesizenewqty(string mode, Int32 _bookno, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _bookno);
            para[2] = objPara.GetPara("@sampleid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable open_buyen_SEARCHbyusername(string mode, string _uname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _uname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BINDDDL2_username(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _bmlist_fabric(string mode, Int32 _bookno, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@ID1", _REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEALLCOLORWISEQTY(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_bomlist(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CheckViewOperationbasePricebyponoandcolor(string mode, Int32 _opid, Int32 _LAYERID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@opid", _opid);
            para[2] = objPara.GetPara("@layerid", _LAYERID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable getlist_operation1(string mode, string _pono,string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@color", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_Planning", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UPDATESEQPOID(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable availabelqty11111_new1(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable availabelqty11111_new(string mode, string _name, string _name1, string _name2)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);
            para[3] = objPara.GetPara("@name2", _name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbylponoonstock(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbyetfnoonstockbyetfonly(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getmonthwiseqtyhistryreport(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbyetfno(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable FABRICREPORT(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_view(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hitid", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable distinctbindbuyername(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAIN", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails5(string mode, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetailsdatewise1(string mode, string _bookno, string _charges, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@issueddate", _charges);
            para[3] = objPara.GetPara("@regid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable OUTWORDENTRY(string mode, string _ETFNO, string _color, Int32 _LPONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _ETFNO);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@SAMPLEID", _LPONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_TRIMSONTEHWAYSTOCKQTY(string mode, string _size, string _color, string _itemname, string _itemref, string _shad)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);
            para[2] = objPara.GetPara("@name1", _itemref);
            para[3] = objPara.GetPara("@issueddate", _shad);
            para[4] = objPara.GetPara("@senddate", _color);
            para[5] = objPara.GetPara("@size", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetailsdatewise(string mode, string _bookno, string _charges)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@issueddate", _charges);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails5(string mode, Int32 etfno, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", etfno);
            para[2] = objPara.GetPara("@fabricreqid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails4(string mode, string _bookno, string _charges)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@name1", _charges);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails_subcategorynamebycategoryid(string mode, string _bookno, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@sampleid", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable trimsprint_pono(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbarcodeqtyfrompackinglist(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkinggetbarcodeqtyfrompackinglist(string mode, string _codex)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _codex);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETFABRICDETAILSBYDONUMBER(string mode, Int32 _donumber,string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fabdonumber", _donumber);
            para[2] = objPara.GetPara("@senderfcy", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_Fabrisendingdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_fabricdetails(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails_GRV(string mode, Int32 _LPONO, string _ETFNO, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _LPONO);
            para[2] = objPara.GetPara("@name", _ETFNO);
            para[3] = objPara.GetPara("@name1", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorwiseqty1(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetApplicantNamebyID(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("HR_IU_EmployeeDetails11", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getcolorwiseqty(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Getpklistbydatewise_PACKINGLIST(string mode, string _date1, string date2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date1);
            para[2] = objPara.GetPara("@name1", date2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getpklistbydatewise(string mode, string _date1, string date2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date1);
            para[2] = objPara.GetPara("@name1", date2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable update_true(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getartno(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getpklist(string mode,string @from=null,string @to=null)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", @from);
            para[2] = objPara.GetPara("@to", @to);
            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getontheways(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateAges(string mode, Int32 _fstockid, string _ages)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _fstockid);
            para[2] = objPara.GetPara("@remark", _ages);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UpdatePriceAED(string mode, decimal _unitprice, decimal _totalaed, Int32 _fstockid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@updateaedprice", _unitprice);
            para[2] = objPara.GetPara("@totalaedprice", _totalaed);
            para[3] = objPara.GetPara("@sampleid", _fstockid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable TABLEFORMATE_PCKINGLIST(string mode, string _PONO, string _COLOR, string _INSEAM, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _MID);
            para[2] = objPara.GetPara("@name", _PONO);
            para[3] = objPara.GetPara("@name1", _INSEAM);
            para[4] = objPara.GetPara("@NAME2", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandponoinseamANDCOLOR(string mode, Int32 _hitid, string _name, string _name1, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _name1);
            para[4] = objPara.GetPara("@NAME2", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandponoinseam(string mode, Int32 _hitid, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandinseam1(string mode, Int32 _hitid, string _name, string _name1, string _col)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _name1);
            para[4] = objPara.GetPara("@name2", _col);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEREQUIREDQTYBYBOMITEMID(string mode, decimal reqqty, Int32 _bomiemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@priceqty1", reqqty);
            para[2] = objPara.GetPara("@ID1", _bomiemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable INTERNALSECTION_newgetidbysizeandhitid(string mode, Int32 _hitid, string _name, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _PONO);
            para[3] = objPara.GetPara("@name2", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatervqtyupdate1(string mode, Int32 _hitid, decimal _grvqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@qty", _grvqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandinseam(string mode, Int32 _hitid, string _name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitid3(string mode, Int32 _hitid, Int32 _hitid2, Int32 _hitid3)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@id2", _hitid2);
            para[3] = objPara.GetPara("@id3", _hitid3);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitid2(string mode, Int32 _hitid, Int32 _hitid2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@id2", _hitid2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable newgetidbysizeandhitid_INTERNALSECTION(string mode, Int32 _hitid, string _PONO, string _waist)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name2", _waist);
            para[3] = objPara.GetPara("@name", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getwaisthitwiseanddeleverywise_waist_mixcrtn1(string mode, Int32 _hitid, string _waist, string col)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _waist);
            para[3] = objPara.GetPara("@name1", col);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getwaisthitwiseanddeleverywise_waist_mixcrtn(string mode, Int32 _hitid, string _waist)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _waist);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitid(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLIST11(string mode, string _pono, string _pono1, string _pono2)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@name1", _pono1);
            para[3] = objPara.GetPara("@name2", _pono2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLIST1(string mode, string _pono, string _pono1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@name1", _pono1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;

        }
    }
    public DataTable CheckwhetherTrimsIssuedOrNot(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_SALESREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETPACKINGLIST(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Gettrimsstock1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getonthewaystock_byetfnocolor_CHECK(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalfbstocklistbyetfnoandcolor(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getonthewaystock_byetfnocolor(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getonthewaystock(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getontheways_sum(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Gettrimsstock(string mode, string _datewise)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _datewise);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SerchTrimsDatewisebystatus(string mode, string _stockstatus, string _issueddate, string status)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);
            para[3] = objPara.GetPara("@remark", status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Searchdatewisecourier(string mode, string _stockstatus, string _issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Searchdatewisecourier1(string mode, string _stockstatus, string _issueddate, string charges, string type)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);
            para[3] = objPara.GetPara("@name1", charges);
            para[4] = objPara.GetPara("@name2", type);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SerchTrimsDatewise(string mode, string _stockstatus, string _issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getpodetailsbydeleverywise
    //updategetpoissueddetailsbyzero_factorytofactory

    public DataTable updategetpoissueddetailsbyzero_factorytofactory(string mode, Int32 PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETISSUEDPONOANDUPDATEREMARK(string mode, string _brandname, string etfno, Int32 PONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@id1", PONO);
            para[3] = objPara.GetPara("@name1", _brandname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfabricstockbyetfnocolorlpono(string mode, string etfno, string color, Int32 lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfabrichistryylponoandcolorandetfno(string mode, string etfno, string color, Int32 lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpklistbylponoandcolorandetfnoandfactoryname(string mode, string etfno, string color, string lpono,string _factoryname)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);
            para[4] = objPara.GetPara("@factoryname", _factoryname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getfabricbombylponoandcolorandetfno(string mode, string etfno, string color, string lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpodetailsbydeleverywise(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", _date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpodetailsbydeleverywise1(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", _date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatestatus_pi(string mode, Int32 _lpono, string _status, string _date)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _status);
            para[3] = objPara.GetPara("@name1", _date);


            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatestatus(string mode, Int32 _lpono, string _status, string _comment)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@commentrecd", _comment);
            para[3] = objPara.GetPara("@remark", _status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPATEPURCHASEORDERCHECKED(string mode, Int32 _LPONO, string _USERNAME)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPONO", _LPONO);
            para[2] = objPara.GetPara("@USERNAME", _USERNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatestatus1(string mode, string _lpono, string _status, string _comment)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _lpono);
            para[2] = objPara.GetPara("@commentrecd", _comment);
            para[3] = objPara.GetPara("@remark", _status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettrimsorderdetailsbynew(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetLPODetailsbyID_iNV(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_ValidationSP", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPOSheet(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPOSheet1(string mode, string pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatebom_fabric(string mode, string catelog, Int32 _bomitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bomitemid);
            para[2] = objPara.GetPara("@name", catelog);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getcatelogwisesum(string mode, string catelog)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", catelog);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSizechartcolorwise(string mode, string catelog, Int32 regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", catelog);
            para[2] = objPara.GetPara("@sampleid", regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getitemnamestock(string mode, string _itemname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", _itemname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetTrimsDetails(string mode, Int32 _supplierid, string _status)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _supplierid);
            para[2] = objPara.GetPara("@remark", _status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void insert(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", objbooking.Sampleid);
            para[2] = objPara.GetPara("@date", objbooking.Date);
            para[3] = objPara.GetPara("@commentrecd", objbooking.Comment);
            para[4] = objPara.GetPara("@remark", objbooking.Remark);
            para[5] = objPara.GetPara("@disptachdate", objbooking.DispatchDate);
            para[6] = objPara.GetPara("@isdeliver", objbooking.Result);
            para[7] = objPara.GetPara("@length", objbooking.Tlength);
            para[8] = objPara.GetPara("@totalqty", objbooking.Qty);

            obj.IUD("IU_bookingsample", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //selectall

    public DataTable selectall(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyresult_True(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyresult_False(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyresult(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", objbooking.Sampleid);
            para[2] = objPara.GetPara("@isdeliver", objbooking.Result);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


}

