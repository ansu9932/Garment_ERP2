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
public class BO_Add_ImportExportMerch
{
    public BO_Add_ImportExportMerch()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    Int32 _developmentno = 0;

    public Int32 Developmentno
    {
        get { return _developmentno; }
        set { _developmentno = value; }
    }

    bool _isdebit = false;

    public bool Isdebit
    {
        get { return _isdebit; }
        set { _isdebit = value; }
    }
   

    string _sampleid = string.Empty;

    public string Sampleid
    {
        get { return _sampleid; }
        set { _sampleid = value; }
    }

    string _invoicename = string.Empty;
    public string INVOICENAME
    {
        get { return _invoicename; }
        set { _invoicename = value; }
    }
    int _invoiceid = 0;

    public int Invoiceid
    {
        get { return _invoiceid; }
        set { _invoiceid = value; }
    }
    int _enquiryno= 0;

    public int EnquiryNo
    {
        get { return _enquiryno; }
        set { _enquiryno = value; }
    }
    string _shipmentdate = string.Empty;
    public string SHIPMENTDATE
    {
        get { return _shipmentdate; }
        set { _shipmentdate = value; }

    }
    string _status = string.Empty;
    public string STATUS
    {
        get { return _status; }
        set { _status = value; }
    }
    string _sender = string.Empty;

    public string Sender
    {
        get { return _sender; }
        set { _sender = value; }
    }
    string _received = string.Empty;

    public string Received
    {
        get { return _received; }
        set { _received = value; }
    }
    string _doctype = string.Empty;

    public string Doctype
    {
        get { return _doctype; }
        set { _doctype = value; }
    }
    string _paymentstatus = string.Empty;

    public string Paymentstatus
    {
        get { return _paymentstatus; }
        set { _paymentstatus = value; }
    }
    string _paymentduedate = string.Empty;

    public string Paymentduedate
    {
        get { return _paymentduedate; }
        set { _paymentduedate = value; }
    }

    string _remark = string.Empty;
    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }
    string _suppliername = string.Empty;
    public string SupplierName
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
    int _supplierid = 0;

    public int Supplierid
    {
        get { return _supplierid; }
        set { _supplierid = value; }
    }

    string _artno = string.Empty;

    public string Artno
    {
        get { return _artno; }
        set { _artno = value; }
    }
    string _swatchtype = string.Empty;

    public string Swatchtype
    {
        get { return _swatchtype; }
        set { _swatchtype = value; }
    }
    
    string _newetfno = string.Empty;

    public string Newetfno
    {
        get { return _newetfno; }
        set { _newetfno = value; }
    }
    string _etfno = string.Empty;
    public string ETFNO
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    string _size = string.Empty;
    public string SIZE
    {
        get { return _size; }
        set { _size = value; }
    }
    string _color = string.Empty;

    public string COLOR
    {
        get { return _color; }
        set { _color = value; }
    }

    string _sampletype = string.Empty;
    public string SAMPLETYPE
    {
        get { return _sampletype; }
        set { _sampletype = value; }
    }
    string _etno = string.Empty;
    public string ETNO
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    decimal _couriercharger = decimal.Zero;

    public decimal Couriercharger
    {
        get { return _couriercharger; }
        set { _couriercharger = value; }
    }

    string _date1 = string.Empty;
    public string DATE1
    {
        get { return _date1; }
        set { _date1 = value; }
    }
    DateTime _date = DateTime.Now;
    public DateTime DATE
    {
        get { return _date; }
        set { _date = value; }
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
    string _buyername = string.Empty;
    public string BuyerName
    {
        get
        {
            return _buyername;
        }
        set
        {
            _buyername = value;
        }
    }
    string _couriertype = string.Empty;

    public string Couriertype
    {
        get { return _couriertype; }
        set { _couriertype = value; }
    }

    string _weight = string.Empty;
    public string Weight
    {
        get { return _weight; }
        set { _weight = value; }
    }
    string _couriercmpy = string.Empty;

    public string CourierCompanyName
    {
        get { return _couriercmpy; }
        set { _couriercmpy = value; }
    }

    string _noofpking = string.Empty;
    public string NOOfPacking
    {
        get { return _noofpking; }
        set { _noofpking = value; }
    }

    string _awbno = string.Empty;
    public string AWBNO
    {
        get { return _awbno; }
        set { _awbno = value; }

    }

    string _courierstatus = string.Empty;
    public string CourierStatus
    {
        get { return _courierstatus; }
        set { _courierstatus = value; }
    }

    string _brandname = string.Empty;
    public string BrandName
    {
        get { return _brandname; }
        set { _brandname = value; }
    }
    string _merchantname = string.Empty;

    public string Merchantname
    {
        get { return _merchantname; }
        set { _merchantname = value; }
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
