using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class NominaController : Controller
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        // ACTUALIZADO: Obtener todas las nóminas con nuevos campos
        IEnumerable<Nomina> ObtenerNominas()
        {
            var listaNominas = new List<Nomina>();

            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("usp_nomina_listar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listaNominas.Add(new Nomina()
                            {
                                NominaId = Convert.ToInt32(dr["NominaId"]),
                                LicenciaMedico = dr["LicenciaMedico"].ToString(),
                                NombreMedico = dr["NombreMedico"].ToString(),
                                Especialidad = dr["Especialidad"].ToString(),
                                FechaPago = Convert.ToDateTime(dr["FechaPago"]),
                                SalarioBase = Convert.ToDecimal(dr["SalarioBase"]),
                                HorasExtra = Convert.ToInt32(dr["HorasExtra"]),
                                PagoHoraExtra = Convert.ToDecimal(dr["PagoHoraExtra"]),
                                BonoGuardia = Convert.ToDecimal(dr["BonoGuardia"]),
                                BonoEspecialidad = Convert.ToDecimal(dr["BonoEspecialidad"]),
                                // NUEVOS CAMPOS (manejar DBNull)
                                CTS = dr["CTS"] != DBNull.Value ? Convert.ToDecimal(dr["CTS"]) : 0m,
                                VacacionesPagadas = dr["VacacionesPagadas"] != DBNull.Value ? Convert.ToDecimal(dr["VacacionesPagadas"]) : 0m,
                                Deducciones = dr["Deducciones"] != DBNull.Value ? Convert.ToDecimal(dr["Deducciones"]) : 0m,
                                AporteAFP = dr["AporteAFP"] != DBNull.Value ? Convert.ToDecimal(dr["AporteAFP"]) : 0m,
                                ComisionAFP = dr["ComisionAFP"] != DBNull.Value ? Convert.ToDecimal(dr["ComisionAFP"]) : 0m,
                                SeguroAFP = dr["SeguroAFP"] != DBNull.Value ? Convert.ToDecimal(dr["SeguroAFP"]) : 0m,
                                Observaciones = dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : null,
                                TotalPagar = dr["TotalPagar"] != DBNull.Value ? Convert.ToDecimal(dr["TotalPagar"]) : 0m
                            });
                        }
                    }
                }
            }
            return listaNominas;
        }

        // Obtener médicos para dropdown
        IEnumerable<Medico> ObtenerMedicos()
        {
            var listaMedicos = new List<Medico>();

            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("usp_medico_listar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listaMedicos.Add(new Medico()
                            {
                                Licencia = dr["Licencia"].ToString(),
                                Nombres = dr["Nombres"].ToString(),
                                Apellidos = dr["Apellidos"].ToString(),
                                Especialidad = dr["Especialidad"].ToString(),
                                AniosExperiencia = dr["AniosExperiencia"] != DBNull.Value ? Convert.ToInt32(dr["AniosExperiencia"]) : 0,
                                Hospital = dr["Hospital"]?.ToString(),
                                TipoAFP = dr["TipoAFP"]?.ToString(),
                                FechaIngreso = dr["FechaIngreso"] != DBNull.Value ? Convert.ToDateTime(dr["FechaIngreso"]) : (DateTime?)null
                            });
                        }
                    }
                }
            }
            return listaMedicos;
        }

        // ACTUALIZADO: Buscar nómina con nuevos campos
        Nomina BuscarNomina(int nominaId)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("usp_nomina_buscar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NominaId", nominaId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            var nomina = new Nomina()
                            {
                                NominaId = Convert.ToInt32(dr["NominaId"]),
                                LicenciaMedico = dr["LicenciaMedico"].ToString(),
                                NombreMedico = dr["NombreMedico"].ToString(),
                                Especialidad = dr["Especialidad"].ToString(),
                                FechaPago = Convert.ToDateTime(dr["FechaPago"]),
                                SalarioBase = Convert.ToDecimal(dr["SalarioBase"]),
                                HorasExtra = Convert.ToInt32(dr["HorasExtra"]),
                                PagoHoraExtra = Convert.ToDecimal(dr["PagoHoraExtra"]),
                                BonoGuardia = Convert.ToDecimal(dr["BonoGuardia"]),
                                BonoEspecialidad = Convert.ToDecimal(dr["BonoEspecialidad"]),
                                // NUEVOS CAMPOS
                                CTS = dr["CTS"] != DBNull.Value ? Convert.ToDecimal(dr["CTS"]) : 0m,
                                VacacionesPagadas = dr["VacacionesPagadas"] != DBNull.Value ? Convert.ToDecimal(dr["VacacionesPagadas"]) : 0m,
                                Deducciones = dr["Deducciones"] != DBNull.Value ? Convert.ToDecimal(dr["Deducciones"]) : 0m,
                                AporteAFP = dr["AporteAFP"] != DBNull.Value ? Convert.ToDecimal(dr["AporteAFP"]) : 0m,
                                ComisionAFP = dr["ComisionAFP"] != DBNull.Value ? Convert.ToDecimal(dr["ComisionAFP"]) : 0m,
                                SeguroAFP = dr["SeguroAFP"] != DBNull.Value ? Convert.ToDecimal(dr["SeguroAFP"]) : 0m,
                                Observaciones = dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : null,
                                TotalPagar = dr["TotalPagar"] != DBNull.Value ? Convert.ToDecimal(dr["TotalPagar"]) : 0m
                            };
                            return nomina;
                        }
                    }
                }
            }
            return null;
        }

        // ACTUALIZADO: Agregar nómina con nuevos campos
        string AgregarNomina(Nomina nomina)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_nomina_agregar_v2", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@LicenciaMedico", nomina.LicenciaMedico);
                        cmd.Parameters.AddWithValue("@FechaPago", nomina.FechaPago);
                        cmd.Parameters.AddWithValue("@SalarioBase", nomina.SalarioBase);
                        cmd.Parameters.AddWithValue("@HorasExtra", nomina.HorasExtra);
                        cmd.Parameters.AddWithValue("@PagoHoraExtra", nomina.PagoHoraExtra);
                        cmd.Parameters.AddWithValue("@BonoGuardia", nomina.BonoGuardia);
                        cmd.Parameters.AddWithValue("@BonoEspecialidad", nomina.BonoEspecialidad);

                        // NUEVOS PARÁMETROS
                        cmd.Parameters.AddWithValue("@CTS", nomina.CTS);
                        cmd.Parameters.AddWithValue("@VacacionesPagadas", nomina.VacacionesPagadas);
                        cmd.Parameters.AddWithValue("@Deducciones", nomina.Deducciones);
                        cmd.Parameters.AddWithValue("@CalcularAFPAuto", true); // Cálculo automático
                        cmd.Parameters.AddWithValue("@Observaciones",
                            string.IsNullOrEmpty(nomina.Observaciones) ? DBNull.Value : (object)nomina.Observaciones);

                        // Parámetro de salida
                        SqlParameter outputParam = new SqlParameter("@NominaId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(outputParam);

                        cmd.ExecuteNonQuery();

                        int nominaId = outputParam.Value != DBNull.Value ? Convert.ToInt32(outputParam.Value) : 0;
                        mensaje = $"Nómina registrada exitosamente con ID: {nominaId}";
                    }
                }
            }
            catch (SqlException ex)
            {
                mensaje = "Error: " + ex.Message;
            }
            return mensaje;
        }

        // ACTUALIZADO: Actualizar nómina con nuevos campos
        string ActualizarNomina(Nomina nomina)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_nomina_actualizar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@NominaId", nomina.NominaId);
                        cmd.Parameters.AddWithValue("@LicenciaMedico", nomina.LicenciaMedico);
                        cmd.Parameters.AddWithValue("@FechaPago", nomina.FechaPago);
                        cmd.Parameters.AddWithValue("@SalarioBase", nomina.SalarioBase);
                        cmd.Parameters.AddWithValue("@HorasExtra", nomina.HorasExtra);
                        cmd.Parameters.AddWithValue("@PagoHoraExtra", nomina.PagoHoraExtra);
                        cmd.Parameters.AddWithValue("@BonoGuardia", nomina.BonoGuardia);
                        cmd.Parameters.AddWithValue("@BonoEspecialidad", nomina.BonoEspecialidad);

                        // NUEVOS PARÁMETROS
                        cmd.Parameters.AddWithValue("@CTS", nomina.CTS);
                        cmd.Parameters.AddWithValue("@VacacionesPagadas", nomina.VacacionesPagadas);
                        cmd.Parameters.AddWithValue("@Deducciones", nomina.Deducciones);
                        cmd.Parameters.AddWithValue("@AporteAFP", nomina.AporteAFP);
                        cmd.Parameters.AddWithValue("@ComisionAFP", nomina.ComisionAFP);
                        cmd.Parameters.AddWithValue("@SeguroAFP", nomina.SeguroAFP);
                        cmd.Parameters.AddWithValue("@Observaciones",
                            string.IsNullOrEmpty(nomina.Observaciones) ? DBNull.Value : (object)nomina.Observaciones);

                        cmd.ExecuteNonQuery();
                        mensaje = "Nómina actualizada exitosamente.";
                    }
                }
            }
            catch (SqlException ex)
            {
                mensaje = "Error: " + ex.Message;
            }
            return mensaje;
        }

        // NUEVO: Calcular CTS para un médico
        decimal CalcularCTS(string licenciaMedico, DateTime fechaCalculo)
        {
            decimal montoCalculado = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_calcular_cts", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@LicenciaMedico", licenciaMedico);
                        cmd.Parameters.AddWithValue("@FechaCalculo", fechaCalculo);

                        SqlParameter outputParam = new SqlParameter("@MontoCalculado", SqlDbType.Decimal)
                        {
                            Direction = ParameterDirection.Output,
                            Precision = 10,
                            Scale = 2
                        };
                        cmd.Parameters.Add(outputParam);

                        cmd.ExecuteNonQuery();
                        montoCalculado = outputParam.Value != DBNull.Value ? Convert.ToDecimal(outputParam.Value) : 0m;
                    }
                }
            }
            catch (Exception)
            {
                // opcional: log
            }
            return montoCalculado;
        }

        // GET: Nomina/Index
        public ActionResult Index()
        {
            try
            {
                var listaNominas = ObtenerNominas();
                ViewBag.TotalNominas = listaNominas.Count();
                return View(listaNominas);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View(new List<Nomina>());
            }
        }

        // GET: Nomina/CreateNomina
        public ActionResult CreateNomina()
        {
            try
            {
                var medicos = ObtenerMedicos().ToList();

                if (medicos != null && medicos.Any())
                {
                    // Proyección para mostrar nombre completo y evitar ambigüedad de SelectList
                    var medicosSelect = medicos
                        .Select(m => new
                        {
                            m.Licencia,
                            NombreCompleto = (m.Nombres + " " + m.Apellidos).Trim()
                        })
                        .ToList();

                    ViewBag.Medicos = new SelectList(
                        items: medicosSelect,
                        dataValueField: "Licencia",
                        dataTextField: "NombreCompleto",
                        selectedValue: null // sin seleccionado por defecto
                    );
                }
                else
                {
                    ViewBag.Medicos = new SelectList(new List<Medico>(), "Licencia", "Nombres");
                    ViewBag.Mensaje = "No hay médicos registrados. Por favor, registre médicos primero.";
                }

                return View(new Nomina() { FechaPago = DateTime.Today });
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View(new Nomina());
            }
        }

        // POST: Nomina/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Nomina nomina)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ViewBag.mensaje = AgregarNomina(nomina);

                    if (ViewBag.mensaje.ToString().Contains("exitosamente"))
                    {
                        return RedirectToAction("Index");
                    }
                }

                var medicos = ObtenerMedicos().ToList();
                var medicosSelect = medicos.Select(m => new { m.Licencia, NombreCompleto = (m.Nombres + " " + m.Apellidos).Trim() }).ToList();
                ViewBag.Medicos = new SelectList(medicosSelect, "Licencia", "NombreCompleto", nomina?.LicenciaMedico);

                return View("CreateNomina", nomina);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                var medicos = ObtenerMedicos().ToList();
                var medicosSelect = medicos.Select(m => new { m.Licencia, NombreCompleto = (m.Nombres + " " + m.Apellidos).Trim() }).ToList();
                ViewBag.Medicos = new SelectList(medicosSelect, "Licencia", "NombreCompleto", nomina?.LicenciaMedico);
                return View("CreateNomina", nomina);
            }
        }

        // GET: Nomina/Edit/{id}
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var nomina = BuscarNomina(id.Value);
            if (nomina == null)
            {
                return HttpNotFound();
            }

            var medicos = ObtenerMedicos().ToList();
            var medicosSelect = medicos.Select(m => new { m.Licencia, NombreCompleto = (m.Nombres + " " + m.Apellidos).Trim() }).ToList();
            ViewBag.Medicos = new SelectList(medicosSelect, "Licencia", "NombreCompleto", nomina.LicenciaMedico);

            return View(nomina);
        }

        // POST: Nomina/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Nomina nomina)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ViewBag.mensaje = ActualizarNomina(nomina);
                    return RedirectToAction("Index");
                }

                var medicos = ObtenerMedicos().ToList();
                var medicosSelect = medicos.Select(m => new { m.Licencia, NombreCompleto = (m.Nombres + " " + m.Apellidos).Trim() }).ToList();
                ViewBag.Medicos = new SelectList(medicosSelect, "Licencia", "NombreCompleto", nomina.LicenciaMedico);
                return View(nomina);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                var medicos = ObtenerMedicos().ToList();
                var medicosSelect = medicos.Select(m => new { m.Licencia, NombreCompleto = (m.Nombres + " " + m.Apellidos).Trim() }).ToList();
                ViewBag.Medicos = new SelectList(medicosSelect, "Licencia", "NombreCompleto", nomina.LicenciaMedico);
                return View(nomina);
            }
        }

        // GET: Nomina/Detalles/{id}
        public ActionResult Detalles(int id)
        {
            try
            {
                var nomina = BuscarNomina(id);

                if (nomina == null)
                {
                    return HttpNotFound();
                }

                return View(nomina);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Nomina/Delete/{id}
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var nomina = BuscarNomina(id.Value);
            if (nomina == null)
            {
                return HttpNotFound();
            }

            return View(nomina);
        }

        // POST: Nomina/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM tb_nomina WHERE NominaId = @NominaId", cn))
                    {
                        cmd.Parameters.AddWithValue("@NominaId", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // NUEVO: Acción AJAX para calcular CTS automáticamente
        [HttpPost]
        public JsonResult CalcularCTSAjax(string licenciaMedico)
        {
            try
            {
                if (string.IsNullOrEmpty(licenciaMedico))
                {
                    return Json(new { success = false, message = "Licencia requerida" });
                }

                decimal ctsMonto = CalcularCTS(licenciaMedico, DateTime.Today);
                return Json(new { success = true, monto = ctsMonto });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
