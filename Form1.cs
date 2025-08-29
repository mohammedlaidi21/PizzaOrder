using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaOrderAppSolution
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float PriceSize()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if (rbMedium.Checked)
            {
                return Convert.ToSingle(rbMedium.Tag);
            }
            else
            {
                return Convert.ToSingle(rbLarg.Tag);
            }
        }
        float PriceCrustType()
        {
            if (rbThinCrust.Checked)
            {
                return Convert.ToSingle(rbThinCrust.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThinkCrust.Tag);
            }
        }
        float PriceToppings()
        {
            float Price = 0;

            if (chkExtreChees.Checked)
            {
                Price += Convert.ToSingle(chkExtreChees.Tag);
            }

            if (chkMushrooms.Checked)
            {
                Price += Convert.ToSingle(chkMushrooms.Tag);
            }

            if (chkTomatoes.Checked)
            {
                Price += Convert.ToSingle(chkTomatoes.Tag);
            }

            if (chkOnion.Checked)
            {
                Price += Convert.ToSingle(chkOnion.Tag);
            }

            if (chkOlive.Checked)
            {
                Price += Convert.ToSingle(chkOlive.Tag);
            }

            if (chkGreenPeppers.Checked)
            {
                Price += Convert.ToSingle(chkGreenPeppers.Tag);
            }

            return Price;
        }

        float GetTotalPrice()
        {
            byte NumberOfPieces = Convert.ToByte(nudNumberOfPizzaPieces.Value);
            return ((PriceSize() + PriceCrustType() + PriceToppings()) * NumberOfPieces);
        }
        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + GetTotalPrice().ToString();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if(rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if(rbLarg.Checked)
            {
                lblSize.Text = "Larg";
                return;
            }
        }

        void UpdateCrustType()
        {
            UpdateTotalPrice();
            if (rbThinkCrust.Checked)
            {
                lblCrustType.Text = "Think Crust";
                return;
            }

            if(rbThinCrust.Checked)
            {
                lblCrustType.Text = "Thin Crust";
                return;
            }
        }

        void UpdateWhereToEat()
        {
            UpdateTotalPrice();
            if (rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In";
                return;
            }
            if(rbTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out";
                return;
            }
        }
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sTopping = "";

            if (chkExtreChees.Checked)
            {
                sTopping = "Extra Chees";
            }

            if (chkMushrooms.Checked)
            {
                sTopping += ", Mushrooms";
            }

            if (chkTomatoes.Checked)
            {
                sTopping += ", Tomatoes";
            }

            if (chkOnion.Checked)
            {
                sTopping += ", Onion";
            }

            if (chkOlive.Checked)
            {
                sTopping += ", Olive";
            }

            if (chkGreenPeppers.Checked)
            {
                sTopping += ", Green Peppers";
            }

            if (sTopping.StartsWith(","))
            {
                sTopping = sTopping.Substring(1, sTopping.Length - 1).Trim();
            }

            if (sTopping == "")
            {
                sTopping = "No Toppings";
            }

            lblToppings.Text = sTopping;

        }

        void UpdateSummaryOrder()
        {
            UpdateSize();
            UpdateCrustType();
            UpdateWhereToEat();
            UpdateToppings();
            UpdateTotalPrice();
        }

        void UpdateNumberOfPizzaPieces()
        {
            UpdateTotalPrice();
            lblNumberOfPieces.Text = nudNumberOfPizzaPieces.Value.ToString();
        }

        void ResetForm()
        {
            //Reset Order Button
            btnOrderPizza.Enabled = true;

            //Reset Groups
            gbSize.Enabled = true;
            gbCrust.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            gbNumberOfPizzaPieces.Enabled = true;

            nudNumberOfPizzaPieces.Value = 1;
            

            //Reset Size
            rbMedium.Checked = true;

            //Reset Crust Type
            rbThinCrust.Checked = true;

            //Reset where to Eat
            rbEatIn.Checked = true;

            //Reset Toppings
            chkExtreChees.Checked = false;
            chkMushrooms.Checked = false;
            chkTomatoes.Checked = false;
            chkOnion.Checked = false;
            chkOlive.Checked = false;
            chkGreenPeppers.Checked = false;
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void chkExtreChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlive_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Passed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                btnOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbCrust.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
                gbNumberOfPizzaPieces.Enabled = false;
            }
            else
            {
                MessageBox.Show("Update Your Order", "Update", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateSummaryOrder();
        }

        private void nudNumberOfPizzaPieces_ValueChanged(object sender, EventArgs e)
        {
            UpdateNumberOfPizzaPieces();
        }
    }
}
