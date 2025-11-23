using Core.Abstractions;
using DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using Note.WebAPI.Contracts;

namespace Note.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly INoteService _noteService;
        public NoteController(INoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<NoteEntity>> GetNote([FromRoute] Guid id)
        {
            var result = await _noteService.GetNote(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateNote(string text)
        {
            var (note, error) = Core.Models.Note.Create(
                Guid.NewGuid(),
                text,
                DateTime.UtcNow);

            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(error);
            }

            var noteId = await _noteService.CreateNote(note);
            return Ok(noteId);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateNote([FromRoute]Guid id, string newNote)
        {
            var updatedNote = await _noteService.UpdateNote(id, newNote, DateTime.UtcNow);
            return Ok(updatedNote);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> DeleteNote([FromRoute] Guid id)
        {
            var deletedNote = await _noteService.DeleteNote(id);            
            return Ok(deletedNote);
        }
    }
}
