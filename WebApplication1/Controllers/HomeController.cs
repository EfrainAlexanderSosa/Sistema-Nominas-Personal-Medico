using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        public ActionResult Index()
        {
            try
            {
                // Obtener estadísticas desde la base de datos
                var estadisticas = ObtenerEstadisticas();
                ViewBag.TotalMedicos = estadisticas.TotalMedicos;
                ViewBag.TotalNominas = estadisticas.TotalNominas;
                ViewBag.TotalPagado = estadisticas.TotalPagado;
                ViewBag.EspecialidadesUnicas = estadisticas.EspecialidadesUnicas;
            }
            catch (Exception ex)
            {
                // En caso de error, mostrar valores por defecto
                ViewBag.TotalMedicos = 0;
                ViewBag.TotalNominas = 0;
                ViewBag.TotalPagado = 0m;
                ViewBag.EspecialidadesUnicas = 0;
                ViewBag.Error = "Error al cargar las estadísticas: " + ex.Message;
            }
            return View();
        }

        private EstadisticasViewModel ObtenerEstadisticas()
        {
            var estadisticas = new EstadisticasViewModel();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Obtener total de médicos
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tb_medico", connection))
                {
                    var result = cmd.ExecuteScalar();
                    estadisticas.TotalMedicos = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }

                // Obtener especialidades únicas
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(DISTINCT Especialidad) FROM tb_medico", connection))
                {
                    var result = cmd.ExecuteScalar();
                    estadisticas.EspecialidadesUnicas = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }

                // Usar la función v2 con los nuevos campos
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        COUNT(*) as TotalNominas,
                        ISNULL(SUM(
                            dbo.fx_calcular_total_pagar_v2(
                                SalarioBase, HorasExtra, PagoHoraExtra, 
                                BonoGuardia, BonoEspecialidad, 
                                CTS, VacacionesPagadas,
                                Deducciones, AporteAFP, ComisionAFP, SeguroAFP
                            )
                        ), 0) as TotalPagado
                    FROM tb_nomina", connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            estadisticas.TotalNominas = !reader.IsDBNull(0) ? reader.GetInt32(0) : 0;
                            estadisticas.TotalPagado = !reader.IsDBNull(1) ? reader.GetDecimal(1) : 0m;
                        }
                    }
                }
            }

            return estadisticas;
        }

        public ActionResult About()
        {
            ViewBag.Message = "Sistema de Gestión Médica - Versión 2025";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Información de Contacto del Sistema";
            return View();
        }
    }

    // Clase auxiliar para las estadísticas
    public class EstadisticasViewModel
    {
        public int TotalMedicos { get; set; }
        public int TotalNominas { get; set; }
        public decimal TotalPagado { get; set; }
        public int EspecialidadesUnicas { get; set; }
    }
}
