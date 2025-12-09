using System;

namespace Devoir2.ViewModels
{
    public class CompteStats
    {
        public decimal TotalDepots { get; set; }
        public decimal TotalRetraits { get; set; }
        public int NombreTransactions { get; set; }
        public DateTime? DerniereTransaction { get; set; }
    }
}
