using Newtonsoft.Json;
using prueba.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRUEBA_DE_API
{
    public partial class Form1 : Form
    {
        private readonly string apiUrl = "  'https://localhost:7091/api/Tabla1'";
        private readonly HttpClient _httpClient;
        public Form1()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listaregistros();
        }
        private async Task listaregistros()
        {
            HttpResponseMessage repose = await _httpClient.GetAsync(apiUrl);

            if (repose.IsSuccessStatusCode)
            {
                string json = await repose.Content.ReadAsStringAsync();

                var apiRespuesta = JsonConvert.DeserializeObject<dynamic>(json);

                var registrosJson = apiRespuesta.consulta.Tostring();

                var registros = JsonConvert.DeserializeObject<List<Tabla1>>(registrosJson);
            }

            else
            {
                MessageBox.Show("Error al obtener los datos de la API: ");
            }
        }
    }
}