using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class fabriclayqty : Form
    {
        public string _mode = string.Empty;
        public Int32 _markerid = 0;
        public Int32 _layerno = 0;
        public Int32 _companyrollno = 0;
        public string _pono = string.Empty;
        public string _color = string.Empty;
        public string _totallayqty = string.Empty;
        public string _isreduce = string.Empty;

        public fabriclayqty()
        {
            InitializeComponent();
        }
        public void getsizelistbymarkeridandponoandcolor()
        {
            DataTable dtsizelist = new DataTable();
            BAL_booking bal = new BAL_booking();
            dtsizelist = bal.Getsizelistbymarkeridandponoandcolor("getsizelistbymarkeridandponoandcolor", _pono, _color, _markerid, Convert.ToInt32(_layerno));
            TXTSIZELIST.Text = "";
            string _sizelist = string.Empty;
            for (int j = 0; j < dtsizelist.Rows.Count; j++)
            {
                if (j == 0) { _sizelist = dtsizelist.Rows[j]["size1"].ToString(); }
                else
                {
                    _sizelist = _sizelist + " - " + dtsizelist.Rows[j]["size1"].ToString();
                }
            }
            TXTSIZELIST.Text = _sizelist.Trim();
            TXTMARKERLENGTH.Enabled = false;
            TXTMARKERLENGTH.Text = dtsizelist.Rows[0]["markerlength"].ToString();
            if (Convert.ToDecimal(TXTMARKERLENGTH.Text) <= decimal.Zero)
            {
                MessageBox.Show("PLEASE UPDATE MARKER LENGTH SELECTED MARKER ", " UPDATE MARKER LENGTH", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY f = new garment_erp2.CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY();
                f._layerno = Convert.ToInt32(TXTLAYNO.Text.Trim());
                f._PONO = (txtpono.Text);
                f._markerid = Convert.ToInt32(txtmarkerid.Text);
                this.Close();
                f.Show();
            }
        }
        private void fabriclayqty_Load(object sender, EventArgs e)
        {
            LBLCUTID.Text = "0";
            TXTCOMPANYROLL.Focus();
            txtmarkerid.Text = (_markerid.ToString());
            TXTLAYNO.Text = _layerno.ToString();
            txtpono.Text = _pono.Trim().ToString();
            TXTCOLOR.Text = _color.Trim().ToString();
            TXTTOTALLAYQTY.Text = _totallayqty.ToString();
            TXTLAYNO.Text = _layerno.ToString();


            bind_gridview();

            control_tabindex();
            TXTCOMPANYROLL.Focus();

        }


        public void control_tabindex()
        {
            TXTCOMPANYROLL.TabIndex = 0;
            TXTLAYQTY.TabIndex = 1;
            btnviewdetails.TabIndex = 2;
        }
        private bool Validation_LAYQTY()
        {
            bool flag = false;
            Int32 _x = 0;
            _x = Convert.ToInt32(TXTLAYQTY.Text) + Convert.ToInt32(txttotalbalqty.Text);

            try
            {
                if ((Convert.ToInt32(_x)) > (Convert.ToInt32(TXTTOTALLAYQTY.Text)))
                {

                    MessageBox.Show("NOT ALLOWED TO ADD QTY, PLZ CHECK TOTAL LAYER QTY!"); TXTLAYQTY.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            int _x = 0;
            Int32 _updatelayerid1 = 0;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT ADD QTY ?,?", "LAY PAPER REPORT", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (checkBox1.Checked == true) { TXTCOMPANYROLL.Text = "Menual"; }
                if (TXTCOMPANYROLL.Text != "")
                {
                    if (Validation_LAYQTY().Equals(true))
                    {
                        App_Code.cuttingfabricqtylist c = new garment_erp2.App_Code.cuttingfabricqtylist()
                        {
                            color = TXTCOLOR.Text.Trim(),
                            datetime = DateTime.Now,
                            layno = Convert.ToInt32(TXTLAYNO.Text),
                            pono = txtpono.Text.Trim(),
                            qty = Convert.ToInt32(TXTLAYQTY.Text),
                            username = Common.Username1,
                            companyrollno = (TXTCOMPANYROLL.Text),
                            markerid = Convert.ToInt32(txtmarkerid.Text),
                            isroll = true,
                            updateonlayerid = 0,
                            rollqty = Convert.ToDecimal(lblrollqty.Text.Trim()),

                        };
                        context.cuttingfabricqtylists.InsertOnSubmit(c);
                        context.SubmitChanges();
                        if (checkBox1.Checked == false)
                        {
                            if (Convert.ToInt32(LBLCUTID.Text) == 0)
                            {

                                if (DialogResult.Yes == MessageBox.Show(txtrollbalanceqty.Text + " BALANCE QTY - STATUS IF YES THEN TO BE USE ELSE  REJECT ?,?", "BALANCE QTY ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                                {

                                    App_Code.cutbalanceqtylist b = new garment_erp2.App_Code.cutbalanceqtylist()
                                    {
                                        balanceqty = decimal.Round(Convert.ToDecimal(txtrollbalanceqty.Text), 2),
                                        layerid = c.layerid,
                                        companyroll = (TXTCOMPANYROLL.Text),
                                        status = "TO BE USE",
                                    };
                                    context.cutbalanceqtylists.InsertOnSubmit(b);
                                    context.SubmitChanges();

                                }
                                else
                                {
                                    App_Code.cutbalanceqtylist b = new garment_erp2.App_Code.cutbalanceqtylist()
                                    {
                                        balanceqty = decimal.Round(Convert.ToDecimal(txtrollbalanceqty.Text), 2),
                                        companyroll = (TXTCOMPANYROLL.Text),
                                        layerid = c.layerid,
                                        status = "REJECT",
                                    };
                                    context.cutbalanceqtylists.InsertOnSubmit(b);
                                    context.SubmitChanges();
                                }
                            }
                            else
                            {

                                var UPDATECUTQTY = (from x in context.cutbalanceqtylists
                                                    where x.cutbalanceqty == Convert.ToInt32(LBLCUTID.Text)
                                                    select x).ToList();
                                if (UPDATECUTQTY.Count() > 0)
                                {
                                    _updatelayerid1 = Convert.ToInt32(UPDATECUTQTY[0].layerid);
                                    foreach (App_Code.cutbalanceqtylist cm in UPDATECUTQTY)
                                    {
                                        cm.status = "UPDATED";
                                        cm.balanceqty = Convert.ToDecimal(txtrollbalanceqty.Text);

                                        context.SubmitChanges();
                                    }
                                }
                                updatereadytocutqty(Convert.ToInt32(txtmarkerid.Text));

                            }




                        }
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE ENTERE COMPANY ROLL NO ");
                    TXTCOMPANYROLL.Focus();
                }
            }
            bind_gridview(); bind_cutbalanceqty();
            TXTLAYQTY.Text = ""; TXTLAYQTY.Focus();
            TXTCOMPANYROLL.Text = ""; chkcutbalqty.Checked = false;
            txtrollbalanceqty.Text = "0";
            TXTCOMPANYROLL.Focus();

        }

        private void updatereadytocutqty(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.UPDATEPO_SHIPPED("update_readytocutqty", p);


        }

        private void bind_gridview()
        {
            DataTable dt = new DataTable();
            dt = null;
            txttotalbalqty.Text = "0";
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt1 = null; dt2 = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_cuttingdept_pocontrolchart11_new("getlaypaperqtylist", Convert.ToInt32(TXTLAYNO.Text), txtpono.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(_markerid));
            dt1 = bal.IU_cuttingdept_pocontrolchart11_new("getlaypaperqtylist_totalqty", Convert.ToInt32(TXTLAYNO.Text), txtpono.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(_markerid));
            dt2 = bal.IU_cuttingdept_pocontrolchart11_new("getlaypaperqtylist_totalqty_SUM", Convert.ToInt32(TXTLAYNO.Text), txtpono.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(_markerid));
            getsizelistbymarkeridandponoandcolor();
            if (dt.Rows.Count > 0)
            {
                gvlaypaperqty.DataSource = dt;
                //gvlaypaperqty.AutoResizeColumnHeadersHeight
                gvlaypaperqty.Columns["layerid"].Visible = false;

                if (dt1.Rows.Count > 0)
                {
                    txttotalbalqty.Text = dt1.Rows[0][0].ToString();
                }
                else { txttotalbalqty.Text = "0"; }

                foreach (DataGridViewRow row in gvlaypaperqty.Rows)
                {
                    row.Height = 50;
                }
                DataRow dr = dt.NewRow();
                dr[5] = "TOTAL";
                dr[6] = dt2.Rows[0][0].ToString();
                dt.Rows.Add(dr);
                gvlaypaperqty.DataSource = dt;
                Common.gridcolor1(gvlaypaperqty);

            }
            control_tabindex();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY f = new garment_erp2.CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY();
            f._layerno = Convert.ToInt32(TXTLAYNO.Text.Trim());
            f._PONO = (txtpono.Text);
            f._markerid = Convert.ToInt32(txtmarkerid.Text);
            this.Close();
            f.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabricreadytocut f = new garment_erp2.CUTTING_SECTION.fabricreadytocut();
            this.Close();
            f.Show();
        }

        private void gvlaypaperqty_Paint(object sender, DataGridViewCellPaintingEventArgs e)
        {
        }

        private void gvlaypaperqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void EXPORT_EXCELL_FABRICCUTTINGLAYPAPERREPORT()
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                // ToCsV(gvpodetails, sfd.FileName);
            }
            MessageBox.Show("Data Exported");
        }
        private void ToCsV(DataGridView data, string file)
        {
            //string stOutput = "";
            //string sHeaders = "";

            //for (int j = 0; j < data.Columns.Count; j++)
            //    sHeaders = sHeaders.ToString() + Convert.ToString(gvpodetails.Columns[j].HeaderText) + "\t";
            //stOutput += sHeaders + "\r\n";

            //for (int i = 0; i < gvpodetails.Rows.Count - 1; i++)
            //{
            //    string stLine = "";
            //    for (int j = 0; j < data.Rows[i].Cells.Count; j++)
            //        stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
            //    stOutput += stLine + "\r\n";
            //}
            //Encoding utf16 = Encoding.GetEncoding(1254);
            //byte[] output = utf16.GetBytes(stOutput);
            //FileStream fs = new FileStream(file, FileMode.Create);
            //BinaryWriter bw = new BinaryWriter(fs);
            //bw.Write(output, 0, output.Length);
            //bw.Flush();
            //bw.Close();
            //fs.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ////CUTTINGLAYERREPORT C = new CUTTINGLAYERREPORT();
            ////C._markerid = Convert.ToInt32(txtmarkerid.Text);
            ////C._pono = (txtpono.Text);
            ////C._color = (TXTCOLOR.Text);
            ////C._layno = Convert.ToInt32(TXTLAYNO.Text);

            ////C.Show();

            //LAYER WISE CUTTING PRINT OUT

            Int32 _lpono = 0;

            if (txtstartingbundleno.Text != "")
            {
                if (txtstartingbundleno.Text.Trim() != "0")
                {
                    if (DialogResult.Yes == MessageBox.Show(" Lay No " + TXTLAYNO.Text + " ,  DO You want to Print ?", "Cutting Lay Paper Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {
                        this.Text = this.Text + "     [Searching Please Wait...]    ";
                        this.Enabled = false;
                        System.Data.DataTable dsmainprint = new System.Data.DataTable();
                        dsmainprint = null;
                        BAL_booking bal = new BAL_booking();
                        dsmainprint = bal.SUMMARYREPORT1_Cuttinglayno1("GETCUTTINGLAYPAPERCUTTINGREPORT", Convert.ToInt32(txtmarkerid.Text), Convert.ToInt32(TXTLAYNO.Text), Convert.ToInt32(txtstartingbundleno.Text));

                        if (dsmainprint.Rows.Count > 0)
                        {
                            this.Text = "FABRIC FINAL  CUTTING LAY PAPER REPORT ";
                            this.Enabled = true;

                            rptViewer r = new rptViewer();
                            r.View_Report("cuttinglaypapaperreport", "", dsmainprint, "P");
                            //r.View_Report("Copy of cuttinglaypapaperreport", "", dsmainprint, "P");

                            r.Show();
                        }
                        this.Text = "FABRIC FINAL  CUTTING LAY PAPER REPORT ";
                        this.Enabled = true;


                    }
                }

                else
                {
                    MessageBox.Show("Zero Value Not Allowed, Please Enter Starting Bundle NO FROM ONE ONWARD", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtstartingbundleno.Focus();
                }
            }
            else
            {
                MessageBox.Show("PLEASE ENTER STARTING BUNDLE NO ", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtstartingbundleno.Focus();
            }

            //this.Enabled = false;
            //BAL_booking bal = new BAL_booking();
            //System.Data.DataTable dt = new System.Data.DataTable();
            //BAL_Add_Febric BALFB = new BAL_Add_Febric();
            //dt = BALFB.CREATEBUNDELNOPRINT("CREATEBUNDELNOPRINT", Convert.ToInt32(txtmarkerid.Text), Convert.ToInt32(TXTLAYNO.Text));

            ////dt = bal.getbookinglistbyid_powise__bomlist("bomprint_final", (txtsearchbooking.Text));
            //if (dt.Rows.Count > 0)
            //{
            //    this.Enabled = true;
            //    BAL_booking bal1 = new BAL_booking();
            //    DataTable dt11 = new DataTable();
            //    DataSet dt1 = new DataSet();
            //    //GETPACKINGLISTbyhitid
            //    dt1 = BALFB.CREATEBUNDELNOPRINT1("LAYERWISESUMMARYPRINT", Convert.ToInt32(txtmarkerid.Text), Convert.ToInt32(TXTLAYNO.Text));
            //    //dt1 = (DataSet)dt11;
            //    //dt1.Tables.Add(dt11);
            //    rptViewer r = new rptViewer();
            //    r.View_Report_PONO11("cuttingbundlereport", "", dt, "L", dt1);

            //    //rptViewer r1 = new rptViewer();

            //    //r1.View_Report_PONO1("BOMPRINT", "", dt, "L", dt1);

            //    //obj.OpenSubreport("SubReportMurchantAct.rpt").SetDataSource(DTSubreport);

            //    r.Show();
            //}
        }
        public Int32 getpoid(Int32 _mid, string _pono, string _color)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _poid = 0;
            dt = bal.getpoidandhitidbyponoandcolor("getpoidandhitidbyponoandcolor", Convert.ToInt32(txtmarkerid.Text.Trim()), _pono.Trim().ToUpper(), _color.Trim().ToUpper());
            _poid = Convert.ToInt32(dt.Rows[0]["poid"].ToString());
            return _poid;
        }
        private void CLOSED_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
            //if (_isreduce.ToString() == "Y")
            //{
            //var get = (from x in CONTEXT.cuttinglayerqtydetails
            //           where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text) && x.layno == Convert.ToInt32(TXTLAYNO.Text)
            //           && x.isreduce == true
            //           //&& x.sizefromreduceqty == Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim())
            //           select x).ToList();

            //if (get.Count() > 0)
            //{
            //    for (int i = 0; i < get.Count(); i++)
            //    {
            //        Int32 _ration = 0;
            //        Int32 _toalqty = 0;

            //        var getsizeqty = (from x in CONTEXT.partywisecuttingdetails
            //                          where x.size == get[i].reducesizefrom && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
            //                          select x).ToList();
            //        if (getsizeqty.Count() > 0)
            //        {
            //            foreach (App_Code.partywisecuttingdetail cm in getsizeqty)
            //            {
            //                cm.totalfinalqty = cm.totalfinalqty - Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim());
            //                cm.finaltcuttingdate = DateTime.Now;
            //                cm.totalbalfinalqty = cm.totalbalfinalqty - Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim());
            //                CONTEXT.SubmitChanges();
            //            }



            //        }
            //        var getsizeqty1 = (from x in CONTEXT.partywisecuttingdetails
            //                           where x.size == get[i].reducesizeto && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
            //                           select x).ToList();
            //        if (getsizeqty1.Count() > 0)
            //        {
            //            foreach (App_Code.partywisecuttingdetail cm in getsizeqty1)
            //            {
            //                cm.totalfinalqty = cm.totalfinalqty + Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim());
            //                cm.finaltcuttingdate = DateTime.Now;
            //                cm.totalbalfinalqty = cm.totalbalfinalqty + Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim());
            //                CONTEXT.SubmitChanges();
            //            }



            //        }
            //    }
            //    foreach (App_Code.cuttinglayerqtydetail cm1 in get)
            //    {
            //        cm1.islayerupdated = true;
            //        cm1.cuttingfinalupdate = DateTime.Now;
            //        CONTEXT.SubmitChanges();
            //    }
            //    MessageBox.Show("SELECTED LAYNO QTY UPDATED SUCCESSFULLY");

            //}
            //else
            //{
            //    var get1 = (from x in CONTEXT.cuttinglayerqtydetails
            //                where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text) && x.islayerupdated == true
            //                select x).ToList();
            //    MessageBox.Show("SELECTED LAYER LAY QTY ALREADY UPDATED BY " + get1[0].username + " On  " + get1[0].cuttingfinalupdate + "");
            //}
            //}
            //else
            {

                var get = (from x in CONTEXT.cuttinglayerqtydetails
                           where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text) && x.layno == Convert.ToInt32(TXTLAYNO.Text) && x.islayerupdated == false
                           && x.isreduce == false
                           select x).ToList();

                if (get.Count() > 0)
                {
                    for (int i = 0; i < get.Count(); i++)
                    {
                        Int32 _ration = 0;
                        Int32 _toalqty = 0;

                        var getsizeqty = (from x in CONTEXT.partywisecuttingdetails
                                          where x.size == get[i].size1 && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
                                          select x).ToList();
                        if (getsizeqty.Count() > 0)
                        {

                            _toalqty = Convert.ToInt32(get[i].ration) * Convert.ToInt32(txttotalbalqty.Text);
                            //_toalqty = Convert.ToInt32(get[i].ration) * Convert.ToInt32(TXTTOTALLAYQTY.Text);
                            //

                            foreach (App_Code.partywisecuttingdetail cm in getsizeqty)
                            {
                                cm.totalfinalqty = cm.totalfinalqty + _toalqty;
                                cm.finaltcuttingdate = DateTime.Now;
                                cm.totalbalfinalqty = cm.totalbalfinalqty + _toalqty;
                                CONTEXT.SubmitChanges();
                            }
                        }
                    }

                    foreach (App_Code.cuttinglayerqtydetail cm1 in get)
                    {
                        cm1.islayerupdated = true;
                        cm1.cuttingfinalupdate = DateTime.Now;
                        CONTEXT.SubmitChanges();
                    }

                    var get1 = (from x in CONTEXT.cuttinglayerqtydetails
                                where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text) && x.layno == Convert.ToInt32(TXTLAYNO.Text)
                                && x.isreduce == true &&  x.islayerupdated == false
                                //&& x.sizefromreduceqty == Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim())
                                select x).ToList();

                    if (get1.Count() > 0)
                    {
                        for (int i = 0; i < get1.Count(); i++)
                        {
                            Int32 _ration = 0;
                            Int32 _toalqty = 0;

                            var getsizeqty = (from x in CONTEXT.partywisecuttingdetails
                                              where x.size == get1[i].reducesizefrom && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
                                              select x).ToList();
                            if (getsizeqty.Count() > 0)
                            {
                                //_toalqty = Convert.ToInt32(get1[i].ration) * Convert.ToInt32(get1[i].sizefromreduceqty);
                                _toalqty =  Convert.ToInt32(get1[i].sizefromreduceqty);
                                foreach (App_Code.partywisecuttingdetail cm in getsizeqty)
                                {
                                    cm.totalfinalqty = cm.totalfinalqty - Convert.ToInt32(_toalqty);
                                    cm.finaltcuttingdate = DateTime.Now;
                                    cm.totalbalfinalqty = cm.totalbalfinalqty - Convert.ToInt32(_toalqty);
                                    CONTEXT.SubmitChanges();
                                }



                            }
                            var getsizeqty1 = (from x in CONTEXT.partywisecuttingdetails
                                               where x.size == get1[i].reducesizeto && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
                                               select x).ToList();
                            if (getsizeqty1.Count() > 0)
                            {
                                _toalqty = 0;
                                _toalqty = Convert.ToInt32(get1[i].sizefromreduceqty);

                                foreach (App_Code.partywisecuttingdetail cm in getsizeqty1)
                                {
                                    cm.totalfinalqty = cm.totalfinalqty + Convert.ToInt32(_toalqty);
                                    cm.finaltcuttingdate = DateTime.Now;
                                    cm.totalbalfinalqty = cm.totalbalfinalqty + Convert.ToInt32(_toalqty);
                                    CONTEXT.SubmitChanges();
                                }



                            }
                            else
                            {
                                BAL_booking bal1 = new BAL_booking();
                                DataTable dtnew = new DataTable();
                                dtnew = bal1.Getsizeidandwaistandinseambymarkeridandsizeandcolor("Getsizeidandwaistandinseambymarkeridandsizeandcolor", Convert.ToInt32(txtmarkerid.Text.Trim()), txtpono.Text.Trim(), TXTCOLOR.Text.Trim(), get1[i].reducesizeto);
                                if (dtnew.Rows.Count > 0)
                                {

                                }

                                App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                                {
                                    color = TXTCOLOR.Text.Trim(),
                                    hitid = Convert.ToInt32(txtmarkerid.Text),
                                    pono = txtpono.Text.Trim(),
                                    totalbalanceqty = Convert.ToInt32(get1[i].ration) * Convert.ToInt32(get1[i].sizefromreduceqty),
                                    totalcutqty = Convert.ToInt32(get1[i].ration) * Convert.ToInt32(get1[i].sizefromreduceqty),
                                    size = get1[i].reducesizeto,
                                    markerid = Convert.ToInt32(txtmarkerid.Text),
                                    totalfinalqty = 0,
                                    totalbalfinalqty = 0,
                                    totalpackqty = 0,
                                    totaldeleverqty = 0,
                                    totalpressqty = 0,
                                    totalstitchqty = 0,
                                    poid = Convert.ToInt32(getpoid((Convert.ToInt32(txtmarkerid.Text)), txtpono.Text.Trim(), TXTCOLOR.Text.Trim())),
                                    datetime = DateTime.Now,
                                    inseam = dtnew.Rows[0]["inseam"].ToString(),
                                    waist = dtnew.Rows[0]["waist"].ToString(),
                                    sizeid = Convert.ToInt32(dtnew.Rows[0]["markeritemid"].ToString()),
                                    sizeid_m = Convert.ToInt32(dtnew.Rows[0]["sizeid_m"].ToString()),


                                };
                                CONTEXT.partywisecuttingdetails.InsertOnSubmit(p);
                                CONTEXT.SubmitChanges();

                                var getsizeqty11 = (from x in CONTEXT.partywisecuttingdetails
                                                    where x.size == get1[i].reducesizeto && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
                                                    select x).ToList();
                                if (getsizeqty11.Count() > 0)
                                {
                                    _toalqty = 0;
                                    _toalqty = Convert.ToInt32(get1[i].ration) * Convert.ToInt32(get1[i].sizefromreduceqty);

                                    foreach (App_Code.partywisecuttingdetail cm in getsizeqty11)
                                    {
                                        cm.totalfinalqty = cm.totalfinalqty + Convert.ToInt32(_toalqty);
                                        cm.finaltcuttingdate = DateTime.Now;
                                        cm.totalbalfinalqty = cm.totalbalfinalqty + Convert.ToInt32(_toalqty);
                                        CONTEXT.SubmitChanges();
                                    }



                                }
                            }
                        }
                        foreach (App_Code.cuttinglayerqtydetail cm1 in get1)
                        {
                            cm1.islayerupdated = true;
                            cm1.cuttingfinalupdate = DateTime.Now;
                            CONTEXT.SubmitChanges();
                        }


                    }
                    MessageBox.Show("SELECTED LAYNO QTY UPDATED SUCCESSFULLY");

                }
                else
                {
                    var get1 = (from x in CONTEXT.cuttinglayerqtydetails
                                where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text) && x.islayerupdated == true
                                select x).ToList();
                    MessageBox.Show("SELECTED LAYER LAY QTY ALREADY UPDATED BY " + get1[0].username + " On  " + get1[0].cuttingfinalupdate + "");
                }
            }


            //var getR = (from x in CONTEXT.cuttinglayerqtydetails
            //            where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text) && x.layno == Convert.ToInt32(TXTLAYNO.Text)
            //            && x.isreduce == true 
            //            //&& x.sizefromreduceqty == Convert.ToInt32(TXTTOTALLAYQTY.Text.Trim())
            //            select x).ToList();

            //if (getR.Count() > 0)
            //{
            //    for (int i = 0; i < getR.Count(); i++)
            //    {

            //        var getsizeqty = (from x in CONTEXT.partywisecuttingdetails
            //                          where x.size == getR[i].reducesizefrom && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
            //                          select x).ToList();
            //        if (getsizeqty.Count() > 0)
            //        {
            //            foreach (App_Code.partywisecuttingdetail cm in getsizeqty)
            //            {
            //                cm.totalfinalqty = cm.totalfinalqty - Convert.ToInt32(getR[i].sizefromreduceqty);
            //                cm.finaltcuttingdate = DateTime.Now;
            //                cm.totalbalfinalqty = cm.totalbalfinalqty - Convert.ToInt32(getR[i].sizefromreduceqty);
            //                CONTEXT.SubmitChanges();
            //            }



            //        }
            //        var getsizeqty1 = (from x in CONTEXT.partywisecuttingdetails
            //                           where x.size == getR[i].reducesizeto && x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text)
            //                           select x).ToList();
            //        if (getsizeqty1.Count() > 0)
            //        {
            //            foreach (App_Code.partywisecuttingdetail cm in getsizeqty1)
            //            {
            //                cm.totalfinalqty = cm.totalfinalqty + Convert.ToInt32(getR[i].sizefromreduceqty);
            //                cm.finaltcuttingdate = DateTime.Now;
            //                cm.totalbalfinalqty = cm.totalbalfinalqty + Convert.ToInt32(getR[i].sizefromreduceqty);
            //                CONTEXT.SubmitChanges();
            //            }



            //        }
            //    }
            //    foreach (App_Code.cuttinglayerqtydetail cm1 in getR)
            //    {
            //        cm1.islayerupdated = true;
            //        cm1.cuttingfinalupdate = DateTime.Now;
            //        CONTEXT.SubmitChanges();
            //    }
            //    MessageBox.Show("SELECTED LAYNO REDUCE QTY UPDATED SUCCESSFULLY");

            //}


        }

        private void createbundleno_layerwise()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dtqtylist = new DataTable();
            DataTable dtsizelist = new DataTable();
            BAL_booking bal = new BAL_booking();
            dtqtylist = bal.createbundleno1("createbundlenobyeachsize", Convert.ToInt32(txtmarkerid.Text), Convert.ToInt32(TXTLAYNO.Text.Trim()));

            Int32 _autono = 0;
            if (dtqtylist.Rows.Count > 0)
            {
                Int32 _bn = Convert.ToInt32(txtstartingbundleno.Text);
                dtsizelist = bal.createbundleno1("createbundlenobylayqty", Convert.ToInt32(txtmarkerid.Text), Convert.ToInt32(TXTLAYNO.Text.Trim()));

                for (int s = 0; s < dtqtylist.Rows.Count; s++)
                {

                    for (int s1 = 0; s1 < dtsizelist.Rows.Count; s1++)
                    {
                        decimal _cnt = decimal.Zero;
                        _cnt = Convert.ToDecimal(dtqtylist.Rows[s]["ration"].ToString());

                        for (int b = 0; b < _cnt; b++)
                        {

                            App_Code.cuttingfabricbundleno b1 = new garment_erp2.App_Code.cuttingfabricbundleno()
                            {
                                datetime = DateTime.Now,
                                bundleno = Convert.ToInt32(_bn++),
                                fabqtylayerid = Convert.ToInt32(dtsizelist.Rows[s1]["layerid"].ToString()),
                                isactive = true,
                                markerlayerid = Convert.ToInt32(dtqtylist.Rows[s]["layerid"].ToString()),
                                sizeid = Convert.ToInt32(dtqtylist.Rows[s]["sizeid"].ToString()),
                                regid = Common.UserID,


                            };
                            context.cuttingfabricbundlenos.InsertOnSubmit(b1);
                            context.SubmitChanges();
                        }

                        var getlayer = (from x in context.cuttinglayerqtydetails
                                        where x.layerid == Convert.ToInt32(dtqtylist.Rows[s]["layerid"].ToString())
                                        select x).ToList();
                        if (getlayer.Count() > 0)
                        {
                            foreach (App_Code.cuttinglayerqtydetail l in getlayer)
                            {
                                l.isbundleno = true;
                                context.SubmitChanges();
                            }
                        }
                    }

                }
                MessageBox.Show("Bundle Number Created");

            }
        }
        private void TXTLAYQTY_Leave(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                decimal _balanceqty = decimal.Zero;
                decimal _totalcl = decimal.Zero;
                decimal totalexces = decimal.Zero;
                decimal _getvalue = decimal.Zero;

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(1) + Convert.ToDecimal("100.00")) / 100;
                //TXTMARKERLENGTH.Text = Convert.ToString(Convert.ToDecimal(TXTMARKERLENGTH.Text) * Convert.ToDecimal(totalexces));
                //txtrollbalanceqty.Text = "0";
                if (TXTLAYQTY.Text != "")
                {

                    getsizelistbymarkeridandponoandcolor();
                    totalexces = Convert.ToDecimal(Convert.ToDecimal(1) + Convert.ToDecimal("100.00")) / 100;
                    _getvalue = Convert.ToDecimal(TXTMARKERLENGTH.Text) * Convert.ToDecimal(totalexces);

                    TXTMARKERLENGTH.Text = Convert.ToString(decimal.Round(_getvalue, 2));
                    txtrollbalanceqty.Text = "0";

                    _totalcl = Convert.ToDecimal(TXTLAYQTY.Text) * Convert.ToDecimal(TXTMARKERLENGTH.Text);
                    _balanceqty = Convert.ToDecimal(lblrollqty.Text) - Convert.ToDecimal(_totalcl);
                    if (_balanceqty < 0)
                    {
                        MessageBox.Show("NOT ALLOWED ,PLEASE CHECK AGAIN LAY QTY", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TXTLAYQTY.Focus();
                    }
                    else
                    {
                        //txtrollbalanceqty.Text = _balanceqty.ToString();
                        txtrollbalanceqty.Text = Convert.ToString(decimal.Round(_balanceqty, 2));
                    }
                }
            }
        }
        private bool Validation_roll_Isissued()
        {
            bool flag = false;

            try
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                if (TXTCOMPANYROLL.Text.ToString().Trim() == "" || TXTCOMPANYROLL.Text.ToString().Trim() == null)
                {
                    var chkroll = (from x in context.cuttingfabricqtylists
                                   where x.companyrollno == TXTCOMPANYROLL.Text.Trim()
                                   select x).ToList();
                    if (chkroll.Count() > 0)
                    {

                        MessageBox.Show("DEAR + " + Common.Username1 + "This Roll No  Already User In Lay No : -  " + chkroll[0].layno + " please check cut balance qty ! "); TXTCOMPANYROLL.Focus();
                    }
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Validation_roll()
        {
            bool flag = false;

            try
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                if (TXTCOMPANYROLL.Text.ToString().Trim() == "" || TXTCOMPANYROLL.Text.ToString().Trim() == null)
                {
                    var chkroll = (from x in context.cuttingfabricqtylists
                                   where x.companyrollno == TXTCOMPANYROLL.Text.Trim()
                                   select x).ToList();
                    if (chkroll.Count() > 0)
                    {

                        MessageBox.Show("DEAR + " + Common.Username1 + "This Roll No  Already User In Lay No : -  " + chkroll[0].layno + " please check cut balance qty ! "); TXTCOMPANYROLL.Focus();
                    }
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void TXTCOMPANYROLL_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();

            dt = bal.getallitemdetailsbyname_itemmaster("GETROLLWISEQTYLIST", TXTCOMPANYROLL.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                //isissuedGETROLLWISEQTYLIST
                if (Validation_roll().Equals(true))
                {
                    dt = bal.getallitemdetailsbyname_itemmaster("isissuedGETROLLWISEQTYLIST", TXTCOMPANYROLL.Text.Trim());
                    if (dt.Rows.Count > 0)
                    {
                        lbletfno.Text = dt.Rows[0]["ETFNO"].ToString();
                        lbllpono.Text = dt.Rows[0]["LPONO"].ToString();
                        lblrollqty.Text = dt.Rows[0]["RECEIVEDQTY"].ToString();
                        if (TXTCOLOR.Text.Trim() != dt.Rows[0]["COLOR"].ToString().Trim())
                        {
                            MessageBox.Show("Sorry, NOT ALLOWED TO CUT FABRIC, PLEASE CHECK COLOR NAME", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Information); TXTCOMPANYROLL.Focus(); TXTLAYQTY.Text = "";

                        }
                        TXTLAYQTY.Focus();
                    }
                    else
                    {
                        MessageBox.Show("SELECTED ROLL NOT ISSUED IN FABRIC ISSUED VOUCHER PLZ CONTACT FABRIC INCHARGE DEPT. ", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Information); TXTCOMPANYROLL.Focus(); TXTLAYQTY.Text = "";
                    }
                }
            }
        }

        private void TXTCOMPANYROLL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = bal.getallitemdetailsbyname_itemmaster("GETROLLWISEQTYLIST", TXTCOMPANYROLL.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    if (Validation_roll().Equals(true))
                    {
                        dt = bal.getallitemdetailsbyname_itemmaster("isissuedGETROLLWISEQTYLIST", TXTCOMPANYROLL.Text.Trim());
                        if (dt.Rows.Count > 0)
                        {
                            lbletfno.Text = dt.Rows[0]["ETFNO"].ToString();
                            lbllpono.Text = dt.Rows[0]["LPONO"].ToString();
                            lblrollqty.Text = dt.Rows[0]["RECEIVEDQTY"].ToString();
                            if (TXTCOLOR.Text.Trim() != dt.Rows[0]["COLOR"].ToString().Trim())
                            {
                                MessageBox.Show("Sorry , NOT ALLOWED TO CUT FABRIC, PLEASE CHECK COLOR NAME", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Information); TXTCOMPANYROLL.Focus(); TXTLAYQTY.Text = "";

                            }
                            TXTLAYQTY.Focus();
                        }

                        else
                        {
                            MessageBox.Show("SELECTED ROLL NOT ISSUED IN FABRIC ISSUED VOUCHER PLZ CONTACT FABRIC INCHARGE DEPT. ", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Information); TXTCOMPANYROLL.Focus(); TXTLAYQTY.Text = "";
                        }
                    }
                }
            }
        }
        private void bind_cutbalanceqty()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.getcutbalanceqtylist("getcutbalanceqtylist", _pono, _color, _markerid);
            if (dt.Rows.Count > 0)
            {
                gvcutbalanceqty.Visible = true;
                gvcutbalanceqty.DataSource = dt;
                gvcutbalanceqty.Columns["layerid"].Visible = false;
                gvcutbalanceqty.Columns["cutbalanceqty"].Visible = false;
                Common.gridcolor1(gvcutbalanceqty);
            }
            else { MessageBox.Show("SELECT MARKER NO CUT BALANCE QTY FOUND!...!", "CUT QTY", MessageBoxButtons.OK, MessageBoxIcon.Information); gvcutbalanceqty.Visible = false; chkcutbalqty.Checked = false; }

        }
        private void chkcutbalqty_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcutbalqty.Checked == true)
            {
                gvcutbalanceqty.Visible = true;
                bind_cutbalanceqty();
            }
            else if (chkcutbalqty.Checked == false)
            {
                gvcutbalanceqty.Visible = false;
            }
        }

        private void gvcutbalanceqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _ITEMID = Convert.ToInt32(gvcutbalanceqty.Rows[e.RowIndex].Cells["cutbalanceqty"].Value.ToString());
            decimal _CUTQTY = Convert.ToDecimal(gvcutbalanceqty.Rows[e.RowIndex].Cells["balanceqty"].Value.ToString());
            string _companyrollname = Convert.ToString(gvcutbalanceqty.Rows[e.RowIndex].Cells["rollno"].Value.ToString());
            _CUTQTY = decimal.Round(_CUTQTY, 2);
            if (_ITEMID > 0)
            {
                LBLCUTID.Text = _ITEMID.ToString();
                TXTCOMPANYROLL.Text = _companyrollname.Trim().ToString();
                lblrollqty.Text = _CUTQTY.ToString();
                TXTLAYQTY.Text = "0";

                gvcutbalanceqty.Visible = false;
                chkcutbalqty.Checked = false;
            }
        }

        private void TXTLAYQTY_TextChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                if (TXTCOMPANYROLL.Text == "")
                {
                    MessageBox.Show("PLEASE ENTER ROLL NO ", "MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Information); TXTCOMPANYROLL.Focus(); TXTLAYQTY.Text = "";
                }
                else
                {
                    if (TXTLAYQTY.Text != "")
                    {
                        getsizelistbymarkeridandponoandcolor();
                        decimal _balanceqty = decimal.Zero;
                        decimal _totalcl = decimal.Zero;
                        decimal totalexces = decimal.Zero;
                        decimal _getvalue = decimal.Zero;


                        totalexces = Convert.ToDecimal(Convert.ToDecimal(1) + Convert.ToDecimal("100.00")) / 100;
                        _getvalue = Convert.ToDecimal(TXTMARKERLENGTH.Text) * Convert.ToDecimal(totalexces);

                        TXTMARKERLENGTH.Text = Convert.ToString(decimal.Round(_getvalue, 2));
                        txtrollbalanceqty.Text = "0";

                        _totalcl = Convert.ToDecimal(TXTLAYQTY.Text) * Convert.ToDecimal(TXTMARKERLENGTH.Text);
                        _balanceqty = Convert.ToDecimal(lblrollqty.Text) - Convert.ToDecimal(_totalcl);
                        txtrollbalanceqty.Text = _balanceqty.ToString();
                        txtrollbalanceqty.Text = Convert.ToString(decimal.Round(_balanceqty, 2));
                    }
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            //if (checkBox1.Checked == true) { lblrollqty.Enabled = true; }
            //else if (checkBox1.Checked == false) { lblrollqty.Enabled = false; }

        }

        private void btncreatebundleno_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
            var get = (from x in CONTEXT.cuttinglayerqtydetails
                       where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.markerid == Convert.ToInt32(txtmarkerid.Text) && x.layno == Convert.ToInt32(TXTLAYNO.Text) && x.isbundleno == false
                       select x).ToList();
            if (get.Count() > 0)
            { createbundleno_layerwise(); }
            else
            {
                var get1 = (from x in CONTEXT.cuttinglayerqtydetails
                            where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text) && x.isbundleno == true
                            select x).ToList();
                MessageBox.Show("SELECTED LAYER BUNDLE NO ALREADY UPDATED BY " + get1[0].username + " On  " + get1[0].cuttingfinalupdate + "");
            }

        }
    }
}
