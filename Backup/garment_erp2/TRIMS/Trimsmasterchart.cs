using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class Trimsmasterchart : Form
    {
        public string _mode = string.Empty;

        public Trimsmasterchart()
        {
            InitializeComponent();
        }

        private void Trimsmasterchart_Load(object sender, EventArgs e)
        {
            bind_categoryname();
            bind_itemname();
            //bind_itemreferencename(); bind_itemshadename(); bind_itemsize();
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
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetTrimsMasterItemname("bind_itemreferencename");
            if (dt.Rows.Count > 0)
            {
                ddlitemreferencename.DataSource = dt;
                ddlitemreferencename.DisplayMember = "itemreferencename";
                ddlitemreferencename.ValueMember = "itemrefid";

            }

        }
        private void bind_itemsize()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetTrimsMasterItemname("bind_itemsize");
            if (dt.Rows.Count > 0)
            {
                ddlsize.DataSource = dt;
                ddlsize.DisplayMember = "count";
                ddlsize.ValueMember = "sizeid";

            }

        }
        private void bind_itemshadename()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetTrimsMasterItemname("bind_itemshadename");
            if (dt.Rows.Count > 0)
            {
                ddlshadereferencename.DataSource = dt;
                ddlshadereferencename.DisplayMember = "shadename";
                ddlshadereferencename.ValueMember = "shadid";

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.trimssubcategoryitemreference a = new garment_erp2.App_Code.trimssubcategoryitemreference()
            {
                itemreferencename = txtitemreferencename.Text.Trim().ToUpper(),


            };
            context.trimssubcategoryitemreferences.InsertOnSubmit(a);
            context.SubmitChanges();
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
            bind_itemreferencename();
            ddlitemreferencename.Text = ddlitemreferencename.Text.Trim().ToUpper();



        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.addshadereferencedetail a = new garment_erp2.App_Code.addshadereferencedetail()
            {
                shadename = txtshadereferencename.Text.ToString().ToUpper(),
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,
            };
            context.addshadereferencedetails.InsertOnSubmit(a);
            context.SubmitChanges();
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
            bind_itemshadename();
            ddlshadereferencename.Text = txtshadereferencename.Text.Trim().ToUpper();
            //txtshadereferencename.Text = ""; txtshadereferencename.Focus();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.trimssizemaster a = new garment_erp2.App_Code.trimssizemaster()
            {
                count = txtsize.Text.Trim().ToUpper(),
                datetime = DateTime.Now,
                isactive = true,

            };

            context.trimssizemasters.InsertOnSubmit(a);
            context.SubmitChanges();
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
            bind_itemsize();
            ddlsize.Text = txtsize.Text.Trim().ToUpper();

        }
        private bool Validation_TrimsItem()
        {
            bool flag = false;

            try
            {

                if (ddlitemname.SelectedValue.ToString().Trim() == "" || ddlitemname.SelectedValue.ToString().Trim() == null)
                {
                    MessageBox.Show("ItemName Null Value Not Allowed!"); ddlitemname.Focus();
                }
                if (ddlitemreferencename.Text.ToString().Trim() == "" || ddlitemreferencename.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("ItemReference  Null Value Not Allowed!"); ddlitemreferencename.Focus();
                }
                if (ddlsize.Text.ToString().Trim() == "" || ddlsize.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Size  Null Value Not Allowed!"); ddlsize.Focus();
                }
                if (ddlshadereferencename.Text.ToString().Trim() == "" || ddlshadereferencename.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("ShadeReference  Null Value Not Allowed!"); ddlsize.Focus();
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
        private void btnupdateaudit_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation_TrimsItem().Equals(true))
            {
                App_Code.tempitemdetail TM = new garment_erp2.App_Code.tempitemdetail()
                {
                    //datetime = DateTime.Now,
                    //isactive = true,
                    //itemdescription = txtitemdescription.Text.Trim().ToUpper(),
                    //Itemrefid = Convert.ToInt32(ddlitemreferencename.SelectedValue.ToString()),
                    //regid = Common.UserID,
                    //shadid = Convert.ToInt32(ddlshadereferencename.SelectedValue.ToString()),
                    //sizeid = Convert.ToInt32(ddlsize.SelectedValue.ToString()),
                    //trimssubcategoryid = Convert.ToInt32(ddlitemname.SelectedValue.ToString()),
                    isactive = true,
                    itemname = ddlitemname.Text.ToString().ToUpper(),
                    @ref = ddlitemreferencename.Text.Trim().ToString().ToUpper(),
                    shad = ddlshadereferencename.Text.Trim().ToString().ToUpper(),
                    size = ddlsize.Text.Trim().ToString().ToUpper(),

                };
                context.tempitemdetails.InsertOnSubmit(TM);
                context.SubmitChanges();
                MessageBox.Show(TM.tempid + " ITEM NUMBER GENERATED");

                bind_itemname();
                if (_mode == "crateitemid")
                {
                    commontrimsorder cm = new commontrimsorder();
                    cm._ID = TM.tempid;
                    cm._MODE = "updateitemid";
                    
                    this.Close();
                }
                //bind_itemreferencename(); bind_itemshadename(); bind_itemsize();
            }
        }

        private void ddlitemname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemreferencename_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            // if (ddlbookno.SelectedValue.ToString() != "System.Data.DataRowView" || ddlbookno.Text != "System.Data.DataRowView")


        }
        private void BIND_ref(string _itemname)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_waist("binditemrefbycategoryname", _itemname.ToUpper());
            if (dt.Rows.Count > 0)
            {
                ddlitemreferencename.DataSource = dt;
                ddlitemreferencename.DisplayMember = "REF";
                ddlitemreferencename.ValueMember = "REF";
            }

        }
        private void BIND_shad(string _itemname, string _ref)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindSHADrefbycategoryname", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                ddlshadereferencename.DataSource = dt;
                ddlshadereferencename.DisplayMember = "SHAD";
                ddlshadereferencename.ValueMember = "SHAD";
            }
        }
        private void BIND_size(string _itemname, string _ref, string _shad)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getitemidbyallitemlist("bindSIZErefbycategoryname", _itemname.ToUpper(), _ref.Trim().ToUpper(), _shad.Trim());
            if (dt.Rows.Count > 0)
            {
                ddlsize.DataSource = dt;
                ddlsize.DisplayMember = "size";
                ddlsize.ValueMember = "size";

            }
        }

        private void ddlitemname_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemname.SelectedValue.ToString() != "System.Data.DataRowView")
            {

                BIND_ref(ddlitemname.Text.Trim());

            }
        }

        private void ddlsize_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlsize.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_size(ddlitemname.Text.Trim(), ddlitemreferencename.Text.Trim().ToUpper(), ddlshadereferencename.Text.Trim().ToUpper());

            //}

        }

        private void ddlitemreferencename_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemreferencename.SelectedValue.ToString() != "System.Data.DataRowView")
            {

                BIND_shad(ddlitemname.Text.Trim(), ddlitemreferencename.Text.Trim().ToUpper());

            }
        }
        private void bind_categoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategoryname("bindtrimscategoryname");
            ddlcategoryname.DataSource = dt;
            ddlcategoryname.DisplayMember = "trimscategoryname";
            ddlcategoryname.ValueMember = "trimscategoryid";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            var CHKITEMNAME = (from x in context.trimssubcategorydetails
                               where x.subcategoryname == txtitemname.Text.Trim() && x.trimscategoryid == Convert.ToInt32(ddlcategoryname.SelectedValue.ToString())
                               select x).ToList();

            if (CHKITEMNAME.Count() == 0)
            {
                App_Code.trimssubcategorydetail tm = new garment_erp2.App_Code.trimssubcategorydetail()
                {
                    subcategoryname = txtitemname.Text.Trim(),
                    CODE = "d1",
                    datetime = DateTime.Now,
                    isactive = true,
                    regid = Common.UserID,
                    trimscategoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()),

                };
                context.trimssubcategorydetails.InsertOnSubmit(tm);
                context.SubmitChanges();
                MessageBox.Show("ITEM NAME CREATED");
                ddlitemname.Text = txtitemname.Text.Trim();
                txtitemname.Text = "";
            }
            else
            {
                MessageBox.Show("ITEM ALREADY EXIST!");
                txtitemname.Focus();
            }
        }

        private void ddlshadereferencename_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlshadereferencename.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_size(ddlitemname.Text.Trim(), ddlitemreferencename.Text.Trim().ToUpper(), ddlshadereferencename.Text.Trim().ToUpper());
            }
        }
    }
}
