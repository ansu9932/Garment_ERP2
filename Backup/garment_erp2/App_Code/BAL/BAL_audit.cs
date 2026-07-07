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


public class BAL_audit
{
    public BAL_audit()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();


    //public DataTable selectallbysampleiddetailsiseditedfalse(string mode, BO_Add_audit objaudit)
    //{
    //    SqlParameter[] para = new SqlParameter[2];
    //    DAL obj = new DAL();

    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", objaudit.Sampleid);

    //        dt = obj.SelectByPara("IU_auditreport", para);
    //        return dt;
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }
    //}
    //public void insert_comment(string mode, BO_Add_audit objaudit)
    //{
    //    SqlParameter[] para = new SqlParameter[7];
    //    DAL obj = new DAL();

    //    try
    //    {

    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", objaudit.Sampleid);
    //        para[2] = objPara.GetPara("@date", objaudit.Date);
    //        para[3] = objPara.GetPara("@comment", objaudit.Comment);
    //        para[4] = objPara.GetPara("@username", objaudit.UserName);
    //        para[5] = objPara.GetPara("@samplepicturepath", objaudit.Picturefile);
    //        para[6] = objPara.GetPara("@fileattachedpath", objaudit.Attachedfile);

    //        obj.IUD("IU_commentreport", para);
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }
    //}
    //public DataTable selectallbysmplid_comment(string mode, BO_Add_audit objaudit)
    //{
    //    SqlParameter[] para = new SqlParameter[2];
    //    DAL obj = new DAL();

    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", objaudit.Sampleid);
    //        dt = obj.SelectByPara("IU_commentreport", para);
    //        return dt;
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }
    //}


    //public void insert_Audit(string mode, BO_Add_audit objaudit)
    //{
    //    SqlParameter[] para = new SqlParameter[6];
    //    DAL obj = new DAL();

    //    try
    //    {

    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", objaudit.Sampleid);
    //        para[2] = objPara.GetPara("@date", objaudit.Date);
    //        para[3] = objPara.GetPara("@remark", objaudit.Remark);
    //        para[4] = objPara.GetPara("@attachreport", objaudit.Attachreport);
    //        para[5] = objPara.GetPara("@commentreport", objaudit.CommentReport);

    //        obj.IUD("IU_auditreport", para);
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }
    //}
    //public DataTable selectallbysmplid_Audit(string mode, BO_Add_audit objaudit)
    //{
    //    SqlParameter[] para = new SqlParameter[2];
    //    DAL obj = new DAL();

    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", objaudit.Sampleid);
    //        dt = obj.SelectByPara("IU_auditreport", para);
    //        return dt;
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }
    //}
    //public DataTable getauditprofile(string mode, Int32 regid)
    //{
    //    SqlParameter[] para = new SqlParameter[2];
    //    DAL obj = new DAL();

    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", regid);
    //        dt = obj.SelectByPara("IU_auditreport", para);
    //        return dt;
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }

    //}
    public DataTable getauditprofile_ADMIN(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_auditreport", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable auditdetailsonlysampleid_Admin(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_auditreport", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //public DataTable auditdetailsonlysampleid(string mode, Int32 regid)
    //{
    //    SqlParameter[] para = new SqlParameter[2];
    //    DAL obj = new DAL();

    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@sampleid", regid);
    //        dt = obj.SelectByPara("IU_auditreport", para);
    //        return dt;
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }

    //}
}

