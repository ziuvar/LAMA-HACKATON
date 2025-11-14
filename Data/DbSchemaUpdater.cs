using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LamaMembers.App.Data;

public static class DbSchemaUpdater
{
    private static readonly (string Column, string Definition)[] Columns =
    {
        ("NumeroMiembro", "INTEGER"),
        ("Cargo", "TEXT"),
        ("Celular", "TEXT"),
        ("FechaIngreso", "TEXT"),
        ("FechaNacimiento", "TEXT"),
        ("Direccion", "TEXT"),
        ("Cedula", "TEXT"),
        ("RH", "TEXT"),
        ("EPS", "TEXT"),
        ("Padrino", "TEXT"),
        ("FotoUrl", "TEXT"),
        ("ContactoEmergenciaNombre", "TEXT"),
        ("ContactoEmergenciaTelefono", "TEXT"),
        ("ContactoEmergenciaRelacion", "TEXT"),
        ("Moto", "TEXT"),
        ("AnoModelo", "INTEGER"),
        ("Marca", "TEXT"),
        ("CilindrajeCC", "INTEGER"),
        ("FechaExpedicionLicenciaConduccion", "TEXT"),
        ("FechaExpedicionSOAT", "TEXT")
    };

    public static void EnsureColumns(AppDbContext db)
    {
        var connection = db.Database.GetDbConnection();
        if (connection is not SqliteConnection sqlite)
            return;

        if (connection.State != System.Data.ConnectionState.Open)
        {
            connection.Open();
        }

        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var cmd = sqlite.CreateCommand())
        {
            cmd.CommandText = "PRAGMA table_info('Miembros')";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                existing.Add(reader.GetString(1));
            }
        }

        foreach (var (column, definition) in Columns)
        {
            if (existing.Contains(column))
                continue;

            using var alter = sqlite.CreateCommand();
            alter.CommandText = $"ALTER TABLE Miembros ADD COLUMN {column} {definition}";
            alter.ExecuteNonQuery();
        }
    }
}
