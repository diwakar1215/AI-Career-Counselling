namespace CareerAdvisor.Core.Models;

/// <summary>
/// Represents a curated external educational resource for a career path.
/// </summary>
public sealed class CareerLearningResource
{
    public string Title { get; set; } = string.Empty;

    public string Provider { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string ResourceType { get; set; } = string.Empty;
}
