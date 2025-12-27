using System;

namespace webCinestar_webForms_6N_JP.Pages
{
    public partial class peliculas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request.QueryString["id"];
            if ( id == null ) Response.Redirect("index.aspx");

            if (id == "cartelera" || id == "estrenos")
            {
                id = id == "cartelera" ? "1" : "2";
                rptPeliculas.DataSource = new Controllers.CinestarController().getPeliculasList(id);
                if (rptPeliculas.DataSource == null) Response.Redirect("index.aspx");
                rptPeliculas.DataBind();
            }
            else Response.Redirect("index.aspx");
        }

    }
}