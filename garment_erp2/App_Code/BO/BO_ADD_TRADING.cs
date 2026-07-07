using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class BO_ADD_TRADING
{
    public BO_ADD_TRADING()
    {

    }
    string _mode = string.Empty;

    public string Mode
    {
        get { return _mode; }
        set { _mode = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _master_brandid = 0;

    public Int32 Master_brandid
    {
        get { return _master_brandid; }
        set { _master_brandid = value; }
    }
    Int32 _productid = 0;

    public Int32 Productid
    {
        get { return _productid; }
        set { _productid = value; }
    }
    string _color = string.Empty;

    public string Color
    {
        get { return _color; }
        set { _color = value; }
    }
    string _size = string.Empty;

    public string Size
    {
        get { return _size; }
        set { _size = value; }
    }
    Int32 _qty = 0;

    public Int32 Qty
    {
        get { return _qty; }
        set { _qty = value; }
    }
    decimal _buyingprice = decimal.Zero;

    public decimal Buyingprice
    {
        get { return _buyingprice; }
        set { _buyingprice = value; }
    }
    decimal _sellingprice = decimal.Zero;

    public decimal Sellingprice
    {
        get { return _sellingprice; }
        set { _sellingprice = value; }
    }
    decimal _ttlamt = decimal.Zero;

    public decimal Ttlamt
    {
        get { return _ttlamt; }
        set { _ttlamt = value; }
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
    string _status = string.Empty;

    public string Status
    {
        get { return _status; }
        set { _status = value; }
    }
    string _confirmusername = string.Empty;

    public string Confirmusername
    {
        get { return _confirmusername; }
        set { _confirmusername = value; }
    }
    DateTime _confirdatetime = DateTime.Now;

    public DateTime Confirdatetime
    {
        get { return _confirdatetime; }
        set { _confirdatetime = value; }
    }
    string _itemdescription = string.Empty;

    public string Itemdescription
    {
        get { return _itemdescription; }
        set { _itemdescription = value; }
    }
    string _confirmremark = string.Empty;

    public string Confirmremark
    {
        get { return _confirmremark; }
        set { _confirmremark = value; }
    }
    Int32 _tradingid = 0;

    public Int32 Tradingid
    {
        get { return _tradingid; }
        set { _tradingid = value; }
    }
    string _companyname = string.Empty;

    public string Companyname
    {
        get { return _companyname; }
        set { _companyname = value; }
    }
    string _brandname = string.Empty;

    public string Brandname
    {
        get { return _brandname; }
        set { _brandname = value; }
    }
    Int32 _buyingcurrencyid = 0;

    public Int32 Buyingcurrencyid
    {
        get { return _buyingcurrencyid; }
        set { _buyingcurrencyid = value; }
    }
    Int32 _sellingcurrencyid = 0;

    public Int32 Sellingcurrencyid
    {
        get { return _sellingcurrencyid; }
        set { _sellingcurrencyid = value; }
    }
    DateTime _supplierdeleverydate = DateTime.Now;

    public DateTime Supplierdeleverydate
    {
        get { return _supplierdeleverydate; }
        set { _supplierdeleverydate = value; }
    }
    string _buyingshipmode = string.Empty;

    public string Buyingshipmode
    {
        get { return _buyingshipmode; }
        set { _buyingshipmode = value; }
    }
    Int32 _tradingbuyingtermsid = 0;

    public Int32 Tradingbuyingtermsid
    {
        get { return _tradingbuyingtermsid; }
        set { _tradingbuyingtermsid = value; }
    }
    DateTime _supplierintodate = DateTime.Now;

    public DateTime Supplierintodate
    {
        get { return _supplierintodate; }
        set { _supplierintodate = value; }
    }
    Int32 _sellingpaymenttermsid = 0;

    public Int32 Sellingpaymenttermsid
    {
        get { return _sellingpaymenttermsid; }
        set { _sellingpaymenttermsid = value; }
    }
    DateTime _sellingdeleverydate = DateTime.Now;

    public DateTime Sellingdeleverydate
    {
        get { return _sellingdeleverydate; }
        set { _sellingdeleverydate = value; }
    }
    string _sellingsihpmode = string.Empty;

    public string Sellingsihpmode
    {
        get { return _sellingsihpmode; }
        set { _sellingsihpmode = value; }
    }
    DateTime _sellingintodate = DateTime.Now;

    public DateTime Sellingintodate
    {
        get { return _sellingintodate; }
        set { _sellingintodate = value; }
    }
    Int32 _supplierid = 0;

    public Int32 Supplierid
    {
        get { return _supplierid; }
        set { _supplierid = value; }
    }
    string _donumber = string.Empty;

    public string Donumber
    {
        get { return _donumber; }
        set { _donumber = value; }
    }

    string _tradingsupplier = string.Empty;

    public string Tradingsupplier
    {
        get { return _tradingsupplier; }
        set { _tradingsupplier = value; }
    }
    string _buyingtermsandcondition = string.Empty;

    public string Buyingtermsandcondition
    {
        get { return _buyingtermsandcondition; }
        set { _buyingtermsandcondition = value; }
    }

    string _shpmode = string.Empty;
    string _portofdischarge = string.Empty;
    string _generateinstruction = string.Empty;
    string _packinginstruction = string.Empty;
    string _specialinstruction = string.Empty;

    public string Uom
    {
        get
        {
            return _uom;
        }

        set
        {
            _uom = value;
        }
    }

    public string Shpmode
    {
        get
        {
            return _shpmode;
        }

        set
        {
            _shpmode = value;
        }
    }

    public string Portofdischarge
    {
        get
        {
            return _portofdischarge;
        }

        set
        {
            _portofdischarge = value;
        }
    }

    public string Generateinstruction
    {
        get
        {
            return _generateinstruction;
        }

        set
        {
            _generateinstruction = value;
        }
    }

    public string Packinginstruction
    {
        get
        {
            return _packinginstruction;
        }

        set
        {
            _packinginstruction = value;
        }
    }

    public string Specialinstruction
    {
        get
        {
            return _specialinstruction;
        }

        set
        {
            _specialinstruction = value;
        }
    }

    string _uom = string.Empty;

}

