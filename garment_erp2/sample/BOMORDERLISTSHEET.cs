using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.Net.Mail;
using System.Net;

namespace garment_erp2.sample
{
    public partial class BOMORDERLISTSHEET : Form
    {

        DataTable sendingmerg = new DataTable();
        public BOMORDERLISTSHEET()
        {
            InitializeComponent();
        }

        private void BOMORDERLISTSHEET_Load(object sender, EventArgs e)
        {
            bind_categoryname();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_categoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategoryname("bindtrimscategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "trimscategoryname";
                ddlcategoryname.ValueMember = "trimscategoryid";

            }
        }

        private void ddlitemname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemname_SelectedValueChanged(object sender, EventArgs e)
        {
            gvbom_FB.Columns.Clear();
            if (ddlcategoryname.SelectedValue.ToString() == "1")
            {
                bind_bomorderlist_fabric();
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "2")
            {
                bind_bomorderlist__sewingitem();
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "3")
            {
                bind_bomorderlist__sewingitem();
            }
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();


            gvbom_FB.Columns.Add(btn);
            btn.HeaderText = "Stock Reserve";
            btn.Text = "Click Me";
            btn.Name = "btnstockreserve";
            btn.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


            gvbom_FB.Columns.Add(btn1);
            btn1.HeaderText = "Onthe Way Reserve";
            btn1.Text = "Click Me";
            btn1.Name = "btnonthewayreserve";
            btn1.UseColumnTextForButtonValue = true;


        }

        private void bind_bomorderlist__sewingitem()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvbom_FB.DataSource = dt;
            dt = bal._bmlist_fabric("_bmlist_fabric", Convert.ToInt32(ddlitemname.SelectedValue.ToString()), Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvtrimsorderlist.DataSource = dt;
                Common.gridcolor2(gvtrimsorderlist);

            }

        }

