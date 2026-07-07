using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for Add_DegreeBO
/// </summary>
public class BO_Add_samplelengthlibrary
{
    public BO_Add_samplelengthlibrary()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    Int32 _newetfno1 = 0;

    public Int32 _Newetfno1
    {
        get { return _newetfno1; }
        set { _newetfno1 = value; }
    }
    string _pricedatecode = string.Empty;

    public string Pricedatecode
    {
        get { return _pricedatecode; }
        set { _pricedatecode = value; }
    }
    string _pricecode = string.Empty;

    public string Pricecode
    {
        get { return _pricecode; }
        set { _pricecode = value; }
    }

    Int32 sampleid = 0;

    public Int32 Sampleid
    {
        get { return sampleid; }
        set { sampleid = value; }
    }
    Int32 hangerid = 0;

    public Int32 Hangerid
    {
        get { return hangerid; }
        set { hangerid = value; }
    }
    Int32 labdipid = 0;

    public Int32 Labdipid
    {
        get { return labdipid; }
        set { labdipid = value; }
    }

    string codetext = string.Empty;

    public string Codetext
    {
        get { return codetext; }
        set { codetext = value; }
    }

    DateTime _swatchdate = DateTime.Now;
    public DateTime SwatchDate
    {
        get { return _swatchdate; }
        set { _swatchdate = value; }
    }
    string _newetfno = string.Empty;
    public string NEWETFNO
    {
        get { return _newetfno; }
        set { _newetfno = value; }
    }
    string _hangerstatus = string.Empty;
    public string HANGERSTATUS
    {
        get { return _hangerstatus; }
        set { _hangerstatus = value; }
    }

    bool _isbuyer = true;
    public bool IsBuyer
    {
        get { return _isbuyer; }
        set { _isbuyer = value; }
    }
    string _buyername = string.Empty;
    public string Buyername
    {
        get { return _buyername; }
        set { _buyername = value; }
    }

    string _inokareceivedhangerdate = string.Empty;
    public string InokaReceivedHangerDate
    {
        get { return _inokareceivedhangerdate; }
        set { _inokareceivedhangerdate = value; }
    }
    string _buyerhangerreceiveddate = string.Empty;
    public string BuyerHangerReceivedDate
    {
        get { return _buyerhangerreceiveddate; }
        set { _buyerhangerreceiveddate = value; }
    }
    string _buyerhangerdate = string.Empty;
    public string BuyerHangerDate
    {
        get { return _buyerhangerdate; }
        set { _buyerhangerdate = value; }
    }

    string _merchantname = string.Empty;
    public string MERCHANTNAME
    {
        get { return _merchantname; }
        set { _merchantname = value; }
    }
    bool _ishanger = true;
    public bool IsHanger
    {
        get { return _ishanger; }
        set { _ishanger = value; }
    }
    string _pantoneref = string.Empty;

    public string Pantoneref
    {
        get { return _pantoneref; }
        set { _pantoneref = value; }
    }

    string _remark = string.Empty;
    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }
    int _lpono = 0;
    public int LPONO
    {
        get { return _lpono; }
        set { _lpono = value; }
    }
    string _refno = string.Empty;

    public string Refno
    {
        get { return _refno; }
        set { _refno = value; }
    }
    string _labdipsref = string.Empty;

    public string Labdipsref
    {
        get { return _labdipsref; }
        set { _labdipsref = value; }
    }
    string _labdipsartref = string.Empty;

    public string Labdipsartref
    {
        get { return _labdipsartref; }
        set { _labdipsartref = value; }
    }
    string _optionA = string.Empty;

    public string OptionA
    {
        get { return _optionA; }
        set { _optionA = value; }
    }
    string _optionB = string.Empty;

    public string OptionB
    {
        get { return _optionB; }
        set { _optionB = value; }
    }

    string _optionC = string.Empty;


    public string OptionC
    {
        get { return _optionC; }
        set { _optionC = value; }
    }
    string _optionD = string.Empty;

    public string OptionD
    {
        get { return _optionD; }
        set { _optionD = value; }
    }
    string _optionE = string.Empty;

    public string OptionE
    {
        get { return _optionE; }
        set { _optionE = value; }
    }


    string _location = string.Empty;

    public string Location
    {
        get { return _location; }
        set { _location = value; }
    }

    DateTime _date = DateTime.Now;

    public DateTime Date
    {
        get { return _date; }
        set { _date = value; }
    }
    string _etfno = string.Empty;

    public string Etfno
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    string _totallength = string.Empty;

    public string Totallength
    {
        get { return _totallength; }
        set { _totallength = value; }
    }
    string _legthtype = string.Empty;

    public string Legthtype
    {
        get { return _legthtype; }
        set { _legthtype = value; }
    }
    string _color = string.Empty;

    public string Color
    {
        get { return _color; }
        set { _color = value; }
    }
    int _regid = 0;

    public int Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }


}
