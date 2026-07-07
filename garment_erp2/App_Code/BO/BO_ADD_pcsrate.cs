using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class BO_ADD_pcsrate
{
    public BO_ADD_pcsrate() { }

    decimal _Targetqty = decimal.Zero;
    Int32 _factoryid = 0;
    Int32 _productionid = 0;
    decimal _achieveqty = decimal.Zero;
    string _productiondate = string.Empty;

    public Int32 Productionid
    {
        get { return _productionid; }
        set { _productionid = value; }
    }
    DateTime datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return datetime; }
        set { datetime = value; }
    }
    Int32 _opno = 0;

    public Int32 Opno
    {
        get { return _opno; }
        set { _opno = value; }
    }
    decimal _rate = decimal.Zero;

    public decimal Rate
    {
        get { return _rate; }
        set { _rate = value; }
    }
    Int32 _pono = 0;

    public Int32 Pono
    {
        get { return _pono; }
        set { _pono = value; }
    }
    bool _issample = false;

    public bool Issample
    {
        get { return _issample; }
        set { _issample = value; }
    }

    bool _isactive = true;

    public bool Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    DateTime _lastupdatedate = DateTime.Now;

    public DateTime Lastupdatedate
    {
        get { return _lastupdatedate; }
        set { _lastupdatedate = value; }
    }
    Int32 _transactionid = 0;

    public Int32 Transactionid
    {
        get { return _transactionid; }
        set { _transactionid = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime1
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    DateTime _transactiondate = DateTime.Now;

    public DateTime Transactiondate
    {
        get { return _transactiondate; }
        set { _transactiondate = value; }
    }
    Int32 _emtid = 0;

    public Int32 Emtid
    {
        get { return _emtid; }
        set { _emtid = value; }
    }
    Int32 _qty = 0;

    public Int32 Qty
    {
        get { return _qty; }
        set { _qty = value; }
    }
    decimal _totalamt = decimal.Zero;

    public decimal Totalamt
    {
        get { return _totalamt; }
        set { _totalamt = value; }
    }
    string _operationname = string.Empty;

    public string Operationname
    {
        get { return _operationname; }
        set { _operationname = value; }
    }
    Int32 _PERCENTAGE = 0;

    public Int32 PERCENTAGE
    {
        get { return _PERCENTAGE; }
        set { _PERCENTAGE = value; }
    }
    Int32 _SampleID = 0;

    public Int32 SampleID
    {
        get { return _SampleID; }
        set { _SampleID = value; }
    }

    public int Factoryid
    {
        get
        {
            return _factoryid;
        }

        set
        {
            _factoryid = value;
        }
    }

    public decimal Targetqty
    {
        get
        {
            return _Targetqty;
        }

        set
        {
            _Targetqty = value;
        }
    }

    public string Productiondate
    {
        get
        {
            return _productiondate;
        }

        set
        {
            _productiondate = value;
        }
    }

    public decimal Achieveqty
    {
        get
        {
            return _achieveqty;
        }

        set
        {
            _achieveqty = value;
        }
    }
}

