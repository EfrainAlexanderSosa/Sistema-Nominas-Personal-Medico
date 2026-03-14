using System;
using System.ComponentModel.DataAnnotations;

namespace Sistema_Nominas_API.Models
{
    // Modelo para reporte por especialidad
    public class ReporteEspecialidad
    {
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; }

        [Display(Name = "Total Médicos")]
        public int TotalMedicos { get; set; }

        [Display(Name = "Total Pagado")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal TotalPagado { get; set; }

        [Display(Name = "Promedio Salario")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal PromedioSalario { get; set; }

        [Display(Name = "Total Bonos de Especialidad")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal TotalBonosEspecialidad { get; set; }
    }

    // Modelo para reporte de guardias
    public class ReporteGuardias
    {
        [Display(Name = "Licencia")]
        public string LicenciaMedico { get; set; }

        [Display(Name = "Médico")]
        public string NombreMedico { get; set; }

        [Display(Name = "Bono de Guardia")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal BonoGuardia { get; set; }

        [Display(Name = "Fecha de Pago")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaPago { get; set; }
    }

    // Modelo para reporte de deducciones
    public class ReporteDeducciones
    {
        [Display(Name = "Licencia")]
        public string LicenciaMedico { get; set; }

        [Display(Name = "Médico")]
        public string NombreMedico { get; set; }

        [Display(Name = "Total Deducciones")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal TotalDeducciones { get; set; }

        [Display(Name = "Salario Promedio")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal SalarioPromedio { get; set; }

        [Display(Name = "% Deducción")]
        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal PorcentajeDeduccion { get; set; }
    }
}