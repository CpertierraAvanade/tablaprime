# Tutorial: implementar ECS PrimeNG Table en Angular

Guía completa (nivel junior) para integrar la tabla reutilizable **ECS PrimeNG Table** en una aplicación Angular 21.

---

## 1. ¿Qué es y cómo funciona?

**ECS PrimeNG Table** es una tabla que **extiende PrimeNG** con filtros avanzados, ordenación, paginación, exportación a Excel, vistas guardadas y más.

La idea clave es que **no descarga todos los datos al navegador**. En su lugar:

1. El usuario filtra/ordena/cambia de página en el frontend.
2. La tabla envía al backend los filtros, el orden y la paginación.
3. El backend (librería .NET `ECS.PrimeNGTable`) hace la consulta **directamente contra la base de datos**.
4. Solo viajan por la red los datos de la página actual.

Esto la hace muy eficiente con datasets grandes.

```mermaid
flowchart LR
    A[Tu Componente] -->|createTableOptions| B[ecs-primeng-table]
    B -->|GET configuración| C[Backend GetTableConfiguration]
    B -->|POST filtros/orden/página| D[Backend GetTableData]
    D -->|consulta dinámica| E[(Base de datos)]
    B -->|usa| F[TableHttpService]
    B -->|usa| G[TableNotificationService]
    A -.registra en app.config.-> F
    A -.registra en app.config.-> G
```

---

## 2. Requisitos previos

- Proyecto **Angular 21**.
- Backend con, al menos, dos endpoints:
  - `GET  <algo>/GetTableConfiguration` → devuelve la configuración de columnas.
  - `POST <algo>/GetTableData` → devuelve los datos paginados/filtrados.
- (Opcional) endpoint `POST <algo>/GenerateExcel` para exportar a Excel.

> El backend debe devolver un campo `RowID` (GUID único) por fila. Es obligatorio para la selección y los checkboxes.

---

## 3. Instalación

```sh
npm install @eternalcodestudio/primeng-table
npm install primeng@^21.0.0 primeicons@^7.0.0
```

Estas son *peer dependencies*: no se instalan solas, debes añadirlas manualmente.

---

## 4. Registrar el *locale* de fechas (obligatorio)

La tabla usa `DatePipe` de Angular para pintar las celdas de fecha. Si no registras el locale, las fechas pueden fallar.

En `app.config.ts` o `main.ts`:

```ts
import { DatePipe, registerLocaleData } from '@angular/common';
import es from '@angular/common/locales/es';

registerLocaleData(es); // usa 'es' o el locale de tu aplicación
```

Y añade `DatePipe` a los `providers`.

---

## 5. Crear los 2 servicios que la tabla exige

La librería define **dos clases abstractas** que tú debes implementar porque ella no sabe cómo haces las peticiones HTTP ni los toasts.

### 5.1 Servicio HTTP

**Archivo:** `src/app/core/services/table-http.service.ts`

```ts
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ECSPrimengTableHttpService } from '@eternalcodestudio/primeng-table';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class TableHttpService extends ECSPrimengTableHttpService {
  constructor(private http: HttpClient) {
    super();
  }

  handleHttpGetRequest<T>(
    servicePoint: string,
    responseType: 'json' | 'blob' = 'json'
  ): Observable<HttpResponse<T>> {
    return this.http.get<T>(`${environment.apiUrl}${servicePoint}`, {
      observe: 'response',
      responseType: responseType as any,
    });
  }

  handleHttpPostRequest<T>(
    servicePoint: string,
    data: any,
    httpOptions: HttpHeaders | null = null,
    responseType: 'json' | 'blob' = 'json'
  ): Observable<HttpResponse<T>> {
    return this.http.post<T>(`${environment.apiUrl}${servicePoint}`, data, {
      observe: 'response',
      responseType: responseType as any,
      ...(httpOptions ? { headers: httpOptions } : {}),
    });
  }
}
```

> **Clave:** los métodos devuelven `Observable<HttpResponse<T>>` con `observe: 'response'`. La tabla lee el *body* y el *status* de la respuesta completa.

### 5.2 Servicio de notificaciones

**Archivo:** `src/app/core/services/table-notification.service.ts`

