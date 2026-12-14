<Query Kind="Statements">
  <Connection>
    <ID>735f037d-f8f8-4ebc-91d1-e33d731a3e0c</ID>
    <NamingServiceVersion>3</NamingServiceVersion>
    <Persist>true</Persist>
    <Driver Assembly="(internal)" PublicKeyToken="no-strong-name">LINQPad.Drivers.EFCore.DynamicDriver</Driver>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <Server> .\SQLEXPRESS</Server>
    <Database> NexaWorksDB</Database>
    <DriverData>
      <EncryptSqlTraffic>True</EncryptSqlTraffic>
      <MapSQLiteDecimals>true</MapSQLiteDecimals>
      <MapSQLiteViewColumnsAsNullable>true</MapSQLiteViewColumnsAsNullable>
      <PreserveNumeric1>True</PreserveNumeric1>
      <EFProvider>Microsoft.EntityFrameworkCore.SqlServer</EFProvider>
      <EFVersion>8.0.33</EFVersion>
    </DriverData>
  </Connection>
</Query>

// Paramètres de recherche
string statut = "Résolu";

int? idProduit = 1;
string? numeroVersion = "1.1";

DateTime? dateDebut = new DateTime(2023, 1, 1);
DateTime? dateFin = new DateTime(2024, 1, 1);

List<string> motsCles = new() { "graphique" };

// Construction de la requête
var requete = Tickets
    .Where(t => t.Statut == statut);

// Filtre par produit
if (idProduit.HasValue)
    requete = requete.Where(t => t.VersionsProduits.IdProduit == idProduit.Value);

// Filtre par numéro de version
if (!string.IsNullOrEmpty(numeroVersion))
    requete = requete.Where(t =>
        t.VersionsProduits.NumeroVersion == numeroVersion);

// Filtre par date de résolution
if (dateDebut.HasValue)
    requete = requete.Where(t => t.DateResolution >= dateDebut.Value);

if (dateFin.HasValue)
    requete = requete.Where(t => t.DateResolution < dateFin.Value);

// Filtre par mots-clés
if (motsCles.Any())
    requete = requete.Where(t =>
        motsCles.Any(m => t.Probleme.Contains(m)));

// Affichage des résultats
requete.Dump();