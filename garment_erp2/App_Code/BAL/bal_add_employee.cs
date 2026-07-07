using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

public class bal_add_employee
{
    BAL_GetPara objpara = new BAL_GetPara();
    public bal_add_employee() { }

    public void ADDPonoCutqty(string mode, Int32 _pono, Int32 _cutqty)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", _pono);
            Para[2] = objpara.GetPara("@cutqty", _cutqty);


            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UpdatePonoCutqty(string mode, Int32 _pono,Int32  _cutqty)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", _pono);
            Para[2] = objpara.GetPara("@cutqty", _cutqty);


            dal.IUD("IU_ATTENDANCECALCULATION1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void UpdateEndingTime(string mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@empid", _empid);


            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void insert_ugf(string _mode, Int32 _empid, string _empname, DateTime _doj, string _saifzoneid, string _passportno, string _emiratecard, Int32 _REGID, DateTime _dob, DateTime _passportexpiredate, DateTime _visaexpiredate, DateTime _medicaldate)
    {

        SqlParameter[] Para = new SqlParameter[12];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@empid1", _empid);
        Para[2] = objpara.GetPara("@EmpName", _empname);
        Para[3] = objpara.GetPara("@doj", _doj);
        Para[4] = objpara.GetPara("@SaifZoneID", _saifzoneid);
        Para[5] = objpara.GetPara("@PassportNumber", _passportno);
        Para[6] = objpara.GetPara("@regid", _REGID);
        Para[7] = objpara.GetPara("@EmirateIDNumber", _emiratecard);
        Para[8] = objpara.GetPara("@dob", _dob);
        Para[9] = objpara.GetPara("@expirevisadate", _visaexpiredate);
        Para[10] = objpara.GetPara("@passportexpiredate", _passportexpiredate);
        Para[11] = objpara.GetPara("@medicaldate", _medicaldate);


        try
        {
            dal.IUD("HR_IU_EmployeeDetails", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void UPdateSampleApproval(string _mode, Int32 _id, Int32 _Cp, string _uname)
    {

        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@id", _id);
        Para[2] = objpara.GetPara("@Capacity", _Cp);
        Para[3] = objpara.GetPara("@authorizedpersonname", _uname);


        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void InsertSampleApproval(string _mode, Int32 _pono, Int32 _opno, string _uname)
    {

        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _opno);
        Para[3] = objpara.GetPara("@username", _uname);


        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSampleCapacityListbypono(string _mode, Int32 _pono)
    {

        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpowisecutqty(string _mode, Int32 _pono)
    {

        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        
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

    public DataTable GetQtybySampleOnly_FactoryID(string _mode, Int32 _pono, Int32 _opno, Int32 _FactoryID)
    {

        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _opno);
        Para[3] = objpara.GetPara("@fcyid", _FactoryID);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetQtybySampleOnly(string _mode, Int32 _pono, Int32 _opno)
    {

        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _opno);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CheckSamplebysmpleid(string _mode, Int32 _sampleid)
    {

        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@sampleid", _sampleid);


        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable getdetailsbyponoandopno(string _mode, Int32 _pono, Int32 _opno)
    {

        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _opno);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getdetailsbyponoandopno1(string _mode, Int32 _pono, Int32 _opno)
    {

        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _opno);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable operationemployeewisesumm(string _mode, Int32 _empid, Int32 _pono, Int32 _opno)
    {

        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", _mode);
        //Para[1] = objpara.GetPara("@empid", _empid);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _opno);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BindProductiondate(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }

    public DataTable bind_sectionemployee(string _mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);

            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }

    public DataTable SearchSalaryReportbydatewise_Fcyid(string _mode, string _from, string _to, Int32 _FactoryID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@from", _from);
            Para[2] = objpara.GetPara("@to", _to);
            Para[3] = objpara.GetPara("@fcyid", _FactoryID);

            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable SearchSalaryReportbydatewise(string _mode, string _from, string _to)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@from", _from);
            Para[2] = objpara.GetPara("@to", _to);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable SearchSalaryReportbyempid_fcyid(string _mode, Int32 _empid, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);
            Para[2] = objpara.GetPara("@fcyid", _fcyid);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable SearchSalaryReportbyempid(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable SearchSalaryReportbypono_FactoryID(string _mode, Int32 _pono, Int32 _Fcyid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@pono", _pono);
            Para[2] = objpara.GetPara("@fcyid", _Fcyid);

            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable SearchSalaryReportbypono(string _mode, Int32 _pono)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@pono", _pono);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public void deletegetdetailsbyponoandopno(string _mode, Int32 _TID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@pono", _TID);

            dal.IUD("IU_EMPOPERATIONRATE", Para);


        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable GetRatepowiseandoperationwise_Fcyid(string _mode, Int32 _pono, Int32 _opno, Int32 _FactoryID)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@pono", _pono);
            Para[2] = objpara.GetPara("@opno", _opno);
            Para[3] = objpara.GetPara("@fcyid", _FactoryID);

            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable GetRatepowiseandoperationwise(string _mode, Int32 _pono, Int32 _opno, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@pono", _pono);
            Para[2] = objpara.GetPara("@opno", _opno);
            Para[3] = objpara.GetPara("@fcyid", _fcyid);

            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable GetRatepowiseandoperationwise(string _mode, Int32 _pono, Int32 _opno)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@pono", _pono);
            Para[2] = objpara.GetPara("@opno", _opno);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable Bind_SalaryListbyponoandempid_Fcy(string _mode, Int32 _pono, Int32 _empid, Int32 _opno, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);
            Para[2] = objpara.GetPara("@pono", _pono);
            Para[3] = objpara.GetPara("@opno", _opno);
            Para[4] = objpara.GetPara("@fcyid", _fcyid);

            dt = dal.GetTable("IU_EMPOPERATIONRATE1", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable Bind_SalaryListbyponoandempid(string _mode, Int32 _pono, Int32 _empid, Int32 _opno)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);
            Para[2] = objpara.GetPara("@pono", _pono);
            Para[3] = objpara.GetPara("@opno", _opno);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;

        }
        catch (Exception exp) { throw exp; }
    }

    public DataTable GETTRANSACTIONDETAILSBYID(string mode, Int32 _TRANSACTIONID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@transactionid", _TRANSACTIONID);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp) { throw exp; }
    }

    public DataTable GetDetailsbySampleid(string mode, Int32 _SampleID, Int32 _Opno)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@sampleid", _SampleID);
        Para[2] = objpara.GetPara("@opno", _Opno);

        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp) { throw exp; }
    }
    public void DELETERATEOPERATIONBYID(string mode, Int32 _productionid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@productionid", _productionid);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public void deleterecordproductionrate(string mode, Int32 _TRANSACTIONID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@transactionid", _TRANSACTIONID);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public void UpdateRateAndTtlamtbyponoOnly(string mode, string _pono)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@pono", _pono);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public void UpdateRateAndTtlamtbyponoAndOpnoOnly(string mode, string _pono, Int32 _Opno)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        Para[2] = objpara.GetPara("@opno", _Opno);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public void REQUIREDAUTHORIZATIONNYAPPROVED(string mode, string _username, Int32 _productionid)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@productionid", _productionid);
        Para[2] = objpara.GetPara("@authorizationusername", _username);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public void REQUIREDAUTHORIZATIONNYAPPROVED1(string mode, string _username, Int32 _productionid, Int32 _Cp)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@productionid", _productionid);
        Para[2] = objpara.GetPara("@authorizationusername", _username);
        Para[3] = objpara.GetPara("@capacity", _Cp);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable checkREQUIREDAUTHORIZATION1(string mode, Int32 _ProductionID)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@productionid", _ProductionID);
        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp) { throw exp; }
    }
    public DataTable checkREQUIREDAUTHORIZATION(string mode, Int32 _pono)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@pono", _pono);
        try
        {
            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp) { throw exp; }
    }
    public void REQUIREDAUTHORIZATION(string mode, Int32 _productionid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@productionid", _productionid);
        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }

    public void Updateoperationlistbypono1(string mode, decimal _rate, Int32 _OPNO, Int32 _PONO)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@rate", _rate);
        Para[2] = objpara.GetPara("@OPNO", _OPNO);
        Para[3] = objpara.GetPara("@PONO", _PONO);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }
    public void Updateoperationlistbypono(string mode, decimal _rate, Int32 _productionid, string _OPERATIONNAME)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@rate", _rate);
        Para[2] = objpara.GetPara("@productionid", _productionid);
        Para[3] = objpara.GetPara("@OPERATIONNAME", _OPERATIONNAME);

        try
        {
            dal.IUD("IU_EMPOPERATIONRATE", Para);
        }
        catch (Exception exp) { throw exp; }
    }

