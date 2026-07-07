using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OfficeOpenXml;

namespace garment_erp2.sample
{
    public partial class SAMPLEBUYERCRITICALPATH : Form
    {
        DataTable process = new DataTable();
        DataTable dtmerge_exportexcell = new DataTable();
        public SAMPLEBUYERCRITICALPATH()
        {
            InitializeComponent();
        }

        private void bind_sampletype()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_smpletype_samplechart");
            if (dt.Rows.Count > 0)
            {
                for (int k1 = 0; k1 < dt.Rows.Count; k1++)
                {
                    chkstatuslist.Items.Add(dt.Rows[k1]["sampletype"].ToString());
                }


            }

        }

        private void bind_season()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_season_samplechart");
            if (dt.Rows.Count > 0)
            {



                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chksearsonmaster.Items.Add(dt.Rows[k][0].ToString().ToUpper());

                }



            }
        }
        private void bind_brandname()
        {
            DataTable dt3 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt3 = bal.distinctbindbuyername("distinctbindbuyername");
            if (dt3.Rows.Count > 0)
            {


                for (int k11 = 0; k11 < dt3.Rows.Count; k11++)
                {
                    chkbuyernamelistmaster.Items.Add(dt3.Rows[k11][0].ToString());
                }


            }

        }
        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click_1(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void chkplandate1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnexporttoexcell_Click(object sender, EventArgs e)
        {

        }

        private void chktargetdate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkgmtdate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CHKMER_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void DDLMERCH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DDLMERCH_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void txtsmpleid_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtsearchpono_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ddlfactoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void gvsmlereport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvsmlereport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

        }

        private void gvsmlereport_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void gvsmlereport_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void SAMPLEBUYERCRITICALPATH_Load(object sender, EventArgs e)
        {
            bind_brandname();
            bind_sampletype();
            bind_season();
            bind_username();
        }

        private void bind_username()
        {
            DataTable dt3 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt3 = bal.distinctbindbuyername("distinctbindUsername");
            if (dt3.Rows.Count > 0)
            {
                cmbusername.DataSource = dt3;
                cmbusername.DisplayMember = "username";
                cmbusername.ValueMember = "username";
            }


        }

        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            BAL_booking BAL = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable CNT = new DataTable();

            gvsmlereport.Columns.Clear();

            gvsmlereport.DataSource = null;
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            dt = null;
            dt = BAL.MASTERfinalplanlist1cp("MASTERfinalplanlist1cp");


            process = dt;

            DataTable newdt = new DataTable();
            DataTable newdt3 = new DataTable();
            DataTable newdt31 = new DataTable();
            DataTable newdt311 = new DataTable();
            List<string> lstype = new List<string>();
            List<string> listbuyername = new List<string>();
            List<string> lssearson = new List<string>();

            foreach (var item in chkstatuslist.CheckedItems)
            {
                lstype.Add(item.ToString());
                //str = str + "," + item.ToString();
            }


            if (lstype.Count() > 0)
            {
                for (int x = 0; x < lstype.Count(); x++)
                {
                    DataView dv11 = new DataView();
                    dv11 = process.DefaultView;
                    dv11.RowFilter = "sampletype= '" + lstype[x].ToString().ToUpper() + "'";
                    dt = dv11.ToTable();
                    newdt.Merge(dt);
                }
                dt = newdt;
                process = dt;

            }



            foreach (var item in chkbuyernamelistmaster.CheckedItems)
            {
                listbuyername.Add(item.ToString());
                //str = str + "," + item.ToString();
            }
            if (listbuyername.Count() > 0)
            {
                for (int x = 0; x < listbuyername.Count(); x++)
                {
                    DataView dv11 = new DataView();
                    dv11 = process.DefaultView;
                    dv11.RowFilter = "buyername= '" + listbuyername[x].ToString() + "'";
                    dt = dv11.ToTable();
                    newdt31.Merge(dt);
                }
                dt = newdt31;
                process = dt;

            }


            foreach (var item1 in chksearsonmaster.CheckedItems)
            {

                lssearson.Add(item1.ToString());
                //str = str + "," + item.ToString();
            }

            if (lssearson.Count() > 0)
            {
                for (int x = 0; x < lssearson.Count(); x++)
                {
                    DataView dv11 = new DataView();
                    dv11 = process.DefaultView;
                    dv11.RowFilter = "season= '" + lssearson[x].ToString() + "'";
                    dt = dv11.ToTable();
                    newdt311.Merge(dt);
                }
                dt = newdt311;
                process = dt;

            }
            //if (txtetfno.Text != "")
            //{
            //    DataView dv111 = new DataView();
            //    dv111 = dt.DefaultView;
            //    dv111.RowFilter = "etfno= '" + txtetfno.Text.Trim().ToUpper() + "'";
            //    dt = dv111.ToTable();
            //}

            //if (txtsmpleid.Text != "")
            //{
            //    DataView dv111 = new DataView();
            //    dv111 = dt.DefaultView;
            //    dv111.RowFilter = "SAMPLEID= '" + txtsmpleid.Text.Trim().ToUpper() + "'";
            //    dt = dv111.ToTable();
            //}

            this.Text = "SAMPLE CHART DETAILS";
            this.Enabled = true;
            if (dt.Rows.Count > 0)
            {
                if (chkusername.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "Username= '" + cmbusername.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                }
            }
            //gvcreatebomsampleplanning.DataSource = dtreport;
            gvsmlereport.DataSource = dt;
            Common.gridcolor2(gvsmlereport);
            gvsmlereport.Columns["isfabricclear"].Visible = false;
            gvsmlereport.Columns["istrimsclear"].Visible = false;
            lblcntcount.Text = dt.Rows.Count.ToString();

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvsmlereport.Columns.Add(btn);
            btn.HeaderText = "Details";
            btn.Text = "Click Me";
            btn.Name = "btnshowdetails";
            btn.UseColumnTextForButtonValue = true;



        }

        private void gvsmlereport_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsmlereport_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //btnshowdetails
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvsmlereport.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                txtsampleid_cp.Text = (gvsmlereport["sampleid", e.RowIndex].Value.ToString());
                txtsampleid_cp.Enabled = false;
                txtbrandname_cp.Text = (gvsmlereport["buyername", e.RowIndex].Value.ToString());

                txtbrandname_cp.Enabled = false;
                txtseason_cp.Text = (gvsmlereport["season", e.RowIndex].Value.ToString());
                txtseason_cp.Enabled = false;
                txtplanninghodate_cp.Text = (gvsmlereport["planningdate", e.RowIndex].Value.ToString());
                txtplanninghodate_cp.Enabled = false;

                txtprepareby_cp.Text = (gvsmlereport["USERNAME", e.RowIndex].Value.ToString());
                txtprepareby_cp.Enabled = false;

                txtfcyname_cp.Text = (gvsmlereport["factoryname", e.RowIndex].Value.ToString());
                txtfcyname_cp.Enabled = false;

                txtstylename_cp.Text = (gvsmlereport["buyerstyleno", e.RowIndex].Value.ToString());
                txtstylename_cp.Enabled = false;

                txtsmplestatus_cp.Text = (gvsmlereport["Sample Length Action", e.RowIndex].Value.ToString());
                txtsmplestatus_cp.Enabled = false;

                getcommentlistbysampleid(Convert.ToInt32(txtsampleid_cp.Text.Trim()));
                txtenquiryno.Text = getenquirynobysampleid(Convert.ToInt32(txtsampleid_cp.Text.Trim())).ToString();
                txtcompanytargetprice.Text = getgarmentcstingdetailsbysampleid(Convert.ToInt32(txtenquiryno.Text.Trim())).ToString();
                txtcompanytargetprice.ReadOnly = true;
                pnlcp.Visible = true;

            }

        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            pnlcp.Visible = false;
            //btnsearch.PerformClick();
        }

        private void btnaddcp_Click(object sender, EventArgs e)
        {
            //ADD CP VIEW :: 

            string _commenttype = string.Empty;
            if (rbtbuyercomment.Checked == true) { _commenttype = rbtbuyercomment.Text.ToUpper(); }
            if (rbtourcomment.Checked == true) { _commenttype = rbtourcomment.Text.ToUpper(); }
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            BO_Add_booking objfb = new BO_Add_booking();

            try
            {
                objfb.DATETIME = DateTime.Now;
                objfb.Commentlist = Convert.ToString(txtcomment1.Text.Trim().ToUpper());
                objfb.Username = Common.Username1;
                objfb.Sampleid = Convert.ToInt32(txtsampleid_cp.Text.Trim());
                objfb.Commenttype = _commenttype.ToUpper();
                objfb.Moqperqty = Convert.ToInt32(txtmoqperqty_merchant.Text.Trim());
                objfb.Moqpercolor = Convert.ToInt32(txtmoqpercolor_merch.Text.Trim());
                objfb.Leadtime = txtleadtime_merchant.Text.Trim();
                objfb.Fbprice = txtfbprice_merch.Text.Trim();
                objfb.Buyertargetprice = decimal.Zero;
                objfb.Companytargetprice = decimal.Zero;

                if (chktargetprice.Checked == true) { objfb.Buyertargetprice = Convert.ToDecimal(txtbuyertargetprice.Text.Trim()); }

                bal.insert_samplebuyercp("insert_samplebuyercp", objfb);

                txtcomment1.Text = "";
                txtleadtime_merchant.Text = "0";
                txtmoqperqty_merchant.Text = "0";
                txtmoqpercolor_merch.Text = "0";
                txtfbprice_merch.Text = "0";
                MessageBox.Show("Data Enter Successfully...!");
                getcommentlistbysampleid(Convert.ToInt32(txtsampleid_cp.Text.Trim()));



            }
            catch (Exception exp) { MessageBox.Show(exp.Message); }

        }

        private void Getlastrowbyid(int _sampleid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable getrow = new DataTable();

            getrow = bal.Getlastrowbyid("Getlastrowbyid", _sampleid);

            if (getrow.Rows.Count > 0)
            {

                bal.updateenquirynobysampleid("UpdateOrderqtybysampleid1", _sampleid, Convert.ToInt32(TXTACHIVEORDERQTY.Text.Trim()), Convert.ToInt32(getrow.Rows[0][0].ToString()));
            }


        }
        private void updateenquirynobysampleid(int _sampleid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            bal.updateenquirynobysampleid1("updateenquirynobysampleid", _sampleid, Convert.ToInt32(txtenquiryno.Text.Trim()));



        }
        private decimal getgarmentcstingdetailsbysampleid(int _sampleid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getcommentlicpbysmapleid("getgarmentcstingdetailsbysampleid", _sampleid);
            decimal _cstprice = 0;
            if (dt.Rows.Count > 0)
            {
                _cstprice = Convert.ToDecimal(dt.Rows[0][0].ToString());
            }
            return _cstprice;
        }
        private Int32 getenquirynobysampleid(int _sampleid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getcommentlicpbysmapleid("getenquirynobysampleid", _sampleid);
            Int32 _enquiryno = 0;
            if (dt.Rows.Count > 0)
            {
                _enquiryno = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            return _enquiryno;
        }

        private void getcommentlistbysampleid(int _sampleid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getcommentlicpbysmapleid("getcommentlicpbysmapleid", _sampleid);
            GVCPVIEW.DataSource = dt;
            Common.gridcolor2(GVCPVIEW);


        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvsmlereport.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvsmlereport.Rows.Count; i++)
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

        private void btnexporttoexcell_Click_1(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvsmlereport, sfd.FileName);
                MessageBox.Show("Data Exported");
            }

        }

        private void txtetfno_KeyDown_1(object sender, KeyEventArgs e)
        {
            txtsmpleid.Text = "";

            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking BAL = new BAL_booking();
                DataTable dt = new DataTable();

                dt = null;
                dt = BAL.GetSampleDetailsbyETFNOID("GetSampleDetailsbyETFNOID", txtetfno.Text.Trim());
                gvsmlereport.DataSource = dt;
                Common.gridcolor2(gvsmlereport);

            }
        }

        private void txtsmpleid_KeyDown_1(object sender, KeyEventArgs e)
        {
            txtetfno.Text = "";

            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking BAL = new BAL_booking();
                DataTable dt = new DataTable();

                dt = null;
                dt = BAL.GetSampleDetailsbyID1("GetSampleDetailsbyID", Convert.ToInt32(txtsmpleid.Text.Trim()));
                gvsmlereport.DataSource = dt;
                Common.gridcolor2(gvsmlereport);

            }

        }

        private void rbtourcomment_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            updateenquirynobysampleid(Convert.ToInt32(txtsampleid_cp.Text.Trim()));
            MessageBox.Show("ENQUIRY NO UPDATE SUCCESSFULLY...!");
        }

        private void txtcomment1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chktargetprice_CheckedChanged(object sender, EventArgs e)
        {
            if (chktargetprice.Checked == true) { pnltargetprice.Visible = true; txtbuyertargetprice.Text = "0"; }
            else if (chktargetprice.Checked == false) { pnltargetprice.Visible = false; txtbuyertargetprice.Text = "0"; }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true) { panel6.Visible = true; TXTACHIVEORDERQTY.Text = "0"; }
            else if (checkBox1.Checked == false) { panel6.Visible = false; TXTACHIVEORDERQTY.Text = "0"; }
        }

        private void BTNCLOSED_Click(object sender, EventArgs e)
        {

            Getlastrowbyid(Convert.ToInt32(txtsampleid_cp.Text.Trim()));
            MessageBox.Show("ENQUIRY CLOSED UPDATE SUCCESSFULLY...!");
            getcommentlistbysampleid(Convert.ToInt32(txtsampleid_cp.Text.Trim()));

        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        public void GetReadDataTable()
        {
        }
        private void btnbuyercp_Click(object sender, EventArgs e)
        {
            dtmerge_exportexcell = new DataTable();
            DataTable merge = new DataTable();
            DataTable merge1 = new DataTable();
            //DataTable dt1 = new DataTable();
            //dt1.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();

            foreach (DataGridViewRow dr in gvsmlereport.Rows)
            {

                Int32 _smpleid = Convert.ToInt32(dr.Cells["sampleid"].Value.ToString());
                dt = bal.getcommentlicpbysmapleid("getcommentlicpbysmapleid", _smpleid);

                dt1 = bal.MASTERfinalplanlist1cpBYsampleid1("MASTERfinalplanlist1cpBYsampleid1", _smpleid);

                merge1.Merge(dt1);

                merge = PivoteDataTable.Pivot(dt);

                merge1.Merge(merge);
                dtmerge_exportexcell.Merge(merge1);


            }

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
            }
        }

        private void chkusername_CheckedChanged(object sender, EventArgs e)
        {
            if (chkusername.Checked == true)
            {
                cmbusername.Enabled = true;
            }
            else if (chkusername.Checked == false)
            {
                cmbusername.Enabled = false;
            }
        }

        private void TXTETNO_KeyDown(object sender, KeyEventArgs e)
        {
            txtsmpleid.Text = "";
            txtetfno.Text = "";
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking BAL = new BAL_booking();
                DataTable dt = new DataTable();

                dt = null;
                dt = BAL.MASTERfinalplanlist1cpBYsampleid1("GetSampleDetailsbyetnoID",Convert.ToInt32(TXTETNO.Text.Trim()));
                gvsmlereport.DataSource = dt;
                Common.gridcolor2(gvsmlereport);

            }

        }
    }
}
public static class PivoteDataTable
{

    public static DataTable Pivot(this DataTable tbl)
    {
        var tblPivot = new DataTable();
        //tblPivot.Columns.Add(tbl.Columns[0].ColumnName);
        for (int i = 0; i < tbl.Rows.Count; i++)
        {
            tblPivot.Columns.Add(Convert.ToString(tbl.Rows[i]["DATETIME"].ToString()) + "/" + Convert.ToString(tbl.Rows[i]["TYPE"].ToString()));
        }
        var r = tblPivot.NewRow();
        for (int col = 0; col < tbl.Rows.Count; col++)
        {
            //r[col] = tbl.Rows[col][3].ToString();
            r[col] = tbl.Rows[col][2].ToString();


        }
        tblPivot.Rows.Add(r);
        return tblPivot;
    }
}