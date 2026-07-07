using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class HR_BO_ADD_MASTER 
{
    public HR_BO_ADD_MASTER()
    {

    }

    Int32 _RoomID = 0;
    string _CountryName = string.Empty;

    public string CountryName
    {
        get { return _CountryName; }
        set { _CountryName = value; }
    }
    string _StateName = string.Empty;

    public string StateName
    {
        get { return _StateName; }
        set { _StateName = value; }
    }
    string _CityName = string.Empty;

    public string CityName
    {
        get { return _CityName; }
        set { _CityName = value; }
    }
    Int32 _CountryID = 0;

    public Int32 CountryID
    {
        get { return _CountryID; }
        set { _CountryID = value; }
    }
    Int32 _StateID = 0;

    public Int32 StateID
    {
        get { return _StateID; }
        set { _StateID = value; }
    }
    Int32 _CityID = 0;

    public Int32 CityID
    {
        get { return _CityID; }
        set { _CityID = value; }
    }
    bool _isActive = true;

    public bool IsActive
    {
        get { return _isActive; }
        set { _isActive = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    string _AgencyName = string.Empty;

    public string AgencyName
    {
        get { return _AgencyName; }
        set { _AgencyName = value; }
    }
    string _AgencyAddress = string.Empty;

    public string AgencyAddress
    {
        get { return _AgencyAddress; }
        set { _AgencyAddress = value; }
    }
    string _PhoneNumber = string.Empty;

    public string PhoneNumber
    {
        get { return _PhoneNumber; }
        set { _PhoneNumber = value; }
    }
    string _FaxNumber = string.Empty;

    public string FaxNumber
    {
        get { return _FaxNumber; }
        set { _FaxNumber = value; }
    }
    string _EmailID = string.Empty;

    public string EmailID
    {
        get { return _EmailID; }
        set { _EmailID = value; }
    }
    string _ContactPersonName = string.Empty;

    public string ContactPersonName
    {
        get { return _ContactPersonName; }
        set { _ContactPersonName = value; }
    }
    string _MobileNumber = string.Empty;

    public string MobileNumber
    {
        get { return _MobileNumber; }
        set { _MobileNumber = value; }
    }
    string _WebSite = string.Empty;

    public string WebSite
    {
        get { return _WebSite; }
        set { _WebSite = value; }
    }
    string _SkypeID = string.Empty;

    public string SkypeID
    {
        get { return _SkypeID; }
        set { _SkypeID = value; }
    }
    Int32 _ResponsibileForApplicantDuration = 0;

    public Int32 ResponsibileForApplicantDuration
    {
        get { return _ResponsibileForApplicantDuration; }
        set { _ResponsibileForApplicantDuration = value; }
    }
    DateTime _lastUpdate = DateTime.Now;

    public DateTime LastUpdate
    {
        get { return _lastUpdate; }
        set { _lastUpdate = value; }
    }
    string _DurationType = string.Empty;

    public string DurationType
    {
        get { return _DurationType; }
        set { _DurationType = value; }
    }
    Int32 _AgencyID = 0;

    public Int32 AgencyID
    {
        get { return _AgencyID; }
        set { _AgencyID = value; }
    }
    string _AgencyTermsAndCondition = string.Empty;

    public string AgencyTermsAndCondition
    {
        get { return _AgencyTermsAndCondition; }
        set { _AgencyTermsAndCondition = value; }
    }

    string _VisaStatusChargesCtg = string.Empty;
    string _Payemnt = string.Empty;

    public string Payemnt
    {
        get { return _Payemnt; }
        set { _Payemnt = value; }
    }

    string _ServiceName = string.Empty;

    public string ServiceName
    {
        get { return _ServiceName; }
        set { _ServiceName = value; }
    }
    decimal _AgencyCharges = decimal.Zero;

    public decimal AgencyCharges
    {
        get { return _AgencyCharges; }
        set { _AgencyCharges = value; }
    }
    Int32 _CurrencyId = 0;

    public Int32 CurrencyId
    {
        get { return _CurrencyId; }
        set { _CurrencyId = value; }
    }
    string _Categoryname = string.Empty;

    public string Categoryname
    {
        get { return _Categoryname; }
        set { _Categoryname = value; }
    }
    Int32 _AgreementCgtid = 0;

    public Int32 AgreementCgtid
    {
        get { return _AgreementCgtid; }
        set { _AgreementCgtid = value; }
    }
    string _AgreementDetails = string.Empty;

    public string AgreementDetails
    {
        get { return _AgreementDetails; }
        set { _AgreementDetails = value; }
    }
    DateTime _lastupdatedate = DateTime.Now;

    public DateTime Lastupdatedate
    {
        get { return _lastupdatedate; }
        set { _lastupdatedate = value; }
    }
    string _packagename = string.Empty;

    public string Packagename
    {
        get { return _packagename; }
        set { _packagename = value; }
    }
    Int32 _tempEmpid = 0;

    public Int32 TempEmpid
    {
        get { return _tempEmpid; }
        set { _tempEmpid = value; }
    }
    Int32 _SalaryPackgId = 0;

    public Int32 SalaryPackgId
    {
        get { return _SalaryPackgId; }
        set { _SalaryPackgId = value; }
    }
    decimal _Value = decimal.Zero;

    public decimal Value
    {
        get { return _Value; }
        set { _Value = value; }
    }
    string _EmpName = string.Empty;

    public string EmpName
    {
        get { return _EmpName; }
        set { _EmpName = value; }
    }
    Int32 _desid = 0;

    public Int32 Desid
    {
        get { return _desid; }
        set { _desid = value; }
    }
    Int32 _cstatusid = 0;

    public Int32 Cstatusid
    {
        get { return _cstatusid; }
        set { _cstatusid = value; }
    }
    string _PassportNumber = string.Empty;

    public string PassportNumber
    {
        get { return _PassportNumber; }
        set { _PassportNumber = value; }
    }
    Int32 _Cityid = 0;

    public Int32 Cityid
    {
        get { return _Cityid; }
        set { _Cityid = value; }
    }
    string _ApplicantStatus = string.Empty;

    public string ApplicantStatus
    {
        get { return _ApplicantStatus; }
        set { _ApplicantStatus = value; }
    }
    string _RecupmentType = string.Empty;

    public string RecupmentType
    {
        get { return _RecupmentType; }
        set { _RecupmentType = value; }
    }
    Int32 _VisaApplicationTypeID = 0;

    public Int32 VisaApplicationTypeID
    {
        get { return _VisaApplicationTypeID; }
        set { _VisaApplicationTypeID = value; }
    }
    DateTime _VisaApplicationProcessingDatetime = DateTime.Now;

    public DateTime VisaApplicationProcessingDatetime
    {
        get { return _VisaApplicationProcessingDatetime; }
        set { _VisaApplicationProcessingDatetime = value; }
    }
    string _VisaNumber = string.Empty;

    public string VisaNumber
    {
        get { return _VisaNumber; }
        set { _VisaNumber = value; }
    }
    DateTime _VisaApplicationReceivedDatetime = DateTime.Now;

    public DateTime VisaApplicationReceivedDatetime
    {
        get { return _VisaApplicationReceivedDatetime; }
        set { _VisaApplicationReceivedDatetime = value; }
    }
    DateTime _IssuingDateofVisa = DateTime.Now;

    public DateTime IssuingDateofVisa
    {
        get { return _IssuingDateofVisa; }
        set { _IssuingDateofVisa = value; }
    }
    string _IssuedUsername = string.Empty;

    public string IssuedUsername
    {
        get { return _IssuedUsername; }
        set { _IssuedUsername = value; }
    }
    Int32 _VsaAttTypeID = 0;

    public Int32 VsaAttTypeID
    {
        get { return _VsaAttTypeID; }
        set { _VsaAttTypeID = value; }
    }
    DateTime _VsaAttDatetime = DateTime.Now;

    public DateTime VsaAttDatetime
    {
        get { return _VsaAttDatetime; }
        set { _VsaAttDatetime = value; }
    }
    string _ISVsaAttCompanyPaid = string.Empty;

    public string ISVsaAttCompanyPaid
    {
        get { return _ISVsaAttCompanyPaid; }
        set { _ISVsaAttCompanyPaid = value; }
    }
    string _IsTckProviedbyCompany = string.Empty;

    public string IsTckProviedbyCompany
    {
        get { return _IsTckProviedbyCompany; }
        set { _IsTckProviedbyCompany = value; }
    }
    DateTime _IsApplicationInhouseDate = DateTime.Now;

    public DateTime IsApplicationInhouseDate
    {
        get { return _IsApplicationInhouseDate; }
        set { _IsApplicationInhouseDate = value; }
    }
    DateTime _TicketBookingDate = DateTime.Now;

    public DateTime TicketBookingDate
    {
        get { return _TicketBookingDate; }
        set { _TicketBookingDate = value; }
    }
    string _TicketBookedbyWhome = string.Empty;

    public string TicketBookedbyWhome
    {
        get { return _TicketBookedbyWhome; }
        set { _TicketBookedbyWhome = value; }
    }
    string _IsHRDiscussedCompanyPolicy = string.Empty;

    public string IsHRDiscussedCompanyPolicy
    {
        get { return _IsHRDiscussedCompanyPolicy; }
        set { _IsHRDiscussedCompanyPolicy = value; }
    }
    DateTime _IsBeneficeryUpdatedDatetime = DateTime.Now;

    public DateTime IsBeneficeryUpdatedDatetime
    {
        get { return _IsBeneficeryUpdatedDatetime; }
        set { _IsBeneficeryUpdatedDatetime = value; }
    }
    string _IsBeneficery = string.Empty;

    public string IsBeneficery
    {
        get { return _IsBeneficery; }
        set { _IsBeneficery = value; }
    }
    string _IsApplicationRequiredVisaStamping = string.Empty;

    public string IsApplicationRequiredVisaStamping
    {
        get { return _IsApplicationRequiredVisaStamping; }
        set { _IsApplicationRequiredVisaStamping = value; }
    }
    string _ApplicantVisaStempingAuthorizedbyWhome = string.Empty;

    public string ApplicantVisaStempingAuthorizedbyWhome
    {
        get { return _ApplicantVisaStempingAuthorizedbyWhome; }
        set { _ApplicantVisaStempingAuthorizedbyWhome = value; }
    }
    string _StempingComment = string.Empty;

    public string StempingComment
    {
        get { return _StempingComment; }
        set { _StempingComment = value; }
    }
    DateTime _ApplicantVisaStempingDatetime = DateTime.Now;

    public DateTime ApplicantVisaStempingDatetime
    {
        get { return _ApplicantVisaStempingDatetime; }
        set { _ApplicantVisaStempingDatetime = value; }
    }
    string _LastUpdateUserName = string.Empty;

    public string LastUpdateUserName
    {
        get { return _LastUpdateUserName; }
        set { _LastUpdateUserName = value; }
    }
    string _ApplicantTermsAndCondition = string.Empty;

    public string ApplicantTermsAndCondition
    {
        get { return _ApplicantTermsAndCondition; }
        set { _ApplicantTermsAndCondition = value; }
    }
    Int32 _cid = 0;

    public Int32 Cid
    {
        get { return _cid; }
        set { _cid = value; }
    }
    string _designationname = string.Empty;

    public string Designationname
    {
        get { return _designationname; }
        set { _designationname = value; }
    }

    string _ApplicantCurrentStatus = string.Empty;

    public string ApplicantCurrentStatus
    {
        get { return _ApplicantCurrentStatus; }
        set { _ApplicantCurrentStatus = value; }
    }
    string _REFERENCENAME = string.Empty;

    public string REFERENCENAME
    {
        get { return _REFERENCENAME; }
        set { _REFERENCENAME = value; }
    }
    string _ApplicantExpenceCategoryname = string.Empty;

    public string ApplicantExpenceCategoryname
    {
        get { return _ApplicantExpenceCategoryname; }
        set { _ApplicantExpenceCategoryname = value; }
    }
    Int32 _ApplicatantExpenceCatID = 0;

    public Int32 ApplicatantExpenceCatID
    {
        get { return _ApplicatantExpenceCatID; }
        set { _ApplicatantExpenceCatID = value; }
    }

    Int32 _AppExpId = 0;

    public Int32 AppExpId
    {
        get { return _AppExpId; }
        set { _AppExpId = value; }
    }
    string _companyName = string.Empty;

    public string CompanyName
    {
        get { return _companyName; }
        set { _companyName = value; }
    }
    string _brandname = string.Empty;

    public string Brandname
    {
        get { return _brandname; }
        set { _brandname = value; }
    }
    string _CompanyAddress = string.Empty;

    public string CompanyAddress
    {
        get { return _CompanyAddress; }
        set { _CompanyAddress = value; }
    }
    string _buyername = string.Empty;

    public string Buyername
    {
        get { return _buyername; }
        set { _buyername = value; }
    }
    Int32 _companyid = 0;

    public Int32 Companyid
    {
        get { return _companyid; }
        set { _companyid = value; }
    }
    string _factoryname = string.Empty;

    public string Factoryname
    {
        get { return _factoryname; }
        set { _factoryname = value; }
    }
    Int32 _brandid = 0;

    public Int32 Brandid
    {
        get { return _brandid; }
        set { _brandid = value; }
    }

    string _allocationusername = string.Empty;
    
    public string Allocationusername
    {
        get { return _allocationusername; }
        set { _allocationusername = value; }
    }

    Int32 _VsaAttID = 0;

    public Int32 VsaAttID
    {
        get { return _VsaAttID; }
        set { _VsaAttID = value; }
    }

    string _ApplicantVisaAttCopySendBy = string.Empty;

    public string ApplicantVisaAttCopySendBy
    {
        get { return _ApplicantVisaAttCopySendBy; }
        set { _ApplicantVisaAttCopySendBy = value; }
    }
    string _TicketNumber = string.Empty;

    public string TicketNumber
    {
        get { return _TicketNumber; }
        set { _TicketNumber = value; }
    }
    string _FlightName = string.Empty;

    public string FlightName
    {
        get { return _FlightName; }
        set { _FlightName = value; }
    }
    string _BeneficiaryName = string.Empty;

    public string BeneficiaryName
    {
        get { return _BeneficiaryName; }
        set { _BeneficiaryName = value; }
    }

    string _Location = string.Empty;

    public string Location
    {
        get { return _Location; }
        set { _Location = value; }
    }
    string _MainLocation = string.Empty;

    public string MainLocation
    {
        get { return _MainLocation; }
        set { _MainLocation = value; }
    }
    Int32 _locationid = 0;

    public Int32 Locationid
    {
        get { return _locationid; }
        set { _locationid = value; }
    }
    Int32 _sublocatinid = 0;

    public Int32 Sublocatinid
    {
        get { return _sublocatinid; }
        set { _sublocatinid = value; }
    }
    Int32 _locationtypeid = 0;

    public Int32 Locationtypeid
    {
        get { return _locationtypeid; }
        set { _locationtypeid = value; }
    }
    Int32 _Capacity = 0;

    public Int32 Capacity
    {
        get { return _Capacity; }
        set { _Capacity = value; }
    }
    Int32 _EmpId = 0;

    public Int32 EmpId
    {
        get { return _EmpId; }
        set { _EmpId = value; }
    }

    string _sublocation = string.Empty;

    public string Sublocation
    {
        get { return _sublocation; }
        set { _sublocation = value; }
    }
    Int32 _VisaAppliedDesi = 0;

    public Int32 VisaAppliedDesi
    {
        get { return _VisaAppliedDesi; }
        set { _VisaAppliedDesi = value; }
    }
    Int32 _VisaAppliedFcyid = 0;

    public Int32 VisaAppliedFcyid
    {
        get { return _VisaAppliedFcyid; }
        set { _VisaAppliedFcyid = value; }
    }
    Int32 _RequiredDays = 0;

    public Int32 RequiredDays
    {
        get { return _RequiredDays; }
        set { _RequiredDays = value; }
    }
    string _comment = string.Empty;

    public string Comment
    {
        get { return _comment; }
        set { _comment = value; }
    }

    string _Gender = string.Empty;

    public string Gender
    {
        get { return _Gender; }
        set { _Gender = value; }
    }
    string _BeneficerContactNo = string.Empty;

    public string BeneficerContactNo
    {
        get { return _BeneficerContactNo; }
        set { _BeneficerContactNo = value; }
    }
    string _IsImmigratioin = string.Empty;

    public string IsImmigratioin
    {
        get { return _IsImmigratioin; }
        set { _IsImmigratioin = value; }
    }
    decimal _Amount = decimal.Zero;

    public decimal Amount
    {
        get { return _Amount; }
        set { _Amount = value; }
    }

    DateTime _ApplicantApproxDate = DateTime.Now;

    public DateTime ApplicantApproxDate
    {
        get { return _ApplicantApproxDate; }
        set { _ApplicantApproxDate = value; }
    }
    string _ApplicantTicketStatus = string.Empty;

    public string ApplicantTicketStatus
    {
        get { return _ApplicantTicketStatus; }
        set { _ApplicantTicketStatus = value; }
    }
    string _FlightNumber = string.Empty;

    public string FlightNumber
    {
        get { return _FlightNumber; }
        set { _FlightNumber = value; }
    }
    string _Remark = string.Empty;

    public string Remark
    {
        get { return _Remark; }
        set { _Remark = value; }
    }
    string _IsCompanyProvidedFoodAllowance = string.Empty;

    public string IsCompanyProvidedFoodAllowance
    {
        get { return _IsCompanyProvidedFoodAllowance; }
        set { _IsCompanyProvidedFoodAllowance = value; }
    }
    string _IsCompanyProviedAccomodatio = string.Empty;

    public string IsCompanyProviedAccomodatio
    {
        get { return _IsCompanyProviedAccomodatio; }
        set { _IsCompanyProviedAccomodatio = value; }
    }

    Int32 _timecategoryid = 0;

    public Int32 Timecategoryid
    {
        get { return _timecategoryid; }
        set { _timecategoryid = value; }
    }
    DateTime _entrydatetime = DateTime.Now;
    DateTime _dateofbooking = DateTime.Now;

    public DateTime Entrydatetime
    {
        get { return _entrydatetime; }
        set { _entrydatetime = value; }
    }
    string _startinghours = string.Empty;

    public string Startinghours
    {
        get { return _startinghours; }
        set { _startinghours = value; }
    }
    string _startingminuts = string.Empty;

    public string Startingminuts
    {
        get { return _startingminuts; }
        set { _startingminuts = value; }
    }
    string _endinghours = string.Empty;

    public string Endinghours
    {
        get { return _endinghours; }
        set { _endinghours = value; }
    }
    string _endingminuts = string.Empty;

    public string Endingminuts
    {
        get { return _endingminuts; }
        set { _endingminuts = value; }
    }

    string _PinCode = string.Empty;

    public string PinCode
    {
        get { return _PinCode; }
        set { _PinCode = value; }
    }
    string _ExperienceType = string.Empty;

    public string ExperienceType
    {
        get { return _ExperienceType; }
        set { _ExperienceType = value; }
    }
    string _Experiencename = string.Empty;

    public string Experiencename
    {
        get { return _Experiencename; }
        set { _Experiencename = value; }
    }
    string _TicketBookingType = string.Empty;

    public string TicketBookingType
    {
        get { return _TicketBookingType; }
        set { _TicketBookingType = value; }
    }
    DateTime _DepartureFrom = DateTime.Now;

    public DateTime DepartureFrom
    {
        get { return _DepartureFrom; }
        set { _DepartureFrom = value; }
    }
    DateTime _DepartureTo = DateTime.Now;

    public DateTime DepartureTo
    {
        get { return _DepartureTo; }
        set { _DepartureTo = value; }
    }
    DateTime _ArrivalFrom = DateTime.Now;

    public DateTime ArrivalFrom
    {
        get { return _ArrivalFrom; }
        set { _ArrivalFrom = value; }
    }
    DateTime _ArrivalTo = DateTime.Now;

    public DateTime ArrivalTo
    {
        get { return _ArrivalTo; }
        set { _ArrivalTo = value; }
    }
    decimal _TicketAmount = decimal.Zero;

    public decimal TicketAmount
    {
        get { return _TicketAmount; }
        set { _TicketAmount = value; }
    }
    string _AgentName = string.Empty;

    public string AgentName
    {
        get { return _AgentName; }
        set { _AgentName = value; }
    }
    Int32 _VacationID = 0;

    public Int32 VacationID
    {
        get { return _VacationID; }
        set { _VacationID = value; }
    }
    Int32 _ApplicantMainCtgID = 0;

    public Int32 ApplicantMainCtgID
    {
        get { return _ApplicantMainCtgID; }
        set { _ApplicantMainCtgID = value; }
    }

    string _DepartureNameFrom = string.Empty;

    public string DepartureNameFrom
    {
        get { return _DepartureNameFrom; }
        set { _DepartureNameFrom = value; }
    }
    string _DepartureNameto = string.Empty;

    public string DepartureNameto
    {
        get { return _DepartureNameto; }
        set { _DepartureNameto = value; }
    }
    string _ArrivalNameFrom = string.Empty;

    public string ArrivalNameFrom
    {
        get { return _ArrivalNameFrom; }
        set { _ArrivalNameFrom = value; }
    }
    string _ArrivalNameto = string.Empty;

    public string ArrivalNameto
    {
        get { return _ArrivalNameto; }
        set { _ArrivalNameto = value; }
    }
    string _Isattachment = string.Empty;

    public string Isattachment
    {
        get { return _Isattachment; }
        set { _Isattachment = value; }
    }
    string _filename = string.Empty;

    public string Filename
    {
        get { return _filename; }
        set { _filename = value; }
    }
    string _extension = string.Empty;

    public string Extension
    {
        get { return _extension; }
        set { _extension = value; }
    }
    string _sendingtype = string.Empty;

    public string Sendingtype
    {
        get { return _sendingtype; }
        set { _sendingtype = value; }
    }
    string _sendingref = string.Empty;

    public string Sendingref
    {
        get { return _sendingref; }
        set { _sendingref = value; }
    }
    string _sendingdate = string.Empty;

    public string Sendingdate
    {
        get { return _sendingdate; }
        set { _sendingdate = value; }
    }
    string _Operationname = string.Empty;

    public string Operationname
    {
        get { return _Operationname; }
        set { _Operationname = value; }
    }
    string _ticketstatus = string.Empty;

    public string Ticketstatus
    {
        get { return _ticketstatus; }
        set { _ticketstatus = value; }
    }

    public string Paymentcode
    {
        get
        {
            return _paymentcode;
        }

        set
        {
            _paymentcode = value;
        }
    }

    public int RoomID
    {
        get
        {
            return _RoomID;
        }

        set
        {
            _RoomID = value;
        }
    }

    public string RoomNumber
    {
        get
        {
            return _RoomNumber;
        }

        set
        {
            _RoomNumber = value;
        }
    }

    public string VisaStatusChargesCtg
    {
        get
        {
            return _VisaStatusChargesCtg;
        }

        set
        {
            _VisaStatusChargesCtg = value;
        }
    }

    public DateTime Dateofbooking
    {
        get
        {
            return _dateofbooking;
        }

        set
        {
            _dateofbooking = value;
        }
    }

    string _RoomNumber = string.Empty;
    string _paymentcode = string.Empty;
}

