using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


public class BO_ADD_BOMLIST
{
    public BO_ADD_BOMLIST()
    {

    }
    Int32 _trmid = 0;

    public Int32 Trmid
    {
        get { return _trmid; }
        set { _trmid = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _subcategoryid = 0;

    public Int32 Subcategoryid
    {
        get { return _subcategoryid; }
        set { _subcategoryid = value; }
    }
    string _itemreferencename = string.Empty;

    public string Itemreferencename
    {
        get { return _itemreferencename; }
        set { _itemreferencename = value; }
    }
    string _SIZE = string.Empty;

    public string SIZE
    {
        get { return _SIZE; }
        set { _SIZE = value; }
    }
    string _ITEMCOLOR = string.Empty;

    public string ITEMCOLOR
    {
        get { return _ITEMCOLOR; }
        set { _ITEMCOLOR = value; }
    }
    string _shadereference = string.Empty;

    public string Shadereference
    {
        get { return _shadereference; }
        set { _shadereference = value; }
    }
    Int32 _trimunitid = 0;

    public Int32 Trimunitid
    {
        get { return _trimunitid; }
        set { _trimunitid = value; }
    }
    decimal _trimsqtyperpack = decimal.Zero;

    public decimal Trimsqtyperpack
    {
        get { return _trimsqtyperpack; }
        set { _trimsqtyperpack = value; }
    }
    string _operandby = string.Empty;

    public string Operandby
    {
        get { return _operandby; }
        set { _operandby = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    bool _isactive = true;

    public bool Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    string _itemdescription = string.Empty;

    public string Itemdescription
    {
        get { return _itemdescription; }
        set { _itemdescription = value; }
    }
    decimal _Unitprice = decimal.Zero;

    public decimal Unitprice
    {
        get { return _Unitprice; }
        set { _Unitprice = value; }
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
    byte[] _image = new byte[0];

    public byte[] Image
    {
        get { return _image; }
        set { _image = value; }
    }

}
