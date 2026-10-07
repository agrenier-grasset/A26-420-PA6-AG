namespace Repository
{
    public interface IRepository<T>
    {
        /// <summary>
        /// Retourne toutes les valeurs
        /// </summary>
        /// <param name="connectionString">La connection string</param>
        /// <returns></returns>
        List<T> ObtenirTout(string connectionString);
        T? ObtenirParId(int id);
        int Ajouter(T entity);
        bool MiseAJour(T entity);
        bool Supprimer(int id);
    }
}
