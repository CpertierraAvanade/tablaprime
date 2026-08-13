using ECS.PrimengTable.Attributes;
using ECS.PrimengTable.Enums;

namespace TutorialExample.DTOs {
    /// <summary>
    /// DTO que representa una fila de la tabla de usuarios.
    /// Cada propiedad visible debe llevar el atributo [ColumnAttributes].
    /// </summary>
    public class UserDto {

        /// <summary>
        /// Identificador único de la fila. OBLIGATORIO y debe ser un Guid único.
        /// Con sendColumnAttributes: false queda oculto al usuario pero
        /// disponible internamente para selección y acciones.
        /// </summary>
        [ColumnAttributes(sendColumnAttributes: false)]
        public Guid RowID { get; set; }

        /// <summary>
        /// Campo interno que usa el frontend para decidir si se muestra
        /// el botón "Eliminar" de esa fila.
        /// </summary>
        [ColumnAttributes(sendColumnAttributes: false)]
        public bool CanBeDeleted { get; set; }

        /// <summary>
        /// Nombre de usuario. Columna fija a la izquierda, sin poder ocultarse.
        /// </summary>
        [ColumnAttributes(
            "Username",
            dataAlignHorizontal: DataAlignHorizontal.Left,
            canBeHidden: false,
            frozenColumnAlign: FrozenColumnAlign.Left,
            initialWidth: 300,
            columnDescription: "Nombre de usuario"
        )]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Edad del usuario (numérico, nullable).
        /// </summary>
        [ColumnAttributes("Age", dataType: DataType.Numeric, columnDescription: "Edad del usuario")]
        public byte? Age { get; set; }

        /// <summary>
        /// Estado del usuario. Usa un filtro predefinido cuyo nombre
        /// coincide con la clave definida en el frontend
        /// (userStatusPredefinedFilter).
        /// </summary>
        [ColumnAttributes(
            "Status",
            filterPredefinedValuesName: "userStatusPredefinedFilter",
            columnDescription: "Estado actual del usuario"
        )]
        public string? Status { get; set; }

        /// <summary>
        /// Indica si el usuario es VIP. Se usa en el frontend para
        /// aplicar una clase CSS condicional a la fila.
        /// </summary>
        [ColumnAttributes("VIP", dataType: DataType.Boolean, startHidden: true)]
        public bool Vip { get; set; }

        /// <summary>
        /// Fecha de nacimiento (tipo fecha).
        /// </summary>
        [ColumnAttributes("Birthdate", dataType: DataType.Date, startHidden: true)]
        public DateTime? Birthdate { get; set; }
    }
}
