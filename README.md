# Gestion de Personal

Aplicacion web Blazor Server interactiva para gestion de personal con MudBlazor y PostgreSQL.

## Arranque rapido

Desde esta carpeta:

```powershell
.\start-dev.ps1
```

En Windows tambien podes usar:

```bat
start-dev.bat
```

Ese comando ejecuta la app .NET localmente, parecido a `python manage.py runserver`.

Abrir en el navegador:

```text
http://localhost:5043
```

## Estructura del proyecto

```text
source/
  GestionPersonal.sln
  Portal.GestionWeb/
    App.razor
    Routes.razor
    Program.cs
    appsettings.json
    wwwroot/
  Portal.Negocio/
    Data/
    Models/
    Services/
  Portal.Compartidos/
    PortalModule.cs
  Portal.Utilidades/
    Formatting/
  Modulos/
    GestionPersonal/
      Pages/
      Layouts/
      DataList/
      Dialogs/
```

- `Portal.GestionWeb`: aplicacion Blazor principal.
- `Portal.Negocio`: base de datos, entidades y servicios de negocio.
- `Portal.Compartidos`: contratos y tipos compartidos entre portales/modulos.
- `Portal.Utilidades`: helpers reutilizables.
- `Modulos/GestionPersonal`: pantallas, layouts, dialogs y componentes del modulo.

## Base de datos local

La base de datos corre en el PostgreSQL local instalado en Windows.

- PostgreSQL: `127.0.0.1:5432`
- Base: `gestion_personal`
- Usuario: `postgres`
- Password: `max135`

La aplicacion .NET corre con `dotnet run`.

## Arranque manual

Si queres ejecutar paso por paso:

```powershell
dotnet restore
dotnet run --project source\Portal.GestionWeb\Portal.GestionWeb.csproj --urls http://localhost:5043
```

## Configuracion

La cadena de conexion esta en `appsettings.json`:

```json
"Postgres": "Host=127.0.0.1;Port=5432;Database=gestion_personal;Username=postgres;Password=max135"
```

La aplicacion crea las tablas y datos iniciales al arrancar usando `EnsureCreated`.

## Requisitos

- .NET SDK 8
- PostgreSQL local

## Modulos

- Dashboard operativo
- CRUD de empleados
- Departamentos y cargos
- Ausencias con aprobacion
- Nomina mensual
- Configuracion de conexion
