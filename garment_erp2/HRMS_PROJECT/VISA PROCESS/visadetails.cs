using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    public partial class visadetails : Form
    {
        public visadetails()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtApplicantID_KeyDown(object sender, KeyEventArgs e)
        {
            pbemp.Image = null;
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                dt = bal.getApplicatinDetails_InhousebyApplicantID("getApplicatinDetails_InhousebyApplicantID1", Convert.ToInt32(txtApplicantID.Text.Trim()));
                gvEmployeeList.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    gvEmployeeList.DataSource = dt; Common.gridcolor2(gvEmployeeList);
                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage1(Convert.ToInt32(txtApplicantID.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pbemp.Image = Image.FromStream(stream);
                    }
                    getemployeebasicdetails();
                }
            }
        }

        private void getemployeebasicdetails()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getApplicatinDetails_InhousebyApplicantID("GetEmployeeBasicDetailsbyEmpId", Convert.ToInt32(txtApplicantID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                txtfamilyname.Text = dt.Rows[0]["familyname"].ToString();
                txtfullname.Text = dt.Rows[0]["fullname"].ToString();
                txtfathername.Text = dt.Rows[0]["fathersname"].ToString();
                txtmothername.Text = dt.Rows[0]["monthername"].ToString();
                txtreligion.Text = dt.Rows[0]["religion"].ToString();
                txtplaceofbirth.Text = dt.Rows[0]["placeofbirth"].ToString();
                txtfname.Text = dt.Rows[0]["firstname"].ToString();
                txtlastname.Text = dt.Rows[0]["lastname"].ToString();

                txtmiddlename.Text = dt.Rows[0]["middlename"].ToString();
                ddlmartialstatus.Text = dt.Rows[0]["martialstatus"].ToString();
                txtcountryofbirth.Text = dt.Rows[0]["countryofbirth"].ToString();
                txtpassportplaceofissue.Text = dt.Rows[0]["passportplaceofissue"].ToString();

                txtpassportdateofissue.Text = dt.Rows[0]["passportdateofissue"].ToString();
                txtmobileno.Text = dt.Rows[0]["mobile"].ToString();
                txtemailid.Text = dt.Rows[0]["emailid"].ToString();
                txthomecountrytel.Text = dt.Rows[0]["homecountrytel"].ToString();
                txtvisasalary.Text = dt.Rows[0]["visasalary"].ToString();

            }
               
        }
        public void retriveimage_db(Int32 _empid)
        {

            SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro"); //SqlConnection(@"Data Source=192.168.1.21\SQLEXPRESS;Initial Catalog=te;Integrated Security=True");
            connect.Open();
            SqlCommand command = new SqlCommand("select empimage from HRemployeeImageList where empid='" + _empid + "'", connect);
            //for retrieving the image field in SQL SERVER EXPRESS
            //Database you should first bring
            //that image in DataList or DataTable
            //then add the content to the byte[] array.
            //That's ALL!
            SqlDataAdapter dp = new SqlDataAdapter(command);
            DataSet ds = new DataSet("MyImages");

            byte[] MyData = new byte[0];

            dp.Fill(ds, "MyImages");
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables["MyImages"].Rows[0];

                MyData = (byte[])myRow["empimage"];

                MemoryStream stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.
                pbemp.Image = Image.FromStream(stream);
                connect.Close();
            }
        }
        public void insert_etfimage1(Int32 _ApplicantID)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            obj.Empid = _ApplicantID;
            obj.Regid = Common.UserID;
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            MemoryStream stream = new MemoryStream();

            pbemp.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

            byte[] pic = stream.ToArray();
            obj.EmployeeImage = pic;

            try
            {
                bal.Insert_EmployeeImage1("Insert_EmployeeImage1", obj);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //UPDATE APPLICANT DETAILS :
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            obj.Familyname = txtfamilyname.Text.Trim().ToUpper();
            obj.Fullname = txtfullname.Text.Trim().ToUpper();
            obj.Fathersname = txtfathername.Text.Trim().ToUpper();
            obj.Monthername = txtmothername.Text.Trim().ToUpper();
            obj.Religion = txtreligion.Text.Trim().ToUpper();
            obj.Placeofbirth = txtplaceofbirth.Text.Trim().ToUpper();
            obj.FirstName = txtfname.Text.Trim().ToUpper();
            obj.LastName = txtlastname.Text.Trim().ToUpper();

            obj.Middlename = txtmiddlename.Text.Trim().ToUpper();
            obj.Martialstatus = ddlmartialstatus.Text.Trim().ToUpper();
            obj.Countryofbirth = txtcountryofbirth.Text.Trim().ToUpper();
            obj.Passportplaceofissue = txtpassportplaceofissue.Text.Trim().ToUpper();

            obj.Passportdateofissue = txtpassportdateofissue.Text.Trim().ToUpper();
            obj.Mobile = txtmobileno.Text.Trim().ToUpper();
            obj.EMAILID = txtemailid.Text.Trim().ToUpper();
            obj.Homecountrytel = txthomecountrytel.Text.Trim().ToUpper();
            obj.Visasalary = Convert.ToDecimal(txtvisasalary.Text.Trim().ToUpper());
            obj.TempEmpID = Convert.ToInt32(txtApplicantID.Text.Trim());
            obj.VisaDocumentRxdDate = Convert.ToDateTime(TXTVISADOCUMENTRECEIVEDDATE.Text.Trim());
            try
            {
                Int32 _ApplicantID = 0;
                _ApplicantID = obj.TempEmpID;
                bal.UpdateEmployeeVisaDetailsOnly("UpdateEmployeeVisaDetailsOnly", obj);
                insert_etfimage1(_ApplicantID);
                MessageBox.Show("Data Update Successfully...!");
                txtfamilyname.Text = "";
                txtfullname.Text = "";
                txtfathername.Text = "";
                txtmothername.Text = "";
                txtreligion.Text = "";
                txtplaceofbirth.Text = "";
                txtfname.Text = "";
                txtlastname.Text = "";

                txtmiddlename.Text = "";
                ddlmartialstatus.Text = "";
                txtcountryofbirth.Text = "";
                txtpassportplaceofissue.Text = "";

                txtpassportdateofissue.Text = "";
                txtmobileno.Text = "";
                txtemailid.Text = "";
                txthomecountrytel.Text = "";
                txtvisasalary.Text = "";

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
        private void txtApplicantID_ImeModeChanged(object sender, EventArgs e)
        {

        }

        private void lnkUpload_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
                        tHeight = Convert.ToInt32(194);
                        tWidth = Convert.ToInt32(221);
                        // create the actual thumbnail image 
                        borderHeight = 0;
                        borderWidth = 0;
                        pbemp.Image = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);
                        pbemp.BorderStyle = BorderStyle.Fixed3D;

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
    }
}
