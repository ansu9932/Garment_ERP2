using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class TRIMSAVAILABLESTOCKLIST : Form
    {
        public TRIMSAVAILABLESTOCKLIST()
        {
            InitializeComponent();
        }

        private void txtitemnumber_KeyDown(object sender, KeyEventArgs e)
        {
            //gvavailablestock
            if (e.KeyCode == Keys.Enter)
            {
                bind_availablestocklist(Convert.ToInt32(txtitemnumber.Text));
            }
        }

        private void bind_availablestocklist(int _itemid)
        {
            GVSUMMARYPHYSICAL.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.availablestocklist_trims("availablestocklist_trims", _itemid);

            DataTable dtONTHEWAY = new DataTable();
            dtONTHEWAY = bal.availablestocklist_trims("GETONTHEWAYDETAILSTRIMS", _itemid);

            DataTable dtreserveqty = new DataTable();
            dtreserveqty = bal.availablestocklist_trims("GETRESERVEDETAILSTRIMS", _itemid);

            DataTable dtsummary = new DataTable();
            dtsummary = bal.availablestocklist_trims("trimsstocklistbyitemid", _itemid);

            if (dtsummary.Rows.Count > 0)
            {
                GVSUMMARYPHYSICAL.DataSource = dtsummary;
                Common.gridcolor2(GVSUMMARYPHYSICAL);
            }

            if (dt.Rows.Count > 0)
            {
                gvavailablestock.DataSource = dt;
                Common.gridcolor1(gvavailablestock);
            }
            if (dtONTHEWAY.Rows.Count > 0)
            {
                gvonthewayqty.DataSource = dtONTHEWAY;
                Common.gridcolor2(gvonthewayqty);
            }
            if (dtreserveqty.Rows.Count > 0)
            {
                gvreservestocklist.DataSource = dtreserveqty;
                Common.gridcolor2(gvreservestocklist);
            }

            LIVETRIMSISSUEDVOUCHER(_itemid);
        }

        private void LIVETRIMSISSUEDVOUCHER(int _itemid)
        {
            DataColumn dcDATE = new DataColumn("DATE", typeof(string));
            DataColumn dc1ITEMID = new DataColumn("ITEMID", typeof(string));
            DataColumn dc2ITEMNAME = new DataColumn("ITEMNAME", typeof(string));
            DataColumn dc3REF = new DataColumn("REF", typeof(string));
            DataColumn dc4SHAD = new DataColumn("SHAD", typeof(string));
            DataColumn dc5SIZE = new DataColumn("SIZE", typeof(string));
            DataColumn dc6LPONO = new DataColumn("LPONO", typeof(string));
            DataColumn dc7INWORD = new DataColumn("IN WORD", typeof(string));
            DataColumn dc8OUTWORD = new DataColumn("OUT WORD", typeof(string));
            DataColumn dc9BALQTY = new DataColumn("BALANCEQTY", typeof(string));
            DataColumn dC10PONO = new DataColumn("PONO", typeof(string));
            DataColumn dCFACTORYNAME = new DataColumn("FACTORYNAME", typeof(string));




            // Creating DataTable Object
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            //Adding columns to DataTable
            dt.Columns.Add(dcDATE);
            dt.Columns.Add(dc1ITEMID);
            dt.Columns.Add(dc2ITEMNAME);
            dt.Columns.Add(dc3REF);
            dt.Columns.Add(dc4SHAD);
            dt.Columns.Add(dc5SIZE);
            dt.Columns.Add(dc6LPONO);
            dt.Columns.Add(dc7INWORD);
            dt.Columns.Add(dc8OUTWORD);
            dt.Columns.Add(dc9BALQTY);
            dt.Columns.Add(dC10PONO);
            dt.Columns.Add(dCFACTORYNAME);


            gvhistryreport.DataSource = null;



            decimal _BALANCE = decimal.Zero;

            DataTable dt_inword = new DataTable();
            dt_inword = bal.availablestocklist_trims("GETgrvitemidlist", _itemid);

            for (int i1 = 0; i1 < dt_inword.Rows.Count; i1++)
            {
                DataTable dt3 = new DataTable();
                dt3 = bal.availablestocklist_trims_grvitemid_inword("trimsinworddetailsbygrvitemid", Convert.ToInt32(dt_inword.Rows[i1]["grvitemid"].ToString()));

                if (dt3.Rows.Count > 0)
                {
                    decimal _OUTWORD = decimal.Zero;
                    decimal _INWORD = decimal.Zero;
                    decimal _INWORD_RATE = decimal.Zero;
                    decimal _INWORD_VALAUE = decimal.Zero;
                    decimal _patterninword = decimal.Zero;

                    DataTable dtrate = new DataTable();
                    BAL_Add_Febric balfab = new BAL_Add_Febric();
                    _INWORD = Convert.ToDecimal(dt3.Rows[0]["IN WORD"].ToString());


                    DataRow dr = dt.NewRow();

                    dr["DATE"] = dt3.Rows[0]["DATE"].ToString();
                    dr["ITEMID"] = dt3.Rows[0]["ITEMID"].ToString();
                    dr["ITEMNAME"] = dt3.Rows[0]["itemname"].ToString();
                    dr["REF"] = dt3.Rows[0]["itemreferencename"].ToString();
                    dr["SHAD"] = dt3.Rows[0]["shadereferencename"].ToString();
                    dr["SIZE"] = dt3.Rows[0]["size"].ToString();
                    dr["IN WORD"] = _INWORD.ToString();
                    dr["OUT WORD"] = _OUTWORD;
                    dr["BALANCEQTY"] = _BALANCE + _INWORD;
                    dr["PONO"] = dt3.Rows[0]["PONO"].ToString();
                    dr["FACTORYNAME"] = dt3.Rows[0]["FACTORYNAME"].ToString();
                    _BALANCE = _INWORD;

                    dt.Rows.Add(dr);


                    //end of inword by  per grvitemid 


                    DataTable dt4 = new DataTable();
                    dt4 = bal.availablestocklist_trims_grvitemid_inword("trimsoutworddetailsbygrvitemid1", Convert.ToInt32(dt_inword.Rows[i1]["grvitemid"].ToString()));


                    if (dt4.Rows.Count < 0)
                    {
                        dt4 = bal.availablestocklist_trims_grvitemid_inword("trimsoutworddetailsbygrvitemid2", Convert.ToInt32(dt_inword.Rows[i1]["grvitemid"].ToString()));

                    }
                    if (dt4.Rows.Count > 0)
                    {
                        for (int J = 0; J < dt4.Rows.Count; J++)
                        {
                            _OUTWORD = Convert.ToDecimal(dt4.Rows[J]["OUT WORD"].ToString());

                            DataRow dr1 = dt.NewRow();

                            _BALANCE = (_BALANCE) - (_OUTWORD);
                            dr1["DATE"] = dt4.Rows[J]["date"].ToString();
                            dr1["ITEMID"] = dt4.Rows[J]["ITEMID"].ToString();
                            dr1["ITEMNAME"] = dt4.Rows[J]["itemname"].ToString();
                            dr1["REF"] = dt4.Rows[J]["itemreferencename"].ToString();
                            dr1["SHAD"] = dt4.Rows[J]["shadereferencename"].ToString();
                            dr1["SIZE"] = dt4.Rows[J]["size"].ToString();
                            dr1["IN WORD"] = "-";
                            dr1["OUT WORD"] = _OUTWORD;
                            dr1["BALANCEQTY"] = _BALANCE;
                            dr1["PONO"] = dt4.Rows[J]["PONO"].ToString();
                            dr1["FACTORYNAME"] = dt4.Rows[J]["FACTORYNAME"].ToString();

                            dt.Rows.Add(dr1);
                        }
                    }
                }



            }

            gvhistryreport.DataSource = dt;
            Common.gridcolor1(gvhistryreport);

        }

        private void TRIMSAVAILABLESTOCKLIST_Load(object sender, EventArgs e)
        {

        }
    }
}
