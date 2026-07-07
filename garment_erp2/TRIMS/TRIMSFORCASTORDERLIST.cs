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
    public partial class TRIMSFORCASTORDERLIST : Form
    {
        public TRIMSFORCASTORDERLIST()
        {
            InitializeComponent();
        }

        private void TRIMSFORCASTORDERLIST_Load(object sender, EventArgs e)
        {
            BIND_FORCASTLIST();
        }

        private void BIND_FORCASTLIST()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //FORCAST BOOKING
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvforcastbooking.DataSource = dt;
            dt = bal.IU_fabricdetails1("trimsforcastlist");
            if (dt != null && dt.Rows.Count > 0)
            {
                gvforcastbooking.DataSource = dt;

                Common.gridcolor(gvforcastbooking);
            }

        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to view all details this record?", "View Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvforcastbooking.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to view details", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvforcastbooking.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {
                        foreach (DataGridViewRow dr in gvforcastbooking.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                //dr.Cells[1].Value.ToString();

                                TRIMS.forstcastbookingview T = new forstcastbookingview();
                                T.PurchaseID = Convert.ToInt32(dr.Cells["lpono"].Value.ToString());
                                T.suppliername = (dr.Cells["suppliername"].Value.ToString());
                                T.remark = (dr.Cells["remark"].Value.ToString());
                                T.Show();
                                this.Close();

                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void btnprintgoods_Click(object sender, EventArgs e)
        {
            //print for forcast booking...
            //get print priview
            //print TRIMS PURCHASE ORDER List
            try
            {
                int i = 0;
                foreach (DataGridViewRow dr in gvforcastbooking.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        i = i + 1;
                    }
                }
                if (i > 1)
                {
                    if (DialogResult.OK == MessageBox.Show("Select only one record to PRINT", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                        foreach (DataGridViewRow dr in gvforcastbooking.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                dr.Cells[0].Value = null;
                            }
                        }
                }
                else
                {
                    foreach (DataGridViewRow dr in gvforcastbooking.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            //dr.Cells[1].Value.ToString();

                            System.Data.DataTable dtreport = new System.Data.DataTable();
                            BAL_booking bal = new BAL_booking();
                            dtreport = bal.IU_fabricdetails3("trimsforcastlistbyid", Convert.ToInt32(dr.Cells["lpono"].Value.ToString()));
                            if (dtreport.Rows.Count > 0)
                            {
                                //SIZE AND COLOR WISE PRINT
                                //SHAD AND COLOR WISE PRINT
                                if (comboBox1.Text == "SHAD AND COLOR WISE PRINT")
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report("INTERLINING - Copy", "", dtreport, "P");
                                    r.Show();

                                }
                                else
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report("INTERLINING", "", dtreport, "P");
                                    r.Show();

                                }
                            }
                            else
                            {
                                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void gvforcastbooking_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == System.Windows.Forms.Keys.F6)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                //UPDATE 
                foreach (DataGridViewRow rw in gvforcastbooking.Rows)
                {
                    this.Text = "PLEASE WAIT... WHILE UPDATING.";
                    this.Enabled = false;
                    gvforcastbooking.Enabled = false;


                    Int32 _bomitemid = Convert.ToInt32(rw.Cells["lpono"].Value.ToString());
                    var updatelpo = (from x in context.trimsorderdetails
                                     where x.lpono == _bomitemid
                                     select x).ToList();
                    if (updatelpo.Count() > 0)
                    {


                        foreach (App_Code.trimsorderdetail c in updatelpo)
                        {


                            c.pireferenceno = (rw.Cells["PINO"].Value.ToString()).ToUpper();
                            context.SubmitChanges();

                        }
                    }
                    
                }

                gvforcastbooking.Enabled = true;
                this.Enabled = true;
                this.Text = "FORCAST PURCHASE TRIMS UPDATE";
                MessageBox.Show("UPDATE DATA SUCCESSFULLY");
                BIND_FORCASTLIST();
            }
        }

        private void gvforcastbooking_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvforcastbooking_ImeModeChanged(object sender, EventArgs e)
        {

        }
    }

}