```ts
import { Injectable } from '@angular/core';
import { ECSPrimengTableNotificationService } from '@eternalcodestudio/primeng-table';
import { MessageService } from 'primeng/api';

@Injectable({ providedIn: 'root' })
export class TableNotificationService extends ECSPrimengTableNotificationService {
  constructor(private messageService: MessageService) {
    super();
  }

  showToast(severity: string, title: string, message: string): void {
    this.messageService.add({
      severity, // 'success' | 'info' | 'warn' | 'error'
      summary: title,
      detail: message,
      life: 5000,
    });
  }

  clearToasts(): void {
    this.messageService.clear();
  }
}
```

---

## 6. Registrar servicios y dependencias en `app.config.ts`

**Archivo:** `src/app/app.config.ts`

```ts
import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { providePrimeNG } from 'primeng/config';
import Aura from '@primeng/themes/aura';
import { MessageService } from 'primeng/api';

import { DatePipe, registerLocaleData } from '@angular/common';
import es from '@angular/common/locales/es';

import {
  ECSPrimengTableHttpService,
  ECSPrimengTableNotificationService,
} from '@eternalcodestudio/primeng-table';

import { routes } from './app.routes';
import { TableHttpService } from './core/services/table-http.service';
import { TableNotificationService } from './core/services/table-notification.service';

registerLocaleData(es);

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(),
    provideAnimationsAsync(),
    providePrimeNG({ theme: { preset: Aura }, ripple: true }),
    MessageService,
    DatePipe,
    // Conexión de la tabla con tus implementaciones:
    { provide: ECSPrimengTableHttpService, useClass: TableHttpService },
    { provide: ECSPrimengTableNotificationService, useClass: TableNotificationService },
  ],
};
```

> Necesitas además un `<p-toast></p-toast>` en tu componente raíz para ver los toasts.

---

## 7. Crear el componente que usa la tabla

### 7.1 TypeScript

**Archivo:** `src/app/users/users-table.ts`

```ts
import { Component, ViewChild } from '@angular/core';
import {
  ECSPrimengTable,
  ITableOptions,
  createTableOptions,
  ITableButton,
  IPredefinedFilter,
  TableViewSaveMode,
} from '@eternalcodestudio/primeng-table';

@Component({
  selector: 'app-users-table',
  standalone: true,
  imports: [ECSPrimengTable],
  templateUrl: './users-table.html',
})
export class UsersTableComponent {
  @ViewChild('dt') dt!: ECSPrimengTable; // referencia para refrescar la tabla

  headerButtons: ITableButton[] = [
    {
      icon: 'pi pi-plus',
      label: 'Nuevo',
      class: 'p-button-success',
      tooltip: 'Crear usuario',
      action: () => this.createUser(),
    },
  ];

  rowButtons: ITableButton[] = [
    {
      icon: 'pi pi-pencil',
      tooltip: 'Editar',
      action: (rowData) => this.editUser(rowData),
    },
    {
      icon: 'pi pi-trash',
      tooltip: 'Eliminar',
      class: 'p-button-danger',
      action: (rowData) => this.deleteUser(rowData),
      enabledCondition: (rowData) => rowData.canBeDeleted === true,
    },
  ];

  estados: IPredefinedFilter[] = [
    {
      value: 'Activo',
      name: 'Activo',
      displayTag: true,
      tagStyle: { background: '#c8e6c9', color: '#1b5e20' },
    },
    {
      value: 'Bloqueado',
      name: 'Bloqueado',
      displayTag: true,
      tagStyle: { background: '#ffcdd2', color: '#b71c1c' },
    },
    {
      value: 'Pendiente',
      name: 'Pendiente',
      displayTag: true,
      tagStyle: { background: '#fff9c4', color: '#f57f17' },
    },
  ];

  tableOptions: ITableOptions = createTableOptions({
    urlTableConfiguration: 'User/GetTableConfiguration',
    urlTableData: 'User/GetTableData',

    header: { buttons: this.headerButtons },

    rows: {
      action: { buttons: this.rowButtons, width: 110 },
      checkboxSelector: { enabled: true, width: 90 },
      singleSelector: { enabled: true, metakey: false },
      style: (rowData) => {
        if (rowData?.status === 'Bloqueado') {
          return { color: '#b00020', fontWeight: 'bold' };
        }
        return {};
      },
      class: (rowData) => {
        const classes: string[] = [];
        if (rowData?.vip === true) classes.push('fila-vip');
        return classes;
      },
    },

    predefinedFilters: {
      userStatusPredefinedFilter: this.estados,
    },

    views: {
      saveMode: TableViewSaveMode.LocalStorage,
      saveKey: 'TABLA_USUARIOS', // clave ÚNICA por tabla
    },

    description: {
      text: 'Listado de <b>usuarios</b> registrados en el sistema.',
      tooltip: true,
      icon: 'pi pi-info-circle',
    },

    legend: {
      content: '<b>Rojo</b>: bloqueado. <b>Verde</b>: activo.',
      button: { icon: 'pi pi-bars', label: 'Leyenda' },
    },

    excelReport: { url: 'User/GenerateExcel' },
  });

  createUser(): void {
    console.log('Abrir modal de creación');
    // Tras crear, refresca: this.dt.updateData();
  }

  editUser(rowData: any): void {
    console.log('Editar usuario', rowData.rowID);
  }

  deleteUser(rowData: any): void {
    console.log('Eliminar usuario', rowData.rowID);
  }

  onDataUpdated(): void {
    console.log('La tabla terminó de cargar datos');
  }

  onRowSelect(event: { rowID: any; rowData: any }): void {
    console.log('Fila seleccionada:', event.rowID);
  }

  onRowUnselect(event: { rowID: any; rowData: any }): void {
    console.log('Fila deseleccionada:', event.rowID);
  }

  onRowCheckboxChange(event: { rowID: any; selected: boolean }): void {
    console.log('Checkbox cambiado:', event.rowID, event.selected);
  }
}
```

