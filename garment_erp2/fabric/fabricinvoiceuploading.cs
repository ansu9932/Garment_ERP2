using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace garment_erp2.fabric
{
    public partial class fabricinvoiceuploading : Form
    {
        public fabricinvoiceuploading()
        {
            InitializeComponent();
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
        private void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                string fpath = txtpath.Text;
                string[] str = txtpath.Text.ToString().Split('\\');
                fname = str[str.Length - 1];
                //str = fname.Split('.');
                //string fext = str[str.Length - 1];
                //fname = txtBillNo.Text.Trim() + "." + fext.Trim();

                //File saving structur -- Supplier Name >> Bill No >> file name
                if (fpath != "")
                {
                    if (System.IO.File.Exists(txtpath.Text))
                    {
                        //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 

                        if (!System.IO.Directory.Exists(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim()))
                        {
                            System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim());
                        }

                        //Save file as Image_Path = fname;
                        //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
                        string path = Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim();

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

                        Invoice_DocAdd();



                    }
                    else { MessageBox.Show("File not found!", "Error"); }
                }
                else
                {
                    MessageBox.Show("Please Select File!", "Error");
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

        }
        private System.Drawing.Image ImageCrop1(System.Drawing.Image imgPhoto, int Width, int Height, int dWidth, int dHeight, int bWidth)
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
        private void Invoice_DocAdd()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.fabricinvoiceuploadingdocument inv = new garment_erp2.App_Code.fabricinvoiceuploadingdocument()
            {
                datetime = DateTime.Now,
                filename = fname.ToString(),
                invoiceno = txtuploadinginvoice.Text.Trim().ToUpper(),
                username = Common.Username1,
            };

            context.fabricinvoiceuploadingdocuments.InsertOnSubmit(inv);
            context.SubmitChanges();

            var getdoctinv = (from x in context.fabricinvoiceuploadingdocuments
                              where x.uploadid == inv.uploadid
                              select x).ToList();
            if (getdoctinv.Count() > 0)
            {
                gvdocname.DataSource = getdoctinv;
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvdocname.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 0)
                    {
                        foreach (DataGridViewRow dr in gvdocname.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                //dr.Cells[1].Value.ToString();                                                                                                
                                var getll = (from x in context.fabricinvoiceuploadingdocuments
                                             where x.uploadid == Convert.ToInt32(dr.Cells[1].Value.ToString())
                                             select x).ToList();
                                if (getll.Count() > 0)
                                {

                                    string path = Application.StartupPath + "\\FABRICINVOICE\\" + getll[0].invoiceno.ToString();

                                    //string[] filePaths = Directory.GetFiles(path);
                                    try
                                    {
                                        File.Delete(path);
                                        
                                        foreach (App_Code.fabricinvoiceuploadingdocument innv in getll)
                                        {
                                            context.fabricinvoiceuploadingdocuments.DeleteOnSubmit(innv);
                                            context.SubmitChanges();
                                        }

                                    }
                                    catch (Exception exp)
                                    {
                                        MessageBox.Show("Fill Not Found", "Erro");
                                    }
                                    var getdoctinv1 = (from x in context.fabricinvoiceuploadingdocuments
                                                       where x.uploadid == getll[0].uploadid
                                                       select x).ToList();
                                    if (getdoctinv1.Count() > 0)
                                    {
                                        gvdocname.DataSource = getdoctinv1;
                                    }

                                    pb.Image = null;
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void txtheight_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvdocname_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
