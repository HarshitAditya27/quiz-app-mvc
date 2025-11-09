using Microsoft.AspNetCore.Mvc.Rendering;

namespace Quiz_app.Models.ViewModel
{
    public class QuizViewModel
    {
        public required List<QuestionItem> Questions { get; set; } = [];
    }

    public class QuestionItem
    {
        public required Guid Id { get; set; }
        public required string Text { get; set; }

        public required List<SelectListItem> Options { get; set; }
    }
}
