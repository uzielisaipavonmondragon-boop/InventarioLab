# InventarioLab — Sistema de Inventario para Laboratorios

Sistema web hecho en **ASP.NET Blazor Server (.NET 8, C#)** con **Bootstrap 5**, **Entity Framework Core** y **SQL Server local** (LocalDB por defecto).

## ✅ Características

- **CRUD completo** para: Laboratorios, Equipos, Periféricos, Software, Préstamos y Mantenimientos
- **Búsqueda** en cada listado
- **Paginación** del lado del servidor
- **Reportes en PDF** (QuestPDF):
  - Inventario por laboratorio
  - Préstamos activos
  - Histórico de mantenimientos
- **Conexión a base de datos** SQL Server con Entity Framework Core
- **Formularios** con validación (DataAnnotations + EditForm)
- **Diseño responsive** con Bootstrap 5 + Bootstrap Icons

## 📁 Estructura

```
InventarioLab/
 ├─ InventarioLab.sln                ← Abrir esto en Visual Studio
 ├─ InventarioLab/                   ← Proyecto Blazor
 │   ├─ Data/        (AppDbContext, DbSeeder)
 │   ├─ Models/      (Entidades)
 │   ├─ Services/    (ReportService - PDF)
 │   ├─ Pages/       (Razor pages: Index, CRUD por módulo, Reportes)
 │   ├─ Shared/      (MainLayout, NavMenu, Pager)
 │   ├─ wwwroot/     (CSS)
 │   ├─ Program.cs
 │   └─ appsettings.json
 └─ BaseDeDatos/
     └─ InventarioLab.sql            ← Script opcional para crear la BD a mano
```

## 🚀 Cómo correr (Visual Studio 2022)

1. **Requisitos**:
   - Visual Studio 2022 (Comunidad o superior) con la carga **"Desarrollo ASP.NET y web"**
   - **.NET 8 SDK** (incluido en VS 2022 17.8+)
   - **SQL Server LocalDB** (instalado por defecto con Visual Studio)

2. **Abrir el proyecto**:
   - Doble clic en `InventarioLab.sln`
   - VS restaurará paquetes NuGet automáticamente (EF Core + QuestPDF)

3. **Ejecutar**:
   - Pulsa **F5** (o el botón ▶ "InventarioLab")
   - La app abrirá `https://localhost:7080`
   - **La base de datos `InventarioLab` se crea SOLA** la primera vez con datos de ejemplo

4. **¡Listo!** Navega por el menú lateral.

## 🔧 Cambiar el servidor SQL Server

Edita `InventarioLab/appsettings.json`:

```json
"ConnectionStrings": {
  "Default": "Server=(localdb)\\MSSQLLocalDB;Database=InventarioLab;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

Otras opciones según tu instalación:
- `Server=localhost;...` → instancia por defecto
- `Server=.\\SQLEXPRESS;...` → SQL Server Express
- `Server=TU-PC\\SQLEXPRESS;User Id=sa;Password=tu_pass;...` → autenticación SQL

## 🗄️ Crear la BD manualmente (opcional)

Si prefieres crear la BD con script:
1. Abre **SQL Server Management Studio** (o Azure Data Studio)
2. Conéctate a tu instancia
3. Abre y ejecuta `BaseDeDatos/InventarioLab.sql`

## 📦 Paquetes NuGet usados

- `Microsoft.EntityFrameworkCore.SqlServer` 8.0.0
- `Microsoft.EntityFrameworkCore.Tools` 8.0.0
- `QuestPDF` 2024.3.0 (PDFs)
- Bootstrap 5 + Bootstrap Icons (CDN)

## 👤 Autor
Josué Jarquín
