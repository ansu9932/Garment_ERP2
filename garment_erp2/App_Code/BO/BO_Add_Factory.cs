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
public class BO_Add_Factory
{
    public BO_Add_Factory()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    Int32 _productioncapacity = 0;

    public Int32 Productioncapacity
    {
        get { return _productioncapacity; }
        set { _productioncapacity = value; }
    }
    string _productionplan = string.Empty;

    public string Productionplan
    {
        get { return _productionplan; }
        set { _productionplan = value; }
    }
    string _departureport1 = string.Empty;

    public string Departureport1
    {
        get { return _departureport1; }
        set { _departureport1 = value; }
    }
    string _departureport2 = string.Empty;

    public string Departureport2
    {
        get { return _departureport2; }
        set { _departureport2 = value; }
    }
    string _departureport3 = string.Empty;

    public string Departureport3
    {
        get { return _departureport3; }
        set { _departureport3 = value; }
    }

    int _currencyid = 0;

    public int Currencyid
    {
        get { return _currencyid; }
        set { _currencyid = value; }
    }
    string _currencyname = string.Empty;

    public string Currencyname
    {
        get { return _currencyname; }
        set { _currencyname = value; }
    }

    int _fcyid = 0;

    public int Fcyid
    {
        get { return _fcyid; }
        set { _fcyid = value; }
    }
    string _factoryname = string.Empty;

    public string Factoryname
    {
        get { return _factoryname; }
        set { _factoryname = value; }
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
