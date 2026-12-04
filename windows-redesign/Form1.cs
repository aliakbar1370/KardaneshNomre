using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace m
{
    public partial class frmCalc : Form
    {
        public frmCalc()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            byte katbi = Convert.ToByte(txtkatbi.Text);
            byte amali = Convert.ToByte(txtAmali.Text);
            double result = (katbi * 0.25 + amali * 0.75) / 5;
            if (result >= 14 && katbi >= 50 && amali >= 70)
            {
                txtResult.Text = result.ToString();
                lblResult.Text = "قبول";
                lblResult.ForeColor = Color.Green;
            }
            else
            {
                txtResult.Text = "92";
                lblResult.Text = "مردود";
                lblResult.ForeColor = Color.Red;
            }
            txtkatbi.Text = "";
            txtAmali.Text = "";
            txtkatbi.Focus();
        }

        private void frmCalc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar ==Convert.ToChar(Keys.Enter))
                SendKeys.Send("{tab}");
        }

        private void txtkatbi_Leave(object sender, EventArgs e)
        {
            if (txtkatbi.Text == "")
            {
                txtResult.Text = "";
                lblResult.Text = "نمره کتبی را وارد نمایید";
                lblResult.ForeColor = Color.Red;
                txtkatbi.Focus();
            }
            else
            {
                int katbi = Convert.ToInt32(txtkatbi.Text);
                if (katbi < 0 || katbi > 100)
                {
                    txtResult.Text = "";
                    lblResult.Text = "نمره کتبی وارد شده اشتباه است";
                    lblResult.ForeColor = Color.Red;
                    txtkatbi.Text = "";
                    txtkatbi.Focus();
                }
                else
                {
                    txtResult.Text = "";
                    lblResult.Text = "";
                }
            }
        }

        private void txtAmali_Leave(object sender, EventArgs e)
        {
            if (txtAmali.Text == "")
            {
                txtResult.Text = "";
                lblResult.Text = "نمره عملی را وارد نمایید";
                lblResult.ForeColor = Color.Red;
                txtAmali.Focus();
            }
            else
            {
                int amali = Convert.ToInt32(txtAmali.Text);
                if (amali < 0 || amali > 100)
                {
                    txtResult.Text = "";
                    lblResult.Text = "نمره عملی وارد شده اشتباه است";
                    lblResult.ForeColor = Color.Red;
                    txtAmali.Text = "";
                    txtAmali.Focus();
                }
                else
                {
                    txtResult.Text = "";
                    lblResult.Text = "";
                }
            }
        }

        
    }
}
