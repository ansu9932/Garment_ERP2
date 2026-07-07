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
    public partial class CASHREQUISITIONSHEETLIST_UNAPPROVE : Form
    {
        public CASHREQUISITIONSHEETLIST_UNAPPROVE()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            if (txtrequisitionno.Text != "")
            {
                try
                {
                    dt = balp.updatepettycast_approved("updatepettycast_approved", Common.UserID, Convert.ToInt32(txtrequisitionno.Text));
                    bind_unapprovedlist();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);

                }
            }
            else
            {
                MessageBox.Show("PLEASE MENTION REQUISITION NUMBER"); txtrequisitionno.Focus();
            }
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
            DataTable dtSUM = new DataTable();
            try
            {
                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashiornumber", Convert.ToInt32(txtrequisitionno.Text));
                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
                dtSUM = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashior_sum", Convert.ToInt32(txtrequisitionno.Text));
                if (dtSUM.Rows.Count > 0)
                {
                    lbltotalamt.Text = dtSUM.Rows[0][0].ToString();
                }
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

        private void CASHREQUISITIONSHEETLIST_UNAPPROVE_Load(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            DataTable dtSUM = new DataTable();
            try
            {
                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashiornumber1");
                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);

                dtSUM = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashiornumber1_SUM");
                if (dtSUM.Rows.Count > 0)
                {
                    lbltotalamt.Text = dtSUM.Rows[0][0].ToString();
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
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
