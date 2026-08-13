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
  // Referencia a la tabla para refrescarla desde fuera (p. ej. tras un CRUD).
  @ViewChild('dt') dt!: ECSPrimengTable;

  // ---------------------------------------------------------------
  // Botones de la CABECERA (no tienen acceso a la fila)
  // ---------------------------------------------------------------
  headerButtons: ITableButton[] = [
    {
      icon: 'pi pi-plus',
      label: 'Nuevo',
      class: 'p-button-success',
      tooltip: 'Crear usuario',
      action: () => this.createUser(),
    },
  ];

  // ---------------------------------------------------------------
  // Botones por FILA (reciben la fila como parámetro)
  // ---------------------------------------------------------------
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
      // El botón solo aparece si se cumple esta condición:
      enabledCondition: (rowData) => rowData.canBeDeleted === true,
    },
  ];

  // ---------------------------------------------------------------
  // Filtros predefinidos (dropdown con valores conocidos)
  // La clave debe coincidir con "filterPredefinedValuesName" del backend.
  // ---------------------------------------------------------------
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

  // ---------------------------------------------------------------
  // Configuración de la tabla (SIEMPRE con createTableOptions)
  // ---------------------------------------------------------------
  tableOptions: ITableOptions = createTableOptions({
    urlTableConfiguration: 'User/GetTableConfiguration',
    urlTableData: 'User/GetTableData',

    header: { buttons: this.headerButtons },

    rows: {
      action: { buttons: this.rowButtons, width: 110 },
      checkboxSelector: { enabled: true, width: 90 },
      singleSelector: { enabled: true, metakey: false },
      // Estilo condicional de fila:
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
      // None | SessionStorage | LocalStorage | DatabaseStorage
      saveMode: TableViewSaveMode.DatabaseStorage,
      saveKey: 'TABLA_USUARIOS', // clave ÚNICA por tabla
      // Con DatabaseStorage necesitas estos dos endpoints:
      urlGet: 'User/GetViews',
      urlSave: 'User/SaveViews',
      // Para algo más simple (sin backend), usa:
      //   saveMode: TableViewSaveMode.LocalStorage,
    },

    description: {
      text: 'Listado de <b>usuarios</b> registrados en el sistema.',
      tooltip: true, // true = tooltip, false = texto en línea
      icon: 'pi pi-info-circle',
    },

    legend: {
      content: '<b>Rojo</b>: bloqueado. <b>Verde</b>: activo.',
      button: { icon: 'pi pi-bars', label: 'Leyenda' },
    },

    excelReport: { url: 'User/GenerateExcel' },
  });

  // ---------------------------------------------------------------
  // Acciones de ejemplo
  // ---------------------------------------------------------------
  createUser(): void {
    console.log('Abrir modal de creación');
    // Tras crear, refresca la tabla: this.dt.updateData();
  }

  editUser(rowData: any): void {
    console.log('Editar usuario', rowData.rowID);
    // Abre tu modal de edición y, al guardar: this.dt.updateData();
  }

  deleteUser(rowData: any): void {
    console.log('Eliminar usuario', rowData.rowID);
    // Llama a tu API y, al terminar: this.dt.updateData();
  }

  // ---------------------------------------------------------------
  // Eventos de la tabla
  // ---------------------------------------------------------------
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
