using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Speech.Synthesis;

namespace garment_erp2.PRESSING_DEPT
{
    public partial class PRESSINGFINISHING : Form
    {
        SpeechSynthesizer speaker = new SpeechSynthesizer();
        bool flag = false;

        public PRESSINGFINISHING()
        {
            InitializeComponent();
            foreach (InstalledVoice voice in speaker.GetInstalledVoices())
            {
                txtbarcodescanning.Text = voice.VoiceInfo.Name;
            }

        }

        private void PRESSINGFINISHING_Load(object sender, EventArgs e)
        {
            txtbarcodescanning.Focus();

        }

        private void txtbarcodescanning_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtbarcodescanning_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txtbarcodescanning_LostFocus(object sender, EventArgs e)
        {



        }

        private void txtbarcodescanning_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        public void getbarcodedata_new(string _barcode)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            BO_Add_productionbarcodeprocess objbarcode = new BO_Add_productionbarcodeprocess();
            BAL_Add_productionbarcodeprocess balbarcode = new BAL_Add_productionbarcodeprocess();

            dt = null;
            dataGridView1.DataSource = null;

            if (_barcode != "")
            {
                dt = bal.IU_cuttingdept_pocontrolchart("GETBARCODEDETAILS_PO", _barcode.Trim());

                if (dt.Rows.Count > 0)
                {
                    objbarcode.Datetime = DateTime.Now;
                    objbarcode.Isactive = true;
                    objbarcode.Mid = Convert.ToInt32(dt.Rows[0]["markerid"].ToString());
                    objbarcode.Opid = Convert.ToInt32(8);
                    objbarcode.Partycuttingid = Convert.ToInt32(dt.Rows[0]["partycuttingid"].ToString());
                    objbarcode.Pono = (dt.Rows[0]["pono"].ToString());
                    objbarcode.Qty = Convert.ToInt32(dt.Rows[0]["qty"].ToString());
                    objbarcode.Regid = Common.UserID;

                    try
                    {
                        balbarcode.INSERT_PRODUCTIONBARCODE("productionbarcodeprocesschart", objbarcode);
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                    txtbarcodescanning.Focus();
                }
            }
        }
        public void getbarcodedata(string _barcode)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            Int32 _cnt = 0;

            if (_barcode != "")
            {
                dt = bal.IU_cuttingdept_pocontrolchart("GETBARCODEDETAILS_PO", _barcode.Trim());

                if (dt.Rows.Count > 0)
                {
                    _cnt = Convert.ToInt32(dt.Rows[0]["total"].ToString()) + 1;
                    dt2 = bal.IU_PRESSING_DEPT("updatepcsbybarcodescanning", Convert.ToInt32(dt.Rows[0]["id"].ToString()), _cnt);

                    dt = bal.IU_cuttingdept_pocontrolchart("GETBARCODEDETAILS_PO", _barcode.Trim());

                    BAL_MASTERCHART balm = new BAL_MASTERCHART();

                    DataTable dtn = new DataTable();
                    dtn = balm.getponoandcolorandmarkeridbypartycuttingid1("getponoandcolorandmarkeridbypartycuttingid", dt.Rows[0]["pono"].ToString().Trim(), dt.Rows[0]["color"].ToString().Trim(), dt.Rows[0]["size"].ToString().Trim());

                    BO_Add_productionbarcodeprocess objprocss = new BO_Add_productionbarcodeprocess();
                    BAL_Add_productionbarcodeprocess balprocess = new BAL_Add_productionbarcodeprocess();
                    DataTable dtcheckpoid = new DataTable();

                    dtcheckpoid = balprocess.checkpoidexistornot("checkpoidexistornot", Convert.ToInt32(dt.Rows[0]["poid"].ToString()));
                    if (dtcheckpoid.Rows.Count > 0)
                    {
                        DataTable dttaggingqty = new DataTable();
                        dttaggingqty = balprocess.checkpoidexistornot("gettotaltaggingqty", Convert.ToInt32(dt.Rows[0]["poid"].ToString()));

                        DataTable dttaggingqtyupdate = new DataTable();
                        dttaggingqtyupdate = balprocess.updateproductionbarcodeqty("updateproductionbarcodeqty", Convert.ToInt32(dttaggingqty.Rows[0]["qty"].ToString()), Convert.ToInt32(dtcheckpoid.Rows[0]["productionbarcodeid"].ToString()));

                    }
                    else
                    {
                        objprocss.Barcodenumber = _barcode.Trim();
                        objprocss.Color = dt.Rows[0]["color"].ToString();
                        objprocss.Datetime = DateTime.Now;
                        objprocss.Layqtyupdatedatetime = DateTime.Now;
                        objprocss.Isscanning = true;
                        objprocss.Isactive = true;
                        objprocss.Productionopid = 15;
                        objprocss.Pono = dt.Rows[0]["PONO"].ToString();
                        objprocss.Qty = 1;
                        objprocss.Regid = Common.UserID;
                        objprocss.Partycuttingid = Convert.ToInt32(dtn.Rows[0]["partycuttingid"].ToString());
                        objprocss.Poid = Convert.ToInt32(dt.Rows[0]["poid"].ToString());
                        objprocss.Markerid = Convert.ToInt32(dt.Rows[0]["markerid"].ToString());
                        objprocss.Operationstatus = "OPEN";

                        try
                        {
                            balprocess.INSERT_taggin("insert_tagging", objprocss);
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);

                        }
                    }

                    //string _speech = string.Empty;
                    //_speech = "PONO NUMBER " + dt.Rows[0]["pono"].ToString() + dt.Rows[0]["COLOR"].ToString() + "COLOR" + dt.Rows[0]["SIZE"].ToString().Trim() + " SIZE";
                    //Play(_speech);

                    txtbarcodescanning.Text = ""; txtbarcodescanning.Focus();
                    txtbarcodescanning.Focus();
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].Width = 100;
                    dataGridView1.Columns[2].Width = 300;
                    dataGridView1.Columns[3].Width = 100;
                    Common.gridcolor2(dataGridView1);
                }
            }


        }
        private void txtbarcodescanning_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {


        }


        private void txtbarcodescanning_TextChanged(object sender, EventArgs e)
        {
            getbarcodedata(txtbarcodescanning.Text.Trim());



        }
        private void Play(string words)
        {
            speaker.Volume = 100;
            speaker.SpeakAsync(words);
        }
    }
}
