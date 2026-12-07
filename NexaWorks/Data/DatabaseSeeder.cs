
using Microsoft.EntityFrameworkCore;
using NexaWorks.Models;

namespace NexaWorks.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            Console.WriteLine("========== SEEDER EXECUTE ==========");
            // 1. Insertion des produits
            if (!context.Produits.Any())
            {
                var produits = new List<Produit>
                {
                    new Produit { NomProduit = "Trader en Herbe" },
                    new Produit { NomProduit = "Maître des Investissements" },
                    new Produit { NomProduit = "Planificateur d’Entraînement" },
                    new Produit { NomProduit = "Planificateur d’Anxiété Sociale" }
                };

                context.Produits.AddRange(produits);
                context.SaveChanges();
                Console.WriteLine("ÉTAPE 1 : Produits insérés");
            }

            // 2. Récupération des produits
            var trader = context.Produits
                .First(p => p.NomProduit == "Trader en Herbe");

            var investissements = context.Produits
                .First(p => p.NomProduit == "Maître des Investissements");

            var entrainement = context.Produits
                .First(p => p.NomProduit == "Planificateur d’Entraînement");

            var anxiete = context.Produits
                .First(p => p.NomProduit == "Planificateur d’Anxiété Sociale");

            // 3. Insertion des versions
            if (!context.VersionsProduits.Any())
            {
                var versions = new List<VersionProduit>
                {
                    // Trader en Herbe
                    new VersionProduit { NumeroVersion = "1.0", IdProduit = trader.IdProduit },
                    new VersionProduit { NumeroVersion = "1.1", IdProduit = trader.IdProduit },
                    new VersionProduit { NumeroVersion = "1.2", IdProduit = trader.IdProduit },
                    new VersionProduit { NumeroVersion = "1.3", IdProduit = trader.IdProduit },

                    // Maître des Investissements
                    new VersionProduit { NumeroVersion = "1.0", IdProduit = investissements.IdProduit },
                    new VersionProduit { NumeroVersion = "2.0", IdProduit = investissements.IdProduit },
                    new VersionProduit { NumeroVersion = "2.1", IdProduit = investissements.IdProduit },

                    // Planificateur d’Entraînement
                    new VersionProduit { NumeroVersion = "1.0", IdProduit = entrainement.IdProduit },
                    new VersionProduit { NumeroVersion = "1.1", IdProduit = entrainement.IdProduit },
                    new VersionProduit { NumeroVersion = "2.0", IdProduit = entrainement.IdProduit },

                    // Planificateur d’Anxiété Sociale
                    new VersionProduit { NumeroVersion = "1.0", IdProduit = anxiete.IdProduit },
                    new VersionProduit { NumeroVersion = "1.1", IdProduit = anxiete.IdProduit }
                };

                context.VersionsProduits.AddRange(versions);
                context.SaveChanges();
                Console.WriteLine("ÉTAPE 2 : Versions insérées");
            }

            // 4. Insertion des systèmes d'exploitation
            if (!context.Systemes.Any())
            {
                var systemes = new List<Systeme>
                {
                    new Systeme { NomSysteme = "Linux" },
                    new Systeme { NomSysteme = "MacOS" },
                    new Systeme { NomSysteme = "Windows" },
                    new Systeme { NomSysteme = "Android" },
                    new Systeme { NomSysteme = "iOS" },
                    new Systeme { NomSysteme = "Windows Mobile" }
                };

                context.Systemes.AddRange(systemes);
                context.SaveChanges();
                Console.WriteLine("ÉTAPE 3 : Systèmes insérés");
            }

            // 5. Récupération des versions et des systèmes
            var versionsExistantes = context.VersionsProduits
                .Include(v => v.Systemes)
                .ToList();

            var systemesExistants = context.Systemes.ToDictionary(
                s => s.NomSysteme,
                s => s);

            // Méthode pour associer une version à ses systèmes
            void AssocierVersion(
                int idProduit,
                string numeroVersion,
                params string[] nomsSystemes)
            {
                var version = versionsExistantes.Single(v =>
                    v.IdProduit == idProduit &&
                    v.NumeroVersion == numeroVersion);

                foreach (var nomSysteme in nomsSystemes)
                {
                    var systeme = systemesExistants[nomSysteme];

                    if (!version.Systemes.Any(s =>
                        s.IdSysteme == systeme.IdSysteme))
                    {
                        version.Systemes.Add(systeme);
                    }
                }
            }

            // 6. Associations Trader en Herbe
            AssocierVersion(trader.IdProduit, "1.0", "Linux", "Windows");
            AssocierVersion(trader.IdProduit, "1.1", "Linux", "MacOS", "Windows");
            AssocierVersion(trader.IdProduit, "1.2", "Linux", "MacOS", "Windows", "Android", "iOS", "Windows Mobile");
            AssocierVersion(trader.IdProduit, "1.3", "MacOS", "Windows", "Android", "iOS");

            // Associations Maître des Investissements
            AssocierVersion(investissements.IdProduit, "1.0", "MacOS", "iOS");
            AssocierVersion(investissements.IdProduit, "2.0", "MacOS", "Android", "iOS");
            AssocierVersion(investissements.IdProduit, "2.1", "MacOS", "Windows", "Android", "iOS");

            // Associations Planificateur d’Entraînement
            AssocierVersion(entrainement.IdProduit, "1.0", "Linux", "MacOS");
            AssocierVersion(entrainement.IdProduit, "1.1", "Linux", "MacOS", "Windows", "Android", "iOS", "Windows Mobile");
            AssocierVersion(entrainement.IdProduit, "2.0", "MacOS", "Windows", "Android", "iOS");

            // Associations Planificateur d’Anxiété Sociale
            AssocierVersion(anxiete.IdProduit, "1.0", "MacOS", "Windows", "Android", "iOS");
            AssocierVersion(anxiete.IdProduit, "1.1", "MacOS", "Windows", "Android", "iOS");

            context.SaveChanges();
            Console.WriteLine("ÉTAPE 4 : Compatibilités insérées");

            // 7. Récupération des versions et systèmes pour les tickets
            VersionProduit GetVersion(int idProduit, string numeroVersion)
            {
                return versionsExistantes.Single(v =>
                    v.IdProduit == idProduit &&
                    v.NumeroVersion == numeroVersion);
            }

            Systeme GetSysteme(string nomSysteme)
            {
                return systemesExistants[nomSysteme];
            }

            // 8. Insertion des 25 tickets
            if (!context.Tickets.Any())
            {
                var tickets = new List<Ticket>
                {
                    // Ticket 1
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 1, 9),
                        DateResolution = new DateTime(2023, 1, 20),
                        Statut = "Résolu",
                        Probleme = "Les graphiques restent blancs pour toutes les actions.",
                        Resolution = "Le problème était dû à une absence de connexion Internet. La connexion a été rétablie. Un avertissement « Connexion impossible » doit être ajouté.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.0"),
                        Systeme = GetSysteme("Linux")
                    },

                    // Ticket 2
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 6, 12),
                        Statut = "En cours",
                        Probleme = "L'application se ferme lors de l'ouverture de la liste des favoris contenant environ 250 actions. Une liste plus courte fonctionne normalement.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.0"),
                        Systeme = GetSysteme("Windows")
                    },

                    // Ticket 3
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 6, 26),
                        Statut = "En cours",
                        Probleme = "Le fichier exporté contenant l'historique des achats est vide.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.1"),
                        Systeme = GetSysteme("Linux")
                    },

                    // Ticket 4
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 3, 6),
                        DateResolution = new DateTime(2023, 3, 21),
                        Statut = "Résolu",
                        Probleme = "Lorsqu'une limite de prix est saisie avec une virgule, par exemple 12,5, elle est enregistrée comme 125.",
                        Resolution = "Le problème venait du format décimal : l'application attendait un point au lieu d'une virgule. Il est demandé de prendre en charge les deux formats et d'afficher le montant total avant validation de l'ordre.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.1"),
                        Systeme = GetSysteme("Windows")
                    },

                    // Ticket 5
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 3, 14),
                        DateResolution = new DateTime(2023, 3, 28),
                        Statut = "Résolu",
                        Probleme = "Les alertes de prix ne sont pas reçues.",
                        Resolution = "Les notifications étaient désactivées dans les paramètres du téléphone. Il faut les réactiver et ajouter un avertissement dans l'application lorsque les notifications sont désactivées.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.2"),
                        Systeme = GetSysteme("Android")
                    },

                    // Ticket 6
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 3),
                        Statut = "En cours",
                        Probleme = "L'application se ferme immédiatement au démarrage depuis la mise à jour du système d'exploitation du téléphone.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.2"),
                        Systeme = GetSysteme("Windows Mobile")
                    },

                    // Ticket 7
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 10),
                        Statut = "En cours",
                        Probleme = "L'application déconnecte l'utilisateur après une courte absence. Il doit ressaisir son mot de passe et perd l'ordre en cours de saisie.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.3"),
                        Systeme = GetSysteme("iOS")
                    },

                    // Ticket 8
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 5, 22),
                        DateResolution = new DateTime(2023, 6, 5),
                        Statut = "Résolu",
                        Probleme = "Le solde du compte ne se met pas à jour après un achat. Il faut redémarrer l'application pour voir le nouveau solde.",
                        Resolution = "Le problème a été corrigé dans la version suivante de l'application.",
                        VersionProduit = GetVersion(trader.IdProduit, "1.3"),
                        Systeme = GetSysteme("Android")
                    },

                    // Ticket 9
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 1, 12),
                        DateResolution = new DateTime(2023, 2, 3),
                        Statut = "Résolu",
                        Probleme = "Le rendement du portefeuille est inférieur à celui calculé par la banque. Les dividendes sont enregistrés comme des dépôts.",
                        Resolution = "Le calcul du rendement a été corrigé pour prendre correctement en compte les dividendes. Une aide explicative doit également être ajoutée.",
                        VersionProduit = GetVersion(investissements.IdProduit, "1.0"),
                        Systeme = GetSysteme("MacOS")
                    },

                    // Ticket 10
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 6, 19),
                        Statut = "En cours",
                        Probleme = "Impossible d'importer un relevé bancaire sur iPhone alors que le même fichier est correctement importé sur Mac.",
                        VersionProduit = GetVersion(investissements.IdProduit, "1.0"),
                        Systeme = GetSysteme("iOS")
                    },

                    // Ticket 11
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 6, 29),
                        Statut = "En cours",
                        Probleme = "La valeur du portefeuille en dollars ne correspond pas au calcul effectué à partir du taux de change affiché.",
                        VersionProduit = GetVersion(investissements.IdProduit, "2.0"),
                        Systeme = GetSysteme("Android")
                    },

                    // Ticket 12
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 3, 27),
                        DateResolution = new DateTime(2023, 4, 12),
                        Statut = "Résolu",
                        Probleme = "Le widget de l'écran d'accueil affiche « -- » au lieu des informations du portefeuille.",
                        Resolution = "Le widget ne s'était pas actualisé après la mise à jour de l'application. Il fallait le supprimer puis le rajouter. Une actualisation automatique doit être ajoutée.",
                        VersionProduit = GetVersion(investissements.IdProduit, "2.0"),
                        Systeme = GetSysteme("iOS")
                    },

                    // Ticket 13
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 4, 5),
                        DateResolution = new DateTime(2023, 4, 19),
                        Statut = "Résolu",
                        Probleme = "La dernière colonne du rapport annuel est coupée à l'impression.",
                        Resolution = "Le problème était lié au format d'impression Letter au lieu de A4. Le format A4 doit être défini par défaut.",
                        VersionProduit = GetVersion(investissements.IdProduit, "2.1"),
                        Systeme = GetSysteme("Windows")
                    },

                    // Ticket 14
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 17),
                        Statut = "En cours",
                        Probleme = "Des opérations apparaissent en double dans le journal lorsque l'application est utilisée à la fois sur Mac et sur iPhone.",
                        VersionProduit = GetVersion(investissements.IdProduit, "2.1"),
                        Systeme = GetSysteme("MacOS")
                    },

                    // Ticket 15
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 1, 16),
                        DateResolution = new DateTime(2023, 2, 2),
                        Statut = "Résolu",
                        Probleme = "L'application ne démarre pas après son installation. Des composants nécessaires semblent manquants.",
                        Resolution = "Les composants requis étaient absents. La documentation d'installation doit être améliorée.",
                        VersionProduit = GetVersion(entrainement.IdProduit, "1.0"),
                        Systeme = GetSysteme("Linux")
                    },

                    // Ticket 16
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 14),
                        Statut = "En cours",
                        Probleme = "L'application est lente lors de l'ouverture du calendrier mensuel lorsque plus d'une année de séances est enregistrée.",
                        VersionProduit = GetVersion(entrainement.IdProduit, "1.0"),
                        Systeme = GetSysteme("MacOS")
                    },

                    // Ticket 17
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 4, 21),
                        DateResolution = new DateTime(2023, 5, 9),
                        Statut = "Résolu",
                        Probleme = "Les fréquences cardiaques ne sont pas affichées dans l'application.",
                        Resolution = "L'application ne disposait pas de l'autorisation d'accéder aux données de santé. Une aide explicative doit être ajoutée.",
                        VersionProduit = GetVersion(entrainement.IdProduit, "1.1"),
                        Systeme = GetSysteme("iOS")
                    },

                    // Ticket 18
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 5),
                        Statut = "En cours",
                        Probleme = "Le bouton « Terminer la séance » ne fait rien. Les longues séances ne peuvent pas être enregistrées.",
                        VersionProduit = GetVersion(entrainement.IdProduit, "1.1"),
                        Systeme = GetSysteme("Windows Mobile")
                    },

                    // Ticket 19
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 5, 29),
                        DateResolution = new DateTime(2023, 6, 14),
                        Statut = "Résolu",
                        Probleme = "Le chronomètre d'exercice s'arrête lorsque l'écran du téléphone se met en veille.",
                        Resolution = "Le mode d'économie d'énergie interrompait l'application. Il faut permettre à l'utilisateur d'exclure l'application de cette restriction et l'avertir du problème.",
                        VersionProduit = GetVersion(entrainement.IdProduit, "2.0"),
                        Systeme = GetSysteme("Android")
                    },

                    // Ticket 20
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 2, 6),
                        DateResolution = new DateTime(2023, 2, 20),
                        Statut = "Résolu",
                        Probleme = "Les rappels des défis du soir ne sont pas reçus.",
                        Resolution = "Le mode Ne pas déranger du Mac empêchait les notifications. Il faut permettre à l'application de fonctionner dans ce mode ou ajouter une aide explicative.",
                        VersionProduit = GetVersion(anxiete.IdProduit, "1.0"),
                        Systeme = GetSysteme("MacOS")
                    },

                    // Ticket 21
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 2, 27),
                        DateResolution = new DateTime(2023, 3, 15),
                        Statut = "Résolu",
                        Probleme = "Les caractères accentués du journal d'humeur exporté vers Excel sont corrompus : « é » devient « Ã© ».",
                        Resolution = "Le problème venait d'un mauvais encodage du fichier. L'export doit utiliser UTF-8.",
                        VersionProduit = GetVersion(anxiete.IdProduit, "1.0"),
                        Systeme = GetSysteme("Windows")
                    },

                    // Ticket 22
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 7),
                        Statut = "En cours",
                        Probleme = "L'application se ferme lorsqu'un utilisateur tente d'ajouter une personne de confiance depuis ses contacts.",
                        VersionProduit = GetVersion(anxiete.IdProduit, "1.0"),
                        Systeme = GetSysteme("Android")
                    },

                    // Ticket 23
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 7, 24),
                        Statut = "En cours",
                        Probleme = "Le journal s'ouvre sans demander Face ID lorsque l'utilisateur revient rapidement dans l'application. Cela pose un problème de confidentialité.",
                        VersionProduit = GetVersion(anxiete.IdProduit, "1.0"),
                        Systeme = GetSysteme("iOS")
                    },

                    // Ticket 24
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 5, 2),
                        DateResolution = new DateTime(2023, 5, 17),
                        Statut = "Résolu",
                        Probleme = "Le curseur de l'échelle d'anxiété s'arrête à 9 au lieu de permettre d'atteindre 10.",
                        Resolution = "Une erreur de programmation limitait la valeur maximale à 9. Le problème a été corrigé dans la mise à jour suivante.",
                        VersionProduit = GetVersion(anxiete.IdProduit, "1.1"),
                        Systeme = GetSysteme("Android")
                    },

                    // Ticket 25
                    new Ticket
                    {
                        DateCreation = new DateTime(2023, 5, 15),
                        DateResolution = new DateTime(2023, 5, 26),
                        Statut = "Résolu",
                        Probleme = "Le bouton « Envoyer le rapport » ne fait rien lors de l'envoi du rapport hebdomadaire par e-mail.",
                        Resolution = "Aucun compte e-mail n'était configuré sur l'appareil. Un message explicatif doit être ajouté à l'utilisateur.",
                        VersionProduit = GetVersion(anxiete.IdProduit, "1.1"),
                        Systeme = GetSysteme("iOS")
                    }
                };

                context.Tickets.AddRange(tickets);
                context.SaveChanges();
                Console.WriteLine("ÉTAPE 5 : Tickets insérés");
            }
        }
    }
}
