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
public class BO_Add_PlanReq
{
    public BO_Add_PlanReq()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    Int32 _fcyid = 0;
    public Int32 FactoryID
    {
        get { return _fcyid; }
        set { _fcyid = value; }
    }
    Int32 _buyerid = 0;

    public Int32 Buyerid
    {
        get { return _buyerid; }
        set { _buyerid = value; }
    }
    string _PONUMBER = "";
    public string PONUMBER
    {
        get { return _PONUMBER; }
        set { _PONUMBER = value; }
    }
    string _EXFACTORYDATE= "";
    public string EXFCYDATE
    {
        get { return _EXFACTORYDATE; }
        set { _EXFACTORYDATE = value; }
    }
    
    string _REMARKBYWHOM = "";
    public string Remakbywhom
    {
        get { return _REMARKBYWHOM; }
        set { _REMARKBYWHOM = value; }
    }
    
    string _REMARKREASON = "";
    public string RemakReason
    {
        get { return _REMARKREASON; }
        set { _REMARKREASON = value; }
    }
    
    string _address = string.Empty;

    public string Address
    {
        get { return _address; }
        set { _address = value; }
    }
    string _countryname = string.Empty;
    public string CountryName
    {
        get
        {
            return _countryname;
        }
        set
        {
            _countryname = value;
        }
    }
    string _brandname = string.Empty;
    public string BrandName
    {
        get
        {
            return _brandname;
        }
        set
        {
            _brandname = value;
        }
    }
    string _emailid = string.Empty;
    public string EmailID
    {
        get { return _emailid; }
        set { _emailid = value; }
    }
    string _mobileno = string.Empty;
    public string MobileNO
    {
        get
        {
            return _mobileno;
        }
        set
        {
            _mobileno = value;
        }
    }
    DateTime _date = DateTime.Now;
    public DateTime Date
    {
        get { return _date; }
        set { _date = value; }
    }
    int _oldsmpleid = 0;

    public int Oldsmpleid
    {
        get { return _oldsmpleid; }
        set { _oldsmpleid = value; }
    }

    string _description = string.Empty;
    public string DESCRIPTION
    {
        get { return _description; }
        set { _description = value; }
    }
    string _etfno = string.Empty;
    public string ETFNO
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    string _block = string.Empty;

    public string Block
    {
        get { return _block; }
        set { _block = value; }
    }

    string _length = string.Empty;

    public string Length
    {
        get { return _length; }
        set { _length = value; }
    }

    string _patternstatus = string.Empty;
    public string Patternstatus
    {
        get
        {
            return _patternstatus;
        }
        set
        {
            _patternstatus = value;
        }
    }
    string _status = string.Empty;
    public string Status
    {
        get
        {
            return _status;
        }
        set
        {
            _status = value;
        }
    }
    int _smpleincharge = 0;
    public int SampleIncharge
    {
        get
        {
            return _smpleincharge;
        }
        set
        {
            _smpleincharge = value;
        }
    }
    int _smpleupdateid = 0;
    public int SampleUpdateID
    {
        get
        {
            return _smpleupdateid;

        }
        set
        {
            _smpleupdateid = value;
        }
    }
    string _status1 = string.Empty;
    public string Status1
    {
        get
        {
            return _status1;
        }
        set
        {
            _status1 = value;
        }
    }
    string _dept = string.Empty;

