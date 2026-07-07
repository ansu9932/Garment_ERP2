using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class HR_BAL_ADD_MASTER
{
    public HR_BAL_ADD_MASTER()
    {

    }

    BAL_GetPara ObjPara = new BAL_GetPara();
    public void Insert_AgencyExpence(string _mode, Int32 _AgencyID, Int32 _AgencyFeeID, Int32 _TempEmpID, Int32 _Empid, decimal _paidpercentage, Int32 _Rid)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AGENCYID", _AgencyID);
        Para[2] = ObjPara.GetPara("@AgencyProfileExpen",_AgencyFeeID);
        Para[3] = ObjPara.GetPara("@tempempid", _TempEmpID);
        Para[4] = ObjPara.GetPara("@empid", _Empid);
        Para[5] = ObjPara.GetPara("@PaidPercentage", _paidpercentage);
        Para[6] = ObjPara.GetPara("@regid", _Rid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    
    public void Insert_DesignationwiseOperation(string _mode, HR_BO_ADD_MASTER obj)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@operationname", obj.Operationname);
        Para[2] = ObjPara.GetPara("@desid", obj.Desid);
        Para[3] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[4] = ObjPara.GetPara("@isactive", obj.IsActive);
        Para[5] = ObjPara.GetPara("@regid", obj.Regid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails1", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_DesignationWiseExp(string _mode, HR_BO_ADD_MASTER obj)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@name", obj.Experiencename);
        Para[2] = ObjPara.GetPara("@desid", obj.Desid);
        Para[3] = ObjPara.GetPara("@regid", obj.Regid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void updateempid(string _mode, Int32 _empid, Int32 _empid1)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empid", _empid);
        Para[2] = ObjPara.GetPara("@empid1", _empid1);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void InsertInsuranceCompanyProfile(string _mode, HR_BO_ADD_MASTER obj)
    {
        SqlParameter[] Para = new SqlParameter[12];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@insurancecompanyname", obj.AgencyName);
        Para[2] = ObjPara.GetPara("@datetime", obj.Datetime);
        Para[3] = ObjPara.GetPara("@emailid", obj.EmailID);
        Para[4] = ObjPara.GetPara("@mobileno", obj.MobileNumber);
        Para[5] = ObjPara.GetPara("@contactpersonname", obj.ContactPersonName);
        Para[6] = ObjPara.GetPara("@isactive", obj.IsActive);
        Para[7] = ObjPara.GetPara("@regid", obj.Regid);
        Para[8] = ObjPara.GetPara("@countryid", obj.CountryID);
        Para[9] = ObjPara.GetPara("@website", obj.WebSite);
        Para[10] = ObjPara.GetPara("@faxnumber", obj.FaxNumber);
        Para[11] = ObjPara.GetPara("@address", obj.AgencyAddress);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetInsuranceProfile(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetVisaUnderProcessingHistry(string _mode,Int32 _ApplicantID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempempid", _ApplicantID);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GETPETTYCASHsubCATEGORYID(string _mode, Int32 _CategoryID, string _subcategoryname)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@CATEGORYID", _CategoryID);
        Para[2] = ObjPara.GetPara("@SUBCATEGORYNAME", _subcategoryname);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GETPETTYCASHCATEGORYID(string _mode, string _Categoryname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@CATEGORYNAME", _Categoryname);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDesignationwiseExperiencenamebyid(string _mode, Int32 _Desid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@desid", _Desid);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable CHECKPinNumber_UGFPettyCash(string _mode, string _PinCode)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@pincode", _PinCode);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void InsertPinNumber_UGFPettyCash(string _mode, HR_BO_ADD_MASTER obj)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@pincode", obj.PinCode);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_TimeScheduler(string _mode, HR_BO_ADD_MASTER obj)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@timecategoryid", obj.Timecategoryid);
        Para[2] = ObjPara.GetPara("@entrydatetime", DateTime.Now);
        Para[3] = ObjPara.GetPara("@startinghours", obj.Startinghours);
        Para[4] = ObjPara.GetPara("@startingminuts", obj.Startingminuts);
        Para[5] = ObjPara.GetPara("@endinghours", obj.Endinghours);
        Para[6] = ObjPara.GetPara("@endingminuts", obj.Endingminuts);
        Para[7] = ObjPara.GetPara("@regid", obj.Regid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    //GetBrandProfilebycompanyid
    //Insert_DisiplinarySubject
    public DataTable bind_username(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);



        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable SearchEmployeeSection(string _mode,string _sectionname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@sectionname", _sectionname);



        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_IU_EmployeeReport", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetUsernameAndPasswordbyRegid(string _mode, string _uname, string pawd)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@username", _uname);
        Para[2] = ObjPara.GetPara("@password", pawd);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_DisiplinarySubject(string _mode, string _Subject, Int32 _userid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@subjectname", _Subject);
        Para[2] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[3] = ObjPara.GetPara("@regid", _userid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_CompanyPolicy(string _mode, string _Details, Int32 _userid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@details", _Details);
        Para[2] = ObjPara.GetPara("@datetime", DateTime.Now);
        Para[3] = ObjPara.GetPara("@regid", _userid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_ApplicantArrivalProcess_TOBEARRIVAL(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@ApplicantTicketStatus", objmaster.ApplicantTicketStatus);
        Para[6] = ObjPara.GetPara("@ApplicantArrivalApproxDate", objmaster.ApplicantApproxDate);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_ApplicantArrivalProcess(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@ApplicantTicketStatus", objmaster.ApplicantTicketStatus);
        Para[6] = ObjPara.GetPara("@ApplicantArrivalApproxDate", objmaster.ApplicantApproxDate);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_VsaAttestationHistry(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[2] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@requiredDays", objmaster.RequiredDays);
        Para[6] = ObjPara.GetPara("@comment", objmaster.Comment);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_AccomodationEmployee(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[2] = ObjPara.GetPara("@empid", objmaster.EmpId);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@sublocationid", objmaster.Sublocatinid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Beneficiary(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[2] = ObjPara.GetPara("@empid", objmaster.EmpId);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@BeneficiaryName", objmaster.BeneficiaryName);
        Para[6] = ObjPara.GetPara("@BeneficiaryContactNo", objmaster.BeneficerContactNo);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetDetailsOfAccomodation(string _mode,Int32 _SublocationID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@sublocationid", _SublocationID);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetLocationwithCapacitybyMainLocationID1(string _mode, Int32 _locationid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@locationid", _locationid);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetLocationwithCapacitybyMainLocationID(string _mode, Int32 _locationid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@locationid", _locationid);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetMainCtgList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_UserWiseAllocation(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[2] = ObjPara.GetPara("@brandid", objmaster.Brandid);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@allocatedusername", objmaster.Allocationusername);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_MainLocation(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@locationname", objmaster.MainLocation);
        Para[2] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@locationtype", objmaster.Locationtypeid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void InsertAccomodationRoom(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@sublocationid", objmaster.Sublocatinid);
        Para[2] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@Capacity", objmaster.Capacity);
        Para[6] = ObjPara.GetPara("@RoomNumber", objmaster.RoomNumber);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_SubLocation(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@locationid", objmaster.Locationid);
        Para[2] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@Capacity", objmaster.Capacity);
        Para[6] = ObjPara.GetPara("@SubLocation", objmaster.Sublocation);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getbrandnameandseasonbind(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("IU_ValidationSP", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable GetUserWiseBrandListbyregid(string _mode, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", _regid);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetBrandProfilebycompanyid(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@companyid", objmaster.Companyid);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_FactoryProfile(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@factoryname", objmaster.Factoryname);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetUserWiseBrandListbyregid1(string _mode, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", _regid);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetCompanyList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);


        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_BrandProfil(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@companyname", objmaster.CompanyName);
        Para[2] = ObjPara.GetPara("@BRANDNAME", objmaster.Brandname);
        Para[3] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[4] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[6] = ObjPara.GetPara("@city", objmaster.CityName);
        Para[7] = ObjPara.GetPara("@country", objmaster.CountryName);
        Para[8] = ObjPara.GetPara("@companyid", objmaster.Companyid);
        Para[9] = ObjPara.GetPara("@buyername", objmaster.Buyername);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_CompanyProfil(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@companyname", objmaster.CompanyName);
        Para[2] = ObjPara.GetPara("@address", objmaster.CompanyAddress);
        Para[3] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[4] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[6] = ObjPara.GetPara("@cityID", objmaster.CityID);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_VisaApplicationExpencebyCategorywise(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ApplicatantExpenceCatID", objmaster.ApplicatantExpenceCatID);
        Para[2] = ObjPara.GetPara("@Amount", objmaster.Value);
        Para[3] = ObjPara.GetPara("@CurrencyID", objmaster.CurrencyId);
        Para[4] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[5] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[6] = ObjPara.GetPara("@paymentmode", objmaster.Paymentcode);



        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void InsertVisaProcessHistry(string _mode, Int32 _tempempid, string visatype, string _CoMMENT, Int32 _RegID)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@visatype", visatype);
        Para[3] = ObjPara.GetPara("@remark", _CoMMENT);
        Para[4] = ObjPara.GetPara("@regid", _RegID);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UPDATEvisanumberApplicationstatusfroApplicand11(string _mode, Int32 _tempempid, string _visanumber, DateTime _visaexpiredate, DateTime _visaissueddate, DateTime _visareceiveddate, string _username, string _CoMMENT)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@VisaNumber", _visanumber);
        Para[3] = ObjPara.GetPara("@VisaExpireDate", _visaexpiredate);
        Para[4] = ObjPara.GetPara("@VisaIssuedDate", _visaissueddate);
        Para[5] = ObjPara.GetPara("@VisaReceivedDate", _visareceiveddate);
        Para[6] = ObjPara.GetPara("@VisaDetailsUpdatebywhom", _username);
        Para[7] = ObjPara.GetPara("@VisaReceivedComment", _CoMMENT);


        try
        {
            dal.IUD("HR_IU_EmployeeReport", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UPDATEvisanumberApplicationstatusfroApplicand1(string _mode, Int32 _tempempid, string _visanumber, DateTime _visaexpiredate, DateTime _visaissueddate, DateTime _visareceiveddate, string _username, string _CoMMENT)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@VisaNumber", _visanumber);
        Para[3] = ObjPara.GetPara("@VisaExpireDate", _visaexpiredate);
        Para[4] = ObjPara.GetPara("@VisaIssuedDate", _visaissueddate);
        Para[5] = ObjPara.GetPara("@VisaReceivedDate", _visareceiveddate);
        Para[6] = ObjPara.GetPara("@VisaDetailsUpdatebywhom", _username);
        Para[7] = ObjPara.GetPara("@VisaReceivedComment", _CoMMENT);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UPDATEvisanumberApplicationstatusfroApplicand(string _mode, Int32 _tempempid, string _visanumber, DateTime _visaexpiredate)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@VisaNumber", _visanumber);
        Para[3] = ObjPara.GetPara("@VisaExpireDate", _visaexpiredate);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateTicketDetailsbyempid(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpID", _empid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UpdateTicketDetailsbytempempid(string _mode, Int32 _tempempid, DateTime _ticketbookingdate, string _TicketBookedbyWhome, string _IsTckProviedbyCompany)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@TicketBookingDate", _ticketbookingdate);
        Para[3] = ObjPara.GetPara("@TicketBookedbyWhome", _TicketBookedbyWhome);
        Para[4] = ObjPara.GetPara("@IsTckProviedbyCompany", _IsTckProviedbyCompany);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateBeneficiaryListEmpid(string _mode, Int32 _EmpID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpID", _EmpID);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateVsaAttest(string _mode, Int32 _tempempid, string _ISVsaAttCompanyPaid, Int32 _VsaAttTypeID, DateTime _VsaAttDatetime, string _VisaAttesEmailRef)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@ISVsaAttCompanyPaid", _ISVsaAttCompanyPaid);
        Para[3] = ObjPara.GetPara("@VsaAttTypeID", _VsaAttTypeID);
        Para[4] = ObjPara.GetPara("@VsaAttDatetime", _VsaAttDatetime);
        Para[5] = ObjPara.GetPara("@VisaAttesEmailRef", _VisaAttesEmailRef);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateVisaApplicationExpence(string _mode, Int32 _tempempid, DateTime _VisaApplicationProcessingDatetime, Int32 _VisaApplicationTypeID, string _ApplicantVisaProcessbywhom)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@VisaApplicationProcessingDatetime", _VisaApplicationProcessingDatetime);
        Para[3] = ObjPara.GetPara("@VisaApplicationTypeID", _VisaApplicationTypeID);
        Para[4] = ObjPara.GetPara("@ApplicantVisaProcessbywhom", _ApplicantVisaProcessbywhom);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UpdateSalaryProfile(string _mode, Int32 _tempempid, Int32 _SalaryPackID, decimal _Value)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@SalaryPackgID", _SalaryPackID);
        Para[3] = ObjPara.GetPara("@value", _Value);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void UPDATEDESIGNATION(string _mode, Int32 _tempempid, Int32 _Desid, Int32 _Opid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@desid", _Desid);
        Para[3] = ObjPara.GetPara("@opid", _Opid);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void UPdateAgencyExpenceTempEmpID(string _mode, Int32 _tempempid, Int32 _REGID,Int32 _AgencyID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@regid", _REGID);
        Para[3] = ObjPara.GetPara("@AGENCYID", _AgencyID);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails11", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    
    public void UpdateSalaryPackageTempEmpID(string _mode, Int32 _tempempid, Int32 _REGID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@regid", _REGID);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_VisaApplicantCategory(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@CategoryName", objmaster.ApplicantExpenceCategoryname);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@ApplicantMainCtgID", objmaster.ApplicantMainCtgID);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_CurrentStatus(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@CurrentStatus", objmaster.ApplicantCurrentStatus);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetCategroyWiseDesignation(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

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

    public DataTable GetDesignationwiseOperationlistbyid(string _mode, Int32 _cid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@desid", _cid);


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

    public DataTable GetDesignationListbycid(string _mode, Int32 _cid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@cid", _cid);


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
    public DataTable GetCurrentStatusList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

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
    public DataTable UpdateVisaApplicationStatusfoUpdateVisaApplicationStatusforApplicandOnlyNoVisaProcessrApplicand(string _mode, Int32 _tempempid, string _USERNAME, string _APPLICANTSTATUS)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@ApplicantVisaApplicationAuthorizationbywhom", _USERNAME);
        Para[3] = ObjPara.GetPara("@ApplicantStatus", _APPLICANTSTATUS);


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
    public DataTable UpdateVisaApplicationStatusforApplicand(string _mode, Int32 _tempempid, string _USERNAME, string _APPLICANTSTATUS)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _tempempid);
        Para[2] = ObjPara.GetPara("@ApplicantVisaApplicationAuthorizationbywhom", _USERNAME);
        Para[3] = ObjPara.GetPara("@ApplicantStatus", _APPLICANTSTATUS);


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

    public DataTable GetApplicantVisaCategoryList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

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

    public DataTable GetApplicantExpenceValuationlistbyMainCtgID(string _mode, Int32 _MainCtgID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@ApplicatantExpenceCatID", _MainCtgID);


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

    public DataTable getApplicatinDetails_InhousebyApplicantID(string _mode, Int32 _ApplicantID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", _ApplicantID);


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
    //UPDATEDESIGNATION
    public DataTable GetApplicantCtglistbyID(string _mode, Int32 _ApplicantID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempempid", _ApplicantID);


        try
        {
            dt = dal.GetTable("HR_IU_AgencyProfile", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable GetEmployeeStatusOkToStampingOnly(string _mode)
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

    public DataTable SearchbyApplicantgetApplicatinDetails_Inhouse(string _mode, string _ApplicantName)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@empname", _ApplicantName);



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

    public DataTable getApplicatinDetails_InhouseoNLYnOVISAPROCESS(string _mode)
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

    public DataTable VisaStampingRejectList(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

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
    public DataTable getempRecurpmentDetails(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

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
    public DataTable GetSalaryPackageProfile(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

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

    public void Insert_SalaryPackageProfile(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@PackageName", objmaster.Packagename);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_SalaryPackage(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@SalaryPackgID", objmaster.SalaryPackgId);
        Para[3] = ObjPara.GetPara("@Value", objmaster.Value);
        Para[4] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[6] = ObjPara.GetPara("@regid", objmaster.Regid);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_Designation(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@cid", objmaster.Cid);
        Para[2] = ObjPara.GetPara("@DesignationName", objmaster.Designationname);
        Para[3] = ObjPara.GetPara("@Isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@Datetime", objmaster.Datetime);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_CategorywiseDesgnation(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@Categoryname", objmaster.Categoryname);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@Datetime", objmaster.Datetime);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_PayemntList(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@PaymentType", objmaster.Payemnt);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@AgencyID", objmaster.AgencyID);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_AgencyFee(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AgencyFeeType", objmaster.ServiceName);
        Para[2] = ObjPara.GetPara("@AgencyFee", objmaster.AgencyCharges);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[5] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[6] = ObjPara.GetPara("@AgencyID", objmaster.AgencyID);
        Para[7] = ObjPara.GetPara("@CurrencyID", objmaster.CurrencyId);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_AgencyPayment(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@TermsAndConditionName", objmaster.AgencyTermsAndCondition);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@AgencyID", objmaster.AgencyID);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_EmpRecurmentProcess(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[42];
        DAL dal = new DAL();

        Para[0] = ObjPara.GetPara("@mode", _mode);

        Para[1] = ObjPara.GetPara("@EmpName", objmaster.EmpName);
        Para[2] = ObjPara.GetPara("@desid", objmaster.Desid);
        Para[3] = ObjPara.GetPara("@cstatusid", objmaster.Cstatusid);
        Para[4] = ObjPara.GetPara("@PassportNumber", objmaster.PassportNumber);
        Para[5] = ObjPara.GetPara("@Cityid", objmaster.CityID);
        Para[6] = ObjPara.GetPara("@ApplicantStatus", objmaster.ApplicantStatus);

        Para[7] = ObjPara.GetPara("@AGENCYID", objmaster.AgencyID);
        Para[8] = ObjPara.GetPara("@RecupmentType", objmaster.RecupmentType);
        Para[9] = ObjPara.GetPara("@VisaApplicationTypeID", objmaster.VisaApplicationTypeID);
        Para[10] = ObjPara.GetPara("@VisaApplicationProcessingDatetime", objmaster.VisaApplicationProcessingDatetime);
        Para[11] = ObjPara.GetPara("@VisaNumber", objmaster.VisaNumber);
        Para[12] = ObjPara.GetPara("@VisaApplicationReceivedDatetime", objmaster.VisaApplicationReceivedDatetime);

        Para[13] = ObjPara.GetPara("@IssuingDateofVisa", objmaster.IssuingDateofVisa);
        Para[14] = ObjPara.GetPara("@IssuedUsername", objmaster.IssuedUsername);
        Para[15] = ObjPara.GetPara("@VsaAttTypeID", objmaster.VsaAttTypeID);
        Para[16] = ObjPara.GetPara("@VsaAttDatetime", objmaster.VsaAttDatetime);
        Para[17] = ObjPara.GetPara("@ISVsaAttCompanyPaid", objmaster.ISVsaAttCompanyPaid);
        Para[18] = ObjPara.GetPara("@IsTckProviedbyCompany", objmaster.IsTckProviedbyCompany);
        Para[19] = ObjPara.GetPara("@IsApplicationInhouseDate", objmaster.IsApplicationInhouseDate);
        Para[20] = ObjPara.GetPara("@TicketBookingDate", objmaster.TicketBookingDate);
        Para[21] = ObjPara.GetPara("@TicketBookedbyWhome", objmaster.TicketBookedbyWhome);
        Para[22] = ObjPara.GetPara("@IsHRDiscussedCompanyPolicy", objmaster.IsHRDiscussedCompanyPolicy);
        Para[23] = ObjPara.GetPara("@IsBeneficeryUpdatedDatetime", objmaster.IsBeneficeryUpdatedDatetime);
        Para[24] = ObjPara.GetPara("@IsBeneficery", objmaster.IsBeneficery);

        Para[25] = ObjPara.GetPara("@IsApplicationRequiredVisaStamping", objmaster.IsApplicationRequiredVisaStamping);
        Para[26] = ObjPara.GetPara("@ApplicantVisaStempingAuthorizedbyWhome", objmaster.ApplicantVisaStempingAuthorizedbyWhome);
        Para[27] = ObjPara.GetPara("@StempingComment", objmaster.StempingComment);
        Para[28] = ObjPara.GetPara("@ApplicantVisaStempingDatetime", objmaster.ApplicantVisaStempingDatetime);
        Para[29] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[30] = ObjPara.GetPara("@LastUpdatedDateTime", objmaster.LastUpdate);
        Para[31] = ObjPara.GetPara("@LastUpdateUserName", objmaster.LastUpdateUserName);
        Para[32] = ObjPara.GetPara("@ApplicantTermsAndCondition", objmaster.ApplicantTermsAndCondition);
        Para[33] = ObjPara.GetPara("@referencename", objmaster.REFERENCENAME);
        Para[34] = ObjPara.GetPara("@VisaAppliedDesi", objmaster.VisaAppliedDesi);
        Para[35] = ObjPara.GetPara("@VisaAppliedFcyid", objmaster.VisaAppliedFcyid);
        Para[36] = ObjPara.GetPara("@Gender", objmaster.Gender);
        Para[37] = ObjPara.GetPara("@IsImmigrationRequired", objmaster.IsImmigratioin);

        Para[38] = ObjPara.GetPara("@IsCompanyProvidedFoodAllowance", objmaster.IsCompanyProvidedFoodAllowance);
        Para[39] = ObjPara.GetPara("@experiencetype", objmaster.ExperienceType);
        Para[40] = ObjPara.GetPara("@experiencename", objmaster.Experiencename);
        Para[41] = ObjPara.GetPara("@CountryID", objmaster.CountryID);


        try
        {
            dal.IUD("HR_MASTER", Para);


        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_VsaAttest(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@AppExpId", objmaster.AppExpId);
        Para[6] = ObjPara.GetPara("@paymentmode", objmaster.Payemnt);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_VsaAttest1(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[13];

        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@AppExpId", objmaster.AppExpId);
        Para[5] = ObjPara.GetPara("@VsaAtteID", objmaster.VsaAttID);
        Para[6] = ObjPara.GetPara("@VsaAttTypeID", objmaster.VsaAttTypeID);
        Para[7] = ObjPara.GetPara("@paymentmode", objmaster.Payemnt);
        Para[8] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[9] = ObjPara.GetPara("@Amount", objmaster.Amount);
        Para[10] = ObjPara.GetPara("@sendingtype", objmaster.Sendingtype);
        Para[11] = ObjPara.GetPara("@sendingref", objmaster.Sendingref);
        Para[12] = ObjPara.GetPara("@sendingdate", objmaster.Sendingdate);
        

        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public void Insert_VsaAttest11(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[14];

        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@AppExpId", objmaster.AppExpId);
        Para[5] = ObjPara.GetPara("@VsaAtteID", objmaster.VsaAttID);
        Para[6] = ObjPara.GetPara("@VsaAttTypeID", objmaster.VsaAttTypeID);
        Para[7] = ObjPara.GetPara("@paymentmode", objmaster.Payemnt);
        Para[8] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[9] = ObjPara.GetPara("@Amount", objmaster.Amount);
        Para[10] = ObjPara.GetPara("@sendingtype", objmaster.Sendingtype);
        Para[11] = ObjPara.GetPara("@sendingref", objmaster.Sendingref);
        Para[12] = ObjPara.GetPara("@sendingdate", objmaster.Sendingdate);
        Para[13] = ObjPara.GetPara("@VisaStatusChargesCtg", objmaster.VisaStatusChargesCtg);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_TicketVACATION(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[26];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpID", objmaster.EmpId);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@TicketNumber", objmaster.TicketNumber);
        Para[5] = ObjPara.GetPara("@flightname", objmaster.FlightName);
        Para[6] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[7] = ObjPara.GetPara("@remark", objmaster.Remark);
        Para[8] = ObjPara.GetPara("@flightnumber", objmaster.FlightNumber);

        Para[9] = ObjPara.GetPara("@vacationid", objmaster.VacationID);
        Para[10] = ObjPara.GetPara("@tickettype", objmaster.TicketBookingType);
        Para[11] = ObjPara.GetPara("@departuredatefrom", objmaster.DepartureFrom);
        Para[12] = ObjPara.GetPara("@departuredateto", objmaster.DepartureTo);

        Para[13] = ObjPara.GetPara("@arrivaldatefrom", objmaster.ArrivalFrom);
        Para[14] = ObjPara.GetPara("@arrivaldateto", objmaster.ArrivalTo);
        Para[15] = ObjPara.GetPara("@agentname", objmaster.AgentName);
        Para[16] = ObjPara.GetPara("@TICKETAMOUNT", objmaster.TicketAmount);

        Para[17] = ObjPara.GetPara("@departurefrom", objmaster.DepartureNameFrom);
        Para[18] = ObjPara.GetPara("@departureto", objmaster.DepartureNameto);

        Para[19] = ObjPara.GetPara("@arrivalfrom", objmaster.ArrivalNameFrom);
        Para[20] = ObjPara.GetPara("@arrivalto", objmaster.ArrivalNameto);

        Para[21] = ObjPara.GetPara("@isattachment", objmaster.Isattachment);
        Para[22] = ObjPara.GetPara("@filename1", objmaster.Filename);
        Para[23] = ObjPara.GetPara("@extension", objmaster.Extension);
        Para[24] = ObjPara.GetPara("@ticketstatus", objmaster.Ticketstatus);
        Para[25] = ObjPara.GetPara("@dateofbooking", objmaster.Dateofbooking);

        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_TicketProfil_aPPLICANT(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[18];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@TicketNumber", objmaster.TicketNumber);
        Para[5] = ObjPara.GetPara("@TicketArrivalDate", objmaster.TicketBookingDate);
        Para[6] = ObjPara.GetPara("@flightname", objmaster.FlightName);
        Para[7] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[8] = ObjPara.GetPara("@remark", objmaster.Remark);
        Para[9] = ObjPara.GetPara("@flightnumber", objmaster.FlightNumber);

        Para[10] = ObjPara.GetPara("@departuredatefrom", objmaster.DepartureFrom);
        Para[11] = ObjPara.GetPara("@departuredateto", objmaster.DepartureTo);

        Para[12] = ObjPara.GetPara("@arrivaldatefrom", objmaster.ArrivalFrom);
        Para[13] = ObjPara.GetPara("@arrivaldateto", objmaster.ArrivalTo);
        Para[14] = ObjPara.GetPara("@agentname", objmaster.AgentName);
        Para[15] = ObjPara.GetPara("@TICKETAMOUNT", objmaster.TicketAmount);

        
        Para[16] = ObjPara.GetPara("@ticketstatus", objmaster.Ticketstatus);
        Para[17] = ObjPara.GetPara("@dateofbooking", objmaster.Dateofbooking);



        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public void Insert_TicketVACATION_MenuallyOTHERCHARGES(string _mode, DateTime _entrydatetime,Int32 _regid,string _Remark,decimal _ticketamt,DateTime _dateofbooking,string _Invoiceno
        ,string _Agentname,string _OtherChargestype,string _OtherChargesSeprately,string _TellyDebiteNo,string _TellyDate,string _TallyUpdatebywhome,string _referenceno
        ,string _VisaCtg)
    {
        SqlParameter[] Para = new SqlParameter[15];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@Datetime", _entrydatetime);
        Para[2] = ObjPara.GetPara("@regid", _regid);
        Para[3] = ObjPara.GetPara("@remark", _Remark);
        Para[4] = ObjPara.GetPara("@TICKETAMOUNT", _ticketamt);
        Para[5] = ObjPara.GetPara("@dateofbooking", _dateofbooking);
        Para[6] = ObjPara.GetPara("@invoiceno", _Invoiceno);

        Para[7] = ObjPara.GetPara("@agentname", _Agentname);
        Para[8] = ObjPara.GetPara("@OtherChargestype", _OtherChargestype);
        Para[9] = ObjPara.GetPara("@OtherChargesSeprately", _OtherChargesSeprately);
        Para[10] = ObjPara.GetPara("@TellyDebiteNo", _TellyDebiteNo);
        Para[11] = ObjPara.GetPara("@TellyDate", _TellyDate);
        Para[12] = ObjPara.GetPara("@TallyUpdatebywhome", _TallyUpdatebywhome);
        Para[13] = ObjPara.GetPara("@referenceno", _referenceno);
        Para[14] = ObjPara.GetPara("@Visactg", _VisaCtg);
        


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_TicketProfil(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[24];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@TicketNumber", objmaster.TicketNumber);
        Para[5] = ObjPara.GetPara("@TicketArrivalDate", objmaster.TicketBookingDate);
        Para[6] = ObjPara.GetPara("@flightname", objmaster.FlightName);
        Para[7] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[8] = ObjPara.GetPara("@remark", objmaster.Remark);
        Para[9] = ObjPara.GetPara("@flightnumber", objmaster.FlightNumber);

        Para[10] = ObjPara.GetPara("@departuredatefrom", objmaster.DepartureFrom);
        Para[11] = ObjPara.GetPara("@departuredateto", objmaster.DepartureTo);

        Para[12] = ObjPara.GetPara("@arrivaldatefrom", objmaster.ArrivalFrom);
        Para[13] = ObjPara.GetPara("@arrivaldateto", objmaster.ArrivalTo);
        Para[14] = ObjPara.GetPara("@agentname", objmaster.AgentName);
        Para[15] = ObjPara.GetPara("@TICKETAMOUNT", objmaster.TicketAmount);

        Para[16] = ObjPara.GetPara("@departurefrom", objmaster.DepartureNameFrom);
        Para[17] = ObjPara.GetPara("@departureto", objmaster.DepartureNameto);

        Para[18] = ObjPara.GetPara("@arrivalfrom", objmaster.ArrivalNameFrom);
        Para[19] = ObjPara.GetPara("@arrivalto", objmaster.ArrivalNameto);

        Para[20] = ObjPara.GetPara("@isattachment", objmaster.Isattachment);
        Para[21] = ObjPara.GetPara("@filename1", objmaster.Filename);
        Para[22] = ObjPara.GetPara("@extension", objmaster.Extension);
        Para[23] = ObjPara.GetPara("@ticketstatus", objmaster.Ticketstatus);



        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_TicketProfil_EMP(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[10];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@EmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[3] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@TicketNumber", objmaster.TicketNumber);
        Para[5] = ObjPara.GetPara("@TicketArrivalDate", objmaster.TicketBookingDate);
        Para[6] = ObjPara.GetPara("@flightname", objmaster.FlightName);
        Para[7] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[8] = ObjPara.GetPara("@remark", objmaster.Remark);
        Para[9] = ObjPara.GetPara("@flightnumber", objmaster.FlightNumber);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_AppplicantExpenceProcess(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempEmpID", objmaster.TempEmpid);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@AppExpId", objmaster.AppExpId);
        Para[6] = ObjPara.GetPara("@paymentmode", objmaster.Payemnt);


        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_AgencyTerms(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@TermsAndConditionName", objmaster.AgencyTermsAndCondition);
        Para[2] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[3] = ObjPara.GetPara("@Datetime", objmaster.Datetime);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);
        Para[5] = ObjPara.GetPara("@AgencyID", objmaster.AgencyID);


        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void Insert_AgencyDetails(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[17];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[2] = ObjPara.GetPara("@Agencyname", objmaster.AgencyName);
        Para[3] = ObjPara.GetPara("@Address", objmaster.AgencyAddress);
        Para[4] = ObjPara.GetPara("@Cityid", objmaster.CityID);
        Para[5] = ObjPara.GetPara("@PhoneNumber", objmaster.PhoneNumber);
        Para[6] = ObjPara.GetPara("@FaxNumber", objmaster.FaxNumber);
        Para[7] = ObjPara.GetPara("@EmailID", objmaster.EmailID);
        Para[8] = ObjPara.GetPara("@ContactPersonName", objmaster.ContactPersonName);
        Para[9] = ObjPara.GetPara("@MobileNumber", objmaster.MobileNumber);
        Para[10] = ObjPara.GetPara("@Website", objmaster.WebSite);
        Para[11] = ObjPara.GetPara("@SkypeID", objmaster.SkypeID);
        Para[12] = ObjPara.GetPara("@ResponsibileForApplicantDuration", objmaster.ResponsibileForApplicantDuration);
        Para[13] = ObjPara.GetPara("@IsActive", objmaster.IsActive);
        Para[14] = ObjPara.GetPara("@Regid", objmaster.Regid);
        Para[15] = ObjPara.GetPara("@LastUpdateDatetime", objmaster.LastUpdate);
        Para[16] = ObjPara.GetPara("@DurationType", objmaster.DurationType);
        try
        {
            dal.IUD("HR_AGENCYPROFILE", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GetAgencyPayemntListbyID(string _mode, Int32 _id)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AgencyPaymentID", _id);
        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable GetAgencyTermsAndConditionListBYID(string _mode, Int32 _id)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@AgencyTermsAndConditionID", _id);
        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDataListOnly_hr(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_AGENCYPROFILE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSalaryPackageAmountbyzero(string _mode, Int32 _regid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@regid", _regid);

        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetSalaryPackagebyApplicantID(string _mode, Int32 _ApplicantID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@tempempid", _ApplicantID);

        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_IU_EmployeeDetails11", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable getcitylistbystateid(string _mode, Int32 _countryid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@stateid", _countryid);

        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SearchGetBrandProfile(string _mode, string _brandname)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@brandname", _brandname);

        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getstatelistbycountryid(string _mode, Int32 _countryid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@countryid", _countryid);

        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDataListOnly(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("HR_MASTER", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetBrandProfile11(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        try
        {
            DataTable dt = new DataTable();
            dt = dal.GetTable("BINDDDL2", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }



    public void insert_country(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[2] = ObjPara.GetPara("@countryname", objmaster.CountryName);
        Para[3] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[4] = ObjPara.GetPara("@regid", objmaster.Regid);

        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void insert_state(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[2] = ObjPara.GetPara("@countryid", objmaster.CountryID);
        Para[3] = ObjPara.GetPara("@statename", objmaster.StateName);
        Para[4] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[5] = ObjPara.GetPara("@regid", objmaster.Regid);

        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void insert_cityname(string _mode, HR_BO_ADD_MASTER objmaster)
    {
        SqlParameter[] Para = new SqlParameter[6];
        DAL dal = new DAL();
        Para[0] = ObjPara.GetPara("@mode", _mode);
        Para[1] = ObjPara.GetPara("@datetime", objmaster.Datetime);
        Para[2] = ObjPara.GetPara("@stateid", objmaster.StateID);
        Para[3] = ObjPara.GetPara("@cityname", objmaster.CityName);
        Para[4] = ObjPara.GetPara("@isactive", objmaster.IsActive);
        Para[5] = ObjPara.GetPara("@regid", objmaster.Regid);

        try
        {
            dal.IUD("HR_MASTER", Para);
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

}

