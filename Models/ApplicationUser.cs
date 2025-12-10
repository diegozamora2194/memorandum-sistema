using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MemorandumSistema.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [StringLength(20)]
        public string NumeroEmpleado { get; set; } = string.Empty;

        [StringLength(50)]
        public string Departamento { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // RELACIÓN: Un usuario puede crear muchos memorandums
        public virtual ICollection<Memorandum> Memorandums { get; set; } = new List<Memorandum>();
    }
}