using Core.Abstractions;
using Core.Models;
using Microsoft.Extensions.Logging;
using NLog;

namespace Applications.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepository;
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        public NoteService(INoteRepository noteRepository, ILogger<NoteService> logger)
        {
            _noteRepository = noteRepository;
        }

        public async Task<Note> GetNote(Guid id)
        {
            var note = await _noteRepository.Get(id);
            if (note == null)
            {
                Logger.Error(new NullReferenceException(), "Note not found");
                throw new NullReferenceException("Note not found");
            }
            return note;
        }

        public async Task<Guid> CreateNote(Note newNote)
        {
            Logger.Info("Note is successfully created");
            return await _noteRepository.Create(newNote);
        }

        public async Task<Guid> UpdateNote(Guid id, string text, DateTime updated)
        {
            var updateNote = await _noteRepository.Update(id, text, updated);
            if (updateNote == Guid.Empty)
            {
                Logger.Error($"Note {id} doesn't exist");
                return Guid.Empty;
            }

            return updateNote;
        }

        public async Task<Guid> DeleteNote(Guid id)
        {
            var deleteNote = await _noteRepository.Delete(id);
            if (deleteNote == Guid.Empty)
            {
                Logger.Error($"Note {id} doesn't exist");
                return Guid.Empty;
            }

            return deleteNote;
        }        
    }
}
