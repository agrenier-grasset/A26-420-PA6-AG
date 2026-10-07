using Microsoft.Data.SqlClient;

namespace Repository
{
    public abstract class RepositoryBase<T> : IRepository<T>
    {
        protected abstract string SelectAllQuery { get; }

        protected abstract T Mapper(SqlDataReader reader);

        public List<T> ObtenirTout(string connectionString)
        {
            List<T> resultat = new();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(SelectAllQuery, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultat.Add(Mapper(reader));
                        }
                    }
                }
            }

            return resultat;
        }

        public abstract T? ObtenirParId(int id);
        public abstract int Ajouter(T entity);
        public abstract bool MiseAJour(T entity);
        public abstract bool Supprimer(int id);
    }
}
