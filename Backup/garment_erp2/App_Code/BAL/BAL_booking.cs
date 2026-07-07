using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;


public class BAL_booking
{
    public BAL_booking()
    {

    }
    BAL_GetPara objPara = new BAL_GetPara();


    public DataTable updatefactorynamebyplanningsection(string mode, string _factoryname, string _plannedfactoryname, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _factoryname);
            para[2] = objPara.GetPara("@name1", _plannedfactoryname);
            para[3] = objPara.GetPara("@id", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateshipmodebyplanningsection(string mode, string _shipmode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _shipmode);
            para[2] = objPara.GetPara("@id", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallrollpowise(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Balanceqtybypocontrolchart(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable portofdischarge_garmentcstg(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlaywiseqtyallocationeachoperation1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebuyerorderqtybyplanningcutting(string mode, string _pono, string _color, string _size, Int32 _mid, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _size);
            para[4] = objPara.GetPara("@id", _mid);
            para[5] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID_SUM(string mode, string _name, string _name1, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@id1", _id);
            para[3] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID(string mode, string _name, string _name1, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@id1", _id);
            para[3] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlaywiseqtyallocationeachoperation(string mode, string _name, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfromandtobypkkid1(string mode, Int32 _id, string _inseam)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _inseam);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfromandtobypkkid(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable xlspackinglistformate(string mode, Int32 _mid, string pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _mid);
            para[2] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable createbundleno1(string mode, Int32 _mid, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _mid);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable createbundleno(string mode, Int32 _mid, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _mid);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable ACHIVECMVALUE(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable dailyreport_productiondashboard_datewise(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable FABRICISSUEDBYPONOANDCOLOR(string mode, string _from, string _to, string _ETFNO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);
            para[3] = objPara.GetPara("@name2", _ETFNO);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable trimsitemnamesearch(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable dailyreport_productiondashboard(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetCategorylistbypocontrolchartlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable check_getproductname(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbypono(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable polistbrifdetails_COLORWISE(string mode, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@NAME1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpoidandhitidbyponoandcolor(string mode, Int32 _markerid, string _PONO, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@NAME1", _color);
            para[3] = objPara.GetPara("@id1", _markerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetRelationshipqty(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable packinglistsummaryreport(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPOLISTBYPONO(string mode, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETMONTHOFWEEKLIST(string mode, string START_date, string END_date)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@STARTdateofmonth", START_date);
            para[2] = objPara.GetPara("@ENDdateofmonth", END_date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbypoid1byfcylineid(string mode, Int32 _poid, Int32 _fcylineid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@id1", _fcylineid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbypoid1(string mode, Int32 _poid, string name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable viewdetails_billofentry_EXPORTLIST_ISSSUEDLIST(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPO_fcynameinmasterchart(string mode, string _fcyname, Int32 _HITID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _fcyname);
            para[2] = objPara.GetPara("@SAMPLEID", _HITID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPO_SHIPPED(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_POSTATUS(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpoprocesschart(string mode, Int32 _poid, Int32 _frontqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);
            para[2] = objPara.GetPara("@id1", _frontqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getidbyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPOLISTBYWID111(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbypoid(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfactorywiseweeklyplanlist(string mode, Int32 _wid, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _wid);
            para[2] = objPara.GetPara("@NAME", _FCYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updategethitwiseqtybyhitid(string mode, Int32 _sizeid, Int32 _balqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _sizeid);
            para[2] = objPara.GetPara("@id", _balqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gethitwiseqtybyhitid(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateweekidbypoid_gmt(string mode, Int32 _poid, Int32 _wid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _wid);
            para[2] = objPara.GetPara("@lpono", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateweekidbypoid(string mode, Int32 _poid, Int32 _wid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _wid);
            para[2] = objPara.GetPara("@lpono", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallpolist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPRODUCTION_MONTH(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETBRANDNAME_PRODUCTION(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getmonthwisebrandwisetotalqtybyyear1(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_MF(string mode, string date, string _factoryname, string _username)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _username);
            para[3] = objPara.GetPara("@NAME3", _factoryname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_BMF(string mode, string date, string _BRANDNAME, string _merch, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _BRANDNAME);
            para[3] = objPara.GetPara("@NAME2", _merch);
            para[4] = objPara.GetPara("@NAME3", _FCYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_FB(string mode, string date, string _BRANDNAME, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _BRANDNAME);
            para[3] = objPara.GetPara("@NAME3", _FCYNAME);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_SM(string mode, string date, string _season, string _merch)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _season);
            para[3] = objPara.GetPara("@NAME2", _merch);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_BSMF(string mode, string date, string name2, string _NAME, string _NAME3, string _name4)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _NAME);
            para[3] = objPara.GetPara("@NAME3", _NAME3);
            para[4] = objPara.GetPara("@NAME2", name2);
            para[5] = objPara.GetPara("@NAME4", _name4);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_SMF(string mode, string date, string name2, string _NAME, string _name)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME1", _name);
            para[2] = objPara.GetPara("@NAME3", _NAME);
            para[3] = objPara.GetPara("@NAME2", name2);
            para[4] = objPara.GetPara("@NAME", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UPDATESEQPOID(string mode, Int32 id, Int32 _id1, Int32 _pf1, Int32 _pf11)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PF1", _pf1);
            para[2] = objPara.GetPara("@PF11", _pf11);
            para[3] = objPara.GetPara("@id", id);
            para[4] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth_BSM(string mode, string date, string name2, string _NAME, string _NAME3)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _NAME);
            para[3] = objPara.GetPara("@NAME3", _NAME3);
            para[4] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear11(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear_chklist(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear_CHECKLIST(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwisebrandwisetotalqtybyyear(string mode, string date, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME2", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getyearlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth1(string mode, string date, string _brandname, string _season)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _brandname);
            para[3] = objPara.GetPara("@NAME2", _season);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbrandandseasonlistbyyearandmonth(string mode, string date, string _brandname, string _season)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);
            para[2] = objPara.GetPara("@NAME1", _brandname);
            para[3] = objPara.GetPara("@NAME2", _season);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetMonthlywisefabqty(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETWKPLLISTBYMONTHANDYEAR(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETWKPLLISTBYMONTHANDYEAR1(string mode, Int32 _monthid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _monthid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getdatewiselpolist

    public DataTable bind_IMPORTLISTbyimportbillofentry(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdatewiselpolist1(string mode, string date, string date1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", date);
            para[2] = objPara.GetPara("@name1", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getdatewiselpolist(string mode, string date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateissuedqty(string mode, Int32 _id, decimal _QTY)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _id);
            para[2] = objPara.GetPara("@qty", _QTY);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepocontrolchart(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackedqty(string mode, Int32 _id, Int32 _packedqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@id", _packedqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATECARTONFROMANDTOBYID(string mode, string _FINAL_FROM, string _FINAL_TO, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _FINAL_FROM);
            para[2] = objPara.GetPara("@NAME1", _FINAL_TO);
            para[3] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist1(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist_PARTCLOSING(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist_FINALCLOSING(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_UK_SERVICEPROVIDER", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Final_Cartonpacklist(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable update_importitemlist(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BIND_SUPPLIERLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstartdate_month(string mode, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@dateofmonth", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPACKINGLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetDispatchbyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetDispatchbyid(string mode, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetTrimsMasterItemname(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getitemreferebyname(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable Getsubcategorynamebyid1(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@id2", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategorynamebyid22(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetcuttingReport_SummaryList_DATE_FROM_TO(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _from);
            para[2] = objPara.GetPara("@name1", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getallitemdetailsbyname_itemmaster(string mode, string _itemname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategorynamebyid2(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcutbalanceqtylist(string mode, string _pono, string _color, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatefactoryname_production(string mode, string _pono, string _color, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsizelistbymarkeridandponoandcolor(string mode, string _pono, string _color, Int32 _id, Int32 _layerno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);
            para[4] = objPara.GetPara("@id2", _layerno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategorynamebyid(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getsubcategoryname(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getpodetails(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getfabricontheway(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable billofentrycheck(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("CUSTOME_IMPORT_EXPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebomlist1(string mode, Int32 _lpono, string _vdate, string _lpodate, string _status, Int32 _bomitemid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name1", _lpodate);
            para[2] = objPara.GetPara("@name", _vdate);
            para[3] = objPara.GetPara("@name2", _status);
            para[4] = objPara.GetPara("@id1", _lpono);
            para[5] = objPara.GetPara("@id2", _bomitemid);
            para[6] = objPara.GetPara("@id3", 0);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebomlist(string mode, Int32 _lpono, string _vdate, string _lpodate, string _status, Int32 _bomitemid, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name1", _lpodate);
            para[2] = objPara.GetPara("@name", _vdate);
            para[3] = objPara.GetPara("@name2", _status);
            para[4] = objPara.GetPara("@id1", _lpono);
            para[5] = objPara.GetPara("@id2", _bomitemid);
            para[6] = objPara.GetPara("@id3", _lpoitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomdetailsbybookandpowise(string mode, string _bookno, string _pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name1", _bookno);
            para[2] = objPara.GetPara("@name", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemdetailsbybomitemid(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmerchantnamebylpono(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getbombybookno(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETfabricbom(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //IU_fabricdetails

    public DataTable IU_fabricdetails_hit(string mode, string _a1, Int32 _a2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _a1);
            para[2] = objPara.GetPara("@sampleid", _a2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails3(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist4(string mode, Int32 _smpleid, Int32 _itemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fabricreqid", _smpleid);
            para[2] = objPara.GetPara("@sampleid", _itemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist3(string mode, string name, string issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist101(string mode, string name, string issueddate, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);
            para[3] = objPara.GetPara("@sampleid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist10(string mode, string name, string issueddate, string _SIZE)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);
            para[3] = objPara.GetPara("@SIZE", _SIZE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist11(string mode, string name, string issueddate, string _SIZE, string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@issueddate", issueddate);
            para[3] = objPara.GetPara("@SIZE", _SIZE);
            para[4] = objPara.GetPara("@name1", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_onthewayfabric(string mode, string name, string issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@name2", issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist2(string mode, string size)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@size", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist1(string mode, string _cmproll)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@size", _cmproll);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //

    public DataTable IU_bomlistfarahposheet(string mode, Int32 _bookno, string name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails111(string mode, Int32 _bookno, string pono, Int32 _layno)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", pono);
            para[3] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateoperationwiseqty1(string mode, Int32 _sizeid, Int32 _regid, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);
            para[2] = objPara.GetPara("@id1", _regid);
            para[3] = objPara.GetPara("@datetime", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateoperationwiseqty(string mode, Int32 _sizeid, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);
            para[2] = objPara.GetPara("@id1", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestitchqtybypartycuttingid1(string mode, Int32 _sizeid, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);
            para[2] = objPara.GetPara("@datetime", date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestitchqtybypartycuttingid(string mode, Int32 _sizeid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _sizeid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestitchqtybypartycuttingid(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id", _id);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETLAYWAISTQTYLIST(string mode, string _pono, Int32 _mid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@id", _mid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable barcodelist_sewingsection(string mode, Int32 _bookno, string pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);
            para[2] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails11(string mode, Int32 _bookno, string pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails_get(string mode, Int32 _bookno, string _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails_get2(string mode, string name, string name2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@name1", name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails1(string mode, Int32 _bookno, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@fabricreqid", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getlaywisedetails(string mode, Int32 _bookno, Int32 _hitid, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@fabricreqid", _hitid);
            para[3] = objPara.GetPara("@NAME", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_trimsissuedqty(string mode, decimal _issuedqty, decimal _totalamt, decimal _totalaedamt, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@issuedqtytrims", _issuedqty);
            para[3] = objPara.GetPara("@totalamtissued", _totalamt);
            para[4] = objPara.GetPara("@totalamtaedamt", _totalaedamt);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_samplemakerreport(string mode, string _from, string _to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@from", _from);
            para[2] = objPara.GetPara("@to", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETSTYLE(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalletadatewiselistbyetadate1(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalletadatewiselistbyetadate(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getgmtcostbyid(string mode, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _styleorderitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalletadatewiselist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable packinglistplannedsummary(string mode, string from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable bind_jobworkbyzero(string mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistby_unplannedbysearch(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpolistbyplanneddatewise(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT2(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_commonstock1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable DISPLYPOCONTROLCHART1(string mode, Int32 _markerid, string _pono, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_accountinvoice", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable DISPLYPOCONTROLCHART(string mode, Int32 _markerid, string _pono, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@name", _pono);
            para[3] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable livepackinggoodslistbycrtno(string mode, Int32 _lpono, string _name, string _clor, Int32 _crtno)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _clor);
            para[4] = objPara.GetPara("@id", _crtno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable livepackinggoodslist(string mode, Int32 _lpono, string _name, string _clor, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _clor);
            para[4] = objPara.GetPara("@ID2", _POID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_commonstock(string mode, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT1_Cuttinglayno(string mode, Int32 _markerid, Int32 _layno, string from)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@id2", _layno);
            para[3] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable SUMMARYREPORT1_Cuttinglayno1(string mode, Int32 _markerid, Int32 _layno, Int32 _LPONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _markerid);
            para[2] = objPara.GetPara("@id2", _layno);
            para[3] = objPara.GetPara("@lpono", _LPONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT1_new(string mode, Int32 _lpono, string from, string to, string color)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);
            para[2] = objPara.GetPara("@name", from);
            para[3] = objPara.GetPara("@name1", to);
            para[4] = objPara.GetPara("@name2", color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT1(string mode, Int32 _lpono, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@lpono", _lpono);
            para[2] = objPara.GetPara("@name", from);
            para[3] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_stocklist(string mode, string from, string to, string to1, string _size)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@NAME3", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemidlist(string mode, string from, string to, string to1, string to11)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@name3", to11);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_1(string mode, string from, string to, string to1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable updatesectionqty(string mode, Int32 _ID, string _testcomposition)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID);
            para[2] = objPara.GetPara("@name", _testcomposition);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatetestcomposition(string mode, Int32 _ID, string _testcomposition)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID);
            para[2] = objPara.GetPara("@name", _testcomposition);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateitemidtoBOMLIST(string mode, Int32 _ID, Int32 _ID1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _ID);
            para[2] = objPara.GetPara("@id1", _ID1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable CHECKITEMEXIST(string mode, Int32 _ID1, Int32 _ID2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID1);
            para[2] = objPara.GetPara("@id2", _ID2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateitemidtostocklist(string mode, string from, string to, string to1, string to11, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@name3", to11);
            para[5] = objPara.GetPara("@SAMPLEID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getitemidbyallitemlist1(string mode, string from, string to, string to1, string to11)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);
            para[4] = objPara.GetPara("@name3", to11);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getitemidbyallitemlist(string mode, string from, string to, string to1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);
            para[3] = objPara.GetPara("@name2", to1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getitemlistinwordduration(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable fabrictemphistryreportbyfactoryname(string mode, string etfno, string color, string _fcyname)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@name2", _fcyname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT(string mode, string from, string to)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@name1", to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstockdetailsbyitemwise(string mode, string _etfno, string _color, string _invoino)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _invoino);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPLANNINGID1(string mode, Int32 _ID, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _ID);
            para[2] = objPara.GetPara("@ID1", _POID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatecmvalbuyerenquiryid(string mode, Int32 _ID, decimal _cmvale)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _ID);
            para[2] = objPara.GetPara("@cmvale", _cmvale);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEPLANNINGID(string mode, Int32 _ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _ID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATE_PLANNING_NEWPLNDATE(string mode, string fcyname, Int32 _poid, string _USERNAME, Int32 _WID, Int32 _fcyline)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _USERNAME);
            para[2] = objPara.GetPara("@name1", fcyname);
            para[3] = objPara.GetPara("@SAMPLEID", _poid);
            para[4] = objPara.GetPara("@LPONO", _WID);
            para[5] = objPara.GetPara("@id1", _fcyline);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATE_PLANNING(string mode, string fcyname, Int32 _poid, string _USERNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _USERNAME);
            para[2] = objPara.GetPara("@name1", fcyname);
            para[3] = objPara.GetPara("@SAMPLEID", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PRODUCTION_DETAILS", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepoplanningfactorynamebyhitid(string mode, string _etfno, string _color, Int32 _qty)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@ID1", _qty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatefabricstock_issued(string mode, string _etfno, string _color, string _invoino, decimal _qty)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@name2", _invoino);
            para[4] = objPara.GetPara("@qty", _qty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETALL(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepocontrolchartbyid(string mode, Int32 _goodpcs, Int32 _a, Int32 _b, Int32 _c, Int32 _linemissing, Int32 _balancemissing, Int32 _partycuttngid)
    {
        SqlParameter[] para = new SqlParameter[7];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _partycuttngid);
            para[2] = objPara.GetPara("@goodpcs", _goodpcs);
            para[3] = objPara.GetPara("@gradeA", _a);
            para[4] = objPara.GetPara("@gradeB", _b);
            para[5] = objPara.GetPara("@linedamange", _linemissing);
            para[6] = objPara.GetPara("@balancemissing", _balancemissing);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getposummarylist_search(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getposummarylist_search(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcartno_containue(string mode, string pono, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", pono);
            para[2] = objPara.GetPara("@markerid", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcartno1(string mode, string pono, Int32 _id, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _id);
            para[3] = objPara.GetPara("@id2", _poid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcartno(string mode, string pono, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateshipqty(string mode, Int32 _shipqty, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@id2", _shipqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateinvoiceqty(string mode, decimal _qty, Int32 _id, string _name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@qty", _qty);
            para[3] = objPara.GetPara("@NAME", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateactualfabricinhousedatebyenquiryno(string mode, string name, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", name);
            para[2] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebybuyerenquirybyplanner(string mode, string _plannerfacotryname, string _handoverdt, string _fabricinhousedate, Int32 _styleorderitemid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _plannerfacotryname);
            para[2] = objPara.GetPara("@name2", _handoverdt);
            para[3] = objPara.GetPara("@name1", _fabricinhousedate);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updategmcost(string mode, decimal _trimval, decimal _shipping, decimal _overhead, decimal _finance, decimal _wastage, decimal _testing, Int32 _styleorderitemid, decimal _margin, decimal _ttlgmcost)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@trimsval", _trimval);
            para[2] = objPara.GetPara("@shipping", _shipping);
            para[3] = objPara.GetPara("@overhead", _overhead);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);
            para[5] = objPara.GetPara("@finance", _finance);
            para[6] = objPara.GetPara("@wastage", _wastage);
            para[7] = objPara.GetPara("@testing", _testing);
            para[8] = objPara.GetPara("@margin", _margin);
            para[9] = objPara.GetPara("@ttlgmcost", _ttlgmcost);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebuyerenquiryPRICEBYADMIN_ALLCOLOR(string mode, decimal _id, decimal _id1, decimal _id3, decimal _id4, Int32 _styleorderitemid, string _currencyname, string _gmtdate, string _plndate,decimal _indiaprice)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyusage", _id);
            para[2] = objPara.GetPara("@costusage", _id1);
            para[3] = objPara.GetPara("@cmvalue", _id3);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);
            para[5] = objPara.GetPara("@GMTVALUE", _id4);
            para[6] = objPara.GetPara("@currency", _currencyname);
            para[7] = objPara.GetPara("@name", _gmtdate);
            para[8] = objPara.GetPara("@name1", _plndate);
            para[9] = objPara.GetPara("@indiagarmentvalue", _indiaprice);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatebuyerenquiryPRICEBYADMIN(string mode, decimal _id, decimal _id1, decimal _id3, decimal _id4, Int32 _styleorderitemid, string _currencyname, string _gmtdate, string _plndate,decimal _indiaprice)
    {
        SqlParameter[] para = new SqlParameter[10];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyusage", _id);
            para[2] = objPara.GetPara("@costusage", _id1);
            para[3] = objPara.GetPara("@cmvalue", _id3);
            para[4] = objPara.GetPara("@id1", _styleorderitemid);
            para[5] = objPara.GetPara("@GMTVALUE", _id4);
            para[6] = objPara.GetPara("@currency", _currencyname);
            para[7] = objPara.GetPara("@name", _gmtdate);
            para[8] = objPara.GetPara("@name1", _plndate);
            para[9] = objPara.GetPara("@indiaprice", _indiaprice);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid_new(string mode, Int32 _id, Int32 _id1, string name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);
            para[3] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid(string mode, Int32 _id, Int32 _id1, string name)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);
            para[3] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid_powise1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid_powise(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbuyerenquiryhistryreportlist11(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectallbuyerenquiryhistryreportlist1(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbomitemlistbyid(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);
            para[2] = objPara.GetPara("@sampleid", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable gettrimsstocklistbyitemnameandrefandshadandsize(string mode, string _itemname, string _ref, string _shad, string _size)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);
            para[2] = objPara.GetPara("@name1", _ref);
            para[3] = objPara.GetPara("@name2", _shad);
            para[4] = objPara.GetPara("@name3", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATACTUALQTYLISTandsize(string mode, Int32 _pkitemid, string _sz)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id2", _pkitemid);
            para[2] = objPara.GetPara("@name", _sz);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATACTUALQTYLIST(string mode, Int32 _pkitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id2", _pkitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEQTYANDFINALCARTONBYPKITEMID(string mode, Int32 _pkitemid, Int32 _qty, Int32 _from, Int32 _to)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _qty);
            para[2] = objPara.GetPara("@id2", _from);
            para[3] = objPara.GetPara("@id", _pkitemid);
            para[4] = objPara.GetPara("@sampleid", _to);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackinggoods11_chklist(string mode, Int32 _id, Int32 _id1, decimal _GW, Int32 _number)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);
            para[4] = objPara.GetPara("@id3", _number);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CHECKLIST1", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackinggoods11(string mode, Int32 _id, Int32 _id1, decimal _GW, Int32 _number)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);
            para[4] = objPara.GetPara("@id3", _number);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable updatepackinggoods1(string mode, Int32 _id, Int32 _id1, decimal _GW)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);
            para[3] = objPara.GetPara("@QTY", _GW);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepackinggoods(string mode, Int32 _id, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id1);
            para[2] = objPara.GetPara("@id2", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable NEWfabrictemphistryreport_PRINT(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //_bomlist

    public DataTable getbookinglistbyid_powise__bomlist(string mode, string _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookinglistbyid_powise(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookinglistbyid_powise_dt(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataSet getbookinglistbyid_powise_ds(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataSet ds = new DataSet();
            ds = obj.GetDataSet("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbookinglistbyid(string mode, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims11(string mode, string _etfno, string _color, Int32 _id1, string _inseam, string _COL)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _inseam);
            para[5] = objPara.GetPara("@name3", _COL);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims111(string mode, string _etfno, string _size, string _color, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepocontrolchart(string mode, string _etfno, string _color, Int32 _id1, string _inseam, string _color1)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _inseam);
            para[5] = objPara.GetPara("@name3", _color1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims1(string mode, string _etfno, string _color, Int32 _id1, string _inseam)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);
            para[4] = objPara.GetPara("@name2", _inseam);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatestatusfortrims(string mode, string _etfno, string _color, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstocklistbyetfnoandcolor(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updateponobyitemid(string mode, string from, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPENDINGDETAILSBYITEM(string mode, string from, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getsummaryreport_packinglist(string mode, string from, Int32 _id1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);
            para[2] = objPara.GetPara("@id1", _id1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbasicetfdetailsbyetfno(string mode, string from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_waist(string mode, string from)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", from);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getcartnofromandto(string mode, string fromandto)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", fromandto);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //packinglistsummaryprint_FRHMTL

    public DataTable PackingSummary_FRHMTL(string mode, Int32 _MID, string _PONO, string _COLOR, Int32 _hdi)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _MID);
            para[2] = objPara.GetPara("@NAME", _PONO);
            para[3] = objPara.GetPara("@NAME1", _COLOR.Trim());
            para[4] = objPara.GetPara("@ID1", _hdi);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable PackingSummary(string mode, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _MID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cardboard1(string mode, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _MID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable cardboard(string mode, string _PONO, string _COLOR, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _PONO);
            para[2] = objPara.GetPara("@NAME1", _COLOR);
            para[3] = objPara.GetPara("@ID1", _MID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getrationtotal11(string mode, string pono, Int32 _layno, Int32 _hitid, string _color)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);
            para[3] = objPara.GetPara("@id2", _layno);
            para[4] = objPara.GetPara("@name2", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getrationtotal(string mode, string pono, Int32 _layno, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);
            para[3] = objPara.GetPara("@id2", _layno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_getcutpcslayorder(string mode, string pono, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SUMMARYREPORT_gettotalcutpcs(string mode, string pono, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatepoplandetailscutqty(string mode, Int32 _cutpcs, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _cutpcs);
            para[2] = objPara.GetPara("@id2", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_inseam(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalanceqtyfromsizeperpono1(string mode, string pono, string size, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@sampleid", _hitid);
            para[3] = objPara.GetPara("@name1", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalanceqtyfromsizeperpono(string mode, string pono, string size, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@sampleid", _hitid);
            para[3] = objPara.GetPara("@name1", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettrimsitemstockdetails_STOCKID(string mode, Int32 _STOCKID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@SAMPLEID", _STOCKID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettrimsitemstockdetails_itemname(string mode, string pono, string size)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);
            para[2] = objPara.GetPara("@name1", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbalanceqty(string mode, string pono, string size, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", size);
            para[2] = objPara.GetPara("@sampleid", _hitid);
            para[3] = objPara.GetPara("@name1", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable IU_cuttingdept_pocontrolchart(string mode, string pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_pocontrolchart1(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_pocontrolchart11(string mode, Int32 _layno, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@sampleid", _layno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_pocontrolchart11_new(string mode, Int32 _layno, string _etfno, string _color, Int32 _markerid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@sampleid", _layno);
            para[4] = objPara.GetPara("@fabricreqid", _markerid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_PRESSING_DEPT(string mode, Int32 _bookno, Int32 _CNT)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fabricreqid", _CNT);
            para[2] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getid(string mode, Int32 _bookno, string pono, string color, string size)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name2", pono);
            para[3] = objPara.GetPara("@name1", color);
            para[4] = objPara.GetPara("@name", size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept_getid(string mode, Int32 _bookno, string name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept2(string mode, string pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept1(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_cuttingdept11(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_CUTTINGDEPT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable availablestocklist_trims(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable availablestocklist_trims_grvitemid_inword(string mode, Int32 _grvitemid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@grvitemid", _grvitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatelpoitemidBYBOMITEMID(string mode, Int32 _lpono, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@id1", _lpoitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatelpoitemid(string mode, Int32 _lpono, string _etfno, string _color, Int32 _lpoitemid)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@name1", _etfno);
            para[3] = objPara.GetPara("@name2", _color);
            para[4] = objPara.GetPara("@id1", _lpoitemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getstocklistbylponoandetfnoandcolor_bomlist(string mode, Int32 _lpono, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@name1", _etfno);
            para[3] = objPara.GetPara("@name2", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getlpoitemidbylponoandetfnoandcolor_bomlist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _bookingConfirmation(string mode, Int32 _bookno, string _CONFIRMREMARK, string _CMVALUE, Int32 _CONFIRMREG)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@name", _CONFIRMREMARK);
            para[3] = objPara.GetPara("@ID1", _CONFIRMREG);
            para[4] = objPara.GetPara("@NAME1", _CMVALUE);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _bookingview(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable exporttoexcellbasicdetails(string mode, Int32 _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _getsummaryreport_cuttingdept(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETCUTTINGREPORT(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@PONO", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_masterchart", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable fabricviewlistbybuyerenquiry(string mode, Int32 _bookno, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _bookno);
            para[2] = objPara.GetPara("@sampleid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable sizewiseupdatesizenewqty(string mode, Int32 _bookno, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID1", _bookno);
            para[2] = objPara.GetPara("@sampleid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable open_buyen_SEARCHbyusername(string mode, string _uname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _uname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable BINDDDL2_username(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BINDDDL2", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable _bmlist_fabric(string mode, Int32 _bookno, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);
            para[2] = objPara.GetPara("@ID1", _REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEALLCOLORWISEQTY(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_bomlist(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UPDATESEQPOID(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable availabelqty11111_new(string mode, string _name, string _name1, string _name2)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);
            para[3] = objPara.GetPara("@name2", _name2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbylponoonstock(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getmonthwiseqtyhistryreport(string mode, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);
            para[2] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorbyetfno(string mode, string _name)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable FABRICREPORT(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist_view(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@hitid", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_bomlist(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails5(string mode, Int32 _REGID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _REGID);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetailsdatewise1(string mode, string _bookno, string _charges, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@issueddate", _charges);
            para[3] = objPara.GetPara("@regid", _regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable OUTWORDENTRY(string mode, string _ETFNO, string _color, Int32 _LPONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _ETFNO);
            para[2] = objPara.GetPara("@name1", _color);
            para[3] = objPara.GetPara("@SAMPLEID", _LPONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bomlist", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_TRIMSONTEHWAYSTOCKQTY(string mode, string _size, string _color, string _itemname, string _itemref, string _shad)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _itemname);
            para[2] = objPara.GetPara("@name1", _itemref);
            para[3] = objPara.GetPara("@issueddate", _shad);
            para[4] = objPara.GetPara("@senddate", _color);
            para[5] = objPara.GetPara("@size", _size);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetailsdatewise(string mode, string _bookno, string _charges)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@issueddate", _charges);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails5(string mode, Int32 etfno, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", etfno);
            para[2] = objPara.GetPara("@fabricreqid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails4(string mode, string _bookno, string _charges)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@name1", _charges);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails_subcategorynamebycategoryid(string mode, string _bookno, Int32 _id)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);
            para[2] = objPara.GetPara("@sampleid", _id);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable trimsprint_pono(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getbarcodeqtyfrompackinglist(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable checkinggetbarcodeqtyfrompackinglist(string mode, string _codex)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _codex);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_FabricStockDetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable IU_fabricdetails_GRV(string mode, Int32 _LPONO, string _ETFNO, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _LPONO);
            para[2] = objPara.GetPara("@name", _ETFNO);
            para[3] = objPara.GetPara("@name1", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorwiseqty1(string mode, string _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getcolorwiseqty(string mode, Int32 _bookno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bookno);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Getpklistbydatewise_PACKINGLIST(string mode, string _date1, string date2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date1);
            para[2] = objPara.GetPara("@name1", date2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getpklistbydatewise(string mode, string _date1, string date2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _date1);
            para[2] = objPara.GetPara("@name1", date2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable update_true(string mode, Int32 _pkid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _pkid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable getartno(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getpklist(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getontheways(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UpdateAges(string mode, Int32 _fstockid, string _ages)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _fstockid);
            para[2] = objPara.GetPara("@remark", _ages);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable UpdatePriceAED(string mode, decimal _unitprice, decimal _totalaed, Int32 _fstockid)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@updateaedprice", _unitprice);
            para[2] = objPara.GetPara("@totalaedprice", _totalaed);
            para[3] = objPara.GetPara("@sampleid", _fstockid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable TABLEFORMATE_PCKINGLIST(string mode, string _PONO, string _COLOR, string _INSEAM, Int32 _MID)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _MID);
            para[2] = objPara.GetPara("@name", _PONO);
            para[3] = objPara.GetPara("@name1", _INSEAM);
            para[4] = objPara.GetPara("@NAME2", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_REPORT", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandponoinseamANDCOLOR(string mode, Int32 _hitid, string _name, string _name1, string _COLOR)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _name1);
            para[4] = objPara.GetPara("@NAME2", _COLOR);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandponoinseam(string mode, Int32 _hitid, string _name, string _name1)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _name1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandinseam1(string mode, Int32 _hitid, string _name, string _name1, string _col)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);
            para[3] = objPara.GetPara("@name1", _name1);
            para[4] = objPara.GetPara("@name2", _col);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable UPDATEREQUIREDQTYBYBOMITEMID(string mode, decimal reqqty, Int32 _bomiemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@priceqty1", reqqty);
            para[2] = objPara.GetPara("@ID1", _bomiemid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable INTERNALSECTION_newgetidbysizeandhitid(string mode, Int32 _hitid, string _name, string _PONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _PONO);
            para[3] = objPara.GetPara("@name2", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable updatervqtyupdate1(string mode, Int32 _hitid, decimal _grvqty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@qty", _grvqty);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitidandinseam(string mode, Int32 _hitid, string _name)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _name);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitid3(string mode, Int32 _hitid, Int32 _hitid2, Int32 _hitid3)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@id2", _hitid2);
            para[3] = objPara.GetPara("@id3", _hitid3);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitid2(string mode, Int32 _hitid, Int32 _hitid2)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@id2", _hitid2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable newgetidbysizeandhitid_INTERNALSECTION(string mode, Int32 _hitid, string _PONO, string _waist)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name2", _waist);
            para[3] = objPara.GetPara("@name", _PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getwaisthitwiseanddeleverywise_waist_mixcrtn1(string mode, Int32 _hitid, string _waist, string col)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _waist);
            para[3] = objPara.GetPara("@name1", col);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getwaisthitwiseanddeleverywise_waist_mixcrtn(string mode, Int32 _hitid, string _waist)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);
            para[2] = objPara.GetPara("@name", _waist);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLISTbyhitid(string mode, Int32 _hitid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _hitid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLIST11(string mode, string _pono, string _pono1, string _pono2)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@name1", _pono1);
            para[3] = objPara.GetPara("@name2", _pono2);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLIST1(string mode, string _pono, string _pono1)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);
            para[2] = objPara.GetPara("@name1", _pono1);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;

        }
    }
    public DataTable GETPACKINGLIST(string mode, string _pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GETPACKINGLIST(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("PACKINGLIST", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Gettrimsstock1(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getonthewaystock_byetfnocolor_CHECK(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getonthewaystock_byetfnocolor(string mode, string _etfno, string _color)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _etfno);
            para[2] = objPara.GetPara("@name1", _color);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getonthewaystock(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getontheways_sum(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable Gettrimsstock(string mode, string _datewise)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _datewise);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SerchTrimsDatewisebystatus(string mode, string _stockstatus, string _issueddate, string status)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);
            para[3] = objPara.GetPara("@remark", status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Searchdatewisecourier(string mode, string _stockstatus, string _issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Searchdatewisecourier1(string mode, string _stockstatus, string _issueddate, string charges, string type)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);
            para[3] = objPara.GetPara("@name1", charges);
            para[4] = objPara.GetPara("@name2", type);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_fabricdetails", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable SerchTrimsDatewise(string mode, string _stockstatus, string _issueddate)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", _stockstatus);
            para[2] = objPara.GetPara("@issueddate", _issueddate);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //getpodetailsbydeleverywise
    //updategetpoissueddetailsbyzero_factorytofactory

    public DataTable updategetpoissueddetailsbyzero_factorytofactory(string mode, Int32 PONO)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", PONO);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GETISSUEDPONOANDUPDATEREMARK(string mode, string _brandname, string etfno, Int32 PONO)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@id1", PONO);
            para[3] = objPara.GetPara("@name1", _brandname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfabricstockbyetfnocolorlpono(string mode, string etfno, string color, Int32 lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfabrichistryylponoandcolorandetfno(string mode, string etfno, string color, Int32 lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getfabricbombylponoandcolorandetfno(string mode, string etfno, string color, string lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);
            para[2] = objPara.GetPara("@name1", color);
            para[3] = objPara.GetPara("@id1", lpono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpodetailsbydeleverywise(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", _date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getpodetailsbydeleverywise1(string mode, string _date)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", _date);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatestatus_pi(string mode, Int32 _lpono, string _status, string _date)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _lpono);
            para[2] = objPara.GetPara("@name", _status);
            para[3] = objPara.GetPara("@name1", _date);


            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatestatus(string mode, Int32 _lpono, string _status, string _comment)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _lpono);
            para[2] = objPara.GetPara("@commentrecd", _comment);
            para[3] = objPara.GetPara("@remark", _status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatestatus1(string mode, string _lpono, string _status, string _comment)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _lpono);
            para[2] = objPara.GetPara("@commentrecd", _comment);
            para[3] = objPara.GetPara("@remark", _status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable gettrimsorderdetailsbynew(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("SUMMARYREPORT_new", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetPOSheet(string mode, Int32 pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetPOSheet1(string mode, string pono)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", pono);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Updatebom_fabric(string mode, string catelog, Int32 _bomitemid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@id1", _bomitemid);
            para[2] = objPara.GetPara("@name", catelog);

            DataTable ds = new DataTable();
            ds = obj.GetTable("BindDDL", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getcatelogwisesum(string mode, string catelog)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", catelog);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable GetSizechartcolorwise(string mode, string catelog, Int32 regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", catelog);
            para[2] = objPara.GetPara("@sampleid", regid);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable Getitemnamestock(string mode, string _itemname)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@remark", _itemname);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable GetTrimsDetails(string mode, Int32 _supplierid, string _status)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", _supplierid);
            para[2] = objPara.GetPara("@remark", _status);

            DataTable ds = new DataTable();
            ds = obj.GetTable("IU_bookingsample", para, true);
            return ds;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public void insert(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", objbooking.Sampleid);
            para[2] = objPara.GetPara("@date", objbooking.Date);
            para[3] = objPara.GetPara("@commentrecd", objbooking.Comment);
            para[4] = objPara.GetPara("@remark", objbooking.Remark);
            para[5] = objPara.GetPara("@disptachdate", objbooking.DispatchDate);
            para[6] = objPara.GetPara("@isdeliver", objbooking.Result);
            para[7] = objPara.GetPara("@length", objbooking.Tlength);
            para[8] = objPara.GetPara("@totalqty", objbooking.Qty);

            obj.IUD("IU_bookingsample", para);
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //selectall

    public DataTable selectall(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyresult_True(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyresult_False(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyresult(string mode, BO_Add_booking objbooking)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();
        DataTable dt = new DataTable();
        try
        {

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@sampleid", objbooking.Sampleid);
            para[2] = objPara.GetPara("@isdeliver", objbooking.Result);

            dt = obj.SelectByPara("IU_bookingsample", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


}

