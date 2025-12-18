namespace NotesApi.Models
{
    // Represents the data the client sends when creating a note
    public class NoteCreateDto
    {
        public string Text { get; set; } = string.Empty;
    }
}