using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using garment_erp2.App_Code;
using garment_erp2.App_Code.BO;
namespace garment_erp2.App_Code.BAL
{
    public class BAL_ADD_IMPORTCLEAR
    {
        BAL_GetPara objGetPara = new BAL_GetPara();
        public BAL_ADD_IMPORTCLEAR()
        {
            //CONSTRUCTOR INITIALLIZE
        }

        public void InsertShippingPort(string _mode, string _Username,string _ShippingPortName)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[3];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@username", _Username);
            Para[2] = objGetPara.GetPara("@shippingportname", _ShippingPortName);
            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public void UpdateDetailsbyJobID(string _mode, string _BLNo,DateTime _etadate,DateTime _etddate,Int32 _jobid,string _Shipmode,decimal _Charges)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[7];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@blno", _BLNo);
            Para[2] = objGetPara.GetPara("@etddate", _etddate);
            Para[3] = objGetPara.GetPara("@etadate", _etadate);
            Para[4] = objGetPara.GetPara("@jobid", _jobid);
            Para[5] = objGetPara.GetPara("@shipmode", _Shipmode);
            Para[6] = objGetPara.GetPara("@charges", _Charges);
            
            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public DataTable GetImportCleardetailsbyJobID(string _mode, Int32 _lpono)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", _lpono);
            dt = dal.GetTable("Import_Clearance", Para, true);
            return dt;
        }

