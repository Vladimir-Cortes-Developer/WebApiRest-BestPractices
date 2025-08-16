using CompanyEmployees.Models;
using CompanyEmployees.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEmployees.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        //Atributos del controlador
        //Campo
        private readonly IPlayerGenerator _playerGenerator;

        //Usamos el constructor de la clase para inicializar el campo
        public GamesController([FromKeyedServices("betterPlayer")] IPlayerGenerator playerGenerator) //Sobrecargar el constructor. Definimos un parámetro
        {
            this._playerGenerator = playerGenerator;
        }

        [HttpGet]
        public Player Get()
        {
           //Usando la Interfaz
           var  newPlayer = _playerGenerator.CreateNewPlayer(); // Aquí NO usamos el operador NEW
           return newPlayer;
        }
    }
}
