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


public class BAL_planeincharge
{
    public BAL_planeincharge()
    {

    }

    BAL_GetPara objPara = new BAL_GetPara();
    public DataTable IU_SampleUpdateTble(string mode, BO_Add_PlanReqIncharge objplanincharge)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@sampleinchargeid", objplanincharge.SAMPLEINCHARGEID);
            para[1] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_sampleupdatetbl", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
     
    }
    public DataTable IU_SampleMaker(string mode, BO_Add_PlanReqIncharge objplanincharge)
    {

        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@date", objplanincharge.Date);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@sampleid", objplanincharge.SAMPLEID);
            para[3] = objPara.GetPara("@samplemakername1", objplanincharge.SampleMaker1);
            para[4] = objPara.GetPara("@samplemakername2", objplanincharge.SampleMaker2);
            para[5] = objPara.GetPara("@samplemakername3", objplanincharge.SampleMaker3);
            para[6] = objPara.GetPara("@samplemakername4", objplanincharge.SampleMaker4);
            para[7] = objPara.GetPara("@remark", objplanincharge.Remark);
            para[8] = objPara.GetPara("@samplemakerno", objplanincharge.CntSmpleMaker);
            para[9] = objPara.GetPara("@regid", objplanincharge.SAMPLEINCHARGEID);


            dt = obj.SelectByPara("IU_SamplePlanIncharge", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateStatus(string mode, BO_Add_PlanReqIncharge objplanincharge)
    {

        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@sampleid", objplanincharge.SAMPLEID);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@status", objplanincharge.Status);
            dt = obj.SelectByPara("IU_sampleupdatetbl", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable PlaneUpdateStatus(string mode, BO_Add_PlanReqIncharge objplanincharge)
    {

        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@sampleid", objplanincharge.SAMPLEID);
            para[1] = objPara.GetPara("@mode", mode);
            para[2] = objPara.GetPara("@status", objplanincharge.Status);
            para[3] = objPara.GetPara("@planeddate", objplanincharge.Date);
            dt = obj.SelectByPara("IU_sampleupdatetbl", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable deletebyid(string mode, BO_Add_PlanReqIncharge objplanincharge)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@sampleid", objplanincharge.SAMPLEID);
            para[1] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_SamplePlanIncharge", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
}

