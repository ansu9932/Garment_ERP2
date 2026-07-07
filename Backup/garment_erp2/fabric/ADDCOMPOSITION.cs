using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class ADDCOMPOSITION : Form
    {
        public ADDCOMPOSITION()
        {
            InitializeComponent();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation().Equals(true))
            {
                if (Cheque_Unique().Equals(true))
                {
                    App_Code.addcomposition a = new garment_erp2.App_Code.addcomposition()
                    {
                        composition = txtetfno.Text.Trim().ToUpper(),

                    };
                    context.addcompositions.InsertOnSubmit(a);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    txtetfno.Text = ""; txtetfno.Focus(); bind_composition();
                }
                else { MessageBox.Show("COMPOSITION already exist!", "Error"); txtetfno.Focus(); }
            } 
            
        }

        private void bind_composition()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_fabricdetails1("getcompositionlist");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvpklist.DataSource = dt;
            }
        }
        private bool Validation()
        {
            bool flag = false;

            try
            {
                if (txtetfno.Text.ToString().Trim() == "" || txtetfno.Text.ToString().Trim() == null)
                { MessageBox.Show("Required COMPOSITION NAME !"); txtetfno.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("check_getCMPONAME_showroom", txtetfno.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void ADDCOMPOSITION_Load(object sender, EventArgs e)
        {
            bind_composition();
        }
    }
}
