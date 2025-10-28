using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calculater.AppPage
{
    public partial class Diretory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected bool Validation()
        {

        }

        protected void drpArithmatic_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool IsError = false;

            if (!int.TryParse(txtNum1.Text, out int N1))
            {
                IsError = true;
                lblErr1.Text = "Invalid Input";
            }
            else
            {
                lblErr1.Text = string.Empty;
            }

            if (!int.TryParse(txtNum2.Text, out int N2))
            {
                IsError = true;
                lblErr2.Text = "Invalid Input";
            }
            else
            {
                lblErr2.Text = string.Empty;
            }

            if (!IsError)
            {
                Dictionary<int, Func<int, int, int>> opration = new Dictionary<int, Func<int, int, int>>
                {
                    {0, Add}, {1, Sub}, {2, Mul}, {3, Div}, {4, Mod}
                };
                int ans = opration[drpArithmatic.SelectedIndex](N1, N2);
                lblAns.Text = "Answer: " + ans;
            }
        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            bool IsError = false;
            if (!int.TryParse(txtNum1.Text, out int N1))
            {
                IsError = true;
                lblErr1.Text = "Invalid Input";
            } else
            {
                lblErr1.Text = string.Empty;
            }

            if (!int.TryParse(txtNum2.Text, out int N2))
            {
                IsError = true;
                lblErr2.Text = "Invalid Input";
            }
            else
            {
                lblErr2.Text = string.Empty;
            }

            if (!IsError) {
                Dictionary<int, Func<int, int, int>> opration = new Dictionary<int, Func<int, int, int>>
                {
                    {0, Add}, {1, Sub}, {2, Mul}, {3, Div}, {4, Mod}
                };
                int ans = opration[drpArithmatic.SelectedIndex](N1, N2);
                lblAns.Text = "Answer: " + ans;
            }
        }

        protected int Add(int num1, int num2) => num1 + num2;

        protected int Sub(int num1, int num2) => num1 - num2;

        protected int Mul(int num1, int num2) => num1 * num2;

        protected int Div(int num1, int num2) => num2 != 0 ? num1 / num2 : 0;

        protected int Mod(int num1, int num2) => num1 % num2;
    }
}