using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;


public class BAL_Add_Febric
{
    public BAL_Add_Febric()
    {
        
    }

    BAL_GetPara objPara = new BAL_GetPara();

    public DataTable GETJOBWORKDETAILSBYITEMNAME(string mode,string _ITEMNAME)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _ITEMNAME);

            dt = obj.SelectByPara("IU_JOBWORK", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GETITEMNAME_JOBORDER(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_JOBWORK", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updategetpoissueddetailsbyzero_factorytofactory(string mode, Int32 fbdonumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fbdonumber", fbdonumber);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable poissuedfabricvoucherbyfbdono(string mode, Int32 fbdonumber)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fbdonumber", fbdonumber);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getmergekeynumber(string mode, Int32 _poid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@poid", _poid);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable truncatetable(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insertbarcodenumber(string mode, BO_Add_Fabric objfb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@barcode", objfb.Barcodenumber);
            para[2] = objPara.GetPara("@pono", objfb.PONO1);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable checkingbarcode(string mode, BO_Add_Fabric objfb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@barcode", objfb.Barcodenumber);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insertpoissueddetails(string mode, BO_Add_Fabric objfb)
    {
        SqlParameter[] para = new SqlParameter[15];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono1", objfb.Pono);
            para[2] = objPara.GetPara("@issueddate", objfb.Issueddate);
            para[3] = objPara.GetPara("@datetime", objfb.Date);
            para[4] = objPara.GetPara("@issuedroll", objfb.Issuedroll);
            para[5] = objPara.GetPara("@etfno1", objfb.ETFNo1);
            para[6] = objPara.GetPara("@color", objfb.Color);
            para[7] = objPara.GetPara("@factoryname", objfb.Fcyname);
            para[8] = objPara.GetPara("@issuedqty", objfb.Issuedqty);
            para[9] = objPara.GetPara("@unitqty", objfb.Unitqty);
            para[10] = objPara.GetPara("@regid", objfb.Regid);
            para[11] = objPara.GetPara("@codex", objfb.Codex);
            para[12] = objPara.GetPara("@remark", objfb.Remark);
            para[13] = objPara.GetPara("@istransfer", objfb.Istransfer);
            para[14] = objPara.GetPara("@Trimsdono", objfb.Trimsdono);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable physicalqtyupload(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatephysicalqtyupload1(string mode, Int32 _fstockid, decimal _qty)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@qty", _qty);
            para[2] = objPara.GetPara("@fstockid", _fstockid);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatephysicalqtyupload11(string mode, string etfno, string color, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno2", etfno);
            para[2] = objPara.GetPara("@color", color);
            para[3] = objPara.GetPara("@lpono1", _lpono);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable finalqtyupdatestock(string mode, string etfno, string color, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno2", etfno);
            para[2] = objPara.GetPara("@color", color);
            para[3] = objPara.GetPara("@lpono", _lpono);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatephysicalqtyupload(string mode, string invoiceno, string etfno, string color, Int32 _lpono, decimal _qty)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", invoiceno);
            para[2] = objPara.GetPara("@etfno2", etfno);
            para[3] = objPara.GetPara("@color", color);
            para[4] = objPara.GetPara("@lpono1", _lpono);
            para[5] = objPara.GetPara("@qty", _qty);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insertfabricreservedfromissued(string mode, BO_Add_Fabric objfb)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@issueddate", objfb.Date);
            para[2] = objPara.GetPara("@qty", objfb.QTY);
            para[3] = objPara.GetPara("@regid", objfb.Regid);
            para[4] = objPara.GetPara("@remark", objfb.Remark);
            para[5] = objPara.GetPara("@reservedid", objfb.Reserveid);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable INSERT_FBDOITEM(string mode, BO_Add_Fabric objfb)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objfb.Date);
            para[2] = objPara.GetPara("@PKITEMID", objfb.Pkitemid);
            para[3] = objPara.GetPara("@trimsdono", objfb.Trimsdono);
            para[4] = objPara.GetPara("@qty", objfb.QTY);
            para[5] = objPara.GetPara("@pono", objfb.PONO1);
            para[6] = objPara.GetPara("@regid", objfb.Regid);
            para[7] = objPara.GetPara("@waytype", objfb.Waytype);
            para[8] = objPara.GetPara("@drivername", objfb.Drivername);
            para[9] = objPara.GetPara("@fromfactoryname", objfb.Fromfactoryname);
            para[10] = objPara.GetPara("@tofactoryname", objfb.Tofactoryname);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable CREATEBUNDELNOPRINT(string mode, Int32 _MARKERID, Int32 _LAYNO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID2", _MARKERID);
            para[2] = objPara.GetPara("@ID1", _LAYNO);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable GETRATEBYLPONOANDETFNOANDCOLOR(string mode, string _ETFNO, string _COLOR, Int32 _lpono)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _ETFNO);
            para[2] = objPara.GetPara("@NAME1", _COLOR);
            para[3] = objPara.GetPara("@id1", _lpono);

            dt = obj.GetTable("IU_FabricStockDetails", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable TOTALFABVALUEBYETFNO(string mode, string _ETFNO, string _COLOR, string _FCYNAME)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@NAME", _ETFNO);
            para[2] = objPara.GetPara("@NAME1", _COLOR);
            para[3] = objPara.GetPara("@NAME2", _FCYNAME);

            dt = obj.GetTable("IU_FabricStockDetails", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable TOTALFABVALUE(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.GetTable("IU_FabricStockDetails", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataSet CREATEBUNDELNOPRINT1(string mode, Int32 _MARKERID, Int32 _LAYNO)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataSet dt = new DataSet();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@ID2", _MARKERID);
            para[2] = objPara.GetPara("@ID1", _LAYNO);

            dt = obj.GetDataSet("IU_FabricStockDetails", para, true);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable checketfnobyenquiryno(string mode, string _etfno, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", _etfno);
            para[2] = objPara.GetPara("@id1", _regid);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Getfebricdetailsbyartnoandtype(string febartno, string type)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", type);
            para[1] = objPara.GetPara("@name", febartno);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable Getfebricdetailsbyetfnoandtype(int fabriqreqid, string type)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", type);
            para[1] = objPara.GetPara("@id1", fabriqreqid);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable deletebyfebproductid(string mode, int ID)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@febproductid", ID);

            dt = obj.SelectByPara("IU_febproductdetials", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //selectallreminder

    public DataTable selectallreminder(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getallbyreserved(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public bool Checkifexits(string mode, BO_Add_Fabric objfeb)
    {
        DataTable dt = new DataTable();
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();


        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@artno", objfeb.ArtNo);
            para[2] = objPara.GetPara("@rangid", objfeb.RangeID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        { throw ex; }


    }
    public bool checkifexits_artnoetfno(string mode, BO_Add_Fabric objfeb)
    {
        DataTable dt = new DataTable();
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();


        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@artno", objfeb.ArtNo);
            para[2] = objPara.GetPara("@supplierid", objfeb.RangeID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        { throw ex; }


    }
    public DataTable getrangesupplier(string mode, BO_Add_Fabric objfeb)
    {
        DataTable dt = new DataTable();
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();


        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objfeb.SupplierID);
            para[2] = objPara.GetPara("@isrange", objfeb.IsRange);

            dt = obj.SelectByPara("IU_Supplierrangedetails", para);
            return dt;
        }
        catch (Exception ex)
        { throw ex; }
    }

    public DataTable getrange(string mode, BO_Add_Fabric objfeb)
    {
        DataTable dt = new DataTable();
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();


        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objfeb.SupplierID);
            para[2] = objPara.GetPara("@isrange", objfeb.IsRange);

            dt = obj.SelectByPara("IU_Supplierrangedetails", para);
            return dt;
        }
        catch (Exception ex)
        { throw ex; }
    }
    public void updaterange(string mode, BO_Add_Fabric objfeb)
    {
        DataTable dt = new DataTable();
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();


        try
        {
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objfeb.SupplierID);
            para[2] = objPara.GetPara("@startingrange", objfeb.StartingRange);
            para[3] = objPara.GetPara("@endingrage", objfeb.EndingRage);
            para[4] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[5] = objPara.GetPara("@isrange", objfeb.IsRange);

            obj.IUD("IU_Supplierrangedetails", para);

        }
        catch (Exception ex)
        { throw ex; }
    }

    //IU_Supplierpricedetails
    //getalldetalsbysupplierid
    public DataTable updatestatus_Handloom_BuyerReceivedddate(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", objfeb.RangeID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatestatus_Handloom_BuyerIssueddate(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", objfeb.RangeID);
            para[2] = objPara.GetPara("@buyername", objfeb.Buyername);
            para[3] = objPara.GetPara("@swatchstatus", objfeb.Swatchstatus);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getproductioncapacity(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getbarcodeid1(string mode, Int32 id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", id);
            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getfactoryname(string mode, Int32 id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", id);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getbuyername(string mode, Int32 id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", id);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getbarcodeid(string mode, Int32 id, string type)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", id);
            para[2] = objPara.GetPara("@swatchtype", type);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getalldetalsbysupplierid(string mode, int sid, string artno)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", sid);
            para[2] = objPara.GetPara("@artno", artno);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable getrangebyetfno(string mode, string etfno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@name", etfno);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getalldetalsbyartno(string mode, string artno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@artno", artno);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getalldetalsbyartnosupplierid(string mode, string artno, Int32 supplierid)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@artno", artno);
            para[2] = objPara.GetPara("@supplierid", supplierid);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable selectallbyartno(string mode, string artno)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@artno", artno);

            dt = obj.SelectByPara("IU_artno", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable insertartno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@artno", objfeb.ArtNo);
            para[3] = objPara.GetPara("@location", objfeb.Location);
            para[4] = objPara.GetPara("@regid", objfeb.Regid);
            para[5] = objPara.GetPara("@swatchtype", objfeb.Swatchtype);

            dt = obj.SelectByPara("IU_artno", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable insertH(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@regid", objfeb.Regid);
            para[3] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[4] = objPara.GetPara("@price", objfeb.Price);
            para[5] = objPara.GetPara("@priceunit", objfeb.PriceUnit);
            para[6] = objPara.GetPara("@remark", objfeb.Remark);
            para[7] = objPara.GetPara("@moqord", objfeb.MOQORD);
            para[8] = objPara.GetPara("@pricecode", objfeb.PriceCode);
            para[9] = objPara.GetPara("@moqcol", objfeb.MOQCOL);
            para[10] = objPara.GetPara("@pricedate", objfeb.Recedate);
            para[11] = objPara.GetPara("@supplierid", objfeb.SupplierID);

            dt = obj.SelectByPara("IU_histrydetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable allhistrybyetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_histrydetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //insertreceive

    public DataTable insertreceive(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@fabricreqid", objfeb.Fabricid);
            para[2] = objPara.GetPara("@senddate", objfeb.Sentdate);
            para[3] = objPara.GetPara("@regid", objfeb.Regid);
            para[4] = objPara.GetPara("@fabricstatus", objfeb.Febstatus);

            dt = obj.SelectByPara("IU_fabricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //insertrequest
    public DataTable insertrequest(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[14];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@requestdate", objfeb.Requestdate);
            para[2] = objPara.GetPara("@receiveddate", objfeb.Recedate);
            para[3] = objPara.GetPara("@size", objfeb.Size);
            para[4] = objPara.GetPara("@color", objfeb.Color);
            para[5] = objPara.GetPara("@length", objfeb.Length);
            para[6] = objPara.GetPara("@season", objfeb.Season);
            para[7] = objPara.GetPara("@isfabric", objfeb.Isfabric);
            para[8] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[9] = objPara.GetPara("@regid", objfeb.Regid);
            para[10] = objPara.GetPara("@producttype", objfeb.ProudctType);
            para[11] = objPara.GetPara("@lengthtype", objfeb.LengthType);
            para[12] = objPara.GetPara("@sampleid", objfeb.SampleLengthID);
            para[13] = objPara.GetPara("@newetfno", objfeb.NewETFNO);

            dt = obj.SelectByPara("IU_fabricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable update_Stock(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@tempstock", objfeb.Tempstock);
            para[2] = objPara.GetPara("@stock", objfeb.Stock);
            para[3] = objPara.GetPara("@date", objfeb.Date);
            para[4] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[5] = objPara.GetPara("@color", objfeb.Color);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //IU_febproductdetials


    public DataTable insert_fabricproducttype(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@febproductname", objfeb.ProudctType);
            dt = obj.SelectByPara("IU_febproductdetials", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable insert_propose(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@buyername", objfeb.Buyername);
            para[2] = objPara.GetPara("@fabricusername", objfeb.FabUserName);
            para[3] = objPara.GetPara("@regid", objfeb.Regid);
            para[4] = objPara.GetPara("@barcodeid", objfeb.BarcodeID);
            para[5] = objPara.GetPara("@orderdate", objfeb.DateWise);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable insert_fabricsending(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@composition", objfeb.Composition);
            para[3] = objPara.GetPara("@color", objfeb.Color);
            para[4] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[5] = objPara.GetPara("@meter", objfeb.Meter1);
            para[6] = objPara.GetPara("@merchantname", objfeb.Remark);
            para[7] = objPara.GetPara("@regid", objfeb.Regid);
            para[8] = objPara.GetPara("@status", objfeb.Status);

            dt = obj.SelectByPara("IU_Fabrisendingdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert_Stock(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[12];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@regid", objfeb.Regid);
            para[3] = objPara.GetPara("@color", objfeb.MOQCOL);
            para[4] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[5] = objPara.GetPara("@price", objfeb.Price);
            para[6] = objPara.GetPara("@tempstock", objfeb.Tempstock);
            para[7] = objPara.GetPara("@filelocation", objfeb.Location);
            para[8] = objPara.GetPara("@priceunit", objfeb.PriceUnit);
            para[9] = objPara.GetPara("@pricecode", objfeb.PriceCode);
            para[10] = objPara.GetPara("@stock", objfeb.Stock);
            para[11] = objPara.GetPara("@supplierid", objfeb.SupplierID);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable update_reminder(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objfeb.DateWise);
            para[2] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[3] = objPara.GetPara("@regid", objfeb.Regid);

            dt = obj.SelectByPara("IU_reminderfebricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable search_importshipmentbyinvoiceno(string mode, BO_Add_SHIPMENT objship)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@invoiceno", objship.Invoiceno);

            dt = obj.SelectByPara("IU_SHIPMENTDETAILS", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectall_importshipment(string mode)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_SHIPMENTDETAILS", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatemergekeynumber1(string mode, Int32 _pkid, Int32 _mergekey, Int32 _POID, string _SHANO)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mergekey", _mergekey);
            para[2] = objPara.GetPara("@pkid", _pkid);
            para[3] = objPara.GetPara("@POID", _POID);
            para[4] = objPara.GetPara("@SHANO", _SHANO);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updatemergekeynumber(string mode, Int32 _pkid, Int32 _mergekey, Int32 _POID)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@mergekey", _mergekey);
            para[2] = objPara.GetPara("@pkid", _pkid);
            para[3] = objPara.GetPara("@POID", _POID);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable get_reminder_datewise(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objfeb.DateWise);

            dt = obj.SelectByPara("IU_reminderfebricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable get_reminder_months(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@months", objfeb.Date);

            dt = obj.SelectByPara("IU_reminderfebricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //deletereminderbyetfno

    public DataTable deletereminderbyetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_reminderfebricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable IU_reminder(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@datetime", objfeb.DateWise);
            para[2] = objPara.GetPara("@months", objfeb.Monthwise);
            para[3] = objPara.GetPara("@regid", objfeb.Regid);
            para[4] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_reminderfebricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable insert_cardandhanger(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@regid", objfeb.Regid);
            para[3] = objPara.GetPara("@artno", objfeb.ArtNo);
            para[4] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[5] = objPara.GetPara("@location", objfeb.Location);
            para[6] = objPara.GetPara("@swatchtype", objfeb.Swatchtype);
            para[7] = objPara.GetPara("@rangid", objfeb.RangeID);
            para[8] = objPara.GetPara("@color", objfeb.Color);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }

    public DataTable insert_etfdetails(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[34];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@regid", objfeb.Regid);
            para[3] = objPara.GetPara("@rangid", objfeb.RangeID);
            para[4] = objPara.GetPara("@artno", objfeb.ArtNo);
            para[5] = objPara.GetPara("@febproductid", objfeb.FabricProductID);
            para[6] = objPara.GetPara("@categoryid", objfeb.CategoryID);
            para[7] = objPara.GetPara("@subcategoryid", objfeb.SubCategoryID);
            para[8] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[9] = objPara.GetPara("@composition", objfeb.Composition);
            para[10] = objPara.GetPara("@weight", objfeb.Weight);
            para[11] = objPara.GetPara("@width", objfeb.Width);
            para[12] = objPara.GetPara("@remark", objfeb.Remark);
            para[13] = objPara.GetPara("@isetfno", objfeb.IsETFNO);
            para[14] = objPara.GetPara("@newetfno", objfeb.NewETFNO);
            para[15] = objPara.GetPara("@supplierid", objfeb.SupplierID);

            para[16] = objPara.GetPara("@price", objfeb.Price);
            para[17] = objPara.GetPara("@moqord", objfeb.MOQORD);
            para[18] = objPara.GetPara("@leadingtime", objfeb.LeadingTime);
            para[19] = objPara.GetPara("@devref", objfeb.DEVREF);
            para[20] = objPara.GetPara("@counteretf", objfeb.CounterRef);
            para[21] = objPara.GetPara("@location", objfeb.Location);
            para[22] = objPara.GetPara("@priceunit", objfeb.PriceUnit);
            para[23] = objPara.GetPara("@code", objfeb.PriceCode);
            para[24] = objPara.GetPara("@finishtype", objfeb.FinishingType);
            para[25] = objPara.GetPara("@currencyid", objfeb.CurrencyID);
            para[26] = objPara.GetPara("@moqcol", objfeb.MOQCOL);
            para[26] = objPara.GetPara("@moqcol", objfeb.MOQCOL);
            para[27] = objPara.GetPara("@contruction", objfeb.Construction);
            para[28] = objPara.GetPara("@pricecode", objfeb.PriceCode);
            para[29] = objPara.GetPara("@widthunit", objfeb.WidthUnit);
            para[30] = objPara.GetPara("@newetfno1", objfeb._NEWETFNO1);
            para[31] = objPara.GetPara("@yardcount", objfeb.YARDCOUNT);
            para[32] = objPara.GetPara("@density", objfeb.DENSITY);
            para[33] = objPara.GetPara("@SWATCHTYPE", objfeb.SWATCHTYPE);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable insert(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[36];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@regid", objfeb.Regid);
            para[3] = objPara.GetPara("@rangid", objfeb.RangeID);
            para[4] = objPara.GetPara("@artno", objfeb.ArtNo);
            para[5] = objPara.GetPara("@moqcol", objfeb.MOQCOL);
            para[6] = objPara.GetPara("@febproductid", objfeb.FabricProductID);
            para[7] = objPara.GetPara("@categoryid", objfeb.CategoryID);
            para[8] = objPara.GetPara("@subcategoryid", objfeb.SubCategoryID);
            para[9] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[10] = objPara.GetPara("@composition", objfeb.Composition);
            para[11] = objPara.GetPara("@weight", objfeb.Weight);
            para[12] = objPara.GetPara("@width", objfeb.Width);
            para[13] = objPara.GetPara("@price", objfeb.Price);
            para[14] = objPara.GetPara("@moqord", objfeb.MOQORD);
            para[15] = objPara.GetPara("@leadingtime", objfeb.LeadingTime);
            para[16] = objPara.GetPara("@devref", objfeb.DEVREF);
            para[17] = objPara.GetPara("@counteretf", objfeb.CounterRef);
            para[18] = objPara.GetPara("@location", objfeb.Location);
            para[19] = objPara.GetPara("@priceunit", objfeb.PriceUnit);
            para[20] = objPara.GetPara("@code", objfeb.PriceCode);
            para[21] = objPara.GetPara("@remark", objfeb.Remark);
            para[22] = objPara.GetPara("@isetfno", objfeb.IsETFNO);
            para[23] = objPara.GetPara("@finishtype", objfeb.FinishingType);
            para[24] = objPara.GetPara("@isreserved", objfeb.ISRESERVED);
            para[25] = objPara.GetPara("@swatchtype", objfeb.Swatchtype);
            para[26] = objPara.GetPara("@symbol1", objfeb.Symbol1);
            para[27] = objPara.GetPara("@symbol2", objfeb.Symbol2);
            para[28] = objPara.GetPara("@symbol3", objfeb.Symbol3);
            para[29] = objPara.GetPara("@symbol4", objfeb.Symbol4);
            para[30] = objPara.GetPara("@symbol5", objfeb.Symbol5);
            para[31] = objPara.GetPara("@symbol6", objfeb.Symbol6);
            para[32] = objPara.GetPara("@care1", objfeb.Care1);
            para[33] = objPara.GetPara("@care2", objfeb.Care2);
            para[34] = objPara.GetPara("@care3", objfeb.Care3);
            para[35] = objPara.GetPara("@currencyid", objfeb.CurrencyID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //updatestatusisfabricbyetfno
    public void updatestatusisfabricbyetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isfabric", objfeb.Isfabric);
            para[2] = objPara.GetPara("@receiveddate ", objfeb.Recedate);
            para[3] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_fabricdetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable outmerchatdetails_handloomandlabdiops(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@merchantname", objfeb.Merchtname);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }

    public DataTable outmerchatdetailsbysending(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }

    //updatestatusisfabric
    public void updatestatusisfabric(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[5];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isfabric", objfeb.Isfabric);
            para[2] = objPara.GetPara("@receiveddate ", objfeb.Recedate);
            para[3] = objPara.GetPara("@sampleid", objfeb.SampleLengthID);
            para[4] = objPara.GetPara("@fabricusername", objfeb.FabUserName);

            dt = obj.SelectByPara("IU_fabricdetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    //updatestatusreceived

    public void updatestatusreceived(string mode, string etfno, string status, DateTime date)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@status", status);
            para[2] = objPara.GetPara("@etfno", etfno);
            para[3] = objPara.GetPara("@acceptdate", DateTime.Now);

            dt = obj.SelectByPara("IU_Fabrisendingdetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //update_swatch_hanger

    public DataTable update_swatch_hanger(string mode, string newetfno, string librarytype, string pricecode, string location, string pricedatecode, string color, Int32 hid)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pricedatecode", pricedatecode);
            para[2] = objPara.GetPara("@pricecode", pricecode);
            para[3] = objPara.GetPara("@location", location);
            para[4] = objPara.GetPara("@librarytype", librarytype);
            para[5] = objPara.GetPara("@newetfno", newetfno);
            para[6] = objPara.GetPara("@color", color);
            para[7] = objPara.GetPara("@regid", hid);

            dt = obj.SelectByPara("IU_hangerlibrary", para);

            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //[IU_handlooplibrary]
    //update_swatch_labdips

    public DataTable update_swatch_labdips(string mode, string newetfno, string librarytype, string pricecode, string location, string pricedatecode, string color, Int32 labid, string pantoneref, string labdipsref, string options)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pricedatecode", pricedatecode);
            para[2] = objPara.GetPara("@pricecode", pricecode);
            para[3] = objPara.GetPara("@location", location);
            para[4] = objPara.GetPara("@librarytype", librarytype);
            para[5] = objPara.GetPara("@newetfno", newetfno);
            para[6] = objPara.GetPara("@colour", color);
            para[7] = objPara.GetPara("@regid", labid);
            para[8] = objPara.GetPara("@pantoneref", pantoneref);
            para[9] = objPara.GetPara("@options", options);
            para[10] = objPara.GetPara("@labdipsref", labdipsref);

            dt = obj.SelectByPara("IU_handlooplibrary", para);

            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable update_swatchdetails(string mode, string newetfno, string librarytype, string pricecode, string location, string pricedatecode, string color, string tlength, Int32 sid)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pricedatecode", pricedatecode);
            para[2] = objPara.GetPara("@pricecode", pricecode);
            para[3] = objPara.GetPara("@location", location);
            para[4] = objPara.GetPara("@librarytype", librarytype);
            para[5] = objPara.GetPara("@newetfno", newetfno);
            para[6] = objPara.GetPara("@colour", color);
            para[7] = objPara.GetPara("@totallength", tlength);
            para[8] = objPara.GetPara("@regid", sid);

            dt = obj.SelectByPara("IU_SampleLibrary", para);

            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable update_supplieretfdetails(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@composition", objfeb.Composition);
            para[2] = objPara.GetPara("@weight", objfeb.Weight);
            para[3] = objPara.GetPara("@width", objfeb.Width);
            para[4] = objPara.GetPara("@pricecode", objfeb.PriceCode);
            para[5] = objPara.GetPara("@widthunit", objfeb.WidthUnit);
            para[6] = objPara.GetPara("@newetfno", objfeb.NewETFNO);
            para[7] = objPara.GetPara("@artno", objfeb.ArtNo);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);

            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable update(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[9];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();

            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@date", objfeb.Date);
            para[2] = objPara.GetPara("@regid", objfeb.Regid);
            para[3] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[4] = objPara.GetPara("@price", objfeb.Price);
            para[5] = objPara.GetPara("@moqord", objfeb.MOQORD);
            para[6] = objPara.GetPara("@priceunit", objfeb.PriceUnit);
            para[7] = objPara.GetPara("@code", objfeb.PriceCode);
            para[8] = objPara.GetPara("@isetfno", objfeb.IsETFNO);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);

            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectallstock(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    public DataTable getfabricstock(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    //selectallstock
    public DataTable selectallstock1(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getalldetailsbyhandloomandlabdips(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@code", objfeb.LengthType);
            para[2] = objPara.GetPara("@rangid", objfeb.FabricProductID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable getalldetailsbyhangerandcardanddatewise(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@code", objfeb.LengthType);
            para[2] = objPara.GetPara("@rangid", objfeb.FabricProductID);
            para[3] = objPara.GetPara("@orderdate", objfeb.DateWise);
            para[4] = objPara.GetPara("@requestedno", objfeb.Monthwise);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getalldetailsbyhangerandcard(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@code", objfeb.LengthType);
            para[2] = objPara.GetPara("@rangid", objfeb.FabricProductID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getallrecordbylibid_Handloom(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[4];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@newetfno", objfeb.NewETFNO);
            para[2] = objPara.GetPara("@swatchtype", objfeb.LengthType);
            para[3] = objPara.GetPara("@rangid", objfeb.RangeID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable selectallorder(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@newetfno", objfeb.NewETFNO);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //getdetailsbyetfno1
    public DataTable getdetailsbyetfno1(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@code", objfeb.Color);
            para[2] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getdetailsbyetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isetfno", objfeb.IsETFNO);
            para[2] = objPara.GetPara("@etfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    //selectallisfabricfalse

    public DataTable selectallisfabricfalse(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isfabric", objfeb.Isfabric);

            dt = obj.SelectByPara("IU_fabricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getswatchesdetails_isshowroom(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable getallfabricistrue(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_fabricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable selectallisfabrictrue(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@isfabric", objfeb.Isfabric);

            dt = obj.SelectByPara("IU_fabricdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    //fabricrequest
    public DataTable getmarchant(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("BindDDL", para);

            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //getallbyetfno

    //getdetailsbynewetfno
    public DataTable getdetailsbynewetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@rangid", objfeb.RangeID);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable update_stocklength(string mode, Int32 id, decimal Tlength)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@libid", id);
            para[2] = objPara.GetPara("@totallength", Tlength);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable issuedsummaryqtylist(string mode, Int32 _regid)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@regid", _regid);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable updaterollno_true(string mode, string _codex)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@codex", _codex);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable ISSUEDFABRICTOPRODUCTION(string mode, BO_Add_Fabric objfb)
    {
        SqlParameter[] para = new SqlParameter[11];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@pono", objfb.Pono);
            para[2] = objPara.GetPara("@issueddate", objfb.Issueddate);
            para[3] = objPara.GetPara("@datetime", objfb.Issuedrolldatetime);
            para[4] = objPara.GetPara("@factoryname", objfb.Fcyname);
            para[5] = objPara.GetPara("@issuedqty", objfb.Issuedqty);
            para[6] = objPara.GetPara("@regid", objfb.Regid);
            para[7] = objPara.GetPara("@codex", objfb.Codex);
            para[8] = objPara.GetPara("@remark", objfb.Remark);
            para[9] = objPara.GetPara("@istransfer", objfb.Istransfer);
            para[10] = objPara.GetPara("@isclosed", objfb.Isclosed);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    public DataTable alletfno_smpllength_StockbySamplelengthID(string mode, Int32 id)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@libid", id);

            dt = obj.SelectByPara("IU_SampleLibrary", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public DataTable getallbyetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@newetfno", objfeb.ETFNo);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }


    //fabricrequest
    public DataTable fabricrequest(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_FabricStockDetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }
    //checkisreserved

    public DataTable checkisreserved(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }


    public DataTable search_propose(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[3];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@orderdate", objfeb.DateWise);
            para[2] = objPara.GetPara("@code", objfeb.Monthwise);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }

    public DataTable searchfebricproduct(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@febproductname", objfeb.ProudctType);

            dt = obj.SelectByPara("IU_febproductdetials", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    //selectallweight

    public DataTable selectallweight(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectall_febproduct(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[2];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@febproductname", objfeb.ProudctType);
            dt = obj.SelectByPara("IU_febproductdetials", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }
    }
    public DataTable selectall(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Fabrisendingdetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void insertrange(string mode, BO_Add_Supplierdetail objsupplier)
    {
        SqlParameter[] para = new SqlParameter[6];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objsupplier.Supplierid);
            para[2] = objPara.GetPara("@startingrange", objsupplier.StartingRange);
            para[3] = objPara.GetPara("@endingrage", objsupplier.EndingRage);
            para[4] = objPara.GetPara("@etfno", objsupplier.ETFNO);
            para[5] = objPara.GetPara("@isrange", objsupplier.IsRange);

            obj.IUD("IU_Supplierrangedetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

    public void updateprice(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[8];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@moqord", objfeb.MOQORD);
            para[2] = objPara.GetPara("@etfno", objfeb.ETFNo);
            para[3] = objPara.GetPara("@price", objfeb.Price);
            para[4] = objPara.GetPara("@priceunit", objfeb.PriceUnit);
            para[5] = objPara.GetPara("@code", objfeb.PriceCode);
            para[6] = objPara.GetPara("@date", objfeb.Date);
            para[7] = objPara.GetPara("@remark", objfeb.Remark);

            obj.IUD("IU_Supplierpricedetails", para);

        }
        catch (Exception exp)
        {
            throw exp;
        }


    }

    public DataTable allhisetfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_histrydetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable getcount(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("IU_Supplierpricedetails", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }
    public DataTable getalletfno(string mode, BO_Add_Fabric objfeb)
    {
        SqlParameter[] para = new SqlParameter[1];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);

            dt = obj.SelectByPara("BindDDL", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }


    }

    public DataTable insert_importshipment(string mode, BO_Add_SHIPMENT objfeb)
    {
        SqlParameter[] para = new SqlParameter[16];
        DAL obj = new DAL();

        try
        {
            DataTable dt = new DataTable();
            para[0] = objPara.GetPara("@mode", mode);
            para[1] = objPara.GetPara("@supplierid", objfeb.Supplierid);
            para[2] = objPara.GetPara("@suppliername", objfeb.SUPPLIERNAME);
            para[3] = objPara.GetPara("@invoiceno", objfeb.Invoiceno);
            para[4] = objPara.GetPara("@noofpacking", objfeb.Noofpacking);
            para[5] = objPara.GetPara("@qty", objfeb.Totalqty);
            para[6] = objPara.GetPara("@goodsofdescription", objfeb.GoodsOfDescription);
            para[7] = objPara.GetPara("@invoiceamount", objfeb.Invoiceamt);
            para[8] = objPara.GetPara("@declarationno", objfeb.Declarationno);
            para[9] = objPara.GetPara("@declarationdate", objfeb.Declarationdate);
            para[10] = objPara.GetPara("@declarationtype", objfeb.Declarationtype);
            para[11] = objPara.GetPara("@safezonedecno", objfeb.Safezonedecno);
            para[12] = objPara.GetPara("@safezonedecdate", objfeb.Safezonedecdate);
            para[13] = objPara.GetPara("@safezonedectype", objfeb.Safezonedectype);
            para[14] = objPara.GetPara("@currencyid", objfeb.CurrentID);
            para[15] = objPara.GetPara("@regid", objfeb.Regid);

            dt = obj.SelectByPara("IU_SHIPMENTDETAILS", para);
            return dt;
        }
        catch (Exception exp)
        {
            throw exp;
        }

    }

}

