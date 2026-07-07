using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class BO_ADD_ACCOUNTINVOICE
{
    public BO_ADD_ACCOUNTINVOICE()
    {

    }
    Int32 _invoiceno = 0;

    public Int32 Invoiceno
    {
        get { return _invoiceno; }
        set { _invoiceno = value; }
    }

    string _invoicepattern = string.Empty;

    public string Invoicepattern
    {
        get { return _invoicepattern; }
        set { _invoicepattern = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _bankid = 0;

    public Int32 Bankid
    {
        get { return _bankid; }
        set { _bankid = value; }
    }
    Int32 _customerid = 0;

    public Int32 Customerid
    {
        get { return _customerid; }
        set { _customerid = value; }
    }
    Int32 _brandid = 0;

    public Int32 Brandid
    {
        get { return _brandid; }
        set { _brandid = value; }
    }
    string _byseaon = string.Empty;

    public string Byseaon
    {
        get { return _byseaon; }
        set { _byseaon = value; }
    }
    Int32 _paymentid = 0;

    public Int32 Paymentid
    {
        get { return _paymentid; }
        set { _paymentid = value; }
    }
    Int32 _containerid = 0;

    public Int32 Containerid
    {
        get { return _containerid; }
        set { _containerid = value; }
    }
    string _vessel = string.Empty;

    public string Vessel
    {
        get { return _vessel; }
        set { _vessel = value; }
    }
    string _voy = string.Empty;

    public string Voy
    {
        get { return _voy; }
        set { _voy = value; }
    }
    Int32 _portid = 0;

    public Int32 Portid
    {
        get { return _portid; }
        set { _portid = value; }
    }
    string _year = string.Empty;

    public string Year
    {
        get { return _year; }
        set { _year = value; }
    }
    Int32 _hscodeid = 0;

    public Int32 Hscodeid
    {
        get { return _hscodeid; }
        set { _hscodeid = value; }
    }
    Int32 _bookitemid = 0;

    public Int32 Bookitemid
    {
        get { return _bookitemid; }
        set { _bookitemid = value; }
    }
    Int32 _poid = 0;

    public Int32 Poid
    {
        get { return _poid; }
        set { _poid = value; }
    }
    Int32 _totalpcs = 0;

    public Int32 Totalpcs
    {
        get { return _totalpcs; }
        set { _totalpcs = value; }
    }
    decimal _totalamt = decimal.Zero;
    decimal _totalamtaed = decimal.Zero;

    public decimal Totalamt
    {
        get { return _totalamt; }
        set { _totalamt = value; }
    }
    string _shipmode = string.Empty;

    public string Shipmode
    {
        get { return _shipmode; }
        set { _shipmode = value; }
    }
    string _totalgrossweight = string.Empty;

    public string Totalgrossweight
    {
        get { return _totalgrossweight; }
        set { _totalgrossweight = value; }
    }
    decimal _oprvalue = decimal.Zero;

    public decimal Oprvalue
    {
        get { return _oprvalue; }
        set { _oprvalue = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    string _remark = string.Empty;

    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }
    Int32 _fcyid = 0;

    public Int32 Fcyid
    {
        get { return _fcyid; }
        set { _fcyid = value; }
    }
    string _awbno = string.Empty;

    public string Awbno
    {
        get { return _awbno; }
        set { _awbno = value; }
    }
    Int32 _totalpacking = 0;

    public Int32 Totalpacking
    {
        get { return _totalpacking; }
        set { _totalpacking = value; }
    }
    string _portofdestination = string.Empty;

    public string Portofdestination
    {
        get { return _portofdestination; }
        set { _portofdestination = value; }
    }
    string _containernumber = string.Empty;

    public string Containernumber
    {
        get { return _containernumber; }
        set { _containernumber = value; }
    }
    string _containersize = string.Empty;

    public string Containersize
    {
        get { return _containersize; }
        set { _containersize = value; }
    }
    string _amtinword = string.Empty;
    string _amtinwordaed = string.Empty;

    public string Amtinword
    {
        get { return _amtinword; }
        set { _amtinword = value; }
    }
    decimal _finalamt = decimal.Zero;

    public decimal Finalamt
    {
        get { return _finalamt; }
        set { _finalamt = value; }
    }
    decimal _discount = decimal.Zero;

    public decimal Discount
    {
        get { return _discount; }
        set { _discount = value; }
    }
    string _totalnw = string.Empty;

    public string Totalnw
    {
        get { return _totalnw; }
        set { _totalnw = value; }
    }
    string _totalpallat = string.Empty;

    public string Totalpallat
    {
        get { return _totalpallat; }
        set { _totalpallat = value; }
    }
    Int32 _invoicedonumber = 0;

    public Int32 Invoicedonumber
    {
        get { return _invoicedonumber; }
        set { _invoicedonumber = value; }
    }
    string _waytype = string.Empty;

    public string Waytype
    {
        get { return _waytype; }
        set { _waytype = value; }
    }
    string _towhom = string.Empty;

    public string Towhom
    {
        get { return _towhom; }
        set { _towhom = value; }
    }

    string _BRANDNAME = string.Empty;

    public string BRANDNAME
    {
        get { return _BRANDNAME; }
        set { _BRANDNAME = value; }
    }
    decimal _discountvalue = decimal.Zero;

    public decimal Discountvalue
    {
        get { return _discountvalue; }
        set { _discountvalue = value; }
    }
    string _Currency = string.Empty;
    string _iggorderno = string.Empty;

    public string Iggorderno
    {
        get { return _iggorderno; }
        set { _iggorderno = value; }
    }
    Int32 _dono = 0;

    public Int32 Dono
    {
        get { return _dono; }
        set { _dono = value; }
    }
    string _discountchargename = string.Empty;

    public string Discountchargename
    {
        get { return _discountchargename; }
        set { _discountchargename = value; }
    }
    string _totalvolun = string.Empty;

    public string Totalvolun
    {
        get { return _totalvolun; }
        set { _totalvolun = value; }
    }
    string _asnno = string.Empty;

    public string Asnno
    {
        get { return _asnno; }
        set { _asnno = value; }
    }
    decimal _paymentreceived = decimal.Zero;

    public decimal Paymentreceived
    {
        get { return _paymentreceived; }
        set { _paymentreceived = value; }
    }
    string _paymentdate = string.Empty;

    public string Paymentdate
    {
        get { return _paymentdate; }
        set { _paymentdate = value; }
    }
    string _paymentremark = string.Empty;

    public string Paymentremark
    {
        get { return _paymentremark; }
        set { _paymentremark = value; }
    }
    string _paymentemtailprof = string.Empty;

    public string Paymentemtailprof
    {
        get { return _paymentemtailprof; }
        set { _paymentemtailprof = value; }
    }
    Int32 _tminvoice = 0;

    public Int32 Tminvoice
    {
        get { return _tminvoice; }
        set { _tminvoice = value; }
    }
    string _paymentbywhom = string.Empty;

    public string Paymentbywhom
    {
        get { return _paymentbywhom; }
        set { _paymentbywhom = value; }
    }
    string _paymentttlreference = string.Empty;

    public string Paymentttlreference
    {
        get { return _paymentttlreference; }
        set { _paymentttlreference = value; }
    }
    string _paymenttallyno = string.Empty;

    public string Paymenttallyno
    {
        get { return _paymenttallyno; }
        set { _paymenttallyno = value; }
    }

    DateTime _hdoverdate = DateTime.Now;

    public DateTime Hdoverdate
    {
        get { return _hdoverdate; }
        set { _hdoverdate = value; }
    }
    string _additionalchargename = string.Empty;

    public string Additionalchargename
    {
        get { return _additionalchargename; }
        set { _additionalchargename = value; }
    }
    string _DeleveryTerms = string.Empty;
    decimal _additionvalue = decimal.Zero;

    public decimal Additionvalue
    {
        get { return _additionvalue; }
        set { _additionvalue = value; }
    }

    Int32 _invindiaid = 0;

    public Int32 Invindiaid
    {
        get { return _invindiaid; }
        set { _invindiaid = value; }
    }
    Int32 _lpoitemid = 0;

    public Int32 Lpoitemid
    {
        get { return _lpoitemid; }
        set { _lpoitemid = value; }
    }
    string _rowmaterialtype = string.Empty;

    public string Rowmaterialtype
    {
        get { return _rowmaterialtype; }
        set { _rowmaterialtype = value; }
    }
    decimal _invoiceqty = decimal.Zero;

    public decimal Invoiceqty
    {
        get { return _invoiceqty; }
        set { _invoiceqty = value; }
    }
    string _invoicedate = string.Empty;

    public string Invoicedate
    {
        get { return _invoicedate; }
        set { _invoicedate = value; }
    }
    decimal _NW = decimal.Zero;

    public decimal NW
    {
        get { return _NW; }
        set { _NW = value; }
    }
    decimal _GW = decimal.Zero;

    public decimal GW
    {
        get { return _GW; }
        set { _GW = value; }
    }
    Int32 _TTLROLL = 0;

    public Int32 TTLROLL
    {
        get { return _TTLROLL; }
        set { _TTLROLL = value; }
    }
    string _shipby = string.Empty;

    public string Shipby
    {
        get { return _shipby; }
        set { _shipby = value; }
    }
    string _portofdestination1 = string.Empty;

    public string Portofdestination1
    {
        get { return _portofdestination1; }
        set { _portofdestination1 = value; }
    }
    decimal _totalqty = decimal.Zero;

    public decimal Totalqty
    {
        get { return _totalqty; }
        set { _totalqty = value; }
    }
   

    string _AmountInWord = string.Empty;

    public string AmountInWord
    {
        get { return _AmountInWord; }
        set { _AmountInWord = value; }
    }
    string _TTLPACKAGES = string.Empty;

    public string TTLPACKAGES
    {
        get { return _TTLPACKAGES; }
        set { _TTLPACKAGES = value; }
    }
    decimal _TTLGW = decimal.Zero;

    public decimal TTLGW
    {
        get { return _TTLGW; }
        set { _TTLGW = value; }
    }
    decimal _TTLNW = decimal.Zero;

    public decimal TTLNW
    {
        get { return _TTLNW; }
        set { _TTLNW = value; }
    }
    DateTime _invoicedate1 = DateTime.Now;

    public DateTime Invoicedate1
    {
        get { return _invoicedate1; }
        set { _invoicedate1 = value; }
    }
    string _shipbyon = string.Empty;

    public string Shipbyon
    {
        get { return _shipbyon; }
        set { _shipbyon = value; }
    }
    string _ttlvolumn = string.Empty;

    public string Ttlvolumn
    {
        get { return _ttlvolumn; }
        set { _ttlvolumn = value; }
    }
    string _supplierinv = string.Empty;

    public string Supplierinv
    {
        get { return _supplierinv; }
        set { _supplierinv = value; }
    }

    Int32 _SampleID = 0;

    public Int32 SampleID
    {
        get { return _SampleID; }
        set { _SampleID = value; }
    }
    decimal _UnitPrice = decimal.Zero;

    public decimal UnitPrice
    {
        get { return _UnitPrice; }
        set { _UnitPrice = value; }
    }
    string _BuyerStyleName = string.Empty;

    public string BuyerStyleName
    {
        get { return _BuyerStyleName; }
        set { _BuyerStyleName = value; }
    }
    string _BuyerOrderNo = string.Empty;

    public string BuyerOrderNo
    {
        get { return _BuyerOrderNo; }
        set { _BuyerOrderNo = value; }
    }
    string _Color = string.Empty;

    public string Color
    {
        get { return _Color; }
        set { _Color = value; }
    }
    Int32 _SMSQty = 0;

    public Int32 SMSQty
    {
        get { return _SMSQty; }
        set { _SMSQty = value; }
    }

    string _INVOICETYEP = string.Empty;

    public string INVOICETYEP
    {
        get { return _INVOICETYEP; }
        set { _INVOICETYEP = value; }
    }
    string _ItemDescription = string.Empty;

    public string ItemDescription
    {
        get { return _ItemDescription; }
        set { _ItemDescription = value; }
    }
    string _Username = string.Empty;

    public string Username
    {
        get { return _Username; }
        set { _Username = value; }
    }
    
    string _fromfactoryname = string.Empty;

    public string Fromfactoryname
    {
        get { return _fromfactoryname; }
        set { _fromfactoryname = value; }
    }
    string _vehicleno = string.Empty;

    public string Vehicleno
    {
        get { return _vehicleno; }
        set { _vehicleno = value; }
    }
    string _blno = string.Empty;

    public string Blno
    {
        get { return _blno; }
        set { _blno = value; }
    }


    string _drivername = string.Empty;

    public string Drivername
    {
        get { return _drivername; }
        set { _drivername = value; }
    }
    string _doraisebaseon = string.Empty;

    public string Doraisebaseon
    {
        get { return _doraisebaseon; }
        set { _doraisebaseon = value; }
    }
    Int32 _custid = 0;

    public Int32 Custid
    {
        get { return _custid; }
        set { _custid = value; }
    }
    string _deleveryterms = string.Empty;

    public string Deleveryterms
    {
        get { return _deleveryterms; }
        set { _deleveryterms = value; }
    }
    string _operand = string.Empty;

    string _PONO = string.Empty;

    public string OtherChg
    {
        get
        {
            return _OtherChg;
        }

        set
        {
            _OtherChg = value;
        }
    }

    public decimal OtherChgAmt
    {
        get
        {
            return _OtherChgAmt;
        }

        set
        {
            _OtherChgAmt = value;
        }
    }

    public string DeleveryTerms
    {
        get
        {
            return _DeleveryTerms;
        }

        set
        {
            _DeleveryTerms = value;
        }
    }

    public string Operand
    {
        get
        {
            return _operand;
        }

        set
        {
            _operand = value;
        }
    }

    public decimal AdditionalChgAmt
    {
        get
        {
            return _AdditionalChgAmt;
        }

        set
        {
            _AdditionalChgAmt = value;
        }
    }

    public string TYPE
    {
        get
        {
            return _TYPE;
        }

        set
        {
            _TYPE = value;
        }
    }

    public string CountryOfOriginal
    {
        get
        {
            return _CountryOfOriginal;
        }

        set
        {
            _CountryOfOriginal = value;
        }
    }

    public string Backtobackinvoiceno
    {
        get
        {
            return _backtobackinvoiceno;
        }

        set
        {
            _backtobackinvoiceno = value;
        }
    }

    public string PONO
    {
        get
        {
            return _PONO;
        }

        set
        {
            _PONO = value;
        }
    }

    public string Currency
    {
        get
        {
            return _Currency;
        }

        set
        {
            _Currency = value;
        }
    }

    public decimal Totalamtaed
    {
        get
        {
            return _totalamtaed;
        }

        set
        {
            _totalamtaed = value;
        }
    }

    public string Amtinwordaed
    {
        get
        {
            return _amtinwordaed;
        }

        set
        {
            _amtinwordaed = value;
        }
    }

    public string Ctg
    {
        get
        {
            return _ctg;
        }

        set
        {
            _ctg = value;
        }
    }

    string _OtherChg = string.Empty;
    decimal _OtherChgAmt = decimal.Zero;
    string _TYPE = string.Empty;
    decimal _AdditionalChgAmt = decimal.Zero;

    string _CountryOfOriginal = string.Empty;

    string _backtobackinvoiceno = string.Empty;


    string _ctg = string.Empty;
}

