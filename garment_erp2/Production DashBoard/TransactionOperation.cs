using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Production_DashBoard
{
    public partial class TransactionOperation : Form
    {
        public TransactionOperation()
        {
            InitializeComponent();
        }
        public void retriveimage_db1(Int32 _empid)
        {
            pbemp.Image = null;
            System.IO.MemoryStream stream = new System.IO.MemoryStream();
            stream = Common.GetEmployeeImage(_empid);
            if (Convert.ToInt32(stream.Length) > 0)
            {
                pbemp.Image = Image.FromStream(stream);
            }
        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                txtempname.Text = "";
                retriveimage_db1(Convert.ToInt32(txtempid.Text));

                //dt = balemp.GetEmployeeDetailsbyempid1("GetEmployeeDetailsbyempid1", Convert.ToInt32(txtempid.Text.Trim()));
                dt = balemp.GetEmployeeDetailsbyempid1_fCYID("GetEmployeeDetailsbyempid1", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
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
                dt1 = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempidONLYtARGETqTY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0), Common.factoryid);
                if (dt1.Rows.Count > 0)
                {
                    gvoperationwisesalary.DataSource = dt1;
                    Common.gridcolor2(gvoperationwisesalary);

                }


            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            LBLPRODCUTNAME.Text = "-";
            if (e.KeyCode == Keys.Enter)
            {
                if (txtpono.Text != "")
                {


                    bal_add_employee balemp = new bal_add_employee();
                    DataTable dt = new DataTable();
                    dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dt.Rows.Count > 0)
                    {
                        txtcutqty.Text = dt.Rows[0][0].ToString();
                        LBLPRODCUTNAME.Text = dt.Rows[0][1].ToString();
                    }
                    txtopno.Text = "0";
                    txtopno.Focus();
                    txtopno.SelectAll();
                }
            }
        }


        private void getoperationwiseempwisetotalpcs(Int32 _empid, Int32 _pono, Int32 _opno)
        {
            txtoperationwisettlsum.Text = "0";
            LBLBALQTY.Text = "0";
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();
            dt = balemp.operationemployeewisesumm("operationemployeewisesumm111", _empid, _pono, _opno);
            if (dt.Rows[0][0].ToString() != "")
            {
                txtoperationwisettlsum.Text = dt.Rows[0][0].ToString();
                LBLBALQTY.Text = Convert.ToString(Convert.ToInt32(txtcutqty.Text) - Convert.ToInt32(txtoperationwisettlsum.Text));
            }
        }
        public void GetRatepowiseandoperationwise(Int32 _pono, Int32 _opno)
        {

            txtrate.Text = "0";
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            {
                dt = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwise111", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                if (dt.Rows.Count > 0)
                {
                    dt1 = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwiseisauthantication111", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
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

                        dt1 = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwiseisauthantication1111", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                        if (dt1.Rows.Count > 0)
                        {

                            txtrate.Text = dt1.Rows[0][0].ToString();
                            TXTQTY.Focus();
                            TXTQTY.SelectAll();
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

        private void txtopno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getoperationwiseempwisetotalpcs(Convert.ToInt32(txtempid.Text.Trim()), Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32(txtopno.Text.Trim()));
                GetRatepowiseandoperationwise(Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()));
                TXTQTY.Focus();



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

        private void Bind_SalaryListbyponoandempid(Int32 _pono, Int32 _empid, Int32 opno)
        {
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            bal_add_employee balemp = new bal_add_employee();
            gvoperationwisesalary.DataSource = dt;
            //dt = balemp.Bind_SalaryListbyponoandempid("Bind_SalaryListbyponoandempidONLY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0));
            dt = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempidONLYtARGETqTY", Convert.ToInt32(0), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(0), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                dtsum = balemp.Bind_SalaryListbyponoandempid_Fcy("Bind_SalaryListbyponoandempid_sum1111", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtempid.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()), Common.factoryid);

                txtpcs.Text = dtsum.Rows[0][0].ToString();
                //txtoperationwisesalary.Text = dtsum.Rows[0][1].ToString();
                txtpreparebywhome.Text = Common.username1;

                gvoperationwisesalary.DataSource = dt;
                Common.gridcolor2(gvoperationwisesalary);
                gvoperationwisesalary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvoperationwisesalary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }


        private void TXTQTY_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Convert.ToInt32(txtopno.Text.Trim()) > 0)
                {
                    if (ValidationOperationWiseQtyAndCutQty().Equals(true))
                    {
                        bal_add_employee balemp = new bal_add_employee();
                        DataTable dt = new DataTable();
                        BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

                        DataTable dt1 = new DataTable();
                        dt1 = balemp.GetRatepowiseandoperationwise_Fcyid("GetRatepowiseandoperationwiseisauthantication111", Convert.ToInt32(txtpono.Text.ToString()), Convert.ToInt32(txtopno.Text.ToString()), Common.factoryid);
                        if (dt1.Rows.Count > 0)
                        {
                            objSalary.Datetime = DateTime.Now;
                            objSalary.Productiondate = Convert.ToDateTime(dtptransactiondate.Text).ToString("dd/MMMM/yyyy");
                            objSalary.Productionid = 0;
                            objSalary.Opno = Convert.ToInt32(txtopno.Text.Trim());
                            objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                            objSalary.Targetqty = Convert.ToInt32(txtrate.Text.Trim());
                            objSalary.Achieveqty = Convert.ToInt32(TXTQTY.Text.Trim());
                            objSalary.Regid = Common.UserID;
                            objSalary.Lastupdatedate = DateTime.Now;
                            objSalary.Pono = Convert.ToInt32(txtpono.Text.ToString());
                            objSalary.Factoryid = Common.factoryid;

                            DateTime _startingtime;
                            string _DateSalary = string.Empty;
                            _DateSalary = Convert.ToDateTime(dtptransactiondate.Text).ToString("dd/MMMM/yyyy");
                            _startingtime = Convert.ToDateTime(_DateSalary).AddHours(Convert.ToDouble(_txtstarting_H.Text.Trim())).AddMinutes(Convert.ToDouble(_txtstarting_M.Text.Trim()));


                            DateTime _endingtime;
                            string _DateSalary1 = string.Empty;
                            _DateSalary1 = Convert.ToDateTime(dtptransactiondate.Text).ToString("dd/MMMM/yyyy");
                            _endingtime = Convert.ToDateTime(_DateSalary1).AddHours(Convert.ToDouble(_txtendingH.Text.Trim())).AddMinutes(Convert.ToDouble(_txtEndingM.Text.Trim()));

                            try
                            {
                                balemp.Insert_TransactionTargetqty("Insert_TransactionTargetqty", objSalary, _startingtime, _endingtime);
                                Bind_SalaryListbyponoandempid(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                                MessageBox.Show("Data Enter Successfully..!");
                                txtopno.Text = "0";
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
                            objSalary.Productiondate = DateTime.Now.ToString("dd/MMMM/yyyy");
                            objSalary.Productionid = 0;
                            objSalary.Opno = Convert.ToInt32(txtopno.Text.Trim());
                            objSalary.Emtid = Convert.ToInt32(txtempid.Text.Trim());
                            objSalary.Targetqty = Convert.ToDecimal(txtrate.Text.Trim());
                            objSalary.Achieveqty = Convert.ToDecimal(TXTQTY.Text.Trim());
                            objSalary.Regid = Common.UserID;
                            objSalary.Lastupdatedate = DateTime.Now;
                            objSalary.Pono = Convert.ToInt32(txtpono.Text.ToString());
                            objSalary.Factoryid = Common.factoryid;

                            DateTime _startingtime;
                            string _DateSalary = string.Empty;
                            _DateSalary = Convert.ToDateTime(dtptransactiondate.Text).ToString("dd/MMMM/yyyy");
                            _startingtime = Convert.ToDateTime(_DateSalary).AddHours(Convert.ToDouble(_txtstarting_H.Text.Trim())).AddMinutes(Convert.ToDouble(_txtstarting_M.Text.Trim()));


                            DateTime _endingtime;
                            string _DateSalary1 = string.Empty;
                            _DateSalary1 = Convert.ToDateTime(dtptransactiondate.Text).ToString("dd/MMMM/yyyy");
                            _endingtime = Convert.ToDateTime(_DateSalary1).AddHours(Convert.ToDouble(_txtendingH.Text.Trim())).AddMinutes(Convert.ToDouble(_txtEndingM.Text.Trim()));

                            try
                            {
                                balemp.Insert_TransactionTargetqty("Insert_TransactionTargetqty", objSalary, _startingtime, _endingtime);
                                Bind_SalaryListbyponoandempid(objSalary.Pono, Convert.ToInt32(objSalary.Emtid), Convert.ToInt32(objSalary.Opno));
                                MessageBox.Show("Data Enter Successfully..!");
                                txtopno.Text = "0";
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
                    else
                    {
                        MessageBox.Show("NOT ALLOWED MORE THAN CUT QTY TO ADD THIS OPERATION NO .....!");
                        TXTQTY.Focus(); TXTQTY.SelectAll();

                    }
                }
            }
        }
        public void BindProductiondate()
        {
            //bal_add_employee balemp = new bal_add_employee();
            //DataTable dt = new DataTable();
            //dt = balemp.BindProductiondate("BindProductiondate");
            //if (dt.Rows.Count > 0)
            //{
            //    comboBox1.DataSource = dt;
            //    comboBox1.DisplayMember = "productiondate";
            //    comboBox1.ValueMember = "productiondate";
            //}


        }
        private void TransactionOperation_Load(object sender, EventArgs e)
        {
            //btnEndingTime.Enabled = false;
            //BindProductiondate();

        }

        private void btnsave_Click(object sender, EventArgs e)
        {

        }

        private void btnStartingTime_Click(object sender, EventArgs e)
        {
            //btnEndingTime.Enabled = true;
            //btnStartingTime.Enabled = false;

            //txtempid.Enabled = true;
            //txtopno.Enabled = true;
            //TXTQTY.Enabled = true;
            //txtpono.Enabled = true;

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
                        bal.deleterecordproductionrate("deleterecordproductionrate1", rowID);
                        gvoperationwisesalary.DataSource = null;

                    }
                    MessageBox.Show("selected row deleted from list");
                    Bind_SalaryListbyponoandempid(Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32(txtempid.Text.Trim()), Convert.ToInt32(txtopno.Text.Trim()));
                    txtpono.Focus(); txtpono.SelectAll();
                    //button11.PerformClick();
                }
            }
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

                }
            }
        }
    }
}
