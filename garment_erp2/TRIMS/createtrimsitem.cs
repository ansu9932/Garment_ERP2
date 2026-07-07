using garment_erp2.App_Code;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class createtrimsitem : Form
    {
        public createtrimsitem()
        {
            InitializeComponent();
        }

        private void createtrimsitem_Load(object sender, EventArgs e)
        {
            bind_itemname(); bind_supplier();
            bind_unitmaster(); bind_currencyname();

        }
        private void bind_supplier()
        {
            erpdbDataContext context = new erpdbDataContext();
            var trimssupplier = (from x in context.trimssupplierdetails
                                 orderby x.suppliername ascending
                                 select new
                                 {
                                     x.suppliername,
                                     x.supplierid,
                                 }).ToList();
            if (trimssupplier.Count() > 0)
            {

                ddlsuppliername.DataSource = trimssupplier;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";


            }

        }
        private void bind_currencyname()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryPackageProfile("Bind_Currency");
            if (dt.Rows.Count > 0)
            {
                ddlcurrency.DataSource = dt;
                ddlcurrency.DisplayMember = "currencyname";
                ddlcurrency.ValueMember = "currencyid";
                ddlcurrency.Text = "AED";


            }
        }

        private void bind_unitmaster()
        {
            BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();
            DataTable dt = new DataTable();
            dt = balbom.bind_unit("bind_unit");
            if (dt.Rows.Count > 0)
            {
                ddlunitinqty.DataSource = dt;
                ddlunitinqty.DisplayMember = "unitname";
                ddlunitinqty.ValueMember = "trimunitid";
            }


        }
        private void bind_itemname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetTrimsMasterItemname("bind_itemname");
            if (dt.Rows.Count > 0)
            {
                ddlitemname.DataSource = dt;
                ddlitemname.DisplayMember = "subcategoryname";
                ddlitemname.ValueMember = "trimssubcategoryid";

            }

        }
        private void bind_itemreferencename()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.GetTrimsMasterItemname("bind_itemreferencename");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlitemreferencename.DataSource = dt;
            //    ddlitemreferencename.DisplayMember = "itemreferencename";
            //    ddlitemreferencename.ValueMember = "itemrefid";

            //}

        }
        private void bind_itemsize()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.GetTrimsMasterItemname("bind_itemsize");
            //if (dt.Rows.Count > 0)
            //{
            //    textBox1.DataSource = dt;
            //    textBox1.DisplayMember = "count";
            //    textBox1.ValueMember = "sizeid";

            //}

        }
        private void bind_itemshadename()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.GetTrimsMasterItemname("bind_itemshadename");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlshadereferencename.DataSource = dt;
            //    ddlshadereferencename.DisplayMember = "shadename";
            //    ddlshadereferencename.ValueMember = "shadid";

            //}

        }
        private void BIND_SIZE(Int32 _subcategoryid, string _ITEMRERENCENAME, string _SIZE, string _SHADNAME)
        {
            //BAL_ADD_BOMLIST bal = new BAL_ADD_BOMLIST();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.BIND_SIZEBYITEM("bind_itemsize", _subcategoryid, _ITEMRERENCENAME, _SHADNAME);
            //if (dt.Rows.Count > 0)
            //{
            //    ddlitemreferencename.DataSource = dt;
            //    ddlitemreferencename.DisplayMember = "SIZE";
            //    ddlitemreferencename.ValueMember = "SIZE";
            //}

        }
        private void BIND_SHAD(Int32 _subcategoryid, string _ITEMRERENCENAME)
        {
            //BAL_ADD_BOMLIST bal = new BAL_ADD_BOMLIST();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.bind_SHADBYITEMREFENRECEANDITEMNAME("bind_itemshade", _subcategoryid, _ITEMRERENCENAME.ToUpper());
            //if (dt.Rows.Count > 0)
            //{
            //    ddlshadereferencename.DataSource = dt;
            //    ddlshadereferencename.DisplayMember = "shadereference";
            //    ddlshadereferencename.ValueMember = "shadereference";
            //}

        }
        private void BIND_ref(Int32 _subcategoryid)
        {
            //BAL_ADD_BOMLIST bal = new BAL_ADD_BOMLIST();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.bind_itemreferencenameBYID("bind_itemreferencenameBYID", _subcategoryid);
            //if (dt.Rows.Count > 0)
            //{
            //    ddlitemreferencename.DataSource = dt;
            //    ddlitemreferencename.DisplayMember = "itemreferencename";
            //    ddlitemreferencename.ValueMember = "itemreferencename";
            //}

        }

        private void ddlitemname_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemname.SelectedValue.ToString() != "System.Data.DataRowView")
            {

                BIND_ref(Convert.ToInt32(ddlitemname.SelectedValue.ToString()));

            }
        }
        public bool checkitemexistorno()
        {
            bool flage = true;
            BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();
            DataTable dt = new DataTable();
            dt = balbom.checkitemexistorno("checkitemexistorno", Convert.ToInt32(ddlitemname.SelectedValue.ToString()), ddlitemreferencename.Text.Trim().ToUpper(), ddlshadereferencename.Text.Trim().ToUpper(), ddlitemcolor.Text.Trim().ToUpper(), ddlitemcolor.Text.Trim().ToUpper(), Convert.ToDecimal(txttrimspackqty.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                flage = false;
                return flage;
            }
            else
            {
                return flage;
            }

        }
        private void btnupdateaudit_Click(object sender, EventArgs e)
        {
            //create trims item 
            BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();
            BO_ADD_BOMLIST objbom = new BO_ADD_BOMLIST();

            if (checkitemexistorno().Equals(true))
            {
                string _OPERAND = string.Empty;
                if (rbtdivid.Checked == true) { _OPERAND = rbtdivid.Text.ToUpper(); }
                if (rbtmultiply.Checked == true) { _OPERAND = rbtmultiply.Text.ToUpper(); }
                if (rbtnone.Checked == true) { _OPERAND = rbtnone.Text.ToUpper(); }

                objbom.Datetime = DateTime.Now;
                objbom.Isactive = true;
                objbom.ITEMCOLOR = ddlitemcolor.Text.Trim().ToUpper();
                objbom.Subcategoryid = Convert.ToInt32(ddlitemname.SelectedValue.ToString());
                objbom.Itemreferencename = ddlitemreferencename.Text.Trim().ToUpper();
                objbom.Itemdescription = txtitemdescription.Text.Trim().ToUpper();
                objbom.Regid = Common.UserID;
                objbom.Shadereference = ddlshadereferencename.Text.Trim().ToUpper();
                objbom.SIZE = ddlsize.Text.Trim().ToUpper();
                objbom.Trimunitid = Convert.ToInt32(ddlunitinqty.SelectedValue.ToString());
                objbom.Trimsqtyperpack = Convert.ToDecimal(txttrimspackqty.Text.Trim());
                objbom.Operandby = _OPERAND;
                objbom.Unitprice = Convert.ToDecimal(txtunitprice.Text);
                objbom.Currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
                objbom.Supplierid = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());

                objbom.Image = null;
                if (checkBox1.Checked == true)
                {
                    System.IO.MemoryStream stream = new System.IO.MemoryStream();

                    pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                    byte[] pic = stream.ToArray();
                    objbom.Image = pic;
                }

                try
                {
                    balbom.Insert_trimsitem("Insert_trimsitem", objbom);

                    DataTable dt = new DataTable();
                    GVTRIMSlIST.DataSource = dt;
                    dt = balbom.GetTrimsListDESCENDINGORDER("GetTrimsListDESCENDINGORDER");
                    GVTRIMSlIST.DataSource = dt;
                    Common.gridcolor2(GVTRIMSlIST);

                    MessageBox.Show("Trims Item Create Successfully");
                    Clear();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void Clear()
        {
            bind_itemname();
            bind_itemreferencename();
            bind_itemshadename();
            bind_itemsize();
            bind_supplier();
            bind_currencyname();
            txtitemdescription.Text = "";
            txttrimspackqty.Text = "0";
            txtpath.Text = "";
            txttrimspackqty.Text = "1";
            txtunitprice.Text = "0.00";
            ddlitemcolor.Text = "";

        }

        private void ddlitemreferencename_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlitemreferencename.SelectedValue.ToString() != "System.Data.DataRowView")
            //{

            //    BIND_SHAD(Convert.ToInt32(ddlitemname.SelectedValue.ToString()), ddlitemreferencename.Text.Trim().ToUpper());


            //}
        }

        private void ddlshadereferencename_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlshadereferencename.SelectedValue.ToString() != "System.Data.DataRowView")
            //{

            //    BIND_SIZE(Convert.ToInt32(ddlitemname.SelectedValue.ToString()), ddlitemreferencename.Text.Trim().ToUpper(), textBox1.Text.Trim(), ddlshadereferencename.Text.Trim());

            //}
        }

        private void ddlitemreferencename_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemreferencename_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void ddlitemreferencename_Leave(object sender, EventArgs e)
        {

        }

        private void ddlitemreferencename_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemreferencename_KeyPress(object sender, KeyPressEventArgs e)
        {


            if (e.KeyChar == ' ')
            {
                MessageBox.Show("Error No WhiteSpaces...!");
                e.Handled = true;
            }

        }

        private void ddlshadereferencename_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                MessageBox.Show("Error No WhiteSpaces...!");
                e.Handled = true;
            }
        }

        private void ddlsize_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlsize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                MessageBox.Show("Error No WhiteSpaces...!");
                e.Handled = true;
            }
        }

        private void ddlitemcolor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                MessageBox.Show("Error No WhiteSpaces...!");
                e.Handled = true;
            }
        }

        private void txttrimspackqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                MessageBox.Show("Error No WhiteSpaces...!");
                e.Handled = true;
            }
        }

        private void txttrimspackqty_TextChanged(object sender, EventArgs e)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(txttrimspackqty.Text, "[^0-9]"))
            {
                MessageBox.Show("Please Enter Only Numbers.");
                txttrimspackqty.Text.Remove(txttrimspackqty.Text.Length - 1);
                txttrimspackqty.SelectAll();
            }
        }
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
        string path = string.Empty;
        string fname = string.Empty;
        private void btnbrowser_applicant_Click(object sender, EventArgs e)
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
                        pictureBox1.Height = loadedImage.Height;
                        pictureBox1.Width = loadedImage.Width;
                        pictureBox1.Image = loadedImage;
                        pictureBox1.Text = openFileDialog1.FileName;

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
                        //563, 278
                        tHeight = Convert.ToInt32(278);
                        tWidth = Convert.ToInt32(563);
                        // create the actual thumbnail image 
                        borderHeight = 0;
                        borderWidth = 0;
                        pictureBox1.Image = ImageCrop(image, tWidth, tHeight, tWidth, tHeight, borderSize);
                        pictureBox1.BorderStyle = BorderStyle.None;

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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true) { PNLACCESSORIESIMAGE.Visible = true; }
            else if (checkBox1.Checked == false) { PNLACCESSORIESIMAGE.Visible = false; }
        }

    }
}
