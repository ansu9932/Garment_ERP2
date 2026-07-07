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
public class BO_Add_Fabric
{
    public BO_Add_Fabric()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    Int32 _newetfno1 = 0;
    public Int32 _NEWETFNO1
    {
        get
        {
            return _newetfno1;
        }
        set
        {
            _newetfno1 = value;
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
    string _buyerissueddate = string.Empty;

    public string Buyerissueddate
    {
        get { return _buyerissueddate; }
        set { _buyerissueddate = value; }
    }
    string _buyerreceiveddate = string.Empty;

    public string Buyerreceiveddate
    {
        get { return _buyerreceiveddate; }
        set { _buyerreceiveddate = value; }
    }
    string _receivedshowroom = string.Empty;

    public string Receivedshowroom
    {
        get { return _receivedshowroom; }
        set { _receivedshowroom = value; }
    }
    string _buyername = string.Empty;

    public string Buyername
    {
        get { return _buyername; }
        set { _buyername = value; }
    }
    string _yardcount = string.Empty;

    public string YARDCOUNT
    {
        get { return _yardcount; }
        set { _yardcount = value; }
    }

    string _density = string.Empty;

    public string DENSITY
    {
        get { return _density; }
        set { _density = value; }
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
    string _swatchstatus = string.Empty;

    public string Swatchstatus
    {
        get { return _swatchstatus; }
        set { _swatchstatus = value; }
    }

    Int32 _barcodeid = 0;
    public Int32 BarcodeID
    {
        get { return _barcodeid; }
        set { _barcodeid = value; }
    }
    string _fabusername = string.Empty;
    public string FabUserName
    {
        get { return _fabusername; }
        set { _fabusername = value; }
    }
    Int32 _samplelengthid = 0;
    public Int32 SampleLengthID
    {
        get { return _samplelengthid; }
        set { _samplelengthid = value; }

    }
    string _construction = string.Empty;
    public string Construction
    {
        get { return _construction; }
        set { _construction = value; }

    }
    string _newetfno = string.Empty;
    public string NewETFNO
    {
        get { return _newetfno; }
        set { _newetfno = value; }
    }
    string _lengthtype = string.Empty;
    public string LengthType
    {
        get { return _lengthtype; }
        set { _lengthtype = value; }
    }
    int _currencyid = 0;
    public int CurrencyID
    {
        get { return _currencyid; }
        set { _currencyid = value; }
    }
    string _symbol1 = string.Empty;
    public string Symbol1
    {
        get { return _symbol1; }
        set { _symbol1 = value; }
    }
    string _symbol2 = string.Empty;
    public string Symbol2
    {
        get { return _symbol2; }
        set { _symbol2 = value; }
    }
    string _symbol3 = string.Empty;
    public string Symbol3
    {
        get { return _symbol3; }
        set { _symbol3 = value; }
    }
    string _symbol4 = string.Empty;
    public string Symbol4
    {
        get { return _symbol4; }
        set { _symbol4 = value; }
    }
    string _symbol5 = string.Empty;
    public string Symbol5
    {
        get { return _symbol5; }
        set { _symbol5 = value; }
    }
    string _symbol6 = string.Empty;
    public string Symbol6
    {
        get { return _symbol6; }
        set { _symbol6 = value; }
    }
    string _care1 = string.Empty;
    public string Care1
    {
        get { return _care1; }
        set { _care1 = value; }
    }
    string _care2 = string.Empty;
    public string Care2
    {
        get { return _care2; }
        set { _care2 = value; }
    }
    string _care3 = string.Empty;
    public string Care3
    {
        get { return _care3; }
        set { _care3 = value; }
    }
    string _care4 = string.Empty;
    public string Care4
    {
        get { return _care4; }
        set { _care4 = value; }
    }
    string _swatchtype = string.Empty;

    public string Swatchtype
    {
        get { return _swatchtype; }
        set { _swatchtype = value; }
    }

    bool _isreserved = false;
    public bool ISRESERVED
    {
        get { return _isreserved; }
        set { _isreserved = value; }
    }
    string _finishingtype = string.Empty;
    public string FinishingType
    {
        get
        { return _finishingtype; }
        set { _finishingtype = value; }
    }
    string _producttype = string.Empty;
    public string ProudctType
    {
        get
        {
            return _producttype;
        }
        set
        {
            _producttype = value;
        }
    }
    string _status = string.Empty;
    public string Status
    {
        get { return _status; }
        set { _status = value; }
    }
    decimal _tempstock = decimal.Zero;

    public decimal Tempstock
    {
        get { return _tempstock; }
        set { _tempstock = value; }
    }
    decimal _stock = decimal.Zero;

    public decimal Stock
    {
        get { return _stock; }
        set { _stock = value; }
    }
    string _febstatus = string.Empty;

    public string Febstatus
    {
        get { return _febstatus; }
        set { _febstatus = value; }
    }

    bool _isfabric;

    public bool Isfabric
    {
        get { return _isfabric; }
        set { _isfabric = value; }
    }

    string _season = string.Empty;

    public string Season
    {
        get { return _season; }
        set { _season = value; }
    }

    string _size = string.Empty;

    public string Size
    {
        get { return _size; }
        set { _size = value; }
    }
    string _color = string.Empty;

    public string Color
    {
        get { return _color; }
        set { _color = value; }
    }
    string _length = string.Empty;

    public string Length
    {
        get { return _length; }
        set { _length = value; }
    }
    DateTime _requestdate = DateTime.Now;

    public DateTime Requestdate
    {
        get { return _requestdate; }
        set { _requestdate = value; }
    }

    DateTime _sentdate = DateTime.Now;

    public DateTime Sentdate
    {
        get { return _sentdate; }
        set { _sentdate = value; }
    }
    DateTime _recedate = DateTime.Now;

    public DateTime Recedate
    {
        get { return _recedate; }
        set { _recedate = value; }
    }

    int _fabricid = 0;

    public int Fabricid
    {
        get { return _fabricid; }
        set { _fabricid = value; }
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

    int _supplierid = 0;
    public int SupplierID
    {
        get { return _supplierid; }
        set { _supplierid = value; }
    }
    int _regid = 0;
    public int Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    string _datewise = string.Empty;
    string _monthwise = string.Empty;
    public string DateWise
    {
        get { return _datewise; }
        set { _datewise = value; }
    }
    public string Monthwise
    {
        get { return _monthwise; }
        set { _monthwise = value; }
    }
    DateTime _date = DateTime.Now;
    public DateTime Date
    {
        get { return _date; }
        set { _date = value; }
    }

    int _rangeid = 0;

    public int RangeID
    {
        get { return _rangeid; }
        set { _rangeid = value; }
    }
    string _artno = string.Empty;

    public string ArtNo
    {
        get { return _artno; }
        set { _artno = value; }
    }
    string _pantoneref = string.Empty;
    public string PantoneRef
    {
        get { return _pantoneref; }
        set { _pantoneref = value; }
    }

    int _febproductid = 0;
    public int FabricProductID
    {
        get { return _febproductid; }
        set { _febproductid = value; }
    }
    string _widhtunit = string.Empty;
    public string WidthUnit
    {
        get { return _widhtunit; }
        set { _widhtunit = value; }
    }
    string _sampletype = string.Empty;
    public string SampleType
    {
        get { return _sampletype; }
        set { _sampletype = value; }
    }
    int _categoryid = 0;
    public int CategoryID
    {
        get { return _categoryid; }
        set { _categoryid = value; }
    }

    int _subcategoryid = 0;
    public int SubCategoryID
    {
        get { return _subcategoryid; }
        set { _subcategoryid = value; }
    }
    Int32 _etfno1 = 0;
    public Int32 ETFNo1
    {
        get { return _etfno1; }
        set { _etfno1 = value; }
    }
    string _etfno = string.Empty;
    public string ETFNo
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    string _composition = string.Empty;
    public string Composition
    {
        get { return _composition; }
        set { _composition = value; }
    }
    string _weight = string.Empty;
    public string Weight
    {
        get { return _weight; }
        set { _weight = value; }
    }
    string _width = string.Empty;
    public string Width
    {
        get { return _width; }
        set { _width = value; }
    }
    string _price = string.Empty;
    public string Price
    {
        get { return _price; }
        set { _price = value; }
    }
    string _moqcol = string.Empty;
    public string MOQCOL
    {
        get { return _moqcol; }
        set { _moqcol = value; }
    }
    string _moqord = string.Empty;
    public string MOQORD
    {
        get { return _moqord; }
        set { _moqord = value; }
    }
    string _leadingtime = string.Empty;
    public string LeadingTime
    {
        get { return _leadingtime; }
        set { _leadingtime = value; }
    }
    string _devref = string.Empty;
    public string DEVREF
    {
        get { return _devref; }
        set { _devref = value; }
    }
    string _countref = string.Empty;
    public string CounterRef
    {
        get { return _countref; }
        set { _countref = value; }
    }
    string _location = string.Empty;
    public string Location
    {
        get { return _location; }
        set { _location = value; }
    }
    decimal meter1 = decimal.Zero;
    public decimal Meter1
    {
        get { return meter1; }
        set { meter1 = value; }
    }string _priceunit = string.Empty;
    public string PriceUnit
    {
        get { return _priceunit; }
        set { _priceunit = value; }
    }
    string _pricecodedate = string.Empty;
    public string PriceCodeDate
    {
        get { return _pricecodedate; }
        set { _pricecodedate = value; }
    }
    
    string _pricecode = string.Empty;
    public string PriceCode
    {
        get { return _pricecode; }
        set { _pricecode = value; }
    }
    string _remark = string.Empty;
    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }
    Boolean _isetfno;
    public Boolean IsETFNO
    {
        get { return _isetfno; }
        set { _isetfno = value; }
    }
    bool _isrange;
    public bool IsRange
    {
        get { return _isrange; }
        set { _isrange = value; }
    }
    string _SWATCHTYPE = string.Empty;

    public string SWATCHTYPE
    {
        get { return _SWATCHTYPE; }
        set { _SWATCHTYPE = value; }
    }
    Int32 _pono = 0;

    public Int32 Pono
    {
        get { return _pono; }
        set { _pono = value; }
    }
    string _issueddate = string.Empty;

    public string Issueddate
    {
        get { return _issueddate; }
        set { _issueddate = value; }
    }
    DateTime _issuedrolldatetime = DateTime.Now;

    public DateTime Issuedrolldatetime
    {
        get { return _issuedrolldatetime; }
        set { _issuedrolldatetime = value; }
    }
    Int32 _issuedroll = 0;

    public Int32 Issuedroll
    {
        get { return _issuedroll; }
        set { _issuedroll = value; }
    }
    
   
    string _fcyname = string.Empty;

    public string Fcyname
    {
        get { return _fcyname; }
        set { _fcyname = value; }
    }
    decimal _issuedqty = decimal.Zero;

    public decimal Issuedqty
    {
        get { return _issuedqty; }
        set { _issuedqty = value; }
    }
    string _unitqty = string.Empty;

    public string Unitqty
    {
        get { return _unitqty; }
        set { _unitqty = value; }
    }
   
    string _codex = string.Empty;

    public string Codex
    {
        get { return _codex; }
        set { _codex = value; }
    }
  
    string _istransfer = string.Empty;

    public string Istransfer
    {
        get { return _istransfer; }
        set { _istransfer = value; }
    }
    string _isclosed = string.Empty;

    public string Isclosed
    {
        get { return _isclosed; }
        set { _isclosed = value; }
    }
    string _updateusername = string.Empty;

    public string Updateusername
    {
        get { return _updateusername; }
        set { _updateusername = value; }
    }
    string _updatefactoryname = string.Empty;

    public string Updatefactoryname
    {
        get { return _updatefactoryname; }
        set { _updatefactoryname = value; }
    }

    Int32 _pkitemid = 0;

    public Int32 Pkitemid
    {
        get { return _pkitemid; }
        set { _pkitemid = value; }
    }
    Int32 _trimsdono = 0;

    public Int32 Trimsdono
    {
        get { return _trimsdono; }
        set { _trimsdono = value; }
    }
    string _waytype = string.Empty;

    public string Waytype
    {
        get { return _waytype; }
        set { _waytype = value; }
    }
    string _drivername = string.Empty;

    public string Drivername
    {
        get { return _drivername; }
        set { _drivername = value; }
    }
    string _fromfactoryname = string.Empty;

    public string Fromfactoryname
    {
        get { return _fromfactoryname; }
        set { _fromfactoryname = value; }
    }
    string _tofactoryname = string.Empty;

    public string Tofactoryname
    {
        get { return _tofactoryname; }
        set { _tofactoryname = value; }
    }
    Boolean _isactive = false;

    public Boolean Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    decimal _qty = decimal.Zero;

    public decimal Qty1
    {
        get { return _qty; }
        set { _qty = value; }
    }
    
    Int32 _QTY = 0;

    public Int32 QTY
    {
        get { return _QTY; }
        set { _QTY = value; }
    }
    string _PONO1 = string.Empty;

    public string PONO1
    {
        get { return _PONO1; }
        set { _PONO1 = value; }
    }
    Int32 _reserveid = 0;
    Int32 _lpono = 0;

    public Int32 Lpono
    {
        get { return _lpono; }
        set { _lpono = value; }
    }
    public Int32 Reserveid
    {
        get { return _reserveid; }
        set { _reserveid = value; }
    }
    string _barcodenumber = string.Empty;

    public string Barcodenumber
    {
        get { return _barcodenumber; }
        set { _barcodenumber = value; }
    }
    string _optionno = string.Empty;

    public string Optionno
    {
        get { return _optionno; }
        set { _optionno = value; }
    }
    Int32 _codex1 = 0;

    public Int32 CodexRollback
    {
        get { return _codex1; }
        set { _codex1 = value; }
    }
    decimal _rollbackqty = decimal.Zero;

    public decimal Rollbackqty
    {
        get { return _rollbackqty; }
        set { _rollbackqty = value; }
    }
    decimal _balanceqty = decimal.Zero;

    public decimal Balanceqty
    {
        get { return _balanceqty; }
        set { _balanceqty = value; }
    }
    Int32 _fromfcyid = 0;

    public Int32 Fromfcyid
    {
        get { return _fromfcyid; }
        set { _fromfcyid = value; }
    }
    bool _isrollback = true;

    public bool Isrollback
    {
        get { return _isrollback; }
        set { _isrollback = value; }
    }
    Int32 _sampleid = 0;

    public Int32 Sampleid
    {
        get { return _sampleid; }
        set { _sampleid = value; }
    }


    
    string _stocktype = string.Empty;

    public string Stocktype
    {
        get { return _stocktype; }
        set { _stocktype = value; }
    }
    Int32 _awbno = 0;

    public Int32 Awbno
    {
        get { return _awbno; }
        set { _awbno = value; }
    }
    DateTime _lengthdate = DateTime.Now;

    public DateTime Lengthdate
    {
        get { return _lengthdate; }
        set { _lengthdate = value; }
    }
    string _comment = string.Empty;

    public string Comment
    {
        get { return _comment; }
        set { _comment = value; }
    }
   
    string _username = string.Empty;

    public string Username
    {
        get { return _username; }
        set { _username = value; }
    }

    Int32 _lpoitemid = 0;

    public Int32 Lpoitemid
    {
        get { return _lpoitemid; }
        set { _lpoitemid = value; }
    }
    DateTime _bulkshipmentsmpledate = DateTime.Now;

    public DateTime Bulkshipmentsmpledate
    {
        get { return _bulkshipmentsmpledate; }
        set { _bulkshipmentsmpledate = value; }
    }
    DateTime _labdipsexpecteddate = DateTime.Now;

    public DateTime Labdipsexpecteddate
    {
        get { return _labdipsexpecteddate; }
        set { _labdipsexpecteddate = value; }
    }
    string _selectiontype = string.Empty;

    public string Selectiontype
    {
        get { return _selectiontype; }
        set { _selectiontype = value; }
    }
    string _meetingdate = string.Empty;

    public string Meetingdate
    {
        get { return _meetingdate; }
        set { _meetingdate = value; }
    }
    Int32 _brandid = 0;

    public Int32 Brandid
    {
        get { return _brandid; }
        set { _brandid = value; }
    }
    string _SwatchDetails = string.Empty;

    public string SwatchDetails
    {
        get { return _SwatchDetails; }
        set { _SwatchDetails = value; }
    }
    string _REQDATE = string.Empty;

    public string REQDATE
    {
        get { return _REQDATE; }
        set { _REQDATE = value; }
    }
    string _OPTIONREF = string.Empty;

    public string OPTIONREF
    {
        get { return _OPTIONREF; }
        set { _OPTIONREF = value; }
    }
    string _EXPECTEDDATE = string.Empty;

    public string EXPECTEDDATE
    {
        get { return _EXPECTEDDATE; }
        set { _EXPECTEDDATE = value; }
    }
    string _RECEIVEDDATE = string.Empty;

    public string RECEIVEDDATE
    {
        get { return _RECEIVEDDATE; }
        set { _RECEIVEDDATE = value; }
    }
    Int32 _Rid = 0;

    public Int32 Rid
    {
        get { return _Rid; }
        set { _Rid = value; }
    }
    string _senderfcy = string.Empty;

    public string Senderfcy
    {
        get { return _senderfcy; }
        set { _senderfcy = value; }
    }
    string _receiverfcy = string.Empty;

    public string Receiverfcy
    {
        get { return _receiverfcy; }
        set { _receiverfcy = value; }
    }
}
