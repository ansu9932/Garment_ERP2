using garment_erp2.App_Code;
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
    public partial class ROLLBACKFROMPRODUCTIONLINE : Form
    {
        decimal _rollbackqty11 = decimal.Zero;
        public ROLLBACKFROMPRODUCTIONLINE()
        {
            InitializeComponent();
        }

        private void ROLLBACKFROMPRODUCTIONLINE_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void txtrollbackfromcuttingsection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                DataTable dt = new DataTable();
                BAL_Add_Febric balfab = new BAL_Add_Febric();
                BO_Add_Fabric objfeb = new BO_Add_Fabric();

                BAL_booking bal1 = new BAL_booking();
                ////codexprint
                dt = null;
                dt = bal1.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtrollbackfromcuttingsection.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    objfeb.CodexRollback = Convert.ToInt32(dt.Rows[0]["codex"].ToString());
                    objfeb.Isactive = true;
                    objfeb.Isrollback = false;
                    //objfeb.Rollbackqty = Convert.ToDecimal(dt.Rows[0][1].ToString());
                    //objfeb.Balanceqty = Convert.ToDecimal(dt.Rows[0]["QTY"].ToString()) - Convert.ToDecimal(dt.Rows[0][1].ToString());
                    objfeb.Regid = Common.UserID;
                    objfeb.Date = DateTime.Now;

                    try
                    {
                        balfab.insert_rollbackfabric("insert_rollbackfabric", objfeb);

                        getrollbackdetailsbyrollwise();


                        txtrollbackfromcuttingsection.Text = ""; txtrollbackfromcuttingsection.Focus();

                    }
                    catch (Exception exp) { MessageBox.Show(exp.Message); }

                }
                else
                {
                    MessageBox.Show("DETAILS NOT FOUND,PLEASE CHECK PACKING LIST DETAILS");
                    txtrollbackfromcuttingsection.Focus();
                }
                // now do enter it into the database...
            }
        }
        private void balancestockmanage(Int32 _lpono, string _etfno, string _color)
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt2 = new DataTable();
            DataTable dt1 = new DataTable();

            dt2 = balfb.updatephysicalqtyupload11("updatephysicalqtyupload11", _etfno, _color, Convert.ToInt32(_lpono));
            if (dt2.Rows.Count > 0)
            {
                //get reserve qty per lpono,etfno,color
                dt1 = balfb.finalqtyupdatestock("finalqtyupdatestock", _etfno, _color, Convert.ToInt32(_lpono));
                if (dt1.Rows[0][0].ToString() != "")
                {
                    balfb.updatephysicalqtyupload1("updatephysicalqtyupload1", Convert.ToInt32(dt2.Rows[0][0].ToString()), Convert.ToDecimal(dt1.Rows[0][0].ToString()));
                }
            }

        }
        public void Manage_HistryReport_TEMP_ROLLBACK(string lpono, string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {

            //txtbomtowhomfacy
            App_Code.erpdbDataContext context = new erpdbDataContext();
            temp_fabricetfhistryreport TEMP = new temp_fabricetfhistryreport()
            {
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                color = color.Trim().ToString(),
                etfno = etfno.Trim().ToString(),
                factoryname = _FCYNAME,
                inhouseqty = _issuedqty.ToString(),
                pono = _pono,
                //lpono = txtlpono_bom.Text.Trim(),
                regid = Common.UserID,
                creaditfactoryname = Common.Factoryname,

            };
            context.temp_fabricetfhistryreports.InsertOnSubmit(TEMP);
            context.SubmitChanges();
        }
        private void btnrollbackqty_Click(object sender, EventArgs e)
        {


            foreach (DataGridViewRow dr in gvrollbackstock.Rows)
            {

                Int32 _codex = 0;
                _codex = Convert.ToInt32(dr.Cells["codex"].Value.ToString());

                updaterollissuedqty("updaterollissuedqty", Convert.ToDecimal(dr.Cells[1].Value.ToString()), (Convert.ToDecimal(dr.Cells["receivedqty"].Value.ToString()) - Convert.ToDecimal(dr.Cells[1].Value.ToString())), _codex);

            }
            getrollbackdetailssummary();
        }

        private void getrollbackdetailssummary()
        {
            DataTable dt = new DataTable();
            BAL_Add_Febric balfab = new BAL_Add_Febric();
            gvitemwisesummary.DataSource = dt;
            dt = balfab.getrollbacklistbyuserid("getrollbackdetailsbyuser", Common.UserID);
            if (dt.Rows.Count > 0)
            { gvitemwisesummary.DataSource = dt; Common.gridcolor2(gvitemwisesummary); }

        }
        private void updaterollissuedqty(string _mode, decimal _rollbackqty, decimal _balanceqty, Int32 _codex)
        {
            DataTable dt = new DataTable();
            BAL_Add_Febric balfab = new BAL_Add_Febric();
            balfab.updaterollissuedqty("updaterollissuedqty", _rollbackqty, _balanceqty, _codex);

        }

        private void getrollbackdetailsbyrollwise()
        {
            DataTable dt = new DataTable();
            BAL_Add_Febric balfab = new BAL_Add_Febric();
            gvrollbackstock.DataSource = dt;
            dt = balfab.getrollbacklistbyuserid("getrollbackdetailsbyrollwise", Common.UserID);
            if (dt.Rows.Count > 0)
            { gvrollbackstock.DataSource = dt; Common.gridcolor2(gvrollbackstock); }

        }

        private void btnsaveandclosed_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("ARE YOU SURE ROLL BACK QTY IS CORRECT..?", "ROLL BACK FROM CUTTING SECTION ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                foreach (DataGridViewRow dr1 in gvitemwisesummary.Rows)
                {
                    Manage_HistryReport_TEMP_ROLLBACK(dr1.Cells["LPONO"].Value.ToString(), dr1.Cells["ETFNO"].Value.ToString(), dr1.Cells["COLOR"].Value.ToString(), Convert.ToDecimal(dr1.Cells["rollbackqty"].Value.ToString()), dr1.Cells["PONO"].Value.ToString(), Common.Factoryname);
                    //Manage_HistryReport_BACK(_ETFBACK, _COLBACK, Convert.ToDecimal(_BACKQTY), textBox8.Text.Trim(), "EURO");
                    balancestockmanage(Convert.ToInt32(dr1.Cells["LPONO"].Value.ToString()), dr1.Cells["ETFNO"].Value.ToString(), dr1.Cells["COLOR"].Value.ToString());


                }

                MessageBox.Show("STOCK UPDATE SUCCESSFULLY", "BACK TO EURO STOCK ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
