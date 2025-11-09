namespace Quiz_app.Models.Entities
{
    public class Option
    {
        public Guid Id { get; init; }
        public required string Text { get; init; }

        
        public Guid QuestionId { get; init; }

    
    }
}
