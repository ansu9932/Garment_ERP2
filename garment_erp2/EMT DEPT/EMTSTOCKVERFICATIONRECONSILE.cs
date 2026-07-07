using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class EMTSTOCKVERFICATIONRECONSILE : Form
    {
        public EMTSTOCKVERFICATIONRECONSILE()
        {
            InitializeComponent();
        }

        private void GVBALSTOCK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void EMTSTOCKVERFICATIONRECONSILE_Load(object sender, EventArgs e)
        {
            bind_BALSTOCKREPORT();

        }
        private void bind_BALSTOCKREPORT()
        {
            gvstockverfication.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            //dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT_RECONS");
            dt = balacc.GetStyleListReconcilation("GetStyleListReconcilation");
            if (dt.Rows.Count > 0)
            {
                gvstockverfication.DataSource = dt;
                Common.gridcolor2(gvstockverfication);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvstockverfication.Columns.Add(btn1);
                btn1.HeaderText = "VERIFICATION";
                btn1.Text = "RDY TO VERYFY";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void gvstockverfication_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnverification_Click(object sender, EventArgs e)
        {

        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvstockverfication.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvstockverfication.Rows.Count; i++)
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
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvstockverfication, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void gvstockverfication_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TXTTTLRATIOPACKQTY_EURO.Text = "0";
            TXTTTLRATIOPACKQTY_EMT.Text = "0";
            TXTTTLCRTN_EURO.Text = "0";
            TXTTTLCRTN_EMT.Text = "0";

            if (e.ColumnIndex == gvstockverfication.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                string _stylename = string.Empty;
                _stylename = (gvstockverfication["LINECODE", e.RowIndex].Value.ToString());

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT_RECONS");
                DataTable dtcheck = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT_RECONS");
                dtcheck = balacc.Getstyledetailslistbystylename("CheckReconsilationdoneorno", _stylename.Trim());
                if (dtcheck.Rows.Count == 0)
                {
                    dt = balacc.Getstyledetailslistbystylename("Getstyledetailslistbystylename", _stylename.Trim());
                    if (dt.Rows.Count > 0)
                    {
                        gvsizebreakdownlist.DataSource = dt;
                        Common.gridcolor2(gvsizebreakdownlist);
                    }


                    BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                    DataTable dtsum_ratio = new DataTable();
                    DataTable dtSummary1 = new DataTable();

                    dtsum_ratio = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("EMTSTOCKCHARTDETAILSsizewise_SUM_ratiopack_NEW", Convert.ToString(_stylename.Trim()));
                    dtSummary1 = balmaster.GetSummarybystylename("BalanceBoxbyStylename", _stylename.Trim());

                    if (dt.Rows.Count > 0)
                    {
                        TXTTTLRATIOPACKQTY_EURO.Text = dtsum_ratio.Rows[0]["totalpackqty"].ToString();
                        TXTTTLRATIOPACKQTY_EMT.Text = dtsum_ratio.Rows[0]["totalpackqty"].ToString();
                        TXTTTLCRTN_EURO.Text = dtSummary1.Rows[0]["BOX"].ToString();
                        TXTTTLCRTN_EMT.Text = dtSummary1.Rows[0]["BOX"].ToString();

                        if (TXTTTLRATIOPACKQTY_EURO.Text == "")
                        {
                            TXTTTLRATIOPACKQTY_EURO.Text = "0";
                        }

                        if (TXTTTLRATIOPACKQTY_EMT.Text == "")
                        {
                            TXTTTLRATIOPACKQTY_EMT.Text = "0";
                        }


                        if (TXTTTLCRTN_EURO.Text == "")
                        {
                            TXTTTLCRTN_EURO.Text = "0";
                        }

                        if (TXTTTLCRTN_EMT.Text == "")
                        {
                            TXTTTLCRTN_EMT.Text = "0";
                        }

                    }

                    Int32 euroqty = 0;
                    Int32 emtqty = 0;
                    foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
                    {
                        euroqty += Convert.ToInt32(dr.Cells["euroqty"].Value.ToString());
                        emtqty += Convert.ToInt32(dr.Cells["emtqty"].Value.ToString());
                    }
                    TXTPCS_EURO.Text = euroqty.ToString();
                    TXTPCS_EMT.Text = emtqty.ToString();

                    pnlsize.Visible = true;


                }
                else
                {
                    MessageBox.Show("selected linecode already reconcilation done...!");

                }
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
           

            App_Code.emtstockreconcilationlistGenerated Reco = new App_Code.emtstockreconcilationlistGenerated()
            {
                datetime = DateTime.Now,
                ttlemtcarton = Convert.ToDecimal(TXTTTLCRTN_EMT.Text.Trim()),
                ttleurocarton = Convert.ToDecimal(TXTTTLCRTN_EURO.Text.Trim()),
                ttlemtpackqty = Convert.ToDecimal(TXTTTLRATIOPACKQTY_EMT.Text.Trim()),
                ttleuropackqty = Convert.ToDecimal(TXTTTLRATIOPACKQTY_EURO.Text.Trim()),
                ttlemtqty = Convert.ToDecimal(TXTPCS_EMT.Text.Trim()),
                ttleuroqty = Convert.ToDecimal(TXTPCS_EURO.Text.Trim()),
                 
            };
            context.emtstockreconcilationlistGenerateds.InsertOnSubmit(Reco);
            context.SubmitChanges();
            if (Reco.RECONID > 0)
            {
                foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
                {
                    App_Code.emtstockreconcilationlist v = new garment_erp2.App_Code.emtstockreconcilationlist()
                    {
                        comment = dr.Cells["COMMENT"].Value.ToString().ToUpper(),
                        datetime = DateTime.Now,
                        euroqty = Convert.ToInt32(dr.Cells["euroqty"].Value.ToString()),
                        emtqty = Convert.ToInt32(dr.Cells["emtqty"].Value.ToString()),
                        stylename = dr.Cells["LINECODE"].Value.ToString().ToUpper(),
                        totalpackqty = 0,
                        isactive = true,
                        inseam = dr.Cells["inseam"].Value.ToString().ToUpper(),
                        size = dr.Cells["size"].Value.ToString().ToUpper(),
                        waist = dr.Cells["waist"].Value.ToString().ToUpper(),
                        emtdate = Convert.ToDateTime(dateTimePicker1.Text.Trim()),
                        username = Common.username,
                        RECONID = Reco.RECONID,
                         
                    };
                    context.emtstockreconcilationlists.InsertOnSubmit(v);
                    context.SubmitChanges();
                }
            }
            MessageBox.Show("DATA VERFIED SUCCESSFULLY");
            pnlsize.Visible = false;
        }

        private void gvsizebreakdownlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlsize.Visible = false;
        }

        private void gvsizebreakdownlist_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            Int32 euroqty = 0;
            Int32 emtqty = 0;
            foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
            {
                euroqty += Convert.ToInt32(dr.Cells["euroqty"].Value.ToString());
                emtqty += Convert.ToInt32(dr.Cells["emtqty"].Value.ToString());
            }
            TXTPCS_EURO.Text = euroqty.ToString();
            TXTPCS_EMT.Text = emtqty.ToString();
        }

        private void gvsizebreakdownlist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            Int32 euroqty = 0;
            Int32 emtqty = 0;
            foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
            {
                euroqty += Convert.ToInt32(dr.Cells["euroqty"].Value.ToString());
                emtqty += Convert.ToInt32(dr.Cells["emtqty"].Value.ToString());
            }
            TXTPCS_EURO.Text = euroqty.ToString();
            TXTPCS_EMT.Text = emtqty.ToString();
        }

        private void gvstockverfication_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
          
        }
    }
}
