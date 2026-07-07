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
public class BO_Add_PlanReqIncharge
{
    public BO_Add_PlanReqIncharge()
    {

    }
    string _smplstatus = string.Empty;
    public string SmplStatus
    {
        get
        {
            return _smplstatus;
        }
        set
        {
            _smplstatus = value;
        }
    }
    int _cntsmpmaker = 0;
    public int CntSmpleMaker
    {
        get
        {
            return _cntsmpmaker;
        }
        set
        {
            _cntsmpmaker = value;
        }
    }
    string _remark = string.Empty;
    public string Remark
    {
        get
        {
            return _remark;
        }
        set
        {
            _remark = value;
        }
    }
    DateTime _date = DateTime.Now;
    public DateTime Date
    {
        get
        {
            return _date;
        }
        set
        {
            _date = value;
        }
    }
    string _smplemaker2 = string.Empty;
    public string SampleMaker2
    {
        get
        {
            return _smplemaker2;
        }
        set
        {
            _smplemaker2 = value;
        }
    }

    string _smplemaker3 = string.Empty;
    public string SampleMaker3
    {
        get
        {
            return _smplemaker3;
        }
        set
        {
            _smplemaker3 = value;
        }
    } 
    string _smplemaker4 = string.Empty;
    public string SampleMaker4
    {
        get
        {
            return _smplemaker4;
        }
        set
        {
            _smplemaker4 = value;
        }
    }
    string _smplemaker1 = string.Empty;
    public string SampleMaker1
    {
        get
        {
            return _smplemaker1;
        }
        set
        {
            _smplemaker1 = value;
        }
    }


    int _sampleupdateid = 0;
    public int SAMPLEUPDATEID
    {
        get
        {
            return _sampleupdateid;
        }
        set
        {
            _sampleupdateid = value;
        }
    }
    int _sampleinchargeid = 0;
    public int SAMPLEINCHARGEID
    {
        get
        {
            return _sampleinchargeid;
        }
        set
        {
            _sampleinchargeid = value;
        }
    }
    int _sampleid = 0;

    public int SAMPLEID
    {
        get
        {
            return _sampleid;
        }
        set
        {
            _sampleid = value;
        }
    }
    string _status = string.Empty;
    public string Status
    {
        get
        {
            return _status;
        }
        set
        {
            _status = value;
        }
    }

    bool _isactive = true;

    public bool IsActive
    {
        get
        {
            return _isactive;
        }
        set
        {
            _isactive = value;
        }
    }
}