        private void bind_bomorderlist_fabric()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvbom_FB.DataSource = dt;
            if (ddlitemname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal._bmlist_fabric("_bmlist_fabric", Convert.ToInt32(ddlitemname.SelectedValue.ToString()), Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    pnltrimsorderlist.Visible = true;
                    gvbom_FB.DataSource = dt;
                    Common.gridcolor2(gvbom_FB);

                }
            }

        }

        private void bind_FABRICITEMLIST()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            if (ddlcategoryname.SelectedValue.ToString() != "")
            {
                dt = bal._bmlist_fabric("bindcategoryname", Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()), Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    ddlitemname.Enabled = true;
                    ddlitemname.DataSource = dt;
                    ddlitemname.DisplayMember = "subcategoryname";
                    ddlitemname.ValueMember = "trimssubcategoryid";

                }
            }

        }
        private void ddlcategoryname_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlcategoryname.SelectedValue.ToString() == "1")
            {

                bind_FABRICITEMLIST(); PNLFBORDERLIST.BringToFront(); PNLFBORDERLIST.Visible = true;
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "2")
            {
                pnltrimsorderlist.Visible = true; pnltrimsorderlist.BringToFront(); bind_FABRICITEMLIST();
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "3")
            {
                pnltrimsorderlist.Visible = true; pnltrimsorderlist.BringToFront(); bind_FABRICITEMLIST();
            }
        }

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gvbom_FB_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void gvbom_FB_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private void sendingmailtomerchandiser(DataTable sendingmail)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = sendingmail;
            if (dt.Rows.Count > 0)
            {
                string _fromemailid = (dt.Rows[0]["USERNAME"].ToString());
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=2>");

                // headers.
                sb.Append(tab + tab + tab + "<tr>");

                foreach (DataColumn dc in dt.Columns)
                {
                    sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
                }

                sb.AppendLine("</tr>");

                // data rows
                foreach (DataRow dr in dt.Rows)
                {
                    sb.Append(tab + tab + tab + "<tr>");

                    foreach (DataColumn dc in dt.Columns)
                    {
                        string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
                        sb.AppendFormat("<td>{0}</td>", cellValue);
                    }

                    sb.AppendLine("</tr>");
                }

                sb.AppendLine(tab + tab + "</table>");
                sb.AppendLine(tab + "</body>");
                sb.AppendLine("</html>");
                string _companyid = Common.companyid;
                try
                {
                    SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                    client.Port = 587;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashions4ever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    msg.To.Add("merchandising3@eurotrs.ae" + "," + Common.companyid);
                    msg.From = new MailAddress("erp@fashions4ever.ae");
                    msg.Subject = "FABRIC PURCHASE ORDER REQUEST";
                    msg.IsBodyHtml = true;
                    msg.Body = sb.ToString();


                    client.Send(msg);
                    MessageBox.Show("Successfully Sent Message.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvbom_FB.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            //ORDER PLACE REQUEST

            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal1 = new BAL_booking();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want to send requisition to fabric dept. ?", "Requisition FOR Purchase Fabric Goods?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    Int32 _bookno = 0;
                    foreach (DataGridViewRow dr in gvbom_FB.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _bookno = Convert.ToInt32(dr.Cells["styleorderid"].Value.ToString());


                                var getitembookeddetails = (from x in context.createbomdetails
                                                            where x.bomitemid == Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString())
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (createbomdetail bitem in getitembookeddetails)
                                    {
                                        bitem.status = "ORDER PLACE";
                                    }
                                    try
                                    {
                                        context.SubmitChanges();

                                        DataTable dtsend = new DataTable();
                                        dtsend = bal1.IU_bomlist("SENDINGMAILTOFABRICDEPTBYBOMITEMID", Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString()));
                                        sendingmerg.Merge(dtsend);


                                    }
                                    catch (Exception e1)
                                    {
                                        Console.WriteLine(e1);
                                    }


                                }
                            }
                        }
                    }
                    MessageBox.Show("SELECTED ITEM ORDER PLACED", "FABRIC ORDER", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                bind_bomorderlist_fabric();
                sendingmailtomerchandiser(sendingmerg);
                Clear_Grid_Check();

            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }


        }

        private void btnreservefromstock_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvbom_FB.Rows)
            {
                if (dr1.Cells[0].Value != null)
                {
                    Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());


                    try
                    {
                        if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            int i = 0;
                            foreach (DataGridViewRow dr in gvbom_FB.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    i++;
                                }
                            }
                            if (i > 1)
                            { MessageBox.Show("please select any one record"); Clear_Grid_Check(); break; }
                            if (i > 0)
                            {
                                int[] OrderIdList = new int[i];
                                int j = 0;
                                foreach (DataGridViewRow dr in gvbom_FB.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                        j++;
                                    }
                                }
                                if (j > 0)
                                {
                                    BAL_booking bal = new BAL_booking();
                                    DataTable dt = new DataTable();
                                    dt = bal.getstocklistbyetfnoandcolor("getstocklistbyetfnoandcolor", dr1.Cells["ETFNO"].Value.ToString().Trim(), dr1.Cells["COLOR"].Value.ToString().Trim());
                                    if (dt.Rows.Count > 0)
                                    {
                                        fabric.reservefabricfrombom p = new garment_erp2.fabric.reservefabricfrombom();

                                        //p.mode = "Insert";
                                        p.OrderIdList = OrderIdList;
                                        p._mode = "RESERVE_BOMLIST";
                                        p._BOOKNO = Convert.ToInt32(dr1.Cells["BOOKNO"].Value.ToString());
                                        p.Show();
                                        this.Close();
                                    }

                                    else
                                    {
                                        MessageBox.Show("No STOCK FOUND ! Selected Record !", "Error");

                                    }

                                }
                                else
                                {
                                    MessageBox.Show("No record selected!", "Error");

                                }
                            }
                            Clear_Grid_Check();
                        }
                    }
                    catch (Exception ex)
                    {
                        Clear_Grid_Check();
                        MessageBox.Show(ex.Message, "Error");
                    }

                }
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            //RESERVE FROM ONTHEWAY QTY
        }

        private void gvbom_FB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            gvbom_FB.Enabled = true;

            
            if (e.ColumnIndex == gvbom_FB.Columns["btnstockreserve"].Index && e.RowIndex >= 0)
            {
                
                lblbomitemid.Text= (gvbom_FB["bomitemid", e.RowIndex].Value.ToString());
                lblbomqty.Text = (gvbom_FB["REQ  QTY", e.RowIndex].Value.ToString());


                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Getonthewaystock_byetfnocolor("GETONETHEWAYSTOCKDETAILS1", (gvbom_FB["etfno", e.RowIndex].Value.ToString()), (gvbom_FB["color", e.RowIndex].Value.ToString()));
                if (dt.Rows.Count > 0)
                {

                    pnlr.Visible = true;
                    pnlfbstockreserve.Visible = true;
                    pnlfbstockreserve.BringToFront();
                    gvbom_FB.Enabled = false;
                    
                    gvavailabelstock.DataSource = dt;
                    Common.gridcolor1(gvavailabelstock);



                }
                else
                {
                    MessageBox.Show("ITEM DETAILS NOT FOUND");
                }
            }
            else if (e.ColumnIndex == gvbom_FB.Columns["btnonthewayreserve"].Index && e.RowIndex >= 0)
            {
                
                lblbomitemid.Text= (gvbom_FB["bomitemid", e.RowIndex].Value.ToString());
                lblbomqty.Text = (gvbom_FB["REQ  QTY", e.RowIndex].Value.ToString());
                
                
                //DataTable dt = new DataTable();
                //dt = bal.Getonthewaystock_byetfnocolor("GETONETHEWAYSTOCKDETAILS1", (gvbom_FB["etfno", e.RowIndex].Value.ToString()), (gvbom_FB["color", e.RowIndex].Value.ToString()));

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Getonthewaystock_byetfnocolor_CHECK("chkeckgetonthewayqtylist", (gvbom_FB["etfno", e.RowIndex].Value.ToString()), (gvbom_FB["color", e.RowIndex].Value.ToString()));
                if (dt.Rows.Count > 0)
                {    pnlr.Visible = true;
                    pnlonthewayreserve.Visible = true;
                    pnlonthewayreserve.BringToFront();
                    gvonthewaystock.Enabled = false;
                    gvonthewaystock.DataSource = dt; Common.gridcolor2(gvonthewaystock); txtlponoontheway.Text = dt.Rows[0]["lpono"].ToString(); 
                
                }
                else
                {
                    MessageBox.Show("ITEM DETAILS NOT FOUND");
                }
            }
            
        }

        private void btnfbclosed_Click(object sender, EventArgs e)
        {

            pnlr.Visible = false;
            pnlfbstockreserve.Visible = false;
            pnlonthewayreserve.Visible = false;
            gvbom_FB.Enabled = true;

        }

        private void button6_Click(object sender, EventArgs e)
        {

            pnlr.Visible = false;
            pnlfbstockreserve.Visible = false;
            pnlonthewayreserve.Visible = false;
            gvbom_FB.Enabled = true;
        }

        private void tbreservelist_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnfbclosed_Click_1(object sender, EventArgs e)
        {

            pnlr.Visible = false;
            pnlfbstockreserve.Visible = false;
            pnlonthewayreserve.Visible = false;
            gvbom_FB.Enabled = true;
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            pnlr.Visible = false;
            pnlfbstockreserve.Visible = false;
            pnlonthewayreserve.Visible = false;
            gvbom_FB.Enabled = true;
        }
    }
}
