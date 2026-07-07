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


public class BAL_Add_SampleLegthlibrary
{
    public BAL_Add_SampleLegthlibrary()
    {

    }

    BAL_GetPara objPara = new BAL_GetPara();

    public DataTable UPDATESAMPLEDISPATCHSTATUS(string mode, Int32 _id1, Int32 _id11)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _id1);
            para[2] = objPara.GetPara("@SampleDispatchID", _id11);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_SampleChart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Insert_DispatchSampleList(string mode, DateTime _entrydatetime, string _SendingWay, string _Attention, string _SendingDate, string _Narration, Int32 _regid,string _sendingwayname)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@entrydatetime", _entrydatetime);
            para[2] = objPara.GetPara("@SendingWay", _SendingWay);

            para[3] = objPara.GetPara("@Attention", _Attention);
            para[4] = objPara.GetPara("@SendingDate", _SendingDate);
            para[5] = objPara.GetPara("@Narration", _Narration);
            para[6] = objPara.GetPara("@regid", _regid);
            para[7] = objPara.GetPara("@SendingWAYNAME", _sendingwayname);

            dt = obj.SelectByPara1("IU_SampleChart", para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateRxddatebySampleRequestIDMtgAndInhouseDevelopmentBYHistryid(string mode, Int32 _RID, string _receiveddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@histryid", _RID);
            para[2] = objPara.GetPara("@receiveddate", _receiveddate);


            obj.IUD("IU_SampleLibrary", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateStatusbySampleRequestIDMtgAndInhouseDevelopmentBYID(string mode, Int32 _RID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@RequestID", _RID);


            obj.IUD("IU_SampleLibrary", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void INSERT_SampleRequestIDMtgandInhouseDevelopmentHistryList(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@RequestID", objfeb.Rid);
            para[2] = objPara.GetPara("@entrydatetime", objfeb.Date);
            para[3] = objPara.GetPara("@Requesteddate", objfeb.REQDATE);
            para[4] = objPara.GetPara("@comment", objfeb.Comment);
            para[5] = objPara.GetPara("@etfexpected", objfeb.ETFNo1);
            para[6] = objPara.GetPara("@optionref", objfeb.OPTIONREF);
            para[7] = objPara.GetPara("@expecteddate", objfeb.EXPECTEDDATE);
            para[8] = objPara.GetPara("@receiveddate", objfeb.RECEIVEDDATE);
            para[9] = objPara.GetPara("@qty", objfeb.Qty1);
            para[10] = objPara.GetPara("@uom", objfeb.Unitqty);


            obj.IUD("IU_SampleLibrary", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //selectall_receiveddtomerchantiserbyuserwise
    public void INSERT_SampleRequestIDMtgAndInhouseDevelopment(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@Datetime", objfeb.Date);
            para[2] = objPara.GetPara("@meetingdate", objfeb.Meetingdate);
            para[3] = objPara.GetPara("@brandid", objfeb.Brandid);
            para[4] = objPara.GetPara("@selectiontype", objfeb.Selectiontype);
            para[5] = objPara.GetPara("@season", objfeb.Season);
            para[6] = objPara.GetPara("@color", objfeb.Color);
            para[7] = objPara.GetPara("@etfno", objfeb.ETFNo1);
            para[8] = objPara.GetPara("@qty", objfeb.Qty1);
            para[9] = objPara.GetPara("@uom", objfeb.Unitqty);
            para[10] = objPara.GetPara("@username", objfeb.Username);
            para[11] = objPara.GetPara("@status", objfeb.Status);
            para[12] = objPara.GetPara("@swatchdetails", objfeb.SwatchDetails);


            obj.IUD("IU_SampleLibrary", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetPOBaseDetailsList(string mode, string _Pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _Pono);

            dt = obj.GetTable("IU_auditreport", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetRequestListonlySmplebyid1(string mode, Int32 _RID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestid", _RID);

            dt = obj.GetTable("IU_SampleLibrary", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetRequestListonlySmple(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_SampleLibrary", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable searchinchargedata2(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", from);
            para[2] = objPara.GetPara("@to", to);

            dt = obj.SelectByPara("searchinchargedept", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable searchinchargedata(string mode, string from, string to, string name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", from);
            para[2] = objPara.GetPara("@to", to);
            para[3] = objPara.GetPara("@date", name);

            dt = obj.SelectByPara("searchinchargedept", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable samplenewshandover(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("searchinchargedept", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable searchinchargedata1(string mode, string from, string to, string name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", from);
            para[2] = objPara.GetPara("@to", to);
            para[3] = objPara.GetPara("@date", name);

            dt = obj.SelectByPara("searchinchargedept", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_receiveddtomerchantiserbyuserwise_labdips1(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_receiveddtomerchantiserbyuserwise_labdips(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_receiveddtomerchantiserbyuserwise(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //selectall_issuedtomerchantiser

    public DataTable selectall_issuedtomerchantiser_labdipsFalse(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectall_issuedtomerchantiser_labdips(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME.ToUpper());

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectall_issuedtomerchantiser_labdips1(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME.ToUpper());

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_issuedtomerchantiser_Admin(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_issuedtomerchantiser(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME.ToUpper());

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //updatedetailsforbuyers

    public DataTable updatedetailsLABDIPSforbuyers(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isbuyer", objsmpl.IsBuyer);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[3] = objPara.GetPara("@buyername", objsmpl.Buyername);
            para[4] = objPara.GetPara("@buyerissueddate", objsmpl.BuyerHangerReceivedDate);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //updatedetailsforbuyers1

    public DataTable updatedetailsforbuyers1(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            para[2] = objPara.GetPara("@regid", objsmpl.Regid);
            para[3] = objPara.GetPara("@buyername", objsmpl.Buyername);
            para[4] = objPara.GetPara("@buyerhangerdate", objsmpl.BuyerHangerDate);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatedetailsforbuyers(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isbuyer", objsmpl.IsBuyer);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[3] = objPara.GetPara("@buyername", objsmpl.Buyername);
            para[4] = objPara.GetPara("@buyerhangerdate", objsmpl.BuyerHangerDate);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //updatelabdipsbybuyername

    public DataTable updatelabdipsbybuyername(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[2] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);
            para[3] = objPara.GetPara("@isbuyer", objsmpl.IsBuyer);
            para[4] = objPara.GetPara("@merchtreceivedfrombuyerdate", objsmpl.BuyerHangerReceivedDate);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //updatehangerbybuyername

    public DataTable updatehangerbybuyername(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[2] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);
            para[3] = objPara.GetPara("@isbuyer", objsmpl.IsBuyer);
            para[4] = objPara.GetPara("@buyerhangerreceiveddate", objsmpl.BuyerHangerReceivedDate);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //updatelabdipstrue

    public DataTable updatelabdipstrue(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@islabdips", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[3] = objPara.GetPara("@inokareceiveddate", objsmpl.InokaReceivedHangerDate);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable updatehangertrue(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ishanger", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[3] = objPara.GetPara("@inokareceiveddate", objsmpl.InokaReceivedHangerDate);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable updatestatusrequesting(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@islabdips", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@lpono", objsmpl.Etfno);
            para[3] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatelabdipsfalse1(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@islabdips", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@lpono", objsmpl.Etfno);
            para[3] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);
            para[4] = objPara.GetPara("@merchtissueddate", objsmpl.Date);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatelabdipsfalse(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@islabdips", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[3] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);
            para[4] = objPara.GetPara("@merchtissueddate", objsmpl.Date);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //updateisbuyer

    public DataTable updateisbuyer(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objsmpl.Etfno);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable updatelabdipsstatusonly(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objsmpl.HANGERSTATUS);
            para[2] = objPara.GetPara("@lpono", objsmpl.LPONO);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable updatelabdipsstatus11(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objsmpl.HANGERSTATUS);
            para[2] = objPara.GetPara("@lpono", objsmpl.LPONO);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable updatehangerbybuyername1(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyername", objsmpl.Buyername);
            para[2] = objPara.GetPara("@regid", objsmpl.Regid);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatehangerstatus1(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hangerstatus", objsmpl.HANGERSTATUS);
            para[2] = objPara.GetPara("@regid", objsmpl.Regid);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatehangerstatus(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hangerstatus", objsmpl.HANGERSTATUS);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable updatehangermerchantname(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ishanger", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@regid", objsmpl.Regid);
            para[3] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);
            para[4] = objPara.GetPara("@issueddate", objsmpl.Date);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatehangerfalse(string mode, BO_Add_samplelengthlibrary objsmpl)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ishanger", objsmpl.IsHanger);
            para[2] = objPara.GetPara("@etfno", objsmpl.Etfno);
            para[3] = objPara.GetPara("@merchantname", objsmpl.MERCHANTNAME);
            para[4] = objPara.GetPara("@issueddate", objsmpl.Date);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getfabriqrequestdetailsbyid(string mode, int fabricrequestid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", fabricrequestid);
            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable alletfno_smpllength(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable alletfno_ALLSWATCH(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable alletfno_handloomlabdips(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable alletfno_cardhanger(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_hanger1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectall_card1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable alletfno_cardhanger1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //searchsamplelength

    public DataTable searchsamplelength(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objlibrary.Etfno);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectallstock(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_handloom(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable searchbyLABDIPS1(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objlibrary.Etfno);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable searchbyetfnoandtype(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objlibrary.Etfno);
            para[2] = objPara.GetPara("@librarytype", objlibrary.Legthtype);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable searchhandloomlibrary(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objlibrary.Etfno);

            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectall_hanger(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectall_hangerS1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_hangerS(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable searchhangerlibrary(string mode, BO_Add_samplelengthlibrary objlibrary)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objlibrary.Etfno);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable searchlibrary(string mode, BO_Add_samplelengthlibrary objlibrary)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objlibrary.Etfno);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable alllengthtype(string mode, BO_Add_samplelengthlibrary objlibrary)
    {

        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable insert_outmerch(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@barcodeid", objfeb.BarcodeID);
            para[2] = objPara.GetPara("@swatchstatus", objfeb.Swatchstatus);
            para[3] = objPara.GetPara("@buyerissueddate", objfeb.Buyerissueddate);
            para[4] = objPara.GetPara("@buyerreceiveddate", objfeb.Buyerreceiveddate);
            para[5] = objPara.GetPara("@receivedshoroom", objfeb.Receivedshowroom);
            para[6] = objPara.GetPara("@buyername", objfeb.Buyername);
            para[7] = objPara.GetPara("@merchantname", objfeb.Merchtname);
            para[8] = objPara.GetPara("@fabricusername", objfeb.FabUserName);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert_barcode(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@newetfno", objlibrary.NEWETFNO);
            para[2] = objPara.GetPara("@librarytype", objlibrary.Legthtype);
            para[3] = objPara.GetPara("@libid", objlibrary.Sampleid);
            para[4] = objPara.GetPara("@codetex", objlibrary.Codetext);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[15];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objlibrary.Date);
            para[2] = objPara.GetPara("@etfno", objlibrary.Etfno);
            para[3] = objPara.GetPara("@location", objlibrary.Location);
            para[4] = objPara.GetPara("@regid", objlibrary.Regid);
            para[5] = objPara.GetPara("@totallength", objlibrary.Totallength);
            para[6] = objPara.GetPara("@colour", objlibrary.Color);
            para[7] = objPara.GetPara("@lengthtype", objlibrary.Legthtype);
            para[8] = objPara.GetPara("@lpono", objlibrary.LPONO);
            para[9] = objPara.GetPara("@remark", objlibrary.Remark);
            para[10] = objPara.GetPara("@newetfno", objlibrary.NEWETFNO);
            para[11] = objPara.GetPara("@pantoneref", objlibrary.Pantoneref);
            para[12] = objPara.GetPara("@pricedatecode", objlibrary.Pricedatecode.ToUpper());
            para[13] = objPara.GetPara("@pricecode", objlibrary.Pricecode.ToUpper());
            para[14] = objPara.GetPara("@newetfno1", objlibrary._Newetfno1);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert_handloom(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[16];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objlibrary.Date);
            para[2] = objPara.GetPara("@etfno", objlibrary.Etfno);
            para[3] = objPara.GetPara("@location", objlibrary.Location);
            para[4] = objPara.GetPara("@regid", objlibrary.Regid);
            para[5] = objPara.GetPara("@colour", objlibrary.Color);
            para[6] = objPara.GetPara("@librarytype", objlibrary.Legthtype);
            para[7] = objPara.GetPara("@options", objlibrary.OptionA);
            para[8] = objPara.GetPara("@labdipsref", objlibrary.Labdipsref);
            para[9] = objPara.GetPara("@labdipsartref", objlibrary.Labdipsartref);
            para[10] = objPara.GetPara("@lpono", objlibrary.LPONO);
            para[11] = objPara.GetPara("@remark", objlibrary.Remark);
            para[12] = objPara.GetPara("@newetfno", objlibrary.NEWETFNO);
            para[13] = objPara.GetPara("@pricecode", objlibrary.Pricecode.ToUpper());
            para[14] = objPara.GetPara("@pricedatecode", objlibrary.Pricedatecode.ToUpper());
            para[15] = objPara.GetPara("@newetfno1", objlibrary._Newetfno1);
            dt = obj.SelectByPara("IU_handlooplibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert_hanger(string mode, BO_Add_samplelengthlibrary objlibrary)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objlibrary.Date);
            para[2] = objPara.GetPara("@etfno", objlibrary.Etfno);
            para[3] = objPara.GetPara("@location", objlibrary.Location);
            para[4] = objPara.GetPara("@regid", objlibrary.Regid);
            para[5] = objPara.GetPara("@remark", objlibrary.Remark);
            para[6] = objPara.GetPara("@color", objlibrary.Color);
            para[7] = objPara.GetPara("@pantoneref", objlibrary.Pantoneref);
            para[8] = objPara.GetPara("@librarytype", objlibrary.Legthtype);
            para[9] = objPara.GetPara("@newetfno", objlibrary.NEWETFNO);
            para[10] = objPara.GetPara("@pricecode", objlibrary.Pricecode.ToUpper());
            para[11] = objPara.GetPara("@pricedatecode", objlibrary.Pricedatecode.ToUpper());
            para[12] = objPara.GetPara("@newetfno1", objlibrary._Newetfno1);

            dt = obj.SelectByPara("IU_hangerlibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

}

