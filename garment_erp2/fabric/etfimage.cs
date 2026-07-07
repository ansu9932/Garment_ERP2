using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class etfimage : Form
    {
        public Int32 _ETFNO_IMAGE = 0;
        public etfimage()
        {
            InitializeComponent();
        }

        private void etfimage_Load(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getimage = (from x in context.fabricshowroomimagedetails
                            where x.etfno ==_ETFNO_IMAGE.ToString()
                            select x).ToList();
            if (getimage.Count() > 0)
            {
                pb.Image = null;

                string imgpath = Application.StartupPath.ToString() + "\\FABRICSHOWROOMIMAGE\\" + _ETFNO_IMAGE + ".jpeg";
                pb.Load(imgpath);
            }
            else
            {
                MessageBox.Show("NO IMAGE FOUND ");
                this.Close();
            }
        }
    }
}
