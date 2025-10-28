using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NumberOpretion.AppPage
{
    public partial class Number : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            string Number = txtNum.Text.Trim();

            if (Number == "")
            {
                lblError.Text = "Enter a Value!";
            }
            else
            {
                int Num = Convert.ToInt32(Number);
                if (rdobtnOddEven.Checked)
                {
                    if (Num % 2 == 0)
                    {
                        txtAns.Text = $"{Num} is Even";
                    }
                    else
                    {
                        txtAns.Text = $"{Num} is Odd";
                    }
                } else if (rdobtnPositiveNagative.Checked)
                {
                    if (Num > 0)
                    {
                        txtAns.Text = $"{Num} is Positive";
                    } else if (Num < 0)
                    {
                        txtAns.Text = $"{Num} is Nagative";
                    } else
                    {
                        txtAns.Text = $"{Num} is Zero";
                    }
                } else if (rdobtnSQure.Checked)
                {
                    int SNum = Num * Num;
                    txtAns.Text = $"Squar of Number {Num} is {SNum}";
                } else
                {
                    int FNum = 0;
                    for (global::System.Int32 i = 0; i <= Num; i++)
                    {
                        FNum = FNum + i;
                    }
                    txtAns.Text = $"Factorial of {Num} is {FNum}";
                }
            }
        }
    }
}