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

}
