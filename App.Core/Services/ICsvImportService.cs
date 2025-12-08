namespace App.Core.Services;

public enum DuplicateQuestionStrategy
{
    Skip,
    Overwrite,
    AllowDuplicates
}

public class CsvImportMapping
{
    public string QuestionTextColumn { get; set; } = default!;
    public string OptionAColumn { get; set; } = default!;
    public string OptionBColumn { get; set; } = default!;
    public string? OptionCColumn { get; set; }
    public string? OptionDColumn { get; set; }
    public string CorrectOptionColumn { get; set; } = default!;
    public string TopicColumn { get; set; } = default!;
    public string? SubtopicColumn { get; set; }
    public string? DifficultyColumn { get; set; }
    public string? ExplanationColumn { get; set; }
    public string? TagsColumn { get; set; }
    public string? SourceColumn { get; set; }
}

public class CsvImportResult
{
    public int TotalRows { get; set; }
    public int ImportedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> ErrorMessages { get; set; } = new();
}

public interface ICsvImportService
{
    Task<CsvImportResult> ImportQuestionsFromCsvAsync(
        string filePath,
        CsvImportMapping mapping,
        DuplicateQuestionStrategy duplicateStrategy);
}
