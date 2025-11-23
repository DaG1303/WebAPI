     namespace Core.Models
{
    public class Note
    {
        public const int MAX_TEXT_LENGHT = 140;

        public Note(Guid id, string text, DateTime created)
        {
            Id = id;
            Text = text;
            Created = created;
        }

        public Guid Id { get; }
        public string Text { get; } = string.Empty;
        public DateTime Created { get; }
        public DateTime Updated { get; }

        public static (Note note, string error) Create(Guid id, string text, DateTime created)
        {
            string error = string.Empty;

            if (string.IsNullOrEmpty(text) || text.Length > MAX_TEXT_LENGHT)
            {
                error = "Text can`t be empty or longer then 140 symbols";
            }

            var note = new Note(id, text, created);

            return (note, error);
        }
    }
}
