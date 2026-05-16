using InventarioLab.Models;

namespace InventarioLab.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Laboratorios.Any()) return;

        var lab1 = new Laboratorio { Nombre = "Lab. de Cómputo 1", Area = "Sistemas", Ubicacion = "Edificio A - 101", Responsable = "Josué Jarquín", Capacidad = 30 };
        var lab2 = new Laboratorio { Nombre = "Lab. de Redes", Area = "Telemática", Ubicacion = "Edificio B - 204", Responsable = "Ana Rivera", Capacidad = 25 };
        db.Laboratorios.AddRange(lab1, lab2);
        db.SaveChanges();

        db.Equipos.AddRange(
            new Equipo { Tipo = "PC", Marca = "Dell", Modelo = "Optiplex 7090", NumeroSerie = "DLL-0001", Cpu = "i5-11400", Ram = "16GB", Almacenamiento = "512GB SSD", SistemaOperativo = "Windows 11", LaboratorioId = lab1.Id },
            new Equipo { Tipo = "PC", Marca = "HP", Modelo = "EliteDesk 800", NumeroSerie = "HP-0002", Cpu = "i7-10700", Ram = "16GB", Almacenamiento = "1TB SSD", SistemaOperativo = "Windows 11", LaboratorioId = lab1.Id },
            new Equipo { Tipo = "Laptop", Marca = "Lenovo", Modelo = "ThinkPad T14", NumeroSerie = "LNV-0003", Cpu = "Ryzen 5", Ram = "8GB", Almacenamiento = "256GB SSD", SistemaOperativo = "Ubuntu 22.04", LaboratorioId = lab2.Id }
        );
        db.Softwares.AddRange(
            new Software { Nombre = "Visual Studio 2022", Version = "17.8", Licencia = "educativa", CantidadLicencias = 30 },
            new Software { Nombre = "SQL Server Express", Version = "2022", Licencia = "libre" },
            new Software { Nombre = "Office", Version = "365", Licencia = "comercial", CantidadLicencias = 50 }
        );
        db.SaveChanges();
    }
}
