using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess
{
    public partial class SUPPLIERBASEREPORTOUTSTANDING : Form
    {
        public SUPPLIERBASEREPORTOUTSTANDING()
        {
            InitializeComponent();
        }

        private void SUPPLIERBASEREPORTOUTSTANDING_Load(object sender, EventArgs e)
        {

        }

        private void gvhistrylpono_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();
            if (rbtfabric.Checked == true)
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable(); dataGridView1.DataSource = dt;
                dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getsuppliersearch_fb", textBox1.Text.Trim());
                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                dataGridView1.Columns.Add(btn11);
                btn11.HeaderText = "ROLLBACK";
                btn11.Text = "Click Me";
                btn11.Name = "btnrollback";
                btn11.UseColumnTextForButtonValue = true;


            }
            else if (rbttrims.Checked == true)
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable(); dataGridView1.DataSource = dt;
                dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getsuppliersearch_tm", textBox1.Text.Trim());
                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                dataGridView1.Columns.Add(btn11);
                btn11.HeaderText = "ROLLBACK";
                btn11.Text = "Click Me";
                btn11.Name = "btnrollback";
                btn11.UseColumnTextForButtonValue = true;


            }
        }

        private void rbtfabric_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtfabric.Checked == true)
            {
                lbltype.Text = "FABRIC";
            }
            else if (rbttrims.Checked == true)
            {
                lbltype.Text = "TRIMS";
            }
        }

        private void rbttrims_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtfabric.Checked == true)
            {
                lbltype.Text = "FABRIC";
            }
            else if (rbttrims.Checked == true)
            {
                lbltype.Text = "TRIMS";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            //string _suppliername = string.Empty;
            //DataTable dt = new DataTable();
            //_suppliername = Convert.ToString(dataGridView1[0, e.RowIndex].Value.ToString());
            //if (rbtfabric.Checked == true)
            //{
            //    dt = null;
            //    dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getpaymenthistrybysupplierbase_fb", _suppliername);

            //    if (dt.Rows.Count > 0)
            //    {
            //        gvhistrylpono.DataSource = dt;
            //        Common.gridcolor2(gvhistrylpono);
            //        gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //        gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


            //        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


            //        gvhistrylpono.Columns.Add(btn11);
            //        btn11.HeaderText = "ROLLBACK";
            //        btn11.Text = "Click Me";
            //        btn11.Name = "btnrollback";
            //        btn11.UseColumnTextForButtonValue = true;
            //    }

            //}
            //else if (rbttrims.Checked == true)
            //{
            //    dt = null; dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getpaymenthistrybysupplierbase_tm", _suppliername);

            //    if (dt.Rows.Count > 0)
            //    {
            //        gvhistrylpono.DataSource = dt;
            //        Common.gridcolor2(gvhistrylpono);
            //        gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //        gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


            //        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


            //        gvhistrylpono.Columns.Add(btn11);
            //        btn11.HeaderText = "ROLLBACK";
            //        btn11.Text = "Click Me";
            //        btn11.Name = "btnrollback";
            //        btn11.UseColumnTextForButtonValue = true;

            //    }
            //}
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string _suppliername = string.Empty;
            DataTable dt = new DataTable();
            gvhistrylpono.DataSource = dt;
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();

            if (e.ColumnIndex == dataGridView1.Columns["btnrollback"].Index && e.RowIndex >= 0)
            {
                _suppliername = Convert.ToString(dataGridView1[0, e.RowIndex].Value.ToString());

                if (rbtfabric.Checked == true)
                {
                    dt = null;
                    dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getpaymenthistrybysupplierbase_fb", _suppliername);

                    if (dt.Rows.Count > 0)
                    {
                        gvhistrylpono.DataSource = dt;
                        Common.gridcolor2(gvhistrylpono);
                        gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                        gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    }

                }
                else if (rbttrims.Checked == true)
                {
                    dt = null; dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getpaymenthistrybysupplierbase_tm", _suppliername);

                    if (dt.Rows.Count > 0)
                    {
                        gvhistrylpono.DataSource = dt;
                        Common.gridcolor2(gvhistrylpono);
                        gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                        gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    }

                }

            }
        }
    }
}
