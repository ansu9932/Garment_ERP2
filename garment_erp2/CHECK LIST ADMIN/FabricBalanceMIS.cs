using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CHECK_LIST_ADMIN
{
    public partial class FabricBalanceMIS : Form
    {
        DataTable dtmain = new DataTable();
        public FabricBalanceMIS()
        {
            InitializeComponent();
        }

        private void FabricBalanceMIS_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvlpomisreport.DataSource = dt;
            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
            dt = balacc.GetLPObaseBalanceStockbyduration("GetLPObaseBalanceStockbyduration", _FROM, _To);

            if (dt.Rows.Count > 0)
            {
                dtmain = dt;
                gvlpomisreport.DataSource = dt;
                Common.gridcolor2(gvlpomisreport);
                _txtlpono.Text = "";
                _txtages.Text = "";

            }
        }

        private void _txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.getlpobasebalancefabricbylpono("getlpobasebalancefabricbylpono", Convert.ToInt32(_txtlpono.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    dtmain = dt;
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void btnprint1_Click(object sender, EventArgs e)
        {
            if (dtmain.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_MIS_REPORT_fab("FABRICMISREPORT", "", dtmain, "L");
                r.Show();
            }
        }

        private void btnprint2_Click(object sender, EventArgs e)
        {
            if (dtmain.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_MIS_REPORT_fab("FABRICMISREPORT - Copy", "", dtmain, "L");
                r.Show();
            }
        }

        private void _txtages_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.getlpobasebalancefabricbyages("getlpobasebalancefabricbyages", Convert.ToInt32(_txtages.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    dtmain = dt;
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }

        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvlpomisreport.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvlpomisreport.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //EXPORT TO EXCEL....

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvlpomisreport, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void btnmainmenu_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new checklistmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }

        private void _txtages_TextChanged(object sender, EventArgs e)
        {

        }

        private void _txtfbqty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.getbalancefabricbyQTY("getbalancefabricbyQTY", Convert.ToDecimal(_txtfbqty.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    dtmain = dt;
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void _txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.getlpobasebalancefabricbyetfno("getlpobasebalancefabricbyetfno", Convert.ToString(_txtetfno.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    dtmain = dt;
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void gvlpomisreport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void _txtAgesTo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.getlpobasebalancefabricbyages("getlpobasebalancefabricbyages", Convert.ToInt32(_txtAgesTo.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    dtmain = dt;
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvlpomisreport.DataSource = dt;
            dt = balacc.getlpobasebalancefabricbyagesFromAndTo("GetFabricStockAgesFromAndTo", Convert.ToInt32(_txtages.Text.Trim()), Convert.ToInt32(_txtAgesTo.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                gvlpomisreport.DataSource = dt;
                Common.gridcolor2(gvlpomisreport);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvlpomisreport.DataSource = dt;
            dt = balacc.GetFabricStockFabricQtyfromandTo("GetFabricStockFabricQtyfromandTo", Convert.ToDecimal(_txtfbqty.Text.Trim()), Convert.ToDecimal(_txtfbQtyTo.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                gvlpomisreport.DataSource = dt;
                Common.gridcolor2(gvlpomisreport);

            }

        }

        private void _txtfbQtyTo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.getbalancefabricbyQTY("getbalancefabricbyQTY", Convert.ToDecimal(_txtfbQtyTo.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvlpomisreport.DataSource = dt;
            dt = balacc.GetFabricStockDetailsPercentagewiseFromAndTo("GetFabricStockDetailsPercentagewiseFromAndTo", Convert.ToDecimal(_txtPer.Text.Trim()), Convert.ToDecimal(_txtPerTo.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                gvlpomisreport.DataSource = dt;
                Common.gridcolor2(gvlpomisreport);

            }
        }

        private void _txtPer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.GetFabricStockDetailsPercentagewise("GetFabricStockDetailsPercentagewise", Convert.ToDecimal(_txtPer.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void _txtPerTo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvlpomisreport.DataSource = dt;
                dt = balacc.GetFabricStockDetailsPercentagewise("GetFabricStockDetailsPercentagewise", Convert.ToDecimal(_txtPerTo.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    gvlpomisreport.DataSource = dt;
                    Common.gridcolor2(gvlpomisreport);

                }
            }
        }

        private void gvlpomisreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void BindFabricProductname()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvProductName.DataSource = dt;
            dt = balacc.BindFabricProductname("BindFabricProductname");

            if (dt.Rows.Count > 0)
            {
                gvProductName.DataSource = dt;
                Common.gridcolor2(gvProductName);
            }

        }

        public void BindWeightList()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvWeight.DataSource = dt;
            dt = balacc.BindFabricProductname("Bind_Weight");

            if (dt.Rows.Count > 0)
            {
                gvWeight.DataSource = dt;
                Common.gridcolor2(gvWeight);
            }

        }


        public void BindCategoryList()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvCtg.DataSource = dt;
            dt = balacc.BindFabricProductname("BindFabricStockCategory");

            if (dt.Rows.Count > 0)
            {
                gvCtg.DataSource = dt;
                Common.gridcolor2(gvCtg);
            }
        }


        public void BindSubcategoryList()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvSubCtg.DataSource = dt;
            dt = balacc.BindFabricProductname("GetFabricStockSubcategoryList");

            if (dt.Rows.Count > 0)
            {
                gvSubCtg.DataSource = dt;
                Common.gridcolor2(gvSubCtg);
            }
        }


        public void BindComposition()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvComposition.DataSource = dt;
            dt = balacc.BindFabricProductname("BindFabricComposition");

            if (dt.Rows.Count > 0)
            {
                gvComposition.DataSource = dt;
                Common.gridcolor2(gvComposition);
            }
        }


        public DataTable GetFabricStockCompositionbycmp(string _Composition)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetFabricStockProductnamewisebyfebproudctname("GetFabricStockCompositionbycmp", _Composition);

            return dt;

        }

        public DataTable GetFabricStockProductnamewisebyfebproudctname(string _productname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetFabricStockProductnamewisebyfebproudctname("GetFabricStockProductnamewisebyfebproudctname", _productname);

            return dt;

        }
        public DataTable GetFabricStockCategorywise(string _Categoryname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetFabricStockProductnamewisebyfebproudctname("GetFabricStockCategorywise", _Categoryname);

            return dt;

        }

        public DataTable GetFabricStockWeight(string _weightname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetFabricStockProductnamewisebyfebproudctname("GetFabricStockWeight", _weightname);

            return dt;

        }

        public DataTable GetFabricStockSubCategorywise(string _Subcategoryname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetFabricStockProductnamewisebyfebproudctname("GetFabricStockSubCategorywise", _Subcategoryname);

            return dt;

        }
        private void btnOkSearch_Click(object sender, EventArgs e)
        {
            if (pnlSearch.Visible == true)
            {
                pnlSearch.Visible = false;
            }
            else if (pnlSearch.Visible == false)
            {
                pnlSearch.Visible = true; BindFabricProductname(); BindComposition(); BindCategoryList(); BindSubcategoryList();
                BindWeightList();
            }
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            List<string> lsproductname = new List<string>();
            List<string> lsComposition = new List<string>();
            dtmain = new DataTable();

            foreach (DataGridViewRow dr1 in gvProductName.Rows)
            {
                string _prdn = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _prdn = dr1.Cells["fabricproductname"].Value.ToString();
                    DataTable dt1 = new DataTable();
                    dt1 = GetFabricStockProductnamewisebyfebproudctname(_prdn);

                    dtmain.Merge(dt1);

                }
            }
            foreach (DataGridViewRow dr1 in gvComposition.Rows)
            {
                string _cmp = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _cmp = dr1.Cells["composition"].Value.ToString();
                    DataTable dt1 = new DataTable();
                    dt1 = GetFabricStockCompositionbycmp(_cmp);

                    dtmain.Merge(dt1);

                }
            }

            foreach (DataGridViewRow dr1 in gvCtg.Rows)
            {
                string _ctgname = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _ctgname = dr1.Cells["categoryname"].Value.ToString();
                    DataTable dt1 = new DataTable();
                    dt1 = GetFabricStockCategorywise(_ctgname);

                    dtmain.Merge(dt1);

                }
            }


            foreach (DataGridViewRow dr1 in gvSubCtg.Rows)
            {
                string _subctgname = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _subctgname = dr1.Cells["subcategoryname"].Value.ToString();
                    DataTable dt1 = new DataTable();
                    dt1 = GetFabricStockCategorywise(_subctgname);

                    dtmain.Merge(dt1);

                }
            }



            foreach (DataGridViewRow dr1 in gvWeight.Rows)
            {
                string _weight = string.Empty;
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _weight = dr1.Cells["weight"].Value.ToString();
                    DataTable dt1 = new DataTable();
                    dt1 = GetFabricStockWeight(_weight);

                    dtmain.Merge(dt1);

                }
            }


            gvlpomisreport.DataSource = dtmain;
            Common.gridcolor2(gvlpomisreport);

            pnlSearch.Visible = false;
        }

        private void gvComposition_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvComposition.IsCurrentCellDirty)
            {
                gvComposition.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvProductName_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvProductName.IsCurrentCellDirty)
            {
                gvProductName.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void gvCtg_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvCtg.IsCurrentCellDirty)
            {
                gvCtg.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvSubCtg_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvSubCtg.IsCurrentCellDirty)
            {
                gvSubCtg.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void gvWeight_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvWeight.IsCurrentCellDirty)
            {
                gvWeight.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void _txtLpoBookedNotReserve_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (chkAtthetimeofReservation.Checked == true)
                {

                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    gvlpomisreport.DataSource = dt;
                    dt = balacc.getlpobasebalancefabricbyages("LastMinuteReserveAgeswise", Convert.ToInt32(_txtLpoBookedNotReserve.Text.Trim()));

                    if (dt.Rows.Count > 0)
                    {
                        dtmain = dt;
                        gvlpomisreport.DataSource = dt;
                        Common.gridcolor2(gvlpomisreport);

                        gvlpomisreport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        gvlpomisreport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    }

                }
                else
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    gvlpomisreport.DataSource = dt;
                    dt = balacc.getlpobasebalancefabricbyages("GetFabricOrderListNotReservefromLpoList", Convert.ToInt32(_txtLpoBookedNotReserve.Text.Trim()));

                    if (dt.Rows.Count > 0)
                    {
                        dtmain = dt;
                        gvlpomisreport.DataSource = dt;
                        Common.gridcolor2(gvlpomisreport);

                        gvlpomisreport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        gvlpomisreport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    }
                }
            }
        }
    }
}
