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
public class BO_Add_Stylesdetails
{
    public BO_Add_Stylesdetails()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    Int32 _buyerid = 0;
    public Int32 BuyerID
    {
        get
        {
            return _buyerid;
        }
        set
        {
            _buyerid = value;
        }
    }
    string _specdetails = string.Empty;
    public string SpecDetails
    {
        get { return _specdetails; }
        set { _specdetails = value; }
    }

    string _descdetails = string.Empty;
    public string DescDetails
    {
        get { return _descdetails; }
        set { _descdetails = value; }
    }

    int _smpleid = 0;

    public int Smpleid
    {
        get { return _smpleid; }
        set { _smpleid = value; }
    }

    bool _isedited ;

    public bool Isedited
    {
        get { return _isedited; }
        set { _isedited = value; }
    }
    DateTime _date = DateTime.Now;

    public DateTime Date
    {
        get { return _date; }
        set { _date = value; }
    }

    int _etno = 0;

    public int Etno
    {
        get { return _etno; }
        set { _etno = value; }
    }
    string _sampletype = string.Empty;

    public string Sampletype
    {
        get { return _sampletype; }
        set { _sampletype = value; }
    }
    int _etfno = 0;
    string _etfno1 = string.Empty;

    public string Etfno1
    {
        get { return _etfno1; }
        set { _etfno1 = value; }
    }
    public int Etfno
    {
        get { return _etfno; }
        set { _etfno = value; }
    }
    string _season = string.Empty;

    public string Season
    {
        get { return _season; }
        set { _season = value; }
    }
    string _buyername = string.Empty;

    public string Buyername
    {
        get { return _buyername; }
        set { _buyername = value; }
    }
    string _block = string.Empty;

    public string Block
    {
        get { return _block; }
        set { _block = value; }
    }
    int _regid = 0;

    public int Regid
    {
        get { return _regid; }
        set { _regid = value; }
    }
    string _buyerref = string.Empty;

    public string Buyerref
    {
        get { return _buyerref; }
        set { _buyerref = value; }
    }
    string _categoryname = string.Empty;

    public string Categoryname
    {
        get { return _categoryname; }
        set { _categoryname = value; }
    }
    string _descriptionpath = string.Empty;

    public string Descriptionpath
    {
        get { return _descriptionpath; }
        set { _descriptionpath = value; }
    }
    string _specpath = string.Empty;

    public string Specpath
    {
        get { return _specpath; }
        set { _specpath = value; }
    }
    string _stylefeaturepath = string.Empty;

    public string Stylefeaturepath
    {
        get { return _stylefeaturepath; }
        set { _stylefeaturepath = value; }
    }
    string _producttype = string.Empty;

    public string Producttype
    {
        get { return _producttype; }
        set { _producttype = value; }
    }
    string _packingref = string.Empty;

    public string Packingref
    {
        get { return _packingref; }
        set { _packingref = value; }
    }
    string _bindingref = string.Empty;

    public string Bindingref
    {
        get { return _bindingref; }
        set { _bindingref = value; }
    }
    string _wbantype = string.Empty;

    public string Wbantype
    {
        get { return _wbantype; }
        set { _wbantype = value; }
    }
    string _wbandno1 = string.Empty;

    public string Wbandno1
    {
        get { return _wbandno1; }
        set { _wbandno1 = value; }
    }
    string _wbandno2 = string.Empty;

    public string Wbandno2
    {
        get { return _wbandno2; }
        set { _wbandno2 = value; }
    }
    string _wbandno3 = string.Empty;

    public string Wbandno3
    {
        get { return _wbandno3; }
        set { _wbandno3 = value; }
    }
    string _wbandno4 = string.Empty;

    public string Wbandno4
    {
        get { return _wbandno4; }
        set { _wbandno4 = value; }
    }
    string _curtainref = string.Empty;

    public string Curtainref
    {
        get { return _curtainref; }
        set { _curtainref = value; }
    }
    string _finishingtype = string.Empty;

    public string Finishingtype
    {
        get { return _finishingtype; }
        set { _finishingtype = value; }
    }
    string _status = string.Empty;

    public string Status
    {
        get { return _status; }
        set { _status = value; }
    }
    bool _isactive ;

    public bool Isactive
    {
        get { return _isactive; }
        set { _isactive = value; }
    }
    string _remark = string.Empty;

    public string Remark
    {
        get { return _remark; }
        set { _remark = value; }
    }
    string _stylefeature1 = string.Empty;

    public string Stylefeature1
    {
        get { return _stylefeature1; }
        set { _stylefeature1 = value; }
    }
    string _stylefeature2 = string.Empty;

    public string Stylefeature2
    {
        get { return _stylefeature2; }
        set { _stylefeature2 = value; }
    }

    string _stylefeature3 = string.Empty;

    public string Stylefeature3
    {
        get { return _stylefeature3; }
        set { _stylefeature3 = value; }
    }
    string _stylefeature4 = string.Empty;

    public string Stylefeature4
    {
        get { return _stylefeature4; }
        set { _stylefeature4 = value; }
    }
    string _stylefeature5 = string.Empty;

