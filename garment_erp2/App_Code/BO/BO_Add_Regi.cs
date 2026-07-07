using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for Add_DegreeBO
/// </summary>
public class BO_Add_Regi
{
    public BO_Add_Regi()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    Int32 _fcyid = 0;
    public Int32 FactoryID
    {
        get
        {
            return _fcyid;
        }
        set
        {
            _fcyid = value;
        }
    }
    int _roleid = 0;
    public int RoleID
    {
        get
        {
            return _roleid;
        }
        set
        {
            _roleid = value;
        }
    }
    int _regid = 0;
    public int  RegID
    {
        get
        {
            return _regid;
        }
        set
        {
            _regid = value;
        }
    }
    string _fname = string.Empty;
    public string Fname
    {
        get
        {
            return _fname;
        }
        set
        {
            _fname = value;
        }
    }
    string _lname = string.Empty;
    public string Lname
    {
        get
        {
            return _lname;
        }
        set
        {
            _lname = value;
        }
    }
    string _compid = string.Empty;
    public string CompanyID
    {
        get
        {
            return _compid;
        }
        set
        {
            _compid = value;
        }
    }
    string _deptname = string.Empty;

    public string Department
    {
        get
        {
            return _deptname;
        }
        set
        {
            _deptname = value;
        }
    }
    string _uname = string.Empty;
    public string UserName
    {
        get
        { return _uname; }
        set { _uname = value; }
    }
    string _pwd = string.Empty;
    public string Password
    {
        get { return _pwd; }
        set { _pwd = value; }
    }
    bool _isactive = true;

    public bool IsActive
    {
        get
        {
            return _isactive;
        }
        set
        {
            _isactive = value;
        }
    }
}
