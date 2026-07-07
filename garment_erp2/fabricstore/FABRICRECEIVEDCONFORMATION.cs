using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabricstore
{
    public partial class FABRICRECEIVEDCONFORMATION : Form
    {
        Int32 _LPONO = 0;
        public FABRICRECEIVEDCONFORMATION()
        {
            InitializeComponent();
        }

        private void TXTPONO_RXC_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_sentrolllist();
                bind_PackingList();
            }
        }

        private void bind_sentrolllist()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null; GVSUMMARY.Columns.Clear();
            dt = bal.getallrollpowisebyfbdonumber("getallrollpowisebyfbdonumber", TXTPONO_RXC.Text.Trim());
            GVSUMMARY.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                GVSUMMARY.DataSource = dt;
                Common.gridcolor2(GVSUMMARY);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                GVSUMMARY.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;


            }
            
        }


        private void bind_PackingList()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null; dataGridView1.Columns.Clear();
            dt = bal.getallrollpowisebyfbdonumber("getallrollpowisebyfbdonumber1111", TXTPONO_RXC.Text.Trim());
            dataGridView1.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);


            }

        }

        private void gvrollsentlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrollsentlist.IsCurrentCellDirty)
            {
                gvrollsentlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnmasterSearch_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollsentlist.Rows)
            {

                dr.Cells[0].Value = true;

            }

        }

        private void btnreceived_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollsentlist.Rows)
            {

                if (Common.Factoryname == "INDIA")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    bal.getallrollpowise1("updatereceivedstatus_INDIA", dr.Cells["codex"].Value.ToString(), "");

                }
                if (Common.Factoryname == "EURO")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    bal.getallrollpowise1("updatereceivedstatus_EURO", dr.Cells["codex"].Value.ToString(), "");

                }
                else
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    bal.getallrollpowise1("updatereceivedstatus", dr.Cells["codex"].Value.ToString(), "");

                }

            }
            INSERT_INWORDENTRY();
            bind_sentrolllist(); PNLVERIFICATION.Visible = false;
            MessageBox.Show("FABRIC RECEIVED SUCCESSFULLY");

        }

        private void INSERT_INWORDENTRY()
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();


            App_Code.temp_fabricetfhistryreport fm = new garment_erp2.App_Code.temp_fabricetfhistryreport()
            {

                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                color = TXTCOLOR_VERFICATION.Text.Trim(),
                etfno = TXTETFNO_VERFICATION.Text.Trim(),
                factoryname = Common.Factoryname,
                issuedqty = "0",
                lpono = TXTLPONO_VERIFICATION.Text.Trim(),
                pono = TXTPONO_VERIFICATION.Text,
                regid = Common.UserID,
                inhouseqty = TXTQTY_VERIFICATION.Text.Trim(),
                creaditfactoryname = TXTCREADIT_VERIFICATION.Text.Trim(),
                debitfactoryname = TXTDEBITFROM_VERIFICATION.Text.Trim(),


            };
            CONTEXT.temp_fabricetfhistryreports.InsertOnSubmit(fm);
            CONTEXT.SubmitChanges();
        }

        private void GVSUMMARY_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVSUMMARY.IsCurrentCellDirty)
            {
                GVSUMMARY.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollsentlist.Rows)
            {

                dr.Cells[0].Value = false;

            }

        }

        private void FABRICRECEIVEDCONFORMATION_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvrollsentlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void GVSUMMARY_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVSUMMARY.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                TXTPONO_VERIFICATION.Text = (GVSUMMARY["pono", e.RowIndex].Value.ToString());
                TXTLPONO_VERIFICATION.Text = (GVSUMMARY["Lpono", e.RowIndex].Value.ToString());
                TXTETFNO_VERFICATION.Text = (GVSUMMARY["ETFNO", e.RowIndex].Value.ToString());
                TXTCOLOR_VERFICATION.Text = (GVSUMMARY["COLOR", e.RowIndex].Value.ToString());
                TXTDEBITFROM_VERIFICATION.Text = "EURO";
                TXTCREADIT_VERIFICATION.Text = Common.Factoryname;
                TXTISSUEDBY_VERIFICATION.Text = (GVSUMMARY["USERNAME", e.RowIndex].Value.ToString());
                TXTCREADITBY_VERIFICATION.Text = Common.Username1;
                TXTQTY_VERIFICATION.Text = (GVSUMMARY["ISSUEDQTY", e.RowIndex].Value.ToString());


                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dt = bal.getallrollpowise1byfbdonumber("getallrollpowise1byfbdonumber", TXTPONO_VERIFICATION.Text.Trim(), TXTETFNO_VERFICATION.Text.Trim(), TXTCOLOR_VERFICATION.Text.Trim(), TXTLPONO_VERIFICATION.Text.Trim(), TXTPONO_RXC.Text.Trim());
                gvrollsentlist.DataSource = dt;
                Common.gridcolor2(gvrollsentlist); PNLVERIFICATION.Visible = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PNLVERIFICATION.Visible = false;
        }

        private void gvrollsentlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            bal.UpdateReceiverFcybyfbdonumber("UpdateReceiverFcybyfbdonumber", Convert.ToInt32(TXTPONO_RXC.Text.Trim()), button3.Text.Trim());
            MessageBox.Show("UPDATED");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            bal.UpdateReceiverFcybyfbdonumber("UpdateReceiverFcybyfbdonumber", Convert.ToInt32(TXTPONO_RXC.Text.Trim()), button4.Text.Trim());
            MessageBox.Show("UPDATED");

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want Update SELECTED ROW'S RECORD FROM Issued Vc. ?", "Update PO No RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (dataGridView1.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < dataGridView1.SelectedRows.Count; k++)
                    {
                        int selectedIndex = dataGridView1.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(dataGridView1.Rows[selectedIndex].Cells["poissuedid"].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();
                        dt = bal.Updateponobypoissuedid("Updateponobypoissuedid", rowID,_txtUpdatePONO.Text.Trim());

                    }
                    MessageBox.Show("selected row Updated list");
                    //button11.PerformClick();
                }
            }
        }
    }
}
