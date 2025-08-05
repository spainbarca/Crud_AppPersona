using System.ComponentModel.DataAnnotations;

namespace Crud_AppPersona.Models
{
    public class Persona
    {
        // Tabla de Persona

        [Key]
        [Display(Name = "Id de la Persona")]
        public int Id { get; set; }

        [StringLength(50)]
        [DataType(DataType.Text)]
        [Display(Name = "Nombre de la Persona")]
        [Required(ErrorMessage = "El campo {0} es obligatorio, por favor completar.")]
        public string FirstName { get; set; }

        [StringLength(50)]
        [DataType(DataType.Text)]
        [Display(Name = "Apellido de la Persona")]
        [Required(ErrorMessage = "El campo {0} es obligatorio, por favor completar.")]
        public string? LastName { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Phone]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }
       
        [DataType(DataType.Text)]
        public string Age { get; set; }
    }
}
