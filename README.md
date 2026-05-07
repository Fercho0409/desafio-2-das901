# Colegio San José — Sistema de Gestión Académica
**Desafío 2 — DAS901 | ASP.NET Core MVC + Entity Framework Core + SQL Server**

---

## Requisitos
- .NET 8 SDK
- SQL Server (LocalDB incluido con Visual Studio, o SQL Server Express)
- Visual Studio 2022 o VS Code con extensión C#

---

## Configuración de la base de datos

Abre `appsettings.json` y ajusta el connection string si usas SQL Server Express:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=ColegioSanJoseDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

Si usas LocalDB (Visual Studio), déjalo como está.

---

## Pasos para ejecutar

```bash
# 1. Entrar a la carpeta del proyecto
cd ColegioSanJose

# 2. Restaurar paquetes NuGet
dotnet restore

# 3. Crear la base de datos con las migraciones
dotnet ef migrations add InitialCreate
dotnet ef database update

# 4. Ejecutar el proyecto
dotnet run
```

Luego abre tu navegador en: **https://localhost:5001** o **http://localhost:5000**

---

## Funcionalidades implementadas

| Módulo        | CRUD | Extras |
|---------------|------|--------|
| Alumnos       | ✅   | Detalle con materias inscritas |
| Materias      | ✅   | Detalle con alumnos inscritos |
| Expedientes   | ✅   | Búsqueda por nombre + filtro por materia |
| Estadísticas  | —    | Promedios + gráfica de barras + gráfica de dona |

---

## Estructura del proyecto

```
ColegioSanJose/
├── Controllers/
│   ├── HomeController.cs
│   ├── AlumnosController.cs
│   ├── MateriasController.cs
│   ├── ExpedientesController.cs
│   └── EstadisticasController.cs
├── Models/
│   ├── Alumno.cs
│   ├── Materia.cs
│   ├── Expediente.cs
│   └── PromedioAlumnoViewModel.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Views/
│   ├── Alumnos/     (Index, Create, Edit, Details, Delete)
│   ├── Materias/    (Index, Create, Edit, Details, Delete)
│   ├── Expedientes/ (Index, Create, Edit, Details, Delete)
│   ├── Estadisticas/(Promedios)
│   └── Shared/      (_Layout.cshtml)
└── wwwroot/css/site.css
```

---

## Tecnologías usadas
- ASP.NET Core 8 MVC
- Entity Framework Core 8 (migraciones)
- SQL Server / LocalDB
- Bootstrap 5.3
- Chart.js 4.4 (gráficas estadísticas)
- Font Awesome 6.5
