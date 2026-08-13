using ECS.PrimengTable.Interfaces;

namespace TutorialExample.Models {
    /// <summary>
    /// Entidad que almacena las vistas guardadas de una tabla por usuario.
    /// Debe implementar <see cref="ITableViewEntity{TUsername}"/> para que la
    /// librería ECS PrimeNG pueda leer y guardar las vistas.
    /// </summary>
    public class TableView : ITableViewEntity<string> {
        /// <summary>Clave primaria.</summary>
        public Guid Id { get; set; }

        /// <summary>Fecha de creación.</summary>
        public DateTime DateCreated { get; set; }

        /// <summary>Fecha de última actualización.</summary>
        public DateTime DateUpdated { get; set; }

        /// <summary>Usuario propietario de la vista.</summary>
        public string Username { get; set; } = null!;

        /// <summary>Clave de la tabla (debe ser única por tabla).</summary>
        public string TableKey { get; set; } = null!;

        /// <summary>Alias (nombre) de la vista.</summary>
        public string ViewAlias { get; set; } = null!;

        /// <summary>Datos serializados de la vista (columnas, filtros, orden...).</summary>
        public string ViewData { get; set; } = null!;

        /// <summary>Si es true, la vista se carga al iniciar la tabla.</summary>
        public bool LastActive { get; set; }
    }
}
