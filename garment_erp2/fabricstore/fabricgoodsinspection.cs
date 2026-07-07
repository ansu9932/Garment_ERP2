using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.fabricstore
{
    public partial class fabricgoodsinspection : Form
    {
        DataTable dtmain = new DataTable();
        public fabricgoodsinspection()
        {
            InitializeComponent();
        }

        private void GVPKLIST_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                //txtItemName.Text = "";
                //txtAStock.Text = "0";
                //lblStockId.Text = "0";
                txtreceivedqty.Text = "0";
                txtshorateqty.Text = "0";
                txtactualqty.Text = "0";

                if (Convert.ToDecimal(GVPKLIST.Rows[e.RowIndex].Cells["receivedqty"].Value.ToString()) > 0)
                {
                    txtreceivedqty.Text = Convert.ToString(Convert.ToDecimal(GVPKLIST.Rows[e.RowIndex].Cells["receivedqty"].Value.ToString()));
                    lblid.Text = Convert.ToString(Convert.ToInt32(GVPKLIST.Rows[e.RowIndex].Cells["pklistuploadid"].Value.ToString()));

                }
                //Clear_Grid_Check();
                //gvStockList.Rows[e.RowIndex].Cells[0].Value = true;
            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void GVPKLIST_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            decimal _receivedqty = decimal.Zero;
            decimal _shoratageqty = decimal.Zero;
            decimal _actualqty = decimal.Zero;

            //_receivedqty = GVPKLIST.Rows[.("receivedqty").Value.ToString();
            //_shoratageqty = GVPKLIST.CurrentRow.Cells("shortageqty").Value.ToString();
            //_actualqty = _receivedqty - _shoratageqty;

            //MessageBox.Show(_actualqty);

            for (int i = 0; i < GVPKLIST.Rows[e.RowIndex].Cells.Count; i++)
            {
                GVPKLIST[i, e.RowIndex].Style.BackColor = Color.Empty;
            }
        }

        private void fabricgoodsinspection_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("getpklist");
            GVPKLIST.DataSource = dt;

            GVPKLIST.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            GVPKLIST.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            GVPKLIST.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            GVPKLIST.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            GVPKLIST.RowHeadersDefaultCellStyle.BackColor = Color.Black;

        }

        private void GVPKLIST_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //for (int i = 0; i < GVPKLIST.Rows[e.RowIndex].Cells.Count; i++)
            //{
            //    GVPKLIST[i, e.RowIndex].Style.BackColor = Color.Yellow;
            //}

        }





        private void GVPKLIST_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //decimal _receivedqty = decimal.Zero;
            //decimal _shortageqty = decimal.Zero;
            //decimal _balanceqty = decimal.Zero;
            //Int32 _pkid = 0;
            ////_receivedqty = Convert.ToDecimal(GVPKLIST.CurrentCell.Value);

            //DataGridViewRow row = this.GVPKLIST.Rows[e.RowIndex];
            //DataGridViewCell cell = row.Cells[e.ColumnIndex];


            //_receivedqty = Convert.ToDecimal(row.Cells["receivedqty"].Value);
            //_shortageqty = Convert.ToDecimal(row.Cells["shortageqty"].Value);
            //_pkid = Convert.ToInt32(row.Cells["pklistuploadid"].Value);
            //_balanceqty = _receivedqty - _shortageqty;

            //MessageBox.Show("ROLL NO :" + _pkid + "ACTUAL QTY:" + _balanceqty + " RECEIVEDQTY: " + _receivedqty + " - SHORATEQTY: " + _shortageqty + "");
            ////MessageBox.Show(Convert.ToString(GVPKLIST.CurrentCell.Value));
        }

        private void GVPKLIST_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //int ID;
            //DataGridViewRow row = this.GVPKLIST.Rows[e.RowIndex];
            //DataGridViewCell cell = row.Cells[e.ColumnIndex];

            //decimal _receivedqty = decimal.Zero;
            //decimal _shortageqty = decimal.Zero;
            //decimal _balanceqty = decimal.Zero;

            //_receivedqty = Convert.ToDecimal(row.Cells["receivedqty"].Value);
            //_shortageqty = Convert.ToDecimal(row.Cells["shortage"].Value);

            //_balanceqty = _receivedqty - _shortageqty;
            //MessageBox.Show("" + _balanceqty + "");
        }

        private void txtactualqty_LostFocus(object sender, EventArgs e)
        {
            chkisdebit.Visible = false;
            decimal _shortageqty = decimal.Zero;
            if (txtactualqty.Text != "")
            {

                if (Convert.ToDecimal(txtreceivedqty.Text) > Convert.ToDecimal(txtactualqty.Text))
                {
                    _shortageqty = Convert.ToDecimal(txtreceivedqty.Text) - Convert.ToDecimal(txtactualqty.Text);
                    label5.Text = "ShortageQty"; chkisdebit.Visible = true;
                    txtshorateqty.Text = _shortageqty.ToString();
                }
                else
                {
                    _shortageqty = Convert.ToDecimal(txtactualqty.Text) - Convert.ToDecimal(txtreceivedqty.Text);
                    label5.Text = "EXCESS";
                    txtshorateqty.Text = _shortageqty.ToString();
                    chkisdebit.Visible = false;
                }
            }
            else
            {
                MessageBox.Show("Required Actualqty"); txtactualqty.Focus();
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            // update stock  and user can allow to create debit no

            if (chkisdebit.Checked == true)
            {
                fabricdebitnotegenerated d = new fabricdebitnotegenerated()
                {
                    datetime = DateTime.Now,
                    pklistuploadid = Convert.ToInt32(lblid.Text),
                    remark = txtremark.Text.Trim().ToUpper(),
                    shorateqty = txtshorateqty.Text.Trim().ToUpper(),
                    username = Common.Username1,
                    debitnotstatus = "YES",
                    
                };
                context.fabricdebitnotegenerateds.InsertOnSubmit(d);
                context.SubmitChanges();
                if (d.fabricdebitnoteid > 0)
                {
                    var getpklist = (from x in context.packinglistuploadeddetails
                                     where x.pklistuploadid == Convert.ToInt32(lblid.Text)
                                     select x).ToList();
                    if (getpklist.Count() > 0)
                    {

                        foreach (packinglistuploadeddetail g in getpklist)
                        {
                            g.receivedqty = Convert.ToDecimal(txtactualqty.Text);
                            //g.shortageqty = txtshorateqty.Text;
                            g.ischecked = true;
                            g.isactive = true;
                            context.SubmitChanges();
                        }

                        var updatestock = (from x in context.fabricstoredetails
                                           where x.lpono == Convert.ToInt32(getpklist[0].lpono) && x.etfno == getpklist[0].etfno && x.color == getpklist[0].color
                                           select x).ToList();

                        if (updatestock.Count() > 0)
                        {
                            foreach (fabricstoredetail f in updatestock)
                            {
                                f.qty = f.qty - Convert.ToDecimal(txtshorateqty.Text);
                                f.amteffectedinusd = (f.qty) * updatestock[0].unitpriceusd;
                                context.SubmitChanges();
                            }
                        }
                    }

                }

                MessageBox.Show("DEBIT NOTE  CREATED!"); txtactualqty.Text = "0"; txtshorateqty.Text = "0"; txtremark.Text = "";
                
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //search option for packing list

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            GVPKLIST.DataSource = null;
            dt = bal.Getpklist("getpklist");
            if (dt.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    dt = bal.Getpklistbydatewise("getpklistbysearchdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));
                }

                if (chklpono.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dt.DefaultView;
                    dv1.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();


                }
                if (chketfno.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "ETFNO= '" + txtetfno.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();

                }
                if (chkcolor.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();

                }
                if (dt.Rows.Count > 0)
                {
                    dtmain = null;
                    dtmain = dt;
                    GVPKLIST.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("MATCHED DATA NOT FOUND!");
                }
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            chkcolor.Checked = false;
            chkdate.Checked = false;
            chketfno.Checked = false;
            chkisdebit.Visible = false;
            chklpono.Checked = false;
            txtactualqty.Text = "0";
            txtcolor.Text = "0";
            txtetfno.Text = "0";
            txtlpono.Text = "0";
            txtreceivedqty.Text = "0";
            txtremark.Text = "";
            txtshorateqty.Text = "";

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            GVPKLIST.DataSource = null;
            dt = bal.Getpklist("getpklist");
            GVPKLIST.DataSource = dt;
        }

    }
}
