using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.Admin
{
    public partial class Fabric_Availabel : Form
    {
        DataTable dtmain = new DataTable();
        public string _E = string.Empty;
        public string _C = string.Empty;
        public string _mode = string.Empty;
        DataTable dtmerg = new DataTable();
        DataTable dtmerg1 = new DataTable();
        public Fabric_Availabel()
        {
            InitializeComponent();
        }
        private void BIND_FACTORYTOTALFABVALUE()
        {

            dataGridView1.DataSource = null;
            DataTable dt = new DataTable();
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();
            dt = BALFAB.TOTALFABVALUE("FACTORYWISETOTALFABVALUE");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;

                Common.gridcolor2(dataGridView1);
            }

        }

        private void Fabric_Availabel_Load(object sender, EventArgs e)
        {
            txtetfno.Enabled = false;
            txtcolor.Enabled = false;
            tabControl1.Font = new Font("Verdana", 8);
            tabControl1.BackColor = Color.White;
            tabControl1.ForeColor = Color.Black;
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.Appearance = TabAppearance.FlatButtons;
            if (_mode == "ITEM")
            {
                chkcolor.Checked = true;
                chketfno.Checked = true;
                txtcolor.Text = _C.Trim();
                txtetfno.Text = _E.Trim();
                btnDelete.PerformClick();

            }
            BIND_FACTORYTOTALFABVALUE();
            //bind_availablestock();
        }

        private void bind_availablestock()
        {
            chkcolor.Checked = false;
            chketfno.Checked = false;
            txtetfno.Text = ""; txtcolor.Text = "";

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtall = new DataTable();
            dtall = bal.IU_fabricdetails1("Availableqty");
            DataTable dtmain1 = new DataTable();
            for (int j = 0; j < dtall.Rows.Count; j++)
            {

                string _etfno = string.Empty;
                string _color = string.Empty;
                _etfno = dtall.Rows[j]["etfno"].ToString();
                _color = dtall.Rows[j]["color"].ToString();

                dt = bal.SUMMARYREPORT("availabelqty11111", _etfno.Trim(), _color.Trim());
                //dt = bal.SUMMARYREPORT("availabelqty11111", _etfno.Trim(), _color.Trim());


                dtmain1.Merge(dt);

            }
            if (dtmain1.Rows.Count > 0)
            {
                gvavailablestock.DataSource = dtmain1;
                dtmain = dtmain1;

                Common.gridcolor1(gvavailablestock);
                //datagridcolor(gvavailablestock);

            }
        }
        public void SUMMARYREPORT()
        {
            //GVSUMMARYPHYSICAL

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_cuttingdept_pocontrolchart1("totallpowiseqty", txtetfno.Text.Trim(), txtcolor.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                decimal _ttlusd = decimal.Zero;

                GVSUMMARYPHYSICAL.DataSource = null;
                GVSUMMARYPHYSICAL.DataSource = dt;
                for (int i1 = 0; i1 < dt.Rows.Count; i1++)
                {
                    if (dt.Rows[i1]["$TTLAMT"].ToString() != "")
                    {
                        _ttlusd = _ttlusd + Convert.ToDecimal(dt.Rows[i1]["$TTLAMT"].ToString());
                    }
                }
                //DataRow dr = dt.NewRow();
                //dr[dt.Rows.Count] = decimal.Round(_ttlusd).ToString();
                //dt.Rows.Add(dr);
                GVSUMMARYPHYSICAL.DataSource = dt;
                Common.gridcolor1(GVSUMMARYPHYSICAL);


            }
        }
        public void SUMMARYREPORT_RESERVEQTY()
        {

            //GVSUMMARYRESERVEQTY

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_cuttingdept_pocontrolchart1("totallpowiseqty_RESERVEQTY", txtetfno.Text.Trim(), txtcolor.Text.Trim());
            //dt = bal.IU_cuttingdept11("totallpowiseqty_RESERVEQTY");
            if (dt.Rows.Count > 0)
            {
                GVSUMMARYRESERVEQTY.DataSource = null;
                GVSUMMARYRESERVEQTY.DataSource = dt;
                //datagridcolor(GVSUMMARYRESERVEQTY);
                Common.gridcolor1(GVSUMMARYRESERVEQTY);


            }
        }
        public void fabricflowchart(string etfno, string color)
        {

            DataColumn dc = new DataColumn("DATE", typeof(string));
            DataColumn dc1 = new DataColumn("EX-FACTORYDATE", typeof(string));
            DataColumn dc2 = new DataColumn("ETFNO", typeof(string));
            DataColumn dc3 = new DataColumn("COLOR", typeof(string));
            DataColumn dc4 = new DataColumn("PHYSICAL STOCK", typeof(string));
            DataColumn dc5 = new DataColumn("PONO", typeof(string));
            DataColumn dc6 = new DataColumn("BOOKNO", typeof(string));
            DataColumn dc7 = new DataColumn("LPONO", typeof(string));
            DataColumn dc8 = new DataColumn("QTY", typeof(string));
            DataColumn dc9 = new DataColumn("RESERVEQTY", typeof(string));
            DataColumn dc10 = new DataColumn("BALANCEQTY", typeof(string));


            DataColumn rdc = new DataColumn("DATE", typeof(string));
            DataColumn rdc1 = new DataColumn("EX-FACTORYDATE", typeof(string));
            DataColumn rdc2 = new DataColumn("ETFNO", typeof(string));
            DataColumn rdc3 = new DataColumn("COLOR", typeof(string));
            DataColumn rdc4 = new DataColumn("PHYSICAL STOCK", typeof(string));
            DataColumn rdc5 = new DataColumn("PONO", typeof(string));
            DataColumn rdc6 = new DataColumn("BOOKNO", typeof(string));
            DataColumn rdc7 = new DataColumn("LPONO", typeof(string));
            DataColumn rdc8 = new DataColumn("QTY", typeof(string));
            DataColumn rdc9 = new DataColumn("RESERVEQTY", typeof(string));
            DataColumn rdc10 = new DataColumn("BALANCEQTY", typeof(string));

            DataColumn odc = new DataColumn("DATE", typeof(string));
            DataColumn odc1 = new DataColumn("EX-FACTORYDATE", typeof(string));
            DataColumn odc2 = new DataColumn("ETFNO", typeof(string));
            DataColumn odc3 = new DataColumn("COLOR", typeof(string));
            DataColumn odc4 = new DataColumn("PHYSICAL STOCK", typeof(string));
            DataColumn odc5 = new DataColumn("PONO", typeof(string));
            DataColumn odc6 = new DataColumn("BOOKNO", typeof(string));
            DataColumn odc7 = new DataColumn("LPONO", typeof(string));
            DataColumn odc8 = new DataColumn("QTY", typeof(string));
            DataColumn odc9 = new DataColumn("RESERVEQTY", typeof(string));
            DataColumn odc10 = new DataColumn("BALANCEQTY", typeof(string));


            // Creating DataTable Object
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();

            //Adding columns to DataTable
            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);

            dt2.Columns.Add(rdc);
            dt2.Columns.Add(rdc1);
            dt2.Columns.Add(rdc2);
            dt2.Columns.Add(rdc3);
            dt2.Columns.Add(rdc4);
            dt2.Columns.Add(rdc5);
            dt2.Columns.Add(rdc6);
            dt2.Columns.Add(rdc7);
            dt2.Columns.Add(rdc8);
            dt2.Columns.Add(rdc9);
            dt2.Columns.Add(rdc10);

            dt3.Columns.Add(odc);
            dt3.Columns.Add(odc1);
            dt3.Columns.Add(odc2);
            dt3.Columns.Add(odc3);
            dt3.Columns.Add(odc4);
            dt3.Columns.Add(odc5);
            dt3.Columns.Add(odc6);
            dt3.Columns.Add(odc7);
            dt3.Columns.Add(odc8);
            dt3.Columns.Add(odc9);
            dt3.Columns.Add(odc10);

            GVFABRICFLOWCHART.DataSource = dt;


            DataRow dr = dt.NewRow();

            decimal _balanceqty = decimal.Zero;
            dt1 = bal.SUMMARYREPORT("getreserveqty_summary", txtetfno.Text.Trim(), txtcolor.Text.Trim());
            dt4 = bal.SUMMARYREPORT("ontheway_summary", txtetfno.Text.Trim(), txtcolor.Text.Trim());

            DataTable physicalqty = new DataTable();
            physicalqty = null;

            physicalqty = bal.SUMMARYREPORT("physicalitemsummary1", txtetfno.Text.Trim(), txtcolor.Text.Trim());

            decimal _physicalqty = decimal.Zero;


            if (physicalqty.Rows.Count > 0)
            {
                if (physicalqty.Rows[0][0].ToString() != "")
                {
                    _physicalqty = Convert.ToDecimal(physicalqty.Rows[0][0].ToString());
                }
            }

            dr["DATE"] = DateTime.Now.ToString("dd/MMMM/yyyy");
            dr["Ex-factorydate"] = "";
            dr["PHYSICAL STOCK"] = _physicalqty;
            dr["ETFNO"] = etfno.Trim();
            dr["COLOR"] = color.Trim();
            dr["PONO"] = "0";
            dr["BOOKNO"] = "0";
            dr["LPONO"] = "0";
            dr["QTY"] = "0";
            dr["RESERVEQTY"] = "0";
            dr["BALANCEQTY"] = _physicalqty;

            dt.Rows.Add(dr);
            //DataRow dr1 = dt1.NewRow();

            if (dt1.Rows.Count > 0)
            {

                for (int j = 0; j < dt1.Rows.Count; j++)
                {
                    DataRow dr1 = dt2.NewRow();
                    //dt2.Rows.Add(dr1);

                    dr1["DATE"] = "";
                    dr1["PHYSICAL STOCK"] = "0";
                    dr1["ETFNO"] = dt1.Rows[j]["etfno"].ToString();
                    dr1["COLOR"] = dt1.Rows[j]["COLOR"].ToString();
                    dr1["Ex-factorydate"] = dt1.Rows[j]["Ex-factorydate"].ToString();
                    dr1["PHYSICAL STOCK"] = "0";
                    dr1["PONO"] = dt1.Rows[j]["pono"].ToString();
                    dr1["BOOKNO"] = dt1.Rows[j]["BOOKNO"].ToString();
                    dr1["LPONO"] = dt1.Rows[j]["LPONO"].ToString();
                    dr1["QTY"] = "";
                    dr1["RESERVEQTY"] = dt1.Rows[j]["RESERVEQTY"].ToString();
                    if (j == 0)
                    {
                        _balanceqty = _physicalqty - Convert.ToDecimal(dt1.Rows[j]["RESERVEQTY"].ToString());
                        dr1["BALANCEQTY"] = _balanceqty;
                    }
                    else
                    {
                        _balanceqty = Convert.ToDecimal(dt2.Rows[j - 1]["BALANCEQTY"].ToString()) - Convert.ToDecimal(dt1.Rows[j]["RESERVEQTY"].ToString());

                        dr1["BALANCEQTY"] = Convert.ToString(_balanceqty);
                    }
                    dt2.Rows.Add(dr1);



                }
                dt.Merge(dt2);
            }
            if (dt1.Rows.Count == 0) { _balanceqty = _physicalqty; }

            decimal _balanceqty1 = decimal.Zero;
            if (dt4.Rows.Count > 0)
            {
                for (int j = 0; j < dt4.Rows.Count; j++)
                {
                    DataRow dr11 = dt3.NewRow();
                    //dt2.Rows.Add(dr1);

                    dr11["DATE"] = Convert.ToDateTime(dt4.Rows[j]["vesselsailingdate"].ToString()).ToString("dd/MMMM/yyyy");
                    dr11["Ex-factorydate"] = "";
                    dr11["PHYSICAL STOCK"] = "0";
                    dr11["ETFNO"] = dt4.Rows[j]["etfno"].ToString();
                    dr11["COLOR"] = dt4.Rows[j]["COLOR"].ToString();
                    dr11["PHYSICAL STOCK"] = "0";
                    dr11["PONO"] = "";
                    dr11["BOOKNO"] = "";
                    dr11["LPONO"] = dt4.Rows[j]["LPONO"].ToString();
                    dr11["QTY"] = dt4.Rows[j]["qty"].ToString();
                    dr11["RESERVEQTY"] = "";

                    //Int32 _balanceqty = Convert.ToInt32(dt2.Rows[j - 1]["BALANCEQTY"].ToString()) - Convert.ToInt32(dt1.Rows[j]["RESERVEQTY"].ToString());


                    if (j == 0)
                    {
                        _balanceqty1 = Convert.ToDecimal(_balanceqty) + Convert.ToDecimal(dt4.Rows[j]["qty"].ToString());
                        dr11["BALANCEQTY"] = _balanceqty1;

                    }
                    else
                    {
                        _balanceqty1 = Convert.ToDecimal(_balanceqty1) + Convert.ToDecimal(dt4.Rows[j]["qty"].ToString());
                        dr11["BALANCEQTY"] = _balanceqty1;

                    }


                    dt3.Rows.Add(dr11);



                }
            }

            dt.Merge(dt3);

            GVFABRICFLOWCHART.DataSource = dt;
            Common.gridcolor1(GVFABRICFLOWCHART);


        }
        public void FABRICHISTRYREPORT(string etfno, string color)
        {

            DataColumn dc = new DataColumn("DATE", typeof(string));
            DataColumn dc1 = new DataColumn("ETFNO", typeof(string));
            DataColumn dc2 = new DataColumn("COLOR", typeof(string));
            DataColumn dc3 = new DataColumn("LPONO", typeof(string));
            DataColumn dc4 = new DataColumn("IN WORD", typeof(string));
            DataColumn dc7 = new DataColumn("OUT WORD", typeof(string));
            DataColumn dc8 = new DataColumn("BALANCEQTY", typeof(string));
            DataColumn dc5 = new DataColumn("PONO", typeof(string));
            DataColumn dc6 = new DataColumn("FACTORYNAME", typeof(string));
            DataColumn dc9 = new DataColumn("ID", typeof(string));




            // Creating DataTable Object
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            //Adding columns to DataTable
            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc9);

            gvhistryreport.DataSource = null;


            DataTable dt2 = new DataTable();
            if (rbtalllive.Checked == true)
            {
                dt2 = bal.SUMMARYREPORT("fabrictemphistryreport", txtetfno.Text.Trim(), txtcolor.Text.Trim());
            }
            if (rbteurolive.Checked == true)
            {
                dt2 = bal.fabrictemphistryreportbyfactoryname("fabrictemphistryreportbyfactoryname_euro", txtetfno.Text.Trim(), txtcolor.Text.Trim(), rbteurolive.Text.Trim());
            }
            if (rbtugflive.Checked == true)
            {
                dt2 = bal.fabrictemphistryreportbyfactoryname("fabrictemphistryreportbyfactoryname", txtetfno.Text.Trim(), txtcolor.Text.Trim(), rbtugflive.Text.Trim());
            }
            if (rbtIndia.Checked == true)
            {
                dt2 = bal.fabrictemphistryreportbyfactoryname("fabrictemphistryreportbyfactoryname", txtetfno.Text.Trim(), txtcolor.Text.Trim(), rbtIndia.Text.Trim());
            }
            if (dt2.Rows.Count > 0)
            {
                decimal _BALANCE = decimal.Zero;

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    decimal _OUTWORD = decimal.Zero;
                    decimal _INWORD = decimal.Zero;
                    if ((dt2.Rows[i]["IN WORD"].ToString()) != "")
                    {
                        _INWORD = Convert.ToDecimal(dt2.Rows[i]["IN WORD"].ToString());
                    }
                    if ((dt2.Rows[i]["OUT WORD"].ToString()) != "")
                    {
                        _OUTWORD = Convert.ToDecimal(dt2.Rows[i]["OUT WORD"].ToString());
                    }


                    if (i == 0)
                    {
                        DataRow dr = dt.NewRow();

                        dr["DATE"] = dt2.Rows[i]["date"].ToString();
                        dr["ETFNO"] = dt2.Rows[i]["ETFNO"].ToString();
                        dr["COLOR"] = dt2.Rows[i]["COLOR"].ToString();
                        dr["LPONO"] = dt2.Rows[i]["LPONO"].ToString();
                        dr["IN WORD"] = _INWORD;
                        dr["OUT WORD"] = _OUTWORD;
                        dr["BALANCEQTY"] = _BALANCE + _INWORD;
                        dr["PONO"] = dt2.Rows[i]["PONO"].ToString();
                        dr["FACTORYNAME"] = dt2.Rows[i]["FACTORYNAME"].ToString();
                        dr["ID"] = dt2.Rows[i]["ETFHISTRYID"].ToString();
                        _BALANCE = _INWORD;

                        dt.Rows.Add(dr);

                    }
                    else
                    {
                        DataRow dr = dt.NewRow();

                        _BALANCE = (_BALANCE + _INWORD) - (_OUTWORD);
                        dr["DATE"] = dt2.Rows[i]["date"].ToString();
                        dr["ETFNO"] = dt2.Rows[i]["ETFNO"].ToString();
                        dr["COLOR"] = dt2.Rows[i]["COLOR"].ToString();
                        dr["LPONO"] = dt2.Rows[i]["LPONO"].ToString();
                        dr["IN WORD"] = _INWORD;
                        dr["OUT WORD"] = _OUTWORD;
                        dr["BALANCEQTY"] = _BALANCE;
                        dr["PONO"] = dt2.Rows[i]["PONO"].ToString();
                        dr["FACTORYNAME"] = dt2.Rows[i]["FACTORYNAME"].ToString();
                        dr["ID"] = dt2.Rows[i]["ETFHISTRYID"].ToString();
                        dt.Rows.Add(dr);

                    }
                }
                gvhistryreport.DataSource = dt;
                gvhistryreport.Columns["ID"].Visible = false;
                Common.gridcolor1(gvhistryreport);
            }
        }
        public void FABRICHISTRYREPORT_new(string etfno, string color)
        {

            DataColumn dc = new DataColumn("DATE", typeof(string));
            DataColumn dc1 = new DataColumn("ETFNO", typeof(string));
            DataColumn dc2 = new DataColumn("COLOR", typeof(string));
            DataColumn dc3 = new DataColumn("LPONO", typeof(string));
            DataColumn dc4 = new DataColumn("IN WORD", typeof(string));
            DataColumn dc7 = new DataColumn("OUT WORD", typeof(string));
            DataColumn dc8 = new DataColumn("BALANCEQTY", typeof(string));
            DataColumn dc5 = new DataColumn("PONO", typeof(string));
            DataColumn dc6 = new DataColumn("AGES", typeof(string));




            // Creating DataTable Object
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            //Adding columns to DataTable
            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc6);


            gvhistryreport.DataSource = null;


            DataTable dt2 = new DataTable();
            dt2 = bal.SUMMARYREPORT("fabrictemphistryreport", txtetfno.Text.Trim(), txtcolor.Text.Trim());
            if (dt2.Rows.Count > 0)
            {
                decimal _BALANCE = decimal.Zero;

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    decimal _OUTWORD = decimal.Zero;
                    decimal _INWORD = decimal.Zero;
                    if ((dt2.Rows[i]["IN WORD"].ToString()) != "")
                    {
                        _INWORD = Convert.ToDecimal(dt2.Rows[i]["IN WORD"].ToString());
                    }
                    if ((dt2.Rows[i]["OUT WORD"].ToString()) != "")
                    {
                        _OUTWORD = Convert.ToDecimal(dt2.Rows[i]["OUT WORD"].ToString());
                    }


                    if (i == 0)
                    {
                        DataRow dr = dt.NewRow();

                        dr["DATE"] = dt2.Rows[i]["date"].ToString();
                        dr["ETFNO"] = dt2.Rows[i]["ETFNO"].ToString();
                        dr["COLOR"] = dt2.Rows[i]["COLOR"].ToString();
                        dr["LPONO"] = dt2.Rows[i]["LPONO"].ToString();
                        dr["IN WORD"] = _INWORD;
                        dr["OUT WORD"] = _OUTWORD;
                        dr["BALANCEQTY"] = _BALANCE + _INWORD;
                        dr["PONO"] = dt2.Rows[i]["PONO"].ToString();
                        dr["FACTORYNAME"] = dt2.Rows[i]["FACTORYNAME"].ToString();
                        _BALANCE = _INWORD;

                        dt.Rows.Add(dr);

                    }
                    else
                    {
                        DataRow dr = dt.NewRow();

                        _BALANCE = (_BALANCE + _INWORD) - (_OUTWORD);
                        dr["DATE"] = dt2.Rows[i]["date"].ToString();
                        dr["ETFNO"] = dt2.Rows[i]["ETFNO"].ToString();
                        dr["COLOR"] = dt2.Rows[i]["COLOR"].ToString();
                        dr["LPONO"] = dt2.Rows[i]["LPONO"].ToString();
                        dr["IN WORD"] = _INWORD;
                        dr["OUT WORD"] = _OUTWORD;
                        dr["BALANCEQTY"] = _BALANCE;
                        dr["PONO"] = dt2.Rows[i]["PONO"].ToString();
                        dr["FACTORYNAME"] = dt2.Rows[i]["FACTORYNAME"].ToString();

                        dt.Rows.Add(dr);

                    }
                }
                gvhistryreport.DataSource = dt;
                Common.gridcolor1(gvhistryreport);
            }
        }
        public void FABRICHISTRYREPORT_new_VALUE(string etfno, string color)
        {

            DataColumn dc = new DataColumn("DATE", typeof(string));
            DataColumn dc1 = new DataColumn("ETFNO", typeof(string));
            DataColumn dc2 = new DataColumn("COLOR", typeof(string));
            DataColumn dc3 = new DataColumn("LPONO", typeof(string));
            DataColumn dc4 = new DataColumn("IN WORD", typeof(string));
            DataColumn dc7 = new DataColumn("OUT WORD", typeof(string));
            DataColumn dc8 = new DataColumn("BALANCEQTY", typeof(string));
            DataColumn dc5 = new DataColumn("PONO", typeof(string));
            DataColumn dc6 = new DataColumn("AGES", typeof(string));
            DataColumn dc9 = new DataColumn("FACTORYNAME", typeof(string));
            DataColumn dc10 = new DataColumn("$Rate", typeof(string));
            DataColumn dc11 = new DataColumn("$TotalValue", typeof(string));




            // Creating DataTable Object
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            //Adding columns to DataTable
            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc6);


            gvhistryreport.DataSource = null;


            DataTable dt2 = new DataTable();
            dt2 = bal.SUMMARYREPORT("fabrictemphistryreport", txtetfno.Text.Trim(), txtcolor.Text.Trim());
            if (dt2.Rows.Count > 0)
            {
                decimal _BALANCE = decimal.Zero;

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    decimal _OUTWORD = decimal.Zero;
                    decimal _INWORD = decimal.Zero;
                    decimal _INWORD_RATE = decimal.Zero;
                    decimal _INWORD_VALAUE = decimal.Zero;
                    decimal _patterninword = decimal.Zero;

                    DataTable dtrate = new DataTable();
                    BAL_Add_Febric balfab = new BAL_Add_Febric();
                    if ((dt2.Rows[i]["IN WORD"].ToString()) != "")
                    {
                        _INWORD = Convert.ToDecimal(dt2.Rows[i]["IN WORD"].ToString());

                        if (dt2.Rows[i]["lpono"].ToString() != "")
                        {
                            dtrate = balfab.GETRATEBYLPONOANDETFNOANDCOLOR("GETRATEBYLPONOANDETFNOANDCOLOR", txtetfno.Text.Trim(), txtcolor.Text.Trim(), Convert.ToInt32(dt2.Rows[i]["lpono"].ToString()));
                            if (dtrate.Rows.Count > 0)
                            {
                                _INWORD_RATE = Convert.ToDecimal(dtrate.Rows[0][0].ToString());
                                _INWORD_VALAUE = _INWORD_RATE * Convert.ToDecimal(_INWORD);
                            }
                        }
                    }
                    if ((dt2.Rows[i]["OUT WORD"].ToString()) != "")
                    {
                        _OUTWORD = Convert.ToDecimal(dt2.Rows[i]["OUT WORD"].ToString());
                    }

                    if (i == 0)
                    {
                        DataRow dr = dt.NewRow();

                        dr["DATE"] = dt2.Rows[i]["date"].ToString();
                        dr["ETFNO"] = dt2.Rows[i]["ETFNO"].ToString();
                        dr["COLOR"] = dt2.Rows[i]["COLOR"].ToString();
                        dr["LPONO"] = dt2.Rows[i]["LPONO"].ToString();
                        dr["IN WORD"] = _INWORD.ToString();
                        dr["$Rate"] = _INWORD_RATE.ToString();
                        dr["$TotalValue"] = _INWORD_VALAUE.ToString();
                        dr["OUT WORD"] = _OUTWORD;
                        dr["BALANCEQTY"] = _BALANCE + _INWORD;
                        dr["PONO"] = dt2.Rows[i]["PONO"].ToString();
                        dr["FACTORYNAME"] = dt2.Rows[i]["FACTORYNAME"].ToString();
                        _BALANCE = _INWORD;

                        dt.Rows.Add(dr);

                    }
                    else
                    {
                        DataRow dr = dt.NewRow();

                        _BALANCE = (_BALANCE + _INWORD) - (_OUTWORD);
                        dr["DATE"] = dt2.Rows[i]["date"].ToString();
                        dr["ETFNO"] = dt2.Rows[i]["ETFNO"].ToString();
                        dr["COLOR"] = dt2.Rows[i]["COLOR"].ToString();
                        dr["LPONO"] = dt2.Rows[i]["LPONO"].ToString();
                        dr["IN WORD"] = _INWORD.ToString();
                        dr["$Rate"] = _INWORD_RATE.ToString();
                        dr["$TotalValue"] = _INWORD_VALAUE.ToString();
                        dr["OUT WORD"] = _OUTWORD;
                        dr["BALANCEQTY"] = _BALANCE;
                        dr["PONO"] = dt2.Rows[i]["PONO"].ToString();
                        dr["FACTORYNAME"] = dt2.Rows[i]["FACTORYNAME"].ToString();

                        dt.Rows.Add(dr);

                    }
                }
                gvhistryreport.DataSource = dt;
                Common.gridcolor1(gvhistryreport);
            }
        }
        private bool Validation_ETFANDCOLOR()
        {
            bool flag = false;

            try
            {

                if (txtetfno.Text.ToString().Trim() == "" || txtetfno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETF NO!"); txtetfno.Focus();
                }
                else if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtcolor.Focus();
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
        private void btnDelete_Click(object sender, EventArgs e)
        {
            dtmerg1 = new DataTable();
            gvhistryreport.DataSource = null;
            rbteuro.Checked = false;
            rbtugf.Checked = false;
            rbtIndia.Checked = false;
            rbtall.Checked = false;
            if (Validation_ETFANDCOLOR().Equals(true))
            {
                pnlwait.Visible = true;
                rbteuro.Checked = false;
                rbtugf.Checked = false;
                rbtIndia.Checked = false;
                rbtall.Checked = false;

                GVFABRICFLOWCHART.DataSource = null;
                gvonthewayqty.DataSource = null;
                gvreservestocklist.DataSource = null;
                GVSUMMARYPHYSICAL.DataSource = null;
                GVSUMMARYRESERVEQTY.DataSource = null;
                gvavailablestock.DataSource = null;
                GVFABRICFLOWCHART.DataSource = null;
                DataTable dtfc = new DataTable();
                DataTable AV = new DataTable();
                DataTable dtcolr = new DataTable();
                BAL_booking bal = new BAL_booking();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                //dt = bal.SUMMARYREPORT("availabelqty11111", txtetfno.Text.Trim(), txtcolor.Text.Trim());

                dtfc = balmaster.GETPRODUCTNAMENAMELIST("getfactorline");
                for (int j1 = 0; j1 < dtfc.Rows.Count; j1++)
                {
                    AV = bal.availabelqty11111_new("availabelqty11111", txtetfno.Text.Trim(), txtcolor.Text.Trim(), dtfc.Rows[j1][0].ToString());
                    if (AV.Rows.Count > 0)
                    {
                        dtmerg1.Merge(AV);
                    }

                }

                dt = dtmerg1;

                if (dt.Rows.Count > 0)
                {
                    gvavailablestock.DataSource = dtmerg1;
                    dtmain = dtmerg1;
                    datagridcolor(gvavailablestock);

                    DataTable dtontheway = new DataTable();
                    dtontheway = null;
                    //updatestatusfroreserveqty_fabric
                    dtontheway = bal.Getpklist("getonthewaylistbyetfno");

                    DataTable dtreserve = new DataTable();
                    dtreserve = null;
                    //updatestatusfroreserveqty_fabric
                    dtreserve = bal.Getpklist("fabricreservedfromstockbymerch");

                    if (chketfno.Checked == true)
                    {
                        //DataView dv11 = new DataView();
                        //dv11 = dtmain.DefaultView;
                        //dv11.RowFilter = "etfno='" + txtetfno.Text.Trim().ToUpper() + "'";
                        //dtmain = dv11.ToTable();

                        DataView dv11_1 = new DataView();
                        dv11_1 = dtontheway.DefaultView;
                        dv11_1.RowFilter = "etfno='" + txtetfno.Text.Trim().ToUpper() + "'";
                        dtontheway = dv11_1.ToTable();

                        DataView dv11_11 = new DataView();
                        dv11_11 = dtreserve.DefaultView;
                        dv11_11.RowFilter = "etfno='" + txtetfno.Text.Trim().ToUpper() + "'";
                        dtreserve = dv11_11.ToTable();


                    }
                    if (chkcolor.Checked == true)
                    {
                        //DataView dv11 = new DataView();
                        //dv11 = dtmain.DefaultView;
                        //dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        //dtmain = dv11.ToTable();

                        DataView dv11_11 = new DataView();
                        dv11_11 = dtontheway.DefaultView;
                        dv11_11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        dtontheway = dv11_11.ToTable();

                        DataView dv11_111 = new DataView();
                        dv11_111 = dtreserve.DefaultView;
                        dv11_111.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        dtreserve = dv11_111.ToTable();

                    }

                    gvavailablestock.DataSource = dtmain;
                    gvonthewayqty.DataSource = dtontheway;
                    gvreservestocklist.DataSource = dtreserve;


                    for (int i11 = 0; i11 < dtreserve.Columns.Count; i11++)
                    {
                        gvreservestocklist.Columns[i11].Width = 80;
                    }

                    for (int i = 0; i < dtmain.Columns.Count; i++)
                    {
                        gvavailablestock.Columns[i].Width = 75;
                    }
                    for (int i1 = 0; i1 < dtontheway.Columns.Count; i1++)
                    {
                        gvonthewayqty.Columns[i1].Width = 75;
                    }


                    SUMMARYREPORT();
                    SUMMARYREPORT_RESERVEQTY();


                    fabricflowchart(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                    //FABRICHISTRYREPORT(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                    //FABRICHISTRYREPORT_new_VALUE(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                    Common.gridcolor1(gvavailablestock);
                    Common.gridcolor1(gvonthewayqty);
                    Common.gridcolor1(gvreservestocklist);
                    Common.gridcolor1(GVFABRICFLOWCHART);
                    Common.gridcolor1(gvhistryreport);
                    Common.gridcolor1(GVSUMMARYPHYSICAL);
                    Common.gridcolor1(GVSUMMARYRESERVEQTY);


                }

                decimal _totalphyqty = decimal.Zero;
                decimal _totalontheway = decimal.Zero;
                decimal _totalreserveqty = decimal.Zero;
                decimal _totalavailableqty = decimal.Zero;

                foreach (DataGridViewRow dr in gvavailablestock.Rows)
                {
                    _totalphyqty = _totalphyqty + Convert.ToDecimal(dr.Cells[4].Value.ToString());
                    _totalontheway = _totalontheway + Convert.ToDecimal(dr.Cells[5].Value.ToString());
                    _totalreserveqty = _totalreserveqty + Convert.ToDecimal(dr.Cells[6].Value.ToString());
                    _totalavailableqty = _totalavailableqty + Convert.ToDecimal(dr.Cells[7].Value.ToString());
                }
                DataRow dr1 = dt.NewRow();
                dr1[2] = "TOTAL";
                dr1[3] = _totalphyqty.ToString();
                dr1[4] = _totalontheway.ToString();
                dr1[5] = _totalreserveqty.ToString();
                dr1[6] = _totalavailableqty.ToString();

                dt.Rows.Add(dr1);
                gvavailablestock.DataSource = dt;
                pnlwait.Visible = false;
            }
        }
        public void datagridcolor(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gv.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gv.RowsDefaultCellStyle.SelectionForeColor = Color.Black;


            gv.GridColor = Color.Black;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gv.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfno.Enabled = true; txtetfno.Focus(); txtetfno.Text = "";
            }
            else if (chketfno.Checked == false)
            {
                txtetfno.Enabled = false; txtetfno.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {
                txtcolor.Enabled = true; txtcolor.Focus(); txtcolor.Text = "";
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnDelete.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnDelete.PerformClick();
            }
        }

        private void gvavailablestock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //string _etfno = gvavailablestock.Rows[e.RowIndex].Cells["etfno"].Value.ToString();
            //string _color = gvavailablestock.Rows[e.RowIndex].Cells["color"].Value.ToString();

            //if (_etfno!= "" || _color != "")
            //{
            //    fabric.etfwisehistry f = new garment_erp2.fabric.etfwisehistry();
            //    f._etfno = _etfno.ToString();
            //    f._COLOR = _color.ToString();
            //    f.Show();
            //}

        }

        private void gvonthewayqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 2).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvavailablestock_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 2).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvreservestocklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvavailablestock_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //if ((e.RowIndex == -1) || (e.ColumnIndex == -1))
            //    return;
            //Brush b;
            //if (!gvavailablestock.Columns[e.ColumnIndex].DefaultCellStyle.ForeColor.IsEmpty)
            //    b = new System.Drawing.SolidBrush(gvavailablestock.Columns[e.ColumnIndex].DefaultCellStyle.ForeColor);
            //else
            //    b = new System.Drawing.SolidBrush(Color.LightBlue);
            //e.PaintBackground(e.ClipBounds, true);
            //e.Graphics.DrawString(Convert.ToString(e.FormattedValue), e.CellStyle.Font, b, e.CellBounds.X, e.CellBounds.Y - 2, StringFormat.GenericDefault);
            //e.Handled = true;

        }

        private void gvreservestocklist_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvreservestocklist.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvreservestocklist.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            label2.Text = "Sum: " + sumNumbers.ToString();
            lbltotal.Text = "Total Selected: " + gvreservestocklist.SelectedCells.Count.ToString();
            lbltotal.Visible = false;
        }

        private void gvhistryreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVFABRICFLOWCHART_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSUMMARYRESERVEQTY_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSUMMARYPHYSICAL_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_availablestock();
        }

        private void txtcolor_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabControl1_Selected(object sender, TabControlEventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {
            //live histry report print out optino
            erpdbDataContext context = new erpdbDataContext();
            DataTable MERG = new DataTable();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want PRINT SELECTED ROW'S RECORD FROM FABRIC HISTRY REPORT. ?", "LIVE HISTRY FABRIC RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvhistryreport.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvhistryreport.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvhistryreport.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvhistryreport.Rows[selectedIndex].Cells["ID"].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();

                        dt = bal.NEWfabrictemphistryreport_PRINT("NEWfabrictemphistryreport_PRINT", rowID);
                        MERG.Merge(dt);



                    }
                    if (MERG.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("Copy of POISSIEDDETAILS", "", MERG, "L");
                        r.Show();
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }

                    //button11.PerformClick();
                }
            }
        }

        private void txtsearchetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dtfc = new DataTable();
                dt = null; dtmerg = new DataTable();
                DataTable dtcolr = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                gvavailablestock.Columns.Clear();
                //dtfc = balmaster.GETPRODUCTNAMENAMELIST("getfactorline");

                //for (int j1 = 0; j1 < dtfc.Rows.Count; j1++)
                //{

                //    dtcolr = bal.getmonthwiseqtyhistryreport("getcolorbyetfnoonstock", txtsearchetfno.Text.Trim(), dtfc.Rows[j1][0].ToString());
                //    if (dtcolr.Rows.Count <= 0) 
                //    {
                //        dtcolr = balacc.getinvoicedetailsbyinvoiceno("getcolorbyetfnoonstock", txtsearchetfno.Text.Trim());
                //    }
                //    for (int j = 0; j < dtcolr.Rows.Count; j++)
                //    {
                //        dtmerg.Merge(dt);

                //        //dt = bal.availabelqty11111_new("availabelqty11111", txtsearchetfno.Text.Trim(), dtcolr.Rows[j]["color"].ToString(), dtfc.Rows[j1][0].ToString());
                //        //if (dt.Rows.Count > 0)
                //        //{
                //        //    //dtmerg.Merge(dt);
                //        //}
                //    }
                //}


                dtcolr = bal.getcolorbyetfnoonstockbyetfonly("getcolorbyetfnoonstockbyetfonly", txtsearchetfno.Text.Trim());
                if (dtcolr.Rows.Count <= 0)
                {
                    dtcolr = balacc.getinvoicedetailsbyinvoiceno("getcolorbyetfnoonstock", txtsearchetfno.Text.Trim());
                }

                //dtmerg.Merge(dtcolr);
                for (int j = 0; j < dtcolr.Rows.Count; j++)
                {
                    //dtmerg.Merge(dt);

                    dt = bal.availabelqty11111_new1("getsummaryofitemfb", txtsearchetfno.Text.Trim(), dtcolr.Rows[j]["color"].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        dtmerg.Merge(dt);
                    }
                }



                gvavailablestock.DataSource = dtmerg;
                Common.gridcolor2(gvavailablestock);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvavailablestock.Columns.Add(btn);
                btn.HeaderText = "Histry Report";
                btn.Text = "Report";
                btn.Name = "btnhisreport";
                btn.Width = 50;
                btn.UseColumnTextForButtonValue = true;
                gvavailablestock.Focus();
            }
        }
        public void bindalletfnobyfcyname(string _fcyname)
        {
            //pnlsearchetfno.Visible = true;
            gvavailablestock.DataSource = null;
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLISTbyfcyname("ITEMWISEAVAILABELSTOCKLISTbyfcyname", _fcyname.Trim());
            if (dt.Rows.Count > 0)
            {
                gvavailablestock.DataSource = dt;

                Common.gridcolor2(gvavailablestock);
            }
        }
        private void btnsearchetfpanl_Click(object sender, EventArgs e)
        {
            //pnlsearchetfno.Visible = true;
            gvavailablestock.DataSource = null;
            DataTable dt = new DataTable();
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();
            dt = BALFAB.TOTALFABVALUE("TOTALFABVALUE");
            if (dt.Rows.Count > 0)
            {
                gvavailablestock.DataSource = dt;
                Common.gridcolor2(gvavailablestock);
            }
        }
        private void gvavailablestock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (txtsearchetfno.Text != "")
            {
                BAL_booking bal = new BAL_booking();

                if (e.ColumnIndex == gvavailablestock.Columns["btnhisreport"].Index && e.RowIndex >= 0)
                {
                    //gvmerchbuyerenquirylist.DataSource = null;
                    string _COLORNAME = string.Empty;
                    _COLORNAME = Convert.ToString(gvavailablestock["COLOR", e.RowIndex].Value.ToString());
                    chkcolor.Checked = true; txtcolor.Text = _COLORNAME.Trim();
                    chketfno.Checked = true;
                    txtetfno.Text = txtsearchetfno.Text;
                    btnDelete.PerformClick();

                    //FABRICHISTRYREPORT(txtsearchetfno.Text.Trim(), _COLORNAME.Trim());
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


        private void gvavailablestock_RowEnter(object sender, DataGridViewCellEventArgs e)
        {



        }

        private void gvavailablestock_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvavailablestock.IsCurrentCellDirty)
            {
                gvavailablestock.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void gvavailablestock_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                string _COLORNAME = string.Empty;
                gvavailablestock.Rows[0].Selected = true;

                int selectedIndex = gvavailablestock.CurrentRow.Index;

                _COLORNAME = (gvavailablestock.Rows[selectedIndex].Cells["color"].Value.ToString());

                chkcolor.Checked = true; txtcolor.Text = _COLORNAME.Trim();
                chketfno.Checked = true;
                txtetfno.Text = (gvavailablestock.Rows[selectedIndex].Cells["etfno"].Value.ToString());
                btnDelete.PerformClick();

                //FABRICHISTRYREPORT(txtsearchetfno.Text.Trim(), _COLORNAME.Trim());
            }
        }

        private void rbteuro_CheckedChanged(object sender, EventArgs e)
        {
            if (rbteuro.Checked == true)
            {
                this.Enabled = false;
                bindalletfnobyfcyname(rbteuro.Text.Trim());
                this.Enabled = true;
            }
        }

        private void rbtugf_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtugf.Checked == true)
            {
                this.Enabled = false;
                bindalletfnobyfcyname(rbtugf.Text.Trim());
                this.Enabled = true;
            }

        }

        private void rbtall_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtall.Checked == true)
            {
                gvavailablestock.DataSource = null;
                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                this.Enabled = false;
                dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("ITEMWISEAVAILABELSTOCKLIST");
                if (dt.Rows.Count > 0)
                {
                    gvavailablestock.DataSource = dt;
                    this.Enabled = true;
                    Common.gridcolor2(gvavailablestock);
                }
            }

        }

        private void rbtalllive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtalllive.Checked == true)
            {
                FABRICHISTRYREPORT(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                BIND_FACTORYTOTALFABVALUE();
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbteurolive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbteurolive.Checked == true)
            {
                FABRICHISTRYREPORT(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                BIND_FACTORYTOTALFABVALUE();
            }
        }

        private void rbtugflive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtugflive.Checked == true)
            {
                FABRICHISTRYREPORT(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                BIND_FACTORYTOTALFABVALUE();
            }
        }

        private void gvavailablestock_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                BAL_booking bal = new BAL_booking();

                if (e.ColumnIndex == gvavailablestock.Columns["btnhisreport"].Index && e.RowIndex >= 0)
                {
                    //gvmerchbuyerenquirylist.DataSource = null;
                    string _COLORNAME = string.Empty;
                    _COLORNAME = Convert.ToString(gvavailablestock["COLOR", e.RowIndex].Value.ToString());
                    txtsearchetfno.Text = Convert.ToString(gvavailablestock["etfno", e.RowIndex].Value.ToString());
                    chkcolor.Checked = true; txtcolor.Text = _COLORNAME.Trim();
                    chketfno.Checked = true;
                    txtetfno.Text = txtsearchetfno.Text;
                    btnDelete.PerformClick();


                    //FABRICHISTRYREPORT(txtsearchetfno.Text.Trim(), _COLORNAME.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void txtsearchetfno_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnduration_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtfc = new DataTable();
            dt = null; dtmerg = new DataTable();
            DataTable dtcolr = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvavailablestock.Columns.Clear();
            dtfc = balmaster.GETPRODUCTNAMENAMELIST("getfactorline");

            for (int j1 = 0; j1 < dtfc.Rows.Count; j1++)
            {

                dtcolr = balmaster.getcolorbyetfnoonstockbyperiod("getcolorbyetfnoonstockbyperiod", dtfc.Rows[j1][0].ToString(), Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"));
                for (int j = 0; j < dtcolr.Rows.Count; j++)
                {

                    dt = bal.availabelqty11111_new("availabelqty11111", dtcolr.Rows[j]["etfno"].ToString(), dtcolr.Rows[j]["color"].ToString(), dtfc.Rows[j1][0].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        dtmerg.Merge(dt);


                    }
                }
            }
            gvavailablestock.DataSource = dtmerg;
            Common.gridcolor2(gvavailablestock);


            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            gvavailablestock.Columns.Add(btn);
            btn.HeaderText = "Histry Report";
            btn.Text = "Report";
            btn.Name = "btnhisreport";
            btn.Width = 50;
            btn.UseColumnTextForButtonValue = true;
            gvavailablestock.Focus();
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dtfc = new DataTable();
                dt = null; dtmerg = new DataTable();
                DataTable dtcolr = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                gvavailablestock.Columns.Clear();
                dtfc = balmaster.GETPRODUCTNAMENAMELIST("getfactorline");
                DataTable dtetfno = new DataTable();
                for (int j1 = 0; j1 < dtfc.Rows.Count; j1++)
                {

                    dtetfno = bal.getcolorbylponoonstock("getcolorbylponoonstock", txtlpono.Text.Trim(), dtfc.Rows[j1][0].ToString());
                    for (int j11 = 0; j11 < dtetfno.Rows.Count; j11++)
                    {

                        dtcolr = bal.getmonthwiseqtyhistryreport("getcolorbyetfnoonstock", dtetfno.Rows[j11]["etfno"].ToString(), dtfc.Rows[j11][0].ToString());
                        for (int j = 0; j < dtcolr.Rows.Count; j++)
                        {

                            dt = bal.availabelqty11111_new("availabelqty11111", dtetfno.Rows[j11]["etfno"].ToString(), dtcolr.Rows[j]["color"].ToString(), dtfc.Rows[j1][0].ToString());
                            if (dt.Rows.Count > 0)
                            {
                                dtmerg.Merge(dt);


                            }
                        }
                    }
                }
                gvavailablestock.DataSource = dtmerg;
                Common.gridcolor2(gvavailablestock);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvavailablestock.Columns.Add(btn);
                btn.HeaderText = "Histry Report";
                btn.Text = "Report";
                btn.Name = "btnhisreport";
                btn.Width = 50;
                btn.UseColumnTextForButtonValue = true;
                gvavailablestock.Focus();
            }
        }

        private void rbtIndia_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtIndia.Checked == true)
            {
                FABRICHISTRYREPORT(txtetfno.Text.Trim(), txtcolor.Text.Trim());
                BIND_FACTORYTOTALFABVALUE();
            }
        }
    }
}
