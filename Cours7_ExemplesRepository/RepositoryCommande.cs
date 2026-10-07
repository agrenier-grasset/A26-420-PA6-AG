using Microsoft.Data.SqlClient;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class RepositoryCommande : IRepository<Commande>
    {
        public int Ajouter(Commande entity)
        {
            throw new NotImplementedException();
        }

        public bool MiseAJour(Commande entity)
        {
            throw new NotImplementedException();
        }

        public Commande? ObtenirParId(int id)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public List<Commande> ObtenirTout(string connectionString)
        {
            List<Commande> listeCommandes = new List<Commande>();
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, Montant, Description, DateCommande FROM Commandes";
                using (SqlCommand command = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            decimal montant = reader.GetDecimal(1);
                            string description = reader.GetString(2);
                            DateTime dateCommande = reader.GetDateTime(3);

                            listeCommandes.Add(new Commande { Id = id, Montant = montant, Description = description });
                        }
                    }
                }
            }

            return listeCommandes;
        }

        public bool Supprimer(int id)
        {
            throw new NotImplementedException();
        }
    }
}
