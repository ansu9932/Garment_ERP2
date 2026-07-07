using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class BO_ADD_PURCHASEOUTSIDE
{
    

    public BO_ADD_PURCHASEOUTSIDE()
    {
        // 
    }
    Int32 _PURCHASEID = 0;

    public Int32 PURCHASEID
    {
        get { return _PURCHASEID; }
        set { _PURCHASEID = value; }
    }
    Int32 _MASTER_BRANDID = 0;

    public Int32 MASTER_BRANDID
    {
        get { return _MASTER_BRANDID; }
        set { _MASTER_BRANDID = value; }
    }
    DateTime _DATETIME = DateTime.Now;

    public DateTime DATETIME
    {
        get { return _DATETIME; }
        set { _DATETIME = value; }
    }
    DateTime _purchasedate = DateTime.Now;

    public DateTime Purchasedate
    {
        get { return _purchasedate; }
        set { _purchasedate = value; }
    }
    Int32 _PRODUCTID = 0;

    public Int32 PRODUCTID
    {
        get { return _PRODUCTID; }
        set { _PRODUCTID = value; }
    }
    string _FITNAME = string.Empty;

    public string FITNAME
    {
        get { return _FITNAME; }
        set { _FITNAME = value; }
    }
    string _FBCOMPOSITION = string.Empty;

    public string FBCOMPOSITION
    {
        get { return _FBCOMPOSITION; }
        set { _FBCOMPOSITION = value; }
    }
    string _FBDETAILS = string.Empty;

    public string FBDETAILS
    {
        get { return _FBDETAILS; }
        set { _FBDETAILS = value; }
    }
    Int32 _QTY = 0;

    public Int32 QTY
    {
        get { return _QTY; }
        set { _QTY = value; }
    }
    decimal _UNITPRICE = decimal.Zero;

    public decimal UNITPRICE
    {
        get { return _UNITPRICE; }
        set { _UNITPRICE = value; }
    }
    decimal _TOTALVALUE = decimal.Zero;

    public decimal TOTALVALUE
    {
        get { return _TOTALVALUE; }
        set { _TOTALVALUE = value; }
    }
    string _PURCHASEBYWHOME = string.Empty;

    public string PURCHASEBYWHOME
    {
        get { return _PURCHASEBYWHOME; }
        set { _PURCHASEBYWHOME = value; }
    }
    Int32 _REGID = 0;

    public Int32 REGID
    {
        get { return _REGID; }
        set { _REGID = value; }
    }
    string _SEASON = string.Empty;

    public string SEASON
    {
        get { return _SEASON; }
        set { _SEASON = value; }
    }
    string _STATUS = string.Empty;

    public string STATUS
    {
        get { return _STATUS; }
        set { _STATUS = value; }
    }
    Int32 _PASSQTY = 0;

    public Int32 PASSQTY
    {
        get { return _PASSQTY; }
        set { _PASSQTY = value; }
    }
    bool _ISACTIVE = true;

    public bool ISACTIVE
    {
        get { return _ISACTIVE; }
        set { _ISACTIVE = value; }
    }
    string _color = string.Empty;

    public string Color
    {
        get { return _color; }
        set { _color = value; }
    }
    string _etfno = string.Empty;

    public string Etfno
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    string _sex = string.Empty;

    public string Sex
    {
        get { return _sex; }
        set { _sex = value; }
    }
    string _styledetails = string.Empty;

    public string Styledetails
    {
        get { return _styledetails; }
        set { _styledetails = value; }
    }
}
