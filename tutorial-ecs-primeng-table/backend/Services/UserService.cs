using ECS.PrimengTable.Enums;
using ECS.PrimengTable.Models;
using ECS.PrimengTable.Services;
using TutorialExample.DTOs;
using TutorialExample.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace TutorialExample.Services {
    public class UserService : IUserService {
        private readonly IUserRepository _repo;

        // Orden por defecto (cuando el usuario no ha aplicado ningún orden).
        private readonly List<string> columnsToOrderByDefault = ["Username"];
        private readonly List<ColumnSort> columnsToOrderByOrderDefault = [ColumnSort.Ascending];

        // Método que mapea la función SQL FormatDateWithCulture.
        // Permite la búsqueda global sobre columnas de tipo fecha.
        private static readonly MethodInfo stringDateFormatMethod =
            typeof(TutorialDbFunctions).GetMethod(
                nameof(TutorialDbFunctions.FormatDateWithCulture),
                [typeof(DateTime), typeof(string), typeof(string), typeof(string)]
            )!;

        public UserService(IUserRepository repository) {
            _repo = repository;
        }

        /// <summary>
        /// Genera la configuración de la tabla a partir del DTO decorado
        /// con [ColumnAttributes].
        /// </summary>
        public TableConfigurationModel GetTableConfiguration() {
            return EcsPrimengTableService.GetTableConfiguration<UserDto>();
        }

        /// <summary>
        /// Aplica filtros, orden, paginación y proyección de columnas
        /// sobre la query base.
        /// </summary>
        public (bool success, TablePagedResponseModel data) GetTableData(TableQueryRequestModel inputData) {
            // SIEMPRE valida el tamaño de página y las columnas antes de consultar.
            if (!EcsPrimengTableService.ValidateItemsPerPageAndCols(inputData.PageSize, inputData.Columns)) {
                return (false, null!);
            }
            return (true, EcsPrimengTableService.PerformDynamicQuery(
                inputData,
                GetBaseQuery(),
                stringDateFormatMethod,
                columnsToOrderByDefault,
                columnsToOrderByOrderDefault
            ));
        }

        /// <summary>
        /// Exporta los datos a Excel aplicando las mismas reglas de la tabla.
        /// </summary>
        public (bool success, byte[]? file, string errorMsg) GenerateExcelReport(ExcelExportRequestModel inputData) {
            return EcsPrimengTableService.GenerateExcelReport(
                inputData,
                GetBaseQuery(),
                stringDateFormatMethod,
                columnsToOrderByDefault,
                columnsToOrderByOrderDefault
            );
        }

        /// <summary>
        /// Obtiene las vistas guardadas de la tabla para un usuario.
        /// </summary>
        public async Task<List<ViewDataModel>> GetViews(string username, ViewLoadRequestModel request) {
            return await _repo.GetViewsAsync(username, request);
        }

        /// <summary>
        /// Guarda las vistas de la tabla para un usuario.
        /// </summary>
        public async Task SaveViews(string username, ViewSaveRequestModel request) {
            await _repo.SaveViewsAsync(username, request);
        }

        /// <summary>
        /// Query base reutilizada por la tabla y por la exportación a Excel.
        /// </summary>
        private IQueryable<UserDto> GetBaseQuery() {
            return _repo.GetTableData()
                .Select(u => new UserDto {
                    RowID = u.Id,
                    CanBeDeleted = u.CanBeDeleted,
                    Username = u.Username,
                    Age = u.Age,
                    Status = u.Status,
                    Vip = u.Vip,
                    Birthdate = u.Birthdate
                });
        }
    }
}
