using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class BO_Add_productionbarcodeprocess
{

    public BO_Add_productionbarcodeprocess()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    Int32 _opid = 0;

    public Int32 Opid
    {
        get { return _opid; }
        set { _opid = value; }
    }

    Int32 _partycuttingid = 0;

    public Int32 Partycuttingid
    {
        get { return _partycuttingid; }
        set { _partycuttingid = value; }
    }
    DateTime _datetime = DateTime.Now;

    public DateTime Datetime
    {
        get { return _datetime; }
        set { _datetime = value; }
    }
    Int32 _qty = 0;

    public Int32 Qty
    {
        get { return _qty; }
        set { _qty = value; }
    }
    Int32 _regid = 0;

    public Int32 Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    Boolean _isactive = true;

    public Boolean Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    string _pono = string.Empty;

    public string Pono
    {
        get { return _pono; }
        set { _pono = value; }
    }
    Int32 _mid = 0;

    public Int32 Mid
    {
        get { return _mid; }
        set { _mid = value; }
    }
    Int32 _categoryid = 0;

    public Int32 Categoryid
    {
        get { return _categoryid; }
        set { _categoryid = value; }
    }

    Int32 _productionopid = 0;

    public Int32 Productionopid
    {
        get { return _productionopid; }
        set { _productionopid = value; }
    }
    bool _isscanning = false;

    public bool Isscanning
    {
        get { return _isscanning; }
        set { _isscanning = value; }
    }
    DateTime layqtyupdatedatetime = DateTime.Now;

    public DateTime Layqtyupdatedatetime
    {
        get { return layqtyupdatedatetime; }
        set { layqtyupdatedatetime = value; }
    }
    Int32 _markerid = 0;

    public Int32 Markerid
    {
        get { return _markerid; }
        set { _markerid = value; }
    }
    Int32 _poid = 0;

    public Int32 Poid
    {
        get { return _poid; }
        set { _poid = value; }
    }
    string _barcodenumber = string.Empty;

    public string Barcodenumber
    {
        get { return _barcodenumber; }
        set { _barcodenumber = value; }
    }
    string _color = string.Empty;

    public string Color
    {
        get { return _color; }
        set { _color = value; }
    }
    string _operationstatus = string.Empty;

    public string Operationstatus
    {
        get { return _operationstatus; }
        set { _operationstatus = value; }
    }


}
