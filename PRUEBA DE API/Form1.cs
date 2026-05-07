using Newtonsoft.Json;
using prueba.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRUEBA_DE_API
{
    public partial class Form1 : Form
    {
        private readonly string apiUrl = "https://localhost:7091/api/Tabla1";

        private readonly HttpClient _httpClient;
        public Form1()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await listaregistros();
        }
      

        private async Task listaregistros()
        {
            HttpResponseMessage repose = await _httpClient.GetAsync(apiUrl);

            if (repose.IsSuccessStatusCode)
            {
                string json = await repose.Content.ReadAsStringAsync();

                var apiRespuesta = JsonConvert.DeserializeObject<dynamic>(json);

                var registrosJson = apiRespuesta.consulta.ToString();

                var registros = JsonConvert.DeserializeObject<List<Tabla1>>(registrosJson);
            }

            else
            {
                MessageBox.Show("Error al obtener los datos de la API: ");
            }
        }
        private async Task CrearRegistro()
        {
            Tabla1 registro = new Tabla1
            {
                Nombre = txbNombre.Text,
                Edad = int.Parse(txbEdad.Text),
                Matricula = int.Parse(txbMatricula.Text),
                Tipo = int.Parse(txbTipo.Text)
            };

            string jsonData = JsonConvert.SerializeObject(registro);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("Creado");
            else
                MessageBox.Show("Error");
        }

        private async Task ActualizarRegistro()
        {
            int id = int.Parse(txbId.Text);

            Tabla1 registroActualizado = new Tabla1
            {
                Nombre = txbNombre.Text,
                Edad = int.Parse(txbEdad.Text),
                Matricula = int.Parse(txbMatricula.Text),
                Tipo = int.Parse(txbTipo.Text)
            };

            string jsonData = JsonConvert.SerializeObject(registroActualizado);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{apiUrl}/{id}", content);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("Actualizado");
            else
                MessageBox.Show("Error");
        }

        private async Task eliminarRegistro()
        {
            int id = int.Parse(txbId.Text);

            HttpResponseMessage response = await _httpClient.DeleteAsync($"{apiUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Registro eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Error al eliminar registro: {response.ReasonPhrase}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task actualizarParcial()
        {
            var diccionarioDatos = new Dictionary<string, object>();
            diccionarioDatos.Add("cantidad", 60);

            int id = 1;

            string json = JsonConvert.SerializeObject(diccionarioDatos);

            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{apiUrl}/{id}")
            {
                Content = content
            };
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            await CrearRegistro();
            listaregistros(); // refresca la tabla
        }
        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await ActualizarRegistro();
            listaregistros();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            await eliminarRegistro();
            listaregistros();
        }
        private async void btnPatch_Click(object sender, EventArgs e)
        {
            listaregistros();
            await actualizarParcial();
        }
    }
}