### 7.2 HTML

**Archivo:** `src/app/users/users-table.html`

```html
<div style="height: 100vh;">
  <ecs-primeng-table
    #dt
    [tableOptions]="tableOptions"
    (onDataEndUpdate)="onDataUpdated()"
    (onRowSelect)="onRowSelect($event)"
    (onRowUnselect)="onRowUnselect($event)"
    (onRowCheckboxChange)="onRowCheckboxChange($event)"
  />
</div>
```

> **Importante:** dale al contenedor una altura definida. La tabla ajusta su alto al contenedor por defecto (`verticalScroll.fitToContainer`).

---

## 8. Características más usadas

### 8.1 Filtros predefinidos (dropdown con valores conocidos)

Útiles para columnas con pocos valores (estado, categoría…). El backend indica el nombre del filtro con `filterPredefinedValuesName`, y tú le pasas los valores.

```ts
import { IPredefinedFilter } from '@eternalcodestudio/primeng-table';

estados: IPredefinedFilter[] = [
  { value: 'Activo',    name: 'Activo',    displayTag: true, tagStyle: { background: '#c8e6c9', color: '#1b5e20' } },
  { value: 'Bloqueado', name: 'Bloqueado', displayTag: true, tagStyle: { background: '#ffcdd2', color: '#b71c1c' } },
];

tableOptions: ITableOptions = createTableOptions({
  urlTableConfiguration: 'User/GetTableConfiguration',
  urlTableData: 'User/GetTableData',
  predefinedFilters: {
    // La clave debe coincidir con filterPredefinedValuesName del backend:
    userStatusPredefinedFilter: this.estados,
  },
});
```

Los formatos soportados por `IPredefinedFilter` son: texto (`displayName`), etiquetas (`displayTag`), iconos (`icon`/`iconColor`) e imágenes (`imageURL`/`imageBlob`).

### 8.2 Vistas guardadas

Permite al usuario guardar su configuración (columnas, filtros, orden). Cuatro modos:

| Modo                                | Descripción                                              |
| ----------------------------------- | -------------------------------------------------------- |
| `TableViewSaveMode.None`            | Vistas desactivadas (por defecto).                       |
| `TableViewSaveMode.SessionStorage`  | Guarda en `sessionStorage` (se borra al cerrar pestaña). |
| `TableViewSaveMode.LocalStorage`    | Guarda en `localStorage` (persiste entre sesiones).      |
| `TableViewSaveMode.DatabaseStorage` | Guarda en BD vía API (requiere `urlGet` y `urlSave`).    |

```ts
import { TableViewSaveMode } from '@eternalcodestudio/primeng-table';

// Sin backend:
views: {
  saveMode: TableViewSaveMode.LocalStorage,
  saveKey: 'TABLA_USUARIOS', // clave ÚNICA por tabla
},

// Con backend:
views: {
  saveMode: TableViewSaveMode.DatabaseStorage,
  saveKey: 'TABLA_USUARIOS',
  urlGet: 'User/GetViews',
  urlSave: 'User/SaveViews',
},
```

### 8.3 Descripción y leyenda

