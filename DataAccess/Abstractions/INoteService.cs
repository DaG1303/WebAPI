using Core.Models;
namespace Core.Abstractions
{
    public interface INoteService
    {
        Task<Note> GetNote(Guid id);
        Task<Guid> CreateNote(Note text);
        Task<Guid> UpdateNote(Guid id, string text, DateTime updated);        
        Task<Guid> DeleteNote(Guid id);
    }
}
