using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PACKING_DEPT
{
    public partial class brandwisepackinglist : Form
    {
        public brandwisepackinglist()
        {
            InitializeComponent();
        }

        private void brandwisepackinglist_Load(object sender, EventArgs e)
        {

        }

        private void btnfarah_Click(object sender, EventArgs e)
        {
            //FARAH PACKING LIST GENERATE
            PACKING_DEPT.NEWGENERATEPACKINGLIST p = new NEWGENERATEPACKINGLIST();
            this.Close();
            p.Show();
            
        }

        private void btnmatlenpklist_Click(object sender, EventArgs e)
        {
            
        }

        private void btntopman_Click(object sender, EventArgs e)
        {

        }

        private void btnlandmark_Click(object sender, EventArgs e)
        {

        }

        private void btnharwayparker_Click(object sender, EventArgs e)
        {

        }

        private void btnasospklist_Click(object sender, EventArgs e)
        {

        }

    
    }
}
