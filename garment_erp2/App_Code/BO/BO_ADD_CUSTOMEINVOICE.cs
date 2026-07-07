using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


public class BO_ADD_CUSTOMEINVOICE
{
    public BO_ADD_CUSTOMEINVOICE()
    {

    }
    Int32 _customeinvoicceitemid = 0;

    public Int32 Customeinvoicceitemid
    {
        get { return _customeinvoicceitemid; }
        set { _customeinvoicceitemid = value; }
    }
    Int32 _customeinvoiceno = 0;

    public Int32 Customeinvoiceno
    {
        get { return _customeinvoiceno; }
        set { _customeinvoiceno = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }


    Int32 _styleorderitemid = 0;

    public Int32 Styleorderitemid
    {
        get { return _styleorderitemid; }
        set { _styleorderitemid = value; }
    }
    Int32 _qty = 0;

    public Int32 Qty
    {
        get { return _qty; }
        set { _qty = value; }
    }
    decimal _percentage = decimal.Zero;

    public decimal Percentage
    {
        get { return _percentage; }
        set { _percentage = value; }
    }

    DateTime _lastupdate = DateTime.Now;

    public DateTime Lastupdate
    {
        get { return _lastupdate; }
        set { _lastupdate = value; }
    }
    Int32 _dono = 0;

    public Int32 Dono
    {
        get { return _dono; }
        set { _dono = value; }
    }
    string _pcsbaseon = string.Empty;

    public string Pcsbaseon
    {
        get { return _pcsbaseon; }
        set { _pcsbaseon = value; }
    }
    bool _isactive = true;

    public bool Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    Int32 _customeinvoiceid = 0;

    string _customeinvoicepattern = string.Empty;

    public string Customeinvoicepattern
    {
        get { return _customeinvoicepattern; }
        set { _customeinvoicepattern = value; }
    }
    DateTime _customedate = DateTime.Now;

    public DateTime Customedate
    {
        get { return _customedate; }
        set { _customedate = value; }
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
    DateTime _byseadate = DateTime.Now;

    public DateTime Byseadate
    {
        get { return _byseadate; }
        set { _byseadate = value; }
    }
    Int32 _paymentid = 0;

    public Int32 Paymentid
    {
        get { return _paymentid; }
        set { _paymentid = value; }
    }
    string _containerno = string.Empty;

    public string Containerno
    {
        get { return _containerno; }
        set { _containerno = value; }
    }
    string _containersize = string.Empty;

    public string Containersize
    {
        get { return _containersize; }
        set { _containersize = value; }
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
    Int32 _portofloading = 0;

    public Int32 Portofloading
    {
        get { return _portofloading; }
        set { _portofloading = value; }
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

    public decimal Totalamt
    {
        get { return _totalamt; }
        set { _totalamt = value; }
    }
    Int32 _totalpacking = 0;

    public Int32 Totalpacking
    {
        get { return _totalpacking; }
        set { _totalpacking = value; }
    }
    string _packtype = string.Empty;

    public string Packtype
    {
        get { return _packtype; }
        set { _packtype = value; }
    }
    string _shipmode = string.Empty;

    public string Shipmode
    {
        get { return _shipmode; }
        set { _shipmode = value; }
    }
    string _totalgrosswgt = string.Empty;

    public string Totalgrosswgt
    {
        get { return _totalgrosswgt; }
        set { _totalgrosswgt = value; }
    }
    string _totalnetwgt = string.Empty;

    public string Totalnetwgt
    {
        get { return _totalnetwgt; }
        set { _totalnetwgt = value; }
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
    DateTime _lastmodifieddate = DateTime.Now;

    public DateTime Lastmodifieddate
    {
        get { return _lastmodifieddate; }
        set { _lastmodifieddate = value; }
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
    string _from1 = string.Empty;

    public string From1
    {
        get { return _from1; }
        set { _from1 = value; }
    }
    string _to1 = string.Empty;

    public string To1
    {
        get { return _to1; }
        set { _to1 = value; }
    }
    string _awbno = string.Empty;

    public string Awbno
    {
        get { return _awbno; }
        set { _awbno = value; }
    }
    string _totalaminword = string.Empty;

    public string Totalaminword
    {
        get { return _totalaminword; }
        set { _totalaminword = value; }
    }
    decimal _discount = decimal.Zero;

    public decimal Discount
    {
        get { return _discount; }
        set { _discount = value; }
    }
    decimal _finaltotalamt = decimal.Zero;

    public decimal Finaltotalamt
    {
        get { return _finaltotalamt; }
        set { _finaltotalamt = value; }
    }
    string  _portofdestination = string.Empty;

    public string  Portofdestination
    {
        get { return _portofdestination; }
        set { _portofdestination = value; }
    }
    Int32 _totalpallat = 0;

    public Int32 Totalpallat
    {
        get { return _totalpallat; }
        set { _totalpallat = value; }
    }
    string _IGGBUYERORDERNO = string.Empty;

    public string IGGBUYERORDERNO
    {
        get { return _IGGBUYERORDERNO; }
        set { _IGGBUYERORDERNO = value; }
    }
    decimal _discountvalue = decimal.Zero;

    public decimal Discountvalue
    {
        get { return _discountvalue; }
        set { _discountvalue = value; }
    }
    Int32 _challenno = 0;

    public Int32 Challenno
    {
        get { return _challenno; }
        set { _challenno = value; }
    }
    string _totalvolumn = string.Empty;

    public string Totalvolumn
    {
        get { return _totalvolumn; }
        set { _totalvolumn = value; }
    }
    string _asnno = string.Empty;

    public string Asnno
    {
        get { return _asnno; }
        set { _asnno = value; }
    }
    string _discountchargename = string.Empty;

    public string Discountchargename
    {
        get { return _discountchargename; }
        set { _discountchargename = value; }
    }
    bool _isdeleverwarehouse = true;

    public bool Isdeleverwarehouse
    {
        get { return _isdeleverwarehouse; }
        set { _isdeleverwarehouse = value; }
    }
    string _revisedcomment = string.Empty;

    public string Revisedcomment
    {
        get { return _revisedcomment; }
        set { _revisedcomment = value; }
    }
    bool _isfinal = true;

    public bool Isfinal
    {
        get { return _isfinal; }
        set { _isfinal = value; }
    }
    Int32 _ttlpack = 0;

    public Int32 Ttlpack
    {
        get { return _ttlpack; }
        set { _ttlpack = value; }
    }
    decimal _nwpercrtn = decimal.Zero;

    public decimal Nwpercrtn
    {
        get { return _nwpercrtn; }
        set { _nwpercrtn = value; }
    }
    decimal _gwpercrtn = decimal.Zero;

    public decimal Gwpercrtn
    {
        get { return _gwpercrtn; }
        set { _gwpercrtn = value; }
    }
    string _amtinword = string.Empty;

    public string Amtinword
    {
        get { return _amtinword; }
        set { _amtinword = value; }
    }
    string _ttlvolumn = string.Empty;

    public string Ttlvolumn
    {
        get { return _ttlvolumn; }
        set { _ttlvolumn = value; }
    }
    string _custometype = string.Empty;

    public string Custometype
    {
        get { return _custometype; }
        set { _custometype = value; }
    }
}