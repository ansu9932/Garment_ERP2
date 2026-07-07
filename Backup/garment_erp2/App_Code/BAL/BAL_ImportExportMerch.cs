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


public class BAL_ImportExportMerch
{
    public BAL_ImportExportMerch()
    {

    }

    BAL_GetPara objPara = new BAL_GetPara();


    public DataTable GETTOTALCHARGEALL(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatechargesinvoicedetails(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@awbno", objcourier.AWBNO);
            para[2] = objPara.GetPara("@charges", objcourier.Couriercharger);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbyinvoiceid(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceid", objcourier.Invoiceid);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsumchargesBYTYPE(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@couriertype", objcourier.Couriertype);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsumchargesBYTYPEANDDOCTYPE(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[2] = objPara.GetPara("@doctype", objcourier.Doctype);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Searchinvoicedetailsbydatewise_merch(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objcourier.DATE1);
            para[2] = objPara.GetPara("@couriertype", objcourier.Couriertype);

            dt = obj.SelectByPara("IU_CourierImportExport_Fabric", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IMPORT_FREE(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objcourier.RegID);
            para[2] = objPara.GetPara("@couriertype", objcourier.Couriertype);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IMPORT_CHARGES(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objcourier.Sender);
            para[2] = objPara.GetPara("@couriertype", objcourier.Couriertype);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Searchinvoicedetailsbydatewise(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@shipmentdate", objcourier.SHIPMENTDATE);
            para[2] = objPara.GetPara("@couriertype", objcourier.Couriertype);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Searchinvoicedetailsbydatewise1(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@shipmentdate", objcourier.SHIPMENTDATE);
            para[2] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[3] = objPara.GetPara("@sender", objcourier.Sender);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable alldatamerchantisercourier(string mode, string awbno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@awbno", awbno);
            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    
    public DataTable getsampletypes(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcouriercompanyname(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbytype_fabric(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[2] = objPara.GetPara("@regid", objcourier.RegID);

            dt = obj.SelectByPara("IU_CourierImportExport_Fabric", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdatabyawbno(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@awbno", objcourier.AWBNO);

            dt = obj.SelectByPara("IU_CourierImportExport_Fabric", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbytype(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[2] = objPara.GetPara("@regid", objcourier.RegID);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallreport(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objcourier.Merchantname);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable searchhandoverdetails(string mode, int regid, int etno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", regid);
            para[2] = objPara.GetPara("@id2", etno);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectall(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", objcourier.RegID);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    //public DataTable Allinvoicedetailsbyuserwis(string mode, BO_Add_ImportExportMerch objcourier)
    //{
    //    SqlParameter[] para = new SqlParameter[2];
    //    DAL obj = new DAL();
    //    DataTable dt = new DataTable();
    //    try
    //    {

    //        para[0] = objPara.GetPara("@mode", mode);
    //        para[1] = objPara.GetPara("@couriertype", @couriertype);

    //        dt = obj.SelectByPara("IU_InvoiceDetails", para);
    //        return dt;
    //    }
    //    catch (Exception exp)
    //    {
    //        throw exp;
    //    }
    //}
    public DataTable Allinvoicedetailsbypending(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable AllinvoicedetailsbyCOURIERTYPE(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@couriertype", objcourier.Couriertype);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateinvoicedetails(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@weigth", objcourier.Weight);
            para[2] = objPara.GetPara("@charges", objcourier.Couriercharger);
            para[3] = objPara.GetPara("@status", objcourier.STATUS);
            para[4] = objPara.GetPara("@paymentduedate", objcourier.Paymentduedate);
            para[5] = objPara.GetPara("@paymentstatus", objcourier.Paymentstatus);
            para[6] = objPara.GetPara("@invoiceid", objcourier.Invoiceid);
            para[7] = objPara.GetPara("@invoiceno", objcourier.INVOICENAME);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_INVOICEDETAILS(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[15];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@shipmentdate", objcourier.SHIPMENTDATE);
            para[2] = objPara.GetPara("@sender", objcourier.Sender);
            para[3] = objPara.GetPara("@receiver", objcourier.Received);
            para[4] = objPara.GetPara("@weigth", objcourier.Weight);
            para[5] = objPara.GetPara("@noofpaking", objcourier.NOOfPacking);
            para[6] = objPara.GetPara("@charges", objcourier.Couriercharger);
            para[7] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[8] = objPara.GetPara("@doctype", objcourier.Doctype);
            para[9] = objPara.GetPara("@awbno", objcourier.AWBNO);
            para[10] = objPara.GetPara("@courierservices", objcourier.CourierCompanyName);

            para[11] = objPara.GetPara("@status", objcourier.CourierStatus);
            para[12] = objPara.GetPara("@paymentduedate", objcourier.Paymentduedate);

            para[13] = objPara.GetPara("@paymentstatus", objcourier.Paymentstatus);
            para[14] = objPara.GetPara("@isdebit", objcourier.Isdebit);

            dt = obj.SelectByPara("IU_InvoiceDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_ImportExportFabric(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[20];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@date", objcourier.DATE1);
            para[1] = objPara.GetPara("@swatchtype", objcourier.Swatchtype);
            para[2] = objPara.GetPara("@suppliername", objcourier.SupplierName);
            para[3] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[4] = objPara.GetPara("@weigth", objcourier.Weight);
            para[5] = objPara.GetPara("@noofpkg", objcourier.NOOfPacking);
            para[6] = objPara.GetPara("@couriercompany", objcourier.CourierCompanyName);
            para[7] = objPara.GetPara("@mode", mode);
            para[8] = objPara.GetPara("@awbno", objcourier.AWBNO);
            para[9] = objPara.GetPara("@courierstatus", objcourier.CourierStatus);
            para[10] = objPara.GetPara("@courieramt", objcourier.Couriercharger);
            para[11] = objPara.GetPara("@merchantname", objcourier.Merchantname);

            para[12] = objPara.GetPara("@color", objcourier.COLOR);
            para[13] = objPara.GetPara("@regid", objcourier.RegID);

            para[14] = objPara.GetPara("@newetfno", objcourier.Newetfno);
            para[15] = objPara.GetPara("@artno", objcourier.Artno);
            para[16] = objPara.GetPara("@etfno", objcourier.ETFNO);
            para[17] = objPara.GetPara("@remark", objcourier.Remark);
            para[18] = objPara.GetPara("@doctype", objcourier.Doctype);
            para[19] = objPara.GetPara("@developmentno", objcourier.Developmentno);

            dt = obj.SelectByPara("IU_CourierImportExport_Fabric", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectall_fabric(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_CourierImportExport_Fabric", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_ImportExportMerch(string mode, BO_Add_ImportExportMerch objcourier)
    {
        SqlParameter[] para = new SqlParameter[23];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@date", objcourier.DATE);
            para[1] = objPara.GetPara("@buyername", objcourier.BuyerName);
            para[2] = objPara.GetPara("@brandname", objcourier.BrandName);
            para[3] = objPara.GetPara("@couriertype", objcourier.Couriertype);
            para[4] = objPara.GetPara("@weigth", objcourier.Weight);
            para[5] = objPara.GetPara("@noofpkg", objcourier.NOOfPacking);
            para[6] = objPara.GetPara("@couriercompany", objcourier.CourierCompanyName);
            para[7] = objPara.GetPara("@mode", mode);
            para[8] = objPara.GetPara("@awbno", objcourier.AWBNO);
            para[9] = objPara.GetPara("@courierstatus", objcourier.CourierStatus);
            para[10] = objPara.GetPara("@couriercharge", objcourier.Couriercharger);
            para[11] = objPara.GetPara("@merchantname", objcourier.Merchantname);

            para[12] = objPara.GetPara("@size", objcourier.SIZE);
            para[13] = objPara.GetPara("@color", objcourier.COLOR);
            para[14] = objPara.GetPara("@sampletype", objcourier.SAMPLETYPE);
            para[15] = objPara.GetPara("@newetfno", objcourier.Newetfno);
            para[16] = objPara.GetPara("@etno", objcourier.ETNO);
            para[17] = objPara.GetPara("@regid", objcourier.RegID);
            para[18] = objPara.GetPara("@doctype", objcourier.Doctype);
            para[19] = objPara.GetPara("@swatchtype", objcourier.Swatchtype);
            para[20] = objPara.GetPara("@remark", objcourier.Remark);
            para[21] = objPara.GetPara("@enquiryno", objcourier.EnquiryNo);
            para[22] = objPara.GetPara("@sampleid", objcourier.Sampleid);

            dt = obj.SelectByPara("IU_CourierImportExport_Mercht", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
}

