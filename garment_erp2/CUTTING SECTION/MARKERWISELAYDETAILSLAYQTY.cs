using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class MARKERWISELAYDETAILSLAYQTY : Form
    {
        public string _mode = string.Empty;
        public string _PONO = "";
        public Int32 _layerno = 0;
        public Int32 _markerid = 0;

        public MARKERWISELAYDETAILSLAYQTY()
        {
            InitializeComponent();
        }

        private void MARKERWISELAYDETAILSLAYQTY_Load(object sender, EventArgs e)
        {
            TXTPONO.Text = (_PONO.ToString());
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept_getlaywisedetails11("getlaynowisemarkeridqtyPOWISE1", Convert.ToInt32(_markerid), (TXTPONO.Text));
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor1(dataGridView1);

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Height = 50;
                }

            }

        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabriclayqty f = new garment_erp2.CUTTING_SECTION.fabriclayqty();

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    f._pono = dr.Cells["pono"].Value.ToString();
                    f._color = dr.Cells["color"].Value.ToString();
                    f._totallayqty = dr.Cells["ratioqty"].Value.ToString();
                    f._layerno = Convert.ToInt32(dr.Cells["layno"].Value.ToString());


                }
            }
            f._pono = (TXTPONO.Text);
            //f._companyrollno = Convert.ToInt32(_companyrollno);
            this.Close();
            f.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnviewdetails_Click_1(object sender, EventArgs e)
        {
            Int32 _totalcutpcs = 0;
            CUTTING_SECTION.fabriclayqty f = new garment_erp2.CUTTING_SECTION.fabriclayqty();

            if (chkisreduce.Checked == true)
            {
                foreach (DataGridViewRow dr in dataGridView1.SelectedRows)
                {
                    //_totalcutpcs = _totalcutpcs + Convert.ToInt32(dr.Cells["totalcutpcs"].Value.ToString());
                    f._isreduce = "Y";

                    if (dr.Cells[0].Value != null)
                    {
                        f._pono = dr.Cells["pono"].Value.ToString();
                        f._color = dr.Cells["color"].Value.ToString();
                        f._totallayqty = dr.Cells["ratioqty"].Value.ToString();
                        f._layerno = Convert.ToInt32(dr.Cells["layno"].Value.ToString());
                        f._markerid = Convert.ToInt32(dr.Cells["markerid"].Value.ToString());

                    }
                }
            }
            else
            {
                f._isreduce = "N";

                foreach (DataGridViewRow dr in dataGridView1.SelectedRows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        f._pono = dr.Cells["pono"].Value.ToString();
                        f._color = dr.Cells["color"].Value.ToString();
                        f._totallayqty = dr.Cells["ratioqty"].Value.ToString();
                        f._layerno = Convert.ToInt32(dr.Cells["layno"].Value.ToString());
                        f._markerid = Convert.ToInt32(dr.Cells["markerid"].Value.ToString());

                    }
                }
            }
            f._pono = (TXTPONO.Text);

            //f._companyrollno = Convert.ToInt32(_companyrollno);
            this.Close();
            f.Show();

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
