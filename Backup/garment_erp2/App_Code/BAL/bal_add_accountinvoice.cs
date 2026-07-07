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

    }
    BAL_GetPara objGetpara = new BAL_GetPara();
    BAL_GetPara objPara = new BAL_GetPara();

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
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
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
    public DataTable checkinvoiceexistorno(string mode, Int32 _poid)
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
    public DataTable landmarkinvoiceprintsummary1(string mode, Int32 _poid)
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
    public DataSet landmarkinvoiceprintsummary(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("IU_CHECKLIST", para, true);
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
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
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
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
            return ds;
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

            obj.IUD("IU_CHECKLIST1", para);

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
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
            return ds;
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

            obj.IUD("IU_CHECKLIST1", para);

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
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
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
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checklist_pomislist111(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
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
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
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
            ds = obj.GetTable("IU_accountinvoice", para, true);
            return ds;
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
            obj.IUD("IU_accountinvoice", para);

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

            obj.Update("IU_accountinvoice", para);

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
            ds = obj.GetTable("IU_accountinvoice", para, true);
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
            ds = obj.GetTable("IU_accountinvoice", para, true);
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
            ds = obj.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable accountinvoice_view(string mode, string _stylename)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@stylename", _stylename);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
    public DataTable accountinvoice_view(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);

        try
        {
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insert_accountinvoice(string mode, BO_ADD_ACCOUNTINVOICE objacc)
    {
        SqlParameter[] para = new SqlParameter[39];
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

        try
        {
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetDataSet("IU_accountinvoice", para, true);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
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
            dt = dal.SelectByPara("IU_accountinvoice", para);
            return dt;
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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dal.IUD("IU_accountinvoice", para);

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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dal.IUD("IU_accountinvoice", para);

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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet invoicebasepackinglist1(string mode, string _INVOICEPATTERN)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataSet dt = new DataSet();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@INVOICENO", _INVOICEPATTERN.Trim());

        try
        {
            dt = dal.GetDataSet("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getinvoicedetailsbyinvoiceno(string mode, string _INVOICEPATTERN)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        para[0] = objGetpara.GetPara("@mode", mode);
        para[1] = objGetpara.GetPara("@invoicepattern", _INVOICEPATTERN.Trim());

        try
        {
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insertinvoicedonumber(string mode, BO_ADD_ACCOUNTINVOICE objacc)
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
            dt = dal.GetTable("IU_accountinvoice", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
}

