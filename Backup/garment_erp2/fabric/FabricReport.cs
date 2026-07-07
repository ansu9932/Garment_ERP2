using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.fabric
{
    public partial class FabricReport : Form
    {
        Common C = new Common();
        public FabricReport()
        {
            InitializeComponent();
        }

        private void FabricReport_Load(object sender, EventArgs e)
        {
            bind_fabricorder();
        }

        private void txtitemname_TextChanged(object sender, EventArgs e)
        {
            searchpurchasefabric(Convert.ToInt32(txtitemname.Text));

        }
        private void bind_fabricorder()
        {
            pnllpodetails.Visible = false;
            Common C = new Common();
            erpdbDataContext context = new erpdbDataContext();
            var query1 = (from x in context.fabricpurchaseorders
                          join x3 in context.fabricpurchaseorderlists
                          on x.bookno equals x3.bookno
                          join x2 in context.fabricpurchaseitemorders
                          on x.bookno equals x2.bookno
                          join x4 in context.fabricpurchaseitemorderlists
                          on x2.bookitemid equals x4.bookitemid
                          where x2.status.ToUpper() == "TO BE CONFORMED"
                          orderby x4.lpono descending
                          select new
                          {
                              username = C.GetUserName(x.regid.Value.ToString()),
                              username1 = C.GetUserName(x3.regid.Value.ToString()),
                              x.bookno,
                              x.brandname,
                              x2.etfno,
                              x4.type,
                              x4.artno,
                              x4.composition,
                              x4.construction,
                              x4.weight,
                              x4.width,
                              //x3.composition,
                              x3.importsectionexpecteddate,
                              x.season,
                              x.testedcomposition,
                              x3.lpono,
                              x.fabricrequiredinhousedate,
                              x.handloomandlapdips,
                              x.garmentdeliverdate,
                              //garmentdeliverdate = Convert.ToDateTime(x.garmentdeliverdate).ToString("dd/mmm/yyyy"),
                              x.fabricfinishingref,
                              x3.shipby,
                              sailingdate = x3.pisailingdate,
                              intodate = x3.piintodate,

                          }).Take(10).Distinct().ToList();

            gvfabrdetails.DataSource = query1;
            

        }
        public void searchpurchasefabric(Int32 _lpono)
        {
            pnllpodetails.Visible = true;
            erpdbDataContext context = new erpdbDataContext();
            var query11 = (from x2 in context.styleordernumbers
                           join x3 in context.fabricpurchaseorderlists
                           on x2.styleorderid equals x3.bookno
                           join x in context.createbomdetails
                           on x2.styleorderid equals x.styleorderid
                           join x5 in context.styleorderitemdetails
                           on x2.styleorderid equals x5.styleorderid
                           where x3.lpono == Convert.ToInt32(_lpono)
                           select new
                           {

                               username = C.GetUserName(x.regid.Value.ToString()),
                               username1 = C.GetUserName(x3.regid.Value.ToString()),
                               bookno = x.styleorderid,
                               x2.brandname,
                               x.etfno,
                               x3.composition,
                               x2.season,
                               x2.testedcomposition,
                               x3.lpono,
                               fabricrequiredinhousedate = x5.fabricrequirdinhousedate,
                               handloomandlapdips = x2.handloomref,
                               importsectionexpecteddate = "",//x3.importsectionexpecteddate,
                               garmentdeliverdate = x5.garmentdeleverydate,
                               fabricfinishingref = x2.fabricfinishref,
                               sailingdate = x3.pisailingdate,
                               intodate = x3.piintodate,
                               x3.shipby,
                               x.status,

                           }).Distinct().ToList();
            if (query11.Count() > 0)
            {
                gvfabrdetails.DataSource = query11;
                lblstatus.Text = query11[0].status.ToUpper();
            }
        }

        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            lblstatus.Text = "";
            searchpurchasefabric(Convert.ToInt32(txtitemname.Text));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_fabricorder();
        }

        private void TXTPINO_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthandloomref_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtsuppliername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpaymentandterms_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtapprovedbywhom_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpriceoption_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtportofdischarge_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthandfeelref_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtportofdelevery_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtshipby_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbulkship_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpartialshipment_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnllpodetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label54_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }
    }
}