    public string Stylefeature5
    {
        get { return _stylefeature5; }
        set { _stylefeature5 = value; }
    }
    string _stylefeature6 = string.Empty;

    public string Stylefeature6
    {
        get { return _stylefeature6; }
        set { _stylefeature6 = value; }
    }

    string _stylefeature7 = string.Empty;

    public string Stylefeature7
    {
        get { return _stylefeature7; }
        set { _stylefeature7 = value; }
    }
    string _stylefeature8 = string.Empty;

    public string Stylefeature8
    {
        get { return _stylefeature8; }
        set { _stylefeature8 = value; }
    }
    string _stylefeature9 = string.Empty;

    public string Stylefeature9
    {
        get { return _stylefeature9; }
        set { _stylefeature9 = value; }
    }
    string _stylefeature10 = string.Empty;

    public string Stylefeature10
    {
        get { return _stylefeature10; }
        set { _stylefeature10 = value; }
    }
    string _stylefeature11 = string.Empty;

    public string Stylefeature11
    {
        get { return _stylefeature11; }
        set { _stylefeature11 = value; }
    }

    string _stylefeature12 = string.Empty;

    public string Stylefeature12
    {
        get { return _stylefeature12; }
        set { _stylefeature12 = value; }
    }
    string _stylefeature13 = string.Empty;

    public string Stylefeature13
    {
        get { return _stylefeature13; }
        set { _stylefeature13 = value; }
    }
    string _stylefeature14 = string.Empty;

    public string Stylefeature14
    {
        get { return _stylefeature14; }
        set { _stylefeature14 = value; }
    }
    string _stylefeature15 = string.Empty;

    public string Stylefeature15
    {
        get { return _stylefeature15; }
        set { _stylefeature15 = value; }
    }
    string _stylefeature16 = string.Empty;

    public string Stylefeature16
    {
        get { return _stylefeature16; }
        set { _stylefeature16 = value; }
    }
    string _stylefeature17 = string.Empty;

    public string Stylefeature17
    {
        get { return _stylefeature17; }
        set { _stylefeature17 = value; }
    }
    string _stylefeature18 = string.Empty;

    public string Stylefeature18
    {
        get { return _stylefeature18; }
        set { _stylefeature18 = value; }
    }
    string _stylefeature19 = string.Empty;

    public string Stylefeature19
    {
        get { return _stylefeature19; }
        set { _stylefeature19 = value; }
    }
    string _stylefeature20 = string.Empty;

    public string Stylefeature20
    {
        get { return _stylefeature20; }
        set { _stylefeature20 = value; }
    }
    string _stylefeature21 = string.Empty;

    public string Stylefeature21
    {
        get { return _stylefeature21; }
        set { _stylefeature21 = value; }
    }
    string _stylefeature22 = string.Empty;

    public string Stylefeature22
    {
        get { return _stylefeature22; }
        set { _stylefeature22 = value; }
    }
    string _stylefeature23 = string.Empty;

    public string Stylefeature23
    {
        get { return _stylefeature23; }
        set { _stylefeature23 = value; }
    }
    string _stylefeature24 = string.Empty;

    public string Stylefeature24
    {
        get { return _stylefeature24; }
        set { _stylefeature24 = value; }
    }
    string _stylefeature25 = string.Empty;

    public string Stylefeature25
    {
        get { return _stylefeature25; }
        set { _stylefeature25 = value; }
    }
    string _stylefeature26 = string.Empty;

    public string Stylefeature26
    {
        get { return _stylefeature26; }
        set { _stylefeature26 = value; }
    }
    string _stylefeature27 = string.Empty;

    public string Stylefeature27
    {
        get { return _stylefeature27; }
        set { _stylefeature27 = value; }
    }
    string _stylefeature28 = string.Empty;

    public string Stylefeature28
    {
        get { return _stylefeature28; }
        set { _stylefeature28 = value; }
    }
    string _stylefeature29 = string.Empty;

    public string Stylefeature29
    {
        get { return _stylefeature29; }
        set { _stylefeature29 = value; }
    }
    string _stylefeature30 = string.Empty;

    public string Stylefeature30
    {
        get { return _stylefeature30; }
        set { _stylefeature30 = value; }
    }
    string _stylefeature31 = string.Empty;

    public string Stylefeature31
    {
        get { return _stylefeature31; }
        set { _stylefeature31 = value; }
    }
    string _stylefeature32 = string.Empty;

    public string Stylefeature32
    {
        get { return _stylefeature32; }
        set { _stylefeature32 = value; }
    }
    string _frontpocket = string.Empty;

    public string Frontpocket
    {
        get { return _frontpocket; }
        set { _frontpocket = value; }
    }
    string _seam = string.Empty;

    public string Seam
    {
        get { return _seam; }
        set { _seam = value; }
    }

    DateTime _updatetime = DateTime.Now;

    public DateTime Updatetime
    {
        get { return _updatetime; }
        set { _updatetime = value; }
    }

}
