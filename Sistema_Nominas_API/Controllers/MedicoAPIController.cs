using Microsoft.AspNetCore.Mvc;
using Sistema_Nominas_API.Data;
using Sistema_Nominas_API.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Sistema_Nominas_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoAPIController : ControllerBase
    {
        private readonly SqlHelper _db;

        public MedicoAPIController(SqlHelper db)
        {
            _db = db;
        }

        // GET: api/MedicoAPI
        [HttpGet]
        public ActionResult<IEnumerable<Medico>> GetMedicos()
        {
            try
            {
                DataTable dt = _db.ExecuteQuery("usp_medico_listar");
                List<Medico> medicos = new List<Medico>();

                foreach (DataRow row in dt.Rows)
                {
                    medicos.Add(new Medico
                    {
                        Licencia = row["Licencia"].ToString(),
                        Nombres = row["Nombres"].ToString(),
                        Apellidos = row["Apellidos"].ToString(),
                        Especialidad = row["Especialidad"].ToString(),
                        AniosExperiencia = Convert.ToInt32(row["AniosExperiencia"]),
                        Hospital = row["Hospital"] != DBNull.Value ? row["Hospital"].ToString() : null,
                        TituloProfesional = row["TituloProfesional"] != DBNull.Value ? row["TituloProfesional"].ToString() : null,
                        UniversidadTitulo = row["UniversidadTitulo"] != DBNull.Value ? row["UniversidadTitulo"].ToString() : null,
                        AnioTitulacion = row["AnioTitulacion"] != DBNull.Value ? Convert.ToInt32(row["AnioTitulacion"]) : (int?)null,
                        TieneMaestria = row["TieneMaestria"] != DBNull.Value && Convert.ToBoolean(row["TieneMaestria"]),
                        Maestria = row["Maestria"] != DBNull.Value ? row["Maestria"].ToString() : null,
                        UniversidadMaestria = row["UniversidadMaestria"] != DBNull.Value ? row["UniversidadMaestria"].ToString() : null,
                        RNE = row["RNE"] != DBNull.Value ? row["RNE"].ToString() : null,
                        FechaIngreso = row["FechaIngreso"] != DBNull.Value ? Convert.ToDateTime(row["FechaIngreso"]) : (DateTime?)null,
                        TipoAFP = row["TipoAFP"] != DBNull.Value ? row["TipoAFP"].ToString() : null,
                        CUSPP = row["CUSPP"] != DBNull.Value ? row["CUSPP"].ToString() : null
                    });
                }

                return Ok(medicos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener médicos", error = ex.Message });
            }
        }

        // GET: api/MedicoAPI/345678
        [HttpGet("{licencia}")]
        public ActionResult<Medico> GetMedico(string licencia)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Licencia", licencia)
                };

                DataTable dt = _db.ExecuteQuery("usp_medico_buscar", parameters);

                if (dt.Rows.Count == 0)
                    return NotFound(new { message = "Médico no encontrado" });

                DataRow row = dt.Rows[0];
                Medico medico = new Medico
                {
                    Licencia = row["Licencia"].ToString(),
                    Nombres = row["Nombres"].ToString(),
                    Apellidos = row["Apellidos"].ToString(),
                    Especialidad = row["Especialidad"].ToString(),
                    AniosExperiencia = Convert.ToInt32(row["AniosExperiencia"]),
                    Hospital = row["Hospital"] != DBNull.Value ? row["Hospital"].ToString() : null,
                    TituloProfesional = row["TituloProfesional"] != DBNull.Value ? row["TituloProfesional"].ToString() : null,
                    UniversidadTitulo = row["UniversidadTitulo"] != DBNull.Value ? row["UniversidadTitulo"].ToString() : null,
                    AnioTitulacion = row["AnioTitulacion"] != DBNull.Value ? Convert.ToInt32(row["AnioTitulacion"]) : (int?)null,
                    TieneMaestria = row["TieneMaestria"] != DBNull.Value && Convert.ToBoolean(row["TieneMaestria"]),
                    Maestria = row["Maestria"] != DBNull.Value ? row["Maestria"].ToString() : null,
                    UniversidadMaestria = row["UniversidadMaestria"] != DBNull.Value ? row["UniversidadMaestria"].ToString() : null,
                    RNE = row["RNE"] != DBNull.Value ? row["RNE"].ToString() : null,
                    FechaIngreso = row["FechaIngreso"] != DBNull.Value ? Convert.ToDateTime(row["FechaIngreso"]) : (DateTime?)null,
                    TipoAFP = row["TipoAFP"] != DBNull.Value ? row["TipoAFP"].ToString() : null,
                    CUSPP = row["CUSPP"] != DBNull.Value ? row["CUSPP"].ToString() : null
                };

                return Ok(medico);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al buscar médico", error = ex.Message });
            }
        }

        // POST: api/MedicoAPI
        [HttpPost]
        public ActionResult<Medico> PostMedico([FromBody] Medico medico)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Licencia", medico.Licencia),
                    new SqlParameter("@Nombres", medico.Nombres),
                    new SqlParameter("@Apellidos", medico.Apellidos),
                    new SqlParameter("@Especialidad", medico.Especialidad),
                    new SqlParameter("@AniosExperiencia", medico.AniosExperiencia),
                    new SqlParameter("@Hospital", (object)medico.Hospital ?? DBNull.Value),
                    new SqlParameter("@TituloProfesional", (object)medico.TituloProfesional ?? DBNull.Value),
                    new SqlParameter("@UniversidadTitulo", (object)medico.UniversidadTitulo ?? DBNull.Value),
                    new SqlParameter("@AnioTitulacion", (object)medico.AnioTitulacion ?? DBNull.Value),
                    new SqlParameter("@TieneMaestria", medico.TieneMaestria),
                    new SqlParameter("@Maestria", (object)medico.Maestria ?? DBNull.Value),
                    new SqlParameter("@UniversidadMaestria", (object)medico.UniversidadMaestria ?? DBNull.Value),
                    new SqlParameter("@RNE", (object)medico.RNE ?? DBNull.Value),
                    new SqlParameter("@FechaIngreso", (object)medico.FechaIngreso ?? DBNull.Value),
                    new SqlParameter("@TipoAFP", (object)medico.TipoAFP ?? DBNull.Value),
                    new SqlParameter("@CUSPP", (object)medico.CUSPP ?? DBNull.Value)
                };

                _db.ExecuteNonQuery("usp_medico_agregar", parameters);

                return CreatedAtAction(nameof(GetMedico), new { licencia = medico.Licencia }, medico);
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = "Error al crear médico", error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno", error = ex.Message });
            }
        }

        // PUT: api/MedicoAPI/345678
        [HttpPut("{licencia}")]
        public IActionResult PutMedico(string licencia, [FromBody] Medico medico)
        {
            if (licencia != medico.Licencia)
                return BadRequest(new { message = "La licencia no coincide" });

            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Licencia", medico.Licencia),
                    new SqlParameter("@Nombres", medico.Nombres),
                    new SqlParameter("@Apellidos", medico.Apellidos),
                    new SqlParameter("@Especialidad", medico.Especialidad),
                    new SqlParameter("@AniosExperiencia", medico.AniosExperiencia),
                    new SqlParameter("@Hospital", (object)medico.Hospital ?? DBNull.Value),
                    new SqlParameter("@TituloProfesional", (object)medico.TituloProfesional ?? DBNull.Value),
                    new SqlParameter("@UniversidadTitulo", (object)medico.UniversidadTitulo ?? DBNull.Value),
                    new SqlParameter("@AnioTitulacion", (object)medico.AnioTitulacion ?? DBNull.Value),
                    new SqlParameter("@TieneMaestria", medico.TieneMaestria),
                    new SqlParameter("@Maestria", (object)medico.Maestria ?? DBNull.Value),
                    new SqlParameter("@UniversidadMaestria", (object)medico.UniversidadMaestria ?? DBNull.Value),
                    new SqlParameter("@RNE", (object)medico.RNE ?? DBNull.Value),
                    new SqlParameter("@FechaIngreso", (object)medico.FechaIngreso ?? DBNull.Value),
                    new SqlParameter("@TipoAFP", (object)medico.TipoAFP ?? DBNull.Value),
                    new SqlParameter("@CUSPP", (object)medico.CUSPP ?? DBNull.Value)
                };

                int rowsAffected = _db.ExecuteNonQuery("usp_medico_actualizar", parameters);

                if (rowsAffected == 0)
                    return NotFound(new { message = "Médico no encontrado" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar médico", error = ex.Message });
            }
        }

        // DELETE: api/MedicoAPI/345678
        [HttpDelete("{licencia}")]
        public IActionResult DeleteMedico(string licencia)
        {
            try
            {
                // Nota: Necesitarás crear este procedimiento almacenado
                SqlParameter[] parameters = {
                    new SqlParameter("@Licencia", licencia)
                };

                int rowsAffected = _db.ExecuteNonQuery("usp_medico_eliminar", parameters);

                if (rowsAffected == 0)
                    return NotFound(new { message = "Médico no encontrado" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar médico", error = ex.Message });
            }
        }
    }
}