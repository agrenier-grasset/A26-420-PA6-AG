using Microsoft.Data.SqlClient;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    internal class RepositoryCommandeV2 : RepositoryBase<Commande>
    {
        protected override string SelectAllQuery =>
            "SELECT Id, Montant, Description, DateCommande FROM Commandes";

        protected override Commande Mapper(SqlDataReader reader)
        {
            return new Commande
            {
                Id = reader.GetInt32(0),
                Montant = reader.GetDecimal(1),
                Description = reader.GetString(2),
                DateCommande = reader.GetDateTime(3)
            };
        }

        public override Commande? ObtenirParId(int id)
        {
            throw new NotImplementedException();
        }

        public override int Ajouter(Commande entity)
        {
            throw new NotImplementedException();
        }

        public override bool MiseAJour(Commande entity)
        {
            throw new NotImplementedException();
        }

        public override bool Supprimer(int id)
        {
            throw new NotImplementedException();
        }
    }
}
