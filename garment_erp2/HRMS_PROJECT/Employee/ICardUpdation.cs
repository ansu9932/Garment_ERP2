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
    public partial class ICardUpdation : Form
    {
        public ICardUpdation()
        {
            InitializeComponent();
        }

        private void ICardUpdation_Load(object sender, EventArgs e)
        {
            txtempid.Focus();
        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pbemp.Image = null;
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);

                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
                if (dt.Rows.Count > 0)
                {
                    txtsaifzoneid.Text = dt.Rows[0]["saifzoneid"].ToString().ToUpper();
                    dtpvisaexpiredate.Text = dt.Rows[0]["expirevisadate"].ToString().ToUpper();
                    TXTPASSPORTNUMBER.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                    dtppassportexpiredate.Text = dt.Rows[0]["PassportExpireDate"].ToString().ToUpper();
                    txtemirateIDno.Text = dt.Rows[0]["emirateIDnumber"].ToString().ToUpper();
                    dtpemirateidexpiredate.Text = dt.Rows[0]["EmirateIDExpireDate"].ToString().ToUpper();
                    txthealthcardIdNumber.Text = dt.Rows[0]["healthCardIDNumber"].ToString().ToUpper();
                    dtphealthCardIDNoExpireDate.Text = dt.Rows[0]["HealthCardIDNumberExpireDate"].ToString().ToUpper();
                    dtplabourcard.Text = dt.Rows[0]["labourcardexpiredate"].ToString().ToUpper();
                    //retriveimage_db(Convert.ToInt32(txtempid.Text.Trim()));
                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pbemp.Image = Image.FromStream(stream);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            try
            {
                bal.UpdateICardbyempID("UpdateICardbyempID", Convert.ToInt32(txtempid.Text.Trim()), txtemirateIDno.Text.Trim().ToUpper(), Convert.ToDateTime(dtpemirateidexpiredate.Text.Trim()), txthealthcardIdNumber.Text.Trim().ToUpper(), Convert.ToDateTime(dtphealthCardIDNoExpireDate.Text.Trim()), DateTime.Now, TXTPASSPORTNUMBER.Text.Trim().ToUpper(), Convert.ToDateTime(dtpvisaexpiredate.Text.Trim()), Convert.ToDateTime(dtppassportexpiredate.Text.Trim()), txtsaifzoneid.Text.Trim().ToUpper(), Common.factoryid, Convert.ToDateTime(dtplabourcard.Text.Trim()),"","","","","");
                insert_etfimage1(Convert.ToInt32(txtempid.Text.Trim()));
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
                txtemirateIDno.Text = "";
                txtempid.Text = "";
                txthealthcardIdNumber.Text = "";
                txtsaifzoneid.Text = "";
                MessageBox.Show("Data Enter Successfully...!");

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void txtempid_TextChanged(object sender, EventArgs e)
        {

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

        public void insert_etfimage(Int32 _empid)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
            //(@"Data Source=192.168.2.21\SQLEXPRESS;Initial Catalog=te;Integrated Security=True");
            //I have used a table named "tblUsers" and fill the fields
            SqlCommand com = new SqlCommand("insert into HRemployeeImageList (empid,empimage,regid,datetime,isactive) values(@EMPID,@empimage,@regid,@datetime,@isactive)", con);

            //In here, I have to save the picturebox image to tblUsers
            //because you were not able to send the PictureBox1.Image
            //to field "fldPic" that is of kind
            //"image" in SQL SERVER EXPRESS, then you should do something else
            // and that is converting
            //your picture box image to an array of bytes and then sending
            //that array to database.
            //Below, we have used a stream which will be used to
            //contain our picturebox image bytes.
            MemoryStream stream = new MemoryStream();
            //through the instruction below, we save the
            //image to byte in the object "stream".
            pbemp.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);


            //Below is the most important part, actually you are
            //transferring the bytes of the array
            //to the pic which is also of kind byte[]
            byte[] pic = stream.ToArray();

            com.Parameters.AddWithValue("@empid", Convert.ToInt32(_empid));
            com.Parameters.AddWithValue("@empimage", pic);
            com.Parameters.AddWithValue("@regid", Common.UserID);
            com.Parameters.AddWithValue("@datetime", DateTime.Now);
            com.Parameters.AddWithValue("@isactive", true);

            try
            {
                con.Open();
                com.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        public void insert_etfimage1(Int32 _empid)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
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
    }
}
