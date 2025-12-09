using Devoir2.Models;

namespace Devoir2.ViewModels
{
    public class CompteDetailsViewModel
    {
        public string? NumeroRecherche { get; set; }
        public Compte? Compte { get; set; }
        public PagedResult<Transaction>? Transactions { get; set; }
        public CompteStats? Stats { get; set; }
        public string? MessageErreur { get; set; }
        public TypeTransaction? TypeFiltre { get; set; }
    }
}
