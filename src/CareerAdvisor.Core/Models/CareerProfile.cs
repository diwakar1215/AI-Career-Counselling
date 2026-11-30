namespace CareerAdvisor.Core.Models;

public class CareerProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Recommended10Plus2Stream { get; set; } = string.Empty;

    public string WhoItSuits { get; set; } = string.Empty;

    public List<string> RequiredSkills { get; set; } = new();

    public List<string> EntranceExams { get; set; } = new();

    public List<string> EducationPathways { get; set; } = new();

    public string TypicalTimeline { get; set; } = string.Empty;

    public string OutlookSummary { get; set; } = string.Empty;

    public List<string> RecommendedCertifications { get; set; } = new();

    public List<string> SuggestedLearningTopics { get; set; } = new();

    public List<CareerLearningResource> LearningResources { get; set; } = new();
}
