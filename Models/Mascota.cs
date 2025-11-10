using System;
using System.ComponentModel.DataAnnotations;

namespace PetCare.Models
{
    public enum Especie
    {
        [Display(Name = "Seleccione...")]
        Ninguna = 0,
        Perro,
        Gato,
        Ave,
        Otro
    }

    public class Mascota
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la mascota es obligatorio.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
        [Display(Name = "Nombre de la mascota")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una especie.")]
        [EnumDataType(typeof(Especie))]
        [Display(Name = "Especie")]
        public Especie Especie { get; set; }

        [StringLength(50, ErrorMessage = "La raza no puede tener más de 50 caracteres.")]
        [Display(Name = "Raza")]
        public string Raza { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(0, 25, ErrorMessage = "La edad debe estar entre 0 y 25 años.")]
        [Display(Name = "Edad (años)")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El nombre del dueño es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del dueño debe tener al menos 3 caracteres.")]
        [Display(Name = "Nombre del dueño")]
        public string NombreDueno { get; set; }

        [Required(ErrorMessage = "El teléfono del dueño es obligatorio.")]
        [RegularExpression(@"^\d{3}-\d{3}-\d{4}$", ErrorMessage = "Formato válido: 809-555-1234")]
        [Display(Name = "Teléfono del dueño")]
        public string TelefonoDueno { get; set; }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de ingreso")]
        [FechaNoFutura(ErrorMessage = "La fecha no puede ser futura.")]
        public DateTime FechaIngreso { get; set; }
    }

    // Validación personalizada para fecha
    public class FechaNoFuturaAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null) return true;
            DateTime fecha = (DateTime)value;
            return fecha <= DateTime.Today;
        }
    }
}

