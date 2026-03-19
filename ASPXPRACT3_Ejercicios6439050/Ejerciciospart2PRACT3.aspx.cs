using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASPXPRACT3_Ejercicios6439050
{
    public partial class Ejerciciospart2PRACT3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["strProduct"] != null)
            {
                ddlCategory.SelectedValue = Request.Cookies["ddlCategory"].Value;
                ddlSupplier.SelectedValue = Request.Cookies["ddlSupplier"].Value;

                lblProduct.Text = Request.Cookies["strProduct"].Value;
                txtDescription.Text = Request.Cookies["strDescription"].Value;
                lblImage.Text = Request.Cookies["strImage"].Value;

                decimal decPrice =
                    Convert.ToDecimal(Request.Cookies["decPrice"].Value);

                lblPrice.Text = decPrice.ToString("c");

                lblNumberInStock.Text = Request.Cookies["bytNumberInStock"].Value;
                lblNumberOnOrder.Text = Request.Cookies["bytNumberOnOrder"].Value;
                lblReorderLevel.Text = Request.Cookies["bytReorderLevel"].Value;

                byte bytNumberInStock =
                    Convert.ToByte(Request.Cookies["bytNumberInStock"].Value);

                byte bytNumberOnOrder =
                    Convert.ToByte(Request.Cookies["bytNumberOnOrder"].Value);

                decimal decValueInStock = decPrice * bytNumberInStock;
                decimal decValueOnOrder = decPrice * bytNumberOnOrder;

                lblNumberInStock.Text = bytNumberInStock + " (Value: " + decValueInStock.ToString("c") + ")";
                lblNumberOnOrder.Text = bytNumberOnOrder + " (Value: " + decValueOnOrder.ToString("c") + ")";
            }

            if (!IsPostBack)
            {
                ddlCategory.Items.Add("Footwear - Women's");
                ddlCategory.Items.Add("Footwear - Men's");
                ddlCategory.Items.Add("Accessories");

                ddlSupplier.Items.Add("Nike");
                ddlSupplier.Items.Add("Adidas");
                ddlSupplier.Items.Add("Puma");
            }

        }
    }
}