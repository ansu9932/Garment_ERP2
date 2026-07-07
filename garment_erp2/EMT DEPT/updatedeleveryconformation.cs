using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class updatedeleveryconformation : Form
    {
        public string _mdanumber = string.Empty;
        public string _bookeddate = string.Empty;
        public string _dcdate = string.Empty;
        public string _Issuedqty = string.Empty;
        public string _IssuedBox = string.Empty;
        public string _Stylename = string.Empty;
        public updatedeleveryconformation()
        {
            InitializeComponent();
        }

        private void TXTMDANUMBER_TextChanged(object sender, EventArgs e)
        {
            //BAL_MASTERCHART balm = new BAL_MASTERCHART();
            //DataTable dt = new DataTable();
            //dt = balm.CHECKMDANUMBER("CHECKMDANUMBER", TXTMDANUMBER.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    GVDC.DataSource = dt;
            //    Common.gridcolor2(GVDC);
            //}
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            //BAL_MASTERCHART balm = new BAL_MASTERCHART();
            //DataTable dt = new DataTable();


            //    dt = balm.UPDATEGOODSCONFORMATIONBYMDANUMBER("UPDATEGOODSCONFORMATIONBYMDANUMBER", TXTMDANUMBER.Text.Trim(), Convert.ToInt32(TXTDANNO.Text.Trim()), Convert.ToInt32(TXTBOOKNO.Text.Trim()));

            //    balm = new BAL_MASTERCHART();
            //    dt = new DataTable();
            //    dt = balm.CHECKMDANUMBER("CHECKMDANUMBER", TXTMDANUMBER.Text.Trim());
            //    if (dt.Rows.Count > 0)
            //    {
            //        GVDC.DataSource = dt;
            //        Common.gridcolor2(GVDC);
            //    }
            //    MessageBox.Show("updated");

            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();


            if (GVDC.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVDC.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVDC.SelectedRows[k].Index;

                    Int32 emtitemlist = 0;
                    emtitemlist = Convert.ToInt32(GVDC["emtitemlist", selectedIndex].Value.ToString());


                    Int32 _pkid = 0;
                    _pkid = Convert.ToInt32(GVDC["pkid", selectedIndex].Value.ToString());

                    dt1 = balmaster.EMTSTOCKCHARTDETAILSsizewise("getEMTSTOCKCHARTDETAILSsizewiseall", Convert.ToInt32(emtitemlist));
                    if (dt1.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt1.Rows.Count; j++)
                        {
                            dt2 = balmaster.EMTSTOCKCHARTDETAILSsizewise_ISSUED("EMTSTOCKCHARTDETAILSsizewise_ISSUED", Convert.ToInt32(emtitemlist), Convert.ToInt32(dt1.Rows[j]["issuedqty"].ToString()));

                            balmaster.UpdateCRTNBYPKID("UpdateCRTNBYPKID", Convert.ToInt32(_pkid));

                        }
                        //Convert.ToDateTime(dtpbookeddate.Text.Trim())
                    }

                }
                BAL_MASTERCHART balm = new BAL_MASTERCHART();

                balm.EMTSTOCKCHARTDETAILSsizewise_ISSUED_mdanumber1("EMTSTOCKCHARTDETAILSsizewise_ISSUED_mdanumber", TXTMDANUMBER.Text.Trim());

                //foreach (DataGridViewRow dr in gvsummary.Rows)
                //{
                //    //Getpkidbyemtitemid
                //    Int32 _pkid = 0;

                //    _pkid = balmaster.Getpkidbyemtitemid("Getpkidbyemtitemid", Convert.ToInt32(dr.Cells["emtitemlist"].Value.ToString()));

                //    Int32 _Addpcs = 0;
                //    _Addpcs = Convert.ToInt32(dr.Cells["Add Pcs"].Value.ToString());
                //    if (_pkid > 0)
                //    {
                //        balmaster.UpdateCRTNBYPKID1("UpdateCRTNBYPKID1", Convert.ToInt32(_pkid), Convert.ToInt32(_Addpcs), Convert.ToInt32(TXTMDANUMBER.Text.Trim()));
                //    }
                //    else
                //    {
                //        balmaster.UpdateCRTNBYPKID1("UpdateCRTNBYPKID1n", Convert.ToInt32(Convert.ToInt32(dr.Cells["emtitemlist"].Value.ToString())), Convert.ToInt32(_Addpcs), Convert.ToInt32(TXTMDANUMBER.Text.Trim()));
                //    }
                //}
                //balmaster.UpdateCRTNBYPKID1("UpdateCRTNBYPKID1", Convert.ToInt32(_pkid), Convert.ToInt32(_Addpcs), Convert.ToInt32(TXTMDANUMBER.Text.Trim()));
                EMT_DEPT.EMTBOOKINGLIST a = new EMTBOOKINGLIST();
                a.Show();
                this.Close();
            }
            else { MessageBox.Show("Please Select Row List"); GVDC.Focus(); }


        }

        private void updatedeleveryconformation_Load(object sender, EventArgs e)
        {
            TXTMDANUMBER.Text = _mdanumber.ToUpper();
            txtbookeddt.Text = _bookeddate.Trim();
            txtissueddate.Text = _dcdate.Trim();
            txtissuedqty.Text = _Issuedqty.Trim();
            txtissuedbox.Text = _IssuedBox.Trim();
            EMTBookinglIST();
        }

        private void EMTBookinglIST()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            GVDC.DataSource = dt;
            dt = balmaster.EMTBookinglISTbymdanumber("EMTBookinglISTbymdanumber", Convert.ToInt32(TXTMDANUMBER.Text.Trim()));
            dt1 = balmaster.EMTBookinglISTbymdanumber("EMTBookinglISTbymdanumber1", Convert.ToInt32(TXTMDANUMBER.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                GVDC.DataSource = dt; Common.gridcolor2(GVDC);
                gvsummary.DataSource = dt1; Common.gridcolor2(gvsummary);
                gvsummary.Columns["emtitemlist"].Visible = false;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTBOOKINGLIST B = new EMTBOOKINGLIST();
            B.Show();
            this.Close();
        }

        private void GVDC_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVDC_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < GVDC.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(GVDC.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
