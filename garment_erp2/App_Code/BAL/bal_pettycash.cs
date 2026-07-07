using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class bal_pettycash
{
    public bal_pettycash()
    {
        //contructor

    }
    public DataTable CheckBalanceAmount(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    BAL_GetPara objGetpara = new BAL_GetPara();
    public DataTable GetCategorywiseBalAmt(string mode,Int32 _fundcategoryid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@fundcategoryid", _fundcategoryid);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckCtgexistinonMainCtg(string mode, string _categoryname, Int32 _MainctgID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@fundmaincategoryid", _MainctgID);
        para[2] = objGetpara.GetPara("@FundCategoryName", _categoryname);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Insert_FundCategoryMaster(string mode, string _FundCategoryName, DateTime _Datetime, Int32 _Regid, bool _Isactive,Int32 _MainctgID)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@FundCategoryName", _FundCategoryName);
        para[2] = objGetpara.GetPara("@Datetime", _Datetime);
        para[3] = objGetpara.GetPara("@Regid", _Regid);
        para[4] = objGetpara.GetPara("@Isactive", _Isactive);
        para[5] = objGetpara.GetPara("@fundmaincategoryid", _MainctgID);

        try
        {
           dt= dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Bind_Factory(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFundCategoryMaster(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Insert_FundTransfer(string mode, DateTime _datetime, Int32 _fundcategoryid, decimal _RequestAmount, string _RequestCurrency, string _Requestbywhome, Int32 _Regid, string _RequestedRemark, Int32 _SenderFcyID, Int32 _ReceiverFcyID,string _monthyear,Int32 _Mainctgid)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@Datetime", _datetime);
        para[2] = objGetpara.GetPara("@fundcategoryid", _fundcategoryid);
        para[3] = objGetpara.GetPara("@RequestAmount", _RequestAmount);
        para[4] = objGetpara.GetPara("@RequestCurrency", _RequestCurrency);
        para[5] = objGetpara.GetPara("@Requestbywhome", _Requestbywhome);
        para[6] = objGetpara.GetPara("@Regid", _Regid);
        para[7] = objGetpara.GetPara("@RequestedRemark", _RequestedRemark);
        para[8] = objGetpara.GetPara("@SenderFcyID", _SenderFcyID);
        para[9] = objGetpara.GetPara("@ReceiverFcyID", _ReceiverFcyID);
        para[10] = objGetpara.GetPara("@MonthYear", _monthyear);
        para[11] = objGetpara.GetPara("@FundMainCtgid", _Mainctgid);

        try
        {
            dt= dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void InsertFundExpenceDetails(string mode, DateTime _datetime, Int32 _fundcategoryid, decimal _RequestAmount, string _RequestCurrency, string _Requestbywhome, Int32 _Regid, string _RequestedRemark, Int32 _SenderFcyID, Int32 _ReceiverFcyID, string _monthyear,Int32 _MAINCTGID)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@Datetime", _datetime);
        para[2] = objGetpara.GetPara("@fundcategoryid", _fundcategoryid);
        para[3] = objGetpara.GetPara("@ExpenceAmount", _RequestAmount);
        para[4] = objGetpara.GetPara("@Requestbywhome", _Requestbywhome);
        para[5] = objGetpara.GetPara("@Regid", _Regid);
        para[6] = objGetpara.GetPara("@RequestedRemark", _RequestedRemark);
        para[7] = objGetpara.GetPara("@MonthYear", _monthyear);
        para[8] = objGetpara.GetPara("@FundMainCtgid", _MAINCTGID);
        para[9] = objGetpara.GetPara("@ExpenceCurrency", _RequestCurrency);
        
        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_FundTransferUsedbyVoucher(string mode, DateTime _datetime, Int32 _fundcategoryid, string _receivedbywhom,Int32 _Regid,Int32 _ReceiverFcyID,decimal _ExpenceAmount,DateTime _ExpenceEntryDatetime,string _ExpenceDetails,decimal _BalAmt,Int32 _MainCTgid)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@Datetime", _datetime);
        para[2] = objGetpara.GetPara("@fundcategoryid", _fundcategoryid);
        para[3] = objGetpara.GetPara("@ReceivedbyWhome", _receivedbywhom);
        para[4] = objGetpara.GetPara("@Regid", _Regid);
        para[5] = objGetpara.GetPara("@ReceiverFcyID", _ReceiverFcyID);
        para[6] = objGetpara.GetPara("@ExpenceAmount", _ExpenceAmount);
        para[7] = objGetpara.GetPara("@ExpenceEntryDatetime", _ExpenceEntryDatetime);
        para[8] = objGetpara.GetPara("@ExpenceDetails", _ExpenceDetails);
        para[9] = objGetpara.GetPara("@BalAmount", _BalAmt);
        para[10] = objGetpara.GetPara("@FundMainCtgid", _MainCTgid);
        
        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFundDetailsAsRequestbyMainCtgid(string mode,Int32 _MainCtgID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@FundMainCtgid", _MainCtgID);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFundDetailsAsRequest(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBalanceAmtbyFundCategoryID(string mode,Int32 _FundCategoryID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@fundcategoryid", _FundCategoryID);
        
        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFundDetailsAsSending(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFundDetailsAsReceived(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateFundTransferDetailsbySending(string mode, decimal _SendingAmount, string _SendingByWhome, string _SendingCurrency, string _TellyNo, string _SendingRemark, Int32 _fundamtid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@SendingAmount", _SendingAmount);
        para[2] = objGetpara.GetPara("@SendingByWhome", _SendingByWhome);
        para[3] = objGetpara.GetPara("@SendingCurrency", _SendingCurrency);
        para[4] = objGetpara.GetPara("@TellyNo", _TellyNo);
        para[5] = objGetpara.GetPara("@SendingRemark", _SendingRemark);
        para[6] = objGetpara.GetPara("@fundamtid", _fundamtid);

        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateFundRequestAction(string mode, Int32 _FundMainCtgid,string _MonthYear)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@FundMainCtgid", _FundMainCtgid);
        para[2] = objGetpara.GetPara("@MonthYear", _MonthYear);

        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateFundTransferDetailsbyReceiver(string mode, decimal _ActualAmount, string _Currency, decimal _ConvertValue, string _ReceivedbyWhome
        , DateTime _ReceivedDatetime, string _FinalRemark, Int32 _fundamtid, decimal _BalAmt)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@ActualAmount", _ActualAmount);
        para[2] = objGetpara.GetPara("@Currency", _Currency);
        para[3] = objGetpara.GetPara("@ConvertValue", _ConvertValue);
        para[4] = objGetpara.GetPara("@ReceivedbyWhome", _ReceivedbyWhome);
        para[5] = objGetpara.GetPara("@ReceivedDatetime", _ReceivedDatetime);
        para[6] = objGetpara.GetPara("@FinalRemark", _FinalRemark);
        para[7] = objGetpara.GetPara("@fundamtid", _fundamtid);
        para[8] = objGetpara.GetPara("@BalAmount", _BalAmt);

        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertFundExpenceDetails(string mode, Int32 _fundcategoryid, decimal _ExpenceAmount, string _ExpenceDetails, Int32 _Regid, DateTime _Datetime, Int32 _FundVoucherno)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@fundcategoryid", _fundcategoryid);
        para[2] = objGetpara.GetPara("@ExpenceAmount", _ExpenceAmount);
        para[3] = objGetpara.GetPara("@ExpenceDetails", _ExpenceDetails);
        para[4] = objGetpara.GetPara("@Regid", _Regid);
        para[5] = objGetpara.GetPara("@Datetime", _Datetime);
        para[6] = objGetpara.GetPara("@FundVoucherno", _FundVoucherno);

        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateVoucherNoForExpences(string mode, Int32 _FundVoucherno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@FundVoucherno", _FundVoucherno);
        
        try
        {
            dal.IUD("IU_FundSection", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable InsertFundVoucherNoGenerated(string mode, Int32 _regid, DateTime _Datetime)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@Datetime", _Datetime);
        para[2] = objGetpara.GetPara("@Regid", _regid);

        try
        {
            dt = dal.SelectByPara("IU_FundSection", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertUgfVoucherRaise(string mode, DateTime _date, decimal _debitenote, Int32 _regid, Int32 _fcyid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", _date);
        para[2] = objGetpara.GetPara("@debitamount", _debitenote);
        para[3] = objGetpara.GetPara("@regid", _regid);
        para[4] = objGetpara.GetPara("@fcyid", _fcyid);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable factorypeetycashlistDetailsbyregid(string mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@regid", _regid);

        try
        {
            dt = dal.SelectByPara("HR_IU_EmployeeDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetDebitDetailsbyID(string mode, Int32 _UniteItemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@uniteitemid", _UniteItemid);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable sumfactorypeetycashlistDetailsbyregid(string mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@regid", _regid);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updatefactorypeetycashlistDetailsbyregid(string mode, Int32 _uniteitemid, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@regid", _regid);
        para[2] = objGetpara.GetPara("@uniteitemid", _uniteitemid);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Getdetailsbyugfpettycash1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("HR_IU_EmployeeDetails1", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getdetailsbyugfpettycash111(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("HR_IU_EmployeeReport", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Getdetailsbyugfpettycash(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("HR_IU_EmployeeDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getdetailsbyugfpettycash11(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("HR_IU_EmployeeDetails1", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }



    public void Insert_ugfitempettycash(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@empid", objp.Empid);
        para[2] = objGetpara.GetPara("@supplierid", objp.Supplierid);
        para[3] = objGetpara.GetPara("@subcategoryid", objp.Subcategoryid);
        para[4] = objGetpara.GetPara("@Debitamount", objp.Debitamount);
        para[5] = objGetpara.GetPara("@regid", objp.Regid);
        para[6] = objGetpara.GetPara("@isactive", objp.Isactive);
        para[7] = objGetpara.GetPara("@paidbywhome", objp.Requestedfor);
        para[8] = objGetpara.GetPara("@remark", objp.Remark);
        para[9] = objGetpara.GetPara("@paymentmode", objp.Paymentmode);
        para[10] = objGetpara.GetPara("@invoiceno", objp.Invoiceno);
        para[11] = objGetpara.GetPara("@datetime", objp.Datetime);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void insert_ugfpettycashinwordandoutword(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[14];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@fcyid", objp.Fcyid);
        para[2] = objGetpara.GetPara("@datetime", objp.Datetime);
        para[3] = objGetpara.GetPara("@creaditamount", objp.Creaditamount);
        para[4] = objGetpara.GetPara("@debitamount", objp.Debitamount);
        para[5] = objGetpara.GetPara("@isactive", objp.Isactive);
        para[6] = objGetpara.GetPara("@regid", objp.Regid);
        para[7] = objGetpara.GetPara("@description", objp.Remark);
        para[8] = objGetpara.GetPara("@balanceamount", objp.Balanceamt);
        para[9] = objGetpara.GetPara("@lastupdateddatetime", objp.Datetime);
        para[10] = objGetpara.GetPara("@uniteitemid", objp.Unititemid);
        para[11] = objGetpara.GetPara("@tellydate", objp.TellyDate);
        para[12] = objGetpara.GetPara("@tellyvoucherno", objp.TellyVoucherNo);
        para[13] = objGetpara.GetPara("@chequeno", objp.Chequeno);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void UpdatePattyCashbyID(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@requestedfor", objp.Requestedfor);
        para[2] = objGetpara.GetPara("@petteycashcategroyid", objp.Petteycashcategroyid);
        para[3] = objGetpara.GetPara("@idno", objp.Idno);
        para[4] = objGetpara.GetPara("@details", objp.Details);
        para[5] = objGetpara.GetPara("@invoiceno", objp.Invoiceno);
        para[6] = objGetpara.GetPara("@supplierid", objp.Supplierid);
        para[7] = objGetpara.GetPara("@billno", objp.Billno);
        para[8] = objGetpara.GetPara("@requestamt", objp.Requestamt);
        para[9] = objGetpara.GetPara("@petteycashsubcategroyid", objp.Subcategoryid);
        para[10] = objGetpara.GetPara("@fcyid", objp.Fcyid);
        para[11] = objGetpara.GetPara("@type", objp.Paymentmode);
        para[12] = objGetpara.GetPara("@requestid", objp.Requestid);

        try
        {
            dal.IUD("IU_PETTYCASH", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void insert_request(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[19];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objp.Datetime);
        para[2] = objGetpara.GetPara("@pettycastid", objp.Pettycastid);
        para[3] = objGetpara.GetPara("@requestby", objp.Requestby);
        para[4] = objGetpara.GetPara("@requestedfor", objp.Requestedfor);
        para[5] = objGetpara.GetPara("@petteycashcategroyid", objp.Petteycashcategroyid);
        para[6] = objGetpara.GetPara("@idno", objp.Idno);
        para[7] = objGetpara.GetPara("@periodfrom", objp.Periodfrom);
        para[8] = objGetpara.GetPara("@periodto", objp.Periodto);
        para[9] = objGetpara.GetPara("@details", objp.Details);
        para[10] = objGetpara.GetPara("@invoiceno", objp.Invoiceno);
        para[11] = objGetpara.GetPara("@supplierid", objp.Supplierid);
        para[12] = objGetpara.GetPara("@billno", objp.Billno);
        para[13] = objGetpara.GetPara("@requestamt", objp.Requestamt);
        para[14] = objGetpara.GetPara("@isactive", objp.Isactive);
        para[15] = objGetpara.GetPara("@petteycashsubcategroyid", objp.Subcategoryid);
        para[16] = objGetpara.GetPara("@fcyid", objp.Fcyid);
        para[17] = objGetpara.GetPara("@buyercode", objp.Buyercode);
        para[18] = objGetpara.GetPara("@type", objp.Paymentmode);

        try
        {
            dal.IUD("IU_PETTYCASH", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void insert(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objp.Datetime);
        para[2] = objGetpara.GetPara("@totalamt", objp.Totalamt);
        para[3] = objGetpara.GetPara("@regid", objp.Regid);

        try
        {
            dal.SelectByPara("IU_PETTYCASH", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable petteycashsupplier_insert(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objp.Datetime);
        para[2] = objGetpara.GetPara("@suppliername", objp.Suppliername);
        para[3] = objGetpara.GetPara("@regid", objp.Regid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable petteycashsubcategory_insert(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objp.Datetime);
        para[2] = objGetpara.GetPara("@subcategoryname", objp.Subcategoryname);
        para[3] = objGetpara.GetPara("@categoryid", objp.Categoryid);
        para[4] = objGetpara.GetPara("@regid", objp.Regid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable petteycashcategory_insert(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objp.Datetime);
        para[2] = objGetpara.GetPara("@categoryname", objp.Categoryname);
        para[3] = objGetpara.GetPara("@regid", objp.Regid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpettrycashsupplier(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpettrycashcategorylist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettycashReport(string mode, string _Ctg, string _SubCtg)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@categoryname", _Ctg);
        para[2] = objGetpara.GetPara("@subcategoryname", _SubCtg);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpettrycashsubcategorylistbycategoryid(string mode, Int32 _Categoryid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@petteycashcategroyid", _Categoryid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable generatepettrycashcategorylistbycashiorBYUSER(string mode, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@REGID", _REGID);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable generatepettrycashcategorylistbycashior(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckPettycashCatgexistornot(string mode, string _Ctgname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@categoryname", _Ctgname);

        try
        {
            dt = dal.GetTable("IU_PETTYCASH", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Checktransferemployeeexistornot(string mode, Int32 _CtgID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@requestid", _CtgID);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CheckPettycashSubCatgexistornot(string mode, string _SubCtgname, Int32 _CtgID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@subcategoryname", _SubCtgname);
        para[2] = objGetpara.GetPara("@categoryid", _CtgID);


        try
        {
            dt = dal.GetTable("IU_PETTYCASH", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable generatepettrycashcategorylistbycashiornumber(string mode, Int32 _pettyno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pettycastid", _pettyno);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updaterequestnumberbycashior1(string mode, Int32 _pettycashid, Int32 _requestid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pettycastid", _pettycashid);
        para[2] = objGetpara.GetPara("@requestid", _requestid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updaterequestnumberbycashior(string mode, Int32 _pettycashid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pettycastid", _pettycashid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepettycast_approved(string mode, Int32 _approvedbywhom, Int32 _pettycashid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@approvedbywhom", _approvedbywhom);
        para[2] = objGetpara.GetPara("@pettycastid", _pettycashid);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable generatepettrycashcategorylistbycashior_APPROVED(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATECHECKQUANDPAID_PETTRYCASH(string mode, Int32 _approvedbywhom, string _pettrycashtellyno, string _withdrawnbywhom, string _chequeno, Int32 _pettycashid)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@approvedbywhom", _approvedbywhom);
        para[2] = objGetpara.GetPara("@pettycastid", _pettycashid);
        para[3] = objGetpara.GetPara("@pettrycashtellyno", _pettrycashtellyno);
        para[4] = objGetpara.GetPara("@chequeno", _chequeno);
        para[5] = objGetpara.GetPara("@withdrawnby", _withdrawnbywhom);

        try
        {
            dt = dal.SelectByPara("IU_PETTYCASH", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
}

