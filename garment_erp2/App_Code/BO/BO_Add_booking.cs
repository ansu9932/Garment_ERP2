using System;
using System.Data;
using System.Configuration;
using System.Web;

/// <summary>
/// Summary description for Add_DegreeBO
/// </summary>
public class BO_Add_booking
{
    public BO_Add_booking()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    string tlength = string.Empty;

    public string Tlength
    {
        get { return tlength; }
        set { tlength = value; }
    }

    string qty = string.Empty;

    public string Qty
    {
        get { return qty; }
        set { qty = value; }
    }

    string awb = string.Empty;
    public string AWB
    {
        get { return awb; }
        set { awb = value; }
    }
    int _sampleid = 0;

    public int Sampleid
    {
        get { return _sampleid; }
        set { _sampleid = value; }
    }
    DateTime _date = DateTime.Now;

    public DateTime Date
    {
        get { return _date; }
        set { _date = value; }
    }
    string _comment = string.Empty;

    public string Comment
    {
        get { return _comment; }
        set { _comment = value; }
    }
    DateTime _dispatdate = DateTime.Now;
    public DateTime DispatchDate
    {
        get { return _dispatdate; }
        set { _dispatdate = value; }
    }
    bool  _result =false;

    public bool Result
    {
        get { return _result; }
        set { _result = value; }
    }

    string _remark = string.Empty;

    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }

    DateTime _DATETIME = DateTime.Now;

    public DateTime DATETIME
    {
        get { return _DATETIME; }
        set { _DATETIME = value; }
    }
    string _commentlist = string.Empty;

    public string Commentlist
    {
        get { return _commentlist; }
        set { _commentlist = value; }
    }
    string _username = string.Empty;

    public string Username
    {
        get { return _username; }
        set { _username = value; }
    }
    Int32 _smpleid = 0;

    public Int32 Smpleid
    {
        get { return _smpleid; }
        set { _smpleid = value; }
    }
    Int32 _moqpercolor = 0;

    public Int32 Moqpercolor
    {
        get { return _moqpercolor; }
        set { _moqpercolor = value; }
    }
    Int32 _moqperqty = 0;

    public Int32 Moqperqty
    {
        get { return _moqperqty; }
        set { _moqperqty = value; }
    }
    string _leadtime = string.Empty;

    public string Leadtime
    {
        get { return _leadtime; }
        set { _leadtime = value; }
    }
    string _fbprice = string.Empty;

    public string Fbprice
    {
        get { return _fbprice; }
        set { _fbprice = value; }
    }
    decimal _companytargetprice = decimal.Zero;

    public decimal Companytargetprice
    {
        get { return _companytargetprice; }
        set { _companytargetprice = value; }
    }
    decimal _buyertargetprice = decimal.Zero;

    public decimal Buyertargetprice
    {
        get { return _buyertargetprice; }
        set { _buyertargetprice = value; }
    }
    string _commenttype = string.Empty;

    public string Commenttype
    {
        get { return _commenttype; }
        set { _commenttype = value; }
    }

}
