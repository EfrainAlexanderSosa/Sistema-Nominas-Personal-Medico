using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Medico
    {
        #region Atributos Básicos
        [Display(Name = "Número de Licencia")]
        [Required(ErrorMessage = "Debe ingresar el número de licencia")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "La licencia debe tener 6 dígitos")]
        public string Licencia { get; set; }

        [Display(Name = "Nombres")]
        [Required(ErrorMessage = "Debe ingresar su nombre")]
        public string Nombres { get; set; }

        [Display(Name = "Apellidos")]
        [Required(ErrorMessage = "Debe ingresar sus apellidos")]
        public string Apellidos { get; set; }

        [Display(Name = "Especialidad")]
        [Required(ErrorMessage = "Debe ingresar la especialidad")]
        public string Especialidad { get; set; }

        [Display(Name = "Años de Experiencia")]
        [Required(ErrorMessage = "Debe ingresar los años de experiencia")]
        [Range(1, 50, ErrorMessage = "Los años deben estar entre 1 y 50")]
        public int AniosExperiencia { get; set; }

        [Display(Name = "Hospital de Adscripción")]
        [Required(ErrorMessage = "Debe ingresar el hospital")]
        public string Hospital { get; set; }
        #endregion

        #region Documentación Profesional
        [Display(Name = "Título Profesional")]
        public string TituloProfesional { get; set; }

        [Display(Name = "Universidad de Título")]
        public string UniversidadTitulo { get; set; }

        [Display(Name = "Año de Titulación")]
        [Range(1950, 2025, ErrorMessage = "Año inválido")]
        public int? AnioTitulacion { get; set; }

        [Display(Name = "Tiene Maestría")]
        public bool TieneMaestria { get; set; }

        [Display(Name = "Maestría en")]
        public string Maestria { get; set; }

        [Display(Name = "Universidad de Maestría")]
        public string UniversidadMaestria { get; set; }

        [Display(Name = "RNE (Registro Nacional de Especialista)")]
        public string RNE { get; set; }
        #endregion

        #region Datos Laborales
        [Display(Name = "Fecha de Ingreso")]
        [DataType(DataType.Date)]
        public DateTime? FechaIngreso { get; set; }

        [Display(Name = "Tipo de AFP")]
        public string TipoAFP { get; set; }

        [Display(Name = "CUSPP (Código AFP)")]
        public string CUSPP { get; set; }
        #endregion
    }
}