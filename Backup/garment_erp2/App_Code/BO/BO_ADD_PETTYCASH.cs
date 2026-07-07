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


}

