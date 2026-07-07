using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


public class HR_BO_ADD_EMPLOYEE
{
    public HR_BO_ADD_EMPLOYEE()
    {

    }
    //
    
    string _EmpName = string.Empty;

    public string EmpName
    {
        get { return _EmpName; }
        set { _EmpName = value; }
    }
    string _FirstName = string.Empty;

    public string FirstName
    {
        get { return _FirstName; }
        set { _FirstName = value; }
    }
    string _LastName = string.Empty;

    public string LastName
    {
        get { return _LastName; }
        set { _LastName = value; }
    }
    DateTime _Datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _Datetime; }
        set { _Datetime = value; }
    }
    string _Status = string.Empty;

    public string Status
    {
        get { return _Status; }
        set { _Status = value; }
    }
    Int32 _desid = 0;

    public Int32 Desid
    {
        get { return _desid; }
        set { _desid = value; }
    }
    Int32 _CityID = 0;

    public Int32 CityID
    {
        get { return _CityID; }
        set { _CityID = value; }
    }
    string _PassportNumber = string.Empty;

    public string PassportNumber
    {
        get { return _PassportNumber; }
        set { _PassportNumber = value; }
    }
    string _ApplicantTermsAndCondition = string.Empty;

    public string ApplicantTermsAndCondition
    {
        get { return _ApplicantTermsAndCondition; }
        set { _ApplicantTermsAndCondition = value; }
    }
    Int32 _tempEmpID = 0;

    public Int32 TempEmpID
    {
        get { return _tempEmpID; }
        set { _tempEmpID = value; }
    }
    bool _IsActive = true;

    public bool IsActive
    {
        get { return _IsActive; }
        set { _IsActive = value; }
    }
    string _SaifZoneID = string.Empty;

    public string SaifZoneID
    {
        get { return _SaifZoneID; }
        set { _SaifZoneID = value; }
    }
    DateTime _PassportExpireDate = DateTime.Now;

    public DateTime PassportExpireDate
    {
        get { return _PassportExpireDate; }
        set { _PassportExpireDate = value; }
    }
    DateTime _ExpireVisaDate = DateTime.Now;

    public DateTime ExpireVisaDate
    {
        get { return _ExpireVisaDate; }
        set { _ExpireVisaDate = value; }
    }
    decimal _BasicSalary = decimal.Zero;

    public decimal BasicSalary
    {
        get { return _BasicSalary; }
        set { _BasicSalary = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    DateTime _LastUpdatedDateTime = DateTime.Now;

    public DateTime LastUpdatedDateTime
    {
        get { return _LastUpdatedDateTime; }
        set { _LastUpdatedDateTime = value; }
    }
    byte[] _EmployeeImage =new  byte[0];

    public byte[] EmployeeImage
    {
        get { return _EmployeeImage; }
        set { _EmployeeImage = value; }
    }
    Int32 _fcyid = 0;

    public Int32 Fcyid
    {
        get { return _fcyid; }
        set { _fcyid = value; }
    }
    Int32 _empid = 0;

    public Int32 Empid
    {
        get { return _empid; }
        set { _empid = value; }
    }

    string _deptname = string.Empty;

    public string Deptname
    {
        get { return _deptname; }
        set { _deptname = value; }
    }
    Int32 _RequiredDays = 0;

    public Int32 RequiredDays
    {
        get { return _RequiredDays; }
        set { _RequiredDays = value; }
    }
    string _IsCompnayPolictyDiscussedWithEmployee = string.Empty;

    public string IsCompnayPolictyDiscussedWithEmployee
    {
        get { return _IsCompnayPolictyDiscussedWithEmployee; }
        set { _IsCompnayPolictyDiscussedWithEmployee = value; }
    }
    bool _IsCardUpdate = false;

    public bool IsCardUpdate
    {
        get { return _IsCardUpdate; }
        set { _IsCardUpdate = value; }
    }
    Int32 _AppExpID = 0;

    public Int32 AppExpID
    {
        get { return _AppExpID; }
        set { _AppExpID = value; }
    }
    string _PaymentMode = string.Empty;

    public string PaymentMode
    {
        get { return _PaymentMode; }
        set { _PaymentMode = value; }
    }
    string _IsPaid = string.Empty;

    public string IsPaid
    {
        get { return _IsPaid; }
        set { _IsPaid = value; }
    }
    string _remark = string.Empty;

    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }

    string _leavecomment = string.Empty;

    public string Leavecomment
    {
        get { return _leavecomment; }
        set { _leavecomment = value; }
    }
    DateTime _VacationFrom = DateTime.Now;

    public DateTime VacationFrom
    {
        get { return _VacationFrom; }
        set { _VacationFrom = value; }
    }

    DateTime _LeaveRequestDate = DateTime.Now;

    public DateTime LeaveRequestDate
    {
        get { return _LeaveRequestDate; }
        set { _LeaveRequestDate = value; }
    }
    DateTime _ReturnApxDate = DateTime.Now;

    public DateTime ReturnApxDate
    {
        get { return _ReturnApxDate; }
        set { _ReturnApxDate = value; }
    }
    string _approvalbywhome = string.Empty;

    public string Approvalbywhome
    {
        get { return _approvalbywhome; }
        set { _approvalbywhome = value; }
    }
    string _ticketbookedbywhom = string.Empty;

    public string Ticketbookedbywhom
    {
        get { return _ticketbookedbywhom; }
        set { _ticketbookedbywhom = value; }
    }
    string _gurrentypaperreceived = string.Empty;

    public string Gurrentypaperreceived
    {
        get { return _gurrentypaperreceived; }
        set { _gurrentypaperreceived = value; }
    }

    DateTime _dateofjoing = DateTime.Now;
    public DateTime Dateofjoing
    {
        get { return _dateofjoing; }
        set { _dateofjoing = value; }
    }
    string _subjectname = string.Empty;

    public string Subjectname
    {
        get { return _subjectname; }
        set { _subjectname = value; }
    }
    string _statement = string.Empty;

    public string Statement
    {
        get { return _statement; }
        set { _statement = value; }
    }
    decimal _fineamt = decimal.Zero;

    public decimal Fineamt
    {
        get { return _fineamt; }
        set { _fineamt = value; }
    }
    Int32 _currencyid = 0;

    public Int32 Currencyid
    {
        get { return _currencyid; }
        set { _currencyid = value; }
    }
    string _MainCategoryName = string.Empty;

    public string MainCategoryName
    {
        get { return _MainCategoryName; }
        set { _MainCategoryName = value; }
    }

    string _VisaNumber = string.Empty;

    public string VisaNumber
    {
        get { return _VisaNumber; }
        set { _VisaNumber = value; }
    }
    DateTime _DOB = DateTime.Now;

    public DateTime DOB
    {
        get { return _DOB; }
        set { _DOB = value; }
    }
    Int32 _WorkingFcyID = 0;

    public Int32 WorkingFcyID
    {
        get { return _WorkingFcyID; }
        set { _WorkingFcyID = value; }

    }
    DateTime _EmployeeEntryDate = DateTime.Now;

    public DateTime EmployeeEntryDate
    {
        get { return _EmployeeEntryDate; }
        set { _EmployeeEntryDate = value; }
    }
    string _Leave = string.Empty;

    public string Leave
    {
        get { return _Leave; }
        set { _Leave = value; }
    }
    decimal _InsuranceAmount = decimal.Zero;

    public decimal InsuranceAmount
    {
        get { return _InsuranceAmount; }
        set { _InsuranceAmount = value; }
    }
    Int32 _subjectid = 0;

    public Int32 Subjectid
    {
        get { return _subjectid; }
        set { _subjectid = value; }
    }
    string _InsuranceStatus = string.Empty;

    public string InsuranceStatus
    {
        get { return _InsuranceStatus; }
        set { _InsuranceStatus = value; }
    }
    DateTime _insurencereceiveddatetime = DateTime.Now;

    public DateTime Insurencereceiveddatetime
    {
        get { return _insurencereceiveddatetime; }
        set { _insurencereceiveddatetime = value; }
    }
    Int32 _VacationID = 0;

    public Int32 VacationID
    {
        get { return _VacationID; }
        set { _VacationID = value; }
    }
    DateTime _passportissuedatetime = DateTime.Now;

    public DateTime Passportissuedatetime
    {
        get { return _passportissuedatetime; }
        set { _passportissuedatetime = value; }
    }
    string _ApprovalComment = string.Empty;

    public string ApprovalComment
    {
        get { return _ApprovalComment; }
        set { _ApprovalComment = value; }
    }

    Int32 _salarypackagetype = 0;

    public Int32 Salarypackagetype
    {
        get { return _salarypackagetype; }
        set { _salarypackagetype = value; }
    }
    DateTime _startingdate = DateTime.Now;

    public DateTime Startingdate
    {
        get { return _startingdate; }
        set { _startingdate = value; }
    }
    DateTime _entrydatetime = DateTime.Now;

    public DateTime Entrydatetime
    {
        get { return _entrydatetime; }
        set { _entrydatetime = value; }
    }
    string _SalaryComment = string.Empty;

    public string SalaryComment
    {
        get { return _SalaryComment; }
        set { _SalaryComment = value; }
    }
    decimal _increamentamount = decimal.Zero;

    public decimal Increamentamount
    {
        get { return _increamentamount; }
        set { _increamentamount = value; }
    }
    Int32 _empid1 = 0;

    public Int32 Empid1
    {
        get { return _empid1; }
        set { _empid1 = value; }
    }
    decimal _Amount = decimal.Zero;

    public decimal Amount
    {
        get { return _Amount; }
        set { _Amount = value; }
    }
    string _Tellyno = string.Empty;

    public string Tellyno
    {
        get { return _Tellyno; }
        set { _Tellyno = value; }
    }
    string _CashierComment = string.Empty;

    public string CashierComment
    {
        get { return _CashierComment; }
        set { _CashierComment = value; }
    }
    string _familyname = string.Empty;

    public string Familyname
    {
        get { return _familyname; }
        set { _familyname = value; }
    }
    string _fullname = string.Empty;

    public string Fullname
    {
        get { return _fullname; }
        set { _fullname = value; }
    }
    string _fathersname = string.Empty;

    public string Fathersname
    {
        get { return _fathersname; }
        set { _fathersname = value; }
    }
    string _monthername = string.Empty;

    public string Monthername
    {
        get { return _monthername; }
        set { _monthername = value; }
    }
    string _religion = string.Empty;

    public string Religion
    {
        get { return _religion; }
        set { _religion = value; }
    }
    string _placeofbirth = string.Empty;

    public string Placeofbirth
    {
        get { return _placeofbirth; }
        set { _placeofbirth = value; }
    }
    string _firstname = string.Empty;

    public string Firstname
    {
        get { return _firstname; }
        set { _firstname = value; }
    }
    string _lastname = string.Empty;

    public string Lastname
    {
        get { return _lastname; }
        set { _lastname = value; }
    }
    string _middlename = string.Empty;

    public string Middlename
    {
        get { return _middlename; }
        set { _middlename = value; }
    }
    string _martialstatus = string.Empty;

    public string Martialstatus
    {
        get { return _martialstatus; }
        set { _martialstatus = value; }
    }
    string _countryofbirth = string.Empty;

    public string Countryofbirth
    {
        get { return _countryofbirth; }
        set { _countryofbirth = value; }
    }
    string _passportplaceofissue = string.Empty;

    public string Passportplaceofissue
    {
        get { return _passportplaceofissue; }
        set { _passportplaceofissue = value; }
    }
    string _passportdateofissue = string.Empty;

    public string Passportdateofissue
    {
        get { return _passportdateofissue; }
        set { _passportdateofissue = value; }
    }
    string _mobile = string.Empty;

    public string Mobile
    {
        get { return _mobile; }
        set { _mobile = value; }
    }
    string _EMAILID = string.Empty;

    public string EMAILID
    {
        get { return _EMAILID; }
        set { _EMAILID = value; }
    }
    string _homecountrytel = string.Empty;

    public string Homecountrytel
    {
        get { return _homecountrytel; }
        set { _homecountrytel = value; }
    }
    decimal _visasalary = decimal.Zero;

    public decimal Visasalary
    {
        get { return _visasalary; }
        set { _visasalary = value; }
    }
    DateTime _AuthoriedpersonLeaveFrom = DateTime.Now;

    public DateTime AuthoriedpersonLeaveFrom
    {
        get { return _AuthoriedpersonLeaveFrom; }
        set { _AuthoriedpersonLeaveFrom = value; }
    }
    DateTime _AuthorizedpersonLeaveTo = DateTime.Now;

    public DateTime AuthorizedpersonLeaveTo
    {
        get { return _AuthorizedpersonLeaveTo; }
        set { _AuthorizedpersonLeaveTo = value; }
    }
    DateTime _ConfirmLeavefROM = DateTime.Now;

    public DateTime ConfirmLeaveFROM
    {
        get { return _ConfirmLeavefROM; }
        set { _ConfirmLeavefROM = value; }
    }
    DateTime _ConfirmTo = DateTime.Now;

    public DateTime ConfirmTo
    {
        get { return _ConfirmTo; }
        set { _ConfirmTo = value; }
    }
    string _ConfirmComment = string.Empty;

    public string ConfirmComment
    {
        get { return _ConfirmComment; }
        set { _ConfirmComment = value; }
    }
    DateTime _VisaDocumentRxdDate = DateTime.Now;

    public DateTime VisaDocumentRxdDate
    {
        get { return _VisaDocumentRxdDate; }
        set { _VisaDocumentRxdDate = value; }
    }
    Int32 _ttlleave = 0;

    public Int32 Ttlleave
    {
        get { return _ttlleave; }
        set { _ttlleave = value; }
    }
    string _Year = string.Empty;

    public string Year
    {
        get { return _Year; }
        set { _Year = value; }
    }
    Int32 _InsuranceCompanyID = 0;

    public Int32 InsuranceCompanyID
    {
        get { return _InsuranceCompanyID; }
        set { _InsuranceCompanyID = value; }
    }
    decimal _PremiumAmount = decimal.Zero;

    public decimal PremiumAmount
    {
        get { return _PremiumAmount; }
        set { _PremiumAmount = value; }
    }
    string _Certificatenumber = string.Empty;

    public string Certificatenumber
    {
        get { return _Certificatenumber; }
        set { _Certificatenumber = value; }
    }
    DateTime _Effectivedate = DateTime.Now;

    public DateTime Effectivedate
    {
        get { return _Effectivedate; }
        set { _Effectivedate = value; }
    }
    Int32 _ID = 0;

    public Int32 ID
    {
        get { return _ID; }
        set { _ID = value; }
    }
    string _Type = string.Empty;

    public string Type
    {
        get { return _Type; }
        set { _Type = value; }
    }
    string _PassportStatus = string.Empty;

    public string PassportStatus
    {
        get { return _PassportStatus; }
        set { _PassportStatus = value; }
    }
    DateTime _passportreleaserequestdate = DateTime.Now;

    public DateTime Passportreleaserequestdate
    {
        get { return _passportreleaserequestdate; }
        set { _passportreleaserequestdate = value; }
    }
    DateTime _passportreleasedate = DateTime.Now;

    public DateTime Passportreleasedate
    {
        get { return _passportreleasedate; }
        set { _passportreleasedate = value; }
    }
    DateTime _passportsubmitcutoffdate = DateTime.Now;

    public DateTime Passportsubmitcutoffdate
    {
        get { return _passportsubmitcutoffdate; }
        set { _passportsubmitcutoffdate = value; }
    }
    DateTime _passportsubmiteddate = DateTime.Now;

    public DateTime Passportsubmiteddate
    {
        get { return _passportsubmiteddate; }
        set { _passportsubmiteddate = value; }
    }
    string _PassportRemark = string.Empty;

    public string PassportRemark
    {
        get { return _PassportRemark; }
        set { _PassportRemark = value; }
    }
    string _IsSalaryIncrement = string.Empty;

    public string IsSalaryIncrement
    {
        get { return _IsSalaryIncrement; }
        set { _IsSalaryIncrement = value; }
    }
    Int32 _GetpassID = 0;

    public Int32 GetpassID
    {
        get { return _GetpassID; }
        set { _GetpassID = value; }
    }
    string _outdate = string.Empty;

    public string Outdate
    {
        get { return _outdate; }
        set { _outdate = value; }
    }
    string _indate = string.Empty;

    public string Indate
    {
        get { return _indate; }
        set { _indate = value; }
    }
    string _togo = string.Empty;

    public string Togo
    {
        get { return _togo; }
        set { _togo = value; }
    }
    string _statementgatepass = string.Empty;

    public string Statementgatepass
    {
        get { return _statementgatepass; }
        set { _statementgatepass = value; }
    }
    DateTime _GetPassIssueddate = DateTime.Now;

    public DateTime GetPassIssueddate
    {
        get { return _GetPassIssueddate; }
        set { _GetPassIssueddate = value; }
    }
    Int32 _PassportIssuedId = 0;

    public Int32 PassportIssuedId
    {
        get { return _PassportIssuedId; }
        set { _PassportIssuedId = value; }
    }
    string _decisionrequiredearly = string.Empty;

    public string Decisionrequiredearly
    {
        get { return _decisionrequiredearly; }
        set { _decisionrequiredearly = value; }
    }
    string _filename = string.Empty;

    public string Filename
    {
        get { return _filename; }
        set { _filename = value; }
    }
    string _extention = string.Empty;

    public string Extention
    {
        get { return _extention; }
        set { _extention = value; }
    }

    public decimal TotalSalary
    {
        get
        {
            return _TotalSalary;
        }

        set
        {
            _TotalSalary = value;
        }
    }

    decimal _TotalSalary = decimal.Zero;

}
