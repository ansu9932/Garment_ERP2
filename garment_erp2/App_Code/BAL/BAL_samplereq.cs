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


public class BAL_samplereq
{
    public BAL_samplereq()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();


    public DataTable getmax(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetTargetDate(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetPlanDate(string mode, DateTime plandate)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@plandate", plandate);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetProductioncapacity(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Alldata(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable InsertAdminMessanger(string mode, string deptname, int regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@messages", deptname);
            para[2] = objPara.GetPara("@regid", regid);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Adminmessanger", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetUsersbydept(string mode, string deptname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@messages", deptname);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Adminmessanger", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricName(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Registrationxx", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetFabricDetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getfabricpriceandvesseldatebyfabricdeptbybuyerenquiryid(string mode,Int32 _BuyerEnquiryID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyerenquiryid", _BuyerEnquiryID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("Sp_Report", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetMerchantNames(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetAdminMessage(string mode, int id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", id);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_Adminmessanger", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getpendingetno(string mode, int id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", id);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insertaccepteddate(string mode, int sampleid, DateTime patteracceptdate, DateTime fabricacceptdate, DateTime cuttingacceptdate, DateTime finishingacceptdate)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", sampleid);
            para[2] = objPara.GetPara("@acceptfabricdate", fabricacceptdate);
            para[3] = objPara.GetPara("@acceptcuttingdate", cuttingacceptdate);
            para[4] = objPara.GetPara("@acceptfinishingdate", finishingacceptdate);
            para[5] = objPara.GetPara("@acceptpatterndate", patteracceptdate);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_SampleAcceptDates", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable updateplan_status_Audit(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objreq.Status);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable updateplan_Date(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@sampleid", objreq.SampleID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateplan_status(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objreq.Status);

            para[2] = objPara.GetPara("@sampleid", objreq.SampleID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetSample(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@status", objreq.Status);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updateplan2(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@targetdate", objreq.TargetDate1);
            para[2] = objPara.GetPara("@plandate", objreq.PlanDate1);
            para[3] = objPara.GetPara("@sampleid", objreq.SampleID);
            


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateplan(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[13];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@fabricupdate", objreq.FabricUpdateDate);
            para[3] = objPara.GetPara("@trimsupdate", objreq.TrimsUpdate);
            para[4] = objPara.GetPara("@styleupdate", objreq.StyleUpdate);
            para[5] = objPara.GetPara("@fitupdate", objreq.FitUpdate);
            para[6] = objPara.GetPara("@targetdate", objreq.TargetDate);
            para[7] = objPara.GetPara("@plandate", objreq.PlanDate);
            para[8] = objPara.GetPara("@remark", objreq.Remark);
            para[9] = objPara.GetPara("@sampleid", objreq.SampleID);
            para[10] = objPara.GetPara("@status", objreq.Status);
            para[11] = objPara.GetPara("@etno", objreq.EtNo);
            para[12] = objPara.GetPara("@etfno", objreq.ETFNO);



            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_SampleReqPlan(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[44];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@description", objreq.DESCRIPTION);
            para[3] = objPara.GetPara("@brandname", objreq.BrandName);
            para[4] = objPara.GetPara("@buyerreqdate", objreq.BuyerReqDate);
            para[5] = objPara.GetPara("@buyeremref", objreq.BuyerEMRef);
            para[6] = objPara.GetPara("@oldsamplereqno", objreq.Oldsmpleid);
            para[7] = objPara.GetPara("@sampletype", objreq.SampleType);
            para[8] = objPara.GetPara("@fabric", objreq.Fabric);
            para[9] = objPara.GetPara("@color", objreq.Color);
            para[10] = objPara.GetPara("@etno", objreq.EtNo);
            para[11] = objPara.GetPara("@etfno", objreq.ETFNO);
            para[12] = objPara.GetPara("@size", objreq.Size);
            para[13] = objPara.GetPara("@factoryname", objreq.FactoryName);
            para[14] = objPara.GetPara("@searson", objreq.Searson);
            para[15] = objPara.GetPara("@length", objreq.Length);
            para[16] = objPara.GetPara("@qty", objreq.QTy);
            para[17] = objPara.GetPara("@block", objreq.Block);
            para[18] = objPara.GetPara("@fabricupdate", objreq.FabricUpdateDate);
            para[19] = objPara.GetPara("@trimsupdate", objreq.TrimsUpdate);
            para[20] = objPara.GetPara("@styleupdate", objreq.StyleUpdate);
            para[21] = objPara.GetPara("@fitupdate", objreq.FitUpdate);
            para[22] = objPara.GetPara("@targetdate", objreq.TargetDate1);
            para[23] = objPara.GetPara("@plandate", objreq.PlanDate1);
            para[24] = objPara.GetPara("@remark", objreq.Remark);
            para[25] = objPara.GetPara("@isactive", objreq.IsActive);
            para[26] = objPara.GetPara("@isplanned", objreq.IsPlanned);
            para[27] = objPara.GetPara("@fabricupdatedate", objreq.FabricUpdateDate);
            para[28] = objPara.GetPara("@totalqty", objreq.TotalQty);
            para[29] = objPara.GetPara("@status", objreq.Status);
            para[30] = objPara.GetPara("@issampleid", objreq.IsSampleID);
            para[31] = objPara.GetPara("@buyerrequireddate", objreq.BuyerRequiredDate);
            para[32] = objPara.GetPara("@buyerid", objreq.Buyerid);
            para[33] = objPara.GetPara("@fcyid", objreq.FactoryID);
            para[34] = objPara.GetPara("@persampleqty", objreq.PerSampleTotalQty1);
            para[35] = objPara.GetPara("@enquiryno", objreq.ENQUIRYNO);
            para[36] = objPara.GetPara("@patternstatuts", objreq.Patternstatus);
            para[37] = objPara.GetPara("@RemakReason", objreq.RemakReason);
            para[38] = objPara.GetPara("@Remakbywhom", objreq.Remakbywhom);
            para[39] = objPara.GetPara("@BuyerPONO", objreq.BuyerPONO);
            para[40] = objPara.GetPara("@BuyerStyleNo", objreq.BuyerStyleNo);
            para[41] = objPara.GetPara("@IsRemak", objreq.IsRemak);
            para[42] = objPara.GetPara("@pono", objreq.PONUMBER);
            para[43] = objPara.GetPara("@EXFCYDATE", objreq.EXFCYDATE);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //selectallplan
    public DataTable selectallplan(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isplanned", objreq.IsPlanned);
            para[2] = objPara.GetPara("@status", objreq.Status);
            para[3] = objPara.GetPara("@factoryname", objreq.FactoryName);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable searchsamplebyplandate1(string mode, string plandate)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@plandate", plandate);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable searchsamplebyplandate(string mode, string plandate, string date)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@plandate", date);
            para[2] = objPara.GetPara("@buyerreqdate", plandate);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //selectallsampleidtruebysmpid

    public DataTable selectallsampleidtruebysmpid(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issampleid", objreq.IsSampleID);
            para[2] = objPara.GetPara("@isactive", objreq.IsActive);
            para[3] = objPara.GetPara("@status", objreq.Status);
            para[4] = objPara.GetPara("@regid", objreq.RegID);
            para[5] = objPara.GetPara("@sampleid", objreq.SampleID);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getsampletypes
    public DataTable getsampletypes_eurodevelopment(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsampletypes(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getproducts(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getsmplestatus
    public DataTable getsmplestatus1(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsmplestatus(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getallsamplereq_smplestatus
    public DataTable getallsamplereq_smplstatus2(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objreq.Status);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallsamplereq_smplstatus1(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallsamplereq_smplstatus12(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objreq.Status);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallsamplereq_smplstatus(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@status", objreq.Status);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getallsamplereq_pending
    public DataTable getallsamplereq_pending(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbysampleid(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", objreq.SampleID);
            para[2] = objPara.GetPara("@regid", objreq.RegID);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //selectallsampleidtruebydate

    public DataTable selectallsampleidtruebydate(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issampleid", objreq.IsSampleID);
            para[2] = objPara.GetPara("@isactive", objreq.IsActive);
            para[3] = objPara.GetPara("@status", objreq.Status);
            para[4] = objPara.GetPara("@buyername", objreq.BuyerName);
            para[5] = objPara.GetPara("@regid", objreq.RegID);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getallsampleidbyregid1(string mode,Int32 regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid",regid);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallsampleidbyregid(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallsampleidtrue(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issampleid", objreq.IsSampleID);
            para[2] = objPara.GetPara("@isactive", objreq.IsActive);
            para[3] = objPara.GetPara("@status", objreq.Status);
            para[4] = objPara.GetPara("@regid", objreq.RegID);


            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_SampleReqPlan_UpdateTbl(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleinchargeid", objreq.SampleIncharge);
            para[2] = objPara.GetPara("@sampleid", objreq.SampleID);
            para[3] = objPara.GetPara("@status", objreq.Status1);
            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleupdatetbl", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetAllData(string mode, BO_Add_PlanReq objreq)
    {
        SqlParameter[] para = new SqlParameter[25];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objreq.RegID);
            para[2] = objPara.GetPara("@buyername", objreq.BuyerName);
            para[3] = objPara.GetPara("@buyerreqdate", objreq.BuyerReqDate);
            para[4] = objPara.GetPara("@buyeremref", objreq.BuyerEMRef);
            para[5] = objPara.GetPara("@oldsamplereqno ", objreq.BuyerReqDate);
            para[6] = objPara.GetPara("@sampletype", objreq.BuyerEMRef);
            para[7] = objPara.GetPara("@fabric", objreq.BuyerEMRef);
            para[8] = objPara.GetPara("@color", objreq.BuyerEMRef);
            para[9] = objPara.GetPara("@etno", objreq.BuyerEMRef);
            para[10] = objPara.GetPara("@size", objreq.BuyerEMRef);
            para[11] = objPara.GetPara("@factoryname", objreq.BuyerEMRef);
            para[12] = objPara.GetPara("@searson", objreq.IsActive);
            para[13] = objPara.GetPara("@qty", objreq.IsActive);
            para[14] = objPara.GetPara("@fabricupdate", objreq.IsActive);
            para[15] = objPara.GetPara("@trimsupdate", objreq.IsActive);
            para[16] = objPara.GetPara("@styleupdate", objreq.IsActive);
            para[17] = objPara.GetPara("@fitupdate", objreq.IsActive);
            para[18] = objPara.GetPara("@targetdate", objreq.IsActive);
            para[19] = objPara.GetPara("@plandate", objreq.IsActive);
            para[20] = objPara.GetPara("@remark", objreq.IsActive);
            para[21] = objPara.GetPara("@isactive", objreq.IsActive);
            para[22] = objPara.GetPara("@isplanned", objreq.IsActive);
            para[23] = objPara.GetPara("@fabricupdatedate", objreq.IsActive);
            para[24] = objPara.GetPara("@totalqty", objreq.TotalQty);

            DataTable dt = new DataTable();
            dt = obj.SelectByPara("IU_sampleplanrequest", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public bool Checkifexits(string mode, BO_Add_Regi objreg)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@username", objreg.UserName);
            para[1] = objPara.GetPara("@isactive", objreg.IsActive);
            para[2] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_Registrationxx", para);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else { return false; }
        }
        catch (Exception exp)
        {
            throw exp;
        }
        return true;

    }

}


