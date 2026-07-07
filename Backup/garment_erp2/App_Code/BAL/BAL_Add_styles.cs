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


public class BAL_Add_styles
{
    public BAL_Add_styles()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();


    public DataTable updatestatusbysmpleid(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objstyles.Status);
            para[2] = objPara.GetPara("@isedited", objstyles.Isedited);
            para[3] = objPara.GetPara("@sampleid", objstyles.Etno);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable insert_oldet(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[31];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objstyles.Date);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);
            para[3] = objPara.GetPara("@etfno", objstyles.Etfno1);
            para[4] = objPara.GetPara("@season", objstyles.Season);
            para[5] = objPara.GetPara("@buyername", objstyles.Buyername);
            para[6] = objPara.GetPara("@block", objstyles.Block);
            para[7] = objPara.GetPara("@buyerref", objstyles.Buyerref);
            para[8] = objPara.GetPara("@categoryname", objstyles.Categoryname);
            para[9] = objPara.GetPara("@descriptionpath", objstyles.Descriptionpath);
            para[10] = objPara.GetPara("@specpath", objstyles.Specpath);
            para[11] = objPara.GetPara("@stylefeaturepath", objstyles.Stylefeaturepath);
            para[12] = objPara.GetPara("@producttype", objstyles.Producttype);
            para[13] = objPara.GetPara("@packingref", objstyles.Packingref);
            para[14] = objPara.GetPara("@bindingref", objstyles.Bindingref);
            para[15] = objPara.GetPara("@wbantype", objstyles.Wbantype);
            para[16] = objPara.GetPara("@wbandno1", objstyles.Wbandno1);
            para[17] = objPara.GetPara("@wbandno2", objstyles.Wbandno2);
            para[18] = objPara.GetPara("@wbandno3", objstyles.Wbandno3);
            para[19] = objPara.GetPara("@wbandno4", objstyles.Wbandno4);
            para[20] = objPara.GetPara("@curtainref", objstyles.Curtainref);
            para[21] = objPara.GetPara("@finishingtype", objstyles.Finishingtype);
            para[22] = objPara.GetPara("@isactive", objstyles.Isactive);
            para[23] = objPara.GetPara("@remark", objstyles.Remark);
            para[24] = objPara.GetPara("@status", objstyles.Status);
            para[25] = objPara.GetPara("@isedited", objstyles.Isedited);
            para[26] = objPara.GetPara("@sampletype", objstyles.Sampletype);
            para[27] = objPara.GetPara("@sampleid", objstyles.Smpleid);//OLD ET NO
            para[28] = objPara.GetPara("@specdetails", objstyles.SpecDetails);
            para[29] = objPara.GetPara("@descdetails", objstyles.DescDetails);
            para[30] = objPara.GetPara("@buyerid", objstyles.BuyerID);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[33];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objstyles.Date);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);
            para[3] = objPara.GetPara("@etfno", objstyles.Etfno1);
            para[4] = objPara.GetPara("@season", objstyles.Season);
            para[5] = objPara.GetPara("@buyername", objstyles.Buyername);
            para[6] = objPara.GetPara("@block", objstyles.Block);
            para[7] = objPara.GetPara("@buyerref", objstyles.Buyerref);
            para[8] = objPara.GetPara("@categoryname", objstyles.Categoryname);
            para[9] = objPara.GetPara("@descriptionpath", objstyles.Descriptionpath);
            para[10] = objPara.GetPara("@specpath", objstyles.Specpath);
            para[11] = objPara.GetPara("@stylefeaturepath", objstyles.Stylefeaturepath);
            para[12] = objPara.GetPara("@producttype", objstyles.Producttype);
            para[13] = objPara.GetPara("@packingref", objstyles.Packingref);
            para[14] = objPara.GetPara("@bindingref", objstyles.Bindingref);
            para[15] = objPara.GetPara("@wbantype", objstyles.Wbantype);
            para[16] = objPara.GetPara("@wbandno1", objstyles.Wbandno1);
            para[17] = objPara.GetPara("@wbandno2", objstyles.Wbandno2);
            para[18] = objPara.GetPara("@wbandno3", objstyles.Wbandno3);
            para[19] = objPara.GetPara("@wbandno4", objstyles.Wbandno4);
            para[20] = objPara.GetPara("@curtainref", objstyles.Curtainref);
            para[21] = objPara.GetPara("@finishingtype", objstyles.Finishingtype);
            para[22] = objPara.GetPara("@isactive", objstyles.Isactive);
            para[23] = objPara.GetPara("@remark", objstyles.Remark);
            para[24] = objPara.GetPara("@status", objstyles.Status);
            para[25] = objPara.GetPara("@isedited", objstyles.Isedited);
            para[26] = objPara.GetPara("@sampletype", objstyles.Sampletype);
            para[27] = objPara.GetPara("@sampleid", objstyles.Smpleid);//OLD ET NO
            para[28] = objPara.GetPara("@specdetails", objstyles.SpecDetails);
            para[29] = objPara.GetPara("@descdetails", objstyles.DescDetails);
            para[30] = objPara.GetPara("@buyerid", objstyles.BuyerID);
            para[31] = objPara.GetPara("@frontpocket", objstyles.Frontpocket);
            para[32] = objPara.GetPara("@seam", objstyles.Seam);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable update(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[30];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objstyles.Date);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);
            para[3] = objPara.GetPara("@etfno", objstyles.Etfno1);
            para[4] = objPara.GetPara("@season", objstyles.Season);
            para[5] = objPara.GetPara("@buyername", objstyles.Buyername);
            para[6] = objPara.GetPara("@block", objstyles.Block);
            para[7] = objPara.GetPara("@buyerref", objstyles.Buyerref);
            para[8] = objPara.GetPara("@categoryname", objstyles.Categoryname);
            para[9] = objPara.GetPara("@descriptionpath", objstyles.Descriptionpath);
            para[10] = objPara.GetPara("@specpath", objstyles.Specpath);
            para[11] = objPara.GetPara("@stylefeaturepath", objstyles.Stylefeaturepath);
            para[12] = objPara.GetPara("@producttype", objstyles.Producttype);
            para[13] = objPara.GetPara("@packingref", objstyles.Packingref);
            para[14] = objPara.GetPara("@bindingref", objstyles.Bindingref);
            para[15] = objPara.GetPara("@wbantype", objstyles.Wbantype);
            para[16] = objPara.GetPara("@wbandno1", objstyles.Wbandno1);
            para[17] = objPara.GetPara("@wbandno2", objstyles.Wbandno2);
            para[18] = objPara.GetPara("@wbandno3", objstyles.Wbandno3);
            para[19] = objPara.GetPara("@wbandno4", objstyles.Wbandno4);
            para[20] = objPara.GetPara("@curtainref", objstyles.Curtainref);
            para[21] = objPara.GetPara("@finishingtype", objstyles.Finishingtype);
            para[22] = objPara.GetPara("@isactive", objstyles.Isactive);
            para[23] = objPara.GetPara("@remark", objstyles.Remark);
            para[24] = objPara.GetPara("@status", objstyles.Status);
            para[25] = objPara.GetPara("@isedited", objstyles.Isedited);
            para[26] = objPara.GetPara("@sampletype", objstyles.Sampletype);
            para[27] = objPara.GetPara("@sampleid", objstyles.Smpleid);// ETNO
            para[28] = objPara.GetPara("@specdetails", objstyles.SpecDetails);
            para[29] = objPara.GetPara("@descdetails", objstyles.DescDetails);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable selectallstylesdetailsbyetno(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //selectetnotrue 

    public DataTable selectetnotrue(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objstyles.Status);
            para[2] = objPara.GetPara("@isedited", objstyles.Isedited);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallbyetno111(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            
            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallbyetno(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallbyetno1_stylename(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampletype", objstyles.Sampletype);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallbyetno2(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallbyetno3(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);
            
            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getstyleimagebyetno(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbyetnoiseditedfalse(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);
            para[2] = objPara.GetPara("@isedited", objstyles.Isedited);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //

    public DataTable getallstylesbysmpleid(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", objstyles.Smpleid);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //

    public DataTable etnos(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            
            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable etnopending(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objstyles.Status);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable etnopending_admin(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objstyles.Status);
            
            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //etnoseal

    public DataTable etnoseal(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", objstyles.Status);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getsmpleid(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable etnofalse(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isedited", objstyles.Isedited);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getalletno(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbysampleiddetailsiseditedfalse(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isedited", objstyles.Isedited);
            para[2] = objPara.GetPara("@sampleid", objstyles.Smpleid);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable insert_features(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[36];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);
            para[3] = objPara.GetPara("@stylefeature1", objstyles.Stylefeature1);
            para[4] = objPara.GetPara("@stylefeature2", objstyles.Stylefeature2);
            para[5] = objPara.GetPara("@stylefeature3", objstyles.Stylefeature3);
            para[6] = objPara.GetPara("@stylefeature4", objstyles.Stylefeature4);
            para[7] = objPara.GetPara("@stylefeature5", objstyles.Stylefeature5);
            para[8] = objPara.GetPara("@stylefeature6", objstyles.Stylefeature6);
            para[9] = objPara.GetPara("@stylefeature7", objstyles.Stylefeature7);
            para[10] = objPara.GetPara("@stylefeature8", objstyles.Stylefeature8);
            para[11] = objPara.GetPara("@stylefeature9", objstyles.Stylefeature9);
            para[12] = objPara.GetPara("@stylefeature10", objstyles.Stylefeature10);
            para[13] = objPara.GetPara("@stylefeature11", objstyles.Stylefeature11);
            para[14] = objPara.GetPara("@stylefeature12", objstyles.Stylefeature12);
            para[15] = objPara.GetPara("@stylefeature13", objstyles.Stylefeature13);
            para[16] = objPara.GetPara("@stylefeature14", objstyles.Stylefeature14);
            para[17] = objPara.GetPara("@stylefeature15", objstyles.Stylefeature15);
            para[18] = objPara.GetPara("@stylefeature16", objstyles.Stylefeature16);
            para[19] = objPara.GetPara("@stylefeature17", objstyles.Stylefeature17);
            para[20] = objPara.GetPara("@stylefeature18", objstyles.Stylefeature18);
            para[21] = objPara.GetPara("@stylefeature19", objstyles.Stylefeature19);
            para[22] = objPara.GetPara("@stylefeature20", objstyles.Stylefeature20);
            para[23] = objPara.GetPara("@stylefeature21", objstyles.Stylefeature21);
            para[24] = objPara.GetPara("@stylefeature22", objstyles.Stylefeature22);

            para[25] = objPara.GetPara("@stylefeature23", objstyles.Stylefeature23);
            para[26] = objPara.GetPara("@stylefeature24", objstyles.Stylefeature24);
            para[27] = objPara.GetPara("@stylefeature25", objstyles.Stylefeature25);
            para[28] = objPara.GetPara("@stylefeature26", objstyles.Stylefeature26);
            para[29] = objPara.GetPara("@stylefeature27", objstyles.Stylefeature27);
            para[30] = objPara.GetPara("@stylefeature28", objstyles.Stylefeature28);
            para[31] = objPara.GetPara("@stylefeature29", objstyles.Stylefeature29);
            para[32] = objPara.GetPara("@stylefeature30", objstyles.Stylefeature30);
            para[33] = objPara.GetPara("@stylefeature31", objstyles.Stylefeature31);
            para[34] = objPara.GetPara("@stylefeature32", objstyles.Stylefeature32);
            para[35] = objPara.GetPara("@updatetime", objstyles.Updatetime);

            dt = obj.SelectByPara("IU_stylefeatures", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable update_features(string mode, BO_Add_Stylesdetails objstyles)
    {
        SqlParameter[] para = new SqlParameter[36];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etno", objstyles.Etno);
            para[2] = objPara.GetPara("@regid", objstyles.Regid);
            para[3] = objPara.GetPara("@stylefeature1", objstyles.Etfno);
            para[4] = objPara.GetPara("@stylefeature2", objstyles.Season);
            para[5] = objPara.GetPara("@stylefeature3", objstyles.Buyername);
            para[6] = objPara.GetPara("@stylefeature4", objstyles.Block);
            para[7] = objPara.GetPara("@stylefeature5", objstyles.Buyerref);
            para[8] = objPara.GetPara("@stylefeature6", objstyles.Categoryname);
            para[9] = objPara.GetPara("@stylefeature7", objstyles.Descriptionpath);
            para[10] = objPara.GetPara("@stylefeature8", objstyles.Specpath);
            para[11] = objPara.GetPara("@stylefeature9", objstyles.Stylefeaturepath);
            para[12] = objPara.GetPara("@stylefeature10", objstyles.Producttype);
            para[13] = objPara.GetPara("@stylefeature11", objstyles.Packingref);
            para[14] = objPara.GetPara("@stylefeature12", objstyles.Bindingref);
            para[15] = objPara.GetPara("@stylefeature13", objstyles.Wbantype);
            para[16] = objPara.GetPara("@stylefeature14", objstyles.Wbandno1);
            para[17] = objPara.GetPara("@stylefeature15", objstyles.Wbandno2);
            para[18] = objPara.GetPara("@stylefeature16", objstyles.Wbandno3);
            para[19] = objPara.GetPara("@stylefeature17", objstyles.Wbandno4);
            para[20] = objPara.GetPara("@stylefeature18", objstyles.Curtainref);
            para[21] = objPara.GetPara("@stylefeature19", objstyles.Finishingtype);
            para[22] = objPara.GetPara("@stylefeature20", objstyles.Isactive);
            para[23] = objPara.GetPara("@stylefeature21", objstyles.Remark);
            para[24] = objPara.GetPara("@stylefeature22", objstyles.Status);

            para[25] = objPara.GetPara("@stylefeature23", objstyles.Status);
            para[26] = objPara.GetPara("@stylefeature24", objstyles.Status);
            para[27] = objPara.GetPara("@stylefeature25", objstyles.Status);
            para[28] = objPara.GetPara("@stylefeature26", objstyles.Status);
            para[29] = objPara.GetPara("@stylefeature27", objstyles.Status);
            para[30] = objPara.GetPara("@stylefeature28", objstyles.Status);
            para[31] = objPara.GetPara("@stylefeature29", objstyles.Status);
            para[32] = objPara.GetPara("@stylefeature30", objstyles.Status);
            para[33] = objPara.GetPara("@stylefeature31", objstyles.Status);
            para[34] = objPara.GetPara("@stylefeature32", objstyles.Status);
            para[35] = objPara.GetPara("@updatetime", objstyles.Updatetime);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

}

