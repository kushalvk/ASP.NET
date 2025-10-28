using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ArithmeticOperation.AppPage
{
    public partial class NumberOperation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddition_Click(object sender, EventArgs e)
        {
            int Num1 = Convert.ToInt32(txtNum1.Text);
            int Num2 = Convert.ToInt32(txtNum2.Text);
            lblError.Text = "";
            txtAns.Text = $"{Num1} + {Num2} = {Num1 + Num2}";
        }

        protected void btnSubtraction_Click(object sender, EventArgs e)
        {
            int Num1 = Convert.ToInt32(txtNum1.Text);
            int Num2 = Convert.ToInt32(txtNum2.Text);
            lblError.Text = "";
            txtAns.Text = $"{Num1} - {Num2} = {Num1 - Num2}";
        }

        protected void Multiplication_Click(object sender, EventArgs e)
        {
            int Num1 = Convert.ToInt32(txtNum1.Text);
            int Num2 = Convert.ToInt32(txtNum2.Text);
            lblError.Text = "";
            txtAns.Text = $"{Num1} * {Num2} = {Num1 * Num2}";
        }

        protected void Division_Click(object sender, EventArgs e)
        {
            int Num1 = Convert.ToInt32(txtNum1.Text);
            int Num2 = Convert.ToInt32(txtNum2.Text);

            if (Num2 == 0)
            {
                txtAns.Text = "";
                lblError.Text = "Error: Can't Divied By Zero!";
            }
            else
            {
                txtAns.Text = $"{Num1} / {Num2} = {Num1 / Num2}";
                lblError.Text = "";
            }
        }
    }
}