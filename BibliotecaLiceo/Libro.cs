using System;
using System.Collections.Generic;

namespace BibliotecaLiceo
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public int Stock { get; set; }

        public static List<Libro> GenerarCatalogo()
        {
            return new List<Libro>
            {
                new Libro { Id=1, Titulo="Historia del Ecuador", Autor="Enrique Ayala Mora", Categoria="Historia Nacional", Stock=3 },
                new Libro { Id=2, Titulo="La Segunda Guerra Mundial", Autor="Winston Churchill", Categoria="Historia Universal", Stock=0 }, // STOCK 0: Úsalo para probar el error de "No disponible"
                new Libro { Id=3, Titulo="Sapiens: De animales a dioses", Autor="Yuval Noah Harari", Categoria="Antropología", Stock=5 },
                new Libro { Id=4, Titulo="Las Venas Abiertas de América Latina", Autor="Eduardo Galeano", Categoria="Historia Política", Stock=2 },
                new Libro { Id=5, Titulo="El Imperio Romano", Autor="Isaac Asimov", Categoria="Historia Antigua", Stock=4 }
            };
        }
    }
}