namespace NotesApi.Models
{
    // Represents a note that will be sent to/from the client
    public class Note
    {
        public int Id { get; set; }     // Unique ID for the note
        public string Text { get; set; } = string.Empty; // The note content
    }
}