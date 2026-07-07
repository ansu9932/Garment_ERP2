using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace garment_erp2.TRIMS
{
    public partial class BOOKINGDETAILS : Form
    {
        public BOOKINGDETAILS()
        {
            InitializeComponent();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            AddColumnsProgrammatically();

        }

        private void gvsize_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

            //// Get all rows entered on each press of Enter.
            //var collection = this.gvsize.Rows;
            //string output = "";
            //string _total = "";
            //foreach (DataGridViewRow row in collection)
            //{
            //    foreach (DataGridViewCell cell in row.Cells)
            //    {
            //        if (cell.Value != null)
            //        {
            //            output += cell.Value.ToString() + " ";
            //        }
            //        //_total = row.Cells[10]
            //        //row.Cells["total"].Value= _total;
            //    }
            //    //_total = output;
            //}
            //// Display.
            //this.Text = output;

            //BindingSource bs = new BindingSource();

            //bs.DataSource = DataTable;

            //DataGridView1.DataSource = bs;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Int32 _styleorderitemid = 0;

            if (txtbooking.Text != "")
            {
                foreach (DataGridViewRow dr in GVCOLORWISEORDER.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                        {
                            _styleorderitemid = Convert.ToInt32(dr.Cells["styleorderitemid"].Value.ToString());

                            for (int j = 0; j < gvsize.Rows.Count - 1; j++)
                            {
                                for (int j1 = 0; j1 < gvsize.Columns.Count; j1++)
                                {
                                    string _headertext = "";
                                    string _rowtext = "";
                                    string PinInGrid = gvsize.Rows[j].Cells[j1].Value.ToString();
                                    _headertext = gvsize.Columns[j1].HeaderText.ToString();
                                    _rowtext = gvsize.Rows[j].Selected.ToString();
                                    MessageBox.Show("WAIST =  " + _headertext + " AND " + "   QTY " + PinInGrid);

                                }
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("REQUIRED BOOKING NO");
                txtbooking.Focus();
            }
            //string PinInGrid = gvsize.Rows[0].Cells[1].Value.ToString();
            //MessageBox.Show(PinInGrid);


            //var rowcollection = this.gvsize.Rows;
            //var colcollection = this.gvsize.Columns;
            //string _getvalue = "";
            //string _getvalue1 = "";
            //string _getvalue2 = "";

            //foreach (DataGridViewRow row in rowcollection)
            //{

            //    foreach (DataGridViewCell cell in row.Cells)
            //    {
            //        if (cell.Value != null)
            //        {
            //            //_getvalue = colcollection[32].HeaderText;
            //            //_getvalue1 = rowcollection[29];
            //            _getvalue2 = cell.Value.ToString();
            //            //output += cell.Value.ToString() + " ";
            //        }
            //        //_total = row.Cells[10]
            //        //row.Cells["total"].Value= _total;
            //    }
            //    //_total = output;
            //}
        }
        private void AddColumnsProgrammatically()
        {
            // I created these columns at function scope but if you want to access 
            // easily from other parts of your class, just move them to class scope.
            // E.g. Declare them outside of the function...
            var col3 = new DataGridViewTextBoxColumn();
            var col4 = new DataGridViewTextBoxColumn();
            var col5 = new DataGridViewTextBoxColumn();
            var col6 = new DataGridViewTextBoxColumn();

            col3.HeaderText = "32s";
            col3.Name = "32a";

            col4.HeaderText = "34s";
            col4.Name = "34s";

            col5.HeaderText = "36s";
            col5.Name = "36s";

            col6.HeaderText = "36s";
            col6.Name = "36s";

            gvsize.Columns.AddRange(new DataGridViewColumn[] { col3, col4, col5, col6 });
        }
        private void BOOKINGDETAILS_Load(object sender, EventArgs e)
        {

        }

        private void gvsize_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;

            var rowIdx = (29 + 1).ToString();
            //List<string> ls = new List<string>();

            //var rowIdx = e.RowIndex.ToString();
            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void gvsize_RowLeave(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void gvsize_RowContextMenuStripChanged(object sender, DataGridViewRowEventArgs e)
        {

        }

        private void gvsize_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            //string str;

            //str = gvsize.Rows[DataGridView.SelectedRows[0].Index].Cells["32s"].Value.ToString();

            //if (gvsize[1, e.RowIndex].Value.ToString() != "" && gvsize[1, e.RowIndex].Value.ToString() != null && gvsize[1, e.RowIndex].Value.ToString()!="null")
            //{
            //    string myValue = gvsize[1, e.RowIndex].Value.ToString();
            //    MessageBox.Show(myValue);
            //    // int rowIndex = row.Index;
            //    //string secondColumnValue = row.Cells["32s"].Value.ToString(); //2nd columns cell value
            //    //string myValue = gvsize[2, e.RowIndex].Value.ToString();
            //}
        }

        private void gvsize_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {

        }

        private void gvsize_CellLeave(object sender, DataGridViewCellEventArgs e)
        {



            //var grid = sender as DataGridView;
            ////var rowIdx = (e.RowIndex + 1).ToString();
            ////var rowIdx = (29 + 1).ToString();

            //foreach (DataGridViewRow dr in gvsize.SelectedRows)
            //{
            //    foreach (DataGridViewColumn col in gvsize.Columns)
            //    {
            //        string getvalue_header = "";
            //        string getvalue_rows = "";
            //        getvalue_header = col.HeaderText.ToString();
            //        MessageBox.Show(getvalue_header);


            //    }
            //}

        }

        private void gvsize_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string PinInGrid = gvsize.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            MessageBox.Show(PinInGrid);

        }

        private void txtbooking_LostFocus(object sender, EventArgs e)
        {
            DataTable dt=new DataTable ();
            BAL_booking bal = new BAL_booking();
            dt = bal.getcolorwiseqty("getcolorwiseqtybyid", Convert.ToInt32(txtbooking.Text));
            if (dt.Rows.Count > 0)
            {
                GVCOLORWISEORDER.DataSource = dt;

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {


            //string _connectionstring1 = "Data Source=.;Initial Catalog=thisnew;Integrated Security=True";
            //string _connectionstring = "Data Source=192.168.1.101;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro;Password=euro";
            //SqlConnection source = new SqlConnection(_connectionstring1);
            //SqlConnection destination = new SqlConnection(_connectionstring);
            //SqlCommand cmd = new SqlCommand("delete from grvnogenerated", destination);
            //source.Open();
            //destination.Open();
            //cmd.ExecuteNonQuery();
            //cmd = new SqlCommand("select *from grvnogenerated", source);
            //SqlDataReader reader = cmd.ExecuteReader();
            //cmd.CommandTimeout = 1000;
            //SqlBulkCopy bulkdata = new SqlBulkCopy(destination);
            //bulkdata.DestinationTableName = "grvnogenerated";
            //bulkdata.WriteToServer(reader);
            //bulkdata.Close();
            //destination.Close();
            //source.Close();
            //MessageBox.Show("data transfered successfully");

        }
    }
}
