using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class STOCKVALUE : Form
    {
        public string _ETFNO = string.Empty;
        public string _color = string.Empty;

        public STOCKVALUE()
        {
            InitializeComponent();
        }

        private void STOCKVALUE_Load(object sender, EventArgs e)
        {
            txtsearchetfno.Text = _ETFNO.ToUpper();
            textBox1.Text = _color.ToUpper();
            FABRICHISTRYREPORT(_ETFNO.ToUpper(), _color.ToUpper());
        }

        public void FABRICHISTRYREPORT(string etfno, string color)
        {
            DataTable dt = new DataTable();

            DataColumn dc = new DataColumn("MONTH/year", typeof(string));
            DataColumn dc1 = new DataColumn("MONTH", typeof(string));
            DataColumn dc2 = new DataColumn("IN WORD", typeof(string));
            DataColumn dc3 = new DataColumn("OUT WORD", typeof(string));
            DataColumn dc4 = new DataColumn("BALANCEQTY", typeof(string));
            DataColumn dc5 = new DataColumn("ID", typeof(string));
            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);

            // Creating DataTable Object
            BAL_booking bal = new BAL_booking();
            //Adding columns to DataTable

            gvavailablestockreport.DataSource = dt;


            DataTable dt2 = new DataTable();
            dt2 = bal.getmonthwiseqtyhistryreport("getmonthwiseqtyhistryreport", txtsearchetfno.Text.Trim(), color);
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

                    dr["MONTH/year"] = dt2.Rows[i]["MONTH/year"].ToString();
                    dr["IN WORD"] = _INWORD;
                    dr["OUT WORD"] = _OUTWORD;
                    dr["BALANCEQTY"] = _BALANCE + _INWORD;
                    dr["ID"] = dt2.Rows[i]["ETFHISTRYID"].ToString();
                    _BALANCE = _INWORD;

                    dt.Rows.Add(dr);

                }
                else
                {
                    DataRow dr = dt.NewRow();

                    _BALANCE = (_BALANCE + _INWORD) - (_OUTWORD);
                    dr["MONTH/year"] = dt2.Rows[i]["MONTH/year"].ToString();
                    dr["IN WORD"] = _INWORD;
                    dr["OUT WORD"] = _OUTWORD;
                    dr["BALANCEQTY"] = _BALANCE;
                    dr["ID"] = dt2.Rows[i]["ETFHISTRYID"].ToString();
                    dt.Rows.Add(dr);

                }
            }
            gvavailablestockreport.DataSource = dt;
            gvavailablestockreport.Columns["ID"].Visible = false;
            Common.gridcolor1(gvavailablestockreport);
            gvavailablestockreport.Columns[0].Width = 100;
            gvavailablestockreport.Columns[1].Width = 100;
            gvavailablestockreport.Columns[2].Width = 100;
            gvavailablestockreport.Columns[3].Width = 100;

            foreach (DataGridViewRow row in gvavailablestockreport.Rows)
            {
                row.Height = 60;
            }


        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            fabric.fabricstockreport fs = new fabricstockreport();
            this.Close(); 
            fs.Show();
            
        }

        private void gvavailablestockreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
