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
string statut = "En cours";

int? idProduit = 1;
string? numeroVersion = "1.1";

DateTime? dateDebut = new DateTime(2023, 1, 1);
DateTime? dateFin = null;

List<string> motsCles = new();

// Construction de la requête
var requete = Tickets
    .Where(t => t.Statut == statut);

if (idProduit.HasValue)
    requete = requete.Where(t => t.VersionsProduits.IdProduit == idProduit.Value);

if (!string.IsNullOrEmpty(numeroVersion))
    requete = requete.Where(t =>
        t.VersionsProduits.NumeroVersion == numeroVersion);

if (dateDebut.HasValue)
    requete = requete.Where(t => t.DateCreation >= dateDebut.Value);

if (dateFin.HasValue)
    requete = requete.Where(t => t.DateCreation < dateFin.Value);

if (motsCles.Any())
    requete = requete.Where(t =>
        motsCles.Any(m => t.Probleme.Contains(m)));

// Affichage des résultats
requete.Dump();