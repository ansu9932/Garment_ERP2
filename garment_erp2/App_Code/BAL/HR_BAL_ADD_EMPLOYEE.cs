using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class HR_BAL_ADD_EMPLOYEE
{
    BAL_GetPara ObjPara = new BAL_GetPara();
    public HR_BAL_ADD_EMPLOYEE()
    {
        //* Constructor Create..
    }


    public DataTable NewArrivalApplicant_Print1(string _mode, string _paymentmode)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@paymentmode", _paymentmode);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable NewArrivalApplicant_Print(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        

        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetTicketDetailsbyInvoiceNo(string _mode, string _Invoiceno)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@invoiceno", _Invoiceno);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable BindDropBoxTicketInvoiceList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        

        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UPdateInvoiceNobytckid(string _mode, Int32 _ticketID, string _invoiceno,string _TellyDebiteNo,string _TellyDate,string _TallyUpdatebywhome)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@invoiceno", _invoiceno);
        Para[2] = ObjPara.GetPara("@tckid", _ticketID);
        Para[3] = ObjPara.GetPara("@TellyDebiteNo", _TellyDebiteNo);
        Para[4] = ObjPara.GetPara("@TellyDate", _TellyDate);
        Para[5] = ObjPara.GetPara("@TallyUpdatebywhome", _TallyUpdatebywhome);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }



    public void UpdatePaymentRequestedbyAGENTNAME(string _mode, string _invoiceno, string _Agentname)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@invoiceno", _invoiceno);
        Para[2] = ObjPara.GetPara("@AGENTNAME", _Agentname);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void UpdateApplicantTicketCancelledByID(string _mode, Int32 _ticketID, decimal _RefundedAmt,string _RefundedReferenceno,decimal _TicketCancellationchg,DateTime _TicketCancellationChgDate)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@RefundedAmount", _RefundedAmt);
        Para[2] = ObjPara.GetPara("@RefundedReferenceno", _RefundedReferenceno);
        Para[3] = ObjPara.GetPara("@TicketCancellationChg", _TicketCancellationchg);
        Para[4] = ObjPara.GetPara("@TicketCancellationChgDate", _TicketCancellationChgDate);
        Para[5] = ObjPara.GetPara("@tckid", _ticketID);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }



    public void UpdateTicketAmountByID(string _mode, Int32 _ticketID, decimal _amt)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@TICKETAMOUNT", _amt);
        Para[2] = ObjPara.GetPara("@tckid", _ticketID);
        

        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void UpdateTransferToPettyCashbyStampingChargeID(string _mode, string _TransferByWhome, Int32 _RequestID, Int32 _stampingchargeid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@TransferByWhome", _TransferByWhome);
        Para[2] = ObjPara.GetPara("@RequestID", _RequestID);
        Para[3] = ObjPara.GetPara("@stampingchargeid", _stampingchargeid);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateNewIDconfired(string _mode, Int32 _empid, Int32 _newid,string _username)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _newid);
        Para[2] = ObjPara.GetPara("@empid1", _empid);
        Para[3] = ObjPara.GetPara("@confirmby", _username);

        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateEmployeeTransferbyEmpid(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpID1", _empid);
        
        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateNewEmployeeID(string _mode, Int32 _empid, Int32 _newid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpID1", _newid);
        Para[2] = ObjPara.GetPara("@empid", _empid);

        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);
            
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public Int32  Insert_NewEmployeeID(string _mode, Int32 _empid, Int32 _transfertofcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        Int32 _newid = 0;

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid1", _empid);
        Para[2] = ObjPara.GetPara("@transfertofcyid", _transfertofcyid);

        try
        {
            dt = dal.SelectByPara("IU_ATTENDANCECALCULATION1", Para);
            if(dt.Rows.Count > 0)
            {
                _newid = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            return _newid;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_EmployeeTransfer(string _mode, Int32 _empid, Int32 _transfertofcyid, Int32 _transferrequestfcyid, string _requestbywhome
        , Int32 _newempid, DateTime _generateddate, DateTime _entrydatetime, string _employeetransfer, string _employeestatus, string _confirmby, bool _istransfer)
    {
        SqlParameter[] Para = new SqlParameter[12];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@transfertofcyid", _transfertofcyid);
        Para[3] = ObjPara.GetPara("@transferrequestfcyid", _transferrequestfcyid);
        Para[4] = ObjPara.GetPara("@requestbywhome", _requestbywhome);
        Para[5] = ObjPara.GetPara("@newempid", _newempid);
        Para[6] = ObjPara.GetPara("@generateddate", _generateddate);
        Para[7] = ObjPara.GetPara("@entrydatetime", _entrydatetime);
        Para[8] = ObjPara.GetPara("@employeetranfer", _employeetransfer);
        Para[9] = ObjPara.GetPara("@employeestatus", _employeestatus);
        Para[10] = ObjPara.GetPara("@confirmby", _confirmby);
        Para[11] = ObjPara.GetPara("@Istransfer", _istransfer);


        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void insert_request_FOODALLOWANCE(string _mode, Int32 _REGID, string _DETAILS, decimal _requestamt, Int32 _fcyd, string _authorizzedcode)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AuthorizedCode", _authorizzedcode);
        Para[2] = ObjPara.GetPara("@REGID", _REGID);
        Para[3] = ObjPara.GetPara("@details", _DETAILS);
        Para[4] = ObjPara.GetPara("@requestamt", _requestamt);
        Para[5] = ObjPara.GetPara("@fcyid", _fcyd);


        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public Int32 insert_request_AUTOTRANSFER(string _mode, Int32 _REGID, string _username, Int32 _petteycashcategroyid, string _empidID, string _DETAILS, decimal _requestamt,
      Int32 _petteycashsubcategroyid, Int32 _fcyd, string _authorizzedcode, string TYPE, Int32 _Stampingchagid)
    {
        SqlParameter[] Para = new SqlParameter[12];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@REGID", _REGID);
        Para[2] = ObjPara.GetPara("@username", _username);
        Para[3] = ObjPara.GetPara("@petteycashcategroyid", _petteycashcategroyid);
        Para[4] = ObjPara.GetPara("@details", _DETAILS);
        Para[5] = ObjPara.GetPara("@requestamt", _requestamt);
        Para[6] = ObjPara.GetPara("@petteycashsubcategroyid", _petteycashsubcategroyid);
        Para[7] = ObjPara.GetPara("@fcyid", _fcyd);
        Para[8] = ObjPara.GetPara("@AuthorizedCode", _authorizzedcode);
        Para[9] = ObjPara.GetPara("@TYPE", TYPE);
        Para[10] = ObjPara.GetPara("@stampingchargeid", _Stampingchagid);
        Para[11] = ObjPara.GetPara("@id", _empidID);



        try
        {
            dt = dal.SelectByPara("IU_ATTENDANCECALCULATION1", Para);
            Int32 _RequestId = 0;
            _RequestId = Convert.ToInt32(dt.Rows[0][0].ToString());
            return _RequestId;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateFoodAllowanceClosed(string _mode, Int32 _month, string _year, string _authorizzedcode)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@month", _month);
        Para[2] = ObjPara.GetPara("@year", _year);
        Para[3] = ObjPara.GetPara("@AuthorizedCode", _authorizzedcode);


        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_FoodAllowanceslip(string _mode, Int32 _fCYID, Int32 _empid, Int32 _REGID, decimal _PaidAmt, string _Paidtype, Int32 _month, string _year, string _remark)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@entrydatetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@empid", _empid);
        Para[3] = ObjPara.GetPara("@paidamount", _PaidAmt);
        Para[4] = ObjPara.GetPara("@regid", _REGID);
        Para[5] = ObjPara.GetPara("@paidby", _Paidtype);
        Para[6] = ObjPara.GetPara("@month", _month);
        Para[7] = ObjPara.GetPara("@year", _year);
        Para[8] = ObjPara.GetPara("@remark", _remark);
        Para[9] = ObjPara.GetPara("@fcyid", _fCYID);


        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Print_BookedTicketPaymentVCbypid(string _mode, Int32 _PID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@PID", _PID);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable employeeticketdetails_Agentwise(string _mode, string _Agentname,string _from,string _to)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@agentname", _Agentname);
        Para[2] = ObjPara.GetPara("@from", _from);
        Para[3] = ObjPara.GetPara("@to", _to);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }



    public DataTable Print_TicketReport_INVOICENO(string _mode, string _INVOICENO)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@invoiceno", _INVOICENO);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable SearchDatewiseTicketBookingProcess(string _mode, string _from , string _to)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _from);
        Para[2] = ObjPara.GetPara("@to", _to);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable CheckFoodAllowanceCreateOrNot(string _mode, Int32 _month, string _Year)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@month", _month);
        Para[2] = ObjPara.GetPara("@year", _Year);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetSummaryOfFoodAllowance(string _mode, Int32 _month, string _Year)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@month", _month);
        Para[2] = ObjPara.GetPara("@year", _Year);


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeSalaryPrintbyMonthYear(string _mode, string _MONTHYEAR)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@MONTHYEAR", _MONTHYEAR);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetAllEmployeeList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetSalarySheetbyMonthAndYear(string _mode, Int32 _empid, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);


        try
        {
            dt = dal.GetTable("IU_EmployeeSalary", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetProfessionalTaxSlabListbyamt(string _mode, decimal _SalaryRangefrom)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@SalaryRangefrom", _SalaryRangefrom);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeeSalaryPrintbyID(string _mode, Int32 _Empid, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empID", _Empid);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeePayrollPrintbyID(string _mode, Int32 _Empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empID", _Empid);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetTTLHoursByEmployeeID(string _mode, Int32 _Empid, Int32 _fcyid, Int32 _month, Int32 _year)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empID", _Empid);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);
        Para[3] = ObjPara.GetPara("@month", _month);
        Para[4] = ObjPara.GetPara("@year", _year);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetAdvanceAmountbyEmpID(string _mode, Int32 _Empid, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empID", _Empid);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeVisaRenewalListPrint(string _mode, Int32 _VacationID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _VacationID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable CheckSalaryProfileRateListbyempid(string _mode, Int32 _Empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empID", _Empid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetSalaryProfileRateList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetAdvanceLoanListBYEMPID(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable checksalarymonthwiseexistornot(string _mode, Int32 _empid, string _monthyear)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@monthyear", _monthyear);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }



    public void Insert_PaymentLeaveSalaryAndGraduity(string _mode, Int32 _fCYID, Int32 _empid, Int32 _REGID, string _tellyno, DateTime _tellyfrom, DateTime _tellyto, decimal _PaidAmt, string _Paidtype, Int32 _pid, string _PaymentStatus, string _Paymenttype, Int32 _Days)
    {
        SqlParameter[] Para = new SqlParameter[14];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@empid", _empid);
        Para[3] = ObjPara.GetPara("@tellydatefrom", _tellyfrom);
        Para[4] = ObjPara.GetPara("@tellydateto", _tellyto);
        Para[5] = ObjPara.GetPara("@paidamt", _PaidAmt);
        Para[6] = ObjPara.GetPara("@paidtype", _Paidtype);
        Para[7] = ObjPara.GetPara("@regid", _REGID);
        Para[8] = ObjPara.GetPara("@pid", _pid);
        Para[9] = ObjPara.GetPara("@paymentstatus", _PaymentStatus);
        Para[10] = ObjPara.GetPara("@paymenttype", _Paymenttype);
        Para[11] = ObjPara.GetPara("@fcyid", _fCYID);
        Para[12] = ObjPara.GetPara("@TELLYNO", _tellyno);
        Para[13] = ObjPara.GetPara("@days", _Days);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateLastWorkingDays(string _mode, Int32 _empid, DateTime _LASTWORKINGDATE)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@doj", _LASTWORKINGDATE);


        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateBasicDetails(string _mode, Int32 _empid, DateTime _doj, DateTime _doa)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@doj", _doj);
        Para[3] = ObjPara.GetPara("@doa", _doa);


        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_EmployeeProfessonalTax(string _mode, Int32 _fCYID, Int32 _REGID, decimal _SalaryRangeFrom, decimal _SalaryRangeTo, decimal _TaxRate)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EntryDatetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@SalaryRangeFrom", _SalaryRangeFrom);
        Para[3] = ObjPara.GetPara("@SalaryRangeTo", _SalaryRangeTo);

        Para[4] = ObjPara.GetPara("@regid", _REGID);
        Para[5] = ObjPara.GetPara("@TaxRatee", _TaxRate);
        Para[6] = ObjPara.GetPara("@fcyid", _fCYID);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void InsertEmployeeSalarySheet(string _mode, Int32 _fCYID, Int32 _REGID, DateTime _EntryDatetime, string _MonthYear, Int32 _empid, decimal _BasicSalary, decimal _TotalHours, decimal _Rate, decimal _PeaceRateAmt, decimal _IncentiveAmt, decimal _ProfessionalTax, decimal _OverTimeHours, decimal _OverTimeRate, decimal _AdvanceAmount, decimal _PFAmount, decimal _TDSAmount, decimal _GrossAmount, decimal _OvertimeAmount, decimal _NetAmount, decimal _RoundOff, string _AmountInWord)
    {
        SqlParameter[] Para = new SqlParameter[23];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EntryDatetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@MonthYear", _MonthYear);
        Para[3] = ObjPara.GetPara("@empid", _empid);
        Para[4] = ObjPara.GetPara("@BasicSalary", _BasicSalary);
        Para[5] = ObjPara.GetPara("@TotalHours", _TotalHours);
        Para[6] = ObjPara.GetPara("@Rate", _Rate);
        Para[7] = ObjPara.GetPara("@PeaceRateAmt", _PeaceRateAmt);
        Para[8] = ObjPara.GetPara("@IncentiveAmt", _IncentiveAmt);
        Para[9] = ObjPara.GetPara("@ProfessionalTax", _ProfessionalTax);
        Para[10] = ObjPara.GetPara("@OverTimeHours", _OverTimeHours);
        Para[11] = ObjPara.GetPara("@OverTimeRate", _OverTimeRate);
        Para[12] = ObjPara.GetPara("@AdvanceAmount", _AdvanceAmount);
        Para[13] = ObjPara.GetPara("@PFAmount", _PFAmount);
        Para[14] = ObjPara.GetPara("@TDSAmount", _TDSAmount);
        Para[15] = ObjPara.GetPara("@GrossAmount", _GrossAmount);
        Para[16] = ObjPara.GetPara("@OvertimeAmount", _OvertimeAmount);
        Para[17] = ObjPara.GetPara("@NetAmount", _NetAmount);
        Para[18] = ObjPara.GetPara("@RoundOff", _RoundOff);
        Para[19] = ObjPara.GetPara("@AmountInWord", _AmountInWord);
        Para[20] = ObjPara.GetPara("@regd", _REGID);
        Para[21] = ObjPara.GetPara("@LastUpdateDatetime", DateTime.Now);
        Para[22] = ObjPara.GetPara("@fcyid", _fCYID);

        try
        {
            dal.IUD("IU_EmployeeSalary", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_PayrollMaster(string _mode, Int32 _fCYID, Int32 _REGID, DateTime _EntryDatetime, string _MonthYear, Int32 _empid, decimal _BasicSalary,
        Int32 _month, string _year, decimal _SalaryAllowance, Int32 _WorkingDays, decimal _SalaryEarnd, decimal _AllowanceEarnd, decimal _OverTimeHours
        , decimal _NoPayHours, decimal _TotalOvertimeHours, decimal _OverTimeAmount, decimal _TotalSalary, decimal _FoodAllowance, decimal _MultiTalentAllowance
        , decimal _AttendanceAllowance, decimal _GrossAmount, decimal _InsuranceAmount, decimal _AdvanceAmount, decimal _AbstainAbovdaysDeduction, decimal _NetPayableAmount
        , decimal _RoundOff, string _AmountInword, string _CurrencyName, string _Status)
    {
        SqlParameter[] Para = new SqlParameter[29];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@month", _month);
        Para[2] = ObjPara.GetPara("@year", _year);
        Para[3] = ObjPara.GetPara("@monthyear", _MonthYear);
        Para[4] = ObjPara.GetPara("@EntryDatetime", _EntryDatetime);
        Para[5] = ObjPara.GetPara("@empid", _empid);
        Para[6] = ObjPara.GetPara("@BasicSalary", _BasicSalary);
        Para[7] = ObjPara.GetPara("@SalaryAllowance", _SalaryAllowance);
        Para[8] = ObjPara.GetPara("@WorkingDays1", _WorkingDays);
        Para[9] = ObjPara.GetPara("@SalaryEarnd", _SalaryEarnd);
        Para[10] = ObjPara.GetPara("@AllowanceEarnd", _AllowanceEarnd);
        Para[11] = ObjPara.GetPara("@OverTimeHours", _OverTimeHours);
        Para[12] = ObjPara.GetPara("@NoPayHours", _NoPayHours);
        Para[13] = ObjPara.GetPara("@TotalOvertimeHours", _TotalOvertimeHours);
        Para[14] = ObjPara.GetPara("@TotalSalary", _TotalSalary);
        Para[15] = ObjPara.GetPara("@FoodAllowance", _FoodAllowance);
        Para[16] = ObjPara.GetPara("@MultiTalentAllowance", _MultiTalentAllowance);
        Para[17] = ObjPara.GetPara("@AttendanceAllowance", _AttendanceAllowance);
        Para[18] = ObjPara.GetPara("@GrossAmount", _GrossAmount);
        Para[19] = ObjPara.GetPara("@InsuranceAmount", _InsuranceAmount);
        Para[20] = ObjPara.GetPara("@AdvanceAmount", _AdvanceAmount);
        Para[21] = ObjPara.GetPara("@AbstainAbovdaysDeduction", _AbstainAbovdaysDeduction);
        Para[22] = ObjPara.GetPara("@NetPayableAmount", _NetPayableAmount);

        Para[23] = ObjPara.GetPara("@RoundOff", _RoundOff);
        Para[24] = ObjPara.GetPara("@AmountInword", _AmountInword);
        Para[25] = ObjPara.GetPara("@CurrencyName", _CurrencyName);
        Para[26] = ObjPara.GetPara("@regid", _REGID);
        Para[27] = ObjPara.GetPara("@Status", _Status);
        Para[28] = ObjPara.GetPara("@OverTimeAmount", _OverTimeAmount);

        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_EmployeeLoanAmount(string _mode, Int32 _empid, Int32 _fCYID, Int32 _REGID, decimal _AdvanceAmount, decimal _DebitAdvanceAmount, string _Loantype, string _MonthAndYear, string _AdvanceTakenDate)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@EntryDatetime", DateTime.Now);
        Para[3] = ObjPara.GetPara("@AdvanceAmount", _AdvanceAmount);
        Para[4] = ObjPara.GetPara("@DebitAdvanceAmount", _DebitAdvanceAmount);


        Para[5] = ObjPara.GetPara("@regid", _REGID);
        Para[6] = ObjPara.GetPara("@LoanType", _Loantype);
        Para[7] = ObjPara.GetPara("@MonthAndYear", _MonthAndYear);
        Para[8] = ObjPara.GetPara("@fcyid", _fCYID);
        Para[9] = ObjPara.GetPara("@AdvanceTakenDate", _AdvanceTakenDate);




        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateEmployeeSalaryRatebyID(string _mode, Int32 _empid, decimal _BasicSalary, decimal _Rate, bool _IsSalaryFixed)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@BasicSalary", _BasicSalary);
        Para[3] = ObjPara.GetPara("@rate", _Rate);
        Para[4] = ObjPara.GetPara("@IsSalaryFix", _IsSalaryFixed);



        try
        {
            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_SalaryProfile_India1(string _mode, Int32 _empid, Int32 _fCYID, Int32 _REGID, decimal _BasicSalary, decimal _Rate, bool _IsSalaryFixed)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempid", _empid);
        Para[2] = ObjPara.GetPara("@BasicSalary", _BasicSalary);
        Para[3] = ObjPara.GetPara("@fcyid", _fCYID);
        Para[4] = ObjPara.GetPara("@rate", _Rate);


        Para[5] = ObjPara.GetPara("@entrydatetime", DateTime.Now);
        Para[6] = ObjPara.GetPara("@regid", _REGID);
        Para[7] = ObjPara.GetPara("@IsSalaryFix", _IsSalaryFixed);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_MigrationHistry(string _mode, Int32 _vacationid, string _previousetype, string _newtype, string _username)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _vacationid);
        Para[2] = ObjPara.GetPara("@previoustype", _previousetype);
        Para[3] = ObjPara.GetPara("@newtype", _newtype);
        Para[4] = ObjPara.GetPara("@username", _username);




        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void MigrationLeavetypeOnlyUnApproved(string _mode, Int32 _EMPID, string _comment, string _leavetype, Int32 _vacationid)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EMPID);
        Para[2] = ObjPara.GetPara("@comment", _comment);
        Para[3] = ObjPara.GetPara("@leavetype", _leavetype);
        Para[4] = ObjPara.GetPara("@vacationid", _vacationid);




        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetDisplinaryList_Report_EmpID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDisplinaryList_Report_FromTo(string _mode, string _from, string _to)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _from);
        Para[2] = ObjPara.GetPara("@to", _to);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetDisplinaryList_Report(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetAgencyFeeListbyAgencyID(string _mode, Int32 _AgencyID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AgencyID", _AgencyID);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Checkyearlyleaveexistornot(string _mode, Int32 _EMPID, string _year)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _EMPID);
        Para[2] = ObjPara.GetPara("@year", _year);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable CheckPointVacationHistryEntryOrNot(string _mode, Int32 _EMPID, string _from, string _to)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _EMPID);
        Para[2] = ObjPara.GetPara("@from", _from);
        Para[3] = ObjPara.GetPara("@to", _to);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable RequisionExistOrNotByEMPID(string _mode, Int32 _EMPID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _EMPID);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeeAccomodationListbyRid(string _mode, Int32 _Rid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@rid", _Rid);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetTowerBasedList(string _mode, string _Status)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@STATUS", _Status);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetReportbyFcyandstatus1(string _mode, string _FCYNAME, string _Status, string _Status1)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@factoryname", _FCYNAME);
        Para[2] = ObjPara.GetPara("@STATUS", _Status);
        Para[3] = ObjPara.GetPara("@STATUS1", _Status1);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetReportbyFcyandstatus_DESIGNATIONByID(string _mode, string _FCYNAME, Int32 _EMPID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@factoryname", _FCYNAME);
        Para[2] = ObjPara.GetPara("@EMPID1", _EMPID);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetPendingApprovalList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetReportbyFcyandstatus(string _mode, string _FCYNAME, string _Status)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@factoryname", _FCYNAME);
        Para[2] = ObjPara.GetPara("@STATUS", _Status);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_Emp(string _mode, Int32 _empid, Int32 _regid, DateTime _datetime, string _month, string _date)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _empid);
        Para[2] = ObjPara.GetPara("@regid", _regid);
        Para[3] = ObjPara.GetPara("@time", _datetime);
        Para[4] = ObjPara.GetPara("@date", _date);
        Para[5] = ObjPara.GetPara("@month", _month);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void VacationProofInsert(string _mode, Int32 _empid, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _empid);
        Para[2] = ObjPara.GetPara("@regid", _regid);




        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetVacationListProof(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SearchemployeeBascOnHHMM1(string _mode, DateTime _from, DateTime _To, string _date, string _date1, string _FCYNAME)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@salarydate", _date);
        Para[2] = ObjPara.GetPara("@from", _from);
        Para[3] = ObjPara.GetPara("@to", _To);
        Para[4] = ObjPara.GetPara("@factoryname", _FCYNAME);
        Para[5] = ObjPara.GetPara("@salarydate1", _date1);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SearchemployeeBascOnHHMM(string _mode, DateTime _from, DateTime _To, string _date, string _FCYNAME)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@salarydate", _date);
        Para[2] = ObjPara.GetPara("@from", _from);
        Para[3] = ObjPara.GetPara("@to", _To);
        Para[4] = ObjPara.GetPara("@factoryname", _FCYNAME);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void InsertLeaveSalaryHistry(string _mode, Int32 _empid, DateTime _EntryDate, decimal _BasicSalary, string _From, string _to, Int32 _Noofdays, decimal _Perdayvalue, decimal _ttlamt, string _tallyvouhcerno, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _empid);
        Para[2] = ObjPara.GetPara("@EntryDate", _EntryDate);
        Para[3] = ObjPara.GetPara("@basicsalary", _BasicSalary);

        Para[4] = ObjPara.GetPara("@leavesalaryfrom", _From);
        Para[5] = ObjPara.GetPara("@leavesalaryto", _to);
        Para[6] = ObjPara.GetPara("@noofdays", _Noofdays);

        Para[7] = ObjPara.GetPara("@perdayvalue", _Perdayvalue);
        Para[8] = ObjPara.GetPara("@Amount", _ttlamt);
        Para[9] = ObjPara.GetPara("@TallayVoucherNo", _tallyvouhcerno);
        Para[10] = ObjPara.GetPara("@regid", _regid);




        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateEmployeeFinalExit(string _mode, Int32 _Vacationid, string _medicaldate, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);
        Para[2] = ObjPara.GetPara("@medicaldate", _medicaldate);
        Para[3] = ObjPara.GetPara("@EMPID", _empid);




        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateOnhandPassportDateAndComment_Cancel(string _mode, Int32 _EMPID, Int32 _Vacationid, string _onhandpassporttoemployeedate)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);
        Para[2] = ObjPara.GetPara("@onhandpassporttoemployeedate", _onhandpassporttoemployeedate);
        Para[3] = ObjPara.GetPara("@EMPID", _EMPID);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdatePassportDetailsHandovertoEmployee1(string _mode, Int32 _EMPID, Int32 _Vacationid, string _comment, string _onhandpassporttoemployeedate, DateTime _lastworkingdays)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);
        Para[2] = ObjPara.GetPara("@COMMENT", _comment);
        Para[3] = ObjPara.GetPara("@EMPID", _EMPID);
        Para[4] = ObjPara.GetPara("@LastWorkingDays", _lastworkingdays);



        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdatePassportDetailsHandovertoEmployee(string _mode, Int32 _EMPID, Int32 _Vacationid, string _comment, string _onhandpassporttoemployeedate)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);
        Para[2] = ObjPara.GetPara("@COMMENT", _comment);
        Para[3] = ObjPara.GetPara("@EMPID", _EMPID);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateOnhandPassportDateAndComment(string _mode, Int32 _EMPID, Int32 _Vacationid, string _comment, string _onhandpassporttoemployeedate, Int32 _Pid)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);
        Para[2] = ObjPara.GetPara("@COMMENT", _comment);
        Para[3] = ObjPara.GetPara("@onhandpassporttoemployeedate", _onhandpassporttoemployeedate);
        Para[4] = ObjPara.GetPara("@EMPID", _EMPID);
        Para[5] = ObjPara.GetPara("@PASSPORTISSUEDID", _Pid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateVisaCancellationDocumentation(string _mode, Int32 _Vacationid, string _medicaldate, string _medicalreceiptno, string _documentsubmittoimmigration)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);

        Para[2] = ObjPara.GetPara("@medicaldate", _medicaldate);
        Para[3] = ObjPara.GetPara("@medicalreceptno", _medicalreceiptno);
        Para[4] = ObjPara.GetPara("@DocumentSubmitToImmigrationDate", _documentsubmittoimmigration);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateVisaRenewalDocumentation(string _mode, Int32 _Vacationid, string Ismedicaldon, string _Isemrateidcardtypingdon, string _medicaldate, string _medicalreceiptno, string _documentsubmittoimmigration)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);

        Para[2] = ObjPara.GetPara("@ismedicaldone", Ismedicaldon);
        Para[3] = ObjPara.GetPara("@isemirateidcardtypingdone", _Isemrateidcardtypingdon);
        Para[4] = ObjPara.GetPara("@medicaldate", _medicaldate);
        Para[5] = ObjPara.GetPara("@medicalreceptno", _medicalreceiptno);
        Para[6] = ObjPara.GetPara("@DocumentSubmitToImmigrationDate", _documentsubmittoimmigration);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateGetPassIDbyzeron(string _mode, Int32 _GetPassID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@getpassid", _GetPassID);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    //Insert_GetPassItemList


    public DataTable GetLeaveSalaryHistryByEmPID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable READYTOVISARENEWALPROCESS(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetPassID1(string _mode, Int32 _GETPASSID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _GETPASSID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetPassID(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_GetPassList(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", obj.Regid);
        Para[2] = ObjPara.GetPara("@isactive", obj.IsActive);
        Para[3] = ObjPara.GetPara("@issueddate", obj.GetPassIssueddate);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_GetPassItemList(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[9];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[2] = ObjPara.GetPara("@empid", obj.Empid);
        Para[3] = ObjPara.GetPara("@outdate", obj.Outdate);
        Para[4] = ObjPara.GetPara("@indate", obj.Indate);
        Para[5] = ObjPara.GetPara("@regid", obj.Regid);

        Para[6] = ObjPara.GetPara("@isactive", obj.IsActive);
        Para[7] = ObjPara.GetPara("@togo", obj.Togo);
        Para[8] = ObjPara.GetPara("@statement", obj.Statementgatepass);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UPDATEFINALPAID(string _mode, Int32 _SETTLEID, decimal _paidamt, string _tellyno, string _tellydatefrom, string _tellydateto)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@SETTLEID", _SETTLEID);
        Para[1] = ObjPara.GetPara("@paidamt", _paidamt);
        Para[2] = ObjPara.GetPara("@mode", _mode);
        Para[3] = ObjPara.GetPara("@tellyno", _tellyno);
        Para[4] = ObjPara.GetPara("@tellydatefrom", _tellydatefrom);
        Para[5] = ObjPara.GetPara("@tellydateto", _tellydateto);


        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetVacationFullDetailsbyEmpID1(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetTicketDetailsbyemployeeidprint(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);

        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataSet GetVacationFullDetailsbyEmpID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataSet dt = new DataSet();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);

        try
        {
            dt = dal.GetDataSet("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetLeaveSalaryPrintOnlybyEmpID_DataTable(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataSet GetLeaveSalaryPrintOnlybyEmpID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataSet dt = new DataSet();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);

        try
        {
            dt = dal.GetDataSet("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetFactorywiseTTLEmp(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void InsertPassportIssuedDetails(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[13];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[2] = ObjPara.GetPara("@empid", obj.Empid);
        Para[3] = ObjPara.GetPara("@id", obj.ID);
        Para[4] = ObjPara.GetPara("@type", obj.Type);
        Para[5] = ObjPara.GetPara("@status", obj.PassportStatus);

        Para[6] = ObjPara.GetPara("@passportreleaserequestdate", obj.Passportreleaserequestdate);
        Para[7] = ObjPara.GetPara("@passportreleasedate", obj.Passportreleasedate);
        Para[8] = ObjPara.GetPara("@passportsubmitcutoffdate", obj.Passportsubmitcutoffdate);
        Para[9] = ObjPara.GetPara("@regid", obj.Regid);
        Para[10] = ObjPara.GetPara("@remark", obj.PassportRemark);
        Para[11] = ObjPara.GetPara("@isgurrentypaper", obj.Gurrentypaperreceived);
        Para[12] = ObjPara.GetPara("@contactno", obj.FirstName);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_RejoinningafterVacation(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", obj.Empid);
        Para[2] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[3] = ObjPara.GetPara("@returndate", obj.ReturnApxDate);
        Para[4] = ObjPara.GetPara("@companyjoinningdate", obj.Dateofjoing);
        Para[5] = ObjPara.GetPara("@regid", obj.Regid);
        Para[6] = ObjPara.GetPara("@vacationid", obj.VacationID);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_Docuemntonvacation(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", obj.Empid);
        Para[2] = ObjPara.GetPara("@vacationid", obj.VacationID);
        Para[3] = ObjPara.GetPara("@empimage", obj.EmployeeImage);
        Para[4] = ObjPara.GetPara("@regid", obj.Regid);
        Para[5] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[6] = ObjPara.GetPara("@isactive", obj.IsActive);
        Para[7] = ObjPara.GetPara("@fcyid", obj.Fcyid);
        Para[8] = ObjPara.GetPara("@filename1", obj.Filename);
        Para[9] = ObjPara.GetPara("@extension", obj.Extention);
        Para[10] = ObjPara.GetPara("@tempempid", obj.TempEmpID);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_EmployeeImage1(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@applicantid", obj.Empid);
        Para[2] = ObjPara.GetPara("@empimage", obj.EmployeeImage);
        Para[3] = ObjPara.GetPara("@regid", obj.Regid);
        Para[4] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[5] = ObjPara.GetPara("@isactive", obj.IsActive);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_EmployeeImage(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", obj.Empid);
        Para[2] = ObjPara.GetPara("@empimage", obj.EmployeeImage);
        Para[3] = ObjPara.GetPara("@regid", obj.Regid);
        Para[4] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[5] = ObjPara.GetPara("@isactive", obj.IsActive);
        Para[6] = ObjPara.GetPara("@FCYID", obj.Fcyid);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateEmployeeVisaDetailsOnly(string _mode, HR_BO_ADD_EMPLOYEE obj)
    {
        SqlParameter[] Para = new SqlParameter[20];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@familyname", obj.Familyname);
        Para[2] = ObjPara.GetPara("@fullname", obj.Fullname);
        Para[3] = ObjPara.GetPara("@fathersname", obj.Fathersname);
        Para[4] = ObjPara.GetPara("@monthername", obj.Monthername);
        Para[5] = ObjPara.GetPara("@religion", obj.Religion);
        Para[6] = ObjPara.GetPara("@placeofbirth", obj.Placeofbirth);
        Para[7] = ObjPara.GetPara("@firstname", obj.FirstName);
        Para[8] = ObjPara.GetPara("@lastname", obj.LastName);
        Para[9] = ObjPara.GetPara("@middlename", obj.Middlename);
        Para[10] = ObjPara.GetPara("@martialstatus", obj.Martialstatus);
        Para[11] = ObjPara.GetPara("@countryofbirth", obj.Countryofbirth);
        Para[12] = ObjPara.GetPara("@passportplaceofissue", obj.Passportplaceofissue);
        Para[13] = ObjPara.GetPara("@passportdateofissue", obj.Passportdateofissue);

        Para[14] = ObjPara.GetPara("@mobile", obj.Mobile);
        Para[15] = ObjPara.GetPara("@emailid", obj.EMAILID);
        Para[16] = ObjPara.GetPara("@homecountrytel", obj.Homecountrytel);
        Para[17] = ObjPara.GetPara("@visasalary", obj.Visasalary);
        Para[18] = ObjPara.GetPara("@tempempid", obj.TempEmpID);
        Para[19] = ObjPara.GetPara("@visadocumentreceiveddate", obj.VisaDocumentRxdDate);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataSet GetEmployeeImage(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataSet dt = new DataSet();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);


        try
        {
            dt = dal.GetDataSet("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SearchEmployeeDetailsbyhoursandminut(string _mode, string _From, Int32 _hourfrom, Int32 _hoursto, Int32 _minutfrom, Int32 _minutto)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@salarydate", _From);
        Para[2] = ObjPara.GetPara("@hoursfrom", _hourfrom);
        Para[3] = ObjPara.GetPara("@hoursto", _hoursto);
        Para[4] = ObjPara.GetPara("@minutefrom", _minutfrom);
        Para[5] = ObjPara.GetPara("@minuteto", _minutto);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_PaymentVoucher(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objemp.Datetime);
        Para[2] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[3] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[4] = ObjPara.GetPara("@tellyno", objemp.Tellyno);
        Para[5] = ObjPara.GetPara("@amount", objemp.Amount);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetVisaApplicationDetailsbyApplicationStatusAndEmpid(string _mode, string _ApplicationStatus, Int32 _ApplicantID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ApplicantStatus", _ApplicationStatus);
        Para[2] = ObjPara.GetPara("@tempempid", _ApplicantID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetVisaApplicationDetailsbyApplicationStatus(string _mode, string _ApplicationStatus)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ApplicantStatus", _ApplicationStatus);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdatePaymentVoucherNo(string _mode, Int32 _paymentvoucherno, Int32 _TempEmpID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@paymentvoucherno", _paymentvoucherno);
        Para[2] = ObjPara.GetPara("@tempEmpID", _TempEmpID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Bind_ApplicantStatus(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable TestingTableLiveAttandanceManagementbYfCYID(string _mode, Int32 _fCYID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@FCYID", _fCYID);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable TestingTableLiveAttandanceManagement(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetViewDeptWiseDetails(string _mode, Int32 _cid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@desid", _cid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetViewDesignationWiseDetails(string _mode, Int32 _cid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@desid", _cid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateDesignation(string _mode, Int32 _EmpID, Int32 _Desid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@desid", _Desid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdategENDERbyempid(string _mode, Int32 _EmpID, string _gENDER, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@GENDER", _gENDER);
        Para[3] = ObjPara.GetPara("@workingfactoryid", _fcyid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateCountrybyempid(string _mode, Int32 _EmpID, Int32 _CountryID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@countryid", _CountryID);
        Para[3] = ObjPara.GetPara("@workingfactoryid", _fcyid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateDesignationwithopid1ONLY(string _mode, Int32 _EmpID, Int32 _Opid, Int32 _Sectionid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@opid", _Opid);
        Para[3] = ObjPara.GetPara("@sectionid", _Sectionid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void UpdateDesignationwithopid(string _mode, Int32 _EmpID, Int32 _Desid, Int32 _Opid, Int32 _fcyid, Int32 _Sectionid)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@opid", _Opid);
        Para[3] = ObjPara.GetPara("@desid", _Desid);
        Para[4] = ObjPara.GetPara("@workingfactoryid", _fcyid);
        Para[5] = ObjPara.GetPara("@sectionid", _Sectionid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Employee_ugf(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[27];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpName", objemp.EmpName);
        Para[2] = ObjPara.GetPara("@FirstName", objemp.FirstName);
        Para[3] = ObjPara.GetPara("@LastName", objemp.LastName);
        Para[4] = ObjPara.GetPara("@Datetime", objemp.Datetime);
        Para[5] = ObjPara.GetPara("@Status", objemp.Status);
        Para[6] = ObjPara.GetPara("@desid", objemp.Desid);
        Para[7] = ObjPara.GetPara("@CityID", objemp.CityID);
        Para[8] = ObjPara.GetPara("@PassportNumber", objemp.PassportNumber);
        Para[9] = ObjPara.GetPara("@ApplicantTermsAndCondition", objemp.ApplicantTermsAndCondition);
        Para[10] = ObjPara.GetPara("@tempEmpID", objemp.TempEmpID);
        Para[11] = ObjPara.GetPara("@IsActive", objemp.IsActive);
        Para[12] = ObjPara.GetPara("@SaifZoneID", objemp.SaifZoneID);
        Para[13] = ObjPara.GetPara("@PassportExpireDate", objemp.PassportExpireDate);
        Para[14] = ObjPara.GetPara("@ExpireVisaDate", objemp.ExpireVisaDate);
        Para[15] = ObjPara.GetPara("@BasicSalary", objemp.BasicSalary);
        Para[16] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[17] = ObjPara.GetPara("@LastUpdatedDateTime", objemp.LastUpdatedDateTime);
        Para[18] = ObjPara.GetPara("@EmployeeImage", objemp.EmployeeImage);
        Para[19] = ObjPara.GetPara("@fcyid", objemp.Fcyid);
        Para[20] = ObjPara.GetPara("@IsCompnayPolictyDiscussedWithEmployee", objemp.IsCompnayPolictyDiscussedWithEmployee);
        Para[21] = ObjPara.GetPara("@IsCardUpdate", objemp.IsCardUpdate);
        Para[22] = ObjPara.GetPara("@dateofjoinning", objemp.Dateofjoing);
        Para[23] = ObjPara.GetPara("@dob", objemp.DOB);
        Para[24] = ObjPara.GetPara("@WorkingFcyID", objemp.WorkingFcyID);
        Para[25] = ObjPara.GetPara("@visanumber", objemp.VisaNumber);
        Para[26] = ObjPara.GetPara("@dtpentrydate", objemp.EmployeeEntryDate);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable CHECK_GetEmpidListBYSALARYDATE(string _mode, string _SalaryDate, string _To, Int32 _UserID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _SalaryDate);
        Para[2] = ObjPara.GetPara("@regid", _UserID);
        Para[3] = ObjPara.GetPara("@to", _To);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeIncrementListbyempid(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetTotalSalaryPackageProfileBYEMPID(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Getsummaryofsalaryemployee(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetsalaryHistryPrint(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataSet GettotalLeavebyEmpid(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataSet dt = new DataSet();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);

        try
        {
            dt = dal.GetDataSet("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SummaryOFSalarybyempid(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetSalaryHistryAFterIncrement(string _mode, Int32 _EmpID, DateTime _startingdate, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);
        Para[3] = ObjPara.GetPara("@startingdate", _startingdate);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetSalaryPackageProfileBYEMPID(string _mode, Int32 _EmpID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Insert_HRemployeeIncrementHistry(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[2] = ObjPara.GetPara("@datetime", objemp.Entrydatetime);
        Para[3] = ObjPara.GetPara("@startingdate", objemp.Startingdate);
        Para[4] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[5] = ObjPara.GetPara("@salarypackagetype", objemp.Salarypackagetype);
        Para[6] = ObjPara.GetPara("@increamentamount", objemp.Increamentamount);
        Para[7] = ObjPara.GetPara("@currencyid", objemp.Currencyid);
        Para[8] = ObjPara.GetPara("@comment", objemp.SalaryComment);
        Para[9] = ObjPara.GetPara("@fcyid", objemp.Fcyid);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable InsertHistrySalaryINcrement(string _mode, decimal _newamount, Int32 _regid, string _type, Int32 _empid, string _CTG, DateTime _STARTINGDATE)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@startingdate", _STARTINGDATE);
        Para[3] = ObjPara.GetPara("@regid", _regid);
        Para[4] = ObjPara.GetPara("@amount", _newamount);
        Para[5] = ObjPara.GetPara("@TYPE", _type);
        Para[6] = ObjPara.GetPara("@CTG", _CTG);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable Insert_HRemployeeSalaryProfile(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[12];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[2] = ObjPara.GetPara("@entrydatetime", objemp.Entrydatetime);
        Para[3] = ObjPara.GetPara("@startingdate", objemp.Startingdate);
        Para[4] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[5] = ObjPara.GetPara("@salarypackagetype", objemp.Salarypackagetype);
        Para[6] = ObjPara.GetPara("@amount", objemp.BasicSalary);
        Para[7] = ObjPara.GetPara("@currencyid", objemp.Currencyid);
        Para[8] = ObjPara.GetPara("@comment", objemp.SalaryComment);
        Para[9] = ObjPara.GetPara("@fcyid", objemp.Fcyid);
        Para[10] = ObjPara.GetPara("@TYPE", objemp.Type);
        Para[11] = ObjPara.GetPara("@TotalSalaryAmt", objemp.TotalSalary);




        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GeteMPLOYEESTATUSListbyUnaprovedandfcyid(string _mode, string _LEAVETYPE, string _Factoryname)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@leavetype", _LEAVETYPE);
        Para[2] = ObjPara.GetPara("@factoryname", _Factoryname);
        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }



    public DataTable GeteMPLOYEESTATUSListbyUnaproved(string _mode, string _LEAVETYPE)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@leavetype", _LEAVETYPE);





        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SearchEmployeeReport1(string _mode, string _From, string _To, string _fcyname)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@FACTORYNAME", _fcyname);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable EMPLOYEEBASICSALARY_print_all(string _mode, string _From, string _To, Int32 _Fcyid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@fcyid", _Fcyid);

        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getlatereportdatewise(string _mode, string _From, string _To, Int32 _Fcyid, Int32 _mi)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@fcyid", _Fcyid);
        Para[4] = ObjPara.GetPara("@mi", _mi);

        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getlatereportdatewisebyempid(string _mode, string _From, string _To, Int32 _Fcyid, Int32 _Empid, Int32 _mi)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@fcyid", _Fcyid);
        Para[4] = ObjPara.GetPara("@empid", _Empid);
        Para[5] = ObjPara.GetPara("@mi", _mi);

        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getattandancedetailsbyempidandsalarydate(string _mode, string _From, Int32 _Fcyid, Int32 _Empid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@fcyid", _Fcyid);
        Para[3] = ObjPara.GetPara("@empid", _Empid);

        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable EMPLOYEEBASICSALARY_print(string _mode, string _From, string _To, Int32 _Fcyid, Int32 _Empid)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@fcyid", _Fcyid);
        Para[4] = ObjPara.GetPara("@empid", _Empid);

        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetPunchingReportbyDatewisebyempid(string _mode, string _From, string _To, Int32 _Fcyid, Int32 _Empid)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@fcyid", _Fcyid);
        Para[4] = ObjPara.GetPara("@empid", _Empid);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetPunchingReportbyDatewise(string _mode, string _From, string _To, Int32 _Fcyid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@fcyid", _Fcyid);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SearchEmployeeReport(string _mode, string _From, string _To)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_InsurenceDetails(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@insurancecompanyid", objemp.InsuranceCompanyID);
        Para[2] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[3] = ObjPara.GetPara("@datetime", objemp.Datetime);
        Para[4] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[5] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[6] = ObjPara.GetPara("@insuranceamount", objemp.InsuranceAmount);
        Para[7] = ObjPara.GetPara("@premiumamount", objemp.PremiumAmount);
        Para[8] = ObjPara.GetPara("@currencyid", objemp.Currencyid);
        Para[9] = ObjPara.GetPara("@statement", objemp.Statement);
        Para[10] = ObjPara.GetPara("@effectivedate", objemp.Effectivedate);




        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void DeleteCheckAttendanceSheetbySalaryDate1(string _mode, string _From, string _To, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@from", _From);
        Para[2] = ObjPara.GetPara("@to", _To);
        Para[3] = ObjPara.GetPara("@regid", _regid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void DeleteCheckAttendanceSheetbySalaryDate(string _mode, string _SalaryDate, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@SalaryDate", _SalaryDate);
        Para[2] = ObjPara.GetPara("@regid", _regid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable CheckAttendanceSheetbySalaryDate(string _mode, string _SalaryDate, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@SalaryDate", _SalaryDate);
        Para[2] = ObjPara.GetPara("@regid", _regid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Insert_SalarySheetExcelFormate(string _mode, DateTime _workingtime, Int32 _empid, Int32 _regid, DateTime _datetime, string _month, string _year, string _SalaryDate)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@workingtime", _workingtime);
        Para[2] = ObjPara.GetPara("@empid", _empid);

        Para[3] = ObjPara.GetPara("@datetime", _datetime);
        Para[4] = ObjPara.GetPara("@month", _month);
        Para[5] = ObjPara.GetPara("@year", _year);
        Para[6] = ObjPara.GetPara("@SalaryDate", _SalaryDate);
        Para[7] = ObjPara.GetPara("@regid", _regid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateTotalMinutbyEmpID(string _mode, Int32 _EmpID, decimal _TTlMinuts, string _month, string _year, Int32 _regid, string _SalaryDate, string _dayname)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ttlminut", _TTlMinuts);
        Para[2] = ObjPara.GetPara("@empid", _EmpID);


        Para[3] = ObjPara.GetPara("@month", _month);
        Para[4] = ObjPara.GetPara("@year", _year);
        Para[5] = ObjPara.GetPara("@regid", _regid);

        Para[6] = ObjPara.GetPara("@from", _SalaryDate);
        Para[7] = ObjPara.GetPara("@dayname", _dayname);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateTotalMinutbyEmpID1(string _mode, Int32 _EmpID, decimal _TTlMinuts, string _month, string _year, Int32 _regid, string _SalaryDate, string _dayname, Int32 _factoryid)
    {
        SqlParameter[] Para = new SqlParameter[9];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ttlminut", _TTlMinuts);
        Para[2] = ObjPara.GetPara("@empid", _EmpID);


        Para[3] = ObjPara.GetPara("@month", _month);
        Para[4] = ObjPara.GetPara("@year", _year);
        Para[5] = ObjPara.GetPara("@regid", _regid);

        Para[6] = ObjPara.GetPara("@from", _SalaryDate);
        Para[7] = ObjPara.GetPara("@dayname", _dayname);

        Para[8] = ObjPara.GetPara("@factoryid", _factoryid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetMinutbetweenTwoParaMeter1(string _mode, DateTime _Time1, DateTime _Time2)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@time1", _Time1);
        Para[2] = ObjPara.GetPara("@time2", _Time2);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetMinutbetweenTwoParaMeter(string _mode, DateTime _Time1, DateTime _Time2)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@time1", _Time1);
        Para[2] = ObjPara.GetPara("@time2", _Time2);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable CheckemployeeexistornotInPayrollbyempid(string _mode, Int32 _EmpID, string _SalaryDate, Int32 _FactoryId)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@factoryid", _FactoryId);
        Para[3] = ObjPara.GetPara("@from", _SalaryDate);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public decimal GetTOTALMINFactorywiseTimeSchedulebyFACTORYNAME(string _mode, string _EndingTime)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        Int32 _WorkingHours = 0;

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EndingTIME", _EndingTime);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION", Para, true);
            _WorkingHours = Convert.ToInt32(dt.Rows[0][0].ToString());
            return _WorkingHours;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public decimal GetLateNightOvertimeCalculation(string _mode, Int32 _empid, Int32 _fcyid, string _date)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        decimal _WorkingHours = decimal.Zero;

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);
        Para[3] = ObjPara.GetPara("@from", _date);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            if (dt.Rows.Count > 0)
            {
                _WorkingHours = Convert.ToDecimal(dt.Rows[0]["HH.MM"].ToString());
            }
            return _WorkingHours;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public decimal GetHoursMinutsSecondbyDatetime(string _mode, DateTime _InTime, DateTime _OutTime)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();
        decimal _WorkingHours = decimal.Zero;

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@In_Time", _InTime);
        Para[2] = ObjPara.GetPara("@Out_Time", _OutTime);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            _WorkingHours = Convert.ToDecimal(dt.Rows[0][0].ToString());
            return _WorkingHours;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateCheckTotalbreakTime(string _mode, Int32 _EmpID, string _SalaryDate, DateTime _OutTime, decimal _totalbreakmin)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@totalbreakmin", _totalbreakmin);
        Para[3] = ObjPara.GetPara("@from", _SalaryDate);



        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateCheckInTimeOutTime(string _mode, Int32 _EmpID, string _SalaryDate, DateTime _InTime, DateTime _OutTime, decimal _WorkingHours, Int32 _Factoryid)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@In_Time", _InTime);
        Para[3] = ObjPara.GetPara("@Out_Time", _OutTime);
        Para[4] = ObjPara.GetPara("@workinghours", _WorkingHours);
        Para[5] = ObjPara.GetPara("@from", _SalaryDate);
        Para[6] = ObjPara.GetPara("@factoryid", _Factoryid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable CHEKCPUNCHINGTIMEANDSTARTINGTIME(string _mode, Int32 _EmpID, string _SalaryDate, Int32 _Factoryid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@from", _SalaryDate);
        Para[3] = ObjPara.GetPara("@factoryid", _Factoryid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetEachEmployeeListByPunchingMachine1(string _mode, Int32 _EmpID, string _SalaryDate, Int32 _UserID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@regid", _UserID);
        Para[3] = ObjPara.GetPara("@from", _SalaryDate);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEachEmployeeListByPunchingMachine(string _mode, Int32 _EmpID, string _SalaryDate, Int32 _UserID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@regid", _UserID);
        Para[3] = ObjPara.GetPara("@from", _SalaryDate);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void GetOverTimeLateNightUpdatetion(string _mode, Int32 _empid, string _salarydate, Int32 _factoryid, decimal _OvertimeMinuts)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@from1", _salarydate);
        Para[3] = ObjPara.GetPara("@factoryid", _factoryid);
        Para[4] = ObjPara.GetPara("@OvertimeMinuts", _OvertimeMinuts);


        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void InsertPayroll(string _mode, Int32 _empid, DateTime _salarydate, Int32 _factoryid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@SalaryDate", _salarydate);
        Para[3] = ObjPara.GetPara("@factoryid", _factoryid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_ApplicantExpenceMainCategoryList(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@MainCategoryName", objemp.MainCategoryName);
        Para[3] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objemp.Regid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_Disiplinery(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[9];
        DataTable dt = new DataTable();
        DAL dal = new DAL();


        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@subjectname", objemp.Subjectname);
        Para[3] = ObjPara.GetPara("@statement", objemp.Statement);
        Para[4] = ObjPara.GetPara("@fineamount", objemp.Fineamt);
        Para[5] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[6] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[7] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[8] = ObjPara.GetPara("@currencyid", objemp.Currencyid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateICardbyempID(string _mode, Int32 _Empid, string _EmirateIDNumber, DateTime _EmirateIDExpireDate, string _HealthCardIDNumber, DateTime _HealthCardIDNumberExpireDate, DateTime _CardUpdateDateTime, string _PASSPORTNUMBER, DateTime _VISAEXPIREDATE, DateTime _PASSPORTEXPIREDATE, string _SAFEZONEID, Int32 _fcyid, DateTime _labourcard, string _PFnumber, string _IsPFApplicable, string _pancardno, string _adharcardno, string _electionidno)
    {
        SqlParameter[] Para = new SqlParameter[18];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmirateIDNumber", _EmirateIDNumber);
        Para[2] = ObjPara.GetPara("@EmirateIDExpireDate", _EmirateIDExpireDate);
        Para[3] = ObjPara.GetPara("@HealthCardIDNumber", _HealthCardIDNumber);
        Para[4] = ObjPara.GetPara("@HealthCardIDNumberExpireDate", _HealthCardIDNumberExpireDate);
        Para[5] = ObjPara.GetPara("@CardUpdateDateTime", _CardUpdateDateTime);
        Para[6] = ObjPara.GetPara("@empid", _Empid);
        Para[7] = ObjPara.GetPara("@ExpireVisaDate", _VISAEXPIREDATE);
        Para[8] = ObjPara.GetPara("@PassportExpireDate", _PASSPORTEXPIREDATE);
        Para[9] = ObjPara.GetPara("@SaifZoneID", _SAFEZONEID);
        Para[10] = ObjPara.GetPara("@PassportNumber", _PASSPORTNUMBER);
        Para[11] = ObjPara.GetPara("@fcyid", _fcyid);
        Para[12] = ObjPara.GetPara("@labercardexpiredate", _labourcard);

        Para[13] = ObjPara.GetPara("@PFnumber", _PFnumber);
        Para[14] = ObjPara.GetPara("@IsPFApplicable", _IsPFApplicable);
        Para[15] = ObjPara.GetPara("@pancardno", _pancardno);
        Para[16] = ObjPara.GetPara("@adharcardno", _adharcardno);
        Para[17] = ObjPara.GetPara("@electionidno", _electionidno);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateICardbyempID1(string _mode, string _fname, string _lname, Int32 _Empid, string _EmirateIDNumber, DateTime _EmirateIDExpireDate, string _HealthCardIDNumber, DateTime _HealthCardIDNumberExpireDate, DateTime _CardUpdateDateTime, string _PASSPORTNUMBER, DateTime _VISAEXPIREDATE, DateTime _PASSPORTEXPIREDATE, string _SAFEZONEID, Int32 _fcyid, DateTime _labourcard, string _PFnumber, string _IsPFApplicable, string _pancardno, string _adharcardno, string _electionidno, DateTime _dob, DateTime _doj)
    {
        SqlParameter[] Para = new SqlParameter[22];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmirateIDNumber", _EmirateIDNumber);
        Para[2] = ObjPara.GetPara("@EmirateIDExpireDate", _EmirateIDExpireDate);
        Para[3] = ObjPara.GetPara("@HealthCardIDNumber", _HealthCardIDNumber);
        Para[4] = ObjPara.GetPara("@HealthCardIDNumberExpireDate", _HealthCardIDNumberExpireDate);
        Para[5] = ObjPara.GetPara("@CardUpdateDateTime", _CardUpdateDateTime);
        Para[6] = ObjPara.GetPara("@empid", _Empid);
        Para[7] = ObjPara.GetPara("@ExpireVisaDate", _VISAEXPIREDATE);
        Para[8] = ObjPara.GetPara("@PassportExpireDate", _PASSPORTEXPIREDATE);
        Para[9] = ObjPara.GetPara("@SaifZoneID", _SAFEZONEID);
        Para[10] = ObjPara.GetPara("@PassportNumber", _PASSPORTNUMBER);
        Para[11] = ObjPara.GetPara("@fcyid", _fcyid);
        Para[12] = ObjPara.GetPara("@labercardexpiredate", _labourcard);

        Para[13] = ObjPara.GetPara("@PFnumber", _PFnumber);
        Para[14] = ObjPara.GetPara("@IsPFApplicable", _IsPFApplicable);
        Para[15] = ObjPara.GetPara("@pancardno", _pancardno);
        Para[16] = ObjPara.GetPara("@adharcardno", _adharcardno);
        Para[17] = ObjPara.GetPara("@electionidno", _electionidno);
        Para[18] = ObjPara.GetPara("@DOB", _dob);

        Para[19] = ObjPara.GetPara("@firstname", _fname);
        Para[20] = ObjPara.GetPara("@lastname", _lname);
        Para[21] = ObjPara.GetPara("@doj", _doj);

        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetPassListbyEmpID(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetCancellationbyREADYTOCANCELLATION(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetCancellationDon(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetVacationListbybyAPPROVEDONLY1(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetVacationListbybyAPPROVEDONLY(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetLastWorkingDaysByID(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);


        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetemployeeVisaRenewalList(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetsumLeaveDetailsbyEmpID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GETREQLISTBYEMPID(string _mode, Int32 _EmpID, string _lEAVETYPE)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@LEAVETYPE", _lEAVETYPE);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetAbsconderListbyUnaprovedbyempid(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetVacationListbyUnaproved(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetVacationListbyUnaproved1(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetVisaStatusListbyUnaprovedbyempid(string _mode, Int32 _EmpID, string _leavetype)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@leavetype", _leavetype);



        try
        {
            DataTable DT = new DataTable();
            DT = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return DT;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDetailsEmployeebyPassportWithCompany1(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDetailsEmployeebyPassportWithCompany(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);

        try
        {
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateVacationidOnEmpID(string _mode, Int32 _Vacationid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateAWAITINGTOGOVACATION1(string _mode, Int32 _Vacationid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);



        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateAWAITINGTOGOVACATION(string _mode, Int32 _Vacationid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);



        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateApprovalVacationByPassportIssuer(string _mode, Int32 _Vacationid, string _Username, string _Comment, DateTime _PassportIssuedDatetime, string _Gurrenty)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _Vacationid);
        Para[2] = ObjPara.GetPara("@passusername", _Username);
        Para[3] = ObjPara.GetPara("@approvalcomment", _Comment);
        Para[4] = ObjPara.GetPara("@passportissuedatetime", _PassportIssuedDatetime);
        Para[5] = ObjPara.GetPara("@gurrentypaperreceived", _Gurrenty);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateFinalTicketconfirm(string _mode, Int32 _VacationID, DateTime _confirmleavefrom, DateTime _confirmleaveto, string _comment)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@vacationid", _VacationID);
        Para[2] = ObjPara.GetPara("@confirmleavefrom", _confirmleavefrom);
        Para[3] = ObjPara.GetPara("@confirmLeaveTo", _confirmleaveto);
        Para[4] = ObjPara.GetPara("@confirmcomment", _comment);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateEmployeeTicketConfirmed_TobeCollectPassport(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateEmployeeTicketConfirmed(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateApprovalVacation(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@approvalbywhome", objemp.Approvalbywhome);
        Para[2] = ObjPara.GetPara("@vacationid", objemp.VacationID);
        Para[3] = ObjPara.GetPara("@status", objemp.Status);
        Para[4] = ObjPara.GetPara("@approvalcomment", objemp.Leavecomment);
        Para[5] = ObjPara.GetPara("@authorizedpersonleavefrom", objemp.AuthoriedpersonLeaveFrom);
        Para[6] = ObjPara.GetPara("@authorizedpersonleaveto", objemp.AuthorizedpersonLeaveTo);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateApprovalCANCALLATIONtovisarenewal(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@approvalbywhome", objemp.Approvalbywhome);
        Para[2] = ObjPara.GetPara("@vacationid", objemp.VacationID);
        Para[3] = ObjPara.GetPara("@status", objemp.Status);
        Para[4] = ObjPara.GetPara("@approvalcomment", objemp.Leavecomment);
        Para[5] = ObjPara.GetPara("@authorizedpersonleavefrom", objemp.AuthoriedpersonLeaveFrom);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateApprovalCANCALLATION(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@approvalbywhome", objemp.Approvalbywhome);
        Para[2] = ObjPara.GetPara("@vacationid", objemp.VacationID);
        Para[3] = ObjPara.GetPara("@status", objemp.Status);
        Para[4] = ObjPara.GetPara("@approvalcomment", objemp.Leavecomment);
        Para[5] = ObjPara.GetPara("@authorizedpersonleavefrom", objemp.AuthoriedpersonLeaveFrom);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void HR_IU_EmployeeDetails11(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@approvalbywhome", objemp.Approvalbywhome);
        Para[2] = ObjPara.GetPara("@vacationid", objemp.VacationID);
        Para[3] = ObjPara.GetPara("@status", objemp.Status);
        Para[4] = ObjPara.GetPara("@approvalcomment", objemp.Leavecomment);
        Para[5] = ObjPara.GetPara("@authorizedpersonleavefrom", objemp.AuthoriedpersonLeaveFrom);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Cancellation(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@leaverequestdate", objemp.LeaveRequestDate);
        Para[3] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[5] = ObjPara.GetPara("@status", objemp.Status);
        Para[6] = ObjPara.GetPara("@comment", objemp.Leavecomment);
        Para[7] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[8] = ObjPara.GetPara("@leavetype", objemp.Leave);
        Para[9] = ObjPara.GetPara("@IsSalaryIncrement", objemp.IsSalaryIncrement);
        Para[10] = ObjPara.GetPara("@decisionrequiredearly", objemp.Decisionrequiredearly);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable Insert_Cancellation_sTAMPINGrEJECT(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@leaverequestdate", objemp.LeaveRequestDate);
        Para[3] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[5] = ObjPara.GetPara("@status", objemp.Status);
        Para[6] = ObjPara.GetPara("@comment", objemp.Leavecomment);
        Para[7] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[8] = ObjPara.GetPara("@leavetype", objemp.Leave);
        Para[9] = ObjPara.GetPara("@IsSalaryIncrement", objemp.IsSalaryIncrement);
        Para[10] = ObjPara.GetPara("@decisionrequiredearly", objemp.Decisionrequiredearly);


        try
        {
            dt= dal.SelectByPara("HR_AGENCYPROFILE", Para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }



    public void Insert_Vacation(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[15];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@leaverequestdate", objemp.LeaveRequestDate);
        Para[3] = ObjPara.GetPara("@employeefrom", objemp.VacationFrom);
        Para[4] = ObjPara.GetPara("@returnapproxdate", objemp.ReturnApxDate);
        Para[5] = ObjPara.GetPara("@approvalbywhome", objemp.Approvalbywhome);
        Para[6] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[7] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[8] = ObjPara.GetPara("@status", objemp.Status);
        Para[9] = ObjPara.GetPara("@ticketbookedbywhom", objemp.Ticketbookedbywhom);
        Para[10] = ObjPara.GetPara("@gurrentypaperreceived", objemp.Gurrentypaperreceived);
        Para[11] = ObjPara.GetPara("@comment", objemp.Leavecomment);
        Para[12] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[13] = ObjPara.GetPara("@leavetype", objemp.Leave);
        Para[14] = ObjPara.GetPara("@fcyid", objemp.Fcyid);

        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Vacation_hISTRY(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[19];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@leaverequestdate", objemp.LeaveRequestDate);
        Para[3] = ObjPara.GetPara("@employeefrom", objemp.VacationFrom);
        Para[4] = ObjPara.GetPara("@returnapproxdate", objemp.ReturnApxDate);
        Para[5] = ObjPara.GetPara("@approvalbywhome", objemp.Approvalbywhome);
        Para[6] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[7] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[8] = ObjPara.GetPara("@status", objemp.Status);
        Para[9] = ObjPara.GetPara("@ticketbookedbywhom", objemp.Ticketbookedbywhom);
        Para[10] = ObjPara.GetPara("@gurrentypaperreceived", objemp.Gurrentypaperreceived);
        Para[11] = ObjPara.GetPara("@comment", objemp.Leavecomment);
        Para[12] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[13] = ObjPara.GetPara("@leavetype", objemp.Leave);

        Para[14] = ObjPara.GetPara("@authorizedpersonleavefrom", objemp.AuthoriedpersonLeaveFrom);
        Para[15] = ObjPara.GetPara("@authorizedpersonleaveto", objemp.AuthorizedpersonLeaveTo);
        Para[16] = ObjPara.GetPara("@confirmLeaveFrom", objemp.ConfirmLeaveFROM);
        Para[17] = ObjPara.GetPara("@confirmLeaveTo", objemp.ConfirmTo);
        Para[18] = ObjPara.GetPara("@confirmcomment", objemp.ConfirmComment);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_VisaStamping(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AppExpId", objemp.AppExpID);
        Para[2] = ObjPara.GetPara("@EmpID", objemp.Empid);
        Para[3] = ObjPara.GetPara("@Datetime", objemp.Datetime);
        Para[4] = ObjPara.GetPara("@IsActive", objemp.IsActive);
        Para[5] = ObjPara.GetPara("@PaymentMode", objemp.PaymentMode);
        Para[6] = ObjPara.GetPara("@IsPaid", objemp.IsPaid);
        Para[7] = ObjPara.GetPara("@remark", objemp.Remark);
        Para[8] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[9] = ObjPara.GetPara("@vacationid", objemp.VacationID);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_VisaRenewalHistry(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@entrydatetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[3] = ObjPara.GetPara("@visaperiodfrom", objemp.ConfirmLeaveFROM);
        Para[4] = ObjPara.GetPara("@visaperiodto", objemp.ConfirmTo);
        Para[5] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[6] = ObjPara.GetPara("@regid", objemp.Regid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_YearlyLeave(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[2] = ObjPara.GetPara("@empid", objemp.Empid);
        Para[3] = ObjPara.GetPara("@year", objemp.Year);
        Para[4] = ObjPara.GetPara("@ttlleave", objemp.Ttlleave);
        Para[5] = ObjPara.GetPara("@isactive", objemp.IsActive);
        Para[6] = ObjPara.GetPara("@regid", objemp.Regid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Employee(string _mode, HR_BO_ADD_EMPLOYEE objemp)
    {
        SqlParameter[] Para = new SqlParameter[26];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpName", objemp.EmpName);
        Para[2] = ObjPara.GetPara("@FirstName", objemp.FirstName);
        Para[3] = ObjPara.GetPara("@LastName", objemp.LastName);
        Para[4] = ObjPara.GetPara("@Datetime", objemp.Datetime);
        Para[5] = ObjPara.GetPara("@Status", objemp.Status);
        Para[6] = ObjPara.GetPara("@desid", objemp.Desid);
        Para[7] = ObjPara.GetPara("@CityID", objemp.CityID);
        Para[8] = ObjPara.GetPara("@PassportNumber", objemp.PassportNumber);
        Para[9] = ObjPara.GetPara("@ApplicantTermsAndCondition", objemp.ApplicantTermsAndCondition);
        Para[10] = ObjPara.GetPara("@tempEmpID", objemp.TempEmpID);
        Para[11] = ObjPara.GetPara("@IsActive", objemp.IsActive);
        Para[12] = ObjPara.GetPara("@SaifZoneID", objemp.SaifZoneID);
        Para[13] = ObjPara.GetPara("@PassportExpireDate", objemp.PassportExpireDate);
        Para[14] = ObjPara.GetPara("@ExpireVisaDate", objemp.ExpireVisaDate);
        Para[15] = ObjPara.GetPara("@BasicSalary", objemp.BasicSalary);
        Para[16] = ObjPara.GetPara("@regid", objemp.Regid);
        Para[17] = ObjPara.GetPara("@LastUpdatedDateTime", objemp.LastUpdatedDateTime);
        Para[18] = ObjPara.GetPara("@fcyid", objemp.Fcyid);
        Para[19] = ObjPara.GetPara("@IsCompnayPolictyDiscussedWithEmployee", objemp.IsCompnayPolictyDiscussedWithEmployee);
        Para[20] = ObjPara.GetPara("@IsCardUpdate", objemp.IsCardUpdate);
        Para[21] = ObjPara.GetPara("@dateofjoinning", objemp.Dateofjoing);
        Para[22] = ObjPara.GetPara("@dob", objemp.DOB);
        Para[23] = ObjPara.GetPara("@workingfactoryid", objemp.WorkingFcyID);
        Para[24] = ObjPara.GetPara("@visanumber", objemp.VisaNumber);
        Para[25] = ObjPara.GetPara("@dtpentrydate", objemp.EmployeeEntryDate);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetVacationListbybyEmpID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@Empid", _EmpID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable VisaExpencecharges(string _mode, Int32 _tempEmpid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpid", _tempEmpid);


        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable EmployeePaymentViewbyID(string _mode, Int32 _ID1,Int32 _ID2)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ID2", _ID2);
        Para[2] = ObjPara.GetPara("@ID1", _ID1);
        

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeHistryListbyID(string _mode, Int32 _tempEmpid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpid", _tempEmpid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetDisiplinaryListbyEmpID_print(string _mode, Int32 _EmpID, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _FCYID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetDisiplinaryListbyEmpID1(string _mode, Int32 _EmpID, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _FCYID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeListbyEmpID_fcy(string _mode, Int32 _EmpID, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _FCYID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable AutoCalculateLeaveSalaryAndGradutity(string _mode, Int32 _EmpID, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _FCYID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable AutoCalculateLeaveSalaryAndGradutity1(string _mode, Int32 _EmpID, int _Days)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@days", _Days);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getLeaveSalaryAndGraduitybyFromAndTo(string _mode, Int32 _EmpID, string _from, string _to, Int32 _DAYS)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@from", _from);
        Para[3] = ObjPara.GetPara("@to", _to);
        Para[4] = ObjPara.GetPara("@days", _DAYS);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetTicketByEmpID(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeeTransferProfile_ORIENTATION_aLLFCY(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);



        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeTransferProfile_ORIENTATION(string _mode, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@transfertofcyid", _FCYID);



        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeTransferProfile(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeeListbyEmpID(string _mode, Int32 _EmpID, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _FCYID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable CheckEmpImageExistOrNot(string _mode, Int32 _EmpID, Int32 _FCYID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);
        Para[2] = ObjPara.GetPara("@fcyid", _FCYID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable SearchGetEmployeeListbyPassportNumber(string _mode, string _PassportNumber)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empname", _PassportNumber);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeeListbyidd(string _mode, Int32 _EMPID, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EMPID", _EMPID);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetEmployeeListbyname(string _mode, string _empname, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empname", _empname);
        Para[2] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetVacationFullDetailsbyEmpnAME(string _mode, string _empname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empname", _empname);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetCategoryListbyMaindID(string _mode, Int32 _ApplicantMainCtgID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ApplicantMainCtgID", _ApplicantMainCtgID);

        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void iNSERT_GetEmpidList_fcyid(string _mode, Int32 _userid, string _SalaryDate, Int32 _FcyID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", _userid);
        Para[2] = ObjPara.GetPara("@from", _SalaryDate);
        Para[3] = ObjPara.GetPara("@workingfactoryid", _FcyID);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void iNSERT_GetEmpidList(string _mode, Int32 _userid, string _SalaryDate)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", _userid);
        Para[2] = ObjPara.GetPara("@from", _SalaryDate);



        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getEmployeeidbyfcyid(string _mode, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@fcyid", _fcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateEmployeeOnWorkingFromVacation1(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _EmpID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateEmployeeOnWorkingFromVacation(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _EmpID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDetailsbyempidbyfcyid1(string _mode, Int32 _WorkingFcyid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@workingfactoryid", _WorkingFcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetDetailsbyempidbyfcyid(string _mode, Int32 _WorkingFcyid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@workingfactoryid", _WorkingFcyid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeList1(string _mode, Int32 _WorkingFcyID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@workingfactoryid", _WorkingFcyID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetInsuranceListbeforearrival(string _mode, Int32 _ApplicantID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@TEMPEMPID", _ApplicantID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable DepartmentWiseListbyName(string _mode, string _Deptname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@categoryname", _Deptname);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDisplinaryListbysubectid(string _mode, string _subjectname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@subjectname", _subjectname);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetSubectDisplinaryList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateApplicantBecomeEmployee1(string _mode, Int32 _tempid, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempempID", _tempid);
        Para[2] = ObjPara.GetPara("@empid", _empid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateApplicantBecomeEmployee(string _mode, Int32 _tempid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempempID", _tempid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateVisaCancellationUnderProcess(string _mode, Int32 _VACATIONID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _VACATIONID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable getflightdetails(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            dt = dal.GetTable("IU_ATTENDANCECALCULATION1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateOkToStampRejectionbyApplicantID(string _mode, Int32 _tempempid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid );
        


        try
        {
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateAbsconderRemarkbyEmpID(string _mode, string _Remark, Int32 _VACATIONID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _VACATIONID);
        Para[2] = ObjPara.GetPara("@confirmcomment", _Remark);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateCancellationRemarkbyEmpID(string _mode, string _Remark, Int32 _VACATIONID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _VACATIONID);
        Para[2] = ObjPara.GetPara("@confirmcomment", _Remark);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateaPPLICANTVisaStampingcLOSED(string _mode, Int32 _VACATIONID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _VACATIONID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateVisaStampingDateOnlyAndHistry(string _mode, Int32 _VACATIONID, string VisaExpireDate)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _VACATIONID);
        Para[2] = ObjPara.GetPara("@ExpireVisaDate", VisaExpireDate);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable UpdateVisaRenewalUnderProcess(string _mode, Int32 _VACATIONID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@VACATIONID", _VACATIONID);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable UpdateEmployeeVisaStampingCharges(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DataTable dt = new DataTable();
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empID", _empid);



        try
        {
            dt = dal.GetTable("HR_IU_EmployeeDetails", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
}
