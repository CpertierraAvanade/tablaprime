using ECS.PrimengTable.Models;
using TutorialExample.DTOs;
using TutorialExample.Models;

namespace TutorialExample.Interfaces {
    public interface IUserService {
        TableConfigurationModel GetTableConfiguration();
        (bool success, TablePagedResponseModel data) GetTableData(TableQueryRequestModel inputData);
        (bool success, byte[]? file, string errorMsg) GenerateExcelReport(ExcelExportRequestModel inputData);
        Task<List<ViewDataModel>> GetViews(string username, ViewLoadRequestModel request);
        Task SaveViews(string username, ViewSaveRequestModel request);
    }

    public interface IUserRepository {
        IQueryable<UserTable> GetTableData();
        Task<List<ViewDataModel>> GetViewsAsync(string username, ViewLoadRequestModel request);
        Task SaveViewsAsync(string username, ViewSaveRequestModel request);
    }
}
