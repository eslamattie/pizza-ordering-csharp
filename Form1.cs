using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project_ByC_
{


    public partial class Form1 : Form
    {
        int price = 0;
        public void AddToppingsorRemove(CheckBox ckchoisse, string schoisse)
        {
            if (ckchoisse.Checked == true)
            {
                price += 5;
                if (txtToppings.Text == "")
                {
                    txtToppings.Text = schoisse;
                }
                else
                {
                    txtToppings.Text += ", " + schoisse;
                }
            }
            else
            {
                price -= 5;
                if (txtToppings.Text == schoisse)
                {
                    txtToppings.Text = "";
                }
                else
                {
                    txtToppings.Text = txtToppings.Text.Replace(schoisse + ", ", "");
                    txtToppings.Text = txtToppings.Text.Replace(", " + schoisse, "");
                    txtToppings.Text = txtToppings.Text.Replace(schoisse, "");
                }
            }
            lpTotalPrice.Text = price.ToString();
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Pizza Order";
        }

        private void rpSmall_CheckedChanged(object sender, EventArgs e)
        {
            txtSize.Text = "Small";
            if (rbSmall.Checked == true)
            {
                price += 10;
                lpTotalPrice.Text = price.ToString();
            }
            else
            {
                price -= 10;
                lpTotalPrice.Text = price.ToString();
            }
        }

        private void rpMeduim_CheckedChanged(object sender, EventArgs e)
        {
            txtSize.Text = "Meduim";
            if (rbMeduim.Checked == true)
            {
                price += 15;
                lpTotalPrice.Text = price.ToString();
            }
            else
            {
                price -= 15;
                lpTotalPrice.Text = price.ToString();
            }
        }

        private void rpLarg_CheckedChanged(object sender, EventArgs e)
        {
            txtSize.Text = "Larg";
            if (rbLarg.Checked == true)
            {
                price += 20;
                lpTotalPrice.Text = price.ToString();
            }
            else
            {
                price -= 20;
                lpTotalPrice.Text = price.ToString();
            }
        }


        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            txtCrustType.Text = "Thin Crust";
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            txtCrustType.Text = "ThinK Crust";
            if (rbThinkCrust.Checked == true)
            {
                price += 15;
                lpTotalPrice.Text = price.ToString();
            }
            else
            {
                price -= 15;
                lpTotalPrice.Text = price.ToString();
            }
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEatIn.Checked == true)
            {
                txtWhereToEat.Text = "Eat In";
            }
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTakeOut.Checked == true)
            {
                txtWhereToEat.Text = "Take Out";
            }
        }

        private void ckExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            AddToppingsorRemove(ckExtraChees, "Extra Chees");
        }

        private void ckMushrooms_CheckedChanged(object sender, EventArgs e)
        {

            AddToppingsorRemove(ckMushrooms, "Mushrooms");
        }

        private void ckTomatoes_CheckedChanged(object sender, EventArgs e)
        {

            AddToppingsorRemove(ckTomatoes, "Tomatoes");
        }

        private void ckOnion_CheckedChanged(object sender, EventArgs e)
        {
            AddToppingsorRemove(ckOnion, "Onion");
        }

        private void ckOlives_CheckedChanged(object sender, EventArgs e)
        {
            AddToppingsorRemove(ckOlives, "Olives");
        }

        private void ckGreenPappers_CheckedChanged(object sender, EventArgs e)
        {
            AddToppingsorRemove(ckGreenPappers, "Green Pappers");
        }

        private void gpSize_Enter(object sender, EventArgs e)
        {
                
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gpSize.Enabled = false;
                gbCrustType.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
                btnOrderPizza.Enabled = false;
            }
     
        }

        private void PtnResetForm_Click(object sender, EventArgs e)
        {

            gpSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            btnOrderPizza.Enabled = true;
            rbSmall.Checked = true;
            rbThinCrust.Checked = true;
            ckExtraChees.Checked = false;
            ckGreenPappers.Checked = false;
            ckMushrooms.Checked = false;
            ckOlives.Checked = false;
            ckOnion.Checked = false;
            ckTomatoes.Checked = false;
            
        }

    }
}
