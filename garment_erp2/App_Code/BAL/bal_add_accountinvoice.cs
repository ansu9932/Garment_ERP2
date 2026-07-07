using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class bal_add_accountinvoice
{
    public bal_add_accountinvoice()
    {

        //Constructor :
        //Initially  Contructor Created..!

    }
    BAL_GetPara objGetpara = new BAL_GetPara();
    BAL_GetPara objPara = new BAL_GetPara();


    public void UpdateGrv_TrimsSection(string mode, decimal _GrossAmount, decimal _TotalSalesExcludingVat,decimal _NetAmountIncluding,Int32 _grvno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@GrossAmount", _GrossAmount);
            para[2] = objPara.GetPara("@TotalSalesExcludingVat", _TotalSalesExcludingVat);
            para[3] = objPara.GetPara("@NetAmountIncluding", _NetAmountIncluding);
            para[4] = objPara.GetPara("@grvno", _grvno);
            

            obj.IUD("IUD_AccountSection", para);



        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    /*JE*/
    public DataTable searchGOODSDELEVERTOTM_CHILDinvoice1(string mode, string _invoiceno, double _totalAM, double _Finalamt, double _Vat, string _txtAmtwrd)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _invoiceno);
            para[2] = objPara.GetPara("@totalAM", Convert.ToString(_totalAM));
            para[3] = objPara.GetPara("@Finalamt", Convert.ToString(_Finalamt));
            para[4] = objPara.GetPara("@Vat", Convert.ToString(_Vat));
            para[5] = objPara.GetPara("@txtamtinwrd", Convert.ToString(_txtAmtwrd));

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void InsertVatDataList(string mode, decimal _VatDiscount, Int32 _AccountInvoiceID, DateTime _datetime, Int32 _regid, decimal _VatAmt, decimal _ttlsalesexcludingamt
        , string _Currencyname, string _VatPaidReference, string _Tellyno, string _TellyDate, string _Tellypostedbywhome)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@VatDiscount", _VatDiscount);
            para[2] = objPara.GetPara("@accountinvoiceid", _AccountInvoiceID);
            para[3] = objPara.GetPara("@datetime", _datetime);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@VatAmount", _VatAmt);
            para[6] = objPara.GetPara("@Currencyname", _Currencyname);
            para[7] = objPara.GetPara("@VatPaidReference", _VatPaidReference);
            para[8] = objPara.GetPara("@TellyNo", _Tellyno);
            para[9] = objPara.GetPara("@TellyDate", _TellyDate);
            para[10] = objPara.GetPara("@TellyPostedbywhome", _Tellypostedbywhome);
            para[11] = objPara.GetPara("@ttlsaleexcludingvatamt", _ttlsalesexcludingamt);


            obj.IUD("IUD_AccountSection", para);



        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void INSERT_ADDITIONALCHARGES(string mode,Int32 _regid,string _Additionalcharges)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _regid);
            para[2] = objPara.GetPara("@additionname", _Additionalcharges);


            obj.IUD("IUD_AccountSection", para);



        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateChangeFcybypoid(string mode, Int32 _Poid,string _ChangeFactoryname)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _Poid);
            para[2] = objPara.GetPara("@factoryname", _ChangeFactoryname);


            obj.IUD("IU_CHECKLIST", para);



        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckClosingStockemtentrybydate(string mode, string _from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtclosingdate", _from);
            

            dt = obj.GetTable("PackingList_New", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable DATEWISE_SALES_POLIST(string mode, string _from, string _to,string _brandname)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);
            para[3] = objPara.GetPara("@BRANDNAME", _brandname);


            dt = obj.GetTable("SP_SALESREPORT", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetBrandnamebydatewise(string mode, string _from,string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);


            dt = obj.GetTable("SP_SALESREPORT", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable CheckGetTrimsPurchaseOrderPaidAmtbyLpono(string mode, Int32 _Lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _Lpono);


            dt = obj.GetTable("IU_PaymentProcedure1", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPerformaInvoicebyID(string mode,Int32 _PerformaInv)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PerformaInvoiceNo", _PerformaInv);


            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPerformaInvoiceList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);


            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckposhipedornotByEnquiryID(string mode, Int32 _buyerenquiryid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _buyerenquiryid);


            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void InsertPaymentApprovalCommentHistry_fABRIC(string mode, Int32 _Lpono,string _username, string _comment)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPONO", _Lpono);
            para[2] = objPara.GetPara("@commentlist", _comment);
            para[3] = objPara.GetPara("@username", _username);
            para[4] = objPara.GetPara("@type", "FABRIC");


            obj.IUD("IU_PaymentProcedure1", para);



        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateApprovalFabricbyAuthrizedPerson1(string mode, Int32 _Lpono, string _AuthorizedPerson, string _comment)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPONO", _Lpono);
            para[2] = objPara.GetPara("@Approvedbywhome", _AuthorizedPerson);
            para[3] = objPara.GetPara("@COMMENT", _comment);


            obj.IUD("IU_PaymentProcedure1", para);



        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateApprovalFabricbyAuthrizedPerson(string mode, Int32 _Lpono,string _AuthorizedPerson)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPONO", _Lpono);
            para[2] = objPara.GetPara("@Approvedbywhome", _AuthorizedPerson);
            

            obj.IUD("IU_PaymentProcedure1", para);
            


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricPaymentApprovalSp(string mode, Int32 _Lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPONO", _Lpono);


            dt = obj.GetTable("IU_PaymentProcedure1", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettyCashStampingChargebyRequestID(string mode, Int32 _RequestID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestid", _RequestID);


            dt = obj.GetTable("HR_AGENCYPROFILE", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void UpdateInvoiceBasicDetails(string mode, string _invoicepattern,string _challenno,string _voy,string _vessel,string _containersize,string _containerno,string _awbno,string _shipmode,DateTime _datetime,string _byseadate,Int32 _portofloading,string _deleveryterms,string _asnno,string _portofdestination)
    {
        SqlParameter[] para = new SqlParameter[15];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoicepattern", _invoicepattern);
            para[2] = objPara.GetPara("@challenno", _challenno);
            para[3] = objPara.GetPara("@voy", _voy);
            para[4] = objPara.GetPara("@vessel", _vessel);
            para[5] = objPara.GetPara("@containersize", _containersize);
            para[6] = objPara.GetPara("@containerno", _containerno);
            para[7] = objPara.GetPara("@awbno", _awbno);
            para[8] = objPara.GetPara("@datetime", _datetime);
            para[9] = objPara.GetPara("@byseadate", _byseadate);
            para[10] = objPara.GetPara("@portofloading", _portofloading);
            para[11] = objPara.GetPara("@DELEVERYTERMS", _deleveryterms);
            para[12] = objPara.GetPara("@iggbuyerorderno", _asnno);
            para[13] = objPara.GetPara("@portofdestination", _portofdestination);
            para[14] = objPara.GetPara("@shipmode", _shipmode);

            obj.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFabricExcessPaymentCheckPOINTBYLPONO(string mode, Int32 _LPONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPONO", _LPONO);


            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;


        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdatePaymentconfirmation(string mode, Int32 _outstandingid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@paymentid", _outstandingid);

            obj.IUD("IU_PaymentProcedure1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateOutStandingClearBYId(string mode, Int32 _outstandingid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@outstandingid", _outstandingid);
            
            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetTrimsInvoiceBaseListbyinvoiceno(string mode, string _Invoiceno,string _suppliername)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _Invoiceno);
            para[2] = objPara.GetPara("@suppliername", _suppliername);

            dt = obj.GetTable("IU_TrimsDetails", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ListOFOutStandingBalanceInvoicelist1(string mode, string _brandname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _brandname);
            
            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable ListOFOutStandingBalanceInvoicelist(string mode,string _Year,string _brandname)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _brandname);
            para[2] = objPara.GetPara("@year", _Year);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDebiteNotListbyPendingApproval(string mode, Int32 _CustomerID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@cusid", _CustomerID);
            
            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPartyOutstandingSummary(string mode, Int32 _CustomerID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@CUSID", _CustomerID);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable ReceivedVoucherBaseCustomerID(string mode, Int32 _CustomerID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@CUSID", _CustomerID);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetDebiteNotListbyPendingApproval1(string mode, Int32 _CustomerID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@cusid", _CustomerID);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetInvoiceListbyPartywise(string mode, string _brandname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _brandname);
            
            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ListOfOutstandingInvoice(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetOutStandingClearListAll(string mode,Int32 _OutStandngID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@outstandingid", _OutStandngID);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetOutStandingClear1(string mode,Int32 _Custid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@cusid", _Custid);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetOutStandingClear(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OutStandingClear(string mode, Int32 _BankID,Int32 _ChequeNo,DateTime _chequedate,decimal _chequeamt,string _currencyname,DateTime _entrydatetime,Int32 _regid, Int32 _custid)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@bankid", _BankID);
            para[2] = objPara.GetPara("@chequeno", _ChequeNo);
            para[3] = objPara.GetPara("@chequedate", _chequedate);
            para[4] = objPara.GetPara("@chequeamt", _chequeamt);
            para[5] = objPara.GetPara("@currencyname", _currencyname);
            para[6] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[7] = objPara.GetPara("@regid", _regid);
            para[8] = objPara.GetPara("@CUSID", _custid);

            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OutStandingDebiteNo11(string mode, Int32 _outstandingId, string __DebiteNoNumber, decimal _DebiteAmt, string _Reason, DateTime _entrydatetime, Int32 _regid, string _type,Int32 _custid)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@outstandingId", _outstandingId);
            para[2] = objPara.GetPara("@DebiteNoNumber", __DebiteNoNumber);
            para[3] = objPara.GetPara("@DebiteAmt", _DebiteAmt);
            para[4] = objPara.GetPara("@Reason", _Reason);
            para[5] = objPara.GetPara("@EntryDate", _entrydatetime);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@type", _type);
            para[8] = objPara.GetPara("@CUSID", _custid);

            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OutStandingDebiteNo1(string mode, Int32 _outstandingId, string __DebiteNoNumber, decimal _DebiteAmt, string _Reason, DateTime _entrydatetime, Int32 _regid,string _type)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@outstandingId", _outstandingId);
            para[2] = objPara.GetPara("@DebiteNoNumber", __DebiteNoNumber);
            para[3] = objPara.GetPara("@DebiteAmt", _DebiteAmt);
            para[4] = objPara.GetPara("@Reason", _Reason);
            para[5] = objPara.GetPara("@EntryDate", _entrydatetime);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@type", _type);

            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OutStandingDebiteNo111(string mode, Int32 _outstandingId, string __DebiteNoNumber, decimal _DebiteAmt, string _Reason, DateTime _entrydatetime, Int32 _regid,Int32 _custid)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@outstandingId", _outstandingId);
            para[2] = objPara.GetPara("@DebiteNoNumber", __DebiteNoNumber);
            para[3] = objPara.GetPara("@DebiteAmt", _DebiteAmt);
            para[4] = objPara.GetPara("@Reason", _Reason);
            para[5] = objPara.GetPara("@EntryDate", _entrydatetime);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@CUSID", _custid);
            

            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_OutStandingDebiteNo(string mode, Int32 _outstandingId,  string __DebiteNoNumber,decimal _DebiteAmt,string _Reason, DateTime _entrydatetime, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@outstandingId", _outstandingId);
            para[2] = objPara.GetPara("@DebiteNoNumber", __DebiteNoNumber);
            para[3] = objPara.GetPara("@DebiteAmt", _DebiteAmt);
            para[4] = objPara.GetPara("@Reason", _Reason);
            para[5] = objPara.GetPara("@EntryDate", _entrydatetime);
            para[6] = objPara.GetPara("@regid", _regid);
            
            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OutStandingClearList1(string mode, Int32 _InvoiceNo, DateTime _entrydatetime, decimal _BalanceAmt, Int32 _regid, string _Remark, string _status, Int32 _customerid, string _invoicetype)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _InvoiceNo);
            para[2] = objPara.GetPara("@balanceamt", _BalanceAmt);
            para[3] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@remark", _Remark);
            para[6] = objPara.GetPara("@status", _status);
            para[7] = objPara.GetPara("@CUSID", _customerid);
            para[8] = objPara.GetPara("@InvoiceType", _invoicetype);

            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_OutStandingClearList(string mode, Int32 _InvoiceNo, DateTime _entrydatetime, decimal _BalanceAmt, Int32 _regid, string _Remark,string _status)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _InvoiceNo);
            para[2] = objPara.GetPara("@balanceamt", _BalanceAmt);
            para[3] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@remark", _Remark);
            para[6] = objPara.GetPara("@status", _status);
            
            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateFabricItembyLpoitemid1(string mode, Int32 _lpoitemid, string _bUYERCODE)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPOITEMID", _lpoitemid);
            para[2] = objPara.GetPara("@BUYERCODE", _bUYERCODE);

            obj.IUD("IU_PaymentProcedure1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateFabricItembyLpoitemid2(string mode, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPOITEMID", _lpoitemid);

            obj.IUD("IU_PaymentProcedure1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateFabricItembyLpoitemid(string mode, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@LPOITEMID", _lpoitemid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdatePaymentStatus_RealEstate(string mode, DateTime _readytomakepaymentconfirmation, Int32 _requestid, string _ConfiUsername)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _requestid);
            para[2] = objPara.GetPara("@ConfirmedPaymentBYWhome", _ConfiUsername);

            obj.IUD("IU_RealState", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Update_PaymentUnderProcessONlyPettycash(string mode, DateTime _readytomakepaymentconfirmation, Int32 _requestid, string _ConfiUsername)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@readytomakepaymentconfirmation", _readytomakepaymentconfirmation);
            para[2] = objPara.GetPara("@requestid", _requestid);
            para[3] = objPara.GetPara("@ConfirmedPaymentBYWhome", _ConfiUsername);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BindListOfSupplier(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable PendingFabricPurchaseOrderListApprovalList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara1("IU_AccountPaymentProcess", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary111(string mode, string _Suppliername, string _Invoiceno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SUPPLIERNAME", _Suppliername);
            para[2] = objPara.GetPara("@invoiceno", _Invoiceno);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable RDYTOGENERATDTRIMSVC_OnlySupplier(string mode,string _Suppliername)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SUPPLIERNAME", _Suppliername);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable RDYTOGENERATDFABRICVC_sum(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateFabricItemIspaymentrequestedfalse(string mode, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpoitemid", _lpoitemid);

            obj.IUD("IU_PaymentProcedure1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Insert_FabricPaymentProcess_Summary(string mode, DateTime _readytomakepaymentconfirmation, string _paymentmode, Int32 _Lpono, decimal _paidamt, Int32 _regid, string _buyercode)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@entrydatetime", _readytomakepaymentconfirmation);
            para[2] = objPara.GetPara("@paymentmode", _paymentmode);
            para[3] = objPara.GetPara("@paidamt", _paidamt);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@lpono", _Lpono);
            para[6] = objPara.GetPara("@buyercode", _buyercode);
            
            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Insert_FabricPaymentProcess_Summary_Action(string mode, DateTime _readytomakepaymentconfirmation, string _paymentmode, Int32 _Lpono, decimal _paidamt, Int32 _regid, string _buyercode,decimal _Value,string _Valuetype)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@entrydatetime", _readytomakepaymentconfirmation);
            para[2] = objPara.GetPara("@paymentmode", _paymentmode);
            para[3] = objPara.GetPara("@paidamt", _paidamt);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@lpono", _Lpono);
            para[6] = objPara.GetPara("@buyercode", _buyercode);
            para[7] = objPara.GetPara("@Value", _Value);
            para[8] = objPara.GetPara("@ValueType", _Valuetype);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_FabricPaymentProcess(string mode, DateTime _readytomakepaymentconfirmation, Int32 _Lpono, decimal _paidamt, Int32 _buyercode, Int32 _regid, Int32 _fcyid, Int32 _lpoitemid, Int32 _PaymentID)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", _readytomakepaymentconfirmation);
            para[2] = objPara.GetPara("@lpono", _Lpono);
            para[3] = objPara.GetPara("@paidamt", _paidamt);
            para[4] = objPara.GetPara("@buyercode", _buyercode);
            para[5] = objPara.GetPara("@regid", _regid);
            para[6] = objPara.GetPara("@fcyid", _fcyid);
            para[7] = objPara.GetPara("@lpoitemid", _lpoitemid);
            para[8] = objPara.GetPara("@paymentid", _PaymentID);

            obj.IUD("IU_PaymentProcedure1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdatePidbyRequestID(string mode, Int32 _Requestid, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _Requestid);
            para[2] = objPara.GetPara("@pid", _paymentid);

            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Update_RealEstate_Payment(string mode, Int32 _Requestid, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _Requestid);
            para[2] = objPara.GetPara("@paymentid", _paymentid);

            obj.IUD("IU_RealState", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Update_PaymentUnderProcess_sTAMPING(string mode, Int32 _Requestid, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestid", _Requestid);
            para[2] = objPara.GetPara("@paymentid", _paymentid);

            obj.IUD("HR_AGENCYPROFILE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Update_PaymentUnderProcess_PettyCashe(string mode, Int32 _Requestid, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestid", _Requestid);
            para[2] = objPara.GetPara("@paymentid", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Update_PaymentUnderProcess_PettyCashe1(string mode, Int32 _Requestid, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestid", _Requestid);
            para[2] = objPara.GetPara("@paymentid", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateInAndOutPaymentProcess1(string mode, Int32 _CTgID, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@AscID", _CTgID);
            para[2] = objPara.GetPara("@PaymentID", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateInAndOutPaymentProcess(string mode, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PaymentID", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricPurchaseOrderPaidAmtbyLpono(string mode, Int32 _LPONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _LPONO);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetAmtInwordbyzero1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara1("IU_accountinvoice_REPORTJE", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetAmtInwordbyzero(string mode, Int32 _fwid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fwid", _fwid);

            dt = obj.SelectByPara1("IU_accountinvoice_REPORTJE", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPdateFWIDbyzero(string mode, Int32 _fwid, string _AmtInword)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fwid", _fwid);
            para[2] = objPara.GetPara("@AmtInword", _AmtInword);

            obj.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }



    public DataTable Insert_FashionWorldInv(string mode, Int32 _BRANDID, Int32 _Regid, DateTime _entrydatetime, Int32 _dononumber, DateTime _dodate, string _itemdescription, Int32 _qty, string _uom, decimal _unitprice, string _currencyname, decimal _ttlamt)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _Regid);
            para[2] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[3] = objPara.GetPara("@donumber", _dononumber);
            para[4] = objPara.GetPara("@dodate", _dodate);
            para[5] = objPara.GetPara("@itemdescription", _itemdescription);
            para[6] = objPara.GetPara("@qty", _qty);
            para[7] = objPara.GetPara("@uom", _uom);
            para[8] = objPara.GetPara("@unitprice", _unitprice);
            para[9] = objPara.GetPara("@currencyname", _currencyname);
            para[10] = objPara.GetPara("@totalamt", _ttlamt);
            para[11] = objPara.GetPara("@brandid", _BRANDID);

            //obj.IUD("IU_PaymentProcedure", para);
            dt = obj.SelectByPara1("IU_accountinvoice_REPORTJE", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable InsertBuyerCode(string mode, String _BuyerCode, DateTime _entrydatetim, Int32 _Fcyid, Int32 _regid, string _CTG)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@BuyerCode", _BuyerCode);
            para[2] = objPara.GetPara("@fcyid", _Fcyid);
            para[3] = objPara.GetPara("@regid", _regid);
            para[4] = objPara.GetPara("@ctgname", _CTG);
            para[5] = objPara.GetPara("@entrydatetime", _entrydatetim);

            //obj.IUD("IU_PaymentProcedure", para);
            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable InsertPaymentcm(string mode, String _Paymentcode, Int32 _Fcyid, Int32 _Bankid, string _PaymentType, DateTime _entrydatetim, string _currencyname, string _remark, Int32 _regid, string _ChequeNo, string _ChequeDate, Int32 _number,decimal _finalamt)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@paymentcode", _Paymentcode);
            para[2] = objPara.GetPara("@fcyid", _Fcyid);
            para[3] = objPara.GetPara("@bankid", _Bankid);
            para[4] = objPara.GetPara("@paymenttype", _PaymentType);
            para[5] = objPara.GetPara("@entrydatetime", _entrydatetim);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@currencyname", _currencyname);
            para[8] = objPara.GetPara("@remark", _remark);
            para[9] = objPara.GetPara("@ChequeNo", _ChequeNo);
            para[10] = objPara.GetPara("@ChequeDate", _ChequeDate);
            para[11] = objPara.GetPara("@number", _number);
            para[12] = objPara.GetPara("@FINALAMT", _finalamt);

            //obj.IUD("IU_PaymentProcedure", para);
            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable InsertPaymentEMT(string mode, String _Paymentcode, Int32 _Fcyid, Int32 _Bankid, string _PaymentType, DateTime _entrydatetim, string _currencyname, string _remark, Int32 _regid, string _ChequeNo, string _ChequeDate, Int32 _number)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@paymentcode", _Paymentcode);
            para[2] = objPara.GetPara("@fcyid", _Fcyid);
            para[3] = objPara.GetPara("@bankid", _Bankid);
            para[4] = objPara.GetPara("@paymenttype", _PaymentType);
            para[5] = objPara.GetPara("@entrydatetime", _entrydatetim);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@currencyname", _currencyname);
            para[8] = objPara.GetPara("@remark", _remark);
            para[9] = objPara.GetPara("@ChequeNo", _ChequeNo);
            para[10] = objPara.GetPara("@ChequeDate", _ChequeDate);
            para[11] = objPara.GetPara("@number", _number);
            
            //obj.IUD("IU_PaymentProcedure", para);
            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable InsertPaymentfABRIC(string mode, String _Paymentcode, Int32 _Fcyid, Int32 _Bankid, string _PaymentType, DateTime _entrydatetim, string _currencyname, string _remark, Int32 _regid, string _ChequeNo, string _ChequeDate, Int32 _number, string _CONVERSION, Decimal _FNAMT)
    {
        SqlParameter[] para = new SqlParameter[14];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@paymentcode", _Paymentcode);
            para[2] = objPara.GetPara("@fcyid", _Fcyid);
            para[3] = objPara.GetPara("@bankid", _Bankid);
            para[4] = objPara.GetPara("@paymenttype", _PaymentType);
            para[5] = objPara.GetPara("@entrydatetime", _entrydatetim);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@currencyname", _currencyname);
            para[8] = objPara.GetPara("@remark", _remark);
            para[9] = objPara.GetPara("@ChequeNo", _ChequeNo);
            para[10] = objPara.GetPara("@ChequeDate", _ChequeDate);
            para[11] = objPara.GetPara("@number", _number);
            para[12] = objPara.GetPara("@FINALAMT", _FNAMT);
            para[13] = objPara.GetPara("@CONVERSION", _CONVERSION);

            //obj.IUD("IU_PaymentProcedure", para);
            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateInAndOutPaymentProcessbyemtdate(string mode, string _emtdate, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtdate", _emtdate);
            para[2] = objPara.GetPara("@PaymentID", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateInAndOutPaymentProcess(string mode, Int32 _emtid, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtid", _emtid);
            para[2] = objPara.GetPara("@PaymentID", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdatePaymentProcess1(string mode, DateTime _entrydatetime, Int32 _paymentid, string _Invoiceno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtclosingdate", _entrydatetime);
            para[2] = objPara.GetPara("@PaymentID", _paymentid);
            para[3] = objPara.GetPara("@stylename", _Invoiceno);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdatePaymentProcess(string mode, DateTime _entrydatetime, Int32 _paymentid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtclosingdate", _entrydatetime);
            para[2] = objPara.GetPara("@PaymentID", _paymentid);

            obj.IUD("IU_PaymentProcedure", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBuyerCode1(string mode, Int64 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);

            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBuyerCode(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckFwInvoiceExistOrNot(string mode, string _fwinvoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@forwarderinvoiceno", _fwinvoiceno);

            dt = obj.SelectByPara1("IU_customeinvoiceJE", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetCMValuePrintbyPiD(string mode, Int32 _PID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pid", _PID);

            dt = obj.SelectByPara1("IU_AccountPaymentProcess", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPaidListByPID1(string mode, Int32 _PID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pid", _PID);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFabricPaymentCodebySummaryPaid_New(string mode, Int32 _PID, Int32 _Lpono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pid", _PID);
            para[2] = objPara.GetPara("@lpono", _Lpono);

            dt = obj.SelectByPara1("IU_PaymentProcedure1", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetPaidListByPID_Realestate(string mode, Int32 _PID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pid", _PID);

            dt = obj.SelectByPara1("IU_RealState", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPaidListByPID(string mode, Int32 _PID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pid", _PID);

            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Insert_Payment_EMT(string mode, DateTime _entrydatetime, Int32 _emtinvoiceno, Int32 _accountno, Int32 _regid, string _closingdate, Int32 _servicesproviderid, Int32 _buyercode, Int32 _fcyid, string _ChargesType, decimal _TotalCharges, Int64 _emtid)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", _entrydatetime);
            para[2] = objPara.GetPara("@emtinvoiceno", _emtinvoiceno);
            para[3] = objPara.GetPara("@accountno", _accountno);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@closingdate", _closingdate);
            para[6] = objPara.GetPara("@servicechargeid", _servicesproviderid);
            para[7] = objPara.GetPara("@buyercode", _buyercode);
            para[8] = objPara.GetPara("@fcyid", _fcyid);
            para[9] = objPara.GetPara("@ChargesType", _ChargesType);
            para[10] = objPara.GetPara("@TotalCharges", _TotalCharges);
            para[11] = objPara.GetPara("@emtid", _emtid);

            dt = obj.SelectByPara1("IU_PaymentProcedure", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UPdateForwarderDetailsbyCustomeInvoice(string mode, decimal _ForwarderVat, string _ForwarderInvoiceNo, string _ForwarderName, Int32 _CustomeInv, DateTime _ForwarderConfirmationDate)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ForwarderVat", _ForwarderVat);
            para[2] = objPara.GetPara("@ForwarderInvoiceNo", _ForwarderInvoiceNo);
            para[3] = objPara.GetPara("@ForwarderName", _ForwarderName);
            para[4] = objPara.GetPara("@customeinvoiceno", _CustomeInv);
            para[5] = objPara.GetPara("@ForwarderConfirmationDate", _ForwarderConfirmationDate);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateJffInvoicebyINvoiceno(string mode, decimal _ttlqty, decimal _ttlamt, string _amtword, decimal _ttlgw, decimal _ttlnw, string _ttlvalue, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@totalqty", _ttlqty);
            para[2] = objPara.GetPara("@totalamt", _ttlamt);
            para[3] = objPara.GetPara("@AmountInWord", _amtword);
            para[4] = objPara.GetPara("@TTLGW", _ttlgw);
            para[5] = objPara.GetPara("@TTLNW", _ttlnw);
            para[6] = objPara.GetPara("@ttlvolumn", _ttlvalue);
            para[7] = objPara.GetPara("@invoiceno", _invoiceno);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateFabricAndColorOnlyFabricStage(string mode, string _fbetfno, string _fbcolor, Int32 _STYLEORDERITEMID)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@color", _fbcolor);
            para[2] = objPara.GetPara("@etfno", _fbetfno);
            para[3] = objPara.GetPara("@styleorderitemid", _STYLEORDERITEMID);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void DeleteAccountShopInvoiceItemListbyID(string mode, Int32 _SHOPINVOICEITEMID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SHOPINVOICEITEMID", _SHOPINVOICEITEMID);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateDebiteNoteNumberbydono(string mode, Int32 _debitenoteno, Int32 _dnono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@debitenoteid", _debitenoteno);
            para[2] = objPara.GetPara("@dono", _dnono);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_DebitenoteRaise_Shipment(string mode, Int32 _fromfcyid, Int32 _tofcyid, Int32 _regid, string _subjectline, string _remark, string _year)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from_fcyid", _fromfcyid);
            para[2] = objPara.GetPara("@to_fcyid", _tofcyid);
            para[3] = objPara.GetPara("@regid", _regid);
            para[4] = objPara.GetPara("@subjectline", _subjectline);
            para[5] = objPara.GetPara("@remark", _remark);
            para[6] = objPara.GetPara("@year", _year);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateBuyerBarocdebypkid(string mode, Int32 _pkid, string _barcode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pkid);
            para[2] = objPara.GetPara("@buyerbarcode", _barcode);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateShipmentlistitemdono(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@dono", objacc.Dono);
            para[2] = objPara.GetPara("@regid", objacc.Regid);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_ShpDo(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@dono", objacc.Dono);
            para[2] = objPara.GetPara("@invoiceno", objacc.Invoiceno);
            para[3] = objPara.GetPara("@waytype", objacc.Waytype);
            para[4] = objPara.GetPara("@remark", objacc.Remark);
            para[5] = objPara.GetPara("@drivername", objacc.Drivername);
            para[6] = objPara.GetPara("@fromfactoryname", objacc.Fromfactoryname);
            para[7] = objPara.GetPara("@vehicleno", objacc.Vehicleno);
            para[8] = objPara.GetPara("@username", objacc.Username);
            para[9] = objPara.GetPara("@datetime", objacc.Datetime);
            para[10] = objPara.GetPara("@towhome", objacc.Towhom);
            para[11] = objPara.GetPara("@fcyid", objacc.Fcyid);
            para[12] = objPara.GetPara("@doraisebaseon", objacc.Doraisebaseon);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_ShipInvitem(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", objacc.Poid);
            para[2] = objPara.GetPara("@datetime", objacc.Datetime);
            para[3] = objPara.GetPara("@username", objacc.Username);
            para[4] = objPara.GetPara("@fcyid", objacc.Fcyid);
            para[5] = objPara.GetPara("@regid", objacc.Regid);
            para[6] = objPara.GetPara("@custid", objacc.Custid);
            para[7] = objPara.GetPara("@invoiceno", objacc.Invoiceno);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsampleallocationlistbybrandname(string mode, string _brandname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@brandname", _brandname);

            dt = obj.GetTable("IU_auditreport", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Checkpoidbaseonfactoryidexitsornot(string mode, Int32 _fcyid, Int32 _poid, Int32 _custid, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fcyid", _fcyid);
            para[2] = objPara.GetPara("@poid", _poid);
            para[3] = objPara.GetPara("@custid", _custid);
            para[4] = objPara.GetPara("@invoiceno", _invoiceno);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetDebiteNoteNumberbydono(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ShipmntDolist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ShipmntDolistbydono(string mode, Int32 _dono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@DONO", _dono);

            dt = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ShipmentDowiseCMDebiteNoteListbydebiteno(string mode, Int32 _debitenoteid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@debitenoteid", _debitenoteid);

            dt = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetShipmentDeleveryDoItemListbyzero(string mode, Int32 _Regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@REGID", _Regid);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDonoBaseOnFactorywise1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDonoBaseOnFactorywise(string mode, Int32 _fcyid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fcyid", _fcyid);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetReadyGoodsListPOListbyINVNO(string mode, Int32 _Invno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _Invno);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable LandmarchBuyerBarcodeReadingbyponoandinvoiceno(string mode, string _pono, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);
            para[2] = objPara.GetPara("@invoiceno", _invoiceno);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetReadyGoodsListPOListbyPONO(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable ListOfReconcilationDatewise(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFactoryListOnly(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetInvoiceDetailsbyInvoiceTypeAndCustomername(string mode, string _INVOICETYPE, string _COMPANYNAME)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@InoviceType", _INVOICETYPE);
            para[2] = objPara.GetPara("@companyname", _COMPANYNAME);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateIsoutstandingByInvoiceno_Rowmaterial(string mode, string _Invoiceno, string _tallyupdatebywhom, string _taillyno, string _datetimeoftailly, decimal _tallyamount)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno11", _Invoiceno);
            para[2] = objPara.GetPara("@taillyupdatebywhom", _tallyupdatebywhom);
            para[3] = objPara.GetPara("@taillyno", _taillyno);
            para[4] = objPara.GetPara("@taillydatetime", _datetimeoftailly);
            para[5] = objPara.GetPara("@tallyamount", _tallyamount);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateIsoutstandingByInvoiceno(string mode, Int32 _Invoiceno, string _tallyupdatebywhom, string _taillyno, string _datetimeoftailly,decimal _tallyamount)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno1", _Invoiceno);
            para[2] = objPara.GetPara("@taillyupdatebywhom", _tallyupdatebywhom);
            para[3] = objPara.GetPara("@taillyno", _taillyno);
            para[4] = objPara.GetPara("@taillydatetime", _datetimeoftailly);
            para[5] = objPara.GetPara("@tallyamount", _tallyamount);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetConfirmationListAccountInvoiceListbyBrandname(string mode, string _YEAR, string _COMPANYNAME)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@year", _YEAR);
            para[2] = objPara.GetPara("@companyname", _COMPANYNAME);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetConfirmationListAccountInvoiceListbyBrandname1(string mode, string _YEAR, string _COMPANYNAME)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@year", _YEAR);
            para[2] = objPara.GetPara("@brandname", _COMPANYNAME);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable ListOFOutStandingBalanceInvoicelistRowmaterialFORMATE_false(string mode, string _YEAR)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@year", _YEAR);
            
            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid(string mode, string _INVOICETYPE, string _YEAR, string _COMPANYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@InoviceType", _INVOICETYPE);
            para[2] = objPara.GetPara("@year", _YEAR);
            para[3] = objPara.GetPara("@companyname", _COMPANYNAME);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEuroToJffInvoiceList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetInvoiceDetailsbyInvoiceTypeAndYear(string mode, string _INVOICETYPE, string _YEAR)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@InoviceType", _INVOICETYPE);
            para[2] = objPara.GetPara("@year", _YEAR);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable InvoiceRegisterSummary(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_INVOICEREPORT", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UPDATEREADYTOSHIPINVOICENO(string mode, Int32 _iNVOICENO, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _iNVOICENO);
            para[2] = objPara.GetPara("@poid1", _POID);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateTrandingNumberAndInvoiceno(string mode, Int32 _iNVOICENO, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _iNVOICENO);
            para[2] = objPara.GetPara("@tradid", _POID);

            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetCustomeDutyCHGListbycLOSEDid(string mode, Int32 _closedid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@closedid", _closedid);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getcurrencyinvoicebase(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _invoiceno);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetCustomeDutyCHGListZero(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public Int32 GetMadClosedID_CustomeDutyChg(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return Convert.ToInt32(dt.Rows[0][0].ToString());
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPOBaseDetailsPINo_Confirmed(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable READYTOSHIPINVOICEBYZERO(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable READYTOSHIPINVOICEBYZERO_India(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckExitReadyToPolist(string mode, Int32 _poid, string _shipmode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@shipmode", _shipmode);

            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPerformaInvoicenoCnt(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetIndiaInvoiceNumber(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("SP_MAINJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_readytoshippolist(string mode, Int32 _poid, Int32 _Regid, string _Shipmode, Int32 _hscodeid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@regid", _Regid);
            para[3] = objPara.GetPara("@shipmode", _Shipmode);
            para[4] = objPara.GetPara("@hscodeid", _hscodeid);


            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetIndiaInvoiceNumber1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("SP_MAINJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void DeleteGetSampleListbyID(string mode, Int32 _Accountitemlist)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@accountitemlist ", _Accountitemlist);


            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckListSizewiseponoandcolor(string mode, Int32 _poid, string _size, string _color, string _pono)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@size", _size);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@pono", _pono);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BindLocationbyPoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAINJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateInvoiceNobyzeroSMSOnly(string mode, Int32 _INVOICENO, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVINDIAID", _INVOICENO);
            para[2] = objPara.GetPara("@REGID", _REGID);


            obj.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateShopInvoiceNumber(string mode, Int32 _INVOICENO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _INVOICENO);


            obj.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATEINDIAINVOICENUMBER(string mode, Int32 _INVOICENO, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVINDIAID", _INVOICENO);
            para[2] = objPara.GetPara("@REGID", _REGID);


            obj.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable gETSHOPDETAILSBYINVOICENO(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable getsuppliertoindiainvoiceprintbyinvoiceid(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invindiaid", _invoiceno);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_accountinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getjffinvoicenumber(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_customeinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getSalesTrimsinvoicenumber1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable bind_indialistbyzeron(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_accountinvoiceJE", para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void UpdateInvoiceIndiabyinvoiceno(string mode, Int32 _portid,DateTime _invoicedate,string _shipbyon,string _awbbno,string _containersize,string _containerno,string _voy,string _remark,string _vessel,Int32 _hscodeid
        ,string _portofdes,string _deleveryterms,Int32 _invoiceno,string _blno)
    {
        SqlParameter[] para = new SqlParameter[16];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@portofloading", _portid);
            para[2] = objPara.GetPara("@invoicedate", _invoicedate);
            para[3] = objPara.GetPara("@shipbyon", _shipbyon);
            para[4] = objPara.GetPara("@awbno", _awbbno);
            para[5] = objPara.GetPara("@containerno", _containerno);
            para[6] = objPara.GetPara("@size", _containersize);
            para[7] = objPara.GetPara("@voy", _voy);
            para[8] = objPara.GetPara("@REMARK", _remark);
            para[9] = objPara.GetPara("@hscodeid", _hscodeid);
            para[10] = objPara.GetPara("@vessel", _vessel);
            para[11] = objPara.GetPara("@portofdestination", _portofdes);
            para[12] = objPara.GetPara("@shipby", _shipbyon);
            para[13] = objPara.GetPara("@blno", _blno);
            para[14] = objPara.GetPara("@deleveryterms", _deleveryterms);
            para[15] = objPara.GetPara("@invindiaid", _invoiceno);

            obj.IUD("IU_ValidationSP", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void insert_IndiaInvoice(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[26];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objacc.Datetime);
            para[2] = objPara.GetPara("@portid", objacc.Portid);
            para[3] = objPara.GetPara("@rowmaterialtype", objacc.Rowmaterialtype);
            para[4] = objPara.GetPara("@invoiceqty", objacc.Invoiceqty);
            para[5] = objPara.GetPara("@regid", objacc.Regid);
            para[6] = objPara.GetPara("@invoicedate", objacc.Datetime);
            para[7] = objPara.GetPara("@NW", objacc.TTLNW);
            para[8] = objPara.GetPara("@GW", objacc.TTLGW);
            para[9] = objPara.GetPara("@TTLROLL", objacc.TTLPACKAGES);
            para[10] = objPara.GetPara("@shipbyon", objacc.Byseaon);
            para[11] = objPara.GetPara("@awbno", objacc.Awbno);
            para[12] = objPara.GetPara("@containerno", objacc.Containernumber);
            para[13] = objPara.GetPara("@size", objacc.Containersize);
            para[14] = objPara.GetPara("@voy", objacc.Voy);
            para[15] = objPara.GetPara("@REMARK", objacc.Remark);
            para[16] = objPara.GetPara("@hscodeid", objacc.Hscodeid);
            para[17] = objPara.GetPara("@ttlvolumn", objacc.Ttlvolumn);
            para[18] = objPara.GetPara("@vessel", objacc.Vessel);
            para[19] = objPara.GetPara("@invoicepattern", objacc.Invoicepattern);
            para[20] = objPara.GetPara("@portofdestination", objacc.Portofdestination);
            para[21] = objPara.GetPara("@totalamt", objacc.Totalamt);
            para[22] = objPara.GetPara("@AmountInWord", objacc.AmountInWord);
            para[23] = objPara.GetPara("@shipby", objacc.Shipmode);
            para[24] = objPara.GetPara("@blno", objacc.Blno);
            para[25] = objPara.GetPara("@deleveryterms", objacc.Deleveryterms);

            obj.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void UpdateSalesUnitPricebyGrvitemid(string mode, decimal _invoiceprice, Int32 _TrimsDonumber)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceprice", _invoiceprice);
            para[2] = objPara.GetPara("@trimsdono", _TrimsDonumber);

            DataTable dt = new DataTable();
            obj.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateSalesInvoiceNumberbydonumber(string mode, Int32 _SalesInvoiceno, Int32 _TrimsDonumber)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _SalesInvoiceno);
            para[2] = objPara.GetPara("@trimsdono", _TrimsDonumber);

            DataTable dt = new DataTable();
            obj.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateSalesInvoiceNumberbydonumber11(string mode, Int32 _SalesInvoiceno, Int32 _TrimsDonumber)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _SalesInvoiceno);
            para[2] = objPara.GetPara("@masterid", _TrimsDonumber);

            DataTable dt = new DataTable();
            obj.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }



    public DataTable InsertSalesTrimsInvoice(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[32];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objacc.Datetime);
            para[2] = objPara.GetPara("@portid", objacc.Portid);
            para[3] = objPara.GetPara("@rowmaterialtype", objacc.Rowmaterialtype);
            para[4] = objPara.GetPara("@invoiceqty", objacc.Invoiceqty);
            para[5] = objPara.GetPara("@regid", objacc.Regid);
            para[6] = objPara.GetPara("@invoicedate", objacc.Datetime);
            para[7] = objPara.GetPara("@TTLNW", objacc.TTLNW);
            para[8] = objPara.GetPara("@TTLGW", objacc.TTLGW);
            para[9] = objPara.GetPara("@TTLPACKAGES", objacc.TTLPACKAGES);
            para[10] = objPara.GetPara("@shipbyon", objacc.Byseaon);
            para[11] = objPara.GetPara("@awbno", objacc.Awbno);
            para[12] = objPara.GetPara("@containerno", objacc.Containernumber);
            para[13] = objPara.GetPara("@size", objacc.Containersize);
            para[14] = objPara.GetPara("@voy", objacc.Voy);
            para[15] = objPara.GetPara("@REMARK", objacc.Remark);
            para[16] = objPara.GetPara("@hscodeid", objacc.Hscodeid);
            para[17] = objPara.GetPara("@ttlvolumn", objacc.Ttlvolumn);
            para[18] = objPara.GetPara("@vessel", objacc.Vessel);
            para[19] = objPara.GetPara("@invoicepattern", objacc.Invoicepattern);
            para[20] = objPara.GetPara("@portofdestination", objacc.Portofdestination);
            para[21] = objPara.GetPara("@totalamt", objacc.Totalamt);
            para[22] = objPara.GetPara("@AmountInWord", objacc.AmountInWord);
            para[23] = objPara.GetPara("@shipby", objacc.Shipmode);
            para[24] = objPara.GetPara("@blno", objacc.Blno);
            para[25] = objPara.GetPara("@deleveryterms", objacc.Deleveryterms);
            para[26] = objPara.GetPara("@paymentid", objacc.Paymentid);
            para[27] = objPara.GetPara("@brandid", objacc.Brandid);
            para[28] = objPara.GetPara("@bankid", objacc.Bankid);
            para[29] = objPara.GetPara("@OtherChg", objacc.OtherChg);
            para[30] = objPara.GetPara("@OtherChgAmt", objacc.OtherChgAmt);
            para[31] = objPara.GetPara("@totalfinalamt", objacc.Finalamt);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara1("IU_accountinvoice_REPORTJE", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public void INSERT_INVOICEITEMLIST(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invindiaid", objacc.Invindiaid);
            para[2] = objPara.GetPara("@datetime", objacc.Datetime);
            para[3] = objPara.GetPara("@lpoitemid", objacc.Lpoitemid);
            para[4] = objPara.GetPara("@rowmaterialtype", objacc.Rowmaterialtype);
            para[5] = objPara.GetPara("@invoiceno", objacc.Supplierinv);
            para[6] = objPara.GetPara("@invoiceqty1", objacc.Invoiceqty);
            para[7] = objPara.GetPara("@regid", objacc.Regid);
            para[8] = objPara.GetPara("@invoicedate", objacc.Invoicedate);
            para[9] = objPara.GetPara("@NW", objacc.NW);
            para[10] = objPara.GetPara("@GW", objacc.GW);
            para[11] = objPara.GetPara("@TTLROLL", objacc.TTLROLL);
            para[12] = objPara.GetPara("@TYPE", objacc.TYPE);



            obj.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void INSERT_INVOICEITEMLIST_TRIMS(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[14];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invindiaid", objacc.Invindiaid);
            para[2] = objPara.GetPara("@datetime", objacc.Datetime);
            para[3] = objPara.GetPara("@lpoitemid", objacc.Lpoitemid);
            para[4] = objPara.GetPara("@rowmaterialtype", objacc.Rowmaterialtype);
            para[5] = objPara.GetPara("@invoiceno1", objacc.Supplierinv);
            para[6] = objPara.GetPara("@invoiceqty1", objacc.Invoiceqty);
            para[7] = objPara.GetPara("@regid", objacc.Regid);
            para[8] = objPara.GetPara("@invoicedate", objacc.Invoicedate);
            para[9] = objPara.GetPara("@NW", objacc.NW);
            para[10] = objPara.GetPara("@GW", objacc.GW);
            para[11] = objPara.GetPara("@TTLROLL", objacc.TTLROLL);
            para[12] = objPara.GetPara("@TYPE", objacc.TYPE);
            para[13] = objPara.GetPara("@PONO", objacc.PONO);



            obj.IUD("IU_AccountPaymentProcess", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void INSERT_EuroIndia(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invindiaid", objacc.Invindiaid);
            para[2] = objPara.GetPara("@datetime", objacc.Datetime);
            para[3] = objPara.GetPara("@lpoitemid", objacc.Lpoitemid);
            para[4] = objPara.GetPara("@rowmaterialtype", objacc.Rowmaterialtype);
            para[5] = objPara.GetPara("@invoiceno", objacc.Supplierinv);
            para[6] = objPara.GetPara("@regid", objacc.Regid);
            para[7] = objPara.GetPara("@invoicedate", objacc.Invoicedate);
            para[8] = objPara.GetPara("@itemdescription", objacc.ItemDescription);

            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetEuroToIndiaDoList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable deletetempsizesheetbyuserid(string mode, Int32 _regid, Int32 _boono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _regid);
            para[2] = objPara.GetPara("@hitid", _boono);


            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAINJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetAllRowMaterialCostingbyBookno(string mode, Int32 _Bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _Bookno);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable gETBOOKINGLISTBYLPONO1(string mode, Int32 _Bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _Bookno);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetTrismLpoDetailsbyLponoNumber(string mode, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable cstsheetpurchaseorderlistbylpono(string mode, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void issuedsmplelength(string _mode, string _smplelengthdetails, string _smapleissuedbywhome, decimal _issuedlength, Int32 _smpleid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@samplelengthdetails", _smplelengthdetails);
            para[2] = objPara.GetPara("@samplelengthgivenbywhom", _smapleissuedbywhome);
            para[3] = objPara.GetPara("@issuedlength", _issuedlength);
            para[4] = objPara.GetPara("@sampleid", _smpleid);


            obj.IUD("IU_CHECKLISTJE1", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable view_samplelengthistrybysampleid(string _mode, Int32 _sampleid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@sampleid", _sampleid);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable PENDINGSAMPLELENGTHLISTBYetfno(string _mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@etfno", _etfno);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable PENDINGSAMPLELENGTHLISTBYmerchid(string _mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@regid", _regid);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable PENDINGSAMPLELENGTHLISTBYSMPLEID(string _mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@SAMPLEID", _etfno);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable PENDINGSAMPLELENGTHLIST_action(string _mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cstsheetpurchaseorderlistbycheckedbydatewise(string _mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cstsheetpurchaseorderlistbycheckedbylpono(string _mode, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);
            para[1] = objPara.GetPara("@lpono", _lpono);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cstsheetpurchaseorderlist(string _mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", _mode);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateclosingstocklist(string mode, Int32 _id, Int32 _wekclosed)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@balqty", _id);
            para[2] = objPara.GetPara("@WEEKCLOSINGITEMID", _wekclosed);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_CHECKLIST", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricStockReportbyAge(string mode, Int32 _Age)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@age", _Age);
            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricStockReportbyetfno(string mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", _etfno);

            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricStockReportbyAgeDate(string mode, string _from, string _to, Int32 _Age)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);
            para[3] = objPara.GetPara("@age", _Age);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricStockReportbyDateWise_ClosingStock(string mode, string _from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricStockReportbyDateWise(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);


            DataTable dt = new DataTable();
            dt = obj.GetTable("IU_FabricStockDetails1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable fabricstockreportbydatewise(string mode, string _to)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@to", _to);


            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAINJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable AMERICALFORMATE(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _poid);


            DataTable dt = new DataTable();
            dt = obj.GetTable("SP_MAINJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updatemaintainctnbypoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);


            obj.IUD("SP_MAINJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable pckdgetdetailsbyid(string mode, Int32 _poid, Int32 _to1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@to1", _to1);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable maintainctnbypoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateenquirybyid(string mode, Int32 _styleorderitemid, Int32 _orderqty, string _color, string _etfno, Int32 _etno)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderitemid", _styleorderitemid);
            para[2] = objPara.GetPara("@orderqty", _orderqty);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@etfno", _etfno);
            para[5] = objPara.GetPara("@etno", _etno);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updateetnobybookingnumber(string mode, Int32 _etno, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderitemid", _styleorderitemid);
            para[2] = objPara.GetPara("@etno", _etno);

            obj.IUD("IU_bomlist_new", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public Int32 getbookingnumberbystyleorderitemid(string mode, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        Int32 id = 0;
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderitemid", _styleorderitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            if (ds.Rows.Count > 0)
            {
                id = Convert.ToInt32(ds.Rows[0][0].ToString());
            }
            return id;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updateenquirybyid_new(string mode, Int32 _styleorderitemid, Int32 _orderqty, string _color, string _bcr, string _etfno, Int32 _etno)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderitemid", _styleorderitemid);
            para[2] = objPara.GetPara("@orderqty", _orderqty);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@etfno", _etfno);
            para[5] = objPara.GetPara("@etno", _etno);
            para[6] = objPara.GetPara("@bcr", _bcr);


            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updategarmentvaluedetails(string mode, decimal _gmtvalue, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@newgmtvalue", _gmtvalue);
            para[2] = objPara.GetPara("@hitid", _hitid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BUYERENQUIRYSEARCHBYETFNO(string mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno1", _etfno);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getgarmentvaluedetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETBASICDETAILSBYID_ACCOUNTHISTRY(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoicehistryid", _id);



            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepriceconfirmationbyid_dropwise(string mode, decimal _newgmtvalue, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@newgmtvalue", _newgmtvalue);
            para[2] = objPara.GetPara("@hitid", _hitid);



            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepriceconfirmationbyid(string mode, string _comment, string _username, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@approvalcomment", _comment);
            para[2] = objPara.GetPara("@approvalbywhom", _username);
            para[3] = objPara.GetPara("@invoicehistryid", _id);



            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable ChangePricebyunapproved(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable merghitwiseqtypoqtyBYSTYLEWISE(string mode, Int32 styleorderid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLEORDERID", styleorderid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable accountinvoice_viewbyinvoiceno(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _invoiceno);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkhitidexistornot(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hitid", _hitid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_invoicehistryrequest(string mode, Int32 _invoiceno, string _reason, decimal _gmtvalue, decimal _newgmtvalue, string _username, Int32 _hitid, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@reason", _reason);
            para[2] = objPara.GetPara("@gmtvalue", _gmtvalue);
            para[3] = objPara.GetPara("@newgmtvalue", _newgmtvalue);
            para[4] = objPara.GetPara("@username", _username);
            para[5] = objPara.GetPara("@hitid", _hitid);
            para[6] = objPara.GetPara("@invoiceno", _invoiceno);
            para[7] = objPara.GetPara("@poid", _poid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void CopyAllbystyleorderitemid(string mode, Int32 _styleorderitemid, Int32 _orderqty, string _color, string _BCR)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@styleorderitemid", _styleorderitemid);
            para[2] = objPara.GetPara("@orderqty", _orderqty);
            para[3] = objPara.GetPara("@color", _color);
            para[4] = objPara.GetPara("@buyercolorref", _BCR);


            obj.IUD("IU_BOMCONTROL", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_convertenquirylist(string mode, string _remark, Int32 _enquiryid, string _USERNAME, Int32 _styleorderitemid, Int32 _orderqty, string _color, string _etfno, Int32 _etno)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", _remark);
            para[2] = objPara.GetPara("@buyerenquiryid", _enquiryid);
            para[3] = objPara.GetPara("@username", _USERNAME);
            para[4] = objPara.GetPara("@styleorderitemid", _styleorderitemid);
            para[5] = objPara.GetPara("@orderqty", _orderqty);
            para[6] = objPara.GetPara("@color", _color);
            para[7] = objPara.GetPara("@etfno", _etfno);
            para[8] = objPara.GetPara("@etno", _etno);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkenquiryexistingusername(string mode, Int32 _ENQUIRYNO, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _ENQUIRYNO);
            para[2] = objPara.GetPara("@regid", _regid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable enquiryconverintobookingenquiry(string mode, Int32 _ENQUIRYNO, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _ENQUIRYNO);
            para[2] = objPara.GetPara("@regid", _regid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfbdetailsbyenquiryid(string mode, Int32 _ENQUIRYNO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _ENQUIRYNO);


            DataTable ds = new DataTable();
            ds = obj.GetTable("SP_MAINJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_customedetailsbyinvoiceno(string mode, Int32 _customeinvoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@customeinvoiceno", _customeinvoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpaymentdetailsbyserviceid(string mode, Int32 _servicechargeid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SERVICECHARGEID", _servicechargeid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BALANCEPAYMENTDETAILSbyfromandto(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable invoicedeactive(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusbyinvoiceno(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkid", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BALANCEPAYMENTDETAILSbytminvoiceno(string mode, Int32 _tminvoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tminvoiceno", _tminvoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BALANCEPAYMENTDETAILS(string mode)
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

    public DataTable insertpaymentdetailsonchildinvoice(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tminvoice", objacc.Tminvoice);
            para[2] = objPara.GetPara("@paymentreceived", objacc.Paymentreceived);
            para[3] = objPara.GetPara("@paymentdate", objacc.Paymentdate);
            para[4] = objPara.GetPara("@remark", objacc.Paymentemtailprof);
            para[5] = objPara.GetPara("@datetime", objacc.Datetime);
            para[6] = objPara.GetPara("@username", objacc.Towhom);
            para[7] = objPara.GetPara("@emaillproof", objacc.Paymentemtailprof);

            para[8] = objPara.GetPara("@payemntttlreference", objacc.Paymentttlreference);
            para[9] = objPara.GetPara("@paymenttallyno", objacc.Paymenttallyno);
            para[10] = objPara.GetPara("@paymentbywhom", objacc.Paymentbywhom);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Insert_CM_PaymentProcedure(string mode,Int32 _poid,Int32 _styleorderitemid,Int32 _qty,Int32 _regid,Int32 _fromfcyid,Int32 _tofcyid,DateTime _datetime,string _Approvedbywhom)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@styleorderitemid", _styleorderitemid);
            para[3] = objPara.GetPara("@qty", _qty);
            para[4] = objPara.GetPara("@regid", _regid);
            para[5] = objPara.GetPara("@fromfcyid", _fromfcyid);
            para[6] = objPara.GetPara("@tofcyid", _tofcyid);
            para[7] = objPara.GetPara("@datetime", _datetime);

            
            para[8] = objPara.GetPara("@ApprovalBywhome", _Approvedbywhom);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateConfirmationCMPaymentbyid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@cmitemid", _poid);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatedueamtbyCHILDINVOICE(string mode, Int32 _invoiceno, decimal _dueamt)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@dueamt", _dueamt);
            para[2] = objPara.GetPara("@tminvoice", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatewknobyemtid(string mode, Int32 _emtid, string _fromandto, Int32 _wkno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@EMTID", _emtid);
            para[2] = objPara.GetPara("@from", _fromandto);
            para[3] = objPara.GetPara("@wkno", _wkno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateinandoutchargedetailsbyemtid(string mode, Int32 _serviceid, Int32 _emtid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SERVICECHARGEID", _serviceid);
            para[2] = objPara.GetPara("@EMTID", _emtid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //BALSTOCKREPORTbyemtdate
    public DataTable BALSTOCKREPORTbyemtdate(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfirstandlastdatebymonth(string mode, Int32 _M, Int32 _Y)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@Month11", _M);
            para[2] = objPara.GetPara("@Year11", _Y);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable taillyupdatebymontherinvoice1(string mode, string _taillydate, string _taillyno, string _taillyupdatebywhom, string _invoieno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@taillydate", _taillydate);
            para[2] = objPara.GetPara("@taillyno", _taillyno);
            para[3] = objPara.GetPara("@taillyupdatebywhom", _taillyupdatebywhom);
            para[4] = objPara.GetPara("@stylename", _invoieno);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara1("IU_UK_SERVICEPROVIDER", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable taillyupdatebymontherinvoice(string mode, string _taillydate, string _taillyno, string _taillyupdatebywhom, string _invoieno, string _tallyamtgbp)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@taillydate", _taillydate);
            para[2] = objPara.GetPara("@taillyno", _taillyno);
            para[3] = objPara.GetPara("@taillyupdatebywhom", _taillyupdatebywhom);
            para[4] = objPara.GetPara("@stylename", _invoieno);
            para[5] = objPara.GetPara("@tallyamtingbp", _tallyamtgbp);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara1("IU_UK_SERVICEPROVIDER", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateshipmode_pkdept(string mode, Int32 _poid, string _shipmode)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@name", _shipmode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmessagecountbyreceiver(string mode, Int32 _poid, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _poid);
            para[2] = objPara.GetPara("@id", _styleorderitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkinvoiceexistorno(string mode, Int32 _poid,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@year", _year);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpartycuttingidbypkitemid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkitemid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable landmarkinvoiceprintsummary1(string mode, Int32 _poid,string _year=null)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objGetpara.GetPara("@year", _year);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet landmarkinvoiceprintsummary(string mode, Int32 _poid, string _year=null)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objGetpara.GetPara("@year", _year);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetfactorywisePocontrolchart(string mode, string _FROM, string _TO, string _fACTORYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _FROM);
            para[2] = objPara.GetPara("@color", _TO);
            para[3] = objPara.GetPara("@FACTORYNAME", _fACTORYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_BOMCONTROL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpocontrolgradeprint(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _FROM);
            para[2] = objPara.GetPara("@color", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable viewlistbyponoandcolor1(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _FROM);
            para[2] = objPara.GetPara("@name1", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable viewlistbyponoandcolor(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _FROM);
            para[2] = objPara.GetPara("@name1", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricStockDetailsPercentagewiseFromAndTo(string mode, decimal _Percentage, decimal _Percentage1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@percentage1", _Percentage);
            para[2] = objPara.GetPara("@percentage2", _Percentage1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetETFDetailsbyProductname(string mode, Int32 ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@febproductid", ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetETFDetailsAll(string mode)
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
    
    public DataTable GetETFDetailsbyComposition(string mode, string _Composition)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@composition", _Composition);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFabricStockProductnamewisebyfebproudctname(string mode,string _Productname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@febproudctname", _Productname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BindFabricProductname(string mode)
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


    public DataTable GetFabricStockDetailsPercentagewise(string mode, decimal _Percentage)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@percentage1", _Percentage);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getbalancefabricbyQTY(string mode, decimal _fbqty)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@QTY", _fbqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFabricStockFabricQtyfromandTo(string mode, decimal _fbqty, decimal _fbqty1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@QTY", _fbqty);
            para[2] = objPara.GetPara("@QTY1", _fbqty1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable getlpobasebalancefabricbyages(string mode, Int32 _Lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ages", _Lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlpobasebalancefabricbyagesFromAndTo(string mode, Int32 _Lpono, Int32 _Lpono1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@age", _Lpono);
            para[2] = objPara.GetPara("@age2", _Lpono1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getlpobasebalancefabricbylpono(string mode, Int32 _Lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _Lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getlpobasebalancefabricbyetfno(string mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno1", _etfno);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Gettotalpackqtybypoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable gethitwiseorderqty(string mode)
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

    public DataTable UpdatePackqtybypartycuttingid(string mode, Int32 _partycuttingid,Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@partycuttingid", _partycuttingid);
            para[2] = objPara.GetPara("@qty", _qty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable UpdateOrderqtybyhitid(string mode, Int32 _hitid, string _amtinword)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hitid", _hitid);
            para[2] = objPara.GetPara("@totalamtinword", _amtinword);

            DataTable ds = new DataTable();
            ds = obj.GetTable("Sp_Report", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getlpobasebalancefabricbyetfno1(string mode, string _etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno2", _etfno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinitializeitem(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno2", _etfno);
            para[2] = objPara.GetPara("@color1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable AfterinitializeitemUpdateLPobaseqty(string mode, string _etfno, string _color,decimal _qty,Int32 _lpno,string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno2", _etfno);
            para[2] = objPara.GetPara("@color1", _color);
            para[3] = objPara.GetPara("@qty", _qty);
            para[4] = objPara.GetPara("@lpono1", _lpno);
            para[5] = objPara.GetPara("@factoryname", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetLPObaseBalanceStockbyduration(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@FROM", _FROM);
            para[2] = objPara.GetPara("@TO", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFundReportbydatewise(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@FROM", _FROM);
            para[2] = objPara.GetPara("@TO", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FundSection", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkpomisreportdatewise(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@FROM", _FROM);
            para[2] = objPara.GetPara("@TO", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable emtonthewaylistBYfromandto(string mode, string _FROM, string _TO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@FROM", _FROM);
            para[2] = objPara.GetPara("@TO", _TO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsizewisedetailsbystyelorderitemidandinvoiceno(string mode, string _invoiceno, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);
            para[2] = objPara.GetPara("@POID", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsizewisedetailsbystyelorderitemidandinvoiceno1(string mode, string _invoiceno, Int32 _styleorderitemid, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _invoiceno);
            para[2] = objPara.GetPara("@styelorderitemid", _styleorderitemid);
            para[3] = objPara.GetPara("@POID", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable emtonthewaylistBYSHIPMODE(string mode, string _SHIPMODE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@FROM", _SHIPMODE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSampleListbyInvoiceZero(string mode)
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


    public DataTable SearchSampleListbyStylename(string mode, string _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoicepattern", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable searchGOODSDELEVERTOTM_CHILDinvoice(string mode, string _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable searchGOODSDELEVERTOTM_montherinvoice(string mode, string _STYLENAME, string _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _STYLENAME);
            para[2] = objPara.GetPara("@invoiceno", _invoiceno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GOODSDELEVERTOTMBYSTYLENAME(string mode, string _STYLENAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _STYLENAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GOODSDELEVERTOTM_montherinvoice_SEARCH(string mode, string _INVOICENO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@INVOICENO", _INVOICENO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETVERIFIEDEMTGOODSBYINVOICENO(string mode, string _INVOICENO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLENAME", _INVOICENO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SEARCHINANDOUTREPORT_wkwise(string mode, string _wkname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@FROM", _wkname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEmtDetailsbyemtdate(string mode, string _emtdate)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@EMTDATE", _emtdate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEmtDetailsbyemtdate1(string mode, string _emtdate)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@EMTDATE", _emtdate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPOQTYBYBOOKITEMID(string mode, Int32 _bookitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@POID", _bookitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETENQUIRYLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void DeletePackingGoodsbyPkitemid(string mode, Int32 _pkitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pkitemid", _pkitemid);
            obj.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UPDATEFABRICANDTRIMSAVAILABILITY(string mode, bool _isfabric, bool _istrims, Int32 _PONO, string _reason)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@POID", _PONO);
            para[2] = objPara.GetPara("@isfabricclear", _isfabric);
            para[3] = objPara.GetPara("@istrimsclear", _istrims);
            para[4] = objPara.GetPara("@name", _reason.ToUpper());

            obj.IUD("IU_CHECKLISTJE1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checklist_pomislist11(string mode, Int32 _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPdateTotalAmtInwordbyInvoiceno(string mode, string _NAME, decimal _totalamt, decimal _finalttotalamt, decimal _DiscountValue, string _amountinword)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _NAME);
            para[2] = objPara.GetPara("@totalamt", _totalamt);
            para[3] = objPara.GetPara("@finalttotalamt", _finalttotalamt);
            para[4] = objPara.GetPara("@totalamtinword", _amountinword);
            para[5] = objPara.GetPara("@discountvalue", _DiscountValue);

            obj.IUD("IU_CHECKLISTJE1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void checklist_pomislist11111(string mode, string _NAME, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _NAME);
            para[2] = objPara.GetPara("@POID", _POID);

            obj.IUD("IU_CHECKLISTJE1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checklist_pomislist1111(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatenewgarmentvalue(string mode, string _name, string _name1, Int32 _styleorderitemid, string _username)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);
            para[3] = objPara.GetPara("@id", _styleorderitemid);
            para[4] = objPara.GetPara("@name2", _username);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPerfomaInvoicebyInvoiceno_Print(string mode, Int32 _PerfomaInv)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PerformaInvoiceNo", _PerfomaInv);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetHealtonInvoiceList(string mode, string _PONO,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _PONO);
            para[2] = objPara.GetPara("@year", _year);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_customeinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable checklist_pomislist111(string mode, string _PONO,string _year="2018")
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _PONO);
            para[2] = objPara.GetPara("@year", _year);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable checklist_pomislist112(string mode, string @from, string @to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", @from);
            para[2] = objPara.GetPara("@to", @to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checklist_pomislist1(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLISTJE1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checklist_pomislist(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlinecodeverificationlistBYLINECODE(string mode, string _DATE, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _DATE);
            para[2] = objPara.GetPara("@NAME1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getqtybyclosingitemid(string mode, Int32 _wkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@WEEKCLOSINGITEMID", _wkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateclosingstocklist(string mode, Int32 _balqty, Int32 _adustqty, string _username, Int32 _wkid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@balqty", _balqty);
            para[2] = objPara.GetPara("@adjustmentqty", _adustqty);
            para[3] = objPara.GetPara("@username", _username);
            para[4] = objPara.GetPara("@WEEKCLOSINGITEMID", _wkid);

            DataTable ds = new DataTable();
            obj.IUD("IU_CHECKLIST", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETSTORAGECHARGES_SUM(string mode, DateTime _DATE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtclosingdate", _DATE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEmtclsngstockbyclosngdate1(string mode, DateTime _DATE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtclosingdate", _DATE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEmtclsngstockbyclosngdate(string mode, DateTime _DATE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtclosingdate", _DATE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlinecodeverificationlistBYDATE(string mode, string _DATE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _DATE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateqtybyhitid1(string mode, Int32 _poid, Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@qty", _qty);

            DataTable ds = new DataTable();
            obj.IUD("IU_CHECKLIST", para);
            //return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gethitwisettlqtybreakdownshet(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPaymentNumber1(string mode, Int32 _fcyid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fcyid", _fcyid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetTrismPaymentRequestListbylpono(string mode, string _lpono)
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
    public DataTable GetTrimsSupplierPaymentRequestList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetNewArrivalPaymentProcess(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetNewArrivalPaymentProcess1(string mode,string _paymentmode)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@payemntmode", _paymentmode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPropertyReal_EstatePropertyPaymentProcess_Maintance_FALSE(string mode)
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

    public DataTable GetPettyCashPaymentRequest_False(string mode, string _PaymentType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettyCashPaymentRequest_True_New(string mode, string _PaymentType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("HR_AGENCYPROFILE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable PETTYCASHSUMMARYVOUCHERbyrequisionid(string mode, Int32 _Requisionid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestid", _Requisionid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("HR_AGENCYPROFILE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettyCashPaymentRequest_False_New(string mode, string _PaymentType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("HR_AGENCYPROFILE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPettyCashPaymentRequest_Truebyrequisionid(string mode, string _PaymentType, Int32 _Requisionid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);
            para[2] = objPara.GetPara("@requestid", _Requisionid);


            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPettycashRequestIDBaseTotalAmt(string mode, string _PaymentType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettyCashPaymentRequest_True1(string mode, string _PaymentType, Int32 _PettycashID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);
            para[2] = objPara.GetPara("@requestid", _PettycashID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettyCashPaymentRequest_True11(string mode, string _PaymentType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPettyCashPaymentRequest_True(string mode, string _PaymentType)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@TYPE", _PaymentType);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable EMTPaymentList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_PaymentProcedure", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getclosingdateonly(string mode)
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

    public DataTable CheckWhetherpoidexistorno(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getCMPoListbyConfirmationbypono_uNPAID1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATEBYSTYLEORDERITEMIDANDPI(string mode, Int32 _Styelorderitemid,string _PerformaInvoiceApprovedBy)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STYLEORDERITEMID", _Styelorderitemid);
            para[2] = objPara.GetPara("@PerformaInvoiceApprovedBy", _PerformaInvoiceApprovedBy);

            obj.IUD("IU_accountinvoice_REPORTJE",para);
            
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPOBaseDetailsPINo(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getcmvaluebypono_Paymentprocedure(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_AccountPaymentProcess", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable checklist_pomislistbypono(string mode,string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable checklist_pomislist(string mode)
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
    public DataTable GetLineCodeListbyEmtDate(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataSet GetcommnetReconbyemtdate(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _date);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetStyleListReconcilation(string mode)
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
    public DataTable Getstyledetailslistbystylename(string mode, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@stylename", _stylename);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GETMOTHERTOCHILDINVOICELIST(string mode)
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
    public DataTable GETVERIFIEDEMTGOODS(string mode)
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

    public DataTable GETPACKINGLISTCORRECT(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdateBalanceQtyby2016(string mode, Int32 _emtitemlist, Int32 _Balqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@emtitemlist", _emtitemlist);
            para[2] = objPara.GetPara("@balsizeqty", _Balqty);

            DataTable ds = new DataTable();
            obj.IUD("IU_UK_SERVICEPROVIDER1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void DELETEGOODSBYPKID(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PKID", _pkid);

            DataTable ds = new DataTable();
            obj.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATEPACKEDGOODSBYPKID(string mode, Int32 _pkid, Int32 _number, Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PKID", _pkid);
            para[2] = objPara.GetPara("@NUMBER", _number);
            para[3] = objPara.GetPara("@QTY", _qty);

            obj.Update("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable TABLEFORMATE_PCKINGLIST(string mode, Int32 _poid, string _invoicepattern, string _inseam)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@name1", _invoicepattern);
            para[3] = objPara.GetPara("@name", _inseam);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfinalqty_cuttingdept_waist(string mode, Int32 _poid, string _invoicepattern)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@name1", _invoicepattern);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfinalqty_cuttingdept_inseam(string mode, Int32 _poid, string _invoicepattern)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@name1", _invoicepattern);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoiceJE", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbyemtid1(string mode, Int32 _emtid, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _emtid);
        para[2] = objGetpara.GetPara("@styleorderitemid", _ID);


        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getdetailsbyemtid_BASIC1(string mode, Int32 _emtid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@STYLEORDERITEMID", _emtid);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbyemtid(string mode, Int32 _emtid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@emtid", _emtid);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbyinvoiceno_NEW(string mode, string _invoiceno, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _invoiceno);
        para[2] = objGetpara.GetPara("@STYLEORDERITEMID", _ID);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbyinvoiceno1(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _invoiceno);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdetailsbyinvoiceno(string mode, string _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _invoiceno);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Rollback(string mode, bool _isrollissued,bool _isactive,string _fcyname,decimal _receivedqty,string _codex)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@isrollissued", _isrollissued);
        para[2] = objGetpara.GetPara("@isactive", _isactive);
        para[3] = objGetpara.GetPara("@factoryname", _fcyname);
        para[4] = objGetpara.GetPara("@receivedqty", _receivedqty);
        para[5] = objGetpara.GetPara("@codex", _codex);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoice_REPORTJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable accountinvoice_view1(string mode, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@stylename", _stylename);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable emtonthewaylist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_UK_SERVICEPROVIDER", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsizewisepackqtyupdatebypoid(string mode, Int32 _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _invoiceno);

        try
        {
            dt = dal.SelectByPara("IU_customeinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable accountinvoice_viewbyinvoiceno1(string mode, Int32 _invoiceno, string _year="2018")
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _invoiceno);
        para[2] = objGetpara.GetPara("@year", _year);
        try
        {
            dt = dal.SelectByPara("SP_MAINJE", para);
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

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@buyerstyleno", _buyerstyleno);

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

    public DataTable getjffinvoiceview(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_customeinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable accountinvoice_view(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getratiopackqtylist(string mode, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@stylename", _stylename);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Insert_PerformaInvoiceGenerated(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[18];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objacc.Datetime);
        para[2] = objGetpara.GetPara("@bankid", objacc.Bankid);
        para[3] = objGetpara.GetPara("@customerid", objacc.Customerid);
        para[4] = objGetpara.GetPara("@paymentid", objacc.Paymentid);
        para[5] = objGetpara.GetPara("@portofloading", objacc.Portid);
        para[6] = objGetpara.GetPara("@year", objacc.Year);
        para[7] = objGetpara.GetPara("@totalpcs", objacc.Totalpcs);
        para[8] = objGetpara.GetPara("@totalamt", objacc.Totalamt);
        para[9] = objGetpara.GetPara("@shipmode", objacc.Shipmode);
        para[10] = objGetpara.GetPara("@regid", objacc.Regid);
        para[11] = objGetpara.GetPara("@remark", objacc.Remark);
        para[12] = objGetpara.GetPara("@fcyid", objacc.Fcyid);
        para[13] = objGetpara.GetPara("@totalaminword", objacc.AmountInWord);
        para[14] = objGetpara.GetPara("@finaltotalamt", objacc.Finalamt);
        para[15] = objGetpara.GetPara("@portofdestination", objacc.Portofdestination);
        para[16] = objGetpara.GetPara("@finalaedtotalamt", objacc.Totalamtaed);
        para[17] = objGetpara.GetPara("@totalaminwordaed", objacc.Amtinwordaed);


        try
        {
            dt = dal.SelectByPara("IU_accountinvoice_REPORTJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insert_accountinvoice(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[48];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", objacc.Invoicepattern);
        para[2] = objGetpara.GetPara("@datetime", objacc.Datetime);
        para[3] = objGetpara.GetPara("@bankid", objacc.Bankid);
        para[4] = objGetpara.GetPara("@customerid", objacc.Customerid);
        para[5] = objGetpara.GetPara("@byseadate", objacc.Byseaon);
        para[6] = objGetpara.GetPara("@paymentid", objacc.Paymentid);
        para[7] = objGetpara.GetPara("@containerno", objacc.Containernumber.ToUpper());
        para[8] = objGetpara.GetPara("@containersize", objacc.Containersize.ToUpper());
        para[9] = objGetpara.GetPara("@vessel", objacc.Vessel);
        para[10] = objGetpara.GetPara("@voy", objacc.Voy);
        para[11] = objGetpara.GetPara("@portofloading", objacc.Portid);
        para[12] = objGetpara.GetPara("@year", objacc.Year);
        para[13] = objGetpara.GetPara("@hscodeid", objacc.Hscodeid);
        para[14] = objGetpara.GetPara("@totalpcs", objacc.Totalpcs);
        para[15] = objGetpara.GetPara("@totalamt", objacc.Totalamt);
        para[16] = objGetpara.GetPara("@totalpacking", objacc.Totalpacking);
        para[17] = objGetpara.GetPara("@packtype", "");
        para[18] = objGetpara.GetPara("@shipmode", objacc.Shipmode);
        para[19] = objGetpara.GetPara("@totalgrosswgt", objacc.Totalgrossweight);
        para[20] = objGetpara.GetPara("@totalnetwgt", objacc.Totalnw);
        para[21] = objGetpara.GetPara("@oprvalue", objacc.Oprvalue);
        para[22] = objGetpara.GetPara("@regid", objacc.Regid);
        para[23] = objGetpara.GetPara("@remark", objacc.Remark);
        para[24] = objGetpara.GetPara("@fcyid", objacc.Fcyid);
        para[25] = objGetpara.GetPara("@awbno", objacc.Awbno);
        para[26] = objGetpara.GetPara("@totalaminword", objacc.Amtinword);
        para[27] = objGetpara.GetPara("@discount", objacc.Discount);
        para[28] = objGetpara.GetPara("@finaltotalamt", objacc.Finalamt);
        para[29] = objGetpara.GetPara("@portofdestination", objacc.Portofdestination.ToUpper());
        para[30] = objGetpara.GetPara("@pallets", objacc.Totalpallat.ToUpper());
        para[31] = objGetpara.GetPara("@DISCOUNTVALUE", objacc.Discountvalue);
        para[32] = objGetpara.GetPara("@iggbuyerorderno", objacc.Iggorderno);
        para[33] = objGetpara.GetPara("@challenno", objacc.Dono);
        para[34] = objGetpara.GetPara("@invoiceno", objacc.Invoiceno);
        para[35] = objGetpara.GetPara("@discountchargename", objacc.Discountchargename);
        para[36] = objGetpara.GetPara("@asnno", objacc.Asnno);
        para[37] = objGetpara.GetPara("@totalvolumn", objacc.Totalvolun);
        para[38] = objGetpara.GetPara("@handoverdate", objacc.Hdoverdate);
        para[39] = objGetpara.GetPara("@additionalcharges", objacc.Additionalchargename);
        para[40] = objGetpara.GetPara("@additionalvalueadditionalcharges", objacc.Additionvalue);
        para[41] = objGetpara.GetPara("@INVOICETYPE", objacc.INVOICETYEP);
        para[42] = objGetpara.GetPara("@DELEVERYTERMS", objacc.DeleveryTerms);
        para[43] = objGetpara.GetPara("@OPERAND", objacc.Operand);
        para[44] = objGetpara.GetPara("@AdditionalChgAmt", objacc.AdditionalChgAmt);
        para[45] = objGetpara.GetPara("@countryoforiginal", objacc.CountryOfOriginal);
        para[46] = objGetpara.GetPara("@backtobackinvref", objacc.Backtobackinvoiceno);
        para[47] = objGetpara.GetPara("@Ctg", objacc.Ctg);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Insert_Sms(string mode, BO_ADD_ACCOUNTINVOICE obj)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@buyerstylename", obj.BuyerStyleName);
        para[2] = objGetpara.GetPara("@regid", obj.Regid);
        para[3] = objGetpara.GetPara("@datetime", obj.Datetime);
        para[4] = objGetpara.GetPara("@uniteprice", obj.UnitPrice);
        para[5] = objGetpara.GetPara("@totalamt", obj.UnitPrice * 1);
        para[6] = objGetpara.GetPara("@buyerorderno", obj.BuyerOrderNo);
        para[7] = objGetpara.GetPara("@color", obj.Color);
        para[8] = objGetpara.GetPara("@qty", obj.SMSQty);
        para[9] = objGetpara.GetPara("@currencyname", obj.Currency);
        para[10] = objGetpara.GetPara("@SAMPLEID", obj.SampleID);


        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable INVOICEDETAILSBYPONO_checklist(string mode, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);

        try
        {
            dt = dal.GetTable("IU_CHECKLIST", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPowiseandColorWiseReserveQty(string mode, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getFactorywisemisreport1_AlterNativeFb(string mode, string _PONO, string _color, string _FCYNAME, Int32 _Poid,string _etfno)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);
        para[3] = objGetpara.GetPara("@factoryname", _FCYNAME);
        para[4] = objGetpara.GetPara("@poid", _Poid);
        para[5] = objGetpara.GetPara("@etfno", _etfno);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getFactorywisemisreport1(string mode, string _PONO, string _color, string _FCYNAME, Int32 _Poid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);
        para[3] = objGetpara.GetPara("@factoryname", _FCYNAME);
        para[4] = objGetpara.GetPara("@poid", _Poid);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getFactorywisemisreport1new(string mode, string _PONO, string _color, string _FCYNAME, Int32 _Poid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);
        para[3] = objGetpara.GetPara("@factoryname", _FCYNAME);
        para[4] = objGetpara.GetPara("@poid", _Poid);

        try
        {
            dt = dal.GetTable("GetMisRptDetails", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetBalancePcsByPoid(string mode, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _POID);
        
        try
        {
            dt = dal.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getFactorywisemisreport(string mode, string _PONO, string _color, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);
        para[3] = objGetpara.GetPara("@factoryname", _FCYNAME);

        try
        {
            dt = dal.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFactorywiseSizeSheet(string mode, string _PONO, string _color, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);
        para[3] = objGetpara.GetPara("@factoryname", _FCYNAME);

        try
        {
            dt = dal.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable INVOICEDETAILSBYPONO(string mode, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@color", _color);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet getpocontrolchartlist1(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataSet dt = new DataSet();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);

        try
        {
            dt = dal.GetDataSet("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpocontrolchartlist(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPOCONTROLCHART_SIZE(string mode, string _PONO, string _color, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@name", _PONO);
        para[2] = objGetpara.GetPara("@id1", _MID);
        para[3] = objGetpara.GetPara("@name1", _color);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable DISPLYPOCONTROLCHART_NEW(string mode, string _PONO, string _color, Int32 _MID, string _NAME)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@MARKERID", _MID);
        para[3] = objGetpara.GetPara("@NAME", _NAME);
        para[4] = objGetpara.GetPara("@NAME1", _color);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable pocontrolchartgradelist(string mode, string _PONO, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@MARKERID", _MID);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpocontrolchartlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getinvoicedonumberprintbydono(string mode, Int32 _invoicedonumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _invoicedonumber);

        try
        {
            dt = dal.SelectByPara("PRODUCTION_Planning", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinvoicedonumberprint(string mode, Int32 _invoicedonumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _invoicedonumber);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_portofdestination(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@datetime", objacc.Datetime);
        para[2] = objGetpara.GetPara("@regid", objacc.Regid);
        para[3] = objGetpara.GetPara("@portofdestination", objacc.Portofdestination);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoiceJE", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateChildinvoicenodono(string mode, string _mdanumber, Int32 _donumber)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@mdanumber", _mdanumber);
        para[2] = objGetpara.GetPara("@invoicedonumber", _donumber);

        try
        {
            dal.IUD("IU_UK_SERVICEPROVIDER1", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updateinvoicenodono(string mode, Int32 _POID, Int32 _donumber)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);
        para[2] = objGetpara.GetPara("@invoicedonumber", _donumber);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATEgmtvalue(string mode, decimal _gmtvalue, Int32 _emtid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@gmtvalue", _gmtvalue);
        para[2] = objGetpara.GetPara("@emtid", _emtid);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATEPACKQTYBYEMTITEMLIST(string mode, Int32 _invoiceqty, string _verficationremark, Int32 _differentvalue, string _verficationbywhom, Int32 _EMTITEMLISTID)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICEQTY", _invoiceqty);
        para[2] = objGetpara.GetPara("@accountverficationremark", _verficationremark);
        para[3] = objGetpara.GetPara("@invoicedifferentvalue", _differentvalue);
        para[4] = objGetpara.GetPara("@verficationbywhom", _verficationbywhom);
        para[5] = objGetpara.GetPara("@EMTITEMLIST", _EMTITEMLISTID);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void rollbackqtybymdanumber(string mode, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@mdanumber", _mdanumber);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPDATEPACKQTYBYEMTITEMLIST1(string mode, Int32 _invoiceqty, string _verficationremark, Int32 _differentvalue, string _verficationbywhom, Int32 _EMTITEMLISTID, string _EMAILPROOF, Int32 _TOTALPACKQTY)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICEQTY", _invoiceqty);
        para[2] = objGetpara.GetPara("@accountverficationremark", _verficationremark);
        para[3] = objGetpara.GetPara("@invoicedifferentvalue", _differentvalue);
        para[4] = objGetpara.GetPara("@verficationbywhom", _verficationbywhom);
        para[5] = objGetpara.GetPara("@EMTITEMLIST", _EMTITEMLISTID);
        para[6] = objGetpara.GetPara("@NAME", _EMAILPROOF);
        para[7] = objGetpara.GetPara("@TOTALPACKQTY", _TOTALPACKQTY);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateinvoiceno11(string mode, Int32 _POID, string _INVOICENO, Int32 _invno, Int32 _locationid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);
        para[2] = objGetpara.GetPara("@accountinvoiceid", _INVOICENO);
        para[3] = objGetpara.GetPara("@invoiceno", _invno);
        para[4] = objGetpara.GetPara("@locationid", _locationid);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateinvoiceno1_shipmode_withoushipmode(string mode, Int32 _POID, string _INVOICENO, Int32 _invno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);
        para[2] = objGetpara.GetPara("@accountinvoiceid", _INVOICENO);
        para[3] = objGetpara.GetPara("@invoiceno", _invno);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateinvoiceno1_shipmode(string mode, Int32 _POID, string _INVOICENO, Int32 _invno, string _shipmode)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);
        para[2] = objGetpara.GetPara("@accountinvoiceid", _INVOICENO);
        para[3] = objGetpara.GetPara("@invoiceno", _invno);
        para[4] = objGetpara.GetPara("@name", _shipmode);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdatePINObystyleorderitemid(string mode, Int32 _Styleorderitemid,Int32 _PINo)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PerformaInvoiceNo", _PINo);
        para[2] = objGetpara.GetPara("@STYLEORDERITEMID", _Styleorderitemid);
        
        try
        {
            dal.IUD("IU_accountinvoice_REPORTJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateinvoiceno1(string mode, Int32 _POID, string _INVOICENO, Int32 _invno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);
        para[2] = objGetpara.GetPara("@accountinvoiceid", _INVOICENO);
        para[3] = objGetpara.GetPara("@invoiceno", _invno);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateinvoiceno(string mode, Int32 _POID, string _INVOICENO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);
        para[2] = objGetpara.GetPara("@accountinvoiceid", _INVOICENO);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable trimsdolistColorfill(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.GetTable("BINDDDL2", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getcustomerdetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackedqtybypartycuttingid(string mode, Int32 _partycuttingid, Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objGetpara.GetPara("@mode", mode);
            para[1] = objGetpara.GetPara("@totalpackqty", _qty);
            para[2] = objGetpara.GetPara("@partycuttingid", _partycuttingid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatepackedqtybyreadytoshipmode(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable searchtrimsdoitemlistbydatefromandto(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@name", _name);
        para[2] = objGetpara.GetPara("@name1", _name1);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable searchtrimsdoitemlistbyfactoryfromandto_NEW(string mode, string _name, string _name1, string _name2, string _name3)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@name", _name);
        para[2] = objGetpara.GetPara("@name1", _name1);
        para[3] = objGetpara.GetPara("@name2", _name2);
        para[4] = objGetpara.GetPara("@name3", _name3);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable searchtrimsdolistbyitemname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@name", _name);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackedqtybyid(string mode, Int32 _pkid, Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@partycuttingid", _pkid);
        para[2] = objGetpara.GetPara("@qty", _qty);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbarcodepackingitemlistnumberbypkid1_mdanumber(string mode, Int32 _pkid, string _pono, string _color, Int32 _poid, string _mdanumber)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pkid", _pkid);
        para[2] = objGetpara.GetPara("@pono", _pono);
        para[3] = objGetpara.GetPara("@color", _color);
        para[4] = objGetpara.GetPara("@poid", _poid);
        para[5] = objGetpara.GetPara("@mdanumber", _mdanumber);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateLOADINGBARCODE(string mode, Int32 _pkid, string _LOADINGBARCODE)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pkid", _pkid);
        para[2] = objGetpara.GetPara("@loadingbarcode", _LOADINGBARCODE);

        try
        {
            dt = dal.GetTable("IU_BOMCONTROL", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbarcodepackingitemlistnumberbypkid1(string mode, Int32 _pkid, string _pono, string _color, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pkid", _pkid);
        para[2] = objGetpara.GetPara("@pono", _pono);
        para[3] = objGetpara.GetPara("@color", _color);
        para[4] = objGetpara.GetPara("@poid", _poid);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbarcodepackingitemlistnumberbypkid(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pkid", _pkid);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insertcuttingreport_menually(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@markerid", _pkid);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updatestyenamebyemtid(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@emtid", _pkid);
        try
        {
            dal.IUD("IU_UK_SERVICEPROVIDER", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateqtybyhitid(string mode, Int32 _qty, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pkid", _pkid);
        para[2] = objGetpara.GetPara("@qty", _qty);

        try
        {
            dal.IUD("IU_accountinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable deletepackingitemlistnumberbypkid(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pkid", _pkid);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet ExportToFactorySummary(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataSet dt = new DataSet();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _poid);

        try
        {
            dt = dal.GetDataSet("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //IU_accountinvoice_REPORTJE

    public DataTable GetSalesTrimsInvoiceList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetFashionworlditemdescripotionbylISTbyinvno(string mode, Int32 _TrimsDonumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@fwid", _TrimsDonumber);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GettrimsdonumberSalesInvoice(string mode, Int32 _TrimsDonumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@trimsdono", _TrimsDonumber);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable finalpackinglist1(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _poid);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable sewinglineupdate(string mode, string _INVOICEPATTERN)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pono", _INVOICEPATTERN);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public DataTable GetdubaiPoliceDetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        
        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getdubaipolicedetailsbyselection(string mode, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable readytoshipgoodsdetails_sum_READYTOSHIPbyPOID(string mode, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@POID", _POID);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable readytoshipgoodsdetails_onlyshipgoods_LIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSmsInvoiceby_New(string mode, Int32 _Invoiceno,string _year="2018")
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _Invoiceno);
        para[1] = objGetpara.GetPara("@year", _year);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSMSInvoice(string mode, Int32 _Invoiceno,string _year="2018")
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _Invoiceno);
        para[2] = objGetpara.GetPara("@year", _year);

        try
        {
            dt = dal.GetTable("SP_MAINJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet invoicebasepackinglist1(string mode, string _INVOICEPATTERN, string _year)
    {
       // SqlParameter[] para = new SqlParameter[3];
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataSet dt = new DataSet();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICENO", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);
        try
        {
            dt = dal.GetDataSet("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetInvoiceBasePackinglistMultipleInvoice(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _poid);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable invoicebasepackinglist(string mode, string _INVOICEPATTERN)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICENO", _INVOICEPATTERN.Trim());

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Deleteshoppinglistbyshopitemid(string mode, Int32 shopitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@shopitemid", shopitemid);

        try
        {
            dal.IUD("IU_customeinvoiceJE", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinvoicedetailsbyinvoicenonew(string mode, string _INVOICEPATTERN)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinvoiceprintbywoolsy(string mode, string _INVOICEPATTERN,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable TobeRequireInvoicebyPono(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@pono", _PONO);

        try
        {
            dt = dal.GetTable("IU_customeinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinvoicedetailsbyinvoiceno_new(string mode, string _INVOICEPATTERN)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable BurtonInvoicebyinvoiceno(string mode, string _INVOICEPATTERN,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoiceno", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinvoicedetailsbyinvoiceno1Dubaipolce(string mode, string _INVOICEPATTERN, string _year="2018")
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetIndiaFactoryInvoiceFormatebyInvoiceno(string mode, string _INVOICEPATTERN,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICENO", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);
        try
        {
            dt = dal.GetTable("IU_AccountPaymentProcess", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetInvoiceListbyLandmarkVAT(string mode, string _INVOICEPATTERN,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);

        try
        {
            dt = dal.GetTable("IUD_AccountSectionJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetTradingInvoice_VatbyInvoiceno(string mode, Int32 _Invoiceno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICENO", _Invoiceno);

        try
        {
            dt = dal.GetTable("IUD_AccountSection", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetInvoiceBasicDetails(string mode, string _INVOICEPATTERN,string _year)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);
        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getinvoicedetailsbyinvoiceno(string mode, string _INVOICEPATTERN,string _year="2018")
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());
        para[2] = objGetpara.GetPara("@year", _year);
        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkponoGETBARCODEDETAILS_PO_PACKEDQTY_Matlen(string mode, string _BARCODE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@MERGEKEY", _BARCODE);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkponoGETBARCODEDETAILS_PO_PACKEDQTY(string mode, string _BARCODE)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@MERGEKEY", _BARCODE);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETBARCODEDETAILS_PO_PACKEDQTY_MATLEN(string mode, string _PONO, string _COLOR, string _BARCODE)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@COLOR", _COLOR);
        para[3] = objGetpara.GetPara("@MERGEKEY", _BARCODE);

        try
        {
            dt = dal.GetTable("IU_accountinvoice_REPORTJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETBARCODEDETAILS_PO_PACKEDQTY(string mode, string _PONO, string _COLOR, string _BARCODE)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@PONO", _PONO);
        para[2] = objGetpara.GetPara("@COLOR", _COLOR);
        para[3] = objGetpara.GetPara("@MERGEKEY", _BARCODE);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable finalpackinglist(string mode, Int32 _poid, string _mergekey)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@poid", _poid);
        para[2] = objGetpara.GetPara("@MERGEKEY", _mergekey);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insertinvoicedonumber(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", objacc.Invoicepattern);
        para[2] = objGetpara.GetPara("@waytype", objacc.Waytype);
        para[3] = objGetpara.GetPara("@towhom", objacc.Towhom);
        para[4] = objGetpara.GetPara("@datetime", objacc.Datetime);
        para[5] = objGetpara.GetPara("@regid", objacc.Regid);
        para[6] = objGetpara.GetPara("@fcyid", objacc.Fcyid);
        para[7] = objGetpara.GetPara("@remark", objacc.Remark);
        para[8] = objGetpara.GetPara("@brandname", objacc.BRANDNAME);
        para[9] = objGetpara.GetPara("@Vehicleno", objacc.Vehicleno);

        try
        {
            dt = dal.GetTable("IU_accountinvoiceJE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insertChildinvoicedonumber(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", objacc.Invoicepattern);
        para[2] = objGetpara.GetPara("@waytype", objacc.Waytype);
        para[3] = objGetpara.GetPara("@towhom", objacc.Towhom);
        para[4] = objGetpara.GetPara("@datetime", objacc.Datetime);
        para[5] = objGetpara.GetPara("@regid", objacc.Regid);
        para[6] = objGetpara.GetPara("@fcyid", objacc.Fcyid);
        para[7] = objGetpara.GetPara("@remark", objacc.Remark);
        para[8] = objGetpara.GetPara("@brandname", objacc.BRANDNAME);
        try
        {
            dt = dal.GetTable("IU_UK_SERVICEPROVIDER1", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


}

