using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DictionaryWithOperator.AppPage
{
    public partial class SinglePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnclick_Click(object sender, EventArgs e)
        {
            bool error = false;
            bool check = int.TryParse(txtNum1.Text, out int num1);
            if (check == false)
            {
                error = true;
                lblError1.Text = "Invalid Value";
                lblResult.Text = "";
            } else
            {
                lblError1.Text = "";
            }
            if (int.TryParse(txtNum2.Text, out int num2) == false)
            {
                error = true;
                lblError2.Text = "Invalid Value";
                lblResult.Text = "";
            } else
            {
                lblError2.Text = "";
            }

            if (error == false)
            {
                Dictionary<string, Func<int, int, int>> opr = new Dictionary<string, Func<int, int, int>>
                {
                    {"0",_add},
                    {"1",_sub},
                    {"2",_mul},
                    {"3",_div},
                    {"4",_max},
                    {"5",_min}
                };
                int ans = opr[Operatore.SelectedValue](num1, num2);
                lblResult.Text = "Result: " + ans;
            }
        }

        private int _add(int num1, int num2) => num1 + num2;
        private int _sub(int num1, int num2) => num1 - num2;
        private int _mul(int num1, int num2) => num1 * num2;
        private int _div(int num1, int num2) => num2 != 0 ? num1 / num2 : 0;
        private int _max(int num1, int num2) => num1 > num2 ? num1 : num2;
        private int _min(int num1, int num2) => num1 > num2 ? num2 : num1;
    }
}