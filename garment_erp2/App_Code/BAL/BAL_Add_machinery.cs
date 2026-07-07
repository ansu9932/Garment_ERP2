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

public class BAL_Add_machinery
{
    public BAL_Add_machinery()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();

    //getmachinepartpurchasedetails

    public DataTable GetNewBuldingProcedureList(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }

    public DataTable RequestForPaymentNewBuilding(string mode,Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@id", _id);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }

    public DataTable getmachinepartpurchasedetails(string mode, Int32 _pid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@PID", _pid);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable InsertNewBuldingPaymentRequest(string mode,Int32 _id,DateTime _from1,DateTime _to1,decimal _amount,decimal _balanceamount,Int32 _regid,string _remark,string _paymentsttauts)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@ID", _id);
        para[2] = objPara.GetPara("@from1", _from1);
        para[3] = objPara.GetPara("@to1", _to1);
        para[4] = objPara.GetPara("@amount", _amount);
        para[5] = objPara.GetPara("@BalanceAmount", _balanceamount);
        para[6] = objPara.GetPara("@regid", _regid);
        para[7] = objPara.GetPara("@remark", _remark);
        para[8] = objPara.GetPara("@paymentstatus", _paymentsttauts);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable getmachinesizedetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable getmachinerefdetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable getcomponentdetasbyid(string mode, Int32 _machinetypeid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@machinetypeid", _machinetypeid);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable updatemachinegrvno(string mode, Int32 _bid, string _billofentry, string _invoiceno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@bid", _bid);
        para[2] = objPara.GetPara("@billofentry", _billofentry);
        para[3] = objPara.GetPara("@invoiceno", _invoiceno);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable GETBRANDDETAILSandtypebyid(string mode, Int32 _bid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@bid", _bid);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable getmachinepurchasedetailsbyid1(string mode, Int32 PURCHASEID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@purchaseno", PURCHASEID);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable getmachinedetailsbyid(string mode, Int32 machinetypeid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@machinetypeid", machinetypeid);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable getmachinedetailsbyPURCHASEORDERZERO(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }

    public DataTable GETBRANDDETAILS(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;

    }
    public DataTable GETBRANDDETAILSandtype(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        DataTable dt = new DataTable();
        para[0] = objPara.GetPara("@mode", mode);
        dt = obj.GetTable("IU_MACHINERY", para, true);
        return dt;
    }
    public DataTable insert_machinetransfer(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@machinetypeid", objm.Machinetypeid);
        para[2] = objPara.GetPara("@transferdate", objm.Datetime);
        para[3] = objPara.GetPara("@transferfromfcyid", objm.Fcyid);
        para[4] = objPara.GetPara("@transfertofcyid", objm.Fcyidto);
        para[5] = objPara.GetPara("@regid", objm.Regid);
        para[6] = objPara.GetPara("@remark", objm.Remark);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable insert_MACHINEref(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@datetime", objm.Datetime);
        para[2] = objPara.GetPara("@regid", objm.Regid);
        para[3] = objPara.GetPara("@ref", objm._ref1.ToUpper());

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable insert_MACHINESIZE(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@datetime", objm.Datetime);
        para[2] = objPara.GetPara("@regid", objm.Regid);
        para[3] = objPara.GetPara("@SIZE", objm.Size.ToUpper());

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable insert_machinecomponent(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@machinetypeid", objm.Machinetypeid);
        para[2] = objPara.GetPara("@datetime", objm.Datetime);
        para[3] = objPara.GetPara("@regid", objm.Regid);
        para[4] = objPara.GetPara("@componentname", objm.Component);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable insert_machinerycomponent(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[14];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@componentid", objm.COMPONENTID);
        para[2] = objPara.GetPara("@machinetypeid", objm.Machinetypeid);
        para[3] = objPara.GetPara("@supplierid", objm.Supplierid);
        para[4] = objPara.GetPara("@unitprice", objm.Unitprice);
        para[5] = objPara.GetPara("@currencyid", objm.Currencyid);
        para[6] = objPara.GetPara("@totalamt", objm.Totalamt);
        para[7] = objPara.GetPara("@datetime", objm.Datetime);
        para[8] = objPara.GetPara("@status", objm.Status);
        para[9] = objPara.GetPara("@regid", objm.Regid);
        para[10] = objPara.GetPara("@qty", objm.Purqty);
        para[11] = objPara.GetPara("@machineunitno", objm.Machineunitno);
        para[12] = objPara.GetPara("@componentsizeid", objm.Machinesizeid);
        para[13] = objPara.GetPara("@componentrefid", objm.Machinerefid);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable insert_machinerysupplier(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@suppliername", objm.Suppliername);
        para[2] = objPara.GetPara("@address", objm.Address);
        para[3] = objPara.GetPara("@country", objm.Country);
        para[4] = objPara.GetPara("@datetime", objm.Datetime);
        para[5] = objPara.GetPara("@emailid", objm.Emailid);
        para[6] = objPara.GetPara("@mobile", objm.Mobileno);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable insert_dept(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@deptname", objm.Department);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable INSERBRAND_MACHINERY(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@brandname", objm.Brandname);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable GETNUMBERPURCHASEORDER(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable updatepurchasenoonmachineorder_APPROVED(string mode, string _approvedbyname, string _remark, Int32 _MUNITE)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@approvedbywhome", _approvedbyname);
        para[2] = objPara.GetPara("@MACHINEUNITNO", _MUNITE);
        para[3] = objPara.GetPara("@remark", _remark);
        

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable updatepurchasenoonmachineorder_NEW(string mode, Int32 _SUPPLIERID, Int32 _PNO, Int32 _MUNITE)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@purchaseno", _PNO);
        para[2] = objPara.GetPara("@MACHINEUNITNO", _MUNITE);
        para[3] = objPara.GetPara("@SUPPLIERID", _SUPPLIERID);
        
        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public DataTable updatepurchasenoonmachine(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@regid", objm.Regid);

        dt = obj.SelectByPara("IU_MACHINERY", para);
        return dt;


    }
    public void INSERT_BRANDWISETYPE1(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@BID", objm.Bid);
        para[2] = objPara.GetPara("@typename", objm.Brandtype);
        

        obj.IUD("IU_MACHINERY", para);



    }

    public void INSERT_BRANDWISETYPE(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@BID", objm.Bid);
        para[2] = objPara.GetPara("@typename", objm.Brandtype);
        para[3] = objPara.GetPara("@serialno", objm.Serialno);
        para[4] = objPara.GetPara("@modalno", objm.Modelno);

        obj.IUD("IU_MACHINERY", para);



    }
    public void INSERT_MACHINEDETAILS(string mode, BO_Add_machinery objm)
    {
        SqlParameter[] para = new SqlParameter[19];
        DAL obj = new DAL();

        DataTable dt = new DataTable();

        para[0] = objPara.GetPara("@mode", mode);
        para[1] = objPara.GetPara("@datetime", objm.Datetime);
        para[2] = objPara.GetPara("@machinetypeid", objm.Machinetypeid);
        para[3] = objPara.GetPara("@supplierid", objm.Supplierid);
        para[4] = objPara.GetPara("@modelno", objm.Modelno);
        para[5] = objPara.GetPara("@serialno", objm.Serialno);
        para[6] = objPara.GetPara("@unitprice", objm.Unitprice);
        para[7] = objPara.GetPara("@currencyid", objm.Currencyid);
        para[8] = objPara.GetPara("@totalamt", objm.Totalamt);
        para[9] = objPara.GetPara("@deptid", objm.Deptid);
        para[10] = objPara.GetPara("@fcyid", objm.Fcyid);
        para[11] = objPara.GetPara("@QTY", objm.Quantity);
        para[12] = objPara.GetPara("@STATUS", objm.Status);
        para[13] = objPara.GetPara("@PURCHASETYPE", objm.PURCHASETYPE);
        para[14] = objPara.GetPara("@SIZE", objm.Size);
        para[15] = objPara.GetPara("@REF", objm.REF);
        para[16] = objPara.GetPara("@DISCOUNT", objm.DISCOUNT);
        para[17] = objPara.GetPara("@TOTALFINALAMT", objm.TOTALFINALAMT);
        para[18] = objPara.GetPara("@REMARK", objm.Remark);


        obj.IUD("IU_MACHINERY", para);



    }

}