```ts
description: {
  text: 'Listado de <b>usuarios</b> registrados.',
  tooltip: true,       // true = tooltip, false = texto en línea
  icon: 'pi pi-info-circle',
},
legend: {
  content: '<b>Rojo</b>: bloqueado. <b>Verde</b>: activo.',
  button: { icon: 'pi pi-bars', label: 'Leyenda' },
},
```

### 8.4 Refrescar la tabla desde fuera

```ts
this.dt.updateData(); // recarga datos manteniendo la configuración
```

Útil tras crear/editar/borrar un registro desde un modal.

### 8.5 Selección de filas

```ts
rows: {
  // Selección simple (clic en la fila):
  singleSelector: { enabled: true, metakey: false },
  // Selección múltiple (columna de checkboxes):
  checkboxSelector: { enabled: true, width: 90 },
},
```

### 8.6 Estilos condicionales de fila

```ts
rows: {
  style: (rowData) => {
    if (rowData?.status === 'Bloqueado') {
      return { color: '#b00020', fontWeight: 'bold' };
    }
    return {};
  },
  class: (rowData) => {
    const classes: string[] = [];
    if (rowData?.vip === true) classes.push('fila-vip');
    return classes;
  },
},
```

### 8.7 Botones de acción

```ts
// Cabecera (sin acceso a la fila):
header: { buttons: [...] },

// Por fila (reciben la fila):
rows: {
  action: {
    buttons: [
      {
        icon: 'pi pi-trash',
        class: 'p-button-danger',
        tooltip: 'Eliminar',
        action: (rowData) => this.deleteUser(rowData),
        enabledCondition: (rowData) => rowData.canBeDeleted === true,
      },
    ],
    width: 110,
  },
},
```

Propiedades de `ITableButton`: `icon`, `label`, `iconPos`, `rounded`, `raised`, `variant`, `class`, `style`, `visibleCondition`, `enabledCondition`, `conditionFailHide`, `action`, `tooltip`.

### 8.8 Exportación a Excel

```ts
excelReport: { url: 'User/GenerateExcel' },
```

Si no defines `url`, la exportación queda desactivada.

---

## 9. Eventos (outputs) disponibles

| Evento                | Payload               | Cuándo                                   |
| --------------------- | --------------------- | ---------------------------------------- |
| `onDataEndUpdate`     | `void`                | Al terminar de cargar datos              |
| `onRowSelect`         | `{ rowID, rowData }`  | Al seleccionar una fila (singleSelector) |
| `onRowUnselect`       | `{ rowID, rowData }`  | Al deseleccionar una fila                |
| `onRowCheckboxChange` | `{ rowID, selected }` | Al marcar/desmarcar un checkbox          |

---

## 10. Checklist final (errores comunes)

- [ ] `tableOptions` se crea **siempre** con `createTableOptions(...)`. Nunca con un objeto literal plano.
- [ ] Registré el *locale* con `registerLocaleData(...)` y añadí `DatePipe` en providers.
- [ ] Implementé **ambos** servicios abstractos y los registré con `useClass` en `app.config.ts`.
- [ ] El backend devuelve un `RowID` (GUID) por fila.
- [ ] Las URLs de `urlTableConfiguration` / `urlTableData` coinciden con los endpoints.
- [ ] El `saveKey` de las vistas es **único** por tabla (si uso vistas).
- [ ] El contenedor del `<ecs-primeng-table>` tiene altura definida.
- [ ] Añadí `<p-toast>` y `MessageService` para ver notificaciones.
- [ ] Añadí `provideAnimationsAsync()` y `providePrimeNG(...)`.

---

## 11. Backend (lado .NET)

La tabla **necesita** un backend que le devuelva la configuración y los datos. Este proyecto usa la librería .NET `ECS.PrimeNGTable` (NuGet), que hace todo el trabajo pesado (filtros, orden, paginación, proyección de columnas y exportación a Excel) **directamente en la base de datos**.

### 11.1 Instalar el paquete

```sh
dotnet add package ECS.PrimeNGTable
```

Dependencias requeridas: `ClosedXML` (>= 0.105.0), `LinqKit` (>= 1.3.0), `Microsoft.EntityFrameworkCore` (>= 10.0.0), `System.Linq.Dynamic.Core` (>= 1.7.0).

### 11.2 El DTO con `[ColumnAttributes]`

**Archivo:** `backend/DTOs/UserDto.cs`

