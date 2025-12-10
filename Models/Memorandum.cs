using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MemorandumSistema.Models
{
    public class Memorandum
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Folio")]
        [StringLength(50)]
        public string Folio { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo 'De' es obligatorio")]
        [Display(Name = "De")]
        [StringLength(200)]
        public string De { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo 'Para' es obligatorio")]
        [Display(Name = "Para")]
        [StringLength(200)]
        public string Para { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El asunto es obligatorio")]
        [Display(Name = "Asunto")]
        [StringLength(500)]
        public string Asunto { get; set; } = string.Empty;

        [Display(Name = "Contenido")]
        public string? Contenido { get; set; }

        [Display(Name = "Estatus")]
        [StringLength(20)]
        public string Estatus { get; set; } = "Activo";

        [Display(Name = "Motivo de Cancelación")]
        public string? MotivoCancelacion { get; set; }

        [Display(Name = "Fecha de Cancelación")]
        [DataType(DataType.Date)]
        public DateTime? FechaCancelacion { get; set; }

        // RELACIÓN CON USUARIO (quien creó el memorandum)
        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [ForeignKey("UsuarioId")]
        [Display(Name = "Creado por")]
        public virtual ApplicationUser? Usuario { get; set; }

        // FECHAS DE AUDITORÍA
        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Display(Name = "Fecha de Modificación")]
        public DateTime? FechaModificacion { get; set; }

        // RELACIÓN CON DEPARTAMENTO
        [Display(Name = "Departamento")]
        public int? DepartamentoId { get; set; }

        [ForeignKey("DepartamentoId")]
        [Display(Name = "Departamento")]
        public virtual Departamento? Departamento { get; set; }
    }
}