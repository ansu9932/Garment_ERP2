using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabricstore
{
    public partial class DEBITNOTLIST : Form
    {
        public DEBITNOTLIST()
        {
            InitializeComponent();
        }

        private void DEBITNOTLIST_Load(object sender, EventArgs e)
        {
            Control_DISABLE();
            BIND_DEBITNOTELIST();
        }

        private void Control_DISABLE()
        {
            txtcolor.Enabled = false;
            txtetfno.Enabled = false;
            txtlpono.Enabled = false;
            dptfrom.Enabled = false;
            dptto.Enabled = false;
        }

        private void BIND_DEBITNOTELIST()
        {
            DataTable dt = new DataTable();
            dt = null;
            gvpklist.DataSource = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("fabricdebitnotelist");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvpklist.DataSource = dt;
                gvpklist.Columns["fabricdebitnoteid"].Visible = false;
            }
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {

                txtlpono.Enabled = true; txtlpono.Focus();
            }
            else if (chkdate.Checked == false)
            {
                txtlpono.Enabled = false; txtlpono.Text = "";
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {

                txtetfno.Enabled = true; txtetfno.Focus();
            }
            else if (chketfno.Checked == false)
            {
                txtetfno.Enabled = false; txtetfno.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {
                txtcolor.Enabled = true; txtcolor.Focus();
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //search debit not list 

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BIND_DEBITNOTELIST(); Control_DISABLE();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btndebitnote_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
            //DEBIT NOTE NUMBER GENERATED..... PERMISSION GRAND 
            if (TXTCOMMENT.Text != "")
            {

                try
                {
                    if (DialogResult.Yes == MessageBox.Show("You want to create debit note record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {
                        Int32 _lpoitemid = 0;
                        App_Code.fabricdebitnotenumbergenerated d = new garment_erp2.App_Code.fabricdebitnotenumbergenerated()
                        {
                            datetime = DateTime.Now,
                            comment = TXTCOMMENT.Text.Trim().ToUpper(),
                            status = "CREATE",
                            username = Common.username1,
                        };
                        CONTEXT.fabricdebitnotenumbergenerateds.InsertOnSubmit(d);
                        CONTEXT.SubmitChanges();
                        if (d.fabricdebiteid > 0)
                        {

                            foreach (DataGridViewRow dr in gvpklist.Rows)
                            {
                                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                                {
                                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                                    {
                                        _lpoitemid = Convert.ToInt32(dr.Cells["fabricdebitnoteid"].Value.ToString());
                                        var updateshoratelist = (from x in CONTEXT.fabricdebitnotegenerateds
                                                                 where x.fabricdebitnoteid == _lpoitemid
                                                                 select x).ToList();

                                        if (updateshoratelist.Count() > 0)
                                        {
                                            foreach (App_Code.fabricdebitnotegenerated f in updateshoratelist)
                                            {
                                                f.fabricdebiteid = d.fabricdebiteid;
                                                f.debitnotstatus = "CREATE";
                                                CONTEXT.SubmitChanges();
                                            }
                                        }
                                    }

                                }
                            }
                            MessageBox.Show("DEBIT NOT GENERATED");
                            BIND_DEBITNOTELIST(); TXTCOMMENT.Text = "";
                            Clear_Grid_Check();
                        }
                    }

                }


                catch (Exception ex)
                {
                    Clear_Grid_Check();
                    MessageBox.Show(ex.Message, "Error");
                }

            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED", "comment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TXTCOMMENT.Focus();

            }
        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvpklist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
    }
}
