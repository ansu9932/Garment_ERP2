using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using garment_erp2.App_Code.BO;

namespace garment_erp2.App_Code.BAL
{
    public class BAL_ADD_PAYMENTPROCESS
    {
        BAL_GetPara ObjGetPara = new BAL_GetPara();
        public BAL_ADD_PAYMENTPROCESS()
        {

        }
        public void InsertPaymentProcedure_Trims(string _mode, BO_ADD_PAYMENTPROCESS OBJPAYMENT)
        {
            SqlParameter[] Para = new SqlParameter[10];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@datetime", OBJPAYMENT.Datetime);
                Para[2] = ObjGetPara.GetPara("@rowmaterialtype", OBJPAYMENT.PaymentID);
                Para[3] = ObjGetPara.GetPara("@lpono", OBJPAYMENT.Paymentmode);
                Para[4] = ObjGetPara.GetPara("@paidamt", OBJPAYMENT.Buyercode);
                Para[5] = ObjGetPara.GetPara("@buyercode", OBJPAYMENT.Rowmaterialtype);
                Para[6] = ObjGetPara.GetPara("@regid", OBJPAYMENT.Lpono);
                Para[7] = ObjGetPara.GetPara("@trimssubcategoryid", OBJPAYMENT.RequestedToPayAmt);
                Para[8] = ObjGetPara.GetPara("@itemid", OBJPAYMENT.Requestbyusername);
                Para[9] = ObjGetPara.GetPara("@fcyid", true);
                
                dal.IUD("IU_AccountPaymentProcess", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void InsertPaymentRequest_Advance(string _mode, BO_ADD_PAYMENTPROCESS OBJPAYMENT)
        {
            SqlParameter[] Para = new SqlParameter[13];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@datetime", OBJPAYMENT.Datetime);
                Para[2] = ObjGetPara.GetPara("@paymentid", OBJPAYMENT.PaymentID);
                Para[3] = ObjGetPara.GetPara("@paymentmode", OBJPAYMENT.Paymentmode);
                Para[4] = ObjGetPara.GetPara("@buyercode", OBJPAYMENT.Buyercode);
                Para[5] = ObjGetPara.GetPara("@rowmaterialtype", OBJPAYMENT.Rowmaterialtype);
                Para[6] = ObjGetPara.GetPara("@lpono", OBJPAYMENT.Lpono);
                Para[7] = ObjGetPara.GetPara("@RequestedToPayAmt", OBJPAYMENT.RequestedToPayAmt);                
                Para[8] = ObjGetPara.GetPara("@requestbyusername", OBJPAYMENT.Requestbyusername);
                Para[9] = ObjGetPara.GetPara("@isactive", true);
                Para[10] = ObjGetPara.GetPara("@TotalDueAmt", OBJPAYMENT.TotalDueAmt);
                Para[11] = ObjGetPara.GetPara("@TotalAmt", OBJPAYMENT.TotalAmt);
                Para[12] = ObjGetPara.GetPara("@percentage", OBJPAYMENT.Percentage);

                dal.IUD("IU_AccountPaymentProcess", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public DataTable GetLpoDetailsIsPAYMENTREQUESTED(string _mode, Int32 _Lpono)
        {
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@lpono", _Lpono);

                DataTable dt = new DataTable();
                dt = dal.GetTable("IU_AccountPaymentProcess", Para, true);
                return dt;

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public DataTable CheckEnquiryClosedOrNotbyLpono(string _mode, string _Lpono)
        {
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@lpono1", _Lpono);

                DataTable dt = new DataTable();
                dt = dal.GetTable("BINDDDL2", Para, true);
                return dt;

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdatePayment_Advance(string _mode, Int32 _Lpono, Int32 _PAYMENTiD)
        {
            SqlParameter[] Para = new SqlParameter[3];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@lpono", _Lpono);
                Para[2] = ObjGetPara.GetPara("@paymentid", _PAYMENTiD);

                dal.IUD("IU_AccountPaymentProcess", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdateAdvancePaymentRequestbyLpoNO1(string _mode, Int32 _Lpono,string _Paymenttype1,string _Paymenttype2,Int32 _Days,Int32 _PaymentVal1,Int32 _PaymentVal2,DateTime _PaymentRequestDateTime)
        {
            SqlParameter[] Para = new SqlParameter[8];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@lpono", _Lpono);
                Para[2] = ObjGetPara.GetPara("@PaymentType1", _Paymenttype1);
                Para[3] = ObjGetPara.GetPara("@PaymentType2", _Paymenttype2);
                Para[4] = ObjGetPara.GetPara("@PaymentValue1", _PaymentVal1);
                Para[5] = ObjGetPara.GetPara("@PaymentValue2", _PaymentVal2);
                Para[6] = ObjGetPara.GetPara("@days", _Days);
                Para[7] = ObjGetPara.GetPara("@PaymentRequestDateTime", _PaymentRequestDateTime);

                dal.IUD("IU_AccountPaymentProcess", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public void UpdateAdvancePaymentRequestbyLpoNO(string _mode, Int32 _Lpono)
        {
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@lpono", _Lpono);

                dal.IUD("IU_AccountPaymentProcess", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public DataTable GetPaymentDetailsListbySupplier(string _mode,string _suppliername)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[2];
            DAL dal = new DAL();
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            Para[1] = ObjGetPara.GetPara("@suppliername", _suppliername);
            dt = dal.GetTable("IU_AccountPaymentProcess", Para, true);
            return dt;
        }
        public DataTable GetPaymentDetails_Trimsbylpono(string _mode)
        {
            DataTable dt = new DataTable();
            SqlParameter[] Para = new SqlParameter[1];
            DAL dal = new DAL();
            Para[0] = ObjGetPara.GetPara("@mode", _mode);
            dt = dal.GetTable("IU_AccountPaymentProcess", Para, true);
            return dt;
        }

        public void Insert_RemmitancePayment(string _mode, BO_ADD_PAYMENTPROCESS OBJPAYMENT)
        {
            SqlParameter[] Para = new SqlParameter[12];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@Datetime", OBJPAYMENT.Datetime);
                Para[2] = ObjGetPara.GetPara("@BankCharges", OBJPAYMENT.BankCharges);
                Para[3] = ObjGetPara.GetPara("@DebiteNoteCharges", OBJPAYMENT.DebiteNoteCharges);
                Para[4] = ObjGetPara.GetPara("@OtherCharges", OBJPAYMENT.OtherCharges);
                Para[5] = ObjGetPara.GetPara("@MDAPcsCharges", OBJPAYMENT.MDAPcsCharges);
                Para[6] = ObjGetPara.GetPara("@MDACRTNCharges", OBJPAYMENT.MDACRTNCharges);
                Para[7] = ObjGetPara.GetPara("@regid", OBJPAYMENT.Regid);
                Para[8] = ObjGetPara.GetPara("@lastupdateddatetime", OBJPAYMENT.Lastupdateddatetime);
                Para[9] = ObjGetPara.GetPara("@TotalAmount", OBJPAYMENT.TotalAmount);
                Para[10] = ObjGetPara.GetPara("@BuyerReferenceNo", OBJPAYMENT.BuyerReferenceNo);
                Para[11] = ObjGetPara.GetPara("@SupplierNumber", OBJPAYMENT.SupplierNumber);

                dal.IUD("IU_UK_SERVICEPROVIDER1", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public void InsertPaymentProcess(string _mode, BO_ADD_PAYMENTPROCESS OBJPAYMENT)
        {
            SqlParameter[] Para = new SqlParameter[13];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@datetime", OBJPAYMENT.Datetime);
                Para[2] = ObjGetPara.GetPara("@tallyno", OBJPAYMENT.Tallyno);
                Para[3] = ObjGetPara.GetPara("@chequeno", OBJPAYMENT.Chequeno);
                Para[4] = ObjGetPara.GetPara("@chequedate", OBJPAYMENT.Chequedate);
                Para[5] = ObjGetPara.GetPara("@totalpaidamt", OBJPAYMENT.Totalpaidamt);
                Para[6] = ObjGetPara.GetPara("@remark", OBJPAYMENT.Remark);
                Para[7] = ObjGetPara.GetPara("@bankid", OBJPAYMENT.Bankid);
                Para[8] = ObjGetPara.GetPara("@currencyname", OBJPAYMENT.Currencyname);
                Para[9] = ObjGetPara.GetPara("@ACTUALPAIDAMT", OBJPAYMENT.Actualpaidamt);
                Para[10] = ObjGetPara.GetPara("@REGID", OBJPAYMENT.Regid);
                Para[11] = ObjGetPara.GetPara("@conversion", OBJPAYMENT.Conversion);
                Para[12] = ObjGetPara.GetPara("@AmountInWord", OBJPAYMENT.Amtinword);


                dal.IUD("IU_AccountPaymentProcess", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public void Insert_AccountRemmitancePaymentList(string _mode, BO_ADD_PAYMENTPROCESS OBJPAYMENT)
        {
            SqlParameter[] Para = new SqlParameter[7];
            DAL dal = new DAL();
            try
            {


                Para[0] = ObjGetPara.GetPara("@mode", _mode);
                Para[1] = ObjGetPara.GetPara("@RemmiteID", OBJPAYMENT.RemmiteID);
                Para[2] = ObjGetPara.GetPara("@tminvoiceno", OBJPAYMENT.Tminvoiceno);
                Para[3] = ObjGetPara.GetPara("@status", OBJPAYMENT.Status);
                Para[4] = ObjGetPara.GetPara("@datetime", OBJPAYMENT.Datetime);
                Para[5] = ObjGetPara.GetPara("@regid", OBJPAYMENT.Regid);
                Para[6] = ObjGetPara.GetPara("@PaymentMethod", OBJPAYMENT.PaymentMethod);

                dal.IUD("IU_UK_SERVICEPROVIDER1", Para);

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        public DataTable GETLISTREMMITANCE(string _mode)
        {
            SqlParameter[] Para = new SqlParameter[1];
            DAL dal = new DAL();
            try
            {

                DataTable dt = new DataTable();
                Para[0] = ObjGetPara.GetPara("@mode", _mode);

                dt = dal.GetTable("IU_UK_SERVICEPROVIDER1", Para, true);
                return dt;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
    }
}
