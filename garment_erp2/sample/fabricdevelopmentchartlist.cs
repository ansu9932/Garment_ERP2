using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Net.Mail;
using System.Net;
using garment_erp2.App_Code;
using System.Drawing.Imaging;

namespace garment_erp2.sample
{
    public partial class fabricdevelopmentchartlist : Form
    {
        public fabricdevelopmentchartlist()
        {
            InitializeComponent();
        }

        private void fabricdevelopmentchartlist_Load(object sender, EventArgs e)
        {
            BIND_BRANDNAME(); BIND_BRANDNAME1();
            bind_openenquiry(); bind_season();
            BIND_MERCHLIST(); Bind_Supplier();
            bind_season(); bind_season1();
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_season1()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getenquirylistbySEASON");
            if (dt.Rows.Count > 0)
            {

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    CHKSEASON.Items.Add(dt.Rows[k]["SEASON"].ToString());
                }
            }
        }
        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                txtseason.DataSource = dt;
                txtseason.DisplayMember = "season";
                txtseason.ValueMember = "season";

            }
        }
        private void Bind_Supplier()
        {

            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            dt = balsup.selectall("selectall", objsup);

            if (dt.Rows.Count > 0)
            {
                txtsuppliername.DataSource = dt;
                txtsuppliername.DisplayMember = "suppliername";
                txtsuppliername.ValueMember = "supplierid";


            }

        }

        private void BIND_MERCHLIST()
        {
            chkmerchlist.Items.Clear();
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist2("getalluserbyenquirystatus", "OPEN");
            for (int k = 0; k < dt.Rows.Count; k++)
            {
                chkmerchlist.Items.Add(dt.Rows[k]["USERNAME"].ToString());
            }
        }
        private void BIND_BRANDNAME1()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("selectbrandname_developmentchart");
            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    CHKBRANDNAME.Items.Add(dt.Rows[k]["brandname"].ToString());
                }
            }
        }
        private void BIND_BRANDNAME()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.IU_bomlist1("newcollectionmerch");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlbrandname.DataSource = dt;
            //    ddlbrandname.DisplayMember = "brandname";
            //    ddlbrandname.ValueMember = "brandname";
            //}

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly("GetBrandProfile");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";

            }
        }
        private void BIND_DEVELOPMENTMERCH()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.IU_bomlist1("GETUSERFORDEVELOPMENT");
            //if (dt.Rows.Count > 0)
            //{

            //    ddlmerch.DataSource = dt;
            //    ddlmerch.DisplayMember = "USERNAME";
            //    ddlmerch.ValueMember = "USERNAME";
            //}
        }

        private void txttargetdate_ValueChanged(object sender, EventArgs e)
        {

        }
        private bool Validation_Development()
        {
            bool flag = false;

            try
            {

                if (ddlbrandname.Text.ToString().Trim() == "" || ddlbrandname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BrandName!"); ddlbrandname.Focus();
                }
                else if (txtseason.Text.ToString().Trim() == "" || txtseason.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Season!"); txtseason.Focus();
                }
                else if (txtseasonyear.Text.ToString().Trim() == "" || txtseasonyear.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Season Year!"); txtseasonyear.Focus();
                }

                else if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtcolor.Focus();
                }

                else if (txtstylereferenceno.Text.ToString().Trim() == "" || txtstylereferenceno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required StyleReference!"); txtstylereferenceno.Focus();
                }

                else if (txtswatchenquirydetails.Text.ToString().Trim() == "" || txtswatchenquirydetails.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Swatch Details!"); txtswatchenquirydetails.Focus();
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
        private void btnAddItem1_Click(object sender, EventArgs e)
        {
            garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Validation_Development().Equals(true))
            {
                string fpath = txtpath.Text;
                string[] str = txtpath.Text.ToString().Split('\\');
                fname = str[str.Length - 1];


                string _enquirytype = string.Empty;
                if (rbtswatchenquiry.Checked == true) { _enquirytype = rbtswatchenquiry.Text.Trim().ToUpper(); }
                else if (rbtsamplelengthrequired.Checked == true) { _enquirytype = rbtsamplelengthrequired.Text.Trim().ToUpper(); }
                sampleinquirydetail s = new sampleinquirydetail()
              {
                  referenceno = txtstylereferenceno.Text.ToUpper(),
                  brandname = ddlbrandname.Text.Trim().ToUpper(),
                  color = txtcolor.Text.Trim().ToUpper(),
                  enquirystatus = "OPEN",
                  targetdate = txttargetdate.Text,
                  season = txtseason.Text.Trim().ToUpper() + txtseasonyear.Text.Trim().ToUpper(),
                  swatchenquiryremark = txtswatchenquirydetails.Text.Trim().ToUpper(),
                  enquirydate = DateTime.Now,
                  regid = Common.UserID,
                  filename = fname.ToString(),
                  enquirytype = _enquirytype,
                  etfno = txtetfno.Text.Trim().ToUpper(),
                  

              };
                context.sampleinquirydetails.InsertOnSubmit(s);
                context.SubmitChanges();
                if (s.inquiryno > 0)
                {
                    //str = fname.Split('.');
                    //string fext = str[str.Length - 1];
                    //fname = txtBillNo.Text.Trim() + "." + fext.Trim();

                    //File saving structur -- Supplier Name >> Bill No >> file name
                    if (fpath != "")
                    {
                        if (System.IO.File.Exists(txtpath.Text))
                        {
                            //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 

                            if (!System.IO.Directory.Exists(Application.StartupPath + "\\DEVELOPMENT_IMAGE\\" + s.inquiryno.ToString() + fname.Trim().ToUpper()))
                            {
                                System.IO.Directory.CreateDirectory(Application.StartupPath + "\\DEVELOPMENT_IMAGE\\" + s.inquiryno.ToString() + fname.Trim().ToUpper());
                            }

                            //Save file as Image_Path = fname;
                            //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
                            string path1 = Application.StartupPath + "\\DEVELOPMENT_IMAGE\\" + s.inquiryno.ToString() + fname.Trim().ToUpper();

                            int iHeight = 0;
                            int iWidth = 0;
                            int tHeight = 0;
                            int tWidth = 0;
                            int borderHeight = 0;
                            int borderWidth = 0;
                            int borderSize = 5;
                            System.Drawing.Image image = System.Drawing.Image.FromFile(txtpath.Text.ToString());
                            iHeight = image.Height;
                            iWidth = image.Width;
                            tHeight = 533;
                            tWidth = 393;
                            // create the actual thumbnail image 
                            borderHeight = tHeight;
                            borderWidth = tWidth;
                            //resize by calling function and passing size parameters 
                            System.Drawing.Image thumbnailimage = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);

                            pb.Image.Save(path + "\\" + fname);
                            //thumbnailimage.Save(path);
                            pb.Image = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);
                        }
                    }

                    fabricdevelopmentdetail f = new fabricdevelopmentdetail()
                    {
                        datetime = DateTime.Now.ToString("MM/dd/yyyy"),
                        inquiryno = s.inquiryno,
                        regid = Common.UserID,

                    };
                    context.fabricdevelopmentdetails.InsertOnSubmit(f);
                    context.SubmitChanges();
                    //developmentchart d = new developmentchart()
                    //{
                    //    enquiryno = s.inquiryno,
                    //    developmentid = f.developmentno,
                    //    datetime = DateTime.Now,
                    //};
                    //context.developmentcharts.InsertOnSubmit(d);
                    //context.SubmitChanges();

                    //sendingmailtofabricdept(s.inquiryno);
                    MessageBox.Show(s.inquiryno + "  ENQUIRY NUMBER GENERATED", "ENQUIRY");

                }

                txtswatchenquirydetails.Text = "";
                txttargetdate.Text = "";
                txtseason.Text = "";
                txtcolor.Text = "";
                bind_openenquiry();
            }
        }

        private void sendingmailtofabricdept(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.IU_bomlist("getenquirydetailsbyid", p);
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

            try
            {
                SmtpClient client = new SmtpClient("smtp.fashionsforever.ae");
                client.Port = 587;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();
                msg.To.Add("erp@fashions4ever.ae");
                msg.From = new MailAddress("erp@fashions4ever.ae");
                msg.Subject = "DEVELOPMENT CHART";
                //msg.Body = "demo";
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
        private void bind_openenquiry()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist1111("getswatchenquirydetailsbyopen");
            gvDetailsopen.DataSource = dt;
            Common.gridcolor2(gvDetailsopen);
            gvDetailsopen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            gvDetailsopen.Columns.Add(btn);
            btn.HeaderText = "CHAT..";
            btn.Text = "CHAT..!";
            btn.Name = "btnbalpcslist";
            btn.UseColumnTextForButtonValue = true;
            
        }
        private void getswatchenquirydetailsbyopen_inquiry()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist11("getswatchenquirydetailsbyopen_inquiry", Convert.ToInt32(TXTSEARCHENQUIRYNO.Text.Trim()));
            gvDetailsopen.DataSource = dt;
            Common.gridcolor2(gvDetailsopen);
            gvDetailsopen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }
        private void getswatchenquirydetailsbyopen_developmentno()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist11("getswatchenquirydetailsbyopen_developmentno", Convert.ToInt32(txtmaindevno.Text.Trim()));
            gvDetailsopen.DataSource = dt;
            Common.gridcolor2(gvDetailsopen);
            gvDetailsopen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void txtenquirycustomerremark_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                dt = null;
                dt = bind_databyenquiryno(Convert.ToInt32(txtenquirycustomerremark.Text));
                gvcustomerrespons.DataSource = dt;
                //gvcustomerrespons.Columns["devlist"].Visible = false;  
                Common.gridcolor2(gvcustomerrespons);

                gvcustomerrespons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtenquirycustomerremark.Text));
                txtswatremarksubmission.Text = dt1.Rows[0][0].ToString();
                
            }
        }

        private void txtsearchcuttingsendtocustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //string path1 = Application.StartupPath + "\\DEVELOPMENT_IMAGE\\" + txtsearchcuttingsendtocustomer.Text.Trim() + ".png";
                //pb_cuttingsendtocustomer.Image=System.drawing.image.fromfile ("C:\Users\MyName \My Pictures\MyPicture.jpg" )
                
                //pb_cuttingsendtocustomer.Image = System.Drawing.Image.FromFile(Application.StartupPath + "\\DEVELOPMENT_IMAGE\\" + txtsearchcuttingsendtocustomer.Text.Trim() + ".png");

                GVCUTTINGLIST.DataSource = null;
                DataTable dt = new DataTable();
                dt = null;
                dt = bind_databyenquiryno(Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
                GVCUTTINGLIST.DataSource = dt;
                //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
                Common.gridcolor2(GVCUTTINGLIST);

                GVCUTTINGLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                txtswatchenquiry_cuttingsendtocustomer.Text = "";
                DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
                if (dt1.Rows.Count > 0)
                {
                    txtswatchenquiry_cuttingsendtocustomer.Text = dt1.Rows[0][0].ToString();
                }
                refresh();
            }

        }

        private void CHKAWBNO_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKAWBNO.Checked == true)
            {
                groupBox1.Text = "VIA AWB NO";
                groupBox1.Enabled = true;
            }
            else if (CHKAWBNO.Checked == false)
            {
                groupBox1.Text = "GROUP BOX";
                groupBox1.Enabled = false;
            }
        }

        private void GVCUTTINGLIST_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }

        private void GVCUTTINGLIST_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void btnaccept_Click(object sender, EventArgs e)
        {


        }

        private void TXTSEARCHENQUIRYNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //DataTable dt = new DataTable();
                //dt = null;
                //dt = bind_databyenquiryno(Convert.ToInt32(TXTSEARCHENQUIRYNO.Text));
                //gvDetailsopen.DataSource = dt;
                ////gvDetailsopen.Columns["devlist"].Visible = false;  


                //gvDetailsopen.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                //gvDetailsopen.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                //gvDetailsopen.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                //gvDetailsopen.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvDetailsopen.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvDetailsopen.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                //gvDetailsopen.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                //this.gvDetailsopen.GridColor = Color.Black;
                //this.gvDetailsopen.BorderStyle = BorderStyle.FixedSingle;
                //this.gvDetailsopen.CellBorderStyle =
                //    DataGridViewCellBorderStyle.Single;
                //this.gvDetailsopen.RowHeadersBorderStyle =
                //    DataGridViewHeaderBorderStyle.Single;
                //this.gvDetailsopen.ColumnHeadersBorderStyle =
                //    DataGridViewHeaderBorderStyle.Single;

                getswatchenquirydetailsbyopen_inquiry();

            }
        }

        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt2 = new DataTable();
                //dt2 = bal.IU_fabricdetails3("developmentchartlistbydevelopmentid", Convert.ToInt32(textBox6.Text));
                dt2 = bind_databydevelopmentno(Convert.ToInt32(textBox6.Text));
                GVDEVELOPWITHMILL.DataSource = dt2;
                //GVDEVELOPWITHMILL.Columns["devlist"].Visible = false;  

                Common.gridcolor2(GVDEVELOPWITHMILL);
                GVDEVELOPWITHMILL.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt1 = balacc.checklist_pomislist11("getswatchdetails_developentno", Convert.ToInt32(textBox6.Text));
                txtswatchenquiry_developwithmiill.Text = dt1.Rows[0][0].ToString();


                txtinquiry_developerwithmill.Text = "";


                //inserfabricdevelopmentchart(Convert.ToInt32(textBox6.Text));
            }
        }
        private bool CheckAwbno()
        {
            bool flag = false;

            try
            {

                if (txtawbno.Text.ToString().Trim() == "" || txtawbno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Awbno!"); txtawbno.Focus();
                }
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_fabricdetails("getfabricawbno", txtawbno.Text.Trim().ToString());
                if (dt.Rows.Count > 0)
                {
                    if (Common.userfirmname1 == dt.Rows[0]["username"].ToString())
                    {
                        MessageBox.Show(txtawbno.Text + " awbno already exist!!.", "AWBNO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(txtawbno.Text + " awbno already entered by  " + dt.Rows[0]["username"].ToString() + "", "warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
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
        private void btndevelopwithmill_Click(object sender, EventArgs e)
        {
            //develop with mill by euro buyer
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _enquieryusernaem = "";
            var GETENQUIRY = (from x in context.fabricdevelopmentdetails
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              where x.developmentno == Convert.ToInt32(textBox6.Text)
                              select new
                              {
                                  x2.username,
                                  x.inquiryno,
                              }).ToList();
            if (GETENQUIRY.Count() > 0)
            {
                _enquieryusernaem = GETENQUIRY[0].username.ToUpper();

            }

            BO_Add_ImportExportMerch objcourier = new BO_Add_ImportExportMerch();
            BAL_ImportExportMerch balcourier = new BAL_ImportExportMerch();
            DataTable dt = new DataTable();

            objcourier.AWBNO = TXTFABAWBNO.Text.Trim();
            objcourier.SupplierName = txtsuppliername.Text.Trim().ToString();
            objcourier.Weight = TXTFABWEIGHT.Text.Trim();
            objcourier.Sender = Common.Username1;
            objcourier.Remark = TXTFABREMARK.Text.Trim().ToUpper();
            objcourier.Received = txtsuppliername.Text.Trim().ToUpper();
            objcourier.NOOfPacking = txtnoofpack.Text.Trim().ToUpper();
            objcourier.Couriertype = ddlfabcouriertype.Text.Trim();
            objcourier.COLOR = txtfabcolor.Text.Trim().ToUpper();

            try
            {
                dt = balcourier.IU_ImportExportFabric("insert", objcourier);
                inserfabricdevelopmentchart(Convert.ToInt32(textBox6.Text));

                //BAL_booking bal = new BAL_booking();
                //DataTable dt2 = new DataTable();

                //dt2 = bind_databydevelopmentno(Convert.ToInt32(textBox6.Text));
                //GVDEVELOPWITHMILL.DataSource = dt2;

                if (textBox6.Text != "")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt2 = new DataTable();
                    //dt2 = bal.IU_fabricdetails3("developmentchartlistbydevelopmentid", Convert.ToInt32(textBox6.Text));
                    dt2 = bind_databydevelopmentno(Convert.ToInt32(textBox6.Text));
                    GVDEVELOPWITHMILL.DataSource = dt2;
                    //GVDEVELOPWITHMILL.Columns["devlist"].Visible = false;  

                    Common.gridcolor2(GVDEVELOPWITHMILL);
                    GVDEVELOPWITHMILL.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt1 = balacc.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(textBox6.Text));
                    txtswatchenquiry_developwithmiill.Text = dt1.Rows[0][0].ToString();

                }
                else if (txtinquiry_developerwithmill.Text != "")
                {
                    GVDEVELOPWITHMILL.DataSource = null;
                    dt = new DataTable();
                    dt = null;
                    dt = bind_databyenquiryno(Convert.ToInt32(txtinquiry_developerwithmill.Text));
                    GVDEVELOPWITHMILL.DataSource = dt;
                    //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
                    Common.gridcolor2(GVDEVELOPWITHMILL);

                    GVDEVELOPWITHMILL.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
                    txtswatchenquiry_developwithmiill.Text = dt1.Rows[0][0].ToString();


                }

                MessageBox.Show("Data Entered Successfully");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void inserfabricdevelopmentchart(Int32 developno)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _enquieryusernaem = "";
            var GETENQUIRY = (from x in context.fabricdevelopmentdetails
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              where x.developmentno == Convert.ToInt32(textBox6.Text)
                              select new
                              {
                                  x2.username,
                                  x.inquiryno,
                              }).ToList();
            if (GETENQUIRY.Count() > 0)
            {
                _enquieryusernaem = GETENQUIRY[0].username.ToUpper();

            }

            developmentchart d = new developmentchart()
            {
                awbno = TXTFABAWBNO.Text,
                charges = decimal.Zero,
                color = txtfabcolor.Text,
                datetime = DateTime.Now,
                developtype = "DEVELOP WITH MILL",
                sender = Common.Username1,
                receiver = txtsuppliername.Text,
                remark = TXTFABREMARK.Text.Trim(),
                suppliername = txtsuppliername.Text,
                weight = txtweight.Text,
                developmentid = Convert.ToInt32(textBox6.Text),
                enquiryno = Convert.ToInt32(GETENQUIRY[0].inquiryno),
                merchandisername = GETENQUIRY[0].username,
                updatetime = DateTime.Now.ToString(),
                couriertype = ddlfabcouriertype.Text.Trim(),
                developmentprocess = txtdevelopprocess.Text.Trim().ToUpper(),
                targetdate = Convert.ToString(Convert.ToDateTime(dtpdevelopmilldate.Text).ToString("dd/MMM/yyyy")),
                regid = Common.UserID,

            };
            context.developmentcharts.InsertOnSubmit(d);
            context.SubmitChanges();
            GVDEVELOPWITHMILL.DataSource = bind_databydevelopmentno(Convert.ToInt32(textBox6.Text));
            //GVDEVELOPWITHMILL.Columns["devlist"].Visible = false;  
            Common.gridcolor2(GVDEVELOPWITHMILL);

        }
        public void grid_color1()
        {

        }
        private void btnshowroomsave_Click(object sender, EventArgs e)
        {
            string _enquieryusernaem = "";
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var GETENQUIRY = (from x in context.fabricdevelopmentdetails
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              where x.developmentno == Convert.ToInt32(textBox3.Text)
                              select new
                              {
                                  x2.username,
                                  x.inquiryno,
                                  x.developmentno,
                              }).ToList();
            if (GETENQUIRY.Count() > 0)
            {
                _enquieryusernaem = GETENQUIRY[0].username.ToUpper();

            }
            developmentchart d = new developmentchart()
            {
                etfno = txtshowroometf.Text.Trim(),
                charges = decimal.Zero,
                color = txtshowroomcolor.Text.Trim(),
                datetime = DateTime.Now,
                developtype = "SHOW ROOM COLLECTION TO MERCHANDISER",
                sender = Common.Username1,
                receiver = _enquieryusernaem.ToUpper(),
                remark = txtshowroomremark.Text.Trim(),
                optionref = txtshowroomoption.Text.Trim(),
                developmentid = Convert.ToInt32(textBox3.Text),
                enquiryno = Convert.ToInt32(GETENQUIRY[0].inquiryno),
                merchandisername = Common.Username1,
                developmentprocess = txtshowroomremark.Text.Trim().ToUpper(),
            };
            context.developmentcharts.InsertOnSubmit(d);
            context.SubmitChanges();
            txtshowroometf.Text = "";
            txtshowroomoption.Text = "";
            txtshowroomcolor.Text = "";
            gvshowroomcollection.DataSource = bind_databydevelopmentno(Convert.ToInt32(textBox3.Text));
            //gvshowroomcollection.Columns["devlist"].Visible = false;  

            if (txtenquiry_showroomcollection.Text != "")
            {
                gvshowroomcollection.DataSource = null;
                DataTable dt = new DataTable();
                dt = null;
                dt = bind_databyenquiryno(Convert.ToInt32(txtenquiry_showroomcollection.Text));
                gvshowroomcollection.DataSource = dt;
                //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
                Common.gridcolor2(gvshowroomcollection);


                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtenquiry_showroomcollection.Text));
                txtswatchenquiry_showroommil.Text = dt1.Rows[0][0].ToString();

            }
            else
            {

                DataTable dt = new DataTable();
                dt = null;

                dt = bind_databydevelopmentno(Convert.ToInt32(textBox3.Text));
                gvshowroomcollection.DataSource = dt;
                //gvshowroomcollection.Columns["devlist"].Visible = false;  
                gvshowroomcollection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                Common.gridcolor2(gvshowroomcollection);
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt1 = balacc.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(textBox3.Text));
                txtswatchenquiry_showroommil.Text = dt1.Rows[0][0].ToString();

            }
            gvshowroomcollection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }

        public DataTable bind_databyenquiryno(Int32 _enq)
        {
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = null;
            //gvDetailsopen.DataSource = null;
            //dt = bal.IU_bomlist("binddatebyenquiryno", _enq);
            //return dt;


            DataTable dt = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            dt = null;
            gvDetailsopen.DataSource = null;
            dt = bal.checklist_pomislist11("GETDEVELOPMENTDETAILSBYENQUIRYNO1", _enq);
            return dt;


        }
        public DataTable bind_databydevelopmentno(Int32 _dev)
        {
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = null;
            //gvDetailsopen.DataSource = null;
            //dt = bal.IU_bomlist("binddatebydevelopno", _dev);
            //return dt;

            DataTable dt = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            dt = null;
            gvDetailsopen.DataSource = null;
            dt = bal.checklist_pomislist11("GETDEVELOPMENTDETAILSBYDEVELOPNO1", _dev);
            return dt;


        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                dt = null;

                dt = bind_databydevelopmentno(Convert.ToInt32(textBox3.Text));
                gvshowroomcollection.DataSource = dt;
                //gvshowroomcollection.Columns["devlist"].Visible = false;  
                gvshowroomcollection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                Common.gridcolor2(gvshowroomcollection);

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt1 = balacc.checklist_pomislist11("getswatchdetails_developentno", Convert.ToInt32(textBox3.Text));
                txtswatchenquiry_showroommil.Text = dt1.Rows[0][0].ToString();
                txtenquiry_showroomcollection.Text = "";
            }
        }

        private void btnupdatecustomerremark_Click(object sender, EventArgs e)
        {

        }

        private void btnupdatecustomerremark_Click_1(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            //enquiry closing 
            string _enquirystatus = "";

            if (rbtpass.Checked == true)
            {
                _enquirystatus = "PASS";
            }
            else if (rbtfail.Checked == true)
            {
                _enquirystatus = "FAIL";
            }
            else if (rbtdrop.Checked == true)
            {
                _enquirystatus = "DROP";
            }

            var getdevelopno = (from x in context.developmentcharts
                                where x.enquiryno == Convert.ToInt32(txtenquirycustomerremark.Text)
                                select new
                                {
                                    x.developmentid
                                }).ToList();

            var GETENQUIRY = (from x in context.sampleinquirydetails
                              where x.inquiryno == Convert.ToInt32(txtenquirycustomerremark.Text)
                              select x).ToList();
            if (GETENQUIRY.Count() > 0)
            {
                foreach (App_Code.sampleinquirydetail sm in GETENQUIRY)
                {
                    sm.result = _enquirystatus;
                    sm.finalremark = txtfinalremark.Text.Trim().ToUpper();
                    sm.orderqty = txtorderqty.Text;
                    context.SubmitChanges();
                }
                developmentchart dv = new developmentchart()
                {
                    customerremark = txtfinalremark.Text.Trim().ToUpper(),
                    datetime = DateTime.Now,
                    merchandisername = Common.Username1,
                    enquiryno = Convert.ToInt32(txtenquirycustomerremark.Text.Trim()),
                    regid = Common.UserID,
                    developmentid = getdevelopno[0].developmentid,


                };
                context.developmentcharts.InsertOnSubmit(dv);
                context.SubmitChanges();

                DataTable dt = new DataTable();
                dt = null;
                dt = bind_databyenquiryno(Convert.ToInt32(txtenquirycustomerremark.Text));
                gvcustomerrespons.DataSource = dt;
                //gvcustomerrespons.Columns["devlist"].Visible = false;  
                Common.gridcolor2(gvcustomerrespons);

                gvcustomerrespons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtenquirycustomerremark.Text));
                txtswatremarksubmission.Text = dt1.Rows[0][0].ToString();



            }
            try
            {

                SmtpClient client = new SmtpClient("smtp.fashionsforever.ae");
                client.Port = 587;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();
                msg.To.Add("erp@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = "ENQUIRY #    " + txtenquirycustomerremark.Text + "     CLOSED , RESULT :      " + _enquirystatus + "";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                //msg.Body = sb.ToString();

                client.Send(msg);
                MessageBox.Show("ENQUIRY CLOSED");
                MessageBox.Show("Successfully Sent Message.");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnsendingtocustomer_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            //sending to customer
            string _enquieryusernaem = "";
            var getdevelopno = (from x in context.developmentcharts
                                where x.enquiryno == Convert.ToInt32(txtsearchcuttingsendtocustomer.Text)
                                select new
                                {
                                    x.developmentid
                                }).ToList();
            var GETENQUIRY = (from x in context.sampleinquirydetails
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              where x.inquiryno == Convert.ToInt32(txtsearchcuttingsendtocustomer.Text)
                              select new
                              {
                                  x2.username,
                                  x.inquiryno,
                                  x.brandname,
                              }).ToList();
            if (GETENQUIRY.Count() > 0)
            {
                _enquieryusernaem = GETENQUIRY[0].username.ToUpper();

            }
            if (CHKAWBNO.Checked == true)
            {
                //GVCUTTINGLIST

                impandexportcouriermerchdept i = new impandexportcouriermerchdept()
                {
                    awbno = txtawbno.Text,
                    weigth = txtweight.Text,
                    couriercompany = txtcouriercompany.Text,
                    noofpkg = txtnoofpack.Text,
                    doctype = ddldoctype.Text,
                    remark = txtremarkawb.Text.Trim(),
                    regid = Common.UserID,
                    date = DateTime.Now,
                    merchantname = Common.Username1,
                    couriertype = cmbcouriermerchtype.Text,
                    enquiryno = Convert.ToInt32(txtsearchcuttingsendtocustomer.Text),
                    buyername = GETENQUIRY[0].brandname,
                    brandname = GETENQUIRY[0].brandname,
                    courierstatus = "CHARGES",

                };
                context.impandexportcouriermerchdepts.InsertOnSubmit(i);
                context.SubmitChanges();
                if (i.merchcourierid > 0)
                {
                    App_Code.invoicedetail inv = new invoicedetail()
                    {
                        awbno = txtawbno.Text,
                        weigth = txtweight.Text,
                        courierservices = txtcouriercompany.Text,
                        noofpaking = txtnoofpack.Text,
                        doctype = ddldoctype.Text,
                        shipmentdate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        status = "PENDING",
                        charges = decimal.Zero,
                        sender = Common.Username1,
                        receiver = GETENQUIRY[0].brandname,
                        couriertype = cmbcouriermerchtype.Text,
                    };
                    context.invoicedetails.InsertOnSubmit(inv);
                    context.SubmitChanges();

                    developmentchart d = new developmentchart()
                    {
                        charges = decimal.Zero,
                        datetime = DateTime.Now,
                        developtype = "SENDING TO CUSTOMER VIA AWBNO",
                        sender = Common.Username1,
                        receiver = GETENQUIRY[0].brandname,
                        developmentid = getdevelopno[0].developmentid,
                        enquiryno = Convert.ToInt32(txtsearchcuttingsendtocustomer.Text),
                        merchandisername = Common.Username1,
                        customerremark = "AWAITING CUSTOMER REPLY",
                        couriertype = cmbcouriermerchtype.Text,
                        weight = txtweight.Text,
                        awbno = txtawbno.Text,
                        developmentprocess = txtdevelopprocess_customer.Text.Trim().ToUpper(),

                    };
                    context.developmentcharts.InsertOnSubmit(d);
                    context.SubmitChanges();

                    MessageBox.Show("DATA ENTER SUCCESSFULLY");
                }
            }
            else if (CHKAWBNO.Checked == false)
            {
                //for (int k = 0; k < GVCUTTINGLIST.SelectedRows.Count; k++)
                //{
                //    int selectedIndex = GVCUTTINGLIST.SelectedRows[k].Index;

                //    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                //    int rowID1 = int.Parse(GVCUTTINGLIST.Rows[selectedIndex].Cells["devlist"].Value.ToString());

                //    var update = (from x in context.developmentcharts
                //                  where x.devlist == rowID1
                //                  select x).ToList();
                //    if (update.Count() > 0)
                //    {
                //        foreach (App_Code.developmentchart d in update)
                //        {
                //            d.charges = decimal.Zero;
                //            d.datetime = DateTime.Now;
                //            d.developtype = "SENDING TO CUSTOMER";
                //            d.sender = Common.Username1;
                //            d.receiver = GETENQUIRY[0].brandname;
                //            d.developmentid = getdevelopno[0].developmentid;
                //            d.enquiryno = Convert.ToInt32(txtsearchcuttingsendtocustomer.Text);
                //            d.merchandisername = Common.Username1;
                //            d.customerremark = "AWAITING CUSTOMER REPLY";

                //            context.SubmitChanges();
                //        }

                //    }
                //}

                developmentchart d = new developmentchart()
                {
                    charges = decimal.Zero,
                    datetime = DateTime.Now,
                    developtype = "SENDING TO CUSTOMER DEVMT",
                    sender = Common.Username1,
                    receiver = GETENQUIRY[0].brandname,
                    developmentid = getdevelopno[0].developmentid,
                    enquiryno = Convert.ToInt32(txtsearchcuttingsendtocustomer.Text),
                    merchandisername = Common.Username1,
                    customerremark = "AWAITING TO CUSTOMER REPLY",
                    couriertype = cmbcouriermerchtype.Text,
                    weight = txtweight.Text,
                    awbno = txtawbno.Text,
                    developmentprocess = txtdevelopprocess_customer.Text.Trim().ToUpper(),
                    regid = Common.UserID,

                };
                context.developmentcharts.InsertOnSubmit(d);
                context.SubmitChanges();

                MessageBox.Show("DATA ENTER SUCCESSFULLY");
            }

            GVCUTTINGLIST.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            dt = bind_databyenquiryno(Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
            GVCUTTINGLIST.DataSource = dt;
            //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
            Common.gridcolor2(GVCUTTINGLIST);

            GVCUTTINGLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
            txtswatchenquiry_cuttingsendtocustomer.Text = dt1.Rows[0][0].ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CUSTOMER RESPONS
            App_Code.erpdbDataContext context = new erpdbDataContext();
            for (int k = 0; k < gvcustomerrespons.SelectedRows.Count; k++)
            {
                int selectedIndex = gvcustomerrespons.SelectedRows[k].Index;

                //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                int rowID1 = int.Parse(gvcustomerrespons.Rows[selectedIndex].Cells["devlist"].Value.ToString());
                string _CUSTOMERREPOSE = (gvcustomerrespons.Rows[selectedIndex].Cells["customerremark"].Value.ToString());
                string _customeremref = (gvcustomerrespons.Rows[selectedIndex].Cells["customeremref"].Value.ToString());

                var update = (from x in context.developmentcharts
                              where x.devlist == rowID1
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.developmentchart d in update)
                    {
                        d.updatetime = DateTime.Now.ToString();
                        d.customerremark = _CUSTOMERREPOSE.Trim().ToUpper();
                        d.customeremref = _customeremref.ToUpper().Trim();
                        context.SubmitChanges();
                    }
                    MessageBox.Show("UPDATED CUSTOMER REMARK");
                }
            }
            DataTable dt2 = new DataTable();
            dt2 = null;
            dt2 = bind_databyenquiryno(Convert.ToInt32(txtenquirycustomerremark.Text));
            gvcustomerrespons.DataSource = dt2;
            //gvcustomerrespons.Columns["devlist"].Visible = false;  

            Common.gridcolor2(gvcustomerrespons);
        }

        private void rbtpass_CheckedChanged(object sender, EventArgs e)
        {

            lblorderqty.Visible = false;
            txtorderqty.Visible = false;
            if (rbtpass.Checked == true)
            {
                lblorderqty.Visible = true;
                txtorderqty.Visible = true;
            }

        }

        private void rbtfail_CheckedChanged(object sender, EventArgs e)
        {

            lblorderqty.Visible = false;
            txtorderqty.Visible = false;
            if (rbtfail.Checked == true)
            {
                lblorderqty.Visible = true;
                txtorderqty.Visible = true;
            }
        }

        private void rbtdrop_CheckedChanged(object sender, EventArgs e)
        {

            lblorderqty.Visible = false;
            txtorderqty.Visible = false;
            if (rbtdrop.Checked == true)
            {
                lblorderqty.Visible = true;
                txtorderqty.Visible = true;
            }
        }

        private void btnshowroommail_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtmerg = new DataTable();
            //dt = bal.IU_bomlist1("getallitemnewcolection1111");
            for (int k = 0; k < gvshowroomcollection.SelectedRows.Count; k++)
            {
                int selectedIndex = gvshowroomcollection.SelectedRows[k].Index;

                //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                int rowID1 = int.Parse(gvshowroomcollection.Rows[selectedIndex].Cells["devlist"].Value.ToString());
                dt = bal.IU_bomlist("GETDEVELOPMENTBYID", rowID1);
                dtmerg.Merge(dt);

            }
            dt = null;
            dt = dtmerg;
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
                msg.To.Add("erp@fashions4ever.ae");
                msg.From = new MailAddress("erp@fashions4ever.ae");
                msg.Subject = "ERP DEMO AUTO";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = sb.ToString();

                //msg.Body = stringBuilder.ToString();
                //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
                //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
                //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

                client.Send(msg);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnmilldeveloptomail_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtmerg = new DataTable();
            //dt = bal.IU_bomlist1("getallitemnewcolection1111");
            for (int k = 0; k < GVDEVELOPWITHMILL.SelectedRows.Count; k++)
            {
                int selectedIndex = GVDEVELOPWITHMILL.SelectedRows[k].Index;

                //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                int rowID1 = int.Parse(GVDEVELOPWITHMILL.Rows[selectedIndex].Cells["devlist"].Value.ToString());
                dt = bal.IU_bomlist("GETDEVELOPMENTBYID1", rowID1);
                dtmerg.Merge(dt);

            }
            dt = null;
            dt = dtmerg;
            StringBuilder stringBuilder = new StringBuilder();


            string tab = "\t";

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html>");
            sb.AppendLine(tab + "<body>");
            sb.AppendLine(tab + tab + "<table border=1>");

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
                msg.To.Add("erp@fashions4ever.ae");
                msg.From = new MailAddress("erp@fashions4ever.ae");
                msg.Subject = "ERP DEMO AUTO";
                //msg.Body = "demo";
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

        private void CHKSTATUS_CheckedChanged(object sender, EventArgs e)
        {
            //if (CHKSTATUS.Checked == true)
            //{
            //    ddlstatus.Enabled = true; ddlstatus.Focus();
            //}
            //else if (CHKSTATUS.Checked == false)
            //{
            //    ddlstatus.Enabled = false; ddlstatus.Text = "";
            //}
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkmerch.Checked == true)
            //{

            //    ddlmerch.Enabled = true; ddlmerch.Focus();
            //}
            //else if (chkmerch.Checked == false)
            //{
            //    ddlmerch.Enabled = false; ddlmerch.Text = "";
            //}
        }

        private void ddlmerch_KeyDown(object sender, KeyEventArgs e)
        {
            DataTable dt = new DataTable();
            if (e.KeyCode == Keys.Enter)
            {
                dt = bind_databyenquiryno(Convert.ToInt32(TXTSEARCHENQUIRYNO.Text));


            }
        }

        private void ddlstatus_KeyDown(object sender, KeyEventArgs e)
        {
            //DataTable dt = new DataTable();
            //if (e.KeyCode == Keys.Enter)
            //{
            //    dt = null;
            //    BAL_booking bal = new BAL_booking();
            //    dt = bal.IU_bomlist2("GETUSERFORDEVELOPMENTBYUSERNAME", ddlstatus.Text);
            //    for (int k = 0; k < dt.Rows.Count; k++)
            //    {
            //        chkmerchlist.Items.Add(dt.Rows[k]["USERNAME"].ToString());
            //    }
            //}
        }

        private void ddlstatus_SelectedValueChanged(object sender, EventArgs e)
        {
            //chkmerchlist.Items.Clear();
            //DataTable dt = new DataTable();
            //dt = null;
            //BAL_booking bal = new BAL_booking();
            //dt = bal.IU_bomlist2("getalluserbyenquirystatus", ddlstatus.Text);
            //for (int k = 0; k < dt.Rows.Count; k++)
            //{
            //    chkmerchlist.Items.Add(dt.Rows[k]["USERNAME"].ToString());
            //}
        }

        private void chkmerchlist_ItemCheck(object sender, ItemCheckEventArgs e)
        {

        }

        private void chkmerchlist_SelectedValueChanged(object sender, EventArgs e)
        {

            //LBLTOTALCLOSED.Text = "0";
            //LBLTOTALDROP.Text = "0";
            //LBLTOTALENQUIRY.Text = "0";
            //LBLTOTALFAIL.Text = "0";
            //LBLTOTALOPEN.Text = "0";
            //LBLTOTALPASS.Text = "0";

            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //gvDetailsopen.DataSource = null;
            //List<string> lsstatus1 = new List<string>();

            //foreach (var item1 in chkmerchlist.CheckedItems)
            //{
            //    lsstatus1.Add(item1.ToString());
            //}
            //if (lsstatus1.Count() > 0)
            //{

            //    DataTable dt1 = new DataTable();
            //    dt = null;
            //    for (int k = 0; k < lsstatus1.Count(); k++)
            //    {
            //        dt = bal.IU_bomlist2("summarydevelopmentchart", (lsstatus1[k]));

            //        LBLTOTALCLOSED.Text = dt.Rows[0][2].ToString();
            //        LBLTOTALDROP.Text = dt.Rows[0][3].ToString();
            //        LBLTOTALENQUIRY.Text = dt.Rows[0][0].ToString();
            //        LBLTOTALFAIL.Text = dt.Rows[0][5].ToString();
            //        LBLTOTALOPEN.Text = dt.Rows[0][1].ToString();
            //        LBLTOTALPASS.Text = dt.Rows[0][4].ToString();
            //        //userwisedevelopmentlist
            //        //dt1.Merge(dt);
            //        //gvDetailsopen.DataSource = dt1;
            //    }
            //}
            //dt = null;
            //if (lsstatus1.Count() > 0)
            //{
            //    dt = bal.IU_bomlist2("userwisedevelopmentlist", (lsstatus1[0]));
            //    gvDetailsopen.DataSource = dt;
            //    //gvDetailsopen.Columns["devlist"].Visible = false;  


            //    gvDetailsopen.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //    gvDetailsopen.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //    gvDetailsopen.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //    gvDetailsopen.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            //    gvDetailsopen.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            //    gvDetailsopen.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            //    gvDetailsopen.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            //    this.gvDetailsopen.GridColor = Color.Black;
            //    this.gvDetailsopen.BorderStyle = BorderStyle.FixedSingle;
            //    this.gvDetailsopen.CellBorderStyle =
            //        DataGridViewCellBorderStyle.Single;
            //    this.gvDetailsopen.RowHeadersBorderStyle =
            //        DataGridViewHeaderBorderStyle.Single;
            //    this.gvDetailsopen.ColumnHeadersBorderStyle =
            //        DataGridViewHeaderBorderStyle.Single;

            //}

        }

        private void txtmaindevno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //DataTable dt = new DataTable();
                //dt = null;
                //dt = bind_databyenquiryno(Convert.ToInt32(txtmaindevno.Text));
                //gvDetailsopen.DataSource = dt;
                ////gvDetailsopen.Columns["devlist"].Visible = false;  

                //gvDetailsopen.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                //gvDetailsopen.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                //gvDetailsopen.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                //gvDetailsopen.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvDetailsopen.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvDetailsopen.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                //gvDetailsopen.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                //this.gvDetailsopen.GridColor = Color.Black;
                //this.gvDetailsopen.BorderStyle = BorderStyle.FixedSingle;
                //this.gvDetailsopen.CellBorderStyle =
                //    DataGridViewCellBorderStyle.Single;
                //this.gvDetailsopen.RowHeadersBorderStyle =
                //    DataGridViewHeaderBorderStyle.Single;
                //this.gvDetailsopen.ColumnHeadersBorderStyle =
                //    DataGridViewHeaderBorderStyle.Single;

                getswatchenquirydetailsbyopen_developmentno();

            }
        }
        string path = string.Empty;
        string fname = string.Empty;

        private System.Drawing.Image ImageCrop(System.Drawing.Image imgPhoto, int Width, int Height, int dWidth, int dHeight, int bWidth)
        {

            int sourceWidth = imgPhoto.Width;
            int sourceHeight = imgPhoto.Height;
            int destWidth = dWidth;
            int destHeight = dHeight;
            int borderWidth = bWidth;
            int sourceX = 0;
            int sourceY = 0;
            int destX = 0;
            int destY = 0;

            //If there is a border then center image and resize bitmap to add in 
            if (borderWidth != 0)
            {
                destX = borderWidth / 2;
                destY = borderWidth / 2;
                destHeight = destHeight + borderWidth;
                destWidth = destWidth + borderWidth;
            }
            //Draw the bitmap canvas - this is the final size of the created image 
            System.Drawing.Bitmap bmPhoto = new Bitmap(destWidth, destHeight, PixelFormat.Format24bppRgb);
            bmPhoto.SetResolution(imgPhoto.HorizontalResolution, imgPhoto.VerticalResolution);
            //set the resize filter 
            Graphics grPhoto = Graphics.FromImage(bmPhoto);
            grPhoto.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            //do the resizing from imgPhoto as source, then the destination size and position, then cropping rect 
            grPhoto.DrawImage(imgPhoto,
            new Rectangle(destX, destY, dWidth, dHeight),
            new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
            GraphicsUnit.Pixel);
            //done with resize, release resources 
            grPhoto.Dispose();
            //return resized image to caller 
            return bmPhoto;
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Get Data";
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.RestoreDirectory = true;
            openFileDialog1.Filter = "Images (*.BMP;*.JPG;*.JPEG;*.PNG)|*.BMP;*.JPG;*.JPEG;*.PNG|All files (*.*)|*.*";
            openFileDialog1.ShowDialog();

            DialogResult dr = this.openFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                // Read the files
                foreach (String file in openFileDialog1.FileNames)
                {
                    // Create a PictureBox.
                    try
                    {
                        Image loadedImage = Image.FromFile(file);
                        pb.Height = loadedImage.Height;
                        pb.Width = loadedImage.Width;
                        pb.Image = loadedImage;
                        txtpath.Text = openFileDialog1.FileName;

                        int iHeight = 0;
                        int iWidth = 0;
                        int tHeight = 0;
                        int tWidth = 0;
                        int borderHeight = 0;
                        int borderWidth = 0;
                        int borderSize = 5;
                        System.Drawing.Image image = System.Drawing.Image.FromFile(txtpath.Text.ToString());
                        iHeight = image.Height;
                        iWidth = image.Width;
                        tHeight = Convert.ToInt32(txtheight.Text);
                        tWidth = Convert.ToInt32(txtwidth.Text);
                        // create the actual thumbnail image 
                        borderHeight = tHeight;
                        borderWidth = tWidth;
                        pb.Image = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);

                    }
                    catch (Exception ex)
                    {
                        // Could not load the image - probably related to Windows file system permissions.
                        MessageBox.Show("Cannot display the image: " + file.Substring(file.LastIndexOf('\\'))
                            + ". You may not have permission to read the file, or " +
                            "it may be corrupt.\n\nReported error: " + ex.Message);
                    }
                }
            }
        }

        private void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            DataTable dtmerge = new DataTable();
            LBLTOTALCLOSED.Text = "0";
            LBLTOTALDROP.Text = "0";
            LBLTOTALENQUIRY.Text = "0";
            LBLTOTALFAIL.Text = "0";
            LBLTOTALOPEN.Text = "0";
            LBLTOTALPASS.Text = "0";
            DataTable dtmain = new DataTable();


            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            gvDetailsopen.DataSource = null;
            List<string> lsstatus1 = new List<string>();
            gvDetailsopen.Columns.Clear();

            dt = balacc.checklist_pomislist1111("getswatchenquirydetailsbyopen");
            dtmain = dt;

            foreach (var item1 in chkmerchlist.CheckedItems)
            {
                lsstatus1.Add(item1.ToString());
            }


            DataTable dtusername = new DataTable();
            if (lsstatus1.Count() > 0)
            {
                //dtmerge = new DataTable();
                for (int i = 0; i < lsstatus1.Count(); i++)
                {
                    //dt = balacc.checklist_pomislist111("getenquirylistbyUSERNAME", (lsstatus1[i]));
                    //dtmerge.Merge(dt);
                    //gvDetailsopen.DataSource = dtmerge;
                    //Common.gridcolor2(gvDetailsopen);

                    DataView dv = new DataView();
                    dv = dtmain.DefaultView;
                    dv.RowFilter = "USERNAME= '" + lsstatus1[i] + "'";
                    dtusername = dv.ToTable();
                    dtmerge.Merge(dtusername);


                }
                dtmain = dtmerge;
            }

            List<string> lsstatus11 = new List<string>();
            foreach (var item11 in CHKBRANDNAME.CheckedItems)
            {
                lsstatus11.Add(item11.ToString());
            }
            if (lsstatus11.Count() > 0)
            {
                DataTable dt1 = new DataTable();
                balacc = new bal_add_accountinvoice();
                gvDetailsopen.DataSource = null;
                gvDetailsopen.Columns.Clear();
                DataTable dtbrandname = new DataTable();
                dtmerge = new DataTable();
                //dtbrandname = dtmerge;
                for (int i = 0; i < lsstatus11.Count(); i++)
                {
                    DataView dv = new DataView();
                    dv = dtmain.DefaultView;
                    dv.RowFilter = "brandname= '" + lsstatus11[i] + "'";
                    dtbrandname = dv.ToTable();
                    dtmerge.Merge(dtbrandname);

                }
                dtmain = dtmerge;
            }

            List<string> lsstatus111 = new List<string>();
            foreach (var item111 in CHKSEASON.CheckedItems)
            {
                lsstatus111.Add(item111.ToString());
            }
            if (lsstatus111.Count() > 0)
            {
                DataTable dt11 = new DataTable();
                balacc = new bal_add_accountinvoice();
                gvDetailsopen.DataSource = null;
                gvDetailsopen.Columns.Clear();
                DataTable dtseason = new DataTable();
                //dtseason = dtmerge;
                dtmerge = new DataTable();
                for (int i = 0; i < lsstatus111.Count(); i++)
                {
                    DataView dv = new DataView();
                    dv = dtmain.DefaultView;
                    dv.RowFilter = "season= '" + lsstatus111[i] + "'";
                    dtseason = dv.ToTable();
                    dtmerge.Merge(dtseason);

                }
            }
            gvDetailsopen.DataSource = dtmerge;
            Common.gridcolor2(gvDetailsopen);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvDetailsopen.Columns.Add(btn);
            btn.HeaderText = "CHAT";
            btn.Text = "CHAT..!";
            btn.Name = "btnbalpcslist";
            btn.UseColumnTextForButtonValue = true;

        }

        private void txtsearchcuttingsendtocustomer_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _enquieryusernaem = "";
            var getdevelopno = (from x in context.developmentcharts
                                where x.enquiryno == Convert.ToInt32(txtsearchcuttingsendtocustomer.Text)
                                select new
                                {
                                    x.developmentid
                                }).ToList();
            var GETENQUIRY = (from x in context.sampleinquirydetails
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              where x.inquiryno == Convert.ToInt32(txtsearchcuttingsendtocustomer.Text)
                              select new
                              {
                                  x2.username,
                                  x.inquiryno,
                                  x.brandname,
                              }).ToList();
            if (GETENQUIRY.Count() > 0)
            {
                _enquieryusernaem = GETENQUIRY[0].username.ToUpper();

            }

            developmentchart d = new developmentchart()
               {
                   charges = decimal.Zero,
                   datetime = DateTime.Now,
                   developtype = "SENDING TO CUSTOMER DEVMT",
                   sender = Common.Username1,
                   receiver = GETENQUIRY[0].brandname,
                   developmentid = getdevelopno[0].developmentid,
                   enquiryno = Convert.ToInt32(txtsearchcuttingsendtocustomer.Text),
                   merchandisername = Common.Username1,
                   customerremark = "AWAITING TO CUSTOMER REPLY",
                   couriertype = cmbcouriermerchtype.Text,
                   weight = txtweight.Text,
                   awbno = txtawbno.Text,
                   developmentprocess = txtdevelopprocess_customer.Text.Trim().ToUpper(),
                   regid = Common.UserID,

               };
            context.developmentcharts.InsertOnSubmit(d);
            context.SubmitChanges();

            MessageBox.Show("DATA ENTER SUCCESSFULLY");


            GVCUTTINGLIST.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            dt = bind_databyenquiryno(Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
            GVCUTTINGLIST.DataSource = dt;
            //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
            Common.gridcolor2(GVCUTTINGLIST);

            GVCUTTINGLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtsearchcuttingsendtocustomer.Text));
            txtswatchenquiry_cuttingsendtocustomer.Text = dt1.Rows[0][0].ToString();



        }

        private void txtpath_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtheight_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtinquiry_developerwithmill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVDEVELOPWITHMILL.DataSource = null;
                DataTable dt = new DataTable();
                dt = null;
                dt = bind_databyenquiryno(Convert.ToInt32(txtinquiry_developerwithmill.Text));
                GVDEVELOPWITHMILL.DataSource = dt;
                //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
                Common.gridcolor2(GVDEVELOPWITHMILL);

                GVDEVELOPWITHMILL.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtinquiry_developerwithmill.Text));
                txtswatchenquiry_developwithmiill.Text = dt1.Rows[0][0].ToString();
                textBox6.Text = "";

            }
        }

        private void txtenquiry_showroomcollection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvshowroomcollection.DataSource = null;
                DataTable dt = new DataTable();
                dt = null;
                dt = bind_databyenquiryno(Convert.ToInt32(txtenquiry_showroomcollection.Text));
                gvshowroomcollection.DataSource = dt;
                //GVCUTTINGLIST.Columns["devlist"].Visible = false;  
                Common.gridcolor2(gvshowroomcollection);

                gvshowroomcollection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt1 = bal.checklist_pomislist11("getswatchdetails_enquiryno", Convert.ToInt32(txtenquiry_showroomcollection.Text));
                txtswatchenquiry_showroommil.Text = dt1.Rows[0][0].ToString();

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //refresh();
        }
        public void refresh()
        {
            if (txtsearchcuttingsendtocustomer.Text != "")
            {
                timer1.Enabled = true;
                App_Code.erpdbDataContext context = new erpdbDataContext();
                var getall = (from x in context.chatdevelopmentprocesses
                              where x.enquiryid == Convert.ToInt32(txtsearchcuttingsendtocustomer.Text)
                              select new
                              {
                                  x.username,
                                  x.datetime,
                                  x.developmentprocess
                              }).ToList();
                GVCHATAPPLICATION.DataSource = getall;
                Common.gridcolor2(GVCHATAPPLICATION);
            }
        }

        private void btnsend_cuttinsendtocustomer_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            App_Code.chatdevelopmentprocess d = new chatdevelopmentprocess()
            {
                datetime = DateTime.Now,
                developmentprocess = txtdevelopprocess_customer.Text.Trim().ToUpper(),
                isactive = true,
                enquiryid = Convert.ToInt32(txtsearchcuttingsendtocustomer.Text),
                username = Common.Username1,
            };
            context.chatdevelopmentprocesses.InsertOnSubmit(d);
            context.SubmitChanges();
            refresh();
        }

        private void gvDetailsopen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //gvDetailsopen
            if (e.ColumnIndex == gvDetailsopen.Columns["btnbalpcslist"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvDetailsopen["inquiryno", e.RowIndex].Value.ToString());


                sample.developmentchat d = new garment_erp2.sample.developmentchat();
                d.Close();
                d.Dispose();
                d = new garment_erp2.sample.developmentchat();
                d._ENQN = Convert.ToInt32(_id);
                d._MERCHNAME = gvDetailsopen["username", e.RowIndex].Value.ToString();
                d.ShowDialog();

            }

        }

        private void gvDetailsopen_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //DataGridViewRow tblrow = gvDetailsopen.Rows[e.RowIndex];


            //if (tblrow.Cells["ISCHECKMESSAGE"].Value.ToString().ToUpper() == "YES")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.OrangeRed;
                
            //}
        }

        private void gvDetailsopen_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvDetailsopen_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtpchartlist_CloseUp(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            gvchatlist.DataSource = null;
            gvchatlist.Columns.Clear();

            dt = balacc.viewlistbyponoandcolor1("getswatchenquirydetailsbyopen_inquirybydatewise", Convert.ToDateTime(dtpchartlist.Text).ToString("dd/MM/yyyy").ToString(), Convert.ToDateTime(dtpchartlist.Text).ToString("dd/MM/yyyy").ToString());
            if (dt.Rows.Count > 0)
            {
                gvchatlist.DataSource = dt;
                Common.gridcolor2(gvchatlist);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvchatlist.Columns.Add(btn);
                btn.HeaderText = "CHAT..";
                btn.Text = "CHAT..!";
                btn.Name = "btnbalpcslist";
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void gvchatlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvchatlist.Columns["btnbalpcslist"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvchatlist["inquiryno", e.RowIndex].Value.ToString());

                gvchatlist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                sample.developmentchat d = new garment_erp2.sample.developmentchat();
                d.Close();
                d.Dispose();
                d = new garment_erp2.sample.developmentchat();
                d._ENQN = Convert.ToInt32(_id);
                d._MERCHNAME = gvchatlist["username", e.RowIndex].Value.ToString();
                d.ShowDialog();

            }

        }

        private void gvchatlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
