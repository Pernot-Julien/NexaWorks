<Query Kind="Expression">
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

Tickets
    .Where(t => t.Statut == "En cours"
             && t.VersionsProduits.IdProduit == 1
             && t.IdVersion == 3
             && t.DateCreation >= new DateTime(2023, 1, 1)
             && t.DateCreation < new DateTime(2024, 1, 1)
             && (t.Probleme.Contains("application")
                 || t.Probleme.Contains("erreur")))
				 