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
    BAL_GetPara objGetpara = new BAL_GetPara();

    public void insert_request(string mode, BO_ADD_PETTYCASH objp)
    {
        SqlParameter[] para = new SqlParameter[15];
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

