using Microsoft.AspNetCore.Mvc;
using NotesApi.Models;

namespace NotesApi.Controllers
{
    // The base route will be /api/notes
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        // In-memory storage for notes (shared for the lifetime of the app)
        private static readonly List<Note> Notes = new List<Note>();

        // Simple ID counter so each note gets a unique Id
        private static int _nextId = 1;

        // GET /api/notes
        [HttpGet]
        public ActionResult<IEnumerable<Note>> GetNotes()
        {
            // Returns the list of notes as JSON
            return Ok(Notes);
        }

        // POST /api/notes
        [HttpPost]
        public ActionResult<Note> CreateNote([FromBody] NoteCreateDto dto)
        {
            // Basic validation: ensure text is not empty
            if (string.IsNullOrWhiteSpace(dto.Text))
            {
                return BadRequest("Note text is required.");
            }

            var note = new Note
            {
                Id = _nextId++,
                Text = dto.Text
            };

            Notes.Add(note);

            // Returns 201 Created with the new note as JSON
            return CreatedAtAction(nameof(GetNotes), new { id = note.Id }, note);
        }
    }
}