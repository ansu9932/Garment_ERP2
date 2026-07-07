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
    public partial class PaymentSupplierLst : Form
    {
        public string _RowMaterial = string.Empty;
        public PaymentSupplierLst()
        {
            InitializeComponent();
        }

        private void GvAdd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void PaymentSupplierLst_Load(object sender, EventArgs e)
        {
            if (_RowMaterial == "FABRIC")
            {
                DataTable dtSupplier = new DataTable();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                dtSupplier = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDFABRICVC_FBSUPPLIERONLY");
                GvAdd.DataSource = dtSupplier;
                Common.gridcolor2(GvAdd);
                GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                this.WindowState = FormWindowState.Normal;
                this.CenterToScreen();
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GvAdd.Columns.Add(btn1);
                btn1.HeaderText = "RDY To Ship";
                btn1.Text = "Click Me";
                btn1.Name = "btnRdyToShip";
                btn1.UseColumnTextForButtonValue = true;

            }
            else
            {
                DataTable dtSupplier = new DataTable();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                dtSupplier = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDTRIMSVC_OnlySupplier");
                GvAdd.DataSource = dtSupplier;
                Common.gridcolor2(GvAdd);
                GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                this.WindowState = FormWindowState.Normal;
                this.CenterToScreen();
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GvAdd.Columns.Add(btn1);
                btn1.HeaderText = "RDY To Ship";
                btn1.Text = "Click Me";
                btn1.Name = "btnRdyToShip";
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void GvAdd_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GvAdd.Columns["btnRdyToShip"].Index && e.RowIndex >= 0)
            {
                string _Suppliername = Convert.ToString(GvAdd["SUPPLIERNAME", e.RowIndex].Value.ToString());

                //AccountPaymentProcess.FabricPaymentProcess.GenerateFabricPaymentVoucher a = new AccountPaymentProcess.FabricPaymentProcess.GenerateFabricPaymentVoucher();
                AccountPaymentProcess.PAYMENTCONFIRMATIONMODE a = new PAYMENTCONFIRMATIONMODE();
                if (_RowMaterial == "FABRIC")
                {
                    a._Romaterial = "FABRIC";

                }
                else
                {
                    a._Romaterial = "TRIMS";
                }
                a._Suppliername = _Suppliername;
                a.Show();
                this.Close();
            }
        }

        private void GvAdd_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
