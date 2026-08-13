using Microsoft.AspNetCore.Mvc;
using ECS.PrimengTable.Models;
using TutorialExample.Interfaces;

namespace TutorialExample.Controllers {
    /// <summary>
    /// Controlador con los endpoints mínimos que la tabla ECS PrimeNG necesita.
    /// El nombre "User" coincide con las URLs del frontend:
    ///   User/GetTableConfiguration, User/GetTableData, User/GenerateExcel.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase {
        private readonly IUserService _service;

        public UserController(IUserService service) {
            _service = service;
        }

        /// <summary>
        /// Devuelve la configuración de la tabla (columnas, formatos, etc.).
        /// Método GET.
        /// </summary>
        [HttpGet("[action]")]
        public IActionResult GetTableConfiguration() {
            try {
                return Ok(_service.GetTableConfiguration());
            } catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"An unexpected error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Devuelve los datos paginados/filtrados/ordenados.
        /// Método POST: recibe un TableQueryRequestModel en el body.
        /// </summary>
        [HttpPost("[action]")]
        public IActionResult GetTableData([FromBody] TableQueryRequestModel inputData) {
            try {
                (bool success, TablePagedResponseModel data) = _service.GetTableData(inputData);
                if (!success) {
                    return BadRequest("Invalid items per page or columns");
                }
                return Ok(data);
            } catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"An unexpected error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera el archivo Excel y lo devuelve como descarga.
        /// Método POST.
        /// </summary>
        [HttpPost("[action]")]
        public IActionResult GenerateExcel([FromBody] ExcelExportRequestModel inputData) {
            try {
                (bool success, byte[]? file, string errorMsg) = _service.GenerateExcelReport(inputData);
                if (!success) {
                    return BadRequest(errorMsg);
                }
                return File(file!,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    inputData.Filename);
            } catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"An unexpected error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene las vistas guardadas de la tabla para un usuario.
        /// Método POST. Requiere activar vistas en base de datos en el frontend.
        /// </summary>
        [HttpPost("[action]")]
        public async Task<IActionResult> GetViews([FromBody] ViewLoadRequestModel request) {
            try {
                // TODO: obtener el usuario real del token JWT en producción.
                string username = "user@example.com";
                return Ok(await _service.GetViews(username, request));
            } catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"An unexpected error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Guarda las vistas de la tabla para un usuario.
        /// Método POST. Requiere activar vistas en base de datos en el frontend.
        /// </summary>
        [HttpPost("[action]")]
        public async Task<IActionResult> SaveViews([FromBody] ViewSaveRequestModel request) {
            try {
                // TODO: obtener el usuario real del token JWT en producción.
                string username = "user@example.com";
                await _service.SaveViews(username, request);
                return Ok("Views saved OK");
            } catch (Exception ex) {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
