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
public class BO_Add_SHIPMENT
{
    public BO_Add_SHIPMENT()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    Int32 _regid = 0;
    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    string _goodsofdescri = string.Empty;
    public string GoodsOfDescription
    {
        get
        {
            return _goodsofdescri;
        }
        set
        {
            _goodsofdescri = value;
        }
    }
    Int32 _supplierid = 0;
    public Int32 Supplierid
    {
        get
        {
            return _supplierid;
        }
        set
        {
            _supplierid = value;
        }
    }
    string _suppliername = string.Empty;
    public string SUPPLIERNAME
    {
        get
        {
            return _suppliername;
        }
        set
        {
            _suppliername = value;
        }
    }
    string _buyername = string.Empty;

    public string Buyername
    {
        get { return _buyername; }
        set { _buyername = value; }
    }
    string _merchtname = string.Empty;

    public string Merchtname
    {
        get { return _merchtname; }
        set { _merchtname = value; }
    }
    string _febusername = string.Empty;

    public string Febusername
    {
        get { return _febusername; }
        set { _febusername = value; }
    }
    string _invoiceno = string.Empty;

    public string Invoiceno
    {
        get { return _invoiceno; }
        set { _invoiceno = value; }
    }
    decimal _invoiceamt = decimal.Zero;

    public decimal Invoiceamt
    {
        get { return _invoiceamt; }
        set { _invoiceamt = value; }
    }
    decimal _totalqty = decimal.Zero;

    public decimal Totalqty
    {
        get { return _totalqty; }
        set { _totalqty = value; }
    }
    string _invoicedate = string.Empty;

    public string Invoicedate
    {
        get { return _invoicedate; }
        set { _invoicedate = value; }
    }
    string _noofpacking = string.Empty;

    public string Noofpacking
    {
        get { return _noofpacking; }
        set { _noofpacking = value; }
    }
    string _declarationno = string.Empty;
    string _declarationno2 = string.Empty;

    public string Declarationno2
    {
        get { return _declarationno2; }
        set { _declarationno2 = value; }
    }
    public string Declarationno
    {
        get { return _declarationno; }
        set { _declarationno = value; }
    }
    string _declarationtype = string.Empty;

    public string Declarationtype
    {
        get { return _declarationtype; }
        set { _declarationtype = value; }
    }
    DateTime _declarationdate = DateTime.Now;

    public DateTime Declarationdate
    {
        get { return _declarationdate; }
        set { _declarationdate = value; }
    }
    string _safezonedecno = string.Empty;

    public string Safezonedecno
    {
        get { return _safezonedecno; }
        set { _safezonedecno = value; }
    }
    DateTime _safezonedecdate = DateTime.Now;

    public DateTime Safezonedecdate
    {
        get { return _safezonedecdate; }
        set { _safezonedecdate = value; }
    }
    string _safezonedectype = string.Empty;

    public string Safezonedectype
    {
        get { return _safezonedectype; }
        set { _safezonedectype = value; }
    }
    Int32 _currentid = 0;
    public Int32 CurrentID
    {
        get { return _currentid; }
        set { _currentid = value; }
    }

}
