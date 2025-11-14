using LamaMembers.App.Models;

namespace LamaMembers.App.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Miembros.Any())
            return;

        var now = DateTime.UtcNow;
        var seed = new List<Miembro>
        {
            new Miembro
            {
                Nombre = "Juan",
                Apellido = "Perez",
                NumeroMiembro = 101,
                Cargo = "Director",
                CorreoElectronico = "juan.perez@example.com",
                Celular = "+57 3001112233",
                FechaIngreso = now.AddYears(-5),
                FechaNacimiento = new DateTime(1985, 3, 12),
                Direccion = "Cra 45 #12-34",
                Cedula = "1032456789",
                RH = "O+",
                EPS = "Sura",
                Padrino = "Laura Gomez",
                FotoUrl = "https://picsum.photos/seed/juan/300",
                ContactoEmergenciaNombre = "Ana Perez",
                ContactoEmergenciaTelefono = "+57 3002223344",
                ContactoEmergenciaRelacion = "Esposa",
                Ciudad = "Medellin",
                Rango = "Full Color",
                Estatus = "Activo",
                PlacaMatricula = "LAMA-001",
                Moto = "Harley Davidson Sportster",
                AnoModelo = 2018,
                Marca = "Harley Davidson",
                CilindrajeCC = 1200,
                FechaExpedicionLicenciaConduccion = now.AddYears(-3),
                FechaExpedicionSOAT = now.AddMonths(-4),
                CreatedAt = now,
                UpdatedAt = now,
                UpdatedBy = "seed"
            },
            new Miembro
            {
                Nombre = "Laura",
                Apellido = "Gomez",
                NumeroMiembro = 205,
                Cargo = "Lider Comunicaciones",
                CorreoElectronico = "laura.gomez@example.com",
                Celular = "+57 3105556677",
                FechaIngreso = now.AddYears(-3),
                FechaNacimiento = new DateTime(1990, 11, 2),
                Direccion = "Cll 10 #25-40",
                Cedula = "1039876543",
                RH = "A-",
                EPS = "Savia",
                Padrino = "Juan Perez",
                FotoUrl = "https://picsum.photos/seed/laura/300",
                ContactoEmergenciaNombre = "Mario Gomez",
                ContactoEmergenciaTelefono = "+57 3148899000",
                ContactoEmergenciaRelacion = "Hermano",
                Ciudad = "Bogota",
                Rango = "Rockets",
                Estatus = "Activo",
                PlacaMatricula = "LAMA-002",
                Moto = "Yamaha MT-07",
                AnoModelo = 2020,
                Marca = "Yamaha",
                CilindrajeCC = 689,
                FechaExpedicionLicenciaConduccion = now.AddYears(-2),
                FechaExpedicionSOAT = now.AddMonths(-2),
                CreatedAt = now,
                UpdatedAt = now,
                UpdatedBy = "seed"
            },
            new Miembro
            {
                Nombre = "Carlos",
                Apellido = "Ruiz",
                NumeroMiembro = 330,
                Cargo = "Prospecto",
                CorreoElectronico = "carlos.ruiz@example.com",
                Celular = "+57 3124445566",
                FechaIngreso = now.AddMonths(-6),
                FechaNacimiento = new DateTime(1995, 6, 25),
                Direccion = "Av 80 #5-23",
                Cedula = "1041237890",
                RH = "B+",
                EPS = "Sura",
                Padrino = "Juan Perez",
                FotoUrl = "https://picsum.photos/seed/carlos/300",
                ContactoEmergenciaNombre = "Diana Ruiz",
                ContactoEmergenciaTelefono = "+57 3011122334",
                ContactoEmergenciaRelacion = "Madre",
                Ciudad = "Cali",
                Rango = "Prospect",
                Estatus = "Inactivo",
                PlacaMatricula = "LAMA-003",
                Moto = "Honda CB500X",
                AnoModelo = 2019,
                Marca = "Honda",
                CilindrajeCC = 471,
                FechaExpedicionLicenciaConduccion = now.AddYears(-1),
                FechaExpedicionSOAT = now.AddMonths(-1),
                CreatedAt = now,
                UpdatedAt = now,
                UpdatedBy = "seed"
            }
        };

        db.Miembros.AddRange(seed);
        db.SaveChanges();
    }
}
