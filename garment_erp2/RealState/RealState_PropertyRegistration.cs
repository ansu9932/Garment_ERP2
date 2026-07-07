using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.RealState
{
    public partial class RealState_PropertyRegistration : Form
    {
        public RealState_PropertyRegistration()
        {
            InitializeComponent();
        }

        private void pnledit_transaction_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvProperty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void GetPropertyList()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); gvProperty.DataSource = dt;
            dt = bal.GetPropertyList("GetPropertyList");
            if (dt.Rows.Count > 0)
            {
                gvProperty.DataSource = dt;
                Common.gridcolor2(gvProperty);
                gvProperty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //Add Property
            BAL_booking bal = new BAL_booking();
            //InsertPropertyDetails

            try
            {
                bal.InsertPropertyDetails("InsertPropertyDetails", _txtPropertyName.Text.Trim(), _txtAreaName.Text.Trim(), Convert.ToDecimal(_SquareFeet.Text.Trim()), Convert.ToDecimal(_txtCarpet.Text.Trim()),
                    Convert.ToDecimal(_txtGross.Text.Trim()), Convert.ToDecimal(_txtSuperBultUp.Text.Trim()), _txtcityname.Text.Trim(), _txtCarParkingNO.Text.Trim(), Convert.ToInt32(_txtTotalKey.Text.Trim()),
                    _txtownername.Text.Trim().ToUpper(), Convert.ToDecimal(_txtpurchaseamt.Text.Trim()),_txtcountryname.Text.Trim().ToUpper(),_txtflateno.Text.Trim(),ddltypeofflate.Text.Trim(), txtflateview.Text.Trim(),ddlbalconey.Text.Trim());
                GetPropertyList();
                _txtAreaName.Text = "";
                _txtCarParkingNO.Text = "";
                _txtCarpet.Text = "";
                _txtcityname.Text = "";
                _txtGross.Text = "";
                _txtPropertyName.Text = "";
                _txtSuperBultUp.Text = "";
                _txtTotalKey.Text = "";
                _txtPropertyName.Text = ""; _txtPropertyName.Focus();
                _txtpurchaseamt.Text = "0";
                _txtownername.Text = "";

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void RealState_PropertyRegistration_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            GetPropertyList();
            _txtAreaName.Text = "";
            _txtCarParkingNO.Text = "";
            _txtCarpet.Text = "";
            _txtcityname.Text = "";
            _txtGross.Text = "";
            _txtPropertyName.Text = "";
            _txtSuperBultUp.Text = "";
            _txtTotalKey.Text = "";
            _txtPropertyName.Text = ""; _txtPropertyName.Focus();
        }
    }
}
