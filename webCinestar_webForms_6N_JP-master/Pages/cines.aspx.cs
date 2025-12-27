using System;

namespace webCinestar_webForms_6N_JP.Pages
{
    public partial class cines : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            rptCines.DataSource = new Controllers.CinestarController().getCinesList();
            if (rptCines.DataSource == null) Response.Redirect("index.aspx");
            rptCines.DataBind();
        }
    }
}