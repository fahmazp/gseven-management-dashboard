using Microsoft.EntityFrameworkCore;
using projManageApp.Core.Models;
using projManageApp.Infrastructure.Data;

namespace projManageApp.Infrastructure.Repositories.Projects
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;

        public ProjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Client)
                .Include(p => p.Tasks)
                .Include(p => p.Payments)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int projectId)
        {
            return await _context.Projects
                .Include(p => p.Client)
                .Include(p => p.Tasks)
                .Include(p => p.Payments)
                .FirstOrDefaultAsync(p => p.ProjectId == projectId);
        }

        public async Task<Project> AddAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Project project)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByClientIdAsync(int clientId)
        {
            return await _context.Projects
                .Where(p => p.ClientId == clientId)
                .Include(p => p.Tasks)
                .Include(p => p.Payments)
                .ToListAsync();
        }
    }
}
