using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;


public class IGGBO_Master
{
    public IGGBO_Master()
    {

    }

    Int32 _CategoryId = 0;

    public Int32 CategoryId
    {
        get { return _CategoryId; }
        set { _CategoryId = value; }
    }
    Int32 _Subcategoryid = 0;

    public Int32 Subcategoryid
    {
        get { return _Subcategoryid; }
        set { _Subcategoryid = value; }
    }

    string _Categoryname = string.Empty;

    public string Categoryname
    {
        get { return _Categoryname; }
        set { _Categoryname = value; }
    }
    string _subcategoryname = string.Empty;

    public string Subcategoryname
    {
        get { return _subcategoryname; }
        set { _subcategoryname = value; }
    }
    bool _isactive = true;

    public bool Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }

    string _iggfabref = string.Empty;

    public string Iggfabref
    {
        get { return _iggfabref; }
        set { _iggfabref = value; }
    }
    string _ghqstyleno = string.Empty;

    public string Ghqstyleno
    {
        get { return _ghqstyleno; }
        set { _ghqstyleno = value; }
    }
    string _iggstyleno = string.Empty;

    public string Iggstyleno
    {
        get { return _iggstyleno; }
        set { _iggstyleno = value; }
    }
    string _itemdescription = string.Empty;

    public string Itemdescription
    {
        get { return _itemdescription; }
        set { _itemdescription = value; }
    }
    Int32 _COLORID = 0;

    public Int32 COLORID
    {
        get { return _COLORID; }
        set { _COLORID = value; }
    }
    Int32 _ProductID = 0;

    public Int32 ProductID
    {
        get { return _ProductID; }
        set { _ProductID = value; }
    }

}