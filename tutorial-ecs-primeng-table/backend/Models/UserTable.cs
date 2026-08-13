namespace TutorialExample.Models {
    /// <summary>
    /// Entidad de base de datos que representa un usuario.
    /// En un proyecto real se genera con "dotnet ef dbcontext scaffold".
    /// </summary>
    public class UserTable {
        /// <summary>Clave primaria.</summary>
        public Guid Id { get; set; }

        /// <summary>Nombre de usuario.</summary>
        public string Username { get; set; } = null!;

        /// <summary>Edad del usuario.</summary>
        public byte? Age { get; set; }

        /// <summary>Estado del usuario (Activo, Bloqueado, Pendiente...).</summary>
        public string? Status { get; set; }

        /// <summary>Indica si el usuario es VIP.</summary>
        public bool Vip { get; set; }

        /// <summary>Fecha de nacimiento.</summary>
        public DateTime? Birthdate { get; set; }

        /// <summary>Permite al frontend decidir si la fila se puede eliminar.</summary>
        public bool CanBeDeleted { get; set; }
    }
}
