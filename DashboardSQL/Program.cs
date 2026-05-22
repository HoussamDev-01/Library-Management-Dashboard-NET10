using System;
using Npgsql;

namespace BiblioConnect
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string connString = "Host=localhost;Username=postgres;Password=Hagamer34;Database=projet_biblio";

            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("✅ Connexion à PostgreSQL réussie !");
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine("Vérification des retards en cours...\n");

                    // Requête ciblant votre Vue Globale
                    string sql = "SELECT nom_adherent, titre_livre, date_retour_prevue FROM Vue_Emprunts_Actifs WHERE statut = 'En retard'";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("🎉 Aucun emprunt en retard trouvé !");
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine($"⚠️ ALERTE RETARD : {reader.GetString(0)} n'a pas rendu '{reader.GetString(1)}' (Prévu le : {reader.GetDateTime(2).ToShortDateString()})");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erreur de connexion : {ex.Message}");
                }
            }
        }
    }
}