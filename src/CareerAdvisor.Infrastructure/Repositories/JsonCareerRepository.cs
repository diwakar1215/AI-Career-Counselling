using System.Text.Json;
using CareerAdvisor.Core.Careers;
using CareerAdvisor.Core.Interfaces;
using CareerAdvisor.Core.Models;
using CareerAdvisor.Core.SkillGaps;

namespace CareerAdvisor.Infrastructure.Repositories;

public sealed class JsonCareerRepository : ICareerRepository
{
    private readonly IReadOnlyList<CareerProfile> _careers;
    private readonly IReadOnlyDictionary<string, CareerProfile>
        _careersByCode;

    public JsonCareerRepository(string jsonFilePath)
    {
        if (string.IsNullOrWhiteSpace(jsonFilePath))
        {
            throw new ArgumentException(
                "Career catalogue path is required.",
                nameof(jsonFilePath));
        }

        if (!File.Exists(jsonFilePath))
        {
            throw new FileNotFoundException(
                "Career catalogue file was not found.",
                jsonFilePath);
        }

        var json = File.ReadAllText(jsonFilePath);

        var records = JsonSerializer.Deserialize<List<CareerCatalogRecord>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })
            ?? throw new InvalidDataException(
                "Career catalogue could not be read.");

        ValidateRecords(records);

        _careers = records
            .Select(record =>
            {
                var code = record.Code.Trim();

                return new CareerProfile
                {
                    Id = CareerCatalogIdentity.GetId(code),
                    Code = code,
                    Title = record.Name.Trim(),
                    Category = record.Category?.Trim() ?? string.Empty,
                    Description = record.Description.Trim(),
                    Recommended10Plus2Stream =
                        record.Recommended10Plus2Stream?.Trim() ?? string.Empty,
                    WhoItSuits = record.WhoItSuits?.Trim() ?? string.Empty,
                    RequiredSkills = [.. record.RequiredSkills],
                    EntranceExams = record.EntranceExams
                        .Where(item => !string.IsNullOrWhiteSpace(item))
                        .Select(item => item.Trim())
                        .ToList(),
                    EducationPathways = record.EducationPathways
                        .Where(item => !string.IsNullOrWhiteSpace(item))
                        .Select(item => item.Trim())
                        .ToList(),
                    TypicalTimeline =
                        record.TypicalTimeline?.Trim() ?? string.Empty,
                    OutlookSummary =
                        record.OutlookSummary?.Trim() ?? string.Empty,
                    RecommendedCertifications =
                        [.. record.RecommendedCertifications],
                    SuggestedLearningTopics =
                        [.. record.SuggestedLearningTopics],
                    LearningResources = record.LearningResources
                        .Select(resource => new CareerLearningResource
                        {
                            Title = resource.Title.Trim(),
                            Provider = resource.Provider.Trim(),
                            Url = resource.Url.Trim(),
                            ResourceType = resource.ResourceType.Trim()
                        })
                        .ToList()
                };
            })
            .ToList();

        _careersByCode = _careers.ToDictionary(
            career => career.Code,
            StringComparer.OrdinalIgnoreCase);
    }

    public Task<IEnumerable<CareerProfile>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<CareerProfile>>(_careers);
    }

    public Task<CareerProfile?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(
            _careers.FirstOrDefault(career => career.Id == id));
    }

    public Task<CareerProfile?> GetByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Task.FromResult<CareerProfile?>(null);
        }

        _careersByCode.TryGetValue(code.Trim(), out var career);

        return Task.FromResult(career);
    }

    public Task AddAsync(CareerProfile entity)
    {
        throw new NotSupportedException(
            "The JSON career catalogue is read-only.");
    }

    public Task UpdateAsync(CareerProfile entity)
    {
        throw new NotSupportedException(
            "The JSON career catalogue is read-only.");
    }

    public Task DeleteAsync(Guid id)
    {
        throw new NotSupportedException(
            "The JSON career catalogue is read-only.");
    }

    private static void ValidateRecords(
        IReadOnlyCollection<CareerCatalogRecord> records)
    {
        if (records.Count == 0)
        {
            throw new InvalidDataException(
                "Career catalogue is empty.");
        }

        var codes = records
            .Select(record => record.Code?.Trim() ?? string.Empty)
            .ToList();

        if (codes.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException(
                "Every career must have a unique code.");
        }

        if (codes
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count() != codes.Count)
        {
            throw new InvalidDataException(
                "Career codes must be unique.");
        }

        var unknownCode = codes.FirstOrDefault(
            code => !CareerCatalogIdentity.TryGetId(code, out _));

        if (unknownCode is not null)
        {
            throw new InvalidDataException(
                $"Career code '{unknownCode}' has no stable identity.");
        }

        var missingCodes = CareerCatalogIdentity.IdsByCode.Keys
            .Except(codes, StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code)
            .ToList();

        if (missingCodes.Count > 0)
        {
            throw new InvalidDataException(
                $"Career catalogue is missing supported codes: " +
                $"{string.Join(", ", missingCodes)}.");
        }

        foreach (var record in records)
        {
            ValidateRequiredSkills(record);
            ValidateLearningResources(record);
        }
    }

    private static void ValidateLearningResources(
        CareerCatalogRecord record)
    {
        if (record.LearningResources is null)
        {
            throw new InvalidDataException(
                $"Career '{record.Code}' cannot have null learning resources.");
        }

        foreach (var resource in record.LearningResources)
        {
            if (resource is null ||
                string.IsNullOrWhiteSpace(resource.Title) ||
                string.IsNullOrWhiteSpace(resource.Provider) ||
                string.IsNullOrWhiteSpace(resource.Url))
            {
                throw new InvalidDataException(
                    $"Career '{record.Code}' contains an incomplete learning resource.");
            }

            if (!Uri.TryCreate(
                    resource.Url.Trim(),
                    UriKind.Absolute,
                    out var uri) ||
                !string.Equals(
                    uri.Scheme,
                    Uri.UriSchemeHttps,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    $"Career '{record.Code}' contains a non-HTTPS learning resource URL '{resource.Url}'.");
            }
        }
    }

    private static void ValidateRequiredSkills(
        CareerCatalogRecord record)
    {
        if (record.RequiredSkills is null ||
            record.RequiredSkills.Count < 6)
        {
            throw new InvalidDataException(
                $"Career '{record.Code}' must define at least six " +
                "required skills.");
        }

        if (record.RequiredSkills.Any(skill =>
                string.IsNullOrWhiteSpace(skill) ||
                !string.Equals(
                    skill,
                    skill.Trim(),
                    StringComparison.Ordinal)))
        {
            throw new InvalidDataException(
                $"Career '{record.Code}' contains a blank or untrimmed " +
                "required skill.");
        }

        var normalizedSkills = record.RequiredSkills
            .Select(SkillNameNormalizer.Normalize)
            .ToList();

        if (normalizedSkills
                .Distinct(StringComparer.Ordinal)
                .Count() != normalizedSkills.Count)
        {
            throw new InvalidDataException(
                $"Career '{record.Code}' contains duplicate normalized " +
                "required skills.");
        }
    }

    private sealed class CareerCatalogRecord
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Recommended10Plus2Stream { get; set; } = string.Empty;

        public string WhoItSuits { get; set; } = string.Empty;

        public List<string> RequiredSkills { get; set; } = new();

        public List<string> EntranceExams { get; set; } = new();

        public List<string> EducationPathways { get; set; } = new();

        public string TypicalTimeline { get; set; } = string.Empty;

        public string OutlookSummary { get; set; } = string.Empty;

        public List<string> RecommendedCertifications { get; set; } =
            new();

        public List<string> SuggestedLearningTopics { get; set; } =
            new();

        public List<CareerLearningResource> LearningResources { get; set; } =
            new();
    }
}
