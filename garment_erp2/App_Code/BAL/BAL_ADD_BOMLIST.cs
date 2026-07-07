using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class BAL_ADD_BOMLIST
{
    BAL_GetPara objPara = new BAL_GetPara();

    public BAL_ADD_BOMLIST()
    {
        //CONSTRUCTOR CALL
    }
    public DataTable Searchtrimsitembyitemname(string _mode,string itemname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@name", itemname);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookingnobylpono(string _mode, string _lpono)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@lpono1", _lpono);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetTrimsListDESCENDINGORDER(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        
        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_trimsitem(string _mode, BO_ADD_BOMLIST objbom)
    {
        SqlParameter[] Para = new SqlParameter[17];
        DAL dal = new DAL();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@datetime", objbom.Datetime);
        Para[2] = objPara.GetPara("@subcategoryid", objbom.Subcategoryid);
        Para[3] = objPara.GetPara("@itemreferencename", objbom.Itemreferencename);
        Para[4] = objPara.GetPara("@size", objbom.SIZE);
        Para[5] = objPara.GetPara("@itemcolor", objbom.ITEMCOLOR);
        Para[6] = objPara.GetPara("@shadereference", objbom.Shadereference);
        Para[7] = objPara.GetPara("@trimunitid", objbom.Trimunitid);
        Para[8] = objPara.GetPara("@trimsqtyperpack", objbom.Trimsqtyperpack);
        Para[9] = objPara.GetPara("@operandby", objbom.Operandby);
        Para[10] = objPara.GetPara("@regid", objbom.Regid);
        Para[11] = objPara.GetPara("@isactive", objbom.Isactive);
        Para[12] = objPara.GetPara("@itemdescription", objbom.Itemdescription);
        Para[13] = objPara.GetPara("@supplierid", objbom.Supplierid);
        Para[14] = objPara.GetPara("@unitprice", objbom.Unitprice);
        Para[15] = objPara.GetPara("@currencyid", objbom.Currencyid);
        Para[16] = objPara.GetPara("@trimsimage", objbom.Image);

        try
        {
            dal.IUD("IU_bomlist_new", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable checkitemexistorno(string _mode, Int32 _subcategoryid, string _ITEMREFERENCENAME, string _SHADNAME, string _SIZE,string _itemcolor,decimal _perpackqty)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@subcategoryid", _subcategoryid);
        Para[2] = objPara.GetPara("@itemreferencename", _ITEMREFERENCENAME);
        Para[3] = objPara.GetPara("@shadereference", _SHADNAME);
        Para[4] = objPara.GetPara("@SIZE", _SIZE);
        Para[5] = objPara.GetPara("@itemcolor", _itemcolor);
        Para[6] = objPara.GetPara("@trimsqtyperpack", _perpackqty);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_COLORSHADBYITEMREFENRECEANDITEMNAME(string _mode, Int32 _subcategoryid, string _ITEMREFERENCENAME, string _SHADNAME, string _SIZE)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@subcategoryid", _subcategoryid);
        Para[2] = objPara.GetPara("@itemreferencename", _ITEMREFERENCENAME);
        Para[3] = objPara.GetPara("@shadereference", _SHADNAME);
        Para[4] = objPara.GetPara("@SIZE", _SIZE);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_SHADBYITEMREFENRECEANDITEMNAME(string _mode, Int32 _subcategoryid, string _ITEMREFERENCENAME)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@subcategoryid", _subcategoryid);
        Para[2] = objPara.GetPara("@itemreferencename", _ITEMREFERENCENAME);

        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_itemreferencenameBYID(string _mode, Int32 _subcategoryid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@subcategoryid", _subcategoryid);
        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_SIZEBYITEM(string _mode, Int32 _subcategoryid, string _ITEMREFE, string _SHAD)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        Para[1] = objPara.GetPara("@subcategoryid", _subcategoryid);
        Para[2] = objPara.GetPara("@itemreferencename", _ITEMREFE);
        Para[3] = objPara.GetPara("@shadereference", _SHAD);


        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_unit(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objPara.GetPara("@mode", _mode);
        

        try
        {
            dt = dal.GetTable("IU_bomlist_new", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


}

