using Core.Abstractions;
using Core.Models;
using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NLog;
namespace DataAccess.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly ApplicationContext _context;
        private readonly Logger Logger = LogManager.GetCurrentClassLogger();
        public NoteRepository(ApplicationContext context, ILogger<NoteRepository> logger)
        {
            _context = context;
        }
        public async Task<Note?> Get(Guid id)
        {
            var entity = await _context.Notes.FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
            {
                Logger.Info($"Note {id} not found in DB");
                return null;
            }

            var (note, error) = Note.Create(entity.Id, entity.Text, entity.Created);

            if (!string.IsNullOrEmpty(error))
            {
                Logger.Error($"Error creating note from entity {id}: {error}");
                return null;
            }

            Logger.Info($"User get note {id} from DB");
            return note;
        }

        public async Task<Guid> Create(Note note)
        {
            var noteEntity = new NoteEntity
            {
                Id = note.Id,
                Text = note.Text,
                Created = note.Created
            };
            await _context.Notes.AddAsync(noteEntity);
            await _context.SaveChangesAsync();

            Logger.Info($"User create {noteEntity.Id} note");

            return noteEntity.Id;
        }

        public async Task<Guid> Update(Guid id, string text, DateTime update)
        {
            await _context.Notes
               .Where(n => n.Id == id)
               .ExecuteUpdateAsync(s => s
               .SetProperty(b => b.Text, text)
               .SetProperty(b => b.Updated, update));

            Logger.Info($"User update {id} note");

            return id;
        }

        public async Task<Guid> Delete(Guid id)
        {
            await _context.Notes
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            Logger.Info($"User delete {id} note");

            return id;
        }
    }
}
