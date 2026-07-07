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
    public partial class CASHFLOWPAYMENT : Form
    {
        public CASHFLOWPAYMENT()
        {
            InitializeComponent();
        }

        private void CASHFLOWPAYMENT_Load(object sender, EventArgs e)
        {
            bind_pettycashprocess();
            TXTTELLYNO.TabIndex = 0;
            TXTCHEQUENO.TabIndex = 1;
            TXTWITHDRAWNBYWHOM.TabIndex = 2;
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_pettycashprocess()
        {
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            DataTable dtSUM = new DataTable();
            gvpettycashrequisition.DataSource = dt;
            dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED");
            if (dt.Rows.Count > 0)
            {
                gvpettycashrequisition.DataSource = dt;
                //generatepettrycashcategorylistbycashior_sum
                dtSUM = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_sum_approved");
                Common.gridcolor2(gvpettycashrequisition);
                lbltotalamt.Text = dtSUM.Rows[0][0].ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            foreach (DataGridViewRow rw in gvpettycashrequisition.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _pettycastid = 0;
                    _pettycastid = Convert.ToInt32(rw.Cells["pettycastid"].Value.ToString());
                    try
                    {
                        dt = balp.UPDATECHECKQUANDPAID_PETTRYCASH("UPDATECHECKQUANDPAID_PETTRYCASH", Common.UserID, Convert.ToString(TXTTELLYNO.Text.Trim()), TXTWITHDRAWNBYWHOM.Text.Trim(), TXTCHEQUENO.Text.Trim(), Convert.ToInt32(_pettycastid));
                        bind_pettycashprocess();

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);

                    }
                }
            }
            MessageBox.Show("DATA UPDATE SUCCESSFULLY...!");

        }

        private void txtrequisitionno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_unapprovedlist();
            }
        }
        private void bind_unapprovedlist()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            try
            {
                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior_APPROVED("generatepettrycashcategorylistbycashior_APPROVED");
                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {

                dr.Cells[0].Value = true;

            }
        }

        private void gvpettycashrequisition_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            decimal _ttlamt = decimal.Zero;
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {

                if ((dr.Cells[0].Value) != null)
                {
                    _ttlamt = _ttlamt + Convert.ToDecimal(dr.Cells["requestamt"].Value.ToString());
                }

            }
            lbltotalamt.Text = _ttlamt.ToString();
        }

        private void gvpettycashrequisition_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpettycashrequisition.IsCurrentCellDirty)
            {
                gvpettycashrequisition.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}
