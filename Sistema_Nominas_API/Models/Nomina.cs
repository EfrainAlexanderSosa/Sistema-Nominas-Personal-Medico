using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Sistema_Nominas_API.Models
{
    public class Nomina
    {
        public int NominaId { get; set; }

        [Display(Name = "Médico")]
        [Required(ErrorMessage = "Debe seleccionar un médico")]
        public string LicenciaMedico { get; set; }

        [Display(Name = "Nombre del Médico")]
        public string NombreMedico { get; set; }

        public string Especialidad { get; set; }

        [Display(Name = "Fecha de Pago")]
        [Required(ErrorMessage = "Debe ingresar la fecha de pago")]
        [DataType(DataType.Date)]
        public DateTime FechaPago { get; set; }

        #region Ingresos
        [Display(Name = "Salario Base")]
        [Required(ErrorMessage = "Debe ingresar el salario base")]
        [Range(0.01, 999999.99, ErrorMessage = "El salario debe ser mayor a 0")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal SalarioBase { get; set; }

        [Display(Name = "Horas Extra")]
        [Range(0, 200, ErrorMessage = "Las horas extra deben estar entre 0 y 200")]
        public int HorasExtra { get; set; }

        [Display(Name = "Pago por Hora Extra")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal PagoHoraExtra { get; set; }

        [Display(Name = "Bono de Guardia")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal BonoGuardia { get; set; }

        [Display(Name = "Bono de Especialidad")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal BonoEspecialidad { get; set; }

        [Display(Name = "CTS (Compensación por Tiempo de Servicios)")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal CTS { get; set; }

        [Display(Name = "Vacaciones Pagadas")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal VacacionesPagadas { get; set; }
        #endregion

        #region Descuentos y Deducciones
        [Display(Name = "Otras Deducciones")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Deducciones { get; set; }

        [Display(Name = "Aporte AFP (10%)")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal AporteAFP { get; set; }

        [Display(Name = "Comisión AFP")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal ComisionAFP { get; set; }

        [Display(Name = "Seguro AFP")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal SeguroAFP { get; set; }
        #endregion

        [Display(Name = "Observaciones")]
        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder 500 caracteres")]
        public string Observaciones { get; set; }

        [Display(Name = "Total a Pagar")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal TotalPagar { get; set; }

        // Propiedades calculadas para vista
        [Display(Name = "Total Ingresos")]
        public decimal TotalIngresos
        {
            get
            {
                return SalarioBase + (HorasExtra * PagoHoraExtra) + BonoGuardia +
                       BonoEspecialidad + CTS + VacacionesPagadas;
            }
        }

        [Display(Name = "Total Descuentos")]
        public decimal TotalDescuentos
        {
            get
            {
                return Deducciones + AporteAFP + ComisionAFP + SeguroAFP;
            }
        }
    }
}