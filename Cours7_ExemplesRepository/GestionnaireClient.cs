using Microsoft.Data.SqlClient;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class GestionnaireClient
    {
        public List<Client> ObtenirTous(string connectionString)
        {
            List<Client> listeClient = new List<Client>();
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, Nom, Email FROM Clients";
                using (SqlCommand command = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string nom = reader.GetString(1);
                            string email = reader.GetString(2);

                            listeClient.Add(new Client { Id = id, Nom = nom, Email = email });
                        }
                    }
                }
            }

            return listeClient;
        }
    }
}
