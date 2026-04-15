using CIS.Domain.Entities;

namespace CIS.Domain.Interfaces
{
    public interface IIdeaRepository : IRepository<Idea>
    {
        Task addAsync(Idea idea);
    }
}