```csharp
using ECS.PrimengTable.Attributes;
using ECS.PrimengTable.Enums;

public class UserDto {

    // OBLIGATORIO: Guid único por fila, oculto al usuario.
    [ColumnAttributes(sendColumnAttributes: false)]
    public Guid RowID { get; set; }

    // Campo interno (no visible) que usa el frontend para el botón "Eliminar".
    [ColumnAttributes(sendColumnAttributes: false)]
    public bool CanBeDeleted { get; set; }

    [ColumnAttributes(
        "Username",
        dataAlignHorizontal: DataAlignHorizontal.Left,
        canBeHidden: false,
        frozenColumnAlign: FrozenColumnAlign.Left,
        initialWidth: 300
    )]
    public string Username { get; set; } = string.Empty;

    [ColumnAttributes("Age", dataType: DataType.Numeric)]
    public byte? Age { get; set; }

    // filterPredefinedValuesName debe coincidir con la clave del frontend:
    [ColumnAttributes("Status", filterPredefinedValuesName: "userStatusPredefinedFilter")]
    public string? Status { get; set; }

    [ColumnAttributes("VIP", dataType: DataType.Boolean, startHidden: true)]
    public bool Vip { get; set; }

    [ColumnAttributes("Birthdate", dataType: DataType.Date, startHidden: true)]
    public DateTime? Birthdate { get; set; }
}
```

**Reglas del DTO:**

- Toda propiedad visible lleva `[ColumnAttributes]`. Las que no, se ignoran.
- `RowID` (Guid) es **obligatorio** y con `sendColumnAttributes: false`.
- El orden de las propiedades define el orden izquierda→derecha en la tabla (excepto columnas congeladas).
- Tipos disponibles: `Text` (por defecto), `Numeric`, `Boolean`, `Date`, `List`.

### 11.3 El servicio

**Archivo:** `backend/Services/UserService.cs`

```csharp
using ECS.PrimengTable.Enums;
using ECS.PrimengTable.Models;
using ECS.PrimengTable.Services;

public class UserService : IUserService {
    private readonly IUserRepository _repo;

    private readonly List<string> columnsToOrderByDefault = ["Username"];
    private readonly List<ColumnSort> columnsToOrderByOrderDefault = [ColumnSort.Ascending];

    public UserService(IUserRepository repository) {
        _repo = repository;
    }

    public TableConfigurationModel GetTableConfiguration() {
        return EcsPrimengTableService.GetTableConfiguration<UserDto>();
    }

    public (bool success, TablePagedResponseModel data) GetTableData(TableQueryRequestModel inputData) {
        if (!EcsPrimengTableService.ValidateItemsPerPageAndCols(inputData.PageSize, inputData.Columns)) {
            return (false, null!);
        }
        return (true, EcsPrimengTableService.PerformDynamicQuery(
            inputData,
            GetBaseQuery(),
            defaultSortColumnName: columnsToOrderByDefault,
            defaultSortOrder: columnsToOrderByOrderDefault
        ));
    }

    public (bool success, byte[]? file, string errorMsg) GenerateExcelReport(ExcelExportRequestModel inputData) {
        return EcsPrimengTableService.GenerateExcelReport(
            inputData,
            GetBaseQuery(),
            defaultSortColumnName: columnsToOrderByDefault,
            defaultSortOrder: columnsToOrderByOrderDefault
        );
    }

    private IQueryable<UserDto> GetBaseQuery() {
        return _repo.GetTableData()
            .Select(u => new UserDto {
                RowID = u.Id,
                CanBeDeleted = u.CanBeDeleted,
                Username = u.Username,
                Age = u.Age,
                Status = u.Status,
                Vip = u.Vip,
                Birthdate = u.Birthdate
            });
    }
}
```

**Puntos clave:**

- `GetTableConfiguration<T>()` lee los `[ColumnAttributes]` del DTO y genera la configuración.
- `PerformDynamicQuery(...)` hace: ordenar → contar → filtrar (global + columnas) → contar → paginar → proyectar columnas.
- **Siempre valida** con `ValidateItemsPerPageAndCols` antes de consultar.
- La query base usa `AsNoTracking()` y se **reutiliza** para la tabla y para Excel.

### 11.4 El repositorio

**Archivo:** `backend/Repository/UserRepository.cs`

