using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.RealState
{
    public partial class TatentProfile : Form
    {
        public TatentProfile()
        {
            InitializeComponent();
        }

        private void TatentProfile_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BIND_BANKNAME();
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
        public void GetTetantProfile()
        {
            gvTatent1.Columns.Clear();
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvTatentProfile.DataSource = dt;
            dt = bal.GetOwnerShipbyunitno("getTatentProfile", Convert.ToInt32(LBLUNITNO.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvTatentProfile.DataSource = dt;
                lblTatentID.Text = dt.Rows[0]["tatentid"].ToString();

                gvTatent1.DataSource = dt;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvTatent1.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 120;
                btn.UseColumnTextForButtonValue = true;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new global::BAL_booking();
            try
            {
                bal.Insert_Tentant_Profile("Insert_Tentant_Profile", Convert.ToInt32(LBLUNITNO.Text.Trim()), DateTime.Now,
                    _txtTatentName.Text.Trim().ToUpper(), _txtPlaceOfWork.Text.Trim().ToUpper(),
                    _txtMobileNo.Text.Trim().ToUpper(), _txtEmailID.Text.Trim().ToUpper(),
                    _TxtAgentName.Text.Trim().ToUpper(), _txtAgentMobileNO.Text.Trim().ToUpper(), _txtAgentEmailID.Text.Trim().ToUpper(),
                    Common.UserID, _txtPaymentTermsCondition.Text.Trim().ToUpper());
                _txtTatentName.Text = "";
                _txtPlaceOfWork.Text = "";
                _txtMobileNo.Text = "";

                _txtEmailID.Text = "";
                _TxtAgentName.Text = "";
                _txtAgentMobileNO.Text = "";
                _txtAgentEmailID.Text = "";
                _txtPaymentTermsCondition.Text = "";
                _txtTatentName.Focus();
                GetTetantProfile();
                PaymentProcessList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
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
        private void button2_Click(object sender, EventArgs e)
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

                    GetTetantProfile();
                    PaymentProcessList();
                }

            }
        }
        public void PaymentProcessList()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvPaymentProce.DataSource = dt;
            dt = bal.GetOwnerShipbyunitno("GetBINDTatentPaymentProcess",Convert.ToInt32(lblTatentID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvPaymentProce.DataSource = dt;
                Common.gridcolor2(gvPaymentProce);
                gvPaymentProce.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


            }
        }
        private void gvTatent1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvTatent1.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvTatent1["tatentid", e.RowIndex].Value.ToString());
                lblTatentID.Text = _id.ToString();
                pnlTetantContract.Visible = true;

            }
        }

        private void gvTatent1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new global::BAL_booking();
            try
            {
                bal.Insert_TetantContract("Insert_TetantContract", Convert.ToInt32(lblTatentID.Text.Trim()),Convert.ToDecimal(_txtAnnualRentAmount.Text.Trim())
                    ,Convert.ToDateTime(dateTimePicker1.Text.Trim()), Convert.ToDateTime(dateTimePicker2.Text.Trim()), _txtremark_contract.Text.Trim().ToUpper(),
                    DateTime.Now, Common.UserID, Convert.ToInt32(_txtAnnualTotalCheque.Text.Trim()));
                _txtremark_contract.Text = "";
                _txtAnnualTotalCheque.Text = "";
                _txtAnnualRentAmount.Text = "";

                bal = new BAL_booking();
                DataTable dt = new DataTable(); gvContract.DataSource = dt;
                dt = bal.GetPropertyList("GetTatentContractList");
                if (dt.Rows.Count > 0)
                {
                    gvContract.DataSource = dt;
                    Common.gridcolor2(gvContract);
                    gvContract.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void btnPaymentProcess_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new global::BAL_booking();
            try
            {
                string _PaymentMode = string.Empty;
                string _PaymentMode1 = string.Empty;
                pnlcashDetails.Visible = false;
                if (rbtdeposite.Checked == true)
                {
                    _PaymentMode = rbtdeposite.Text.Trim().ToUpper();
                }
                else if (rbtfullpayment.Checked == true)
                {
                    _PaymentMode = rbtfullpayment.Text.Trim().ToUpper();
                    
                }
                if (rbtCheque.Checked == true)
                {
                    //panel = rbtCheque.Text.Trim().ToUpper();
                    pnlChequeDetails.Visible = true;
                    pnlcashDetails.Visible = false;
                }
                else if (rbtcash.Checked == true)
                {
                    _PaymentMode1 = rbtcash.Text.Trim().ToUpper();
                     pnlcashDetails.Visible = false;
                     pnlcashDetails.Visible = true;
                }
                if (rbtCheque.Checked == true)
                {
                    bal.Insert_Tetant_PaymentProcess("Insert_Tetant_PaymentProcess", Convert.ToInt32(lblTatentID.Text.Trim())
                    , DateTime.Now, Convert.ToInt32(ddlbank.SelectedValue.ToString()),
                      Common.UserID, _PaymentMode1, Convert.ToDateTime(dtpcheqdate.Text.Trim())
                    , Convert.ToDecimal(_txtchequeamt.Text.Trim()), _txtchequeno.Text.Trim(), _PaymentMode);
                }
                if (rbtcash.Checked == true)
                {
                    bal.Insert_Tetant_PaymentProcess("Insert_Tetant_PaymentProcess", Convert.ToInt32(lblTatentID.Text.Trim())
                    , DateTime.Now, '0',Common.UserID, _PaymentMode1, DateTime.Now
                    , Convert.ToDecimal(_txtchequeamt.Text.Trim()), _txtchequeno.Text.Trim(), _PaymentMode);
                }
                _txtchequeno.Text = ""; _txtchequeamt.Text = "";
                bal = new BAL_booking();
                DataTable dt = new DataTable(); gvPaymentProce.DataSource = dt;
                dt = bal.GetPropertyList("GetBINDTatentPaymentProcess");
                if (dt.Rows.Count > 0)
                {
                    gvPaymentProce.DataSource = dt;
                    Common.gridcolor2(gvPaymentProce);
                    gvPaymentProce.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnBroser_Click(object sender, EventArgs e)
        {
            if (chkPDF.Checked == false)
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
                fDialog.Title = "Select File To Be Upload";
                //fDialog.Filter = "PDF Files|*.pdf|All Files|*.*";
                fDialog.Filter = "PDF Files|*.pdf";
                if (fDialog.ShowDialog() == DialogResult.OK)
                {
                    txtpath.Text = fDialog.FileName.ToString();
                }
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
        public void GetTatentAttachment()
        {
            gvAttachmentList.Columns.Clear();

            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); gvAttachmentList.DataSource = dt;
            dt = bal.getPropertyAttachmentList("GetTatentAttachment", Convert.ToInt32(lblTatentID.Text.Trim()));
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

                    bal.Insert_TetantImage("Insert_TetantImage", Convert.ToInt32(lblTatentID.Text.Trim()), _txtAttachmentName.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, pic,filename,filetype);
                    _txtAttachmentName.Text = "";
                    txtpath.Text = "";
                    pbemp.Image = null;
                    GetTatentAttachment();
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

                MemoryStream stream = new MemoryStream();
                BAL_booking bal = new global::BAL_booking();

                byte[] pic = FileBytes.ToArray();

                bal.Insert_TetantImage("Insert_TetantImage", Convert.ToInt32(lblTatentID.Text.Trim()), _txtAttachmentName.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, pic, filename, filetype);
                _txtAttachmentName.Text = "";
                txtpath.Text = "";
                pbemp.Image = null;
                GetTatentAttachment();

            }
        }

        private void gvAttachmentList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvAttachmentList.Columns["btnview1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvAttachmentList[0, e.RowIndex].Value.ToString());
                LBLUNITNO.Text = _id.ToString();
                panel1.Visible = false;
                MemoryStream stream = new MemoryStream();
                stream = Common.getTatentAttachmentListbyunitnobyid(Convert.ToInt32(_id));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pbemp.Image = Image.FromStream(stream);
                    pbemp.Visible = true;
                    pbemp.BringToFront();

                }

            }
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

        private void button4_Click(object sender, EventArgs e)
        {
            //sp; ; GetRealEstatePrintbyTatentID

            BAL_booking bal = new global::BAL_booking();

            DataTable dtprint = new DataTable();
            dtprint = bal.GetRealEstatePrintbyTatentID("GetRealEstatePrintbyTatentID", Convert.ToInt32(lblTatentID.Text.Trim()));

            rptViewer rpt = new rptViewer();
            rpt.View_Report_RealEstate("RentUGFShopPrint", "", dtprint, "L");
            rpt.Show();
        }
    }
}
