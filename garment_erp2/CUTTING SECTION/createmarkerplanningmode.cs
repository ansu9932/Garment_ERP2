using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.CUTTING_SECTION
{
    public partial class createmarkerplanningmode : Form
    {
        public createmarkerplanningmode()
        {
            InitializeComponent();
        }

        private void createmarkerplanningmode_Load(object sender, EventArgs e)
        {
            panel1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Enabled = true;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _cnt = 0;

            var getid = (from x in context.markercreateplannings
                         select x.markerid).Max();

            if (getid > 0)
            {
                _cnt = Convert.ToInt32(getid) + Convert.ToInt32(1);
                txtmarkerid.Text = _cnt.ToString();
            }
            else
            { txtmarkerid.Text = "1"; }

            panel1.Enabled = true;
            button2.Enabled = true;
            button1.Enabled = false;
            button3.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Closed Marker Planning?", "Alter?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                panel1.Enabled = false;
                button2.Enabled = false;
                button1.Enabled = true;
                button3.Enabled = false;

                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                markercreateplanning m = new markercreateplanning()
                {
                    datetime = DateTime.Now,
                    //plantype = comboBox1.Text.Trim(),
                    username = Common.Username1,
                    assumconsuption = decimal.Zero,

                };
                context.markercreateplannings.InsertOnSubmit(m);
                context.SubmitChanges();
                if (m.markerid > 0)
                {
                    createmarkerpoitemlist(Convert.ToInt32(txtmarkerid.Text));
                    App_Code.markerplanningmodelist m1 = new markerplanningmodelist()
                    {
                        datetime = DateTime.Now,
                        hitid = 0,
                        markerid = Convert.ToInt32(txtmarkerid.Text),
                        username = Common.Username1,

                    };
                    context.markerplanningmodelists.InsertOnSubmit(m1);
                    context.SubmitChanges();

                    //createmarkerpoitemlist_balqtynewplan(Convert.ToInt32(txtoldmarkerid.Text));
                }
            }
        }

        private void createmarkerpoitemlist(int p)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_commonstock("getmarkerplanningorder", p);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    markerhitwiseplanninglist m = new markerhitwiseplanninglist()
                    {
                        actualbalanceqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        balanceqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        color = dt.Rows[i]["color"].ToString(),
                        datetime = DateTime.Now,
                        inseam = (dt.Rows[i]["inseam"].ToString()),
                        isshortage = false,
                        markerid = p,
                        percentage = decimal.Zero,
                        pono = (dt.Rows[i]["pono"].ToString()),
                        size = (dt.Rows[i]["size"].ToString()),
                        totalcutqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        totalissuedfabric = decimal.Zero,
                        totalorderqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        username = Common.Username1,
                        waist = (dt.Rows[i]["waist"].ToString()),
 
                        //fabricshortage = "NO",
                    };
                    context.markerhitwiseplanninglists.InsertOnSubmit(m);
                    context.SubmitChanges();
                }
                MessageBox.Show("DATA ENTERED SUCCSSFULLY");
            }
        }
        private void createmarkerpoitemlist_balqtynewplan(int p)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETPACKINGLISTbyhitid("getallwaistbalaceqtybywaist_internalsection", p);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    markerhitwiseplanninglist m = new markerhitwiseplanninglist()
                    {
                        actualbalanceqty = Convert.ToInt32(dt.Rows[i]["balanceqty"].ToString()),
                        balanceqty = Convert.ToInt32(dt.Rows[i]["balanceqty"].ToString()),
                        color = "ALL COLOR",
                        datetime = DateTime.Now,
                        inseam = "",
                        isshortage = false,
                        markerid = Convert.ToInt32(txtmarkerid.Text),
                        percentage = decimal.Zero,
                        pono = (dt.Rows[i]["pono"].ToString()),
                        size = (dt.Rows[i]["waist"].ToString()),
                        totalcutqty = Convert.ToInt32(dt.Rows[i]["balanceqty"].ToString()),
                        totalissuedfabric = decimal.Zero,
                        totalorderqty = Convert.ToInt32(dt.Rows[i]["balanceqty"].ToString()),
                        username = Common.Username1,
                        waist = (dt.Rows[i]["waist"].ToString()),
                        //fabricshortage = "NO",
                    };
                    context.markerhitwiseplanninglists.InsertOnSubmit(m);
                    context.SubmitChanges();
                }
                MessageBox.Show("DATA ENTERED SUCCSSFULLY");
            }
        }
        private void createmarkerpoitemlist_INTERNALSECTION(int p)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETPACKINGLISTbyhitid("getmarkerplanningorder", p);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    markerhitwiseplanninglist m = new markerhitwiseplanninglist()
                    {
                        actualbalanceqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        balanceqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        color = "ALL COLOR",
                        datetime = DateTime.Now,
                        inseam = "",
                        isshortage = false,
                        markerid = p,
                        percentage = decimal.Zero,
                        pono = (dt.Rows[i]["pono"].ToString()),
                        size = "",
                        totalcutqty = Convert.ToInt32(dt.Rows[i]["totalcutqty"].ToString()),
                        totalissuedfabric = decimal.Zero,
                        totalorderqty = Convert.ToInt32(dt.Rows[i]["totalorderqty"].ToString()),
                        username = Common.Username1,
                        waist = (dt.Rows[i]["waist"].ToString()),
                        //fabricshortage = "NO",
                    };
                    context.markerhitwiseplanninglists.InsertOnSubmit(m);
                    context.SubmitChanges();
                }
                MessageBox.Show("DATA ENTERED SUCCSSFULLY");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //update marker id in breakdownsheet table 
            panel1.Enabled = true;
            button2.Enabled = true;
            button1.Enabled = false;
            button3.Enabled = true;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvposizesheet.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {
                    Int32 _hitid = Convert.ToInt32(dr1.Cells["hitid"].Value.ToString());

                    App_Code.markerplanningmodelist m = new markerplanningmodelist()
                    {
                        datetime = DateTime.Now,
                        hitid = _hitid,
                        markerid = Convert.ToInt32(txtmarkerid.Text),
                        username = Common.Username1,

                    };
                    context.markerplanningmodelists.InsertOnSubmit(m);
                    context.SubmitChanges();

                    var update = (from x in context.breakdownsheets
                                  where x.hitid == _hitid
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.breakdownsheet b in update)
                        {
                            b.markerid = Convert.ToInt32(txtmarkerid.Text);
                            b.markerstatus = "PLAN TO BE CUT";
                            context.SubmitChanges();
                        }
                    }

                    var update1 = (from x in context.poplandetails
                                   where x.hitid == _hitid
                                   select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.poplandetail b in update1)
                        {
                            b.markerid = Convert.ToInt32(txtmarkerid.Text);
                            b.postatus = "PLAN TO BE CUT";
                            context.SubmitChanges();
                        }
                    }
                }


            }
            MessageBox.Show("SELECTED ROW PLANNED TO BE CUT FABRIC UNDER THIS MARKER ID ");
            txtpo_marker.KeyDown += new KeyEventHandler(txtpo_marker_KeyDown);
        }

        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                if (txtpo_marker.Text != "")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;

                    DataTable dt1 = new DataTable();
                    dt1 = null;
                    gvposizesheet.DataSource = null;
                    dt = bal.IU_cuttingdept("maindetails_cutting", Convert.ToInt32(txtpo_marker.Text.Trim().ToString()));

                    if (dt.Rows.Count > 0)
                    {
                        gvposizesheet.DataSource = dt;
                        Common.gridcolor2(gvposizesheet);
                        gvposizesheet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        gvposizesheet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }


                    DataTable dt11 = new DataTable();
                    dt11 = null;
                    dataGridView1.DataSource = null;
                    dt11 = bal.SelectedPOAlreadyRaiseMarkerPlanning("SelectedPOAlreadyRaiseMarkerPlanning", Convert.ToString(txtpo_marker.Text.Trim().ToString()));


                    if (dt11.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt11;
                        Common.gridcolor2(dataGridView1);
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }
                }
            }

        }
    }
}
