using Devoir2.Models;
using Devoir2.Services;
using Devoir2.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Devoir2.Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteService _compteService;

        public CompteController(ICompteService compteService)
        {
            _compteService = compteService;
        }
        public IActionResult Index(string? numero, TypeTransaction? typeFiltre, int page = 1, int pageSize = 5)
        {
            CompteDetailsViewModel vm = _compteService.GetDetailsParNumero(numero, typeFiltre, page, pageSize);
            return View(vm);
        }
    }
}