```csharp
public class UserRepository : IUserRepository {
    private readonly TutorialDbContext _context;

    public UserRepository(TutorialDbContext context) {
        _context = context;
    }

    public IQueryable<UserTable> GetTableData() {
        return _context.Users.AsNoTracking();
    }
}
```

### 11.5 El controlador

**Archivo:** `backend/Controllers/UserController.cs`

```csharp
[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase {
    private readonly IUserService _service;

    public UserController(IUserService service) {
        _service = service;
    }

    [HttpGet("[action]")]
    public IActionResult GetTableConfiguration() {
        try {
            return Ok(_service.GetTableConfiguration());
        } catch (Exception ex) {
            return StatusCode(500, $"An unexpected error occurred: {ex.Message}");
        }
    }

    [HttpPost("[action]")]
    public IActionResult GetTableData([FromBody] TableQueryRequestModel inputData) {
        try {
            (bool success, TablePagedResponseModel data) = _service.GetTableData(inputData);
            if (!success) return BadRequest("Invalid items per page or columns");
            return Ok(data);
        } catch (Exception ex) {
            return StatusCode(500, $"An unexpected error occurred: {ex.Message}");
        }
    }

    [HttpPost("[action]")]
    public IActionResult GenerateExcel([FromBody] ExcelExportRequestModel inputData) {
        try {
            (bool success, byte[]? file, string errorMsg) = _service.GenerateExcelReport(inputData);
            if (!success) return BadRequest(errorMsg);
            return File(file!,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                inputData.Filename);
        } catch (Exception ex) {
            return StatusCode(500, $"An unexpected error occurred: {ex.Message}");
        }
    }
}
```

> El nombre de ruta `User` coincide con las URLs del frontend: `User/GetTableConfiguration`, `User/GetTableData`, `User/GenerateExcel`.

### 11.6 Registrar servicios en `Program.cs`

```csharp
builder.Services.AddDbContext<TutorialDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DB_Tutorial"));
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddCors();
// ...
app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
```

> Configura la cadena de conexión `DB_Tutorial` en `appsettings.json`.

### 11.7 Vistas en base de datos (DatabaseStorage)

Si quieres que los usuarios guarden sus vistas de forma **permanente y entre dispositivos**, usa `TableViewSaveMode.DatabaseStorage`. Requiere una tabla en BD y dos endpoints.

**1. Script SQL** (carpeta `database/05 SaveTableViews.sql`):

```sql
CREATE TABLE dbo.TableViews (
    ID uniqueidentifier DEFAULT newid() NOT NULL,
    dateCreated datetime2(0) DEFAULT getutcdate() NOT NULL,
    dateUpdated datetime2(0) DEFAULT getutcdate() NOT NULL,
    username nvarchar(255) NOT NULL,
    tableKey nvarchar(255) NOT NULL,
    viewAlias nvarchar(50) NOT NULL,
    viewData nvarchar(MAX) NOT NULL,
    lastActive bit DEFAULT 0 NOT NULL,
    CONSTRAINT TableSaveStates_PK PRIMARY KEY (ID),
    CONSTRAINT TableSaveStates_data_UNIQUE UNIQUE (username,tableKey,viewAlias)
);
```

**2. Entidad** que implementa `ITableViewEntity<TUsername>`:

```csharp
using ECS.PrimengTable.Interfaces;

public class TableView : ITableViewEntity<string> {
    public Guid Id { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime DateUpdated { get; set; }
    public string Username { get; set; } = null!;
    public string TableKey { get; set; } = null!;
    public string ViewAlias { get; set; } = null!;
    public string ViewData { get; set; } = null!;
    public bool LastActive { get; set; }
}
```

**3. Repositorio** (usa los helpers de la librería):

```csharp
public async Task<List<ViewDataModel>> GetViewsAsync(string username, ViewLoadRequestModel request) {
    return await EcsPrimengTableService.GetViewsAsync<TableView, string>(
        _context, username, request.TableViewSaveKey
    );
}

public async Task SaveViewsAsync(string username, ViewSaveRequestModel request) {
    await EcsPrimengTableService.SaveViewsAsync<TableView, string>(
        _context, username, request.TableViewSaveKey, request.Views
    );
}
```

**4. Endpoints** en el controlador (`GetViews` y `SaveViews`, ambos POST).

**5. Frontend**:

```ts
views: {
  saveMode: TableViewSaveMode.DatabaseStorage,
  saveKey: 'TABLA_USUARIOS', // clave ÚNICA por tabla
  urlGet: 'User/GetViews',
  urlSave: 'User/SaveViews',
},
```

