using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace ExploradorSeries
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Evento para el botón de buscar 
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            //Llama al método que consulta la API
            await ConsultarSerie();
        }
        //Metodo que ayuda a cosultar la información de la serie 
        private async Task ConsultarSerie()
        {
            try
            {
                //Obtiene el nombre de la serie
                string serieBuscada = txtSerie.Text.Trim();

                //Si no se ha ingresado una serie al texbox se mostrara un mensaje 
                if (string.IsNullOrEmpty(serieBuscada))
                {
                    MessageBox.Show("Ingrese una serie");
                    return;
                }
                //URL de la API con el nombre de la serie
                string url = "https://api.tvmaze.com/search/shows?q=" + serieBuscada;

                using (HttpClient cliente = new HttpClient())
                {
                    //Envia una solicitud al Get de la API
                    HttpResponseMessage respuesta = await cliente.GetAsync(url);
                    //Guarda la respuesta JSON en una variable
                    string json = await respuesta.Content.ReadAsStringAsync();
                    //Si la respeusta fue exitosa se encontrara los datos de la serie 
                    if (respuesta.IsSuccessStatusCode)
                    {

                        //Convierte el JSON en una lista de objetos Serie
                        List<Serie> listaSeries = JsonConvert.DeserializeObject <List<Serie>>(json);

                        //si la lista contiene resultados
                        if (listaSeries.Count > 0)
                        {
                            //Obtiene la primera serie encontrada
                            Serie datosSerie = listaSeries[0];
                            //Muestra el nombre de la serie 
                            lblNombre.Text = datosSerie.show.name;
                            //Muestra el idioma de la serie
                            lblIdioma.Text = datosSerie.show.language;
                            //Muestra el genero de la serie 
                            lblGenero.Text = datosSerie.show.genres[0];
                            //Muestra el ranking 
                            lblRating.Text = "" + (datosSerie.show.rating.average ?? 0);
                            //Muestra el resumen de la serie y elimina las etiquetas HTML del resumen 
                            txtResumen.Text = Regex.Replace(datosSerie.show.summary, "<.*?>", string.Empty);
                            //Muetsra el poster de la serie 
                            picturePoster.Load(datosSerie.show.image.medium);
                            //Guarda el rating en una variable
                            double rating = datosSerie.show.rating.average ?? 0;
                            //Muetra las estrellas según su clasificacion del ranking 
                            if (rating >= 8)
                            {
                                lblEstrellas.Text = "★★★★★";
                            }
                            else if (rating >= 6)
                            {
                                lblEstrellas.Text = "★★★★☆";
                            }
                            else if (rating >= 4)
                            {
                                lblEstrellas.Text = "★★★☆☆";
                            }
                            else if (rating >= 2)
                            {
                                lblEstrellas.Text = "★★☆☆☆";
                            }
                            else
                            {
                                lblEstrellas.Text = "★☆☆☆☆";
                            }
                        }
                        else
                        {
                            //Muestra un mensaje por si no se encontro la serie
                            MessageBox.Show("Serie no encontrada");
                        }
                    }
                }
            }
            catch
            {
                //Mensaje si ocurre un error en la consulta
                MessageBox.Show("Error al consultar la API");
            }
        }

    }


}
