using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


public class BAL_Add_productionbarcodeprocess
{
    public BAL_Add_productionbarcodeprocess()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();

    public DataTable INSERT_PRODUCTIONBARCODE(string mode, BO_Add_productionbarcodeprocess objbarcode)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@partycuttingid", objbarcode.Partycuttingid);
            para[2] = objPara.GetPara("@datetime", objbarcode.Datetime);
            para[3] = objPara.GetPara("@qty", objbarcode.Qty);
            para[4] = objPara.GetPara("@regid", objbarcode.Regid);
            para[5] = objPara.GetPara("@opid", objbarcode.Opid);
            para[6] = objPara.GetPara("@pono", objbarcode.Pono);
            para[7] = objPara.GetPara("@markerid", objbarcode.Mid);
            para[8] = objPara.GetPara("@trimscategoryid", objbarcode.Categoryid);

            dt = obj.SelectByPara("IU_styledetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //updateproductionbarcodeqty
    public DataTable updateproductionbarcodeqty(string mode, Int32 _qty,Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            para[2] = objPara.GetPara("@qty", _qty);

            dt = obj.SelectByPara("IU_PRODUCTIONPROCESS", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //checkpoidexistornot
    public DataTable checkpoidexistornot(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);
            
            dt = obj.SelectByPara("IU_PRODUCTIONPROCESS", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable INSERT_taggin(string mode, BO_Add_productionbarcodeprocess objbarcode)
    {
        SqlParameter[] para = new SqlParameter[17];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@productionopid", objbarcode.Productionopid);
            para[2] = objPara.GetPara("@datetime", objbarcode.Datetime);
            para[3] = objPara.GetPara("@qty", objbarcode.Qty);
            para[4] = objPara.GetPara("@regid", objbarcode.Regid);
            para[5] = objPara.GetPara("@partycuttingid", objbarcode.Partycuttingid);
            para[6] = objPara.GetPara("@isscanning", objbarcode.Isscanning);
            para[7] = objPara.GetPara("@layqtyupdatedatetime", objbarcode.Layqtyupdatedatetime);
            para[8] = objPara.GetPara("@updateregid", objbarcode.Regid);
            para[9] = objPara.GetPara("@isactive", objbarcode.Isactive);
            para[10] = objPara.GetPara("@operationstatus", objbarcode.Operationstatus);
            para[11] = objPara.GetPara("@closingdate", DateTime.Now);
            para[12] = objPara.GetPara("@markerid", objbarcode.Markerid);
            para[13] = objPara.GetPara("@pono", objbarcode.Pono);
            para[14] = objPara.GetPara("@color", objbarcode.Color);
            para[15] = objPara.GetPara("@barcodenumber", objbarcode.Barcodenumber);
            para[16] = objPara.GetPara("@poid", objbarcode.Poid);

            dt = obj.SelectByPara("IU_PRODUCTIONPROCESS", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
}