> En producción, obtén el `username` real del token JWT en el controlador (en el ejemplo está hardcodeado).

### 11.8 Búsqueda global en fechas (opcional)

Por defecto, la búsqueda global **no funciona** sobre columnas de tipo `Date` (no hay texto que buscar). Para habilitarla, necesitas una función SQL que convierta la fecha a texto con el mismo formato, zona horaria y cultura que el frontend.

**1. Script SQL** (carpeta `database/04 FormatDateWithCulture.sql`):

```sql
CREATE FUNCTION dbo.FormatDateWithCulture (
    @inputDate DATETIME, @format NVARCHAR(100),
    @timezone NVARCHAR(6), @culture NVARCHAR(10)
)
RETURNS NVARCHAR(100)
AS
BEGIN
    DECLARE @formattedDate NVARCHAR(100);
    SET @formattedDate = FORMAT(SWITCHOFFSET(@inputDate, @timeZone), @format, @culture);
    SET @formattedDate = REPLACE(@formattedDate, '.', '');
    SET @formattedDate = STUFF(@formattedDate, CHARINDEX('+', @formattedDate), 0, 'GMT');
    RETURN @formattedDate;
END;
```

**2. Mapeo en el `DbContext`:**

```csharp
modelBuilder.HasDbFunction(() => TutorialDbFunctions.FormatDateWithCulture(default, default!, default!, default!))
            .HasName("FormatDateWithCulture")
            .HasSchema("dbo");

public static class TutorialDbFunctions {
    [DbFunction("FormatDateWithCulture", "dbo")]
    public static string FormatDateWithCulture(DateTime inputDate, string format, string timezone, string culture) {
        throw new NotImplementedException("Placeholder: EF Core lo traduce a SQL.");
    }
}
```

**3. Pasa el método a la consulta** (en el servicio):

```csharp
private static readonly MethodInfo stringDateFormatMethod =
    typeof(TutorialDbFunctions).GetMethod(
        nameof(TutorialDbFunctions.FormatDateWithCulture),
        [typeof(DateTime), typeof(string), typeof(string), typeof(string)]
    )!;

// En GetTableData y GenerateExcelReport:
EcsPrimengTableService.PerformDynamicQuery(inputData, GetBaseQuery(), stringDateFormatMethod, ...);
```

> Si no usas columnas `Date`, puedes omitir este paso por completo.

---

## 12. Estructura de archivos del ejemplo

```text
tutorial-ecs-primeng-table/
├── README.md
├── .gitignore
├── database/                                       # SCRIPTS SQL
│   ├── 04 FormatDateWithCulture.sql                # búsqueda global en fechas (opcional)
│   └── 05 SaveTableViews.sql                       # tabla para vistas en BD (opcional)
├── src/                                             # FRONTEND (Angular)
│   ├── app/
│   │   ├── app.config.ts                            # registro de servicios y locale
│   │   ├── core/services/
│   │   │   ├── table-http.service.ts                # implementación HTTP
│   │   │   └── table-notification.service.ts        # implementación de toasts
│   │   └── users/
│   │       ├── users-table.ts                       # componente con la tabla
│   │       └── users-table.html                     # plantilla
│   └── environments/
│       ├── environment.ts                           # apiUrl desarrollo
│       └── environment.prod.ts                      # apiUrl producción
└── backend/                                         # BACKEND (.NET)
    ├── Program.cs                                   # arranque + DI
    ├── appsettings.json                             # cadena de conexión
    ├── Controllers/UserController.cs                # endpoints de la tabla + vistas
    ├── DTOs/UserDto.cs                              # DTO con [ColumnAttributes]
    ├── Models/UserTable.cs                          # entidad de BD (usuarios)
    ├── Models/TableView.cs                          # entidad de BD (vistas)
    ├── DBContext/TutorialDbContext.cs               # DbContext + función de fechas
    ├── Services/UserService.cs                      # lógica de la tabla
    ├── Repository/UserRepository.cs                 # acceso a datos
    └── Interfaces/IUserService.cs                   # contratos
```

---

## 13. Referencias

- [Repositorio de ejemplo](https://github.com/AIO1/ECSPrimengTable)
- [Paquete npm](https://www.npmjs.com/package/@eternalcodestudio/primeng-table)
- [Paquete NuGet](https://www.nuget.org/packages/ECS.PrimeNGTable)
