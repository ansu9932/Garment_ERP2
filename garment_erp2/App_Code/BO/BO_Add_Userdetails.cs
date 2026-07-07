using System;
using System.Data;
using System.Configuration;
using System.Web;

/// <summary>
/// Summary description for Add_DegreeBO
/// </summary>
public class BO_Add_Userdetails
{
    public BO_Add_Userdetails()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    string _ipaddress = string.Empty;
    public string IPaddress
    {
        get { return _ipaddress; }
        set { _ipaddress = value; }
    }
    int _regid = 0;
    public int RegID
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

    int _id = 0;
    public int ID
    {
        get
        {
            return _id;
        }
        set
        {
            _id = value;
        }
    }
    string _logintime= string.Empty;
    public string LoginTime
    {
        get
        {
            return _logintime;
        }
        set
        {
            _logintime = value;
        }
    }

    bool _logged= true;

    public bool Logged
    {
        get
        {
            return _logged;
        }
        set
        {
            _logged = value;
        }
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
