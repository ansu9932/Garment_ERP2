using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.CHECK_LIST_ADMIN
{
    public partial class enquiryreportlist : Form
    {
        public enquiryreportlist()
        {
            InitializeComponent();
        }

        private void enquiryreportlist_Load(object sender, EventArgs e)
        {
            bind_merchname();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_merchname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getmerchlistbyenquiryid");
            if (dt.Rows.Count > 0)
            {
                ddlmerchname.DataSource = dt;
                ddlmerchname.DisplayMember = "USERNAME";
                ddlmerchname.ValueMember = "USERNAME";


            }

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            GVBUYENQUIRYLIST.DataSource = dt;
            if (checkenquirytype.Checked == true)
            {
                dt = bal.open_buyen_SEARCHbyusername("open_buyen_SEARCHbyenquirytype", cmbenquirymaster.Text.Trim());

            }
            if (chkmerch.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "USERNAME= '" + ddlmerchname.Text.Trim() + "'";
                    dt = dv11.ToTable();
                }
                else
                {
                    dt = bal.open_buyen_SEARCHbyusername("open_buyen_SEARCHbyusername", ddlmerchname.Text.Trim());
                }
            }
            if (dt.Rows.Count > 0)
            {
                GVBUYENQUIRYLIST.DataSource = dt;
                Common.gridcolor2(GVBUYENQUIRYLIST);
            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVBUYENQUIRYLIST.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVBUYENQUIRYLIST.Rows.Count - 1; i++)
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

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(GVBUYENQUIRYLIST, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void GVBUYENQUIRYLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
