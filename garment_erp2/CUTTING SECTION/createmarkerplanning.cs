using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class createmarkerplanning : Form
    {
        int _layercnt = 0;

        public createmarkerplanning()
        {
            InitializeComponent();
        }

        private void createmarkerplanning_Load(object sender, EventArgs e)
        {
            lbllayerno.Text = "0";
        }


        private void button4_Click(object sender, EventArgs e)
        {
            gvposizesheet.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept("GETCUTTINGMAKER", Convert.ToInt32(txtpo_marker.Text.Trim().Trim()));
            gvposizesheet.DataSource = dt;

            gvposizesheet.Columns["id"].Visible = false;
            //gvposizesheet.Columns["sizeid"].Visible = false;

            bind_layersizewiseqty();
            layersummary();

            DataTable dt1 = new DataTable();
            dt1 = null;
            dt1 = bal.IU_cuttingdept("getlayno", Convert.ToInt32(txtpo_marker.Text.Trim().Trim()));
            if (dt1.Rows.Count > 0 && dt1 != null)
            {
                lbllayerno.Text = dt1.Rows[0][0].ToString();
            }
        }
        public void layersummary()
        {
            gvlayersummary.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept("totallayqtypo", Convert.ToInt32(txtpo_marker.Text.Trim().Trim()));
            gvlayersummary.DataSource = dt;
            //gvlayersummary.Columns["id"].Visible = false;

        }
        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button4.PerformClick();
            }
        }

        private void btnaddlayer_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _rationcnt = 0;
            //lbllayerno.Text = Convert.ToString(Convert.ToInt32(lbllayerno.Text) + 1);
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            Int32 _HITID1 = 0;
            string _color_reduce = string.Empty;
            dt1 = null;
            dt1 = bal.IU_cuttingdept("getlayno", Convert.ToInt32(txtpo_marker.Text.Trim().Trim()));
            if (dt1.Rows.Count > 0 && dt1 != null)
            {
                lbllayerno.Text = Convert.ToString(Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1);

            }

            //reduceqty

            foreach (DataGridViewRow rw1 in gvposizesheet.Rows)
            {

                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {
                    _rationcnt = _rationcnt + Convert.ToInt32(rw1.Cells[1].Value);
                }
            }
            foreach (DataGridViewRow rw in gvposizesheet.Rows)
            {

                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        Int32 _id = Convert.ToInt32(rw.Cells[0].Value);
                        Int32 _reduceqty = 0;
                        Int32 _isreduce = 0;
                        var getbreakdownqty = (from x in context.breakdownsheets
                                               where x.ID == Convert.ToInt32(rw.Cells["id"].Value)
                                               select x).ToList();

                        if (getbreakdownqty.Count() > 0)
                        {
                            string _getsize = getbreakdownqty[0].size.Trim();

                            Int32 _getsizeqty = Convert.ToInt32(getbreakdownqty[0].balanceqty);

                            if (_getsizeqty > Convert.ToInt32(txtrationqty.Text))
                            {
                                _reduceqty = Convert.ToInt32(txtrationqty.Text) - Convert.ToInt32(getbreakdownqty[0].balanceqty);
                            }
                            else
                            {
                                _reduceqty = Convert.ToInt32(getbreakdownqty[0].balanceqty) - Convert.ToInt32(txtrationqty.Text);
                                _isreduce = 1;
                            }
                        }

                        //foreach (DataGridViewRow rw in gvposizesheet.SelectedRows)
                        //{



                        //}
                        _HITID1 = Convert.ToInt32(rw.Cells["hitid"].Value.ToString());
                        _color_reduce = rw.Cells["color"].Value.ToString().Trim();
                        App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
                        {

                            username = Common.Username1,
                            ratioqty = Convert.ToInt32(txtrationqty.Text),
                            ration = Convert.ToInt32(rw.Cells[1].Value.ToString()),
                            markerlength = decimal.Zero,
                            datetime = DateTime.Now,
                            size1 = rw.Cells["size"].Value.ToString().Trim(),
                            color = rw.Cells["color"].Value.ToString().Trim(),
                            pono = txtpo_marker.Text.Trim().Trim().Trim(),
                            layno = Convert.ToInt32(lbllayerno.Text),
                            totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                            //layerid = Convert.ToInt32(lbllayerno.Text),
                            totalcutpcs = _reduceqty,
                            hitid = Convert.ToInt32(rw.Cells["hitid"].Value.ToString()),
                            //balanceqty = Convert.ToInt32(Convert.ToInt32(rw.Cells[1].Value.ToString()) * Convert.ToInt32(txtrationqty.Text)),
                            sizeid = Convert.ToInt32(rw.Cells["id"].Value.ToString()),
                            balanceqty = Convert.ToInt32(_reduceqty),

                        };
                        context.cuttinglayerqtydetails.InsertOnSubmit(c);
                        context.SubmitChanges();
                        if (c.layerid > 0)
                        {

                            var getall = (from x in context.cuttinglayerqtydetails
                                          where x.layerid == c.layerid
                                          select x).ToList();
                            for (int j = 0; j < getall.Count(); j++)
                            {
                                var update = (from x in context.breakdownsheets
                                              where x.ID == Convert.ToInt32(rw.Cells["id"].Value) && x.hitid == getall[j].hitid
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.breakdownsheet bm in update)
                                    {
                                        bm.balanceqty = update[0].balanceqty - Convert.ToInt32(txtrationqty.Text);
                                        if (bm.balanceqty <= 0) { bm.balanceqty = 0; }
                                        context.SubmitChanges();
                                    }
                                }

                                var chkcutting = (from x in context.partywisecuttingdetails
                                                  where x.sizeid == getall[j].sizeid && x.hitid == getall[j].hitid
                                                  select x).ToList();
                                if (chkcutting.Count() > 0)
                                {
                                    foreach (App_Code.partywisecuttingdetail pm in chkcutting)
                                    {
                                        pm.totalbalanceqty = getall[j].totalcutpcs;
                                        pm.totalcutqty = getall[j].totalcutpcs;
                                        context.SubmitChanges();

                                    }

                                }
                                else
                                {
                                    App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                                    {
                                        color = getall[j].color,
                                        hitid = getall[j].hitid,
                                        pono = getall[j].pono,
                                        totalbalanceqty = getall[j].totalcutpcs,
                                        totalcutqty = getall[j].totalcutpcs,
                                        sizeid = getall[j].sizeid,
                                    };
                                    context.partywisecuttingdetails.InsertOnSubmit(p);
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }
                }
            }

            MessageBox.Show(lbllayerno.Text + "  Layer Created");
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT REDUCE SIZE?,?", "MARKER REDUCE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                //

                CUTTING_SECTION.MARKERREDUCEFORM F = new MARKERREDUCEFORM();
                F._PONO_REDUCE = Convert.ToInt32(txtpo_marker.Text.Trim().Trim());
                F._REDUCELAYERNO = lbllayerno.Text.Trim();
                F._REDUCECOLOR = _color_reduce.Trim();
                F._hitid = _HITID1;
                F.Show();
            }
            bind_layersizewiseqty();
            layersummary();
            button4.PerformClick();
        }

        private void bind_layersizewiseqty()
        {
            //gvlayerqtysizewise
            gvlayerqtysizewise.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept("getlayersizewiseqty", Convert.ToInt32(txtpo_marker.Text.Trim().Trim()));
            gvlayerqtysizewise.DataSource = dt;

        }

        private void btnclosedlayer_Click(object sender, EventArgs e)
        {

        }

        private void btnupdatemarker_Click(object sender, EventArgs e)
        {
            //update gvlayersummary
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow rw in gvlayersummary.Rows)
            {
                Int32 _layno = Convert.ToInt32(rw.Cells["layno"].Value.ToString());

                var update = (from x in context.cuttinglayerqtydetails
                              where x.layno == _layno
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.cuttinglayerqtydetail cm in update)
                    {
                        cm.markerlength = Convert.ToDecimal(rw.Cells["MARKERLENGTH"].Value.ToString());
                        context.SubmitChanges();
                    }
                }
            }
            MessageBox.Show("MARKER LENGTH UPDATED");
            layersummary();
        }
    }
}
