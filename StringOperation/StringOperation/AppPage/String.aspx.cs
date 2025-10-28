using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StringOperation.AppPage
{
    public partial class String : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            string str = txtStr.Text.Trim();
            if (str == "")
            {
                lblError.Text = "Enter Some String";
            }
            else
            {
                if (rdobtnUppercase.Checked)
                {
                    txtOutput.Text = $" Uppercase {str.ToUpper()}";
                    lblError.Text = "";
                } else if (rdobtnLowercase.Checked)
                {
                    txtOutput.Text = $"Lowercase {str.ToLower()}";
                    lblError.Text = "";
                } else if (rdobtnRightFiveCharacter.Checked)
                {
                    string updatedStr = str.Substring(str.Length - 5);
                    txtOutput.Text = $"Right Five Char. {updatedStr}";
                    lblError.Text = "";
                } else if (rdobtnLeftFiveCharecter.Checked)
                {
                    string updatedStr = str.Substring(0, 5);
                    txtOutput.Text = $"Left Five Char. {updatedStr}";
                    lblError.Text = "";
                }
            }
        }
    }
}