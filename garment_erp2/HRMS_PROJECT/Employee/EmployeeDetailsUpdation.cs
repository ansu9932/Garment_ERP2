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


namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeDetailsUpdation : Form
    {
        public EmployeeDetailsUpdation()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);

                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["IsPFApplicable"].ToString().ToUpper() == "YES")
                    {
                        rbtYes.Checked = true;
                    }
                    else if (dt.Rows[0]["IsPFApplicable"].ToString().ToUpper() == "NO")
                    {
                        rbtNO.Checked = true;
                    }
                    _txtFname.Text = dt.Rows[0]["FirstName"].ToString().ToUpper();
                    _txtLname.Text = dt.Rows[0]["LastName"].ToString().ToUpper();
                    _txtpfnumber.Text = dt.Rows[0]["PF NUMBER"].ToString().ToUpper();
                    _txtpancardno.Text = dt.Rows[0]["PAN CARDNO"].ToString().ToUpper();
                    _txtAdaharCardNO.Text = dt.Rows[0]["ADHAR CARDNO"].ToString().ToUpper();
                    ddlDOB.Text = dt.Rows[0]["DOB"].ToString().ToUpper();
                    //dtpDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                    _txtPassportNO.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                    //ddlGender.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                    Bind_Grid_Country();
                    ddlCountryList.Text = dt.Rows[0]["countryid"].ToString().ToUpper();

                    //retriveimage_db(Convert.ToInt32(txtempid.Text.Trim()));

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pbemp.Image = null;

                        pbemp.Image = Image.FromStream(stream);
                    }
                }
            }
        }
        public void insert_etfimage1(Int32 _empid)
        {
            DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            dt = bal.CheckEmpImageExistOrNot("CheckEmpImageExistOrNot", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count <= 0)
            {


                HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                obj.Empid = _empid;
                obj.Regid = Common.UserID;
                obj.Datetime = DateTime.Now;
                obj.IsActive = true;
                MemoryStream stream = new MemoryStream();

                pbemp.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                byte[] pic = stream.ToArray();
                obj.EmployeeImage = pic;
                obj.Fcyid = Common.factoryid;

                try
                {
                    bal.Insert_EmployeeImage("Insert_EmployeeImage", obj);
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                obj.Empid = _empid;
                obj.Regid = Common.UserID;
                obj.Datetime = DateTime.Now;
                obj.IsActive = true;
                MemoryStream stream = new MemoryStream();

                pbemp.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                byte[] pic = stream.ToArray();
                obj.EmployeeImage = pic;
                obj.Fcyid = Common.factoryid;

                try
                {
                    bal.Insert_EmployeeImage("UPdateEmployeeEmagebyempid", obj);
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private bool Validation_Employeemgn()
        {
            bool flag = false;

            try
            {

                if (_txtFname.Text.ToString().Trim() == "" || _txtFname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required firstName!"); _txtFname.Focus();
                }
                else if (_txtLname.Text.ToString().Trim() == "" || _txtLname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required LastName!"); _txtLname.Focus();
                }
                else if (_txtpancardno.Text.ToString().Trim() == "" || _txtpancardno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BUYER COLOR REF!"); _txtpancardno.Focus();
                }
                else if (_txtAdaharCardNO.Text.ToString().Trim() == "" || _txtAdaharCardNO.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required AdharCardNO!"); _txtAdaharCardNO.Focus();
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
        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            try
            {
                if (Validation_Employeemgn().Equals(true))
                {

                    string _IsPf = string.Empty;
                    if (rbtYes.Checked == true) { _IsPf = "YES"; }
                    else if (rbtNO.Checked == true) { _IsPf = "NO"; }

                    bal.UpdateICardbyempID1("UpdateICardbyempIDEmployeemgn", _txtFname.Text.Trim(), _txtLname.Text.Trim(), Convert.ToInt32(txtempid.Text.Trim()), "", DateTime.Now, "", Convert.ToDateTime(DateTime.Now), DateTime.Now, _txtPassportNO.Text.Trim().ToUpper(), Convert.ToDateTime(DateTime.Now), Convert.ToDateTime(DateTime.Now), "-", Common.factoryid, Convert.ToDateTime(DateTime.Now), _txtpfnumber.Text.Trim().ToUpper(), _IsPf, _txtpancardno.Text.Trim(), _txtAdaharCardNO.Text.Trim().ToUpper(), _txtelectioncard.Text.Trim(), Convert.ToDateTime(ddlDOB.Text.Trim()), Convert.ToDateTime(dtpdoj.Text.Trim()));
                    insert_etfimage1(Convert.ToInt32(txtempid.Text.Trim()));
                    DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                    dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID_fcy", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                    txtempid.Text = "";
                    _txtAdaharCardNO.Text = "";
                    _txtelectioncard.Text = "";
                    _txtFname.Text = "";
                    _txtLname.Text = "";
                    _txtpancardno.Text = "";
                    _txtPassportNO.Text = "";
                    _txtpfnumber.Text = "";

                    pbemp.Image = null;
                    MessageBox.Show("Data Enter Successfully...!");
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void Bind_Grid_Country()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = balmaster.GetDataListOnly("getcountrylist");
            if (dt.Rows.Count > 0)
            {

                ddlCountryList.DataSource = dt;
                ddlCountryList.DisplayMember = "countryname";
                ddlCountryList.ValueMember = "countryid";

            }


        }
        private void EmployeeDetailsUpdation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtempid.Focus(); Bind_Grid_Country();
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

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
