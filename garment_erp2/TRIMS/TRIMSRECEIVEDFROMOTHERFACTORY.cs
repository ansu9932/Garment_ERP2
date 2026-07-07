using garment_erp2.App_Code;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class TRIMSRECEIVEDFROMOTHERFACTORY : Form
    {
        public TRIMSRECEIVEDFROMOTHERFACTORY()
        {
            InitializeComponent();
        }
        private void Manage_Trims_FACTORYTOFACTORY(Int32 _GRVITEMID, decimal _ISSUEDQTY)
        {
            erpdbDataContext context = new erpdbDataContext();

            string _type = "";


            trimsdonumberitemdetail t = new trimsdonumberitemdetail()
            {
                drivername = txtdrivername.Text.Trim().ToUpper(),
                fromfactoryname = txtfactoryname.Text.Trim().ToUpper(),
                isactive = true,
                pono = TXTPONO.Text.Trim(),
                qty = Convert.ToDecimal(_ISSUEDQTY),
                regid = Common.UserID,
                waytype = _type,
                tofactoryname = Common.Factoryname,
                grvitemid = _GRVITEMID,
                trimsdono = 0,
                datetime = DateTime.Now,
                isjoborder = false,
            };
            context.trimsdonumberitemdetails.InsertOnSubmit(t);
            context.SubmitChanges();


        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            if (DialogResult.Yes == MessageBox.Show("You want to Roll Back Qty From Other Factory ?", "Roll Back Qty ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                //if (Validation_PurchaseTrims().Equals(true))
                //if (Validation_TrimsIssued().Equals(true))
                {
                    foreach (DataGridViewRow dr in gvtrimsbom.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            Int32 __grvitemid = 0;
                            decimal _receivedqty = decimal.Zero;
                            string _unitinqty = string.Empty;
                            string _status = string.Empty;
                            string _itemname = string.Empty;
                            string _ref = string.Empty;
                            string _baseunit = string.Empty;
                            Int32 _value = 0;

                            decimal _reserveqt = decimal.Zero;

                            __grvitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value);

                            DataTable dt2 = new DataTable();
                            gvtrimsbom.DataSource = null;
                            BAL_booking bal = new BAL_booking();

                            _receivedqty = Convert.ToDecimal(dr.Cells[1].Value);

                            bal.UpdateReceivedQty("UpdateReceivedQty", _receivedqty, __grvitemid);
                            Manage_Trims_FACTORYTOFACTORY(__grvitemid, _receivedqty);
                            //ETMHISTRY_ISSUED(_receivedqty, Common.Factoryname, Convert.ToInt32(dr.Cells["bomitemid"].Value), (dr.Cells["lpono"].Value.ToString()));

                        }
                    }
                    MessageBox.Show("SELECTED ITEM Received  UNDER MENTIONED PO");

                }
            }
        }

        public string GetFactoryname()
        {
            string _lpono = string.Empty;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.generatepos
                          where x.pono == TXTPONO.Text.Trim()
                          select new
                          {
                              x.pono
                          }).ToList();
            if (getall.Count() > 0)
            {
                _lpono = getall[0].pono.Trim();
            }
            return _lpono;
        }
        private void ETMHISTRY_ISSUED(decimal _balanceqty, string __FCYNAME, Int32 _bomitemid, string _lpono)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            App_Code.temp_trimshistryreport tm = new temp_trimshistryreport()
            {
                inhouseqty = _balanceqty.ToString(),
                factoryname = GetFactoryname(),
                issuedqty = "-",
                pono = TXTPONO.Text.Trim().ToUpper(),
                lpono = _lpono.Trim(),
                regid = Common.UserID,
                bomitemid = _bomitemid,
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),

            };
            context.temp_trimshistryreports.InsertOnSubmit(tm);
            context.SubmitChanges();
        }




        private void gvtrimsbom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvtrimsbom.IsCurrentCellDirty)
            {
                gvtrimsbom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt2 = new DataTable();
                gvtrimsbom.DataSource = null;
                BAL_booking bal = new BAL_booking();

                dt2 = bal.IU_cuttingdept_pocontrolchart("GETPOWISETRIMSDETAILS", TXTPONO.Text.Trim());
                if (dt2.Rows.Count > 0)
                {
                    gvtrimsbom.DataSource = dt2;

                    gvtrimsbom.EnableHeadersVisualStyles = false;
                    Common.gridcolor1(gvtrimsbom);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GENERATEDONUMBER();
        }
        public void GENERATEDONUMBER()
        {
            erpdbDataContext context = new erpdbDataContext();
            //do number generated

            trimsdonumber d = new trimsdonumber()
            {
                date = DateTime.Now.ToString("dd/MMM/yyyy"),
                regid = Common.UserID,
                remark = txtremark.Text.Trim().ToUpper(),
                senderfactoryname = txtfactoryname.Text.ToUpper(),

            };
            context.trimsdonumbers.InsertOnSubmit(d);
            context.SubmitChanges();
            if (d.trimsdono > 0)
            {
                var update = (from x in context.trimsdonumberitemdetails
                              where x.trimsdono == 0 && x.regid == Common.UserID
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (trimsdonumberitemdetail ts in update)
                    {
                        ts.trimsdono = d.trimsdono;
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show(d.trimsdono + "  DO NUMBER GENERATED", "DO NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
