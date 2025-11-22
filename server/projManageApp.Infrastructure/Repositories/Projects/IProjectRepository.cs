using projManageApp.Core.Models;

namespace projManageApp.Infrastructure.Repositories.Projects
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int projectId);
        Task<Project> AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);

        Task<IEnumerable<Project>> GetProjectsByClientIdAsync(int clientId);
    }
}
