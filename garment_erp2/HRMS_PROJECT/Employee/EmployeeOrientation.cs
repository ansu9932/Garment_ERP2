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
    public partial class EmployeeOrientation : Form
    {
        public EmployeeOrientation()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkBeneficiary_CheckedChanged(object sender, EventArgs e)
        {
            pnlBeneficiaryName.Visible = false;
            if (chkBeneficiary.Checked == true)
            {
                pnlBeneficiaryName.Visible = true;
            }
        }

        private void chkAccomodation_CheckedChanged(object sender, EventArgs e)
        {
            //pnlAccomodation.Visible = false;
            //if (chkAccomodation.Checked == true)
            //{ pnlAccomodation.Visible = true; }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            obj.BeneficiaryName = txtBeneficiaryName.Text.Trim();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            obj.EmpId = 0;
            obj.BeneficerContactNo = txtContactNo.Text.Trim().ToUpper();
            try
            {
                bal.Insert_Beneficiary("Insert_Beneficiary", obj);
                bind_beneficiaryList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void bind_beneficiaryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetBeneficiaryList");
            if (dt.Rows.Count > 0)
            {
                gvBeneficiaryList.DataSource = dt; Common.gridcolor2(gvBeneficiaryList);
            }
        }

        private void EmployeeOrientation_Load(object sender, EventArgs e)
        {
            getApplicatinDetails_Inhouse();
            bind_beneficiaryList();
            bind_MainLocation();
            bind_FactoryList();
        }
        public void bind_FactoryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetFactoryDetails");
            if (dt.Rows.Count > 0)
            {
                ddlFcyWorking.DataSource = dt;
                ddlFcyWorking.DisplayMember = "factoryname";
                ddlFcyWorking.ValueMember = "fcyid";
            }

        }
        private void getApplicatinDetails_Inhouse()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            if (Common.factoryid == 3)
            {
                dt = bal.getApplicatinDetails_InhouseoNLYnOVISAPROCESS("getApplicatinDetails_InhouseoNLYnOVISAPROCESS");
            }
            else
            {
                dt = bal.getempRecurpmentDetails("getApplicatinDetails_Inhouse");
            }

            gvEmployeeList.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvEmployeeList.DataSource = dt; Common.gridcolor2(gvEmployeeList);
            }

        }
        private void bind_MainLocation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetAccomodationLocationList");
            if (dt.Rows.Count > 0)
            {
                ddlLocation.DataSource = dt;
                ddlLocation.DisplayMember = "locationname";
                ddlLocation.ValueMember = "locationid";
            }
        }

        private void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_SubLocation();
            }
        }

        private void bind_SubLocation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetLocationwithCapacitybyMainLocationID("GetLocationwithCapacitybyMainLocationID", Convert.ToInt32(ddlLocation.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                ddlsub.DataSource = dt;
                ddlsub.DisplayMember = "subLocation";
                ddlsub.ValueMember = "sublocationid";
                txtspace.Text = dt.Rows[0]["Allocated Space"].ToString();
                txtfreespace.Text = dt.Rows[0]["Free Space"].ToString();
            }
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            //Insert Employee Master
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getApplicatinDetails_InhousebyApplicantID("getApplicatinDetails_InhousebyApplicantID", Convert.ToInt32(txtApplicantID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                objemp.EmpName = dt.Rows[0]["EmpName"].ToString().ToUpper();
                objemp.FirstName = txtFname.Text.Trim().ToUpper();
                objemp.LastName = txtLname.Text.Trim().ToUpper();
                objemp.Datetime = DateTime.Now;
                objemp.Status = "WORKING";
                objemp.Desid = Convert.ToInt32(dt.Rows[0]["VisaApplieddesi"].ToString());
                objemp.CityID = Convert.ToInt32(0);
                //objemp.PassportNumber = dt.Rows[0]["PassportNumber"].ToString();
                //objemp.PassportExpireDate = Convert.ToDateTime(dtppassportexpiredate.Text.Trim().ToUpper());
                objemp.TempEmpID = Convert.ToInt32(txtApplicantID.Text.Trim());
                objemp.ApplicantTermsAndCondition = dt.Rows[0]["ApplicantTermsAndCondition"].ToString();
                objemp.IsActive = true;
                objemp.Fcyid = Convert.ToInt32(Common.factoryid);
                objemp.WorkingFcyID = Convert.ToInt32(Common.factoryid);
                objemp.Regid = Common.UserID;
                objemp.IsCompnayPolictyDiscussedWithEmployee = "NO";
                objemp.IsCardUpdate = false;
                if (chkCompanyPolicty.Checked == true) { objemp.IsCompnayPolictyDiscussedWithEmployee = "YES"; }
                objemp.Dateofjoing = Convert.ToDateTime(dtpDOj.Text.Trim());
                objemp.DOB = Convert.ToDateTime(dtpdateofbirth.Text.Trim().ToUpper());
                objemp.ApplicantTermsAndCondition = dt.Rows[0]["ApplicantTermsAndCondition"].ToString().ToUpper();
                objemp.EmployeeEntryDate = Convert.ToDateTime(dtpentrydate.Text.Trim());

                
                try
                {

                    //Insert_Employee
                    dt = balemp.GetEmployeeList1("GetEmployeeList",Convert.ToInt32(Common.factoryid));
                    if (dt.Rows.Count > 0)
                    {
                        balemp.Insert_Employee("Insert_Employee", objemp);
                        //UpdateApplicantBecomeEmployee
                        balemp.UpdateApplicantBecomeEmployee1("UpdateApplicantBecomeEmployee", Convert.ToInt32(txtApplicantID.Text.Trim()), Convert.ToInt32(dt.Rows[0][0].ToString()));
                        MessageBox.Show(dt.Rows[0][0].ToString() + " EMPLOYEE ID GENERATED...!");
                        //insert_etfimage(Convert.ToInt32(dt.Rows[0][0].ToString()));

                        bal.UpdateBeneficiaryListEmpid("UpdateBeneficiaryListEmpid", Convert.ToInt32(dt.Rows[0][0].ToString()));
                        if (chkAccomodation.Checked == true)
                        {
                            Insert_AccomodationEmployee(Convert.ToInt32(dt.Rows[0][0].ToString()));
                        }
                       
                    }

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }
            getApplicatinDetails_Inhouse();
            bind_beneficiaryList();
            bind_MainLocation();

        }

        private void Insert_AccomodationEmployee(Int32 _empid)
        {
            //Insert_AccomodationEmployee

            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            obj.EmpId = _empid;
            obj.Sublocatinid = Convert.ToInt32(ddlsub.SelectedValue.ToString());
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;

            try
            {
                bal.Insert_AccomodationEmployee("Insert_AccomodationEmployee", obj);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }


        }
        public void retriveimage_db(Int32 _empid)
        {

            SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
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
            SqlConnection con = new SqlConnection
                               (@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
            //I have used a table named "tblUsers" and fill the fields
            SqlCommand com = new SqlCommand("insert into HRemployeeImageList (empid,empimage,regid,datetime,FCYID,isactive) values(@EMPID,@empimage,@regid,@datetime,@FCYID,@isactive)", con);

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
            com.Parameters.AddWithValue("@FCYID", Common.factoryid);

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

        private void ddlsub_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtApplicantID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pbemp.Image = null;
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                dt = bal.getApplicatinDetails_InhousebyApplicantID("getApplicatinDetails_InhousebyApplicantID", Convert.ToInt32(txtApplicantID.Text.Trim()));
                gvEmployeeList.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    gvEmployeeList.DataSource = dt; Common.gridcolor2(gvEmployeeList);
                    gvEmployeeList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage1(Convert.ToInt32(txtApplicantID.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pbemp.Image = Image.FromStream(stream);
                    }

                }
            }
        }

        private void txtBeneficiaryName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearchpanel_Click(object sender, EventArgs e)
        {
            if (pnlempnamelist.Visible == true)
            {
                pnlempnamelist.Visible = false; pnlempnamelist.BringToFront();

            }
            else if (pnlempnamelist.Visible == false)
            {
                pnlempnamelist.Visible = true;
                txtsearchempname.Focus(); pnlempnamelist.BringToFront();

            }
        }

        private void txtsearchempname_TextChanged(object sender, EventArgs e)
        {
            gvApplicantList.Columns.Clear();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); gvApplicantList.DataSource = dt;
            dt = bal.SearchbyApplicantgetApplicatinDetails_Inhouse("SearchbyApplicantgetApplicatinDetails_Inhouse", txtsearchempname.Text.Trim().ToUpper());
            gvApplicantList.DataSource = dt; Common.gridcolor2(gvEmpList);
            gvApplicantList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            gvApplicantList.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;
        }

        private void gvApplicantList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvApplicantList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                txtApplicantID.Text = Convert.ToString(gvApplicantList["id", e.RowIndex].Value.ToString());
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                dt = bal.getApplicatinDetails_InhousebyApplicantID("SearchgetApplicatinDetails_InhousebyApplicantID", Convert.ToInt32(txtApplicantID.Text.Trim()));
                gvEmployeeList.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    gvEmployeeList.DataSource = dt; Common.gridcolor2(gvEmployeeList);
                    pnlempnamelist.Visible = false; 
                }

            }
        }

        private void dtpDOj_CloseUp(object sender, EventArgs e)
        {
            //txtrequiredstampingDays.Text = Convert.ToString(Convert.ToDateTime(dtpDOj.Text.Trim()).AddDays(45).ToString("dd/MMMM/yyyy"));
        }

        private void gvApplicantList_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }
        public void GetCompanyPolictyList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetCompanyPolicyList");
            if (dt.Rows.Count > 0)
            {
                gvCompanyPolicty.DataSource = dt; Common.gridcolor2(gvCompanyPolicty);


            }
        }
        private void chkCompanyPolicty_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCompanyPolicty.Checked == true)
            {
                GetCompanyPolictyList();
            }
            else if (chkCompanyPolicty.Checked == false)
            {
                gvCompanyPolicty.DataSource = null;
            }
        }

        private void txtApplicantID_TextChanged(object sender, EventArgs e)
        {

        }


    }


}
