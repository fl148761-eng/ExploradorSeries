using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExploradorSeries
{
    //Clase principal que almacena el objeto show
    public class Serie
    {
        //Objeto que contiene toda la información de la serie
        public Show show { get; set; }
    }
    //Clase que contiene los datos principales de la serie
    public class Show
    {
        public string name { get; set; } //Nombre de la serie 

        public string language { get; set; }//El idioma de la serie 

        public List<string> genres { get; set; } //EL genero de la serie 

        public Rating rating { get; set; } //El ranking de la serie 

        public Imagen image { get; set; } //Objeto que almacena la imagen de la serie

        public string summary { get; set; } //Resumen o descripción de la serie
    }

    //Clase que almacena la calificación de la serie
    public class Rating
    {
        //Contiene la clasificación aproximada de la serie, el signo "?" permite aceptar los valores nulos
        public double? average { get; set; }
    }
    //Clase que almacena la imagen de la serie
    public class Imagen
    {
        //URL de la imagen de la serie
        public string medium { get; set; }
    }
}
