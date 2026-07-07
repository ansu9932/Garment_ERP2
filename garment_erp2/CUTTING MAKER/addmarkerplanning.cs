using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class addmarkerplanning : Form
    {
        public addmarkerplanning()
        {
            InitializeComponent();
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearchpono.PerformClick();
            }
        }

        private void btnsearchpono_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getpoqty = (from x in context.hitwisesizechartdetails
                            where x.pono == txtpono.Text && x.isactive == true
                            select new
                            {
                                x.sizeid,
                                x.pono,
                                x.size,
                                x.orderqty,
                                x.cutqty,
                                x.balanceqty,

                            }).ToList();
            gvpowiseqty.DataSource = getpoqty;
            gvpowiseqty.Columns["sizeid"].Visible = false;

        }

        private void addmarkerplanning_Load(object sender, EventArgs e)
        {
            txtpono.Focus();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btncreatelayer_Click(object sender, EventArgs e)
        {
            //create lay size wise

            Int32 _RATIO = 0;
            Int32 _RATIOQTY = 0;
            decimal _totalfabricqty = decimal.Zero;
            decimal _consuptionperpc = decimal.Zero;
            decimal _totalcutqty = decimal.Zero;
            erpdbDataContext context = new erpdbDataContext();
            Int32 _balqty = 0;

            if (DialogResult.Yes == MessageBox.Show("You want to CREATE MARKER PLANNING + " + txtpono.Text + "?", "MARKER PLANNING?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                int i = 0;


                foreach (DataGridViewRow dr1 in gvpowiseqty.Rows)
                {
                    if (dr1.Cells[0].Value != null)
                    {
                        i = i + 1;
                    }
                }
                foreach (DataGridViewRow dr in gvpowiseqty.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                        {
                            _RATIO = Convert.ToInt32(dr.Cells[1].Value.ToString());
                            _RATIOQTY = Convert.ToInt32(dr.Cells[2].Value.ToString());

                            _balqty = _RATIOQTY;

                            _consuptionperpc = Convert.ToDecimal(txtmarkerlength.Text) / Convert.ToDecimal(i);

                            _totalcutqty = Convert.ToDecimal(i) * _RATIOQTY;

                            _totalcutqty = decimal.Round(_totalcutqty, 2);
                            
                            _totalfabricqty = Convert.ToDecimal(_consuptionperpc) * (_totalcutqty);
                            
                            _totalfabricqty = decimal.Round(_totalfabricqty, 2);
                            
                            App_Code.markerplanningdetail m = new markerplanningdetail()
                            {
                                color = null,
                                consuptionperpc = _consuptionperpc,
                                markerlength = Convert.ToDecimal(txtmarkerlength.Text),
                                pono = Convert.ToInt32(txtpono.Text),
                                rationqty = Convert.ToInt32(_RATIOQTY),
                                totalfabric = _totalfabricqty,
                                totalcutqty = _totalcutqty,
                                regid = Common.UserID,
                            };
                            context.markerplanningdetails.InsertOnSubmit(m);
                            context.SubmitChanges();

                            var updatesizeqty = (from x in context.hitwisesizechartdetails
                                                 where x.sizeid == Convert.ToInt32(dr.Cells["sizeid"].Value)
                                                 select x).ToList();
                            if (updatesizeqty.Count() > 0)
                            {
                                foreach (hitwisesizechartdetail h in updatesizeqty)
                                {
                                    h.balanceqty = Convert.ToInt32(updatesizeqty[0].balanceqty) - _balqty;
                                    context.SubmitChanges();
                                }

                            }
                        }
                    }
                }
                //MessageBox.Show(txtpono.Text + " PO NO ISSUED QTY SUCCESSFULLY ", "issuing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //search();
            }

            var getpodetails = (from x in context.markerplanningdetails
                                where x.pono == Convert.ToInt32(txtpono.Text)
                                select x).ToList();
            if (getpodetails.Count() > 0)
            {
                dataGridView1.DataSource = getpodetails;
            }
            btnsearchpono.PerformClick();
        }
    }
}
