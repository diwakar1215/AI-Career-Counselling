using CareerAdvisor.Core.Interfaces;
using CareerAdvisor.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CareerAdvisor.Infrastructure.Data;

public sealed class CareerCatalogSynchronizer
{
    private readonly CareerAdvisorDbContext _dbContext;
    private readonly ICareerRepository _careerRepository;

    public CareerCatalogSynchronizer(
        CareerAdvisorDbContext dbContext,
        ICareerRepository careerRepository)
    {
        _dbContext = dbContext;
        _careerRepository = careerRepository;
    }

    public async Task SynchronizeAsync(
        CancellationToken cancellationToken = default)
    {
        var catalogueCareers = (await _careerRepository.GetAllAsync())
            .ToList();

        foreach (var catalogueCareer in catalogueCareers)
        {
            var existingCareer = await _dbContext.CareerProfiles
                .SingleOrDefaultAsync(
                    career => career.Code == catalogueCareer.Code,
                    cancellationToken);

            if (existingCareer is null)
            {
                await _dbContext.CareerProfiles.AddAsync(
                    CreatePersistentCareer(catalogueCareer),
                    cancellationToken);

                continue;
            }

            if (existingCareer.Id != catalogueCareer.Id)
            {
                throw new InvalidDataException(
                    $"Career '{catalogueCareer.Code}' has database ID " +
                    $"'{existingCareer.Id}', but the stable catalogue ID is " +
                    $"'{catalogueCareer.Id}'.");
            }

            existingCareer.Title = catalogueCareer.Title;
            existingCareer.Category = catalogueCareer.Category;
            existingCareer.Description = catalogueCareer.Description;
            existingCareer.Recommended10Plus2Stream =
                catalogueCareer.Recommended10Plus2Stream;
            existingCareer.WhoItSuits = catalogueCareer.WhoItSuits;
            existingCareer.RequiredSkills =
                catalogueCareer.RequiredSkills.ToList();
            existingCareer.EntranceExams =
                catalogueCareer.EntranceExams.ToList();
            existingCareer.EducationPathways =
                catalogueCareer.EducationPathways.ToList();
            existingCareer.TypicalTimeline = catalogueCareer.TypicalTimeline;
            existingCareer.OutlookSummary = catalogueCareer.OutlookSummary;
            existingCareer.RecommendedCertifications =
                catalogueCareer.RecommendedCertifications.ToList();
            existingCareer.SuggestedLearningTopics =
                catalogueCareer.SuggestedLearningTopics.ToList();
            existingCareer.LearningResources = catalogueCareer.LearningResources
                .Select(CloneResource)
                .ToList();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static CareerProfile CreatePersistentCareer(
        CareerProfile catalogueCareer)
    {
        return new CareerProfile
        {
            Id = catalogueCareer.Id,
            Code = catalogueCareer.Code,
            Title = catalogueCareer.Title,
            Category = catalogueCareer.Category,
            Description = catalogueCareer.Description,
            Recommended10Plus2Stream =
                catalogueCareer.Recommended10Plus2Stream,
            WhoItSuits = catalogueCareer.WhoItSuits,
            RequiredSkills =
                catalogueCareer.RequiredSkills.ToList(),
            EntranceExams =
                catalogueCareer.EntranceExams.ToList(),
            EducationPathways =
                catalogueCareer.EducationPathways.ToList(),
            TypicalTimeline = catalogueCareer.TypicalTimeline,
            OutlookSummary = catalogueCareer.OutlookSummary,
            RecommendedCertifications =
                catalogueCareer.RecommendedCertifications.ToList(),
            SuggestedLearningTopics =
                catalogueCareer.SuggestedLearningTopics.ToList(),
            LearningResources = catalogueCareer.LearningResources
                .Select(CloneResource)
                .ToList()
        };
    }

    private static CareerLearningResource CloneResource(
        CareerLearningResource resource)
    {
        return new CareerLearningResource
        {
            Title = resource.Title,
            Provider = resource.Provider,
            Url = resource.Url,
            ResourceType = resource.ResourceType
        };
    }
}