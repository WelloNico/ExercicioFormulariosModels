using Microsoft.AspNetCore.Mvc;
using ExFormulariosModels.Models;

namespace ExFormulariosModels.Controllers
{
    public class AlunoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {

            if (!ModelState.IsValid)
            {
                return View(aluno);
            }


            return View("Confirmacao", aluno);

            //return Content("Entrou");
        }
    }
}
