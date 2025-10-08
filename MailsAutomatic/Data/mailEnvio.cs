namespace MailsAutomatic
{
    using Data;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    public class mailEnvio
    {
        [Key]
        public int id { get; set; }

        [Required]
        public int mailEstadoid { get; set; }

        [Required]
        [Display(Name = "Solicitud")]
        public int solicitudid { get; set; }

        //[Display(Name = "Solicitud")]
        //public solicitud solicitud { get; set; } ojo ver si sirve si pasarle todas las tablas y relaciones

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "DateTime")]
        [Display(Name = "fechaEnvio")]
        public DateTime fechaEnvio { get; set; }

        [Required]
        public string to { get; set; }

        [Required]
        public string subject { get; set; }

        [Required]
        public string body { get; set; }

        [Required]
        public string attachment { get; set; }

        public string errorDetalle { get; set; }

        [Required]
        public bool zip { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "DateTime")]
        [Display(Name = "Alta")]
        public DateTime fechaAlta { get; set; }

        [Display(Name = "Fecha Modificación")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "DateTime")]
        public DateTime? fechaModificacion { get; set; }

        [Required]
        [Display(Name = "Usuario")]
        public string usuario { get; set; }

        [Required]
        [Display(Name = "Estado")]
        public bool? estado { get; set; }

    }
}
