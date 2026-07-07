using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class mydashboard : Form
    {
        DataTable MERGE = new DataTable();
        public mydashboard()
        {
            InitializeComponent();
        }

        private void gvApplicantList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void mydashboard_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            FactorywiseEmployeeStatus(); GetAccomodationSummaryList();
        }

        private void FactorywiseEmployeeStatus()
        {
            gvfcylist.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvfcylist.DataSource = dt;
            dt = bal.GetFactorywiseTTLEmp("GetFactorywiseTTLEmp");
            if (dt.Rows.Count > 0)
            {
                gvfcylist.DataSource = dt;
                Common.gridcolor2(gvfcylist);
                gvfcylist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvfcylist.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
        }
        private void GetAccomodationSummaryList()
        {
            gvAccomodationList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvAccomodationList.DataSource = dt;
            dt = bal.GetFactorywiseTTLEmp("GetAccomodationSummaryList");
            if (dt.Rows.Count > 0)
            {
                gvAccomodationList.DataSource = dt;
                gvAccomodationList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                Common.gridcolor2(gvAccomodationList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvAccomodationList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void gvfcylist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvAccomodationList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvfcylist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvfcylist.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                label4.Text = "FACTORY WISE EMPLOYEE LIST";

                string _STATUS = string.Empty;
                _STATUS = gvfcylist["status", e.RowIndex].Value.ToString();
                string _factoryname = string.Empty;
                _factoryname = gvfcylist["FACTORY NAME", e.RowIndex].Value.ToString();

                lblfcyname.Text = _factoryname.ToUpper();
                lblstatus.Text = _STATUS.ToUpper();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvemplist.DataSource = dt;
                dt = bal.GetReportbyFcyandstatus("GetReportbyFcyandstatus", _factoryname, _STATUS);
                if (dt.Rows.Count > 0)
                {


                    label4.Text = _factoryname + " FACTORY WISE EMPLOYEE LIST BASE ON STATUS " + _STATUS;
                    gvemplist.DataSource = dt; Common.gridcolor2(gvemplist);
                    MERGE = dt;
                    BIND_SUMMARY();
                }
            }
        }

        private void gvemplist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvsummaryemployeefcy_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtdept_CheckedChanged(object sender, EventArgs e)
        {
            BIND_SUMMARY();
        }

        private void BIND_SUMMARY()
        {
            gvsummaryemployeefcy.Columns.Clear();
            if (rbtcountrywise.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus("GetreportCountryWise", lblfcyname.Text.ToUpper(), lblstatus.Text.ToUpper());
                gvsummaryemployeefcy.DataSource = dtsummary; Common.gridcolor2(gvsummaryemployeefcy);




            }
            if (rbtdept.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus("GetDepartmentreport", lblfcyname.Text.ToUpper(), lblstatus.Text.ToUpper());
                gvsummaryemployeefcy.DataSource = dtsummary; Common.gridcolor2(gvsummaryemployeefcy);

            }
            if (rbtdesig.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus("GETDESIWISEREPORT", lblfcyname.Text.ToUpper(), lblstatus.Text.ToUpper());
                gvsummaryemployeefcy.DataSource = dtsummary; Common.gridcolor2(gvsummaryemployeefcy);

            }
            if (rbtgender.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus("GETGENDERREPORT", lblfcyname.Text.ToUpper(), lblstatus.Text.ToUpper());
                gvsummaryemployeefcy.DataSource = dtsummary; Common.gridcolor2(gvsummaryemployeefcy);

            }
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvsummaryemployeefcy.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            BIND_SUMMARY();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            BIND_SUMMARY();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            BIND_SUMMARY();
        }

        private void gvsummaryemployeefcy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            gvemplist.Columns.Clear();
            if (e.ColumnIndex == gvsummaryemployeefcy.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                label4.Text = "FACTORY WISE EMPLOYEE LIST";

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvemplist.DataSource = dt;
                if (rbtdesig.Checked == true)
                {
                    dt = bal.GetReportbyFcyandstatus1("GETEMPLOYEEDETAILSBYdes", lblfcyname.Text, gvsummaryemployeefcy["DESIGNATION NAME", e.RowIndex].Value.ToString(), lblstatus.Text);
                    if (dt.Rows.Count > 0)
                    {
                        label4.Text = lblfcyname.Text + " FACTORY WISE SUMMARY EMPLOYEE LIST BASE ON  " + gvsummaryemployeefcy["DESIGNATION NAME", e.RowIndex].Value.ToString();
                        gvemplist.DataSource = dt; Common.gridcolor2(gvemplist);

                        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                        gvemplist.Columns.Add(btn);
                        btn.HeaderText = "Details";
                        btn.Text = "Details";
                        btn.Name = "btnDetails";
                        btn.Width = 90;
                        btn.UseColumnTextForButtonValue = true;

                    }
                }
                if (rbtdept.Checked == true)
                {
                    dt = bal.GetReportbyFcyandstatus1("GETEMPLOYEEDETAILSBYDEPT", lblfcyname.Text, gvsummaryemployeefcy["DEPART MENT", e.RowIndex].Value.ToString(), lblstatus.Text);
                    if (dt.Rows.Count > 0)
                    {
                        label4.Text = lblfcyname.Text + " FACTORY WISE SUMMARY EMPLOYEE LIST BASE ON  " + gvsummaryemployeefcy["DEPART MENT", e.RowIndex].Value.ToString();
                        gvemplist.DataSource = dt; Common.gridcolor2(gvemplist);

                        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                        gvemplist.Columns.Add(btn);
                        btn.HeaderText = "Details";
                        btn.Text = "Details";
                        btn.Name = "btnDetails";
                        btn.Width = 90;
                        btn.UseColumnTextForButtonValue = true;
                    }
                }
                if (rbtcountrywise.Checked == true)
                {
                    dt = bal.GetReportbyFcyandstatus1("GETEMPLOYEEDETAILSBYCountry", lblfcyname.Text, gvsummaryemployeefcy["COUNTRY", e.RowIndex].Value.ToString(), lblstatus.Text);
                    if (dt.Rows.Count > 0)
                    {
                        label4.Text = lblfcyname.Text + " FACTORY WISE SUMMARY EMPLOYEE LIST BASE ON  " + gvsummaryemployeefcy["COUNTRY", e.RowIndex].Value.ToString();
                        gvemplist.DataSource = dt; Common.gridcolor2(gvemplist);

                        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                        gvemplist.Columns.Add(btn);
                        btn.HeaderText = "Details";
                        btn.Text = "Details";
                        btn.Name = "btnDetails";
                        btn.Width = 90;
                        btn.UseColumnTextForButtonValue = true;
                    }
                }
                if (rbtgender.Checked == true)
                {
                    dt = bal.GetReportbyFcyandstatus1("GETEMPLOYEEDETAILSBYgender", lblfcyname.Text, gvsummaryemployeefcy["GENDER", e.RowIndex].Value.ToString(), lblstatus.Text);
                    if (dt.Rows.Count > 0)
                    {
                        label4.Text = lblfcyname.Text + " FACTORY WISE SUMMARY EMPLOYEE LIST BASE ON  " + gvsummaryemployeefcy["GENDER", e.RowIndex].Value.ToString();
                        gvemplist.DataSource = dt; Common.gridcolor2(gvemplist);

                        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                        gvemplist.Columns.Add(btn);
                        btn.HeaderText = "Details";
                        btn.Text = "Details";
                        btn.Name = "btnDetails";
                        btn.Width = 90;
                        btn.UseColumnTextForButtonValue = true;
                    }
                }
                MERGE = dt;
            }

        }

        private void gvemplist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex = gvemplist.Columns["btnDetails"].Index >= 0)
            //{
            //    HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
            //    A._empid = Convert.ToInt32(gvemplist["EMPID", e.RowIndex].Value.ToString());
            //    A.Show();
            //}

        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            //gvemplist.Columns.Clear();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(MERGE);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
            }

        }

        private void gvsummaryemployeefcy_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvAccomodationList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvAccomodationList.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvAccomodationTowerBase.DataSource = dt;
                dt = bal.GetTowerBasedList("GetTowerBasedList", gvAccomodationList["Main Location", e.RowIndex].Value.ToString());
                if (dt.Rows.Count > 0)
                {
                    gvAccomodationTowerBase.Columns.Clear();
                    pnlAccomodationView.Visible = false;
                    pnlAccomodationwiseTowerBase.Visible = true;
                    LblAccomodationwiseTowerBase.Text = "Block/Tower  Base Room List #";
                    gvAccomodationTowerBase.DataSource = null;
                    gvAccomodationTowerBase.DataSource = dt;
                    Common.gridcolor2(gvAccomodationTowerBase);
                    gvAccomodationTowerBase.Columns["rid"].Visible = false;
                    gvAccomodationTowerBase.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvAccomodationTowerBase.Columns.Add(btn);
                    btn.HeaderText = "Details";
                    btn.Text = "Details";
                    btn.Name = "btnDetails";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;
                }
            }
        }

        private void btnBackMain_Click(object sender, EventArgs e)
        {
            pnlAccomodationView.Visible = true;
            pnlAccomodationwiseTowerBase.Visible = false;

        }

        private void gvAccomodationTowerBase_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvAccomodationTowerBase.Columns["btnDetails"].Index && e.RowIndex >= 0)
            {

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpAccomodation.DataSource = null;

                dt = bal.GetEmployeeAccomodationListbyRid("GetEmployeeAccomodationListbyRid", Convert.ToInt32(gvAccomodationTowerBase["rid", e.RowIndex].Value.ToString()));
                if (dt.Rows.Count > 0)
                {
                    pnlEmployeeView.Visible = true;
                    gvEmpAccomodation.DataSource = dt;
                    Common.gridcolor2(gvEmpAccomodation);
                    gvEmpAccomodation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlEmployeeView.Visible = false;    
        }

        private void gvEmpAccomodation_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvAccomodationTowerBase_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
