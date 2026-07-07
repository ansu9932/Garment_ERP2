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
public class BO_Add_Categorys
{
    public BO_Add_Categorys()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    int _categoryid = 0;
    public int CategoryID
    {
        get { return _categoryid; }
        set { _categoryid = value; }
    }

    int _subcategoryid = 0;
    public int SubCategoryID
    {
        get { return _subcategoryid; }
        set { _subcategoryid = value; }
    }
    string _categoryname = string.Empty;
    public string CategoryName
    {
        get
        {
            return _categoryname;
        }
        set
        {
            _categoryname = value;
        }
    }

    string _subcategoryname = string.Empty;
    public string SubCategoryName
    {
        get
        {
            return _subcategoryname;
        }
        set
        {
            _subcategoryname = value;
        }
    }
}
