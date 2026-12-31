using ExamManagement.Models.Enums;

namespace ExamManagement.Models.DTOs;

public class QuestionFilterDto
{
    public int? SubjectId { get; set; }
    public int? ChapterId { get; set; }
    public QuestionType? QuestionType { get; set; }
    public DifficultyLevel? Difficulty { get; set; }
    public string? Keyword { get; set; }
    public bool OnlyActive { get; set; } = true;
}

public class QuestionDto
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int? ChapterId { get; set; }
    public string ChapterDisplay { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public string QuestionTypeDisplay => QuestionType.ToVietnamese();
    public DifficultyLevel Difficulty { get; set; }
    public string DifficultyDisplay => Difficulty.ToVietnamese();
    public string Content { get; set; } = string.Empty;
    public string? OptionA { get; set; }
    public string? OptionB { get; set; }
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string? CorrectOption { get; set; }
    public string? EssayAnswerGuide { get; set; }
    public decimal DefaultPoint { get; set; } = 1.0m;
    public int? CreatedByLecturerId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ExamPaperDto
{
    public int Id { get; set; }
    public string PaperCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal TotalScore { get; set; }
    public string AcademicYear { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public int? ParentPaperId { get; set; }
    public string? ParentPaperCode { get; set; }
    public int? CreatedByLecturerId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ExamPaperStatus Status { get; set; }
    public string StatusDisplay => Status.ToVietnamese();
    public int QuestionCount { get; set; }
    public string DisplayName => $"{PaperCode} - {Title}";
}

public class ExamPaperQuestionItemDto
{
    public int QuestionId { get; set; }
    public int OrderIndex { get; set; }
    public decimal Point { get; set; }
    public QuestionType QuestionType { get; set; }
    public string QuestionTypeDisplay => QuestionType.ToVietnamese();
    public DifficultyLevel Difficulty { get; set; }
    public string DifficultyDisplay => Difficulty.ToVietnamese();
    public string ChapterDisplay { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? OptionA { get; set; }
    public string? OptionB { get; set; }
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string? CorrectOption { get; set; }
    public string? EssayAnswerGuide { get; set; }
    public string ShuffledOptionOrder { get; set; } = "A,B,C,D";

    /// <summary>
    /// Trả về 4 phương án theo đúng thứ tự đã trộn và chữ cái đáp án đúng sau trộn.
    /// </summary>
    public (List<(string Label, string Text)> Options, string MappedCorrectOption) GetRenderedOptions()
    {
        var originalMap = new Dictionary<string, string>
        {
            ["A"] = OptionA ?? string.Empty,
            ["B"] = OptionB ?? string.Empty,
            ["C"] = OptionC ?? string.Empty,
            ["D"] = OptionD ?? string.Empty
        };

        var order = (ShuffledOptionOrder ?? "A,B,C,D")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (order.Length != 4)
        {
            order = new[] { "A", "B", "C", "D" };
        }

        string[] labels = { "A", "B", "C", "D" };
        var result = new List<(string Label, string Text)>(4);
        var mappedCorrect = CorrectOption ?? "A";

        for (int i = 0; i < 4; i++)
        {
            var origKey = order[i];
            var text = originalMap.GetValueOrDefault(origKey, string.Empty);
            result.Add((labels[i], text));
            if (string.Equals(origKey, CorrectOption, StringComparison.OrdinalIgnoreCase))
            {
                mappedCorrect = labels[i];
            }
        }

        return (result, mappedCorrect);
    }
}

public class ExamPaperDetailDto : ExamPaperDto
{
    public List<ExamPaperQuestionItemDto> Questions { get; set; } = new();
}

public class SaveExamPaperRequest
{
    public int Id { get; set; }
    public string PaperCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public string AcademicYear { get; set; } = "2026-2027";
    public string Semester { get; set; } = "Học kỳ 1";
    public int? CreatedByLecturerId { get; set; }
    public ExamPaperStatus Status { get; set; } = ExamPaperStatus.Draft;
    public List<ExamPaperQuestionSelectionDto> Questions { get; set; } = new();
}

public class ExamPaperQuestionSelectionDto
{
    public int QuestionId { get; set; }
    public int OrderIndex { get; set; }
    public decimal Point { get; set; } = 1.0m;
    public string ShuffledOptionOrder { get; set; } = "A,B,C,D";
}

public class AutoGeneratePaperRequest
{
    public int SubjectId { get; set; }
    public int? ChapterId { get; set; }
    public QuestionType? QuestionType { get; set; }
    public int EasyCount { get; set; }
    public int MediumCount { get; set; }
    public int HardCount { get; set; }
    public decimal TargetTotalScore { get; set; } = 10.0m;
}

public class ShufflePaperRequest
{
    public int SourcePaperId { get; set; }
    public int VariantCount { get; set; } = 2;
    public bool ShuffleQuestions { get; set; } = true;
    public bool ShuffleOptions { get; set; } = true;
    public int? CreatedByLecturerId { get; set; }
}
