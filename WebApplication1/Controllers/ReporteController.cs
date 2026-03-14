using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ReporteController : Controller
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        // Método para obtener reporte por especialidad
        private List<ReporteEspecialidad> ObtenerReporteEspecialidad()
        {
            var lista = new List<ReporteEspecialidad>();

            try
            {
                using (var cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("usp_reporte_especialidad", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var dataReader = cmd.ExecuteReader())
                        {
                            while (dataReader.Read())
                            {
                                lista.Add(new ReporteEspecialidad
                                {
                                    Especialidad = dataReader["Especialidad"]?.ToString() ?? "",
                                    TotalMedicos = Convert.ToInt32(dataReader["TotalMedicos"] ?? 0),
                                    TotalPagado = Convert.ToDecimal(dataReader["TotalPagado"] ?? 0),
                                    PromedioSalario = Convert.ToDecimal(dataReader["PromedioSalario"] ?? 0),
                                    TotalBonosEspecialidad = Convert.ToDecimal(dataReader["TotalBonosEspecialidad"] ?? 0)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log del error (puedes implementar logging aquí)
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerReporteEspecialidad: {ex.Message}");
            }

            return lista;
        }

        // Método para obtener reporte de guardias
        private List<ReporteGuardias> ObtenerReporteGuardias()
        {
            var lista = new List<ReporteGuardias>();

            try
            {
                using (var cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("usp_reporte_guardias", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var dataReader = cmd.ExecuteReader())
                        {
                            while (dataReader.Read())
                            {
                                lista.Add(new ReporteGuardias
                                {
                                    LicenciaMedico = dataReader["LicenciaMedico"]?.ToString() ?? "",
                                    NombreMedico = dataReader["NombreMedico"]?.ToString() ?? "",
                                    BonoGuardia = Convert.ToDecimal(dataReader["BonoGuardia"] ?? 0),
                                    FechaPago = Convert.ToDateTime(dataReader["FechaPago"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerReporteGuardias: {ex.Message}");
            }

            return lista;
        }

        // Método para obtener reporte de deducciones
        private List<ReporteDeducciones> ObtenerReporteDeducciones()
        {
            var lista = new List<ReporteDeducciones>();

            try
            {
                using (var cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("usp_reporte_deducciones", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var dataReader = cmd.ExecuteReader())
                        {
                            while (dataReader.Read())
                            {
                                lista.Add(new ReporteDeducciones
                                {
                                    LicenciaMedico = dataReader["LicenciaMedico"]?.ToString() ?? "",
                                    NombreMedico = dataReader["NombreMedico"]?.ToString() ?? "",
                                    TotalDeducciones = Convert.ToDecimal(dataReader["TotalDeducciones"] ?? 0),
                                    SalarioPromedio = Convert.ToDecimal(dataReader["SalarioPromedio"] ?? 0),
                                    PorcentajeDeduccion = Convert.ToDecimal(dataReader["PorcentajeDeduccion"] ?? 0)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerReporteDeducciones: {ex.Message}");
            }

            return lista;
        }

        // Método para obtener todas las nóminas
        private List<Nomina> ObtenerNominas()
        {
            var lista = new List<Nomina>();

            try
            {
                using (var cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("usp_nomina_listar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var dataReader = cmd.ExecuteReader())
                        {
                            while (dataReader.Read())
                            {
                                lista.Add(new Nomina
                                {
                                    NominaId = Convert.ToInt32(dataReader["NominaId"] ?? 0),
                                    LicenciaMedico = dataReader["LicenciaMedico"]?.ToString() ?? "",
                                    NombreMedico = dataReader["NombreMedico"]?.ToString() ?? "",
                                    Especialidad = dataReader["Especialidad"]?.ToString() ?? "",
                                    FechaPago = Convert.ToDateTime(dataReader["FechaPago"]),
                                    SalarioBase = Convert.ToDecimal(dataReader["SalarioBase"] ?? 0),
                                    HorasExtra = Convert.ToInt32(dataReader["HorasExtra"] ?? 0),
                                    PagoHoraExtra = Convert.ToDecimal(dataReader["PagoHoraExtra"] ?? 0),
                                    BonoGuardia = Convert.ToDecimal(dataReader["BonoGuardia"] ?? 0),
                                    BonoEspecialidad = Convert.ToDecimal(dataReader["BonoEspecialidad"] ?? 0),
                                    Deducciones = Convert.ToDecimal(dataReader["Deducciones"] ?? 0),
                                    TotalPagar = Convert.ToDecimal(dataReader["TotalPagar"] ?? 0)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerNominas: {ex.Message}");
            }

            return lista;
        }

        // GET: Reporte - Vista principal con resumen - CORREGIDO
        public ActionResult Index()
        {
            try
            {
                var nominas = ObtenerNominas() ?? new List<Nomina>();
                var reporteEspecialidad = ObtenerReporteEspecialidad() ?? new List<ReporteEspecialidad>();

                // Calcular estadísticas de manera segura
                ViewBag.TotalNominas = nominas.Count;
                ViewBag.TotalMedicos = reporteEspecialidad.Sum(r => r.TotalMedicos);
                ViewBag.TotalPagado = nominas.Sum(n => n.TotalPagar);
                ViewBag.PromedioSalario = nominas.Any() ? nominas.Average(n => n.SalarioBase) : 0;

                // Estadísticas adicionales
                ViewBag.TotalHorasExtra = nominas.Sum(n => n.HorasExtra);
                ViewBag.TotalBonos = nominas.Sum(n => n.BonoGuardia + n.BonoEspecialidad);
                ViewBag.TotalDeducciones = nominas.Sum(n => n.Deducciones);

                return View(nominas);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar los reportes: {ex.Message}";
                return View(new List<Nomina>());
            }
        }

        // Reporte general de nóminas
        public ActionResult NominasGeneral()
        {
            try
            {
                var nominas = ObtenerNominas() ?? new List<Nomina>();

                ViewBag.TotalRegistros = nominas.Count;
                ViewBag.TotalPagado = nominas.Sum(n => n.TotalPagar);
                ViewBag.PromedioSalario = nominas.Any() ? nominas.Average(n => n.SalarioBase) : 0;

                return View(nominas);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar las nóminas: {ex.Message}";
                return View(new List<Nomina>());
            }
        }

        // Reporte por especialidad
        public ActionResult Especialidad()
        {
            try
            {
                var reporte = ObtenerReporteEspecialidad() ?? new List<ReporteEspecialidad>();

                // Debug: Agregar logging
                System.Diagnostics.Debug.WriteLine($"Registros encontrados: {reporte.Count}");
                foreach (var item in reporte)
                {
                    System.Diagnostics.Debug.WriteLine($"Especialidad: {item.Especialidad}, Médicos: {item.TotalMedicos}");
                }

                ViewBag.TotalEspecialidades = reporte.Count;
                ViewBag.TotalGeneralPagado = reporte.Sum(r => r.TotalPagado);

                return View(reporte);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar el reporte por especialidad: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Error completo: {ex.ToString()}");
                return View(new List<ReporteEspecialidad>());
            }
        }

        // Reporte de guardias
        public ActionResult Guardias()
        {
            try
            {
                var reporte = ObtenerReporteGuardias() ?? new List<ReporteGuardias>();

                ViewBag.TotalGuardias = reporte.Count;
                ViewBag.TotalBonosGuardia = reporte.Sum(r => r.BonoGuardia);

                return View(reporte);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar el reporte de guardias: {ex.Message}";
                return View(new List<ReporteGuardias>());
            }
        }

        // Reporte de deducciones
        public ActionResult Deducciones()
        {
            try
            {
                var reporte = ObtenerReporteDeducciones() ?? new List<ReporteDeducciones>();

                ViewBag.TotalMedicosConDeducciones = reporte.Count;
                ViewBag.TotalDeducciones = reporte.Sum(r => r.TotalDeducciones);

                return View(reporte);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar el reporte de deducciones: {ex.Message}";
                return View(new List<ReporteDeducciones>());
            }
        }

        // Reporte detallado por médico específico
        public ActionResult PorMedico(string licencia = "")
        {
            try
            {
                var nominas = ObtenerNominas() ?? new List<Nomina>();

                if (!string.IsNullOrEmpty(licencia))
                {
                    nominas = nominas.Where(n => n.LicenciaMedico == licencia).ToList();
                    ViewBag.LicenciaSeleccionada = licencia;

                    if (nominas.Any())
                    {
                        ViewBag.NombreMedico = nominas.First().NombreMedico;
                        ViewBag.EspecialidadMedico = nominas.First().Especialidad;
                    }
                }

                // Obtener lista de médicos únicos para el filtro
                var todasLasNominas = ObtenerNominas() ?? new List<Nomina>();
                ViewBag.ListaMedicos = todasLasNominas
                    .GroupBy(n => n.LicenciaMedico)
                    .Select(g => new SelectListItem
                    {
                        Value = g.Key,
                        Text = $"{g.First().NombreMedico} ({g.Key})",
                        Selected = g.Key == licencia
                    })
                    .OrderBy(item => item.Text)
                    .ToList();

                ViewBag.TotalPagadoMedico = nominas.Sum(n => n.TotalPagar);
                ViewBag.TotalNominasMedico = nominas.Count;

                return View(nominas);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar el reporte por médico: {ex.Message}";
                ViewBag.ListaMedicos = new List<SelectListItem>();
                return View(new List<Nomina>());
            }
        }
    }
}