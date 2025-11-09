namespace Quiz_app.Models.Entities
{
    public class Question
    {
        public Guid Id { get; init; }
        public required string Text { get; init; }
        public required List<Option> Options { get; set; }

        public required Guid CorrectOption { get; init; }
    }
}