        public DataTable fabricpurchaseorderbylpono(string _mode,Int32 _lpono)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", _lpono);
            dt = dal.GetTable("Import_Clearance", Para, true);
            return dt;
        }

        public DataTable GetGoodsImportPlanning(string _mode)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[1];
            DAL dal = new  DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            dt = dal.GetTable("Import_Clearance", Para, true);
            return dt;
        }
        public DataTable GetAgentNameWiseChargesList(string _mode,Int32 _AgentID)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@AgentID", _AgentID);
            dt = dal.GetTable("Import_Clearance", Para, true);
            return dt;
        }

        public void UpdateImportJOBID_GoodOrignalDoc(string _mode, Int32 _JobID, string _OrignalDocRxdDate)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[3];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@OriginalDocRxdDate", _OrignalDocRxdDate);
            Para[2] = objGetPara.GetPara("@JOBID", _JobID);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdateImportJOBID_GoodDOCollected(string _mode, Int32 _JobID, DateTime _DoReceivedDate, DateTime _billofentrypassdate)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[4];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@DoReceivedDate",_DoReceivedDate);
            Para[2] = objGetPara.GetPara("@billofentrypassdate", _billofentrypassdate);
            Para[3] = objGetPara.GetPara("@JOBID", _JobID);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UPDATEDIRECTSTERLINGCHGBYJOBID(string _mode, Int32 _JobID)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@JOBID", _JobID);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdateImportJOBID_GoodsLanded(string _mode, Int32 _JobID, string _TransportReceivedbywhome,string _TransportReceivedDestination,DateTime _GoodsClearDate)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[5];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@TransportReceivedbywhome", _TransportReceivedbywhome);
            Para[2] = objGetPara.GetPara("@TransportReceivedDestination", _TransportReceivedDestination);
            Para[3] = objGetPara.GetPara("@GoodsClearDate", _GoodsClearDate);
            Para[4] = objGetPara.GetPara("@JOBID", _JobID);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public void insert_Agent(string _mode,Int32 _regid,string _suppliername)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[3];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@regid", _regid);
            Para[2] = objGetPara.GetPara("@suppliername", _suppliername);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public void Insert_GoodsImportPlanning(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[11];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@invoiceqtyentrydate", OBJ.Invoiceqtyentrydate);
            Para[2] = objGetPara.GetPara("@invoiceno", OBJ.Invoiceno);
            Para[3] = objGetPara.GetPara("@invoiceqty", OBJ.Invoiceqty);
            Para[4] = objGetPara.GetPara("@lpoitemid", OBJ.Lpoitemid);
            Para[5] = objGetPara.GetPara("@Blno", OBJ.Blno);
            Para[6] = objGetPara.GetPara("@FabricUsername", OBJ.FabricUsername);
            Para[7] = objGetPara.GetPara("@ETDDATE", OBJ.ETDDATE);
            Para[8] = objGetPara.GetPara("@RowMaterialCategoryname", OBJ.RowMaterialCategoryname);
            Para[9] = objGetPara.GetPara("@Shipmode", OBJ.Shipmode);
            Para[10] = objGetPara.GetPara("@shippingportId", OBJ.Shppingport);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void Insert_GoodsImportPlanning_Trims(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[12];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@invoiceqtyentrydate", OBJ.Invoiceqtyentrydate);
            Para[2] = objGetPara.GetPara("@invoiceno", OBJ.Invoiceno);
            Para[3] = objGetPara.GetPara("@invoiceqty", OBJ.Invoiceqty);
            Para[4] = objGetPara.GetPara("@lpoitemid", OBJ.Lpoitemid);
            Para[5] = objGetPara.GetPara("@Blno", OBJ.Blno);
            Para[6] = objGetPara.GetPara("@FabricUsername", OBJ.FabricUsername);
            Para[7] = objGetPara.GetPara("@ETDDATE", OBJ.ETDDATE);
            Para[8] = objGetPara.GetPara("@RowMaterialCategoryname", OBJ.RowMaterialCategoryname);
            Para[9] = objGetPara.GetPara("@Shipmode", OBJ.Shipmode);
            Para[9] = objGetPara.GetPara("@TRIMSSUBCATEGORYID", OBJ.TRIMSSUBCATEGORYID);
            Para[10] = objGetPara.GetPara("@LPONO", OBJ.LPONO);
            Para[11] = objGetPara.GetPara("@shippingportId", OBJ.Shppingport);


            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public void Insert_GoodsImportPlanningJobCreaton(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[12];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@AgentID", OBJ.AgentID);
            Para[2] = objGetPara.GetPara("@ContainerType", OBJ.ContainerType);
            Para[3] = objGetPara.GetPara("@ContainerVolumn", OBJ.ContainerVolumn);
            Para[4] = objGetPara.GetPara("@ContainerNo", OBJ.ContainerNo);
            Para[5] = objGetPara.GetPara("@Noofpackages", OBJ.Noofpackages);
            Para[6] = objGetPara.GetPara("@ETA", OBJ.ETA);
            Para[7] = objGetPara.GetPara("@IsGoodsArrived", OBJ.IsGoodsArrived);
            Para[8] = objGetPara.GetPara("@TransportReceivedbywhome", OBJ.TransportReceivedbywhome);
            Para[9] = objGetPara.GetPara("@TransportReceivedDestination", OBJ.TransportReceivedDestination);
            Para[8] = objGetPara.GetPara("@GoodsClearDate", OBJ.GoodsClearDate);
            Para[9] = objGetPara.GetPara("@DoReceivedDate", OBJ.DoReceivedDate);
            Para[10] = objGetPara.GetPara("@CHARGES1", OBJ.Charges);
            Para[11] = objGetPara.GetPara("@shipmode", OBJ.Shipmode);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void InsertAccountCDR_CREADIT(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[11];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", OBJ.Jobid);
            Para[2] = objGetPara.GetPara("@EntryDate", OBJ.EntryDate);
            Para[3] = objGetPara.GetPara("@billofentrydate", OBJ.Billofentrydate);
            Para[4] = objGetPara.GetPara("@billofentrycategoryid", OBJ.Billofentrycategoryid);
            Para[5] = objGetPara.GetPara("@Charges", OBJ.Charges);
            Para[6] = objGetPara.GetPara("@CreaditAmt", OBJ.CreaditAmt);
            Para[7] = objGetPara.GetPara("@BalanceAmt", OBJ.BalanceAmt);
            Para[8] = objGetPara.GetPara("@regid", OBJ.Regid);
            Para[9] = objGetPara.GetPara("@Tallyno", OBJ.Tallyno);
            Para[10] = objGetPara.GetPara("@chequeno", OBJ.Chequeno);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void InsertAccountCDR(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[9];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", OBJ.Jobid);
            Para[2] = objGetPara.GetPara("@EntryDate", OBJ.EntryDate);
            Para[3] = objGetPara.GetPara("@billofentrydate", OBJ.Billofentrydate);
            Para[4] = objGetPara.GetPara("@billofentrycategoryid", OBJ.Billofentrycategoryid);
            Para[5] = objGetPara.GetPara("@Charges", OBJ.Charges);
            Para[6] = objGetPara.GetPara("@CreaditAmt", OBJ.CreaditAmt);
            Para[7] = objGetPara.GetPara("@BalanceAmt", OBJ.BalanceAmt);
            Para[8] = objGetPara.GetPara("@regid", OBJ.Regid);
            
            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdateJOBIDbyETADATE(string _mode, string _LPONO,DateTime _ETADATE)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[3];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@LPONO1", _LPONO);
            Para[2] = objGetPara.GetPara("@ETADATE", _ETADATE);

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdateJOBIDbyzero(string _mode,Int32 _jobid,Int32 _lpoitemid)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[3];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", _jobid);
            Para[2] = objGetPara.GetPara("@lpoitemid", _lpoitemid);
         
            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void InsertDubaiCustomeProcess_REFUND(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[11];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", OBJ.Jobid);
            Para[2] = objGetPara.GetPara("@entrydatetime", OBJ.Entrydatetime);
            Para[3] = objGetPara.GetPara("@creaditamt", OBJ.CreaditAmt);
            Para[4] = objGetPara.GetPara("@DepositeAmt", OBJ.DepositeAmt);
            Para[5] = objGetPara.GetPara("@balanceamt", OBJ.BalanceAmt);
            Para[6] = objGetPara.GetPara("@IssubmissionRefund", OBJ.IssubmissionRefund);
            Para[7] = objGetPara.GetPara("@regid", OBJ.Regid);
            Para[8] = objGetPara.GetPara("@claimnumber", OBJ.ClaimNumber);
            Para[9] = objGetPara.GetPara("@RefundAmt", OBJ.RefundAmt);
            Para[10] = objGetPara.GetPara("@Submissiondate", OBJ.Submissiondate);
            

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void InsertDubaiCustomeProcess_CREADIT(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[5];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@entrydatetime", OBJ.Entrydatetime);
            Para[2] = objGetPara.GetPara("@creaditamt", OBJ.CreaditAmt);
            Para[3] = objGetPara.GetPara("@balanceamt", OBJ.BalanceAmt);
            Para[4] = objGetPara.GetPara("@regid", OBJ.Regid);
            

            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void InsertDubaiCustomeProcess(string _mode, BO_ADD_IMPORTCLEAR OBJ)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[9];
            DAL dal = new DAL();
            Para[0] = objGetPara.GetPara("@mode", _mode);
            Para[1] = objGetPara.GetPara("@jobid", OBJ.Jobid);
            Para[2] = objGetPara.GetPara("@billofentrydate", OBJ.Billofentrydate);
            Para[3] = objGetPara.GetPara("@entrydatetime", OBJ.Entrydatetime);
            Para[4] = objGetPara.GetPara("@creaditamt", OBJ.CreaditAmt);
            Para[5] = objGetPara.GetPara("@DepositeAmt", OBJ.DepositeAmt);
            Para[6] = objGetPara.GetPara("@balanceamt", OBJ.BalanceAmt);
            Para[7] = objGetPara.GetPara("@IssubmissionRefund", OBJ.IssubmissionRefund);
            Para[8] = objGetPara.GetPara("@regid", OBJ.Regid);


            try
            {
                dal.IUD("Import_Clearance", Para);
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
    }
}
