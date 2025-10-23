using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using projeto_css_MatheusSouza.Models;

using MySql.Data.MySqlClient;
using System.Configuration;
using Mysqlx.Prepare;

namespace projeto_css_MatheusSouza.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult RegistroCarro()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegistroCarro(string modelo, string marca, int ano, double preco)
        {
            if(string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = $"O campo não pode estar vazio";
                return View();
            }

            string connectionString = "Server=localhost;Database=empresaconcessionária;User=root;Password=123456;";
            string query = "INSERT INTO concessionária (modelo, marca, ano, preco) VALUES (@modelo, @marca, @ano, @preco)";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                   ? "Carro registrado!"
                   : "Falha ao registrar carro.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro ao conectar ao banco de dados: {ex.Message}";
            }
            return View();
        }

        public IActionResult Atualizar()
        {
            return View();
        }




        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
