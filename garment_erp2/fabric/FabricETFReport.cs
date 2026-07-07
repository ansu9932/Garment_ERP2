using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class FabricETFReport : Form
    {
        DataTable dtmain = new DataTable();
        public FabricETFReport()
        {
            InitializeComponent();
        }

        private void FabricETFReport_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Bind_ProductName(); Bind_Composition(); getweightlist();
            getcategoryname_showroom();getsubcategoryname_showroom();
        }

        public void Bind_ProductName()
        {
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfeb.selectall_febproduct("selectall_febproduct", objfeb);
            if (dt.Rows.Count > 0)
            {
                gvProductName.DataSource = dt;
                Common.gridcolor2(gvProductName);
                gvProductName.Columns["febproductid"].Visible = false;
            }
        }

        public void Bind_Composition()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getcomposition");

            if (dt.Rows.Count > 0)
            {
                gvComp.DataSource = dt;
                Common.gridcolor2(gvComp);

            }
        }


        public void getcategoryname_showroom()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getcategoryname_showroom");

            if (dt.Rows.Count > 0)
            {
                gvCtg.DataSource = dt;
                Common.gridcolor2(gvCtg);
                gvCtg.Columns["categoryid"].Visible = false;
            }
        }

        public void getsubcategoryname_showroom()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getsubcategoryname_showroom");

            if (dt.Rows.Count > 0)
            {
                gvSubCtg.DataSource = dt;
                Common.gridcolor2(gvSubCtg);
                gvSubCtg.Columns["categoryid"].Visible = false;
                
            }
        }


        public void getweightlist()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getweightlist");

            if (dt.Rows.Count > 0)
            {
                gvWeight.DataSource = dt;
                Common.gridcolor2(gvWeight);

            }
        }

        public DataTable GetFabricStockProductnamewisebyfebproudctname(Int32 _ID)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetETFDetailsbyProductname("GetETFDetailsbyProductname", _ID);

            return dt;

        }


        public DataTable GetETFDetailsbyComposition(string _composition)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetETFDetailsbyComposition("GetETFDetailsbyComposition", _composition);

            return dt;

        }

        public DataTable GetETFDetailsAll()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetETFDetailsAll("GetETFDetailsAll");

            return dt;

        }
        private void btnseach_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            List<string> lsproductname = new List<string>();
            List<string> lsComposition = new List<string>();
            dtmain = new DataTable();
            DataTable dtmain1 = new DataTable();
            dtmain1 = GetETFDetailsAll();
            
            foreach (DataGridViewRow dr1 in gvProductName.Rows)
            {
                string _prdn = string.Empty;
                DataTable dtcm1 = new DataTable();
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _prdn = Convert.ToString(dr1.Cells["febproudctname"].Value.ToString());
                    //DataTable dt1 = new DataTable();
                    //dt1 = GetFabricStockProductnamewisebyfebproudctname(_prdn);

                    //dtmain.Merge(dt1);

                    DataView dv11 = new DataView();
                    dv11 = dtmain1.DefaultView;
                    dv11.RowFilter = "fabricproductname= '" + _prdn + "'";
                    dtmain.Merge(dv11.ToTable());

                }

            }
            if(dtmain.Rows.Count > 0) { dtmain1 = dtmain; }
            DataTable dtcm = new DataTable();
            foreach (DataGridViewRow dr1 in gvComp.Rows)
            {

                string _composition = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _composition = Convert.ToString(dr1.Cells["composition"].Value.ToString());

                    DataView dv11 = new DataView();
                    dv11 = dtmain1.DefaultView;
                    dv11.RowFilter = "composition= '" + _composition.Trim().ToUpper() + "'";
                    
                    dtmain.Merge(dv11.ToTable());
                    
                }

            }
            if (dtmain.Rows.Count > 0) { dtmain1 = dtmain; }
            
            DataTable dtcm11 = new DataTable();
            foreach (DataGridViewRow dr1 in gvCtg.Rows)
            {

                string _ctgname = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _ctgname = Convert.ToString(dr1.Cells["categoryname"].Value.ToString());

                    DataView dv11 = new DataView();
                    dv11 = dtmain1.DefaultView;
                    dv11.RowFilter = "categoryname= '" + _ctgname.Trim().ToUpper() + "'";

                    dtmain.Merge(dv11.ToTable());

                }

            }
            if (dtmain.Rows.Count > 0) { dtmain1 = dtmain; }

            foreach (DataGridViewRow dr1 in gvSubCtg.Rows)
            {

                string _Subctgname = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _Subctgname = Convert.ToString(dr1.Cells["subcategoryname"].Value.ToString());

                    DataView dv11 = new DataView();
                    dv11 = dtmain1.DefaultView;
                    dv11.RowFilter = "subcategoryname= '" + _Subctgname.Trim().ToUpper() + "'";

                    dtmain.Merge(dv11.ToTable());

                }

            }
            if (dtmain.Rows.Count > 0) { dtmain1 = dtmain; }



            foreach (DataGridViewRow dr1 in gvWeight.Rows)
            {

                string _Weigth = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _Weigth = Convert.ToString(dr1.Cells["weight"].Value.ToString());

                    DataView dv11 = new DataView();
                    dv11 = dtmain1.DefaultView;
                    dv11.RowFilter = "weight= '" + _Weigth.Trim().ToUpper() + "'";

                    dtmain.Merge(dv11.ToTable());

                }

            }
            if (dtmain.Rows.Count > 0) { dtmain1 = dtmain; }

            gvshowroom.DataSource = dtmain1;
            Common.gridcolor2(gvshowroom);
            this.Cursor = Cursors.Default;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bind_Composition(); Bind_ProductName();
        }
    }
}
