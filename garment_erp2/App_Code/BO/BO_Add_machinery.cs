using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


public class BO_Add_machinery
{
    public BO_Add_machinery()
    {

    }
    string _brandname = string.Empty;

    public string Brandname
    {
        get { return _brandname; }
        set { _brandname = value; }
    }
    Boolean _isactive = false;

    public Boolean Isactive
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
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    string _Workingstatus = string.Empty;

    public string Workingstatus
    {
        get { return _Workingstatus; }
        set { _Workingstatus = value; }
    }
    string _brandtype = string.Empty;

    public string Brandtype
    {
        get { return _brandtype; }
        set { _brandtype = value; }
    }
    string _modelno = string.Empty;

    public string Modelno
    {
        get { return _modelno; }
        set { _modelno = value; }
    }
    string _serialno = string.Empty;

    public string Serialno
    {
        get { return _serialno; }
        set { _serialno = value; }
    }
    Int32 _machinetypeid = 0;

    public Int32 Machinetypeid
    {
        get { return _machinetypeid; }
        set { _machinetypeid = value; }
    }
    Int32 _purqty = 0;

    public Int32 Purqty
    {
        get { return _purqty; }
        set { _purqty = value; }
    }
    decimal _unitprice = decimal.Zero;

    public decimal Unitprice
    {
        get { return _unitprice; }
        set { _unitprice = value; }
    }
    decimal _totalamt = decimal.Zero;

    public decimal Totalamt
    {
        get { return _totalamt; }
        set { _totalamt = value; }
    }
    Int32 _currencyid = 0;

    public Int32 Currencyid
    {
        get { return _currencyid; }
        set { _currencyid = value; }
    }
    Int32 _supplierid = 0;

    public Int32 Supplierid
    {
        get { return _supplierid; }
        set { _supplierid = value; }
    }
    Int32 _fcyid = 0;

    public Int32 Fcyid
    {
        get { return _fcyid; }
        set { _fcyid = value; }
    }
    Int32 _quantity = 0;

    public Int32 Quantity
    {
        get { return _quantity; }
        set { _quantity = value; }
    }
    string _status = string.Empty;

    public string Status
    {
        get { return _status; }
        set { _status = value; }
    }
    string _billofentry = string.Empty;

    public string Billofentry
    {
        get { return _billofentry; }
        set { _billofentry = value; }
    }
    string _invoiceno = string.Empty;

    public string Invoiceno
    {
        get { return _invoiceno; }
        set { _invoiceno = value; }
    }
    string _partydescription = string.Empty;

    public string Partydescription
    {
        get { return _partydescription; }
        set { _partydescription = value; }
    }
    Int32 _bid = 0;

    public Int32 Bid
    {
        get { return _bid; }
        set { _bid = value; }
    }
    string _department = string.Empty;

    public string Department
    {
        get { return _department; }
        set { _department = value; }
    }
    Int32 _deptid = 0;

    public Int32 Deptid
    {
        get { return _deptid; }
        set { _deptid = value; }
    }
    string _suppliername = string.Empty;

    public string Suppliername
    {
        get { return _suppliername; }
        set { _suppliername = value; }
    }
    string _address = string.Empty;

    public string Address
    {
        get { return _address; }
        set { _address = value; }
    }
    string _country = string.Empty;

    public string Country
    {
        get { return _country; }
        set { _country = value; }
    }
    string _emailid = string.Empty;

    public string Emailid
    {
        get { return _emailid; }
        set { _emailid = value; }
    }
    string _mobileno = string.Empty;

    public string Mobileno
    {
        get { return _mobileno; }
        set { _mobileno = value; }
    }
    Int32 _machineunitno = 0;

    public Int32 Machineunitno
    {
        get { return _machineunitno; }
        set { _machineunitno = value; }
    }
    Int32 _fcyidto = 0;

    public Int32 Fcyidto
    {
        get { return _fcyidto; }
        set { _fcyidto = value; }
    }
    string _remark = string.Empty;

    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }
    string _component = string.Empty;

    public string Component
    {
        get { return _component; }
        set { _component = value; }
    }
    string _size = string.Empty;

    public string Size
    {
        get { return _size; }
        set { _size = value; }
    }
    string _ref = string.Empty;

    public string _ref1
    {
        get { return _ref; }
        set { _ref = value; }
    }
    Int32 _COMPONENTID = 0;

    public Int32 COMPONENTID
    {
        get { return _COMPONENTID; }
        set { _COMPONENTID = value; }
    }
    Int32 _subcomponentid = 0;

    public Int32 Subcomponentid
    {
        get { return _subcomponentid; }
        set { _subcomponentid = value; }
    }
    Int32 _machinerefid = 0;

    public Int32 Machinerefid
    {
        get { return _machinerefid; }
        set { _machinerefid = value; }
    }
    Int32 _machinesizeid = 0;

    public Int32 Machinesizeid
    {
        get { return _machinesizeid; }
        set { _machinesizeid = value; }
    }
    string _PURCHASETYPE = string.Empty;

    public string PURCHASETYPE
    {
        get { return _PURCHASETYPE; }
        set { _PURCHASETYPE = value; }
    }
    string _REF = string.Empty;

    public string REF
    {
        get { return _REF; }
        set { _REF = value; }
    }
    Int32 _DISCOUNT = 0;

    public Int32 DISCOUNT
    {
        get { return _DISCOUNT; }
        set { _DISCOUNT = value; }
    }
    decimal _TOTALFINALAMT = decimal.Zero;

    public decimal TOTALFINALAMT
    {
        get { return _TOTALFINALAMT; }
        set { _TOTALFINALAMT = value; }
    }

}
