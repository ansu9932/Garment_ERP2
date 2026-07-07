using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.CUTTING_SECTION
{

    public partial class CUTTINGLAYERREPORT : Form
    {
        public string _pono = string.Empty;
        public string _color = string.Empty;
        public Int32 _markerid = 0;
        public Int32 _layno = 0;
        DataTable MERGE = new DataTable();
        DataTable merge = new DataTable();

        public CUTTINGLAYERREPORT()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void txtpono_TextChanged(object sender, EventArgs e)
        {

        }
        private void CUTTINGLAYERREPORT_Load(object sender, EventArgs e)
        {
            TXTLAYNO.Text = _layno.ToString();
            txtpono.Text = _pono.Trim().ToString();
            TXTCOLOR.Text = _color.Trim().ToString();
            AddARow();
            //BIND_CUTTINGLAYERREPORT();
        }
        private void AddARow1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dataSet = new DataTable();
            DataTable table = new DataTable();


            DataColumn column = new DataColumn();
            column.DataType = Type.GetType("System.String");
            column.ColumnName = "QTY";
            table.Columns.Add(column);

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getsize = (from x in context.cuttinglayerqtydetails
                           where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text)
                           select new
                           {
                               x.size1
                           }).Distinct().ToList();
            for (int j = 0; j < getsize.Count(); j++)
            {
                DataColumn column1 = new DataColumn();
                column1.DataType = Type.GetType("System.String");
                column1.ColumnName = getsize[j].size1.Trim().ToUpper();
                table.Columns.Add(column1);
            }

            var getrowqty = (from x in context.cuttingfabricqtylists
                             where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text)
                             select new
                             {
                                 x.qty
                             }).ToList();
            for (int j = 0; j < getrowqty.Count(); j++)
            {
                DataRow newRow = table.NewRow();
                newRow[0] = getrowqty[j].qty;

                table.Rows.Add(newRow);
            }
            gvlaypaperqty.DataSource = table;

            Int32 _counter = 1;
            Int32 _cnt = 0;
            _cnt = getrowqty.Count();
            //16 rows
            int j1 = 1;
            Int32 _total = 0;
            _total = (_cnt * Convert.ToInt32(getsize.Count()));
            Int32 _break = 0;
            int c = 0;


            for (j1 = 1; j1 < (_total); j1++)
            {
                c++;
                if (_cnt == _break)
                {
                    _counter++; _break = 0; j1 = 1;
                    if (_counter >= gvlaypaperqty.Columns.Count) { break; }
                }

                //gvlaypaperqty.Rows[_counter + j1].Cells[_counter].Value = j1;
                gvlaypaperqty[_counter, (j1 - 1)].Value = c;

                _break++;
            }
            foreach (DataGridViewRow row in gvlaypaperqty.Rows)
            {
                row.Height = 30;
            }
            Common.gridcolor1(gvlaypaperqty);


            DataTable data = GetDataTableFromDGV(gvlaypaperqty);
            merge = data;
            // Add the row to the rows collection.

        }
        private void AddARow()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dataSet = new DataTable();
            DataTable table = new DataTable();


            DataColumn column = new DataColumn();
            column.DataType = Type.GetType("System.String");
            column.ColumnName = "QTY";
            table.Columns.Add(column);

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getsize = (from x in context.cuttinglayerqtydetails
                           where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text)
                           select new
                           {
                               x.size1
                           }).Distinct().ToList();
            for (int j = 0; j < getsize.Count(); j++)
            {
                DataColumn column1 = new DataColumn();
                column1.DataType = Type.GetType("System.String");
                column1.ColumnName = getsize[j].size1.Trim().ToUpper();
                table.Columns.Add(column1);
            }

            var getrowqty = (from x in context.cuttingfabricqtylists
                             where x.pono == txtpono.Text.Trim() && x.color == TXTCOLOR.Text.Trim() && x.layno == Convert.ToInt32(TXTLAYNO.Text)
                             select new
                             {
                                 x.qty
                             }).ToList();
            for (int j = 0; j < getrowqty.Count(); j++)
            {
                DataRow newRow = table.NewRow();
                newRow[0] = getrowqty[j].qty;

                table.Rows.Add(newRow);
            }
            gvlaypaperqty.DataSource = table;

            Int32 _counter = 1;
            Int32 _cnt = 0;
            _cnt = getrowqty.Count();
            //16 rows
            int j1 = 1;
            Int32 _total = 0;
            _total = (_cnt * Convert.ToInt32(getsize.Count()));
            Int32 _break = 0;
            int c = 0;


            for (j1 = 1; j1 < (_total); j1++)
            {
                c++;
                if (_cnt == _break)
                {
                    _counter++; _break = 0; j1 = 1;
                    if (_counter >= gvlaypaperqty.Columns.Count) { break; }
                }

                //gvlaypaperqty.Rows[_counter + j1].Cells[_counter].Value = j1;
                gvlaypaperqty[_counter, (j1 - 1)].Value = c;

                _break++;
            }
            foreach (DataGridViewRow row in gvlaypaperqty.Rows)
            {
                row.Height = 30;
            }
            Common.gridcolor1(gvlaypaperqty);


            DataTable data = GetDataTableFromDGV(gvlaypaperqty);
            merge = data;
            // Add the row to the rows collection.

        }

        private DataTable GetDataTableFromDGV(DataGridView dgv)
        {
            var dt = ((DataTable)dgv.DataSource).Copy();
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (!column.Visible)
                {
                    dt.Columns.Remove(column.Name);
                    
                }
            }
            return dt;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabriclayqty f = new garment_erp2.CUTTING_SECTION.fabriclayqty();
            f._layerno = Convert.ToInt32(TXTLAYNO.Text.Trim());
            f._pono = (txtpono.Text);
            f._markerid = Convert.ToInt32(_markerid);
            this.Close();
            f.Show();
        }

        private void gvlaypaperqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }


        private void button2_Click(object sender, EventArgs e)
        {
            
            //rptViewer r = new rptViewer();
            
            //r.View_Report("newcuttinglaypapaperreport", "", merge, "P");
            //r.Show();

            //SaveFileDialog sfd = new SaveFileDialog();

            //sfd.Filter = "Excel Documents (*.xls)|*.xls";

            //sfd.FileName = "export.xls"; // Default File Name

            //if (sfd.ShowDialog() == DialogResult.OK)
            //{

            //    ToCsV(gvlaypaperqty, sfd.FileName);
            //}
            //MessageBox.Show("Data Exported");
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvlaypaperqty.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvlaypaperqty.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

    }
}
