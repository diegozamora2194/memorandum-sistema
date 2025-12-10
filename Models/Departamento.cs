using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MemorandumSistema.Models
{
    /// <summary>
    /// Representa un departamento en la organización.
    /// Cada memorandum puede estar asociado a un departamento.
    /// </summary>
    public class Departamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del departamento es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre del Departamento")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El código del departamento es obligatorio")]
        [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        [DataType(DataType.MultilineText)]
        public string? Descripcion { get; set; }

        [Display(Name = "Responsable")]
        [StringLength(200)]
        public string? Responsable { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // RELACIÓN: Un departamento puede tener muchos memorandums
        public virtual ICollection<Memorandum> Memorandums { get; set; } = new List<Memorandum>();
    }
}