using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PRODUCTION
{
    public partial class addpocontrolchart : Form
    {
        public addpocontrolchart()
        {
            InitializeComponent();

            //DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            //DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            //DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            //col1.HeaderText = "Num 1";
            //col2.HeaderText = "Num 2";
            //col3.HeaderText = "Total";

            //gvpowiseqty.Columns.AddRange(new DataGridViewColumn[] { col1, col2, col3 });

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
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvpowiseqty.DataSource = null;
            dt = bal.IU_cuttingdept_pocontrolchart("getbalancepodetails", txtpono.Text);
            if (dt.Rows.Count > 0)
            {
                gvpowiseqty.DataSource = dt;
                gvpowiseqty.Columns["size"].ReadOnly = false;
                gvpowiseqty.Columns["pono"].ReadOnly = false;
                gvpowiseqty.Columns["color"].ReadOnly = false;
                gvpowiseqty.Columns["totalcutqty"].ReadOnly = false;
                gvpowiseqty.Columns["totalbalanceqty"].ReadOnly = false;
                gvpowiseqty.Columns["partycuttingid"].Visible = false;
                gvpowiseqty.Columns["hitid"].Visible = false;



            }
            else
            {
                MessageBox.Show("PACKING LIST NOT UPDATED ");
                txtpono.Focus();
            }

            gvpowiseqty.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvpowiseqty.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvpowiseqty.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvpowiseqty.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvpowiseqty.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvpowiseqty.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvpowiseqty.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvpowiseqty.GridColor = Color.Black;
            this.gvpowiseqty.BorderStyle = BorderStyle.FixedSingle;
            this.gvpowiseqty.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvpowiseqty.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvpowiseqty.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void addpocontrolchart_Load(object sender, EventArgs e)
        {

            txtpono.Focus();
        }

        private void gvpowiseqty_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            //decimal balqty = decimal.Zero;
            //foreach (DataGridViewRow r in gvpowiseqty.Rows)
            //{
            //    balqty = Convert.ToDecimal(r.Cells[2].Value) - Convert.ToDecimal(r.Cells[0].Value);
            //    r.Cells[3].Value = balqty;
            //}
        }

        private void gvpowiseqty_CellValidated(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvpowiseqty_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int num1;
            int num2;

            gvpowiseqty.Columns["size"].ReadOnly = false;
            gvpowiseqty.Columns["pono"].ReadOnly = false;
            gvpowiseqty.Columns["color"].ReadOnly = false;
            gvpowiseqty.Columns["totalcutqty"].ReadOnly = false;
            gvpowiseqty.Columns["totalbalanceqty"].ReadOnly = false;

            

            object val1 = gvpowiseqty.Rows[e.RowIndex].Cells["totalbalanceqty"].Value;
            object gradeA = gvpowiseqty.Rows[e.RowIndex].Cells["gradeA"].Value;
            object gradeB = gvpowiseqty.Rows[e.RowIndex].Cells["gradeB"].Value;
            object gradeC = gvpowiseqty.Rows[e.RowIndex].Cells["gradeC"].Value;
            object linedamange = gvpowiseqty.Rows[e.RowIndex].Cells["linedamange"].Value;
            object balancemissing = gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Value;
            object shipqty = gvpowiseqty.Rows[e.RowIndex].Cells["shipqty"].Value;
            object goodpcs = gvpowiseqty.Rows[e.RowIndex].Cells["goodpcs"].Value;

            if (val1.ToString() == "") { val1 = 0; }
            if ((gradeB).ToString() == "") { gradeB = 0; }
            if ((gradeA).ToString() == "") { gradeA = 0; }
            if ((gradeC).ToString() == "") { gradeC = 0; }
            if ((linedamange).ToString() == "") { linedamange = 0; }
            if ((balancemissing).ToString() == "") { balancemissing = 0; }
            if ((shipqty).ToString() == "") { shipqty = 0; }
            if ((goodpcs).ToString() == "") { goodpcs = 0; }

            object total = (object)(Convert.ToInt32(goodpcs) + Convert.ToInt32(shipqty) + Convert.ToInt32(gradeA) + Convert.ToInt32(gradeB) + Convert.ToInt32(gradeC) + Convert.ToInt32(linedamange));
            //totalcutqty=12
            //total=13
            if (Convert.ToInt32(total) > Convert.ToInt32(gvpowiseqty.Rows[e.RowIndex].Cells["totalcutqty"].Value))
            {
                MessageBox.Show("INVALID QTY UPDATED");
                //break;
            }
            if (Convert.ToInt32(val1) >= Convert.ToInt32(balancemissing))
            {

                if (val1 != null && balancemissing != null && total != null)
                {
                    gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Value = (object)(Convert.ToInt32(val1) - Convert.ToInt32(total));
                }
                else
                {
                    gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Value = "Invalid Numbers";
                }
            }
            else
            {
                MessageBox.Show("INVALIDE PROCESS");
            }

        }

        private void gvpowiseqty_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvpowiseqty_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpowiseqty.Rows[e.RowIndex];


            gvpowiseqty.Rows[e.RowIndex].Cells["totalcutqty"].Style.ForeColor = Color.Black;
            gvpowiseqty.Rows[e.RowIndex].Cells["totalbalanceqty"].Style.BackColor = Color.Green;

            gvpowiseqty.Rows[e.RowIndex].Cells["gradeA"].Style.ForeColor = Color.Black;
            gvpowiseqty.Rows[e.RowIndex].Cells["gradeA"].Style.BackColor = Color.BurlyWood;

            gvpowiseqty.Rows[e.RowIndex].Cells["gradeB"].Style.ForeColor = Color.Black;
            gvpowiseqty.Rows[e.RowIndex].Cells["gradeB"].Style.BackColor = Color.BurlyWood;

            gvpowiseqty.Rows[e.RowIndex].Cells["gradeC"].Style.ForeColor = Color.Black;
            gvpowiseqty.Rows[e.RowIndex].Cells["gradeC"].Style.BackColor = Color.BurlyWood;

            gvpowiseqty.Rows[e.RowIndex].Cells["linedamange"].Style.ForeColor = Color.Black;
            gvpowiseqty.Rows[e.RowIndex].Cells["linedamange"].Style.BackColor = Color.BurlyWood;

            gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Style.ForeColor = Color.Black;
            gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Style.BackColor = Color.Red;

        }

        private void gvpowiseqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            //update po control chart

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            
            foreach (DataGridViewRow rw in gvpowiseqty.Rows)
            {
                Int32 _partycuttingid = Convert.ToInt32(rw.Cells["partycuttingid"].Value);

                var getdetails = (from x in context.partywisecuttingdetails
                                  where x.partycuttingid == _partycuttingid
                                  select x).ToList();

                if (getdetails.Count() > 0)
                {
                    Int32 _LINEMISSING = 0;
                    Int32 _GRADEA = 0;
                    Int32 _GRADEB = 0;
                    Int32 _GRADEC = 0;
                    Int32 _BALANCEMISSING = 0;
                    Int32 _SHIPQTY = 0;
                    Int32 _goodpcs = 0;

                    if (rw.Cells["goodpcs"].Value.ToString() == "")
                    { _goodpcs = 0; }
                    else { _goodpcs = Convert.ToInt32(rw.Cells["goodpcs"].Value); }
                    
                    if (rw.Cells["shipqty"].Value.ToString() == "")
                    { _SHIPQTY = 0; }
                    else { _SHIPQTY = Convert.ToInt32(rw.Cells["shipqty"].Value); }
                    
                    if (rw.Cells["linedamange"].Value.ToString() == "")
                    { _LINEMISSING = 0; }
                    else { _LINEMISSING = Convert.ToInt32(rw.Cells["linedamange"].Value); }

                    if (rw.Cells["gradeC"].Value.ToString() == "")
                    { _GRADEC= 0; }
                    else { _GRADEC = Convert.ToInt32(rw.Cells["gradeC"].Value); }


                    if (rw.Cells["gradeB"].Value.ToString() == "")
                    { _GRADEB = 0; }
                    else { _GRADEB= Convert.ToInt32(rw.Cells["gradeB"].Value); }

                    if (rw.Cells["gradeA"].Value.ToString() == "")
                    { _GRADEA = 0; }
                    else { _GRADEA = Convert.ToInt32(rw.Cells["gradeA"].Value); }

                    if (rw.Cells["totalbalanceqty"].Value.ToString() == "")
                    { _BALANCEMISSING = 0; }
                    else { _BALANCEMISSING = Convert.ToInt32(rw.Cells["totalbalanceqty"].Value); }


                    foreach (App_Code.partywisecuttingdetail pm in getdetails)
                    {
                        pm.pocontroldatetime = DateTime.Now;
                        pm.pocontnrolusername = Common.Username1;
                        pm.remark = rw.Cells["remark"].Value.ToString().Trim();
                        pm.linedamange = Convert.ToInt32(_LINEMISSING);
                        pm.gradeC = Convert.ToInt32(_GRADEC);
                        pm.gradeB = Convert.ToInt32(_GRADEB);
                        pm.gradeA = Convert.ToInt32(_GRADEA);
                        pm.balancemissing = Convert.ToInt32(_BALANCEMISSING);
                        pm.shipqty = Convert.ToInt32(_SHIPQTY);
                        pm.goodpcs = Convert.ToInt32(_goodpcs);
                         
                        context.SubmitChanges();
                    }
                    
                }
            }
            MessageBox.Show("PO CONTROL CHART UPDATED");



        }
    }
}
