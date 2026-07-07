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

}

