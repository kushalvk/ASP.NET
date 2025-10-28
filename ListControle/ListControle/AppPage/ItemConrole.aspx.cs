using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ListControle.AppPage
{
    public partial class ItemConrole : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnCreateRdo_Click(object sender, EventArgs e)
        {
            String cty = txtCity.Text;
            ListItem item = new ListItem();
            item.Text = item.Value = cty;
            item.Selected = true;

            rdols.Items.Add(item);
        }

        protected void btnCreateCheck_Click(object sender, EventArgs e)
        {
            String cty = txtCity.Text;
            ListItem item = new ListItem();
            item.Text = item.Value = cty;
            item.Selected = true;

            chkls.Items.Add(item);
        }

        protected void btnOddSelection_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < chkls.Items.Count; i++)
            {
                if (i % 2 == 0)
                {
                    chkls.Items[i].Selected = true;
                } else
                {
                    chkls.Items[i].Selected = false;
                }
            }
        }

        protected void btnEvenSelection_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < chkls.Items.Count; i++)
            {
                if (i % 2 == 0)
                {
                    chkls.Items[i].Selected = false;
                }
                else
                {
                    chkls.Items[i].Selected = true;
                }
            }
        }

        protected void btnSelectedRdo_Click(object sender, EventArgs e)
        {
            lblOutput.Text = string.Empty;
            lblOutput.Text = rdols.SelectedItem.Text;
        }

        protected void btnSelectedchk_Click(object sender, EventArgs e)
        {
            lblOutput.Text = string.Empty;
            for (int i = 0; i < chkls.Items.Count; i++)
            {
                if (chkls.Items[i].Selected == true)
                {
                    lblOutput.Text += chkls.Items[i].Text + "  ";
                }
            }
        }
    }
}