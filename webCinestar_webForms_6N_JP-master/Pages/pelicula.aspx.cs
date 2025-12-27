using System;

namespace webCinestar_webForms_6N_JP.Pages
{
    public partial class pelicula : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string idd = Request.QueryString["id"];
            if (idd == null) Response.Redirect("index.aspx");
            if (int.TryParse(idd, out int id))
            {
                fvPelicula.DataSource = new Controllers.CinestarController().getPeliculaModel(id);
                if (fvPelicula.DataSource == null) Response.Redirect("index.asxp");
                fvPelicula.DataBind();
            }
            else Response.Redirect("index.aspx");
        }
    }
}