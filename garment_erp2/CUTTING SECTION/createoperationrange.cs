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
    public partial class createoperationrange : Form
    {
        public createoperationrange()
        {
            InitializeComponent();
        }


        private void btnoperation_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.productionoperationnamelist opname = new garment_erp2.App_Code.productionoperationnamelist()
            {
                datetime = DateTime.Now,
                operationname = txtoperationname.Text.Trim().ToUpper(),
                regid = Common.UserID,


            };
            context.productionoperationnamelists.InsertOnSubmit(opname);
            context.SubmitChanges();
            if (opname.opid > 0)
            {
                //ddloperationlist.Text = txtoperationname.Text.Trim(); 
                txtoperationname.Text = "";
                MessageBox.Show("Data Enter Successfully");
                txtoperationname.Focus();
                bind_operationname();

            }

        }

        private void bind_listoperation()
        {

            if (ddlproductname.Text.ToString() != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.UPDATESEQPOID("getlist_operation1", Convert.ToInt32(ddlproductname.SelectedValue.ToString()));
                GVOPERATIONPANELLIST.DataSource = dt;
                Common.gridcolor2(GVOPERATIONPANELLIST);
            }
        }
        private void bind_operationname()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable(); dt = null;
            //dt = bal.GetRelationshipqty("getoperationanmelist");
            //if (dt.Rows.Count > 0)
            //{
            //    ddloperationlist.DataSource = dt;
            //    ddloperationlist.DisplayMember = "operationname";
            //    ddloperationlist.ValueMember = "opid";
            //    gvsection.DataSource = dt; Common.gridcolor2(gvsection);
            //}
        }
        private bool Cheque_Unique_PRODUCTNAME()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.check_getproductname("check_getproductname", txtproductname.Text.ToString().Trim().ToUpper());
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
        private void btnproductname_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Cheque_Unique_PRODUCTNAME().Equals(true))
            {
                App_Code.GarmentProudctlist gp = new garment_erp2.App_Code.GarmentProudctlist()
                {
                    datetime = DateTime.Now,
                    productname = txtproductname.Text.Trim().ToUpper(),

                };
                context.GarmentProudctlists.InsertOnSubmit(gp);
                context.SubmitChanges();
                if (gp.productid > 0)
                {
                    ddlproductname.Text = txtproductname.Text.Trim(); txtproductname.Text = "";
                    bind_garmentproductname();
                    MessageBox.Show("Data Update Successfully");
                }
            }
        }

        private void bind_garmentproductname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;
            dt = bal.GetRelationshipqty("GarmentProudctlist");

            if (dt.Rows.Count > 0)
            {
                ddlproductname.DataSource = dt;
                ddlproductname.DisplayMember = "productname";
                ddlproductname.ValueMember = "productid";
                gvproductname.DataSource = dt;
                Common.gridcolor2(gvproductname);
            }
        }

        private void btnok_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.productionoperationnamelist subop = new garment_erp2.App_Code.productionoperationnamelist()
            {
                datetime = DateTime.Now,
                isactive = true,
                operationname = txtoperationpanellist.Text.Trim().ToUpper(),
                opnumber = Convert.ToInt32(txtop_No.Text.Trim()),
                regid = Common.UserID,
                productid = Convert.ToInt32(ddlproductname.SelectedValue.ToString()),
                 
            };

            context.productionoperationnamelists.InsertOnSubmit(subop);
            context.SubmitChanges();
            if (subop.opid > 0)
            {
                txtoperationpanellist.Text = "";
                txtop_No.Text = "";
                txtoperationpanellist.Focus();
                MessageBox.Show("DATA UPDATED SUCCESSFULLY");
                bind_listoperation();

            }

            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //App_Code.productionoperationlist op = new garment_erp2.App_Code.productionoperationlist()
            //{
            //    datetime = DateTime.Now,  
            //    operationstart = Convert.ToInt32(txtfrom_op.Text), 
            //    //operationend = Convert.ToInt32(txtto_op.Text),
            //    productid = Convert.ToInt32(ddlproductname.SelectedValue.ToString()),
            //    opid = Convert.ToInt32(ddloperationlist.SelectedValue.ToString()),
            //    regid = Common.UserID,
            //};
            //context.productionoperationlists.InsertOnSubmit(op);
            //context.SubmitChanges();
            //if (op.productionopid > 0)
            //{
            //    bind_listoperation();
            //    txtfrom_op.Text = "";
            //    //txtto_op.Text = "";
            //    MessageBox.Show("DATA UPDATED SUCCESSFULLY");

            //}

        }

        private void ddlproductname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlproductname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_listoperation();
            }
        }

        private void createoperationrange_Load(object sender, EventArgs e)
        {
            txtop_No.Enabled = true;
            txtoperationname.Enabled = true;
            txtproductname.Enabled = true;
            //txtto_op.Enabled = true;
            btnok.Enabled = true;
            btnoperation.Enabled = true;
            btnproductname.Enabled = true;
            //ddloperationlist.Enabled = true;
            ddlproductname.Enabled = true;
            GVOPERATIONPANELLIST.Enabled = true;
            txtoperationpanellist.Enabled = true;
            txtop_No.Enabled = true;
            bind_garmentproductname();
            bind_operationname();
            bind_listoperation();
            tabPage1.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ddloperationlist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
