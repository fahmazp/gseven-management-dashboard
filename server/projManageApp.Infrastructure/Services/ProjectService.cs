using projManageApp.Core.Interfaces;
using projManageApp.Core.Models;
using projManageApp.Infrastructure.Repositories.Projects;

namespace projManageApp.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepo;

        public ProjectService(IProjectRepository projectRepo)
        {
            _projectRepo = projectRepo;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _projectRepo.GetAllAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _projectRepo.GetByIdAsync(id);
        }

        public async Task<Project> CreateProjectAsync(Project project)
        {
            project.CreatedAt = DateTime.UtcNow;
            return await _projectRepo.AddAsync(project);
        }

        public async Task<bool> UpdateProjectAsync(int id, Project updated)
        {
            var existing = await _projectRepo.GetByIdAsync(id);
            if (existing == null)
                return false;

            existing.ProjectName = updated.ProjectName;
            existing.Description = updated.Description;
            existing.Status = updated.Status;
            existing.StartDate = updated.StartDate;
            existing.EndDate = updated.EndDate;

            await _projectRepo.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var existing = await _projectRepo.GetByIdAsync(id);
            if (existing == null)
                return false;

            await _projectRepo.DeleteAsync(existing);
            return true;
        }
    }
}
