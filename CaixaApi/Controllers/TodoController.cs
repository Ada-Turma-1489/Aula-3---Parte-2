using Microsoft.AspNetCore.Mvc;

namespace CaixaApi.Controllers
{
    // Action é um Método de Um Controller (Classe) que responde a um Endpoint
    public class TodoController : ControllerBase
    {
        //  /Chat -> Razor Page
        //  /ChatHub -> SignalR
        //  / -> Minimal API (GET, POST, PUT, DELETE)


        // TODO
        // Criar uma TODO
        // Endpoint - POST /todo
        public IActionResult Create(string descricao)
        {
            // Quando eu crio um recurso, retornar o status code de Created

            // Depender de Abstrações (Interfaces e Classes Abstratas) e não de implementações

            //Created() -> CreatedResult -> ObjectResult -> ActionResult -> IActionResult
            return Conflict();

            return Created(); // Ok() -> OkResult -> StatusCodeResult -> ActionResult ->  IActionResult
        }


        // Listar Todas as TODOS
        // Endpoint - GET /todo
        public IActionResult Get()
        {
            return Ok();
        }

    }
}
