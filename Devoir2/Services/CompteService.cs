using Devoir2.Data;
using Devoir2.Models;
using Devoir2.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Devoir2.Services
{
    public class CompteService : ICompteService
    {
        private readonly AppDbContext _context;

        public CompteService(AppDbContext context)
        {
            _context = context;
        }

        public CompteDetailsViewModel GetDetailsParNumero(string? numero, TypeTransaction? typeFiltre, int page, int pageSize)
        {
            var vm = new CompteDetailsViewModel
            {
                NumeroRecherche = numero,
                TypeFiltre = typeFiltre
            };

            if (string.IsNullOrWhiteSpace(numero))
                return vm;

            var compte = _context.Comptes
                .Include(c => c.Transactions)
                .FirstOrDefault(c => c.Numero == numero);

            if (compte == null)
            {
                vm.MessageErreur = "Compte introuvable.";
                return vm;
            }

            vm.Compte = compte;
            var query = compte.Transactions.AsQueryable();
            if (typeFiltre.HasValue)
            {
                query = query.Where(t => t.Type == typeFiltre.Value);
            }
            query = query.OrderByDescending(t => t.Date);

            var totalItems = query.Count();
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            vm.Transactions = new PagedResult<Transaction>
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };
            vm.Stats = new CompteStats
            {
                TotalDepots = compte.Transactions
                    .Where(t => t.Type == TypeTransaction.Depot)
                    .Sum(t => t.Montant),
                TotalRetraits = compte.Transactions
                    .Where(t => t.Type == TypeTransaction.Retrait)
                    .Sum(t => t.Montant),
                NombreTransactions = compte.Transactions.Count,
                DerniereTransaction = compte.Transactions
                    .OrderByDescending(t => t.Date)
                    .FirstOrDefault()?.Date
            };

            return vm;
        }
    }
}
