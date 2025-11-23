namespace Note.WebAPI.Contracts
{
    public record NoteRequest(
        string Note,
        DateTime Create);
}
