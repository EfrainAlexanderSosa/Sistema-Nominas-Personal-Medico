using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using System.Net;

namespace WebApplication1.Controllers
{
    public class MedicoController : Controller
    {
        // ACTUALIZADO: Método para obtener todos los médicos con nuevos campos
        IEnumerable<Medico> ObtenerMedicos()
        {
            var listaMedicos = new List<Medico>();

            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                using (var cmd = new SqlCommand("usp_medico_listar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var dataReader = cmd.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            listaMedicos.Add(new Medico
                            {
                                Licencia = dataReader["Licencia"].ToString(),
                                Nombres = dataReader["Nombres"].ToString(),
                                Apellidos = dataReader["Apellidos"].ToString(),
                                Especialidad = dataReader["Especialidad"].ToString(),
                                AniosExperiencia = Convert.ToInt32(dataReader["AniosExperiencia"]),
                                Hospital = dataReader["Hospital"].ToString(),
                                // NUEVOS CAMPOS - Documentación Profesional
                                TituloProfesional = dataReader["TituloProfesional"]?.ToString(),
                                UniversidadTitulo = dataReader["UniversidadTitulo"]?.ToString(),
                                AnioTitulacion = dataReader["AnioTitulacion"] != DBNull.Value
                                    ? Convert.ToInt32(dataReader["AnioTitulacion"]) : (int?)null,
                                TieneMaestria = dataReader["TieneMaestria"] != DBNull.Value
                                    ? Convert.ToBoolean(dataReader["TieneMaestria"]) : false,
                                Maestria = dataReader["Maestria"]?.ToString(),
                                UniversidadMaestria = dataReader["UniversidadMaestria"]?.ToString(),
                                RNE = dataReader["RNE"]?.ToString(),
                                // NUEVOS CAMPOS - Datos Laborales
                                FechaIngreso = dataReader["FechaIngreso"] != DBNull.Value
                                    ? Convert.ToDateTime(dataReader["FechaIngreso"]) : (DateTime?)null,
                                TipoAFP = dataReader["TipoAFP"]?.ToString(),
                                CUSPP = dataReader["CUSPP"]?.ToString()
                            });
                        }
                    }
                }
            }
            return listaMedicos;
        }

        // ACTUALIZADO: Método para buscar un médico con nuevos campos
        Medico BuscarMedico(string licencia)
        {
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                using (var cmd = new SqlCommand("usp_medico_buscar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Licencia", licencia);

                    using (var dataReader = cmd.ExecuteReader())
                    {
                        if (dataReader.Read())
                        {
                            return new Medico
                            {
                                Licencia = dataReader["Licencia"].ToString(),
                                Nombres = dataReader["Nombres"].ToString(),
                                Apellidos = dataReader["Apellidos"].ToString(),
                                Especialidad = dataReader["Especialidad"].ToString(),
                                AniosExperiencia = Convert.ToInt32(dataReader["AniosExperiencia"]),
                                Hospital = dataReader["Hospital"].ToString(),
                                // NUEVOS CAMPOS
                                TituloProfesional = dataReader["TituloProfesional"]?.ToString(),
                                UniversidadTitulo = dataReader["UniversidadTitulo"]?.ToString(),
                                AnioTitulacion = dataReader["AnioTitulacion"] != DBNull.Value
                                    ? Convert.ToInt32(dataReader["AnioTitulacion"]) : (int?)null,
                                TieneMaestria = dataReader["TieneMaestria"] != DBNull.Value
                                    ? Convert.ToBoolean(dataReader["TieneMaestria"]) : false,
                                Maestria = dataReader["Maestria"]?.ToString(),
                                UniversidadMaestria = dataReader["UniversidadMaestria"]?.ToString(),
                                RNE = dataReader["RNE"]?.ToString(),
                                FechaIngreso = dataReader["FechaIngreso"] != DBNull.Value
                                    ? Convert.ToDateTime(dataReader["FechaIngreso"]) : (DateTime?)null,
                                TipoAFP = dataReader["TipoAFP"]?.ToString(),
                                CUSPP = dataReader["CUSPP"]?.ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        // ACTUALIZADO: Método para agregar un médico con nuevos campos
        string AgregarMedico(Medico medico)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("usp_medico_agregar", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Campos básicos
                    cmd.Parameters.AddWithValue("@Licencia", medico.Licencia ?? "");
                    cmd.Parameters.AddWithValue("@Nombres", medico.Nombres ?? "");
                    cmd.Parameters.AddWithValue("@Apellidos", medico.Apellidos ?? "");
                    cmd.Parameters.AddWithValue("@Especialidad", medico.Especialidad ?? "");
                    cmd.Parameters.AddWithValue("@AniosExperiencia", medico.AniosExperiencia);
                    cmd.Parameters.AddWithValue("@Hospital", medico.Hospital ?? "");

                    // NUEVOS CAMPOS - Documentación Profesional
                    cmd.Parameters.AddWithValue("@TituloProfesional",
                        string.IsNullOrEmpty(medico.TituloProfesional) ? DBNull.Value : (object)medico.TituloProfesional);
                    cmd.Parameters.AddWithValue("@UniversidadTitulo",
                        string.IsNullOrEmpty(medico.UniversidadTitulo) ? DBNull.Value : (object)medico.UniversidadTitulo);
                    cmd.Parameters.AddWithValue("@AnioTitulacion",
                        medico.AnioTitulacion.HasValue ? (object)medico.AnioTitulacion.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@TieneMaestria", medico.TieneMaestria);
                    cmd.Parameters.AddWithValue("@Maestria",
                        string.IsNullOrEmpty(medico.Maestria) ? DBNull.Value : (object)medico.Maestria);
                    cmd.Parameters.AddWithValue("@UniversidadMaestria",
                        string.IsNullOrEmpty(medico.UniversidadMaestria) ? DBNull.Value : (object)medico.UniversidadMaestria);
                    cmd.Parameters.AddWithValue("@RNE",
                        string.IsNullOrEmpty(medico.RNE) ? DBNull.Value : (object)medico.RNE);

                    // NUEVOS CAMPOS - Datos Laborales
                    cmd.Parameters.AddWithValue("@FechaIngreso",
                        medico.FechaIngreso.HasValue ? (object)medico.FechaIngreso.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@TipoAFP",
                        string.IsNullOrEmpty(medico.TipoAFP) ? DBNull.Value : (object)medico.TipoAFP);
                    cmd.Parameters.AddWithValue("@CUSPP",
                        string.IsNullOrEmpty(medico.CUSPP) ? DBNull.Value : (object)medico.CUSPP);

                    cmd.ExecuteNonQuery();
                    mensaje = "Médico registrado exitosamente.";
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    mensaje = "Error: Ya existe un médico con esa licencia.";
                }
                else
                {
                    mensaje = "Error en la base de datos: " + ex.Message;
                }
            }
            catch (Exception ex)
            {
                mensaje = "Error: " + ex.Message;
            }
            return mensaje;
        }

        // ACTUALIZADO: Método para actualizar un médico con nuevos campos
        string ActualizarMedico(Medico medico)
        {
            try
            {
                using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("usp_medico_actualizar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Campos básicos
                        cmd.Parameters.AddWithValue("@Licencia", medico.Licencia ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Nombres", medico.Nombres ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Apellidos", medico.Apellidos ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Especialidad", medico.Especialidad ?? string.Empty);
                        cmd.Parameters.AddWithValue("@AniosExperiencia", medico.AniosExperiencia);
                        cmd.Parameters.AddWithValue("@Hospital", medico.Hospital ?? string.Empty);

                        // NUEVOS CAMPOS
                        cmd.Parameters.AddWithValue("@TituloProfesional",
                            string.IsNullOrEmpty(medico.TituloProfesional) ? DBNull.Value : (object)medico.TituloProfesional);
                        cmd.Parameters.AddWithValue("@UniversidadTitulo",
                            string.IsNullOrEmpty(medico.UniversidadTitulo) ? DBNull.Value : (object)medico.UniversidadTitulo);
                        cmd.Parameters.AddWithValue("@AnioTitulacion",
                            medico.AnioTitulacion.HasValue ? (object)medico.AnioTitulacion.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@TieneMaestria", medico.TieneMaestria);
                        cmd.Parameters.AddWithValue("@Maestria",
                            string.IsNullOrEmpty(medico.Maestria) ? DBNull.Value : (object)medico.Maestria);
                        cmd.Parameters.AddWithValue("@UniversidadMaestria",
                            string.IsNullOrEmpty(medico.UniversidadMaestria) ? DBNull.Value : (object)medico.UniversidadMaestria);
                        cmd.Parameters.AddWithValue("@RNE",
                            string.IsNullOrEmpty(medico.RNE) ? DBNull.Value : (object)medico.RNE);
                        cmd.Parameters.AddWithValue("@FechaIngreso",
                            medico.FechaIngreso.HasValue ? (object)medico.FechaIngreso.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@TipoAFP",
                            string.IsNullOrEmpty(medico.TipoAFP) ? DBNull.Value : (object)medico.TipoAFP);
                        cmd.Parameters.AddWithValue("@CUSPP",
                            string.IsNullOrEmpty(medico.CUSPP) ? DBNull.Value : (object)medico.CUSPP);

                        cmd.ExecuteNonQuery();
                        return "Médico actualizado exitosamente.";
                    }
                }
            }
            catch (SqlException ex)
            {
                return $"Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        // Método para eliminar un médico (sin cambios)
        string EliminarMedico(string licencia)
        {
            try
            {
                using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM tb_medico WHERE Licencia = @Licencia", cn))
                    {
                        cmd.Parameters.AddWithValue("@Licencia", licencia);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0 ? "Médico eliminado exitosamente." : "No se encontró el médico.";
                    }
                }
            }
            catch (SqlException ex)
            {
                return $"Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        // GET: Medico/Listar
        public ActionResult Listar()
        {
            try
            {
                var listaMedicos = ObtenerMedicos();
                ViewBag.contador = listaMedicos.Count();
                return View(listaMedicos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al cargar los médicos: {ex.Message}";
                return View(new List<Medico>());
            }
        }

        // GET: Medico/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View(new Medico());
        }

        // POST: Medico/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Medico medico)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var medicoExistente = BuscarMedico(medico.Licencia);
                    if (medicoExistente != null)
                    {
                        ViewBag.mensaje = "Error: Ya existe un médico con esa licencia.";
                        return View(medico);
                    }

                    ViewBag.mensaje = AgregarMedico(medico);

                    if (ViewBag.mensaje.ToString().Contains("exitosamente"))
                    {
                        ViewBag.mensaje = "Médico registrado exitosamente.";
                        return View(new Medico());
                    }
                }
                else
                {
                    ViewBag.mensaje = "Por favor, complete todos los campos correctamente.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = "Error: " + ex.Message;
            }
            return View(medico);
        }

        // GET: Medico/Edit/{licencia}
        public ActionResult Edit(string licencia)
        {
            if (string.IsNullOrEmpty(licencia))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Licencia no proporcionada");
            }

            try
            {
                var medico = BuscarMedico(licencia);
                if (medico == null)
                {
                    return HttpNotFound("Médico no encontrado");
                }
                return View(medico);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al buscar el médico: {ex.Message}";
                return RedirectToAction("Listar");
            }
        }

        // POST: Medico/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Medico medico)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var mensaje = ActualizarMedico(medico);
                    ViewBag.mensaje = mensaje;

                    if (mensaje.Contains("exitosamente"))
                    {
                        return RedirectToAction("Listar");
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = $"Error: {ex.Message}";
            }
            return View(medico);
        }

        // GET: Medico/Details/{licencia}
        public ActionResult Details(string licencia)
        {
            if (string.IsNullOrEmpty(licencia))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Licencia no proporcionada");
            }

            try
            {
                var medico = BuscarMedico(licencia);
                if (medico == null)
                {
                    return HttpNotFound("Médico no encontrado");
                }
                return View(medico);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al buscar el médico: {ex.Message}";
                return RedirectToAction("Listar");
            }
        }

        // GET: Medico/Delete/{licencia}
        public ActionResult Delete(string licencia)
        {
            if (string.IsNullOrEmpty(licencia))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Licencia no proporcionada");
            }

            try
            {
                var medico = BuscarMedico(licencia);
                if (medico == null)
                {
                    return HttpNotFound("Médico no encontrado");
                }
                return View(medico);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al buscar el médico: {ex.Message}";
                return RedirectToAction("Listar");
            }
        }

        // POST: Medico/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string licencia)
        {
            try
            {
                var mensaje = EliminarMedico(licencia);
                ViewBag.mensaje = mensaje;
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = $"Error: {ex.Message}";
            }
            return RedirectToAction("Listar");
        }
    }
}