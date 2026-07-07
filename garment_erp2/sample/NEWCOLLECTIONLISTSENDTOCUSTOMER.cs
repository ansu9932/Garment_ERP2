using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class NEWCOLLECTIONLISTSENDTOCUSTOMER : Form
    {
        public NEWCOLLECTIONLISTSENDTOCUSTOMER()
        {
            InitializeComponent();
        }

        private void NEWCOLLECTIONLISTSENDTOCUSTOMER_Load(object sender, EventArgs e)
        {
            BIND_GRIDLIST_SENDTOCUSTOMER();
        }

        private void BIND_GRIDLIST_SENDTOCUSTOMER()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns.Clear();

            dt = null; GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = dt;
            dt = bal.getnclistsendtocustomer("getnclistsendtocustomer");
            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = dt;
                Common.gridcolor2(GVNEWCOLLECTIONLISTSENDTOCUSTOMER);
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns.Add(btn);
            btn.HeaderText = "Details";
            btn.Text = "Click Me";
            btn.Name = "btnshowdetails";
            btn.UseColumnTextForButtonValue = true;



        }

        private void GVNEWCOLLECTIONLISTSENDTOCUSTOMER_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                GVSENDTOCUSTLIST.Columns.Clear();
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _ncid = 0;
                _ncid = Convert.ToInt32(GVNEWCOLLECTIONLISTSENDTOCUSTOMER["ncid", e.RowIndex].Value.ToString());
                PNLNCSENDTOCUS.Visible = true;
                //GETNCLISTSENDTOCUSTOMERBYNCID
                LBLNCID.Text = _ncid.ToString();
                bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null; GVSENDTOCUSTLIST.DataSource = dt;
                dt = bal.GETNCLISTSENDTOCUSTOMERBYNCID("GETNCLISTSENDTOCUSTOMERBYNCID", _ncid);
                GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    GVSENDTOCUSTLIST.DataSource = dt;
                    lblbrandname.Text = dt.Rows[0]["brandname"].ToString();
                    GVSENDTOCUSTLIST.Columns["brandname"].Visible = false;
                    GVSENDTOCUSTLIST.Columns["ncid"].Visible = false;
                    Common.gridcolor2(GVSENDTOCUSTLIST);
                }



            }
        }

        private void rbthandcarry_CheckedChanged(object sender, EventArgs e)
        {
            if (rbthandcarry.Checked == true) { lbltype.Text = "HAND CARRY BY WHOM ::"; }
            else if (rbtawbno.Checked == true) { lbltype.Text = "AWB NO ::"; }
        }

        private void rbtawbno_CheckedChanged(object sender, EventArgs e)
        {
            if (rbthandcarry.Checked == true) { lbltype.Text = "HAND CARRY BY WHOM ::"; }
            else if (rbtawbno.Checked == true) { lbltype.Text = "AWB NO ::"; }
        }

        private void btnsendtocustomer_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //SEND TO CUSTOMER UPDATE DATETIME AND BUYER EM REF

            //send cutting to buyer international


            if (GVSENDTOCUSTLIST.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVSENDTOCUSTLIST.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVSENDTOCUSTLIST.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    int rowID = int.Parse(GVSENDTOCUSTLIST.Rows[selectedIndex].Cells["ncitemid"].Value.ToString());


                    var updateawbo = (from x in context.fabricnewcollectionitemdetails
                                      where x.ncid == Convert.ToInt32(LBLNCID.Text)
                                      select x).ToList();
                    if (updateawbo.Count() > 0)
                    {
                        foreach (App_Code.fabricnewcollectionitemdetail item in updateawbo)
                        {
                            item.buyeremref = txtbuyeremref.Text.Trim();
                            item.cuttingstatus = "SEND TO CUSTOMER";
                            item.sendingdatetime = DateTime.Now;
                            item.awbno = txttype.Text.Trim();
                            context.SubmitChanges();
                        }

                    }
                }

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null; GVSENDTOCUSTLIST.DataSource = dt;
                dt = bal.GETNCLISTSENDTOCUSTOMERBYNCID("UPDATEPROCESSSTATUSBYNCID", Convert.ToInt32(LBLNCID.Text));
                
                
                MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                BIND_GRIDLIST_SENDTOCUSTOMER();
                PNLNCSENDTOCUS.Visible = false;

            }

        }

        private void BTNEXIT_Click(object sender, EventArgs e)
        {
            PNLNCSENDTOCUS.Visible = false; 
        }
    }
}
