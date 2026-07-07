using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS
{
    public partial class POWISEOPERATIONWISETRANSACTIONFORM : Form
    {
        public POWISEOPERATIONWISETRANSACTIONFORM()
        {
            InitializeComponent();
        }

        private void POWISEOPERATIONWISETRANSACTIONFORM_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            Control_tab();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Control_tab()
        {
            txtpono.TabIndex = 0;
            txtopno.TabIndex = 1;
            btnsave.TabIndex = 2;
            txtopno.TabIndex = 3;
        }
        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                txtempname.Text = "";

                //dt = balemp.GetEmployeeDetailsbyempid1("GetEmployeeDetailsbyempid1", Convert.ToInt32(txtempid.Text.Trim()));
                dt = balemp.GetEmployeeDetailsbyempid1_fCYID("GetEmployeeDetailsbyempid1", Convert.ToInt32(txtempid.Text.Trim()),Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["EMPNAME"].ToString() != "")
                    {
                        txtempname.Text = dt.Rows[0]["EMPNAME"].ToString();
                        txtpono.Focus();
                        txtpono.SelectAll();
                    }
                }


                DataTable dt1 = new DataTable();
                DataTable dtsum = new DataTable();
                balemp = new bal_add_employee();
                gvoperationwisesalary.DataSource = dt1;
                //dt1 = balemp.Bind_SalaryListbyponoandempid("Bind_SalaryListbyponoandempidONLY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0));
                dt1 = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempidONLY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0),Common.factoryid);
                if (dt1.Rows.Count > 0)
                {
                    gvoperationwisesalary.DataSource = dt1;
                    Common.gridcolor2(gvoperationwisesalary);

                }


            }
        }
        public bool ValidationSalary_EDIT()
        {
            bool flage = false;
            //if (txtrequestfor.Text.ToString().Trim() == "" || txtrequestfor.Text.ToString().Trim() == null)
            //{
            //    MessageBox.Show("Required REQUEST FOR!"); txtrequestfor.Focus();
            //}
            if (txtempid.Text.ToString().Trim() == "" && txtempid.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required EmpID");
                txtempid.Focus();
            }
            else if (TXTPONO_EDIT.Text.ToString().Trim() == "" && TXTPONO_EDIT.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required PO NO "); TXTPONO_EDIT.Focus();
            }

            else if (TXTOPNO_EDIT.Text.ToString().Trim() == "" && TXTOPNO_EDIT.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required OPERATION NO"); TXTOPNO_EDIT.Focus();
            }

            else if (TXTRATE_EDIT.Text.ToString().Trim() == "" && TXTRATE_EDIT.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required RATE"); TXTOPNO_EDIT.Focus(); TXTOPNO_EDIT.SelectAll();
            }
            else if (Convert.ToDecimal(TXTRATE_EDIT.Text.ToString().Trim()) <= 0)
            {
                MessageBox.Show("Required RATE"); TXTOPNO_EDIT.Focus(); TXTOPNO_EDIT.SelectAll();
            }
            else { flage = true; }

            return flage;
        }


        public bool ValidationSalary_SMPLE()
        {
            bool flage = false;
            if (txtpono_sample.Text.ToString().Trim() == "" || txtpono_sample.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required PO NO!"); txtpono_sample.Focus();
            }
            if (txtempid.Text.ToString().Trim() == "" && txtempid.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required EmpID");
                txtempid.Focus();
            }
            else if (txtpono_sample.Text.ToString().Trim() == "" && txtpono_sample.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required PO NO "); txtpono_sample.Focus();
            }

            else if (txtopno_smple.Text.ToString().Trim() == "" && txtopno_smple.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required OPERATION NO"); txtopno_smple.Focus();
            }



            else if (txtqty_smple.Text.ToString().Trim() == "" && txtqty_smple.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required QTY"); txtqty_smple.Focus(); txtqty_smple.SelectAll();
            }
            else if (txtrate_smple.Text.ToString().Trim() == "" && txtrate_smple.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required RATE"); txtrate_smple.Focus(); txtrate_smple.SelectAll();
            }
            else { flage = true; }

            return flage;
        }
        public Int32 CheckSampleCapacityApproval()
        {
            Int32 _SamplePcs = 0;
            bool flage = false;
            if (txtpono_sample.Text.ToString().Trim() != "")
            {
                if (txtopno_smple.Text != "")
                {
                    bal_add_employee balemp = new bal_add_employee();
                    DataTable dt = new DataTable();
                    BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();
                    dt = balemp.GetQtybySampleOnly("CheckSampleCapacityApproval", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
                    //dt = balemp.GetQtybySampleOnly_FactoryID("CheckSampleCapacityApproval", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
                    if (dt.Rows.Count > 0)
                    {
                        _SamplePcs = Convert.ToInt32(dt.Rows[0]["capacity"].ToString());
                        flage = true;

                    }
                    else { flage = false; }

                }
            }
            return _SamplePcs;
        }
        public bool CheckSampleCapacityApproval_Sum(Int32 _value)
        {
            Int32 _SamplePcs = 0;
            bool flage = false;
            if (txtpono_sample.Text.ToString().Trim() != "")
            {
                if (txtopno_smple.Text != "")
                {
                    bal_add_employee balemp = new bal_add_employee();
                    DataTable dt = new DataTable();
                    BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();
                    dt = balemp.GetQtybySampleOnly("CheckSampleCapacityApproval_Sum", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
                    _SamplePcs = Convert.ToInt32(dt.Rows[0]["capacity"].ToString());

                    if (_value <= _SamplePcs)
                    {
                        flage = true;
                    }
                    else { flage = false; }



                }
            }
            return flage;
        }
        public Int32 GetQtybySampleOnly()
        {
            Int32 _SamplePcs = 0;

            if (txtpono_sample.Text.ToString().Trim() != "")
            {
                if (txtopno_smple.Text != "")
                {
                    bal_add_employee balemp = new bal_add_employee();
                    DataTable dt = new DataTable();
                    BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();
                    dt = balemp.GetQtybySampleOnly("GetQtybySampleOnly", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
                    if (dt.Rows.Count > 0)
                    {
                        _SamplePcs = Convert.ToInt32(dt.Rows[0]["qty"].ToString());

                    }

                }
            }
            return _SamplePcs;
        }
        public bool ValidationSalary()
        {
            bool flage = false;
            //if (txtrequestfor.Text.ToString().Trim() == "" || txtrequestfor.Text.ToString().Trim() == null)
            //{
            //    MessageBox.Show("Required REQUEST FOR!"); txtrequestfor.Focus();
            //}
            if (txtempid.Text.ToString().Trim() == "" && txtempid.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required EmpID");
                txtempid.Focus();
            }
            else if (txtpono.Text.ToString().Trim() == "" && txtpono.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required PO NO "); txtpono.Focus();
            }

            else if (txtopno.Text.ToString().Trim() == "" && txtopno.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required OPERATION NO"); txtopno.Focus();
            }

            else if (txtrate.Text.ToString().Trim() == "" && txtrate.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required RATE"); txtopno.Focus(); txtopno.SelectAll();
            }

            else if (txtsalary.Text.ToString().Trim() == "" && txtsalary.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required Salary "); txtopno.Focus(); txtopno.SelectAll();
            }
            else if (Convert.ToDecimal(txtrate.Text.ToString().Trim()) <= 0)
            {
                MessageBox.Show("Required RATE"); txtopno.Focus(); txtopno.SelectAll();
            }
            //else if (Convert.ToDecimal(txtsalary.Text.ToString().Trim()) <= 0)
            //{
            //    MessageBox.Show("Required RATE AND SALARY "); txtopno.Focus(); txtopno.SelectAll();
            //}
            else { flage = true; }

            return flage;
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();
            BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

            if (ValidationSalary().Equals(true))
            {

                objSalary.Datetime = DateTime.Now;
                objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
                objSalary.Productionid = 0;
                objSalary.Opno = Convert.ToInt32(txtopno.Text.Trim());
                objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                objSalary.Qty = Convert.ToInt32(TXTQTY.Text.Trim());
                objSalary.Totalamt = Convert.ToDecimal(txtsalary.Text.Trim());
                objSalary.Regid = Common.UserID;
                objSalary.Lastupdatedate = DateTime.Now;
                objSalary.Pono = Convert.ToInt32(txtpono.Text.ToString());
                objSalary.Rate = Convert.ToDecimal(txtrate.Text.Trim());
                objSalary.Factoryid = Common.factoryid;
                try
                {
                    balemp.INSERT_TRANSACTIONRATE("INSERT_TRANSACTIONRATE", objSalary);
                    Bind_SalaryListbyponoandempid(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                    MessageBox.Show("Data Enter Successfully..!");
                    txtopno.Text = "0";
                    txtsalary.Text = "0";
                    txtrate.Text = "0";
                    TXTQTY.Text = "0";
                    txtrate.Text = "0";
                    txtpono.Focus(); txtpono.SelectAll();


                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void Bind_SalaryListbyponoandempid(Int32 _pono, Int32 _empid, Int32 opno)
        {
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            gvoperationwisesalary.DataSource = dt;
            //dt = balemp.Bind_SalaryListbyponoandempid("Bind_SalaryListbyponoandempidONLY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0));
            dt = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempidONLY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0),Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                dtsum = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempid_sum", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()),Common.factoryid);

                txtpcs.Text = dtsum.Rows[0][0].ToString();
                txtoperationwisesalary.Text = dtsum.Rows[0][1].ToString();
                txtpreparebywhome.Text = Common.username1;

                gvoperationwisesalary.DataSource = dt;
                Common.gridcolor2(gvoperationwisesalary);

            }

        }

        private void Bind_SalaryListbyponoandempid_SMPLE(Int32 _pono, Int32 _empid, Int32 opno)
        {
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            gvoperationwisesalary.DataSource = dt;
            dt = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempid", Convert.ToInt32(txtpono_sample.Text.ToString()), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(txtopno_smple.Text.ToString()),Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                dtsum = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempid_sum", Convert.ToInt32(txtpono_sample.Text.ToString()), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(txtopno_smple.Text.ToString()),Common.factoryid);

                txtpcs.Text = dtsum.Rows[0][0].ToString();
                txtoperationwisesalary.Text = dtsum.Rows[0][1].ToString();
                txtpreparebywhome.Text = Common.username1;

                gvoperationwisesalary.DataSource = dt;
                Common.gridcolor2(gvoperationwisesalary);

            }

        }

        private void txtpono_LostFocus(object sender, EventArgs e)
        {
            //Bind_SalaryListbyponoandempid(Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
        }

        private void txtopno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getoperationwiseempwisetotalpcs(Convert.ToInt32(txtempid.Text.Trim()), Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32(txtopno.Text.Trim()));
                GetRatepowiseandoperationwise(Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));




            }
        }
        public bool ValidationOperationWiseQtyAndCutQty()
        {
            bool flage = false;
            DataTable dt = new DataTable();
            Int32 _TTLPCS = 0;

            if (TXTQTY.Text == "") { TXTQTY.Text = "0"; }
            _TTLPCS = Convert.ToInt32(txtoperationwisettlsum.Text.Trim()) + Convert.ToInt32(TXTQTY.Text.Trim());

            if (txtcutqty.Text == "") { txtcutqty.Text = "0"; }

            if (Convert.ToInt32(txtcutqty.Text.Trim()) >= Convert.ToInt32(_TTLPCS))
            {
                flage = true;
            }
            return flage;
        }

        public bool ValidationOperationWiseQtyAndCP()
        {
            bool flage = false;
            DataTable dt = new DataTable();
            Int32 _TTLPCS = 0;

            if (txtqty_smple.Text == "") { txtqty_smple.Text = "0"; }
            _TTLPCS = Convert.ToInt32(txtttlsamplepcs.Text.Trim()) + Convert.ToInt32(txtqty_smple.Text.Trim());


            if (Convert.ToInt32(TXTCPSMPLE.Text.Trim()) >= Convert.ToInt32(_TTLPCS))
            {
                flage = true;
            }
            return flage;
        }

        public bool ValidationOperationWiseQtyAndCutQty_EDITMODE()
        {
            bool flage = false;
            DataTable dt = new DataTable();
            Int32 _TTLPCS = 0;

            if (TXTQTY_EDIT.Text == "") { TXTQTY_EDIT.Text = "0"; }
            _TTLPCS = Convert.ToInt32(txtoperationwisettlsum.Text.Trim()) + Convert.ToInt32(TXTQTY_EDIT.Text.Trim());

            if (txtcutqty.Text == "") { txtcutqty.Text = "0"; }

            if (Convert.ToInt32(txtcutqty.Text.Trim()) >= Convert.ToInt32(_TTLPCS))
            {
                flage = true;
            }
            return flage;
        }

        public void GetRatepowiseandoperationwise(Int32 _pono, Int32 _opno)
        {

            txtsalary.Text = "0";
            txtrate.Text = "0";
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            if (chkReapeat.Checked == false)
            {
                dt = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwise", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                if (dt.Rows.Count > 0)
                {
                    dt1 = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwiseisauthantication", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                    if (dt1.Rows.Count > 0)
                    {

                        txtrate.Text = dt1.Rows[0][0].ToString();
                        TXTQTY.Focus();
                        TXTQTY.SelectAll();
                    }
                    else
                    {
                        //MessageBox.Show("WITHOUT APPROVAL , NOT ALLOWED TO PROCEED FURTHER...!");
                        //txtsalary.Text = "0";
                        //txtrate.Text = "0";
                        //txtopno.Focus();
                        //txtopno.SelectAll();

                        dt1 = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwiseisauthantication1", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                        if (dt1.Rows.Count > 0)
                        {

                            txtrate.Text = dt1.Rows[0][0].ToString();
                            TXTQTY.Focus();
                            TXTQTY.SelectAll();
                            txtsalary.Text = "0";
                        }
                        else
                        {
                            MessageBox.Show("SELECTED PONO AND OPNO HAS NO PRICE VALUE, PLEASE CHECK PO RATE LIST!");
                            txtopno.Focus();
                            txtopno.SelectAll();
                        }

                    }
                }
            }
            else if (chkReapeat.Checked == true)
            {
                dt = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwise_REAPTE", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()),Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    // dt1 = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwiseisauthantication_REAPTE", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                    if (dt.Rows.Count > 0)
                    {

                        txtrate.Text = dt.Rows[0][0].ToString();

                        TXTQTY.Focus();
                        TXTQTY.SelectAll();
                    }
                    else
                    {
                        //MessageBox.Show("WITHOUT APPROVAL , NOT ALLOWED TO PROCEED FURTHER...!");
                        //txtsalary.Text = "0";
                        //txtrate.Text = "0";
                        //txtopno.Focus();
                        //txtopno.SelectAll();

                        //txtrate.Text = "0";
                        //txtsalary.Text = "0";
                        //TXTQTY.Focus();
                        //TXTQTY.SelectAll();

                        dt1 = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwiseisauthantication1", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()),Common.factoryid);
                        if (dt1.Rows.Count > 0)
                        {

                            txtrate.Text = dt1.Rows[0][0].ToString();
                            TXTQTY.Focus();
                            TXTQTY.SelectAll();
                            txtsalary.Text = "0";
                        }
                        else
                        {
                            MessageBox.Show("SELECTED PONO AND OPNO HAS NO PRICE VALUE, PLEASE CHECK PO RATE LIST!");
                            txtopno.Focus();
                            txtopno.SelectAll();
                        }


                    }
                }
            }
        }

        public void GetRatepowiseandoperationwise_Sample(Int32 _pono, Int32 _opno)
        {

            txtsalary.Text = "0";
            txtrate.Text = "0";
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            dt1 = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwiseisauthantication", Convert.ToInt32(_pono), Convert.ToInt32(_opno),Common.factoryid);
            if (dt1.Rows.Count > 0)
            {

                txtrate_smple.Text = dt1.Rows[0][0].ToString();

                txtqty_smple.Focus();
                txtqty_smple.SelectAll();
            }
            else
            {
                //MessageBox.Show("WITHOUT APPROVAL , NOT ALLOWED TO PROCEED SAMLE ENTRY .......!");

                //txtrate_smple.Text = "0";
                //txtopno_smple.Focus();
                //txtopno_smple.SelectAll();

                dt1 = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwiseisauthantication1", Convert.ToInt32(_pono), Convert.ToInt32(_opno),Common.factoryid);
                if (dt1.Rows.Count > 0)
                {

                    txtrate_smple.Text = dt1.Rows[0][0].ToString();

                }
                else
                {
                    MessageBox.Show("SELECTED PONO AND OPNO HAS NO PRICE VALUE, PLEASE CHECK PO RATE LIST!");
                    txtopno_smple.Focus();
                    txtopno_smple.SelectAll();
                }


            }



        }

        private void TXTQTY_TextChanged(object sender, EventArgs e)
        {

            if (TXTQTY.Text != "")
            {

                txtsalary.Text = Convert.ToString(Convert.ToDecimal(txtrate.Text) * Convert.ToInt32(TXTQTY.Text.ToString()));
            }

        }

        private void txtopno_TextChanged(object sender, EventArgs e)
        {
            txtsalary.Text = "0";
            txtrate.Text = "0";

            if (txtopno.Text.Trim().ToString() == "") { txtopno.Text = "0"; }
            DataTable dt = new DataTable(); DataTable dt1 = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            dt = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwise", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()),Common.factoryid);
            getoperationwiseempwisetotalpcs(Convert.ToInt32(txtempid.Text.Trim()), Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32(txtopno.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                if (TXTQTY.Text != "")
                {
                    txtrate.Text = dt.Rows[0][0].ToString();

                    dt1 = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwiseisauthantication", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()), Common.factoryid);
                    if (dt1.Rows.Count > 0)
                    {

                        txtrate.Text = dt1.Rows[0][0].ToString();

                        //TXTQTY.Focus();
                    }
                    else
                    {
                        MessageBox.Show("WITHOUT APPROVAL , NOT ALLOWED TO PROCEED FURTHER...!");
                        txtsalary.Text = "0";
                        txtrate.Text = "0";
                        txtopno.Focus();
                        txtopno.SelectAll();
                    }

                    txtsalary.Text = Convert.ToString(Convert.ToDecimal(txtrate.Text) * Convert.ToInt32(TXTQTY.Text.ToString()));
                }
            }
        }

        private void getoperationwiseempwisetotalpcs(Int32 _empid, Int32 _pono, Int32 _opno)
        {
            txtoperationwisettlsum.Text = "0";
            TXTOPERATIONSALARYSUMM1.Text = "0";
            LBLBALQTY.Text = "0";
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();
            dt = balemp.operationemployeewisesumm("operationemployeewisesumm", _empid, _pono, _opno);
            if (dt.Rows[0][0].ToString() != "")
            {
                txtoperationwisettlsum.Text = dt.Rows[0][0].ToString();
                TXTOPERATIONSALARYSUMM1.Text = dt.Rows[0][1].ToString();
                LBLBALQTY.Text = Convert.ToString(Convert.ToInt32(txtcutqty.Text) - Convert.ToInt32(txtoperationwisettlsum.Text));
            }
        }

        private void txtempid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            LBLPRODCUTNAME.Text = "-";
            if (e.KeyCode == Keys.Enter)
            {
                if (txtpono.Text != "")
                {

                    string _ConnStr = string.Empty;
                    _ConnStr = @"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro";
                    //_ConnStr = @"Data Source=192.168.2.21\sqlexpress;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro";
                    SqlConnection conn = new SqlConnection(_ConnStr);
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("IU_ATTENDANCECALCULATION1", conn);

                    // 2. set the command object so it knows
                    //    to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 3. add parameter to command, which
                    //    will be passed to the stored procedure
                    cmd.Parameters.Add(new SqlParameter("@mode", "gettotalcutqtybypono"));

                    // execute the command
                    DataTable dt = new DataTable();

                    bal_add_employee balemp = new bal_add_employee();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);


                    dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dt.Rows.Count > 0)
                    {
                        txtcutqty.Text = dt.Rows[0][0].ToString();
                        LBLPRODCUTNAME.Text = dt.Rows[0][1].ToString();
                    }
                    txtopno.Text = "0";
                    txtopno.Focus();
                    txtopno.SelectAll();
                    conn.Close(); conn.Dispose();

                }
            }

        }
        private bool nonNumberEntered = false;


        private void TXTQTY_KeyDown(object sender, KeyEventArgs e)
        {
            // Initialize the flag to false.

            if (e.KeyCode == Keys.Enter)
            {

                if (ValidationOperationWiseQtyAndCutQty().Equals(true))
                {
                    bal_add_employee balemp = new bal_add_employee();
                    DataTable dt = new DataTable();
                    BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

                    if (ValidationSalary().Equals(true))
                    {
                        DataTable dt1 = new DataTable();
                        dt1 = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwiseisauthantication", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()),Common.factoryid);
                        if (dt1.Rows.Count > 0)
                        {
                            objSalary.Datetime = DateTime.Now;
                            objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
                            objSalary.Productionid = 0;
                            objSalary.Opno = Convert.ToInt32(txtopno.Text.Trim());
                            objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                            objSalary.Qty = Convert.ToInt32(TXTQTY.Text.Trim());
                            objSalary.Totalamt = Convert.ToDecimal(txtsalary.Text.Trim());
                            objSalary.Regid = Common.UserID;
                            objSalary.Lastupdatedate = DateTime.Now;
                            objSalary.Pono = Convert.ToInt32(txtpono.Text.ToString());
                            objSalary.Rate = Convert.ToDecimal(txtrate.Text.Trim());
                            objSalary.Issample = false;
                            objSalary.Factoryid = Common.factoryid;
                            try
                            {
                                balemp.INSERT_TRANSACTIONRATE("INSERT_TRANSACTIONRATE", objSalary);
                                Bind_SalaryListbyponoandempid(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                                MessageBox.Show("Data Enter Successfully..!");
                                txtopno.Text = "0";
                                txtsalary.Text = "0";
                                txtrate.Text = "0";
                                TXTQTY.Text = "0";
                                txtrate.Text = "0";
                                txtpono.Focus(); txtpono.SelectAll();

                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }
                        }
                        else
                        {
                            objSalary.Datetime = DateTime.Now;
                            objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
                            objSalary.Productionid = 0;
                            objSalary.Opno = Convert.ToInt32(txtopno.Text.Trim());
                            objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                            objSalary.Qty = Convert.ToInt32(TXTQTY.Text.Trim());
                            objSalary.Totalamt = Convert.ToDecimal(0.00);
                            objSalary.Regid = Common.UserID;
                            objSalary.Lastupdatedate = DateTime.Now;
                            objSalary.Pono = Convert.ToInt32(txtpono.Text.ToString());
                            objSalary.Rate = Convert.ToDecimal(txtrate.Text.Trim());
                            objSalary.Issample = false;
                            try
                            {
                                balemp.INSERT_TRANSACTIONRATE("INSERT_TRANSACTIONRATE", objSalary);
                                Bind_SalaryListbyponoandempid(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                                MessageBox.Show("Data Enter Successfully..!");
                                txtopno.Text = "0";
                                txtsalary.Text = "0";
                                txtrate.Text = "0";
                                TXTQTY.Text = "0";
                                txtrate.Text = "0";
                                txtpono.Focus(); txtpono.SelectAll();

                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }

                        }
                    }

                }
                else
                {
                    MessageBox.Show("NOT ALLOWED MORE THAN CUT QTY TO ADD THIS OPERATION NO .....!");
                    TXTQTY.Focus(); TXTQTY.SelectAll();

                }
            }

        }

        private void gvoperationwisesalary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvoperationwisesalary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TXTQTY_Leave(object sender, EventArgs e)
        {
            //if (ValidationOperationWiseQtyAndCutQty().Equals(true))
            //{
            //    btnsave.Focus();
            //}
            //else
            //{
            //    MessageBox.Show("NOT ALLOWED MORE THAN CUT QTY TO ADD THIS OPERATION NO .....!");
            //    TXTQTY.Focus(); TXTQTY.SelectAll();
            //}

            Common.LostColor(sender, e);
        }

        private void gvoperationwisesalary_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.D:
                        DELETEROW();
                        break;

                    //case System.Windows.Forms.Keys.E:
                    //    EDITROWS();
                    //    break;

                }
            }
        }

        private void EDITROWS()
        {
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want EDIT SELECTED ROW'S RECORD . ?", "EDIT RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvoperationwisesalary.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvoperationwisesalary.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvoperationwisesalary.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvoperationwisesalary.Rows[selectedIndex].Cells["id"].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        bal_add_employee bal = new bal_add_employee();
                        LBLEDIT.Text = rowID.ToString();

                        DataTable dt = new DataTable();
                        dt = bal.GETTRANSACTIONDETAILSBYID("GETTRANSACTIONDETAILSBYID", rowID);
                        TXTPONO_EDIT.Text = dt.Rows[0]["pono"].ToString();
                        TXTOPNO_EDIT.Text = dt.Rows[0]["opno"].ToString();
                        TXTQTY_EDIT.Text = dt.Rows[0]["qty"].ToString();
                        TXTRATE_EDIT.Text = dt.Rows[0]["rate"].ToString();
                        txtempid.Text = dt.Rows[0]["empid"].ToString();
                        txtempname.Text = dt.Rows[0]["empname"].ToString();
                        PNLSMPLE.Visible = false;
                        pnledit_transaction.Visible = true;
                        pnledit_transaction.BringToFront();
                        TXTPONO_EDIT.Focus();
                        //gvoperationwisesalary.DataSource = null;

                    }

                    if (txtpono.Text != "")
                    {


                        bal_add_employee balemp = new bal_add_employee();
                        DataTable dt = new DataTable();
                        dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(TXTPONO_EDIT.Text.Trim()));
                        if (dt.Rows.Count > 0)
                        {
                            txtcutqty.Text = dt.Rows[0][0].ToString();

                        }
                        TXTOPNO_EDIT.Text = "0";
                        TXTOPNO_EDIT.Focus();
                        TXTOPNO_EDIT.SelectAll();
                    }

                    //button11.PerformClick();
                }
            }

        }

        private void DELETEROW()
        {
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD . ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvoperationwisesalary.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvoperationwisesalary.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvoperationwisesalary.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvoperationwisesalary.Rows[selectedIndex].Cells["id"].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        bal_add_employee bal = new bal_add_employee();
                        bal.deleterecordproductionrate("deleterecordproductionrate", rowID);
                        gvoperationwisesalary.DataSource = null;

                    }
                    MessageBox.Show("selected row deleted from list");


                    DataTable dt1 = new DataTable();
                    DataTable dtsum = new DataTable();
                    bal_add_employee balemp = new bal_add_employee();
                    gvoperationwisesalary.DataSource = dt1;
                    dt1 = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempidONLY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0),Common.factoryid);
                    if (dt1.Rows.Count > 0)
                    {
                        gvoperationwisesalary.DataSource = dt1;
                        Common.gridcolor2(gvoperationwisesalary);

                    }

                    if (txtpono.Text != "")
                    {


                        balemp = new bal_add_employee();
                        DataTable dt = new DataTable();
                        dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
                        if (dt.Rows.Count > 0)
                        {
                            txtcutqty.Text = dt.Rows[0][0].ToString();

                        }
                        txtopno.Text = "0";
                        txtopno.Focus();
                        txtopno.SelectAll();
                    }

                    //button11.PerformClick();
                }
            }
        }

        private void TXTQTY_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnviewsmple_Click(object sender, EventArgs e)
        {
            PNLSMPLE.Visible = true;
            txtopno_smple.Text = "0";
            txtrate_smple.Text = "0";
            txtqty_smple.Text = "0";
            txtrate_smple.Text = "0";
            txtpono_sample.Focus(); txtpono_sample.SelectAll();
            pnledit_transaction.Visible = false;
            PNLSMPLE.BringToFront();


        }

        private void btnexit_smple_Click(object sender, EventArgs e)
        {
            PNLSMPLE.Visible = false;
            txtopno_smple.Text = "0";
            txtrate_smple.Text = "0";
            txtqty_smple.Text = "0";
            txtrate_smple.Text = "0";
            txtpono_sample.Focus(); txtpono_sample.SelectAll();
            pnledit_transaction.Visible = false;

        }

        private void btnadd_smple_Click(object sender, EventArgs e)
        {
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();
            BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

            if (ValidationSalary_SMPLE().Equals(true))
            {
                if (ValidationOperationWiseQtyAndCP().Equals(true))
                {
                    DataTable dtcheckpoint = new DataTable();
                    dtcheckpoint = balemp.GetDetailsbySampleid("GetDetailsbySampleid", Convert.ToInt32(txtsampleid.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));

                    if (dtcheckpoint.Rows.Count <= 0)
                    {

                        Int32 _GetSmpleQty = 0;
                        _GetSmpleQty = Convert.ToInt32(TXTCPSMPLE.Text.Trim()); //GetQtybySampleOnly();
                        Int32 _vale = 0;
                        _vale = Convert.ToInt32(txtqty_smple.Text.Trim());

                        objSalary.Datetime = DateTime.Now;
                        objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
                        objSalary.Productionid = 0;
                        objSalary.Opno = Convert.ToInt32(txtopno_smple.Text.Trim());
                        objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                        objSalary.Qty = Convert.ToInt32(txtqty_smple.Text.Trim());
                        objSalary.Totalamt = (Convert.ToDecimal(txtqty_smple.Text.Trim()) * Convert.ToDecimal(txtrate_smple.Text.Trim())) * 4;
                        objSalary.Regid = Common.UserID;
                        objSalary.Lastupdatedate = DateTime.Now;
                        objSalary.Pono = Convert.ToInt32(txtpono_sample.Text.ToString());
                        objSalary.Rate = Convert.ToDecimal(txtrate_smple.Text.Trim());
                        objSalary.Issample = true;
                        objSalary.SampleID = Convert.ToInt32(txtsampleid.Text.Trim());

                        try
                        {
                            balemp.INSERT_TRANSACTIONRATE1("INSERT_TRANSACTIONRATE_SampleOnly", objSalary);
                            Bind_SalaryListbyponoandempid_SMPLE(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                            MessageBox.Show("Data Enter Successfully..!");
                            txtopno_smple.Text = "0";
                            txtrate_smple.Text = "0";
                            txtqty_smple.Text = "0";
                            txtrate_smple.Text = "0";
                            txtpono_sample.Focus(); txtpono_sample.SelectAll();
                            INSERT_CAPACITY();

                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                    else
                    {
                        MessageBox.Show("SELECTED SAMPLE ID AND OPNO NUMBER RATE ALREADY EXIST..!");
                        txtsampleid.Focus();
                        txtsampleid.SelectAll();
                    }
                }

                else
                {
                    MessageBox.Show("NOT ALLOWED MORE THAN Sample Capacity TO ADD THIS OPERATION NO .....!");
                    txtqty_smple.Focus(); txtqty_smple.SelectAll();

                }
            }


            //if (ValidationSalary_SMPLE().Equals(true))
            //{
            //    Int32 _GetSmpleQty = 0;
            //    _GetSmpleQty = GetQtybySampleOnly();
            //    Int32 _vale = 0;
            //    _vale = Convert.ToInt32(txtqty_smple.Text.Trim()) + _GetSmpleQty;

            //    if (_vale <= 10)
            //    {
            //        objSalary.Datetime = DateTime.Now;
            //        objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
            //        objSalary.Productionid = 0;
            //        objSalary.Opno = Convert.ToInt32(txtopno_smple.Text.Trim());
            //        objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
            //        objSalary.Qty = Convert.ToInt32(txtqty_smple.Text.Trim());
            //        objSalary.Totalamt = (Convert.ToDecimal(txtqty_smple.Text.Trim()) * Convert.ToDecimal(txtrate_smple.Text.Trim()));
            //        objSalary.Regid = Common.UserID;
            //        objSalary.Lastupdatedate = DateTime.Now;
            //        objSalary.Pono = Convert.ToInt32(txtpono_sample.Text.ToString());
            //        objSalary.Rate = Convert.ToDecimal(txtrate_smple.Text.Trim());
            //        objSalary.Issample = true;
            //        try
            //        {
            //            balemp.INSERT_TRANSACTIONRATE("INSERT_TRANSACTIONRATE_SampleOnly", objSalary);
            //            Bind_SalaryListbyponoandempid_SMPLE(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
            //            MessageBox.Show("Data Enter Successfully..!");
            //            txtopno_smple.Text = "0";
            //            txtrate_smple.Text = "0";
            //            txtqty_smple.Text = "0";
            //            txtrate_smple.Text = "0";
            //            txtpono_sample.Focus(); txtpono_sample.SelectAll();
            //            INSERT_CAPACITY();

            //        }
            //        catch (Exception exp)
            //        {
            //            MessageBox.Show(exp.Message);
            //        }

            //    }
            //    else
            //    {


            //        if (CheckSampleCapacityApproval_Sum(_vale).Equals(true))
            //        {



            //            objSalary.Datetime = DateTime.Now;
            //            objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
            //            objSalary.Productionid = 0;
            //            objSalary.Opno = Convert.ToInt32(txtopno_smple.Text.Trim());
            //            objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
            //            objSalary.Qty = Convert.ToInt32(txtqty_smple.Text.Trim());
            //            objSalary.Totalamt = (Convert.ToDecimal(txtqty_smple.Text.Trim()) * Convert.ToDecimal(txtrate_smple.Text.Trim()));
            //            objSalary.Regid = Common.UserID;
            //            objSalary.Lastupdatedate = DateTime.Now;
            //            objSalary.Pono = Convert.ToInt32(txtpono_sample.Text.ToString());
            //            objSalary.Rate = Convert.ToDecimal(txtrate_smple.Text.Trim());
            //            objSalary.Issample = true;
            //            try
            //            {
            //                balemp.INSERT_TRANSACTIONRATE("INSERT_TRANSACTIONRATE_SampleOnly", objSalary);
            //                INSERT_CAPACITY(); 
            //                Bind_SalaryListbyponoandempid_SMPLE(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
            //                MessageBox.Show("Data Enter Successfully..!");
            //                txtopno_smple.Text = "0";
            //                txtrate_smple.Text = "0";
            //                txtqty_smple.Text = "0";
            //                txtrate_smple.Text = "0";
            //                txtpono_sample.Focus(); txtpono_sample.SelectAll();


            //            }
            //            catch (Exception exp)
            //            {
            //                MessageBox.Show(exp.Message);
            //            }

            //        }
            //        else
            //        {
            //            INSERT_CAPACITY();
            //            MessageBox.Show("DEAR " + Common.username + "  NOT ALLOWED TO MORE THAN 10 PCS EACH OPERATION WISE , PLEASE CONTACT AUTHORIZED PERSON TO INCREASE CAPACITY");
            //            txtopno_smple.Focus();
            //        }
            //    }
            //}


        }

        private void INSERT_CAPACITY()
        {
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();
            BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();
            dt = balemp.GetQtybySampleOnly("CheckOperationwiseponoEntry", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
            if (dt.Rows.Count == 0)
            {
                balemp.InsertSampleApproval("InsertSampleApproval", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()), Common.username);
            }

        }

        private void txtpono_sample_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtopno_smple.Focus();
            }
        }

        private void txtopno_smple_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //getoperationwiseempwisetotalpcs(Convert.ToInt32(txtempid.Text.Trim()), Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
                GetRatepowiseandoperationwise_Sample(Convert.ToInt32(txtpono_sample.Text.ToString()), Convert.ToInt32(txtopno_smple.Text.ToString()));

                txtsampleid.Focus();
                TXTCPSMPLE.Text = "0";
                txtttlsamplepcs.Text = "0";
                txtttlsamplepcs.Text = GetQtybySampleOnly().ToString();
                txtqty_smple.Text = "1";
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();
                dt = balemp.GetQtybySampleOnly("CheckSampleCapacityApproval11", Convert.ToInt32(txtpono_sample.Text.Trim()), Convert.ToInt32(txtopno_smple.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    TXTCPSMPLE.Text = Convert.ToString(dt.Rows[0]["capacity"].ToString());
                }

            }


        }

        private void txtqty_smple_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtrate_smple.Focus();
            }
        }

        private void txtrate_smple_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnadd_smple.Focus();
            }
        }

        private void btntrasaction_edit_Click(object sender, EventArgs e)
        {
            if (ValidationOperationWiseQtyAndCutQty_EDITMODE().Equals(true))
            {
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

                if (ValidationSalary_EDIT().Equals(true))
                {

                    objSalary.Transactiondate = Convert.ToDateTime(dtptransactiondate.Text.Trim());
                    objSalary.Opno = Convert.ToInt32(TXTOPNO_EDIT.Text.Trim());
                    objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                    objSalary.Qty = Convert.ToInt32(TXTQTY_EDIT.Text.Trim());
                    objSalary.Totalamt = Convert.ToDecimal(TXTRATE_EDIT.Text.Trim()) * Convert.ToInt32(TXTQTY_EDIT.Text.Trim());
                    objSalary.Regid = Common.UserID;
                    objSalary.Lastupdatedate = DateTime.Now;
                    objSalary.Pono = Convert.ToInt32(TXTPONO_EDIT.Text.ToString());
                    objSalary.Rate = Convert.ToDecimal(TXTRATE_EDIT.Text.Trim());
                    objSalary.Transactionid = Convert.ToInt32(LBLEDIT.Text.Trim());

                    try
                    {
                        balemp.updatetrasactiondetailsbyid("updatetrasactiondetailsbyid", objSalary);
                        Bind_SalaryListbyponoandempid(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                        MessageBox.Show("Data UPdate Successfully..!");
                        TXTOPNO_EDIT.Text = "0";
                        TXTRATE_EDIT.Text = "0";
                        TXTQTY_EDIT.Text = "0";
                        TXTRATE_EDIT.Text = "0";
                        TXTPONO_EDIT.Focus(); TXTPONO_EDIT.SelectAll();
                        pnledit_transaction.Visible = false;
                        LBLEDIT.Text = "0";
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("NOT ALLOWED MORE THAN CUT QTY TO ADD THIS OPERATION NO .....!");
                TXTQTY.Focus(); TXTQTY.SelectAll();

            }
        }

        private void dtptransactiondate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtempid.Focus();

            }

        }

        private void chkReapeat_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtempid_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtempid_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtpono_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtpono_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void txtopno_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtopno_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void TXTQTY_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void txtsampleid_Leave(object sender, EventArgs e)
        {

        }

        private void txtsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                dt = balemp.CheckSamplebysmpleid("CheckSamplebysmpleid", Convert.ToInt32(txtsampleid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    btnadd_smple.Focus();
                }
                else
                {
                    MessageBox.Show("SELECTED SAMPLE ID :" + txtsampleid.Text.Trim() + " DETAILS NOT FOUND...!", "sample exception", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtsampleid.Focus();
                    txtsampleid.SelectAll();
                }


            }
        }
    }
}
