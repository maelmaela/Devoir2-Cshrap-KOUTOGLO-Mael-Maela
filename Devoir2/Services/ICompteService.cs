using Devoir2.Models;
using Devoir2.ViewModels;

namespace Devoir2.Services
{
    public interface ICompteService
    {
        CompteDetailsViewModel GetDetailsParNumero(string? numero, TypeTransaction? typeFiltre, int page, int pageSize);
    }
}
