using Microsoft.EntityFrameworkCore;
using ECS.PrimengTable.Models;
using ECS.PrimengTable.Services;
using TutorialExample.Interfaces;
using TutorialExample.Models;

namespace TutorialExample.Repository {
    public class UserRepository : IUserRepository {

        private readonly TutorialDbContext _context;

        public UserRepository(TutorialDbContext context) {
            _context = context;
        }

        /// <summary>
        /// Devuelve la tabla de usuarios sin tracking (mejor rendimiento).
        /// </summary>
        public IQueryable<UserTable> GetTableData() {
            return _context.Users.AsNoTracking();
        }

        /// <summary>
        /// Obtiene las vistas guardadas de una tabla para un usuario.
        /// </summary>
        public async Task<List<ViewDataModel>> GetViewsAsync(string username, ViewLoadRequestModel request) {
            return await EcsPrimengTableService.GetViewsAsync<TableView, string>(
                _context,
                username,
                request.TableViewSaveKey
            );
        }

        /// <summary>
        /// Guarda (o actualiza) las vistas de una tabla para un usuario.
        /// </summary>
        public async Task SaveViewsAsync(string username, ViewSaveRequestModel request) {
            await EcsPrimengTableService.SaveViewsAsync<TableView, string>(
                _context,
                username,
                request.TableViewSaveKey,
                request.Views
            );
        }
    }
}
