using Core.Models;
namespace Core.Abstractions
{
    public interface INoteRepository
    {
        Task<Note?> Get(Guid id);
        Task<Guid> Create(Note note);        
        Task<Guid> Update (Guid id, string text, DateTime update);
        Task<Guid> Delete(Guid id);
    }
}
