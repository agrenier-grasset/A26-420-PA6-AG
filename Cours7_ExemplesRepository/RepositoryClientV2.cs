using Microsoft.Data.SqlClient;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class RepositoryClientV2 : RepositoryBase<Client>
    {
        protected override string SelectAllQuery =>
            "SELECT Id, Nom, Email FROM Clients";

        protected override Client Mapper(SqlDataReader reader)
        {
            return new Client
            {
                Id = reader.GetInt32(0),
                Nom = reader.GetString(1),
                Email = reader.GetString(2)
            };
        }

        public override Client? ObtenirParId(int id)
        {
            throw new NotImplementedException();
        }

        public override int Ajouter(Client entity)
        {
            throw new NotImplementedException();
        }

        public override bool MiseAJour(Client entity)
        {
            throw new NotImplementedException();
        }

        public override bool Supprimer(int id)
        {
            throw new NotImplementedException();
        }
    }
}
