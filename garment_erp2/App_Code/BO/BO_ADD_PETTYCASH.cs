using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class BO_ADD_PETTYCASH
{
    public BO_ADD_PETTYCASH()
    {
        //CONSTRUCTOR
    }

    public BO_ADD_PETTYCASH(string _buyercode)
    {
        this._buyercode = _buyercode;
    }

    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _pettycastid = 0;

    public Int32 Pettycastid
    {
        get { return _pettycastid; }
        set { _pettycastid = value; }
    }
    Int32 _requestby = 0;

    public Int32 Requestby
    {
        get { return _requestby; }
        set { _requestby = value; }
    }
    string _requestedfor = string.Empty;

    public string Requestedfor
    {
        get { return _requestedfor; }
        set { _requestedfor = value; }
    }
    Int32 _petteycashcategroyid = 0;

    public Int32 Petteycashcategroyid
    {
        get { return _petteycashcategroyid; }
        set { _petteycashcategroyid = value; }
    }
    string _idno = string.Empty;

    public string Idno
    {
        get { return _idno; }
        set { _idno = value; }
    }
    string _periodfrom = string.Empty;

    public string Periodfrom
    {
        get { return _periodfrom; }
        set { _periodfrom = value; }
    }
    string _periodto = string.Empty;

    public string Periodto
    {
        get { return _periodto; }
        set { _periodto = value; }
    }
    string _details = string.Empty;

    public string Details
    {
        get { return _details; }
        set { _details = value; }
    }
    string _invoiceno = string.Empty;

    public string Invoiceno
    {
        get { return _invoiceno; }
        set { _invoiceno = value; }
    }
    Int32 _supplierid = 0;

    public Int32 Supplierid
    {
        get { return _supplierid; }
        set { _supplierid = value; }
    }
    string _billno = string.Empty;

    public string Billno
    {
        get { return _billno; }
        set { _billno = value; }
    }
    decimal _requestamt = decimal.Zero;

    public decimal Requestamt
    {
        get { return _requestamt; }
        set { _requestamt = value; }
    }
    decimal _totalamt = decimal.Zero;

    public decimal Totalamt
    {
        get { return _totalamt; }
        set { _totalamt = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    string _isapproved = string.Empty;

    public string Isapproved
    {
        get { return _isapproved; }
        set { _isapproved = value; }
    }
    string _approvedbywhom = string.Empty;

    public string Approvedbywhom
    {
        get { return _approvedbywhom; }
        set { _approvedbywhom = value; }
    }
    string _suppliername = string.Empty;

    public string Suppliername
    {
        get { return _suppliername; }
        set { _suppliername = value; }
    }
    string _categoryname = string.Empty;

    public string Categoryname
    {
        get { return _categoryname; }
        set { _categoryname = value; }
    }
    bool _isactive = false;

    public bool Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    string _pettrycashtellyno = string.Empty;

    public string Pettrycashtellyno
    {
        get { return _pettrycashtellyno; }
        set { _pettrycashtellyno = value; }
    }
    Int32 _fcyid = 0;

    public Int32 Fcyid
    {
        get { return _fcyid; }
        set { _fcyid = value; }
    }
    string _cashtype = string.Empty;

    public string Cashtype
    {
        get { return _cashtype; }
        set { _cashtype = value; }
    }
    Int32 _subcategoryid = 0;

    public Int32 Subcategoryid
    {
        get { return _subcategoryid; }
        set { _subcategoryid = value; }
    }
    string _subcategoryname = string.Empty;

    public string Subcategoryname
    {
        get { return _subcategoryname; }
        set { _subcategoryname = value; }
    }
    Int32 _categoryid = 0;

    public Int32 Categoryid
    {
        get { return _categoryid; }
        set { _categoryid = value; }
    }
    Int32 _deptid = 0;

    public Int32 Deptid
    {
        get { return _deptid; }
        set { _deptid = value; }
    }
    decimal _creaditamount = decimal.Zero;

    public decimal Creaditamount
    {
        get { return _creaditamount; }
        set { _creaditamount = value; }
    }
    decimal _debitamount = decimal.Zero;

    public decimal Debitamount
    {
        get { return _debitamount; }
        set { _debitamount = value; }
    }
    decimal _balanceamt = decimal.Zero;

    public decimal Balanceamt
    {
        get { return _balanceamt; }
        set { _balanceamt = value; }
    }

    Int32 _empid = 0;

    public Int32 Empid
    {
        get { return _empid; }
        set { _empid = value; }
    }
    string _Remark = string.Empty;

    public string Remark
    {
        get { return _Remark; }
        set { _Remark = value; }
    }
    string _paymentmode = string.Empty;

    public string Paymentmode
    {
        get { return _paymentmode; }
        set { _paymentmode = value; }
    }

    Int32 _Unititemid = 0;

    public Int32 Unititemid
    {
        get { return _Unititemid; }
        set { _Unititemid = value; }
    }
    string _TellyDate = string.Empty;

    public string TellyDate
    {
        get { return _TellyDate; }
        set { _TellyDate = value; }
    }
    string _TellyVoucherNo = string.Empty;

    public string TellyVoucherNo
    {
        get { return _TellyVoucherNo; }
        set { _TellyVoucherNo = value; }
    }
    string _Chequeno = string.Empty;

    public string Chequeno
    {
        get { return _Chequeno; }
        set { _Chequeno = value; }
    }
    Int32 _Requestid = 0;

    public string Buyercode
    {
        get
        {
            return _buyercode;
        }

        set
        {
            _buyercode = value;
        }
    }

    public int Requestid
    {
        get
        {
            return _Requestid;
        }

        set
        {
            _Requestid = value;
        }
    }

    string _buyercode = string.Empty;
}

