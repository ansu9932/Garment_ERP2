using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace garment_erp2.EMT_DEPT
{
    public partial class emtweekclosing : Form
    {
        public emtweekclosing()
        {
            InitializeComponent();
        }

        private bool Validation_ClosingWeek()
        {
            bool flag = false;

            try
            {

                if (txtemtinvoiceno.Text.ToString().Trim() == "" || txtemtinvoiceno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required EMT Invoice!"); txtemtinvoiceno.Focus();
                }
                else if (rchemtinvoiceproof.Text.ToString().Trim() == "" || rchemtinvoiceproof.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required EMAIL PROOF!"); rchemtinvoiceproof.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private static String GETMONTHS(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 1:
                    name = "JAN";
                    break;
                case 2:
                    name = "FAB";
                    break;
                case 3:
                    name = "MARCH";
                    break;
                case 4:
                    name = "APR";
                    break;
                case 5:
                    name = "MAY";
                    break;
                case 6:
                    name = "JUN";
                    break;
                case 7:
                    name = "JULY";
                    break;
                case 8:
                    name = "AUG";
                    break;
                case 9:
                    name = "SEP";
                    break;
                case 10:
                    name = "OCT";
                    break;
                case 11:
                    name = "NOV";
                    break;
                case 12:
                    name = "DEC";
                    break;
                default:

                    break;
            }
            return name;
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //if (Validation_ClosingWeek().Equals(true))
            //{
            //    foreach (DataGridViewRow dr in gvemtstoregeqty.Rows)
            //    {
            //        App_Code.emtweekclosingitemlist weekitem = new garment_erp2.App_Code.emtweekclosingitemlist()
            //        {
            //            datetime = DateTime.Now,
            //            emtid = Convert.ToInt32(dr.Cells["emtid"].Value.ToString()),
            //            emtinvoiceno = txtemtinvoiceno.Text.Trim().ToUpper(),
            //            isactive = true,
            //            isapproved = true,
            //            regid = Common.UserID,
            //            totalqty = Convert.ToInt32(dr.Cells["BAL QTY"].Value.ToString()),
            //            stylename = dr.Cells["stylename"].Value.ToString(),
            //            storegecharge = 3,
            //            taskin = 1,
            //            taskout = 2,

            //        };
            //        context.emtweekclosingitemlists.InsertOnSubmit(weekitem);
            //        context.SubmitChanges();
            //    }
            //    MessageBox.Show("Week Closing Successfully");
            //    this.Close();
            //}\

            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            BO_MASTERCHART objm = new BO_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.getserviceprovidername("wkclosingstockauto");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    objm.Emtid = Convert.ToInt32(dt.Rows[i]["emtid"].ToString());
                    objm.Emtitemist = Convert.ToInt32(dt.Rows[i]["emtitemlist"].ToString());
                    objm.Balqty = Convert.ToInt32(dt.Rows[i]["balsizeqty"].ToString());
                    objm.Stylename = Convert.ToString(dt.Rows[i]["stylename"].ToString());
                    objm.RATIOQTY = Convert.ToInt32(dt.Rows[i]["ratioqty"].ToString());
                    objm.NOOFPACKQTY = Convert.ToInt32(dt.Rows[i]["noofpackqty"].ToString());
                    objm.PERPACKQTY = Convert.ToInt32(dt.Rows[i]["perpackqty"].ToString());
                    objm.Weekstatus = "UNPAID";
                    objm.Day = DateTime.Now.Day.ToString();
                    objm.Month = DateTime.Now.Month.ToString();
                    objm.Year = DateTime.Now.Year.ToString();
                    string _dayname = string.Empty;
                    string _monthname = string.Empty;
                    _monthname = GETMONTHS(DateTime.Now.Month.ToString());
                    string dateString = DateTime.Now.ToString("dd/mm/yyyy"); //"6/11/2007";
                    DateTime dateValue = Convert.ToDateTime(DateTime.Now); //"6/11/2007";;
                    _dayname = (dateValue.ToString("ddddd"));
                    objm.Monthname = _monthname.ToUpper();
                    objm.Dayname = _dayname.ToUpper();


                    try
                    {
                        balm.insert_emtweekclosingitemlist("insert_emtweekclosingitemlist", objm);

                    }
                    catch (Exception EXP)
                    {

                    }

                }
                //App_Code.emtweekclosingitemlist weekitem = new garment_erp2.App_Code.emtweekclosingitemlist()
                //        {
                //            datetime = DateTime.Now,
                //            emtid = Convert.ToInt32(dr.Cells["emtid"].Value.ToString()),
                //            emtinvoiceno = txtemtinvoiceno.Text.Trim().ToUpper(),
                //            isactive = true,
                //            isapproved = true,
                //            regid = Common.UserID,
                //            totalqty = Convert.ToInt32(dr.Cells["BAL QTY"].Value.ToString()),
                //            stylename = dr.Cells["stylename"].Value.ToString(),
                //            storegecharge = 3,
                //            taskin = 1,
                //            taskout = 2,

                //        };
                //context.emtweekclosingitemlists.InsertOnSubmit(weekitem);
                //context.SubmitChanges();
            }
        }

        private void emtweekclosing_Load(object sender, EventArgs e)
        {
            bind_EMTSTOCKLIST();
            bind_servicesprovier();
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_servicesprovier()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETPRODUCTNAMENAMELIST("getemtserviceprovidername");
            if (dt.Rows.Count > 0)
            {
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "serviceprovidername";
                comboBox1.ValueMember = "serviceproviderid";

            }
        }
        private void bind_EMTSTOCKLIST()
        {
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();

            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvemtstoregeqty.DataSource = dt;

            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("EMTSTOCKCHARTDETAILS");
            if (dt.Rows.Count > 0)
            {
                gvemtstoregeqty.DataSource = dt;
                dtsum = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETEMTDETAILSSUMX");
                txtstoregechartamt.Text = dtsum.Rows[0]["STOREGE VALUE"].ToString();
                txtinandoutchargeamt.Text = dtsum.Rows[0]["INANDOUTVALUE"].ToString();
                txttotalpcs.Text = dtsum.Rows[0]["BAL QTY"].ToString();

                Common.gridcolor2(gvemtstoregeqty);
            }
        }

        private void txtemtinvoiceno_LostFocus(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            dt = balmaster.CHECKEMTINVOICEEXIST("CHECKEMTINVOICEEXIST", txtemtinvoiceno.Text.ToString().Trim());
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Invoice Number Already Generated By " + dt.Rows[0]["approvedbywhom"].ToString() + " PLEASE CHECK DETAILS");
                txtemtinvoiceno.Focus();
            }
        }

        private void txtemtinvoiceno_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
