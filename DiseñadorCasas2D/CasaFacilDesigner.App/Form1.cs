using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace CasaFacilDesigner.App
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5099/") // <-- TU URL BASE AQUÍ
        };

        public Form1()
        {
            InitializeComponent();
        }

        // DTOs cliente (simples)
        class CasaDto
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public double AreaTotalM2 { get; set; }
        }

        private async void btnAgregarCasas_Click(object sender, EventArgs e)
        {
            var body = JsonConvert.SerializeObject(new { nombre = "Casa de prueba" });
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var resp = await _http.PostAsync("api/casas", content);
            var msg = resp.IsSuccessStatusCode ? "Creada OK" : $"Error {(int)resp.StatusCode}";
            MessageBox.Show(msg);
        }

        private async void btnListarCasas_Click(object sender, EventArgs e)
        {
            var json = await _http.GetStringAsync("api/casas");
            var casas = JsonConvert.DeserializeObject<List<CasaDto>>(json);

            // muéstralo como quieras; ejemplo simple:
            var sb = new StringBuilder();
            foreach (var c in casas)
                sb.AppendLine($"#{c.Id} - {c.Nombre} - {c.AreaTotalM2:N2} m²");
            MessageBox.Show(sb.Length == 0 ? "Sin casas" : sb.ToString());
        }
    }
}