    public DataTable Getoperationlistbypono(string mode, Int32 _pono)
    {
        DataTable dt = new DataTable();
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();

        Para[0] = objpara.GetPara("@mode", mode);
        Para[1] = objpara.GetPara("@pono", _pono);

        dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
        return dt;
    }
    public DataTable GetEmployeeDetails(string _mode, BO_ADD_employee objemp)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objpara.GetPara("@mode", _mode);
            dt = dal.GetTable("IU_EMPLOYEE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkpooperationcreateorno(string _mode, Int32 _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para[0] = objpara.GetPara("@mode", _mode);
            para[1] = objpara.GetPara("@pono", _pono);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettotalcutqtybypono(string _mode, Int32 _pono)
    {
        SqlParameter[] para1 = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            para1[0] = objpara.GetPara("@mode", _mode);
            para1[1] = objpara.GetPara("@pono", _pono);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", para1, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updateGetEmployeeDetailsbyempid11(string _mode, Int32 _empid, string _empname, DateTime _doj, string _SAIFEZONEID, string _PASSPORTNO, string _EmirateIDCard, DateTime _ppExpDate, DateTime _VisaExpirDate, DateTime _Dob, Int32 _fcyid)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);
            Para[2] = objpara.GetPara("@empname", _empname);
            Para[3] = objpara.GetPara("@EmirateIDNumber", _EmirateIDCard);
            Para[4] = objpara.GetPara("@PassportNumber", _PASSPORTNO);
            Para[5] = objpara.GetPara("@SaifZoneID", _SAIFEZONEID);
            Para[6] = objpara.GetPara("@PassportExpireDate", _ppExpDate);
            Para[7] = objpara.GetPara("@ExpireVisaDate", _VisaExpirDate);
            Para[8] = objpara.GetPara("@dateofjoinning", _doj);
            Para[9] = objpara.GetPara("@dob", _Dob);
            Para[10] = objpara.GetPara("@fcyid", _fcyid);


            dal.IUD("IU_EMPLOYEE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void updateGetEmployeeDetailsbyempid1(string _mode, Int32 _empid, string _empname)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);
            Para[2] = objpara.GetPara("@empname", _empname);

            dal.IUD("IU_EMPLOYEE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEmployeeDetailsbyempid1_fCYID(string _mode, Int32 _empid, Int32 _FactoryID)
    {
        SqlParameter[] Para = new SqlParameter[3];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);
            Para[2] = objpara.GetPara("@fcyid", _FactoryID);

            dt = dal.GetTable("IU_EMPLOYEE1", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetEmployeeDetailsbyempid1(string _mode, Int32 _empid)
    {
        SqlParameter[] Para = new SqlParameter[2];
        DAL dal = new DAL();
        DataTable dt = new DataTable();

        try
        {
            Para[0] = objpara.GetPara("@mode", _mode);
            Para[1] = objpara.GetPara("@empid", _empid);

            dt = dal.GetTable("IU_EMPLOYEE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETOPERATIONNAMELIST(string mode)
    {
        SqlParameter[] Para = new SqlParameter[1];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);

            dt = dal.GetTable("IU_EMPOPERATIONRATE", Para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void insert_operationname(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[4];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@datetime", objemp.Datetime);
            Para[2] = objpara.GetPara("@operationname", objemp.Operationname);
            Para[3] = objpara.GetPara("@regid", objemp.Regid);

            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void updatetrasactiondetailsbyid(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[5];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@totalamt", objemp.Totalamt);
            Para[2] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[3] = objpara.GetPara("@rate", objemp.Rate);
            Para[4] = objpara.GetPara("@TRANSACTIONID", objemp.Transactionid);

            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_TransactionTargetqty(string mode, BO_ADD_pcsrate objemp, DateTime _startingtime, DateTime _endingtime)
    {
        SqlParameter[] Para = new SqlParameter[11];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@entrydate", objemp.Datetime);
            Para[2] = objpara.GetPara("@productiondate", objemp.Productiondate);
            Para[3] = objpara.GetPara("@opno", objemp.Opno);
            Para[4] = objpara.GetPara("@empid", objemp.Emtid);
            Para[5] = objpara.GetPara("@fcyid", objemp.Factoryid);
            Para[6] = objpara.GetPara("@achieveqty", objemp.Achieveqty);
            Para[7] = objpara.GetPara("@targetqty", objemp.Targetqty);
            Para[8] = objpara.GetPara("@pono", objemp.Pono);
            Para[9] = objpara.GetPara("@startingtime", _startingtime);
            Para[10] = objpara.GetPara("@endingtime", _endingtime);


            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void INSERT_TRANSACTIONRATE(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[13];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@datetime", objemp.Datetime);
            Para[2] = objpara.GetPara("@transactiondate", objemp.Transactiondate);
            Para[3] = objpara.GetPara("@productionid", objemp.Productionid);
            Para[4] = objpara.GetPara("@opno", objemp.Opno);
            Para[5] = objpara.GetPara("@empid", objemp.Emtid);
            Para[6] = objpara.GetPara("@qty", objemp.Qty);
            Para[7] = objpara.GetPara("@totalamt", objemp.Totalamt);
            Para[8] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[9] = objpara.GetPara("@regid", objemp.Regid);
            Para[10] = objpara.GetPara("@pono", objemp.Pono);
            Para[11] = objpara.GetPara("@rate", objemp.Rate);
            Para[12] = objpara.GetPara("@fcyid", objemp.Factoryid);

            dal.IUD("IU_EMPOPERATIONRATE1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void INSERT_TRANSACTIONRATE1(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[13];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@datetime", objemp.Datetime);
            Para[2] = objpara.GetPara("@transactiondate", objemp.Transactiondate);
            Para[3] = objpara.GetPara("@productionid", objemp.Productionid);
            Para[4] = objpara.GetPara("@opno", objemp.Opno);
            Para[5] = objpara.GetPara("@empid", objemp.Emtid);
            Para[6] = objpara.GetPara("@qty", objemp.Qty);
            Para[7] = objpara.GetPara("@totalamt", objemp.Totalamt);
            Para[8] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[9] = objpara.GetPara("@regid", objemp.Regid);
            Para[10] = objpara.GetPara("@pono", objemp.Pono);
            Para[11] = objpara.GetPara("@rate", objemp.Rate);
            Para[12] = objpara.GetPara("@Sampleid", objemp.SampleID);

            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_OPERATINWISERATE1rEAPEAR(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[9];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", objemp.Pono);
            Para[2] = objpara.GetPara("@opno", objemp.Opno);
            Para[3] = objpara.GetPara("@isactive", objemp.Isactive);
            Para[4] = objpara.GetPara("@regid", objemp.Regid);
            Para[5] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[6] = objpara.GetPara("@operationname", objemp.Operationname);
            Para[7] = objpara.GetPara("@rate", objemp.Rate);
            Para[8] = objpara.GetPara("@percentage", objemp.PERCENTAGE);

            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OPERATINWISERATE1(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", objemp.Pono);
            Para[2] = objpara.GetPara("@opno", objemp.Opno);
            Para[3] = objpara.GetPara("@isactive", objemp.Isactive);
            Para[4] = objpara.GetPara("@regid", objemp.Regid);
            Para[5] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[6] = objpara.GetPara("@operationname", objemp.Operationname);
            Para[7] = objpara.GetPara("@rate", objemp.Rate);

            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void InsertOperationwiseTargetQty(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[7];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", objemp.Pono);
            Para[2] = objpara.GetPara("@opno", objemp.Opno);
            Para[3] = objpara.GetPara("@targetqty", objemp.Targetqty);
            Para[4] = objpara.GetPara("@regid", objemp.Regid);
            Para[5] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[6] = objpara.GetPara("@operationname", objemp.Operationname);

            dal.IUD("IU_EMPOPERATIONRATE", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void Insert_OPERATINWISERATE(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", objemp.Pono);
            Para[2] = objpara.GetPara("@opno", objemp.Opno);
            Para[3] = objpara.GetPara("@isactive", objemp.Isactive);
            Para[4] = objpara.GetPara("@regid", objemp.Regid);
            Para[5] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[6] = objpara.GetPara("@operationname", objemp.Operationname);
            Para[7] = objpara.GetPara("@fcyid", objemp.Factoryid);

            dal.IUD("IU_EMPOPERATIONRATE1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public void Insert_OPERATINWISERATE11(string mode, BO_ADD_pcsrate objemp)
    {
        SqlParameter[] Para = new SqlParameter[8];
        DAL dal = new DAL();
        DataTable dt = new DataTable();
        try
        {
            Para[0] = objpara.GetPara("@mode", mode);
            Para[1] = objpara.GetPara("@pono", objemp.Pono);
            Para[2] = objpara.GetPara("@opno", objemp.Opno);
            Para[3] = objpara.GetPara("@isactive", objemp.Isactive);
            Para[4] = objpara.GetPara("@regid", objemp.Regid);
            Para[5] = objpara.GetPara("@lastupdate", objemp.Lastupdatedate);
            Para[6] = objpara.GetPara("@operationname", objemp.Operationname);
            Para[7] = objpara.GetPara("@fcyid", objemp.Factoryid);

            dal.IUD("IU_EMPOPERATIONRATE1", Para);

        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

}


