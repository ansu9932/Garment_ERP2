using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PETTYCASH
{
    public partial class generaterequisionbypendinglist : Form
    {
        public generaterequisionbypendinglist()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {

                dr.Cells[0].Value = true;

            }
            decimal _ttlamt = decimal.Zero;
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    _ttlamt = _ttlamt + Convert.ToDecimal(dr.Cells["requestamt"].Value.ToString());
                }
            }
            lbltotalamt.Text = _ttlamt.ToString();
        }

        private void btnaddrequest_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();

            DataTable dt = new DataTable();
            objp.Datetime = DateTime.Now;
            objp.Totalamt = Convert.ToDecimal(lbltotalamt.Text);
            objp.Regid = Common.UserID;
            try
            {
                balp.insert("insert", objp);


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
            DataTable getnumber = new DataTable();
            getnumber = balp.generatepettrycashcategorylistbycashior("getpettycashnumber");
            if (getnumber.Rows.Count > 0)
            {

                foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        balp.updaterequestnumberbycashior1("updaterequestnumberbycashior", Convert.ToInt32(getnumber.Rows[0][0].ToString()), Convert.ToInt32(Convert.ToInt32(dr.Cells["requestid"].Value.ToString())));




                    }
                }
            }
            BIND_PENDINGCASH();
            MessageBox.Show(Convert.ToInt32(getnumber.Rows[0][0].ToString()) + " REQUESITION NUMBER GENERATED..!");

        }

        private void generaterequisionbypendinglist_Load(object sender, EventArgs e)
        {
            BIND_PENDINGCASH();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_PENDINGCASH()
        {
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            DataTable dtSUM = new DataTable();
            gvpettycashrequisition.DataSource = dt;
            dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior");
            if (dt.Rows.Count > 0)
            {
                gvpettycashrequisition.DataSource = dt;
                //generatepettrycashcategorylistbycashior_sum
                dtSUM = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_sum");
                Common.gridcolor2(gvpettycashrequisition);
                lbltotalamt.Text = dtSUM.Rows[0][0].ToString();
                gvpettycashrequisition.Columns["requestid"].Visible = false;
            }

        }

        private void gvpettycashrequisition_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpettycashrequisition.IsCurrentCellDirty)
            {
                gvpettycashrequisition.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvpettycashrequisition_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            decimal _ttlamt = decimal.Zero;
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    _ttlamt = _ttlamt + Convert.ToDecimal(dr.Cells["requestamt"].Value.ToString());
                }
            }
            lbltotalamt.Text = _ttlamt.ToString();

        }
    }
}
