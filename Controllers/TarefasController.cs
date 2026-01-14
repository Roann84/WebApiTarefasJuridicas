using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApiTarefasJuridicas.Data;
using WebApiTarefasJuridicas.Services;

namespace WebApiTarefasJuridicas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        //private static readonly string[] Summaries = new[]
        //{
        //    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        //};

        //private readonly ILogger<TarefasController> _logger;

        //public TarefasController(ILogger<TarefasController> logger)
        //{
        //    _logger = logger;
        //}
        private readonly ITarefasService _tarefasService;

        public TarefasController(ITarefasService tarefasService)
        {
            _tarefasService = tarefasService;
        }

        [HttpGet("tarefas")]
        public async Task<List<Tarefas>> GetAll()
        {
            var result = _tarefasService.GetAllAsync();

            return await result;
        }

        [HttpGet("tarefas/{id}")]
        public async Task<Tarefas> GetById(int id)
        {
            var result = _tarefasService.GetByIdAsync(id);

            return await result;
        }

        [HttpPost("tarefas/{id}")]
        public async Task<Tarefas> CreateTarefas(Tarefas tarefas)
        {
            var result = _tarefasService.CreateAsync(tarefas);

            return await result;
        }

        [HttpPut("tarefas/{id}")]
        public Task<HttpStatusCode> CreateTarefa(int id, Tarefas tarefas)
        {
            var result = _tarefasService.UpdateAsync(id, tarefas);

            if (result.IsCompleted)
                return HttpStatusCode.OK;
                    


            
        }
    }
}