    public string Dept
    {
        get
        {
            return _dept;
        }
        set
        {
            _dept = value;
        }
    }
    Int32 _enquiryno = 0;
    public Int32 ENQUIRYNO
    {
        get
        {
            return _enquiryno;
        }
        set
        {
            _enquiryno = value;
        }
    }
    string _persampletotalqty1 = string.Empty;
    public string PerSampleTotalQty1
    {
        get
        {
            return _persampletotalqty1;
        }
        set
        {
            _persampletotalqty1 = value;
        }
    }decimal _persampletotalqty = decimal.Zero;
    public decimal PerSampleTotalQty
    {
        get
        {
            return _persampletotalqty;
        }
        set
        {
            _persampletotalqty = value;
        }
    }
    int _totalqty = 0;
    public int TotalQty
    {
        get
        {
            return _totalqty;
        }
        set
        {
            _totalqty = value;
        }
    }
    int _sampleid = 0;
    public int SampleID
    {
        get
        {
            return _sampleid;
        }
        set
        {
            _sampleid = value;
        }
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

    string _buyerrequireddate = string.Empty;
    public string BuyerRequiredDate
    {
        get
        {
            return _buyerrequireddate;
        }
        set
        {
            _buyerrequireddate = value;
        }
    }

    string _buyerreqdate = string.Empty;
    public string BuyerReqDate
    {
        get
        {
            return _buyerreqdate;
        }
        set
        {
            _buyerreqdate = value;
        }
    }
    string _buyeremref = string.Empty;
    public string BuyerEMRef
    {
        get { return _buyeremref; }
        set { _buyeremref = value; }
    }
    string _sampletype = string.Empty;
    public string SampleType
    {
        get { return _sampletype; }
        set { _sampletype = value; }
    }
    int _fabric = 0;
    public int Fabric
    {
        get
        {
            return _fabric;
        }
        set
        {
            _fabric = value;
        }
    }
    string _color = string.Empty;
    public string Color
    {
        get
        {
            return _color;
        }
        set
        {
            _color = value;
        }
    }

    int _etno = 0;
    public int EtNo
    {
        get
        {
            return _etno;
        }
        set
        {
            _etno = value;
        }
    }
    string _size = string.Empty;
    public string Size
    {
        get
        {
            return _size;
        }
        set
        {
            _size = value;
        }
    }
    string _factoryname = string.Empty;
    public string FactoryName
    {
        get
        {
            return _factoryname;
        }
        set
        {
            _factoryname = value;
        }
    }
    string _searson = string.Empty;
    public string Searson
    {
        get
        {
            return _searson;
        }
        set
        {
            _searson = value;
        }
    }
    int _qty = 0;
    public int QTy
    {
        get
        {
            return _qty;
        }
        set
        {
            _qty = value;
        }
    }
    string _fabricupdate = string.Empty;
    public string _FabricUpdate
    {
        get
        {
            return _fabricupdate;
        }
        set
        {
            _fabricupdate = value;
        }
    }
    DateTime _trimsupdate = DateTime.Now;
    public DateTime TrimsUpdate
    {
        get
        {
            return _trimsupdate;
        }
        set
        {
            _trimsupdate = value;
        }
    }
    DateTime _styleupdate = DateTime.Now;
    public DateTime StyleUpdate
    {
        get
        {
            return _styleupdate;
        }
        set
        {
            _styleupdate = value;
        }
    }

    string _buyerpono= string.Empty;
    public string BuyerPONO
    {
        get
        {
            return _buyerpono;
        }
        set
        {
            _buyerpono = value;
        }
    }
    string _buyerstyleno = string.Empty;
    public string BuyerStyleNo
    {
        get
        {
            return _buyerstyleno;
        }
        set
        {
            _buyerstyleno = value;
        }
    }
    string _fitupdate = string.Empty;
    public string FitUpdate
    {
        get
        {
            return _fitupdate;
        }
        set
        {
            _fitupdate = value;
        }
    }
    string _targetdate1 = string.Empty;
    public string TargetDate1
    {
        get
        {
            return _targetdate1;
        }
        set
        {
            _targetdate1 = value;
        }
    }
    string _plandate1 = string.Empty;
    public string PlanDate1
    {
        get
        {
            return _plandate1;
        }
        set
        {
            _plandate1 = value;
        }
    }
    DateTime _targetdate = DateTime.Now;
    public DateTime TargetDate
    {
        get
        {
            return _targetdate;
        }
        set
        {
            _targetdate = value;
        }
    }
    DateTime _plandate = DateTime.Now;
    public DateTime PlanDate
    {
        get
        {
            return _plandate;
        }
        set
        {
            _plandate = value;
        }
    }
    string _remark = string.Empty;
    public string Remark
    {
        get
        {
            return _remark;
        }
        set
        {
            _remark = value;
        }
    }
    DateTime _fabricupdatedate = DateTime.Now;
    public DateTime FabricUpdateDate
    {
        get
        {
            return _fabricupdatedate;
        }
        set
        {
            _fabricupdatedate = value;
        }
    }
    bool _isplanned = true;
    public bool IsPlanned
    {
        get
        {
            return _isplanned;
        }
        set
        {
            _isplanned = value;
        }
    }
    bool _isremake = true;

    public bool IsRemak
    {
        get
        {
            return _isremake;
        }
        set
        {
            _isremake = value;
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
    Boolean _issampleid = true;

    public Boolean IsSampleID
    {
        get
        {
            return _issampleid;
        }
        set
        {
            _issampleid = value;
        }
    }
}
