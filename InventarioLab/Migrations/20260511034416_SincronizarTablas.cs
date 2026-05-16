using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioLab.Migrations
{
    public partial class SincronizarTablas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. NO creamos tablas (porque ya existen), pero...
            // 2. AGREGAMOS las columnas que le faltan a la tabla Equipos:

            migrationBuilder.AddColumn<string>(
                name: "EtiquetaInterna",
                table: "Equipos",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Proveedor",
                table: "Equipos",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GarantiaHasta",
                table: "Equipos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notas",
                table: "Equipos",
                type: "nvarchar(MAX)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Si queremos deshacer, quitamos las columnas
            migrationBuilder.DropColumn(name: "EtiquetaInterna", table: "Equipos");
            migrationBuilder.DropColumn(name: "Proveedor", table: "Equipos");
            migrationBuilder.DropColumn(name: "GarantiaHasta", table: "Equipos");
            migrationBuilder.DropColumn(name: "Notas", table: "Equipos");
        }
    }
}