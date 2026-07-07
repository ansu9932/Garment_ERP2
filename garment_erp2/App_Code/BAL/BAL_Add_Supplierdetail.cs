using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;


public class BAL_Add_Supplierdetail
{
    public BAL_Add_Supplierdetail()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();

    public bool checkifexistsuppliername(string mode, string suppname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", suppname);

            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable checkifexist(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //getrange

    public DataTable getrange(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objsupplier.Supplierid);

            dt = obj.SelectByPara("InsertTotalRangedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getmaxvalue(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_Supplierrangedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getmaxrange(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isrange", objsupplier.IsRange);

            dt = obj.SelectByPara("IU_Supplierrangedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //getsupplierid
    public DataTable getsupplierid(string mode, BO_Add_Supplierdetail objsupplier)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", objsupplier.Suppliername);
            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
        return dt;
    }


    public DataTable searchbysuppliername(string mode, BO_Add_Supplierdetail objsupplier)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", objsupplier.Suppliername);
            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
        return dt;
    }


    public DataTable getsuppliername(string mode, BO_Add_Supplierdetail objsupplier)
    {

        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objsupplier.Supplierid);
            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
        return dt;
    }

    public DataTable updatedata(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[32];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", objsupplier.Suppliername);
            para[2] = objPara.GetPara("@address", objsupplier.Address);
            para[3] = objPara.GetPara("@emailid", objsupplier.EmailID);
            para[4] = objPara.GetPara("@phonenumber", objsupplier.PhoneNumber);
            para[5] = objPara.GetPara("@range", objsupplier.Range);
            para[6] = objPara.GetPara("@suppliercode", objsupplier.SupplierCode);
            para[7] = objPara.GetPara("@supplierstatus", objsupplier.SupplierStatus);
            para[8] = objPara.GetPara("@regid", objsupplier.RegID);
            para[9] = objPara.GetPara("@country", objsupplier.CountryID);
            para[10] = objPara.GetPara("@contactpersonname1", objsupplier.CPN1);
            para[11] = objPara.GetPara("@contactpersonname2", objsupplier.CPN2);
            para[12] = objPara.GetPara("@contactpersonname3", objsupplier.CPN3);
            para[13] = objPara.GetPara("@especiallity", objsupplier.ESPECIALITY1);
            para[14] = objPara.GetPara("@especiallity2", objsupplier.ESPECIALITY2);
            para[15] = objPara.GetPara("@especiallity3", objsupplier.ESPECIALITY3);
            para[16] = objPara.GetPara("@emailid1", objsupplier.EmailID1);
            para[17] = objPara.GetPara("@emailid2", objsupplier.EmailID2);
            para[18] = objPara.GetPara("@emailid3", objsupplier.EmailID3);
            para[19] = objPara.GetPara("@mobileno1", objsupplier.MobileNo1);
            para[20] = objPara.GetPara("@mobileno2", objsupplier.MobileNo2);
            para[21] = objPara.GetPara("@mobileno3", objsupplier.MobileNo3);
            para[22] = objPara.GetPara("@companytype", objsupplier.CompanyType);
            para[23] = objPara.GetPara("@dialcode", objsupplier.DialCode);
            para[24] = objPara.GetPara("@date", objsupplier.Date);
            para[25] = objPara.GetPara("@supplierid", objsupplier.Supplierid);
            
            para[26] = objPara.GetPara("@website1", objsupplier.Website1);
            para[27] = objPara.GetPara("@website2", objsupplier.Website2);
            para[28] = objPara.GetPara("@website3", objsupplier.Website3);

            para[29] = objPara.GetPara("@skypeid1", objsupplier.Skype1);
            para[30] = objPara.GetPara("@skypeid2", objsupplier.Skype2);
            para[31] = objPara.GetPara("@skypeid3", objsupplier.Skype3);
            
            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[31];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", objsupplier.Suppliername);
            para[2] = objPara.GetPara("@address", objsupplier.Address);
            para[3] = objPara.GetPara("@emailid", objsupplier.EmailID);
            para[4] = objPara.GetPara("@phonenumber", objsupplier.PhoneNumber);
            para[5] = objPara.GetPara("@range", objsupplier.Range);
            para[6] = objPara.GetPara("@suppliercode", objsupplier.SupplierCode);
            para[7] = objPara.GetPara("@supplierstatus", objsupplier.SupplierStatus);
            para[8] = objPara.GetPara("@regid", objsupplier.RegID);
            para[9] = objPara.GetPara("@country", objsupplier.CountryID);
            para[10] = objPara.GetPara("@contactpersonname1", objsupplier.CPN1);
            para[11] = objPara.GetPara("@contactpersonname2", objsupplier.CPN2);
            para[12] = objPara.GetPara("@contactpersonname3", objsupplier.CPN3);
            para[13] = objPara.GetPara("@especiallity", objsupplier.ESPECIALITY1);
            para[14] = objPara.GetPara("@especiallity2", objsupplier.ESPECIALITY2);
            para[15] = objPara.GetPara("@especiallity3", objsupplier.ESPECIALITY3);
            para[16] = objPara.GetPara("@emailid1", objsupplier.EmailID1);
            para[17] = objPara.GetPara("@emailid2", objsupplier.EmailID2);
            para[18] = objPara.GetPara("@emailid3", objsupplier.EmailID3);
            para[19] = objPara.GetPara("@mobileno1", objsupplier.MobileNo1);
            para[20] = objPara.GetPara("@mobileno2", objsupplier.MobileNo2);
            para[21] = objPara.GetPara("@mobileno3", objsupplier.MobileNo3);
            para[22] = objPara.GetPara("@companytype", objsupplier.CompanyType);
            para[23] = objPara.GetPara("@dialcode", objsupplier.DialCode);
            para[24] = objPara.GetPara("@date", objsupplier.Date);

            para[25] = objPara.GetPara("@website1", objsupplier.Website1);
            para[26] = objPara.GetPara("@website2", objsupplier.Website2);
            para[27] = objPara.GetPara("@website3", objsupplier.Website3);

            para[28] = objPara.GetPara("@skypeid1", objsupplier.Skype1);
            para[29] = objPara.GetPara("@skypeid2", objsupplier.Skype2);
            para[30] = objPara.GetPara("@skypeid3", objsupplier.Skype3);
            

            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void update(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@suppliername", objsupplier.Suppliername);
            para[2] = objPara.GetPara("@address", objsupplier.Address);
            para[3] = objPara.GetPara("@emailid", objsupplier.EmailID);
            para[4] = objPara.GetPara("@phonenumber", objsupplier.PhoneNumber);
            para[5] = objPara.GetPara("@range", objsupplier.Range);
            para[6] = objPara.GetPara("@suppliercode", objsupplier.SupplierCode);
            para[7] = objPara.GetPara("@supplierstatus", objsupplier.SupplierStatus);
            para[8] = objPara.GetPara("@supplierid", objsupplier.Supplierid);
            para[9] = objPara.GetPara("@regid", objsupplier.RegID);
            dt = obj.SelectByPara("IUD_SupplierDetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable selectallbyid(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objsupplier.Supplierid);

            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallsupplierbyspciallity(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@especiallity",objsupplier.ESPECIALITY1);

            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IUD_SupplierDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void inserttotalrange(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objsupplier.Supplierid);
            para[2] = objPara.GetPara("@suppliercode", objsupplier.SupplierCode);
            para[3] = objPara.GetPara("@totalrange", objsupplier.Range1);
            para[4] = objPara.GetPara("@range", objsupplier.Range);

            obj.IUD("InsertTotalRangedetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void updaterange(string mode, string trange, int sid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid",sid);
            para[2] = objPara.GetPara("@totalrange",trange);
        
            obj.IUD("InsertTotalRangedetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void insertrange(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objsupplier.Supplierid);
            para[2] = objPara.GetPara("@startingrange", objsupplier.StartingRange);
            para[3] = objPara.GetPara("@endingrage", objsupplier.EndingRage);
            para[4] = objPara.GetPara("@etfno", objsupplier.ETFNO);
            para[5] = objPara.GetPara("@isrange", objsupplier.IsRange);

            obj.IUD("IU_Supplierrangedetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


}

