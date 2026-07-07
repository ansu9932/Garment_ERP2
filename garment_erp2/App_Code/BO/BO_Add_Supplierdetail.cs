using System;
using System.Data;
using System.Configuration;
using System.Web;

/// <summary>
/// Summary description for Add_DegreeBO
/// </summary>
public class BO_Add_Supplierdetail
{
    public BO_Add_Supplierdetail()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    string _website1 = string.Empty;

    public string Website1
    {
        get { return _website1; }
        set { _website1 = value; }
    }

    string _website2 = string.Empty;
    
    public string Website2
    {
        get { return _website2; }
        set { _website2 = value; }
    }
    string _website3 = string.Empty;
    public string Website3
    {
        get { return _website3; }
        set { _website3 = value; }
    }

    string _skype1 = string.Empty;

    public string Skype1
    {
        get { return _skype1; }
        set { _skype1 = value; }
    }
    string _skype2 = string.Empty;

    public string Skype2
    {
        get { return _skype2; }
        set { _skype2 = value; }
    }
    string _skype3 = string.Empty;

    public string Skype3
    {
        get { return _skype3; }
        set { _skype3 = value; }
    }
    string _dialcode = string.Empty;
    public string DialCode
    {
        get { return _dialcode; }
        set { _dialcode = value; }
    }
    DateTime _date = DateTime.Now;
    public DateTime Date
    {
        get { return _date; }
        set { _date = value; }
    }
    string _companytype = string.Empty;
    public string CompanyType
    {
        get { return _companytype; }
        set { _companytype = value; }
    }
    string _emailid1 = string.Empty;
    public string EmailID1
    {
        get { return _emailid1; }
        set { _emailid1 = value; }
    }
    string _emailid2 = string.Empty;
    public string EmailID2
    {
        get { return _emailid2; }
        set { _emailid2 = value; }
    }
    string _emailid3 = string.Empty;
    public string EmailID3
    {
        get { return _emailid3; }
        set { _emailid3 = value; }
    }
    string _mobileno1 = string.Empty;
    public string MobileNo1
    {
        get { return _mobileno1; }
        set { _mobileno1 = value; }
    }
    string _mobileno2 = string.Empty;
    public string MobileNo2
    {
        get { return _mobileno2; }
        set { _mobileno2 = value; }
    }
    string _mobileno3 = string.Empty;
    public string MobileNo3
    {
        get { return _mobileno3; }
        set { _mobileno3 = value; }
    }
    string _especiality1 = string.Empty;
    public string ESPECIALITY1
    {
        get { return _especiality1; }
        set { _especiality1 = value; }
    }
    string _especiality2 = string.Empty;
    public string ESPECIALITY2
    {
        get { return _especiality2; }
        set { _especiality2 = value; }
    }
    string _especiality3 = string.Empty;
    public string ESPECIALITY3
    {
        get { return _especiality3; }
        set { _especiality3 = value; }
    }
    string _cpn1 = string.Empty;
    string _cpn2 = string.Empty;
    public string CPN2
    {
        get { return _cpn2; }
        set { _cpn2 = value; }
    }

    string _cpn3 = string.Empty;
    public string CPN3
    {
        get { return _cpn3; }
        set { _cpn3 = value; }
    }
    public string CPN1
    {
        get { return _cpn1; }
        set { _cpn1 = value; }
    }

    string _countryid = string.Empty;
    public string CountryID
    {
        get { return _countryid; }
        set { _countryid = value; }
    }
    int _regid = 0;
    public int RegID
    {
        get { return _regid; }
        set { _regid = value; }
    }
    int _supplierid = 0;

    public int Supplierid
    {
        get { return _supplierid; }
        set { _supplierid = value; }
    }
    string _suppliername = string.Empty;

    public string Suppliername
    {
        get { return _suppliername; }
        set { _suppliername = value; }
    }
    string _address = string.Empty;

    public string Address
    {
        get { return _address; }
        set { _address = value; }
    }
    string _emailid = string.Empty;
    public string EmailID
    {
        get { return _emailid; }
        set { _emailid = value; }
    }
    string _phonenumber = string.Empty;
    public string PhoneNumber
    {
        get { return _phonenumber; }
        set { _phonenumber = value; }
    }
    string _range1 = string.Empty;
    public string Range1
    {
        get { return _range1; }
        set { _range1 = value; }
    }
    string _range = string.Empty;
    public string Range
    {
        get { return _range; }
        set { _range = value; }
    }
    string _suppliercode = string.Empty;
    public string SupplierCode
    {
        get { return _suppliercode; }
        set { _suppliercode = value; }
    }
    string _supplierstatus = string.Empty;
    public string SupplierStatus
    {
        get { return _supplierstatus; }
        set { _supplierstatus = value; }
    }
    int _rangeid = 0;
    public int RangeID
    {
        get { return _rangeid; }
        set { _rangeid = value; }
    }
    string _startingrange = string.Empty;
    public string StartingRange
    {
        get { return _startingrange; }
        set { _startingrange = value; }
    }
    string _endingrange = string.Empty;
    public string EndingRage
    {
        get { return _endingrange; }
        set { _endingrange = value; }
    }
    string _etfno = string.Empty;
    public string ETFNO
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    bool _isrange = false;
    public bool IsRange
    {
        get { return _isrange; }
        set { _isrange = value; }
    }

}
