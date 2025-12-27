using System.Collections.Generic;
using System.Data;
using webCinestar_webForms_6N_JP.Models;

namespace webCinestar_webForms_6N_JP.Controllers
{
    public class CinestarController
    {
        Db db = new Db("cnCinestar");
        
        internal object getCines()
        {
            db.Sentencia("sp_getCines");
            return db.getDataTable();
        }

        internal object getCinesList()
        {
            db.Sentencia("sp_getCines");
            DataTable dt = db.getDataTable();
            if (dt == null) return null;

            List<Cine> cines = new List<Cine>();
            foreach (DataRow dr in dt.Rows)
                cines.Add(new Cine(dr) );

            return cines;
        }

        internal object getPeliculas(string id)
        {
            db.Sentencia("sp_getPeliculas " + id);
            return db.getDataTable();
        }

        internal object getPeliculasList(string id)
        {
            db.Sentencia("sp_getPeliculas " + id);
            DataTable dt = db.getDataTable();
            if (dt == null) return null;

            List<Pelicula> peliculas = new List<Pelicula>();
            foreach (DataRow dr in dt.Rows)
                peliculas.Add(new Pelicula(dr));

            return peliculas;
        }

        internal object getPelicula(int id)
        {
            db.Sentencia("sp_getPelicula " + id);
            return db.getDataTable();
        }

        internal object getPeliculaModel(int id)
        {
            db.Sentencia("sp_getPelicula " + id);
            DataTable dt = db.getDataTable();
            if (dt == null) return null;

            List<Pelicula> peliculas = new List<Pelicula>();
            peliculas.Add(new Pelicula(dt.Rows[0]));
            return peliculas;
        }

    }
}