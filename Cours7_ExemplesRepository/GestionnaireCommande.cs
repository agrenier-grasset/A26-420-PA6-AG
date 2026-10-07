using Microsoft.Data.SqlClient;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class GestionnaireCommande
    {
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

                            listeCommandes.Add(new Commande { Id = id, Montant = montant, Description = description});
                        }
                    }
                }
            }

            return listeCommandes;
        }
    }
}
