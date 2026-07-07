using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class trimspurchaselist : Form
    {
        public Int32 _pid = 0;
        DataTable dtmain = new DataTable();
        public trimspurchaselist()
        {
            InitializeComponent();
        }

        private void trimspurchaselist_Load(object sender, EventArgs e)
        {
            ddlprintoption.SelectedText = "ITEM WISE";
            bind_trims();
        }
        private void bind_trims()
        {
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.trimsorderdetails
                          join x2 in context.trimssupplierdetails
                          on x.supplierid equals x2.supplierid
                          orderby x.lpono descending
                          where x.regid == Common.UserID
                          select new
                          {
                              x.date,
                              x.lpono,
                              x.portofdischarge,
                              x.priceoption,
                              x.shipmode,
                              x.stockstatus,
                              x.trimscuttofdate,
                              x2.suppliername,
                              x.itemimagepath,
                              x.status,

                          }).ToList();
            if (getall.Count() > 0)
            {
                gvtrims.DataSource = getall;

                gvtrims.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvtrims.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvtrims.AllowUserToOrderColumns = true;


                gvtrims.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvtrims.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvtrims.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvtrims.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvtrims.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvtrims.GridColor = Color.Black;
                this.gvtrims.BorderStyle = BorderStyle.FixedSingle;
                this.gvtrims.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvtrims.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvtrims.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }
        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            //VIEW ALL
            //sample.trimsorderdetailsview t = new trimsorderdetailsview();
            //t._pid = Convert.ToInt32(txttrimspurchaseno.Text);
            //t.Show();
        }

        private void bind_trimspending()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(txttrimspurchaseno.Text));
            gvtrims.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
                gvtrims.Columns["bomitemid"].Visible = false;
                dtmain = dt;

                gvtrims.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvtrims.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvtrims.AllowUserToOrderColumns = true;


                gvtrims.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvtrims.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvtrims.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvtrims.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvtrims.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvtrims.GridColor = Color.Black;
                this.gvtrims.BorderStyle = BorderStyle.FixedSingle;
                this.gvtrims.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvtrims.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvtrims.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            bind_trimspending();
        }

        private void txttrimspurchaseno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_trimspending();
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            //print 
            //          ITEM WISE TOTALQTY 
            //ITEM REF WISE TOTALQTY 
            //SIZE WISE TOTALQTY
            //COLOR WISE TOTALQTY
            //SHADE REFERENCE WISE TOTAL QTY 
            //SHADE REFERENCE AND COLOR WISE TOTAL QTY 
            //WASH CARE LABEL
            //SPLBARCODEWITHSTYLENAME
            //BARCODE WITH SIZE AND COLOR
            //FARAHONLYWASHCARELABEL
            //farahwashcarelabelwithoutbarcodewithshad.rpt (FARAHWASH CARE LABEL WITH SHAD WITH BARCODE)

            Int32 _lpono = 0;
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    Int32 i = 0;
                    //dtreport = dtmain;

                    Int32 _lpoitemid = 0;
                    
                    foreach (DataGridViewRow dr in gvtrims.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                            _lpono = Convert.ToInt32(dr.Cells["lpono"].Value.ToString());
                        }
                        
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one Purchase No ,to Print", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvtrims.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                        this.Text = "FABRIC ORDER LIST";
                        this.Enabled = true;

                    }
                    else
                    {
                        this.Text = "TRIMS PURCHASE ORDER LIST";
                        this.Enabled = true;
                        _lpono = Convert.ToInt32(txttrimspurchaseno.Text);
                        if (ddlprintoption.Text == "ITEM REF WISE TOTALQTY ")
                        {

                            dtmain = bal.IU_fabricdetails("ITEMREFEWISETOTALQTY_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("itemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                r.Show();
                            }
                        }
                        else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH SHAD WITH BARCODE")
                        {

                            dtmain = bal.IU_fabricdetails("FARAHWASHCARELABELWITHSHADANDWITHOUTBAROCDE", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("farahwashcarelabelwithoutbarcodewithshad", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        else if (ddlprintoption.Text == "SIZE WISE TOTALQTY")
                        {

                            dtmain = bal.IU_fabricdetails("sizewisewisetotalqty_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("sizewisetotalsummary", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        //FARAHWASH CARE LABEL
                        //FARAHWASH CARE LABEL WITH SHAD


                        else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH SHAD")
                        {

                            dtmain = bal.IU_fabricdetails("farahwashcarelabel_print1", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("SHADWTIHFARAHONLYWASHCARELABEL", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH BARCODE")
                        {

                            dtmain = bal.IU_fabricdetails("farahwashcarelabel_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("FARAHONLYWASHCARELABEL", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        else if (ddlprintoption.Text == "COLOR WISE TOTALQTY")
                        {

                            dtmain = bal.IU_fabricdetails("colorwisewisetotalqty_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("colorwisetotalsummary", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        else if (ddlprintoption.Text == "SPLWASHCARELABLE")
                        {

                            dtmain = bal.IU_fabricdetails("splashwashcarelabel_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("ICONICtrimswashcarelabe", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        else if (ddlprintoption.Text == "SPLBARCODEWITHSTYLENAME")
                        {

                            dtmain = bal.IU_fabricdetails("SPLBARCODEWITHSTYLENAME1", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("buyercodestylewiselandmarktotalqty1", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        //SPLBARCODEWITHSTYLENAME
                        //SHADE REFERENCE AND COLOR WISE TOTAL QTY

                        else if (ddlprintoption.Text == "SHADE REFERENCE AND COLOR WISE TOTAL QTY ")
                        {

                            dtmain = bal.IU_fabricdetails("shaderefwisetotalqty_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("Copy of shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        //barocdetotalqty1

                        else if (ddlprintoption.Text == "BARCODE WITH SIZE AND COLOR")
                        {

                            dtmain = bal.IU_fabricdetails("barcodewithsizeandcolor_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("barocdetotalqty1", "", dtreport, "P");
                                r.Show();

                            }
                        }

                            //WASH CARE LABEL

                        else if (ddlprintoption.Text == "WASH CARE LABEL")
                        {
                            //BARCODE WITH SIZE AND COLOR
                            dtmain = bal.IU_fabricdetails("washcarelabel_print", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("FARAHONLYWASHCARELABEL", "", dtreport, "P");
                                r.Show();

                            }
                        }
                        else if (ddlprintoption.Text == "SHADE REFERENCE SIZE WISE TOTAL QTY ")
                        {

                            dtmain = bal.IU_fabricdetails("shaderefsizewisetotalqty_print1", _lpono.ToString());
                            dtreport = dtmain;
                            if (dtreport.Rows.Count > 0)
                            {
                                rptViewer r = new rptViewer();
                                r.View_Report("shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                r.Show();

                            }
                        }

                        else
                        {
                            this.Text = "FABRIC ORDER LIST";
                            this.Enabled = true;

                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void ddlprintoption_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}
