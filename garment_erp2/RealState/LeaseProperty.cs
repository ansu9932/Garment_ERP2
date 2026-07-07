using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.RealState
{
    public partial class LeaseProperty : Form
    {
        public LeaseProperty()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Snaggin
            BAL_booking bal = new global::BAL_booking();
            try
            {
                if (chkClearnance.Checked == true)
                {
                    bal.Insert_Snaggin("Insert_Snaggin", Convert.ToInt32(LBLUNITNO.Text.Trim()), Convert.ToDateTime(Convert.ToDateTime(dtpSnagginDate.Text).ToString("dd/MMM/yyyy")), _txtNotificationBuilder.Text.Trim().ToUpper(), true);
                }
                else { bal.Insert_Snaggin("Insert_Snaggin", Convert.ToInt32(LBLUNITNO.Text.Trim()), Convert.ToDateTime(Convert.ToDateTime(dtpSnagginDate.Text).ToString("dd/MMM/yyyy")), _txtNotificationBuilder.Text.Trim().ToUpper(), false); }
                _txtNotificationBuilder.Text = "";
                GetsnagginProperytList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void GetsnagginProperytList()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvSnaggin.DataSource = dt;
            dt = bal.GetsnagginProperytList("GetsnagginProperytList", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            gvSnaggin.DataSource = dt;
            Common.gridcolor2(gvSnaggin);
        }

        private void GetOwnerShipbyunitno()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvOwnershiop.DataSource = dt;
            dt = bal.GetOwnerShipbyunitno("GetOwnerShipbyunitno", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            gvOwnershiop.DataSource = dt;
            Common.gridcolor2(gvOwnershiop);
        }

        private void btnSaveOwnership_Click(object sender, EventArgs e)
        {
            //ownership

            BAL_booking bal = new global::BAL_booking();
            try
            {
                bal.InsertOwnerShip("InsertOwnerShip", Convert.ToInt32(LBLUNITNO.Text.Trim()), _txtownershipname.Text.Trim().ToUpper(), _txtpassportno.Text.Trim().ToUpper());
                _txtownershipname.Text = "";
                _txtpassportno.Text = "";
                _txtownershipname.Focus();
                GetOwnerShipbyunitno();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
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
                destX = borderWidth / 1;
                destY = borderWidth / 1;
                destHeight = destHeight + borderWidth;
                destWidth = destWidth + borderWidth;
            }
            //Draw the bitmap canvas - this is the final size of the created image 
            //System.Drawing.Bitmap bmPhoto = new Bitmap(destWidth, destHeight, PixelFormat.Format24bppRgb);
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
        private void button2_Click(object sender, EventArgs e)
        {
            if (chkPDF.Checked == false)
            {


                openFileDialog1.Title = "Get Data";
                openFileDialog1.InitialDirectory = @"C:\";
                openFileDialog1.RestoreDirectory = true;
                openFileDialog1.Filter = "Images (*.BMP;*.JPG;*.JPEG;)|*.BMP;*.JPG;*.JPEG;*.PNG;| All files (*.*)|*.*";
                openFileDialog1.ShowDialog();
                //"PDF Files|*.pdf|All Files|*.*"

                DialogResult dr = this.openFileDialog1.ShowDialog();
                if (dr == System.Windows.Forms.DialogResult.OK)
                {
                    // Read the files
                    foreach (String file in openFileDialog1.FileNames)
                    {
                        // Create a PictureBox.

                        //FileStream FS = new FileStream(textBox1.Text, System.IO.FileMode.Open, System.IO.FileAccess.Read);

                        //// Add filestream to binary reader
                        //BinaryReader BR = new BinaryReader(FS);

                        //// get total byte length of the file
                        //long allbytes = new FileInfo(textBox1.Text).Length;

                        //// read entire file into buffer
                        //FileBytes = BR.ReadBytes((Int32)allbytes);


                        try
                        {
                            Image loadedImage = Image.FromFile(file);
                            pbemp.Height = loadedImage.Height;
                            pbemp.Width = loadedImage.Width;
                            pbemp.Image = loadedImage;
                            txtpath.Text = openFileDialog1.FileName;

                            int iHeight = 0;
                            int iWidth = 0;
                            int tHeight = 0;
                            int tWidth = 0;
                            int borderHeight = 0;
                            int borderWidth = 0;
                            int borderSize = 1;
                            System.Drawing.Image image = System.Drawing.Image.FromFile(txtpath.Text.ToString());
                            iHeight = image.Height;
                            iWidth = image.Width;
                            tHeight = Convert.ToInt32(500);
                            tWidth = Convert.ToInt32(600);
                            // create the actual thumbnail image 
                            borderHeight = 0;
                            borderWidth = 0;
                            pbemp.Image = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);
                            pbemp.BorderStyle = BorderStyle.None;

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
            else
            {

                OpenFileDialog fDialog = new OpenFileDialog();
                fDialog.Title = "Select file to be upload";
                //fDialog.Filter = "PDF Files|*.pdf|All Files|*.*";
                fDialog.Filter = "PDF Files|*.pdf";
                if (fDialog.ShowDialog() == DialogResult.OK)
                {
                    txtpath.Text = fDialog.FileName.ToString();
                }
            }
        }

        private void btnAttachment_Click(object sender, EventArgs e)
        {
            if (chkPDF.Checked == false)
            {


                pbemp.Visible = false;
                //
                BAL_booking bal = new global::BAL_booking();
                try
                {
                    string filetype;
                    string filename;

                    filename = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1));
                    filetype = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1));


                    MemoryStream stream = new MemoryStream();

                    pbemp.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                    byte[] pic = stream.ToArray();

                    bal.InsertPropertyAttachment("InsertPropertyAttachment", Convert.ToInt32(LBLUNITNO.Text.Trim()), _txtAttachmentName.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, pic,filename,filetype);
                    _txtAttachmentName.Text = "";
                    txtpath.Text = "";
                    pbemp.Image = null;
                    getPropertyAttachmentList();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                string filetype;
                string filename;

                filename = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1));
                filetype = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1));

                //Validate user upload only specific bytes - un comment below lines if you need to validate only PDF files

                if (filetype.ToUpper() != "PDF")
                {
                    MessageBox.Show("Upload Only PDF Files");
                    return;
                }

                byte[] FileBytes = null;

                try
                {
                    // Open file to read using file path
                    FileStream FS = new FileStream(txtpath.Text, System.IO.FileMode.Open, System.IO.FileAccess.Read);

                    // Add filestream to binary reader
                    BinaryReader BR = new BinaryReader(FS);

                    // get total byte length of the file
                    long allbytes = new FileInfo(txtpath.Text).Length;

                    // read entire file into buffer
                    FileBytes = BR.ReadBytes((Int32)allbytes);

                    // close all instances
                    FS.Close();
                    FS.Dispose();
                    BR.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during File Read " + ex.ToString());
                }

                //Store File Bytes in database image filed 

                //sqlcon.Open();
                //SqlCommand sqlcmd = new SqlCommand("insert into PDFupload(fname,fcontent) values (@FN, @FB)", sqlcon);
                //sqlcmd.Parameters.AddWithValue("@FN", filename);
                //sqlcmd.Parameters.AddWithValue("@FB", FileBytes);
                //sqlcmd.ExecuteNonQuery();
                //sqlcon.Close();

                MemoryStream stream = new MemoryStream();
                BAL_booking bal = new global::BAL_booking();

                byte[] pic = FileBytes.ToArray();

                bal.InsertPropertyAttachment("InsertPropertyAttachment", Convert.ToInt32(LBLUNITNO.Text.Trim()), _txtAttachmentName.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, pic, filename, filetype);
                _txtAttachmentName.Text = "";
                txtpath.Text = "";
                pbemp.Image = null;
                getPropertyAttachmentList();

            }
        }
        private void GetPropertyDepositeAccount()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); dataGridView1.DataSource = dt;
            dt = bal.getPropertyAttachmentList("GetPropertyDepositeAccount", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            dataGridView1.DataSource = dt;
            Common.gridcolor2(dataGridView1);
        }

        private void getPropertyAttachmentList()
        {
            gvAttachmentList.Columns.Clear();

            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvAttachmentList.DataSource = dt;
            dt = bal.getPropertyAttachmentList("getPropertyAttachmentList", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            gvAttachmentList.DataSource = dt;
            Common.gridcolor2(gvAttachmentList);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvAttachmentList.Columns.Add(btn);
            btn.HeaderText = "View";
            btn.Text = "View";
            btn.Name = "btnview1";
            btn.Width = 120;
            btn.UseColumnTextForButtonValue = true;
        }
        private void BIND_BANKNAME()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETBANKDETAILS");
            if (dt.Rows.Count > 0)
            {
                ddlbank.DataSource = dt;
                ddlbank.DisplayMember = "BANKNAME";
                ddlbank.ValueMember = "BANKID";

            }
        }
        private void btnPaymentProcess_Click(object sender, EventArgs e)
        {
            //insert payemnt 

            BAL_booking bal = new global::BAL_booking();
            try
            {
                string _PaymentMode = string.Empty;
                if (rbtdownpayment.Checked == true)
                {
                    _PaymentMode = rbtdownpayment.Text.Trim().ToUpper();
                }
                else if (rbtfullpayment.Checked==true)
                {
                    _PaymentMode = rbtfullpayment.Text.Trim().ToUpper();
                }
                bal.Insert_PaymentProperty("Insert_PaymentProperty", Convert.ToInt32(LBLUNITNO.Text.Trim()), "CHEQUE", _txtchequeno.Text.Trim(), Convert.ToDateTime(dtpcheqdate.Text.Trim()).ToString("dd/MMM/yyyy")
                    , Convert.ToDecimal(_txtchequeamt.Text.Trim()), Convert.ToInt32(ddlbank.SelectedValue.ToString()), DateTime.Now, Common.UserID,_PaymentMode);
                GetPropertyPaymentCheque();
                _txtchequeno.Text = ""; _txtchequeamt.Text = "";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }
        private void GetPropertyMaintanceCheque()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvPaymentProce.DataSource = dt;
            dt = bal.GetOwnerShipbyunitno("GetPropertyReal_EstatePropertyPaymentProcess_Maintance", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            gvMaintanceAmt.DataSource = dt;
            Common.gridcolor2(gvMaintanceAmt);
        }
        private void GetPropertyPaymentCheque()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvPaymentProce.DataSource = dt;
            dt = bal.GetOwnerShipbyunitno("GetPropertyPaymentCheque", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            gvPaymentProce.DataSource = dt;
            Common.gridcolor2(gvPaymentProce);
        }
        private void GETACCOUNTNAME(int p)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETACCOUNTNOBYBANKID("GETACCOUNTNOBYBANKID", p);
            if (dt.Rows.Count > 0)
            {
                txtaccountno.Text = dt.Rows[0]["ACCOUNTNO"].ToString();
                txtaddress.Text = dt.Rows[0]["bankaddress"].ToString();
                txtbankpoboxno.Text = dt.Rows[0]["bankpoboxno"].ToString();

            }
        }

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }
        public void GetPropertyList()
        {
            gvProlist.Columns.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); gvProlist.DataSource = dt;
            dt = bal.GetPropertyList("GetPropertyList");
            if (dt.Rows.Count > 0)
            {
                gvProlist.DataSource = dt;
                Common.gridcolor2(gvProlist);
                gvProlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvProlist.Columns.Add(btn);
                btn.HeaderText = "PropertyList";
                btn.Text = "PropertyList";
                btn.Name = "btnview";
                btn.Width = 120;
                btn.UseColumnTextForButtonValue = true;
            }

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            gvProlist.DataSource = null;
            panel1.Visible = true; GetPropertyList();
            panel1.BringToFront();
        }

        private void gvProlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvProlist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvProlist["UNITNO", e.RowIndex].Value.ToString());
                LBLUNITNO.Text = _id.ToString();
                panel1.Visible = false;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.getPropertyAttachmentList("GetPropertyListbyuniteno", Convert.ToInt32(LBLUNITNO.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    tabControl1.Enabled = true;
                    _txtPropertyName.Text = dt.Rows[0]["PROPERTYNAME"].ToString();
                    _txtAreaName.Text = dt.Rows[0]["AREANAME"].ToString();
                    _txtTotalKey.Text = dt.Rows[0]["TOTALKEY"].ToString();
                    _SquareFeet.Text = dt.Rows[0]["SQUAREFEET"].ToString();
                    _txtcityname.Text = dt.Rows[0]["CITYNAME"].ToString();
                    _txtCarParkingNO.Text = dt.Rows[0]["CARPARKINGNO"].ToString();
                    _txtPropertyAmt.Text = dt.Rows[0]["purchaseamt"].ToString();
                    _txtPropertyExpiredate.Text = dt.Rows[0]["ownername"].ToString();

                    getPropertyAttachmentList();
                    GetPropertyDepositeAccount();
                    GetsnagginProperytList();
                    GetPropertyPaymentCheque();
                    GetOwnerShipbyunitno();
                    GetPropertyMaintanceCheque();

                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            gvProlist.DataSource = null;
            panel1.Visible = true; GetPropertyList();

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LeaseProperty_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BIND_BANKNAME();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new global::BAL_booking();
            try
            {

                bal.Insert_RealStatePropertyDepositeAccount("Insert_RealStatePropertyDepositeAccount", Convert.ToInt32(LBLUNITNO.Text.Trim()), _txttitledead.Text.Trim(), Convert.ToDecimal(dtpdepositeamt.Text.Trim()), DateTime.Now, Convert.ToDateTime(dtpdepositedate.Text.Trim()), Common.UserID);
                _txttitledead.Text = "";
                dtpdepositeamt.Text = "";
                GetPropertyDepositeAccount();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void gvAttachmentList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvAttachmentList.Columns["btnview1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvAttachmentList["ID", e.RowIndex].Value.ToString());
                LBLUNITNO.Text = _id.ToString();
                panel1.Visible = false;
                MemoryStream stream = new MemoryStream();
                stream = Common.GetPROPERTYImage(Convert.ToInt32(_id));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    if (chkPDF.Checked == false)
                    {
                        pbemp.Image = Image.FromStream(stream);
                        pbemp.Visible = true;
                        pbemp.BringToFront();
                    }
                    string filepath = "D:\\temp.pdf";
                    byte[] dbbyte;
                    FileStream FS = null;
                    //Assign File path create file
                    dbbyte = stream.ToArray();

                    FS = new FileStream(filepath, System.IO.FileMode.Create);

                    //Write bytes to create file
                    FS.Write(dbbyte, 0, dbbyte.Length);

                    //Close FileStream instance
                    FS.Close();


                    // Open fila after write 

                    //Create instance for process class
                    Process Proc = new Process();

                    //assign file path for process
                    Proc.StartInfo.FileName = filepath;
                    Proc.Start();

                }

            }
        }

        private void btnMaintanceAmt_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new global::BAL_booking();
            try
            {
                bal.Insert_Real_EstatePropertyPaymentProcess_Maintance("Insert_Real_EstatePropertyPaymentProcess_Maintance", 
                    Convert.ToInt32(LBLUNITNO.Text.Trim()), Convert.ToDecimal(_TxtMainAmount.Text.Trim()), _txtNarration_Maintance.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, Convert.ToDateTime(dtpMainFrom.Text.Trim()), Convert.ToDateTime(dtpMainTo.Text.Trim()));
                GetPropertyMaintanceCheque();
                _txtchequeno.Text = ""; _txtchequeamt.Text = "";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //sp; ; GetPropertyReal_EstatePropertyPaymentProcess_Maintance

            BAL_booking bal = new global::BAL_booking();

            DataTable dtprint = new DataTable();
            dtprint = bal.GetOwnerShipbyunitno("GetPropertyReal_EstatePropertyPaymentProcess_Maintance", Convert.ToInt32(LBLUNITNO.Text.Trim()));

            rptViewer rpt = new rptViewer();
            rpt.View_Report_RealEstate("PropertyMaintancePrint  - Copy", "", dtprint, "p");
            rpt.Show();
        }
    }
}
