using Devoir2.Models;


namespace Devoir2.Data
{
    public static class DbInitializer
    {
        public static void Seed(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.EnsureCreated();
            if (context.Comptes.Any())
                return;

            var random = new Random();
            var comptes = new List<Compte>();

            for (int i = 1; i <= 5; i++)
            {
                var dateCreation = DateTime.UtcNow.AddDays(-random.Next(30, 365));
                DateTime? dateDeblocage = null;
                if (i == 3)
                {
                    dateDeblocage = dateCreation.AddDays(30);
                }

                var compte = new Compte
                {
                    Numero = $"C0000{i}",
                    Titulaire = $"Client {i}",
                    Type = (i % 2 == 0) ? TypeCompte.Courant : TypeCompte.Epargne,
                    SoldeActuel = 0m,
                    DateCreation = dateCreation,
                    Statut = i == 3 ? StatutCompte.Bloque : StatutCompte.Actif,
                    DateDeblocage = dateDeblocage
                };

                comptes.Add(compte);
            }

            context.Comptes.AddRange(comptes);
            context.SaveChanges();

            var transactions = new List<Transaction>();
            int index = 1;

            foreach (var compte in comptes)
            {
                decimal solde = 0m;

                for (int j = 1; j <= 15; j++)
                {
                    var montant = random.Next(1, 21) * 10000m;
                    bool depot = random.Next(0, 2) == 0;
                    if (!depot && solde <= 0) depot = true;

                    var type = depot ? TypeTransaction.Depot : TypeTransaction.Retrait;

                    if (type == TypeTransaction.Depot)
                        solde += montant;
                    else
                        solde -= montant;

                    var dateTransaction = compte.DateCreation.AddDays(random.Next(0, 30));

                    transactions.Add(new Transaction
                    {
                        Code = $"T{index:0000}",
                        Date = dateTransaction,
                        Type = type,
                        Montant = montant,
                        SoldeApres = solde,
                        Description = depot ? "Dépôt automatique" : "Retrait automatique",
                        CompteId = compte.Id
                    });

                    index++;
                }

                compte.SoldeActuel = solde;
            }

            context.Transactions.AddRange(transactions);
            context.SaveChanges();
        }
    }
}
