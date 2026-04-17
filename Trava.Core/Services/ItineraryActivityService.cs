using AutoMapper;
using Microsoft.Extensions.Logging;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Repositories;
using Trava.Core.Interfaces.Services;
using Trava.Domain.Entities;
using Trava.Domain.Interfaces;
using Trava.Utility;

namespace Trava.Application.Services;

public class ItineraryActivityService : IItineraryActivityService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IItinerarySectionRepository _itinerarySectionRepository;
    private readonly IItineraryActivityRepository _itineraryActivityRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ItinerarySectionsService> _logger; 
    public ItineraryActivityService(
        IUnitOfWork unitOfWork,
        IItinerarySectionRepository itinerarySectionRepository,
        IItineraryActivityRepository itineraryActivityRepository,
        IMapper mapper,
        ILogger<ItinerarySectionsService> logger)
    {
        _unitOfWork = unitOfWork;
        _itinerarySectionRepository = itinerarySectionRepository;
        _itineraryActivityRepository = itineraryActivityRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResult<ItineraryActivityDto>> AddOrUpdateItineraryActivity(ItineraryActivityDto model)
    {
        try
        {
            ItineraryActivity activity = new ItineraryActivity();

            if (model.Id.HasValue && model.Id > 0)
            {
                activity = await _unitOfWork.ItineraryActivity.GetByIdAsync(model.Id.Value);
                if (activity == null)
                    return ServiceResult<ItineraryActivityDto>.Failure(ErrorType.NotFound, "Activity not found.");


                _mapper.Map(model, activity);
                activity.UpdatedDate = DateTimeOffset.UtcNow;
                activity.Type = model.Type ?? Domain.Enums.ActivityType.None;

                await _unitOfWork.ItineraryActivity.UpdateAsync(activity);
            }
            else
            {
                //if (model.SectionId == null || model.SectionId == 0)
                //{
                //    var defaultSection = _itinerarySectionRepository.Queryable().Where(t => t.TravelId == 1 && t.IsDefaultSection == true).FirstOrDefault();
                //    activity.SectionId = defaultSection.Id;
                //}
                //else if (string.IsNullOrEmpty(model.SectionId) && model.SectionId > 0)
                //{
                //    activity.SectionId = model.SectionId;
                //}
                var lastActivityOrder = await _unitOfWork.ItineraryActivity
                    .GetLastActivityOrderBySection(model.SectionId ?? 0);

                string newOrder = LexoRankSort.GetBetween(lastActivityOrder, null);

                activity.Title = model.Title;
                activity.Description = model.Description;
                activity.Notes = model.Notes;
                activity.SectionId = model.SectionId ?? 0;
                activity.Type = model.Type ?? Domain.Enums.ActivityType.None;

                activity.CreatedDate = DateTimeOffset.UtcNow;
                activity.UpdatedDate = DateTimeOffset.UtcNow;
                activity.SortOrder = newOrder;

                activity.CreatedBy = "12345";
                activity.UpdatedBy = "12345";

                await _unitOfWork.ItineraryActivity.AddAsync(activity);
            }

            var affectedRows = await _unitOfWork.SaveChangesAsync();
            if (affectedRows > 0)
            {
                model.Id = activity.Id;
                return ServiceResult<ItineraryActivityDto>.Success(model);
            }
            else
            {
                return ServiceResult<ItineraryActivityDto>.Failure(ErrorType.DependencyConstraint, "No changes were applied. Activity was not added.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while editing ItinerarySection with Id: {Id}", model.Id);
            return ServiceResult<ItineraryActivityDto>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during Travel Activity creation.");
        }
    }

    public async Task<ServiceResult<ItineraryActivityDto>> GetItineraryActivity(int id)
    {
        try
        {
            var travelActivity = await _itineraryActivityRepository.GetByIdAsync(id);
            var travelActivityDto = _mapper.Map<ItineraryActivityDto>(travelActivity);
            return ServiceResult<ItineraryActivityDto>.Success(travelActivityDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get Travel Activity. DTO: {@id}", id);
            return ServiceResult<ItineraryActivityDto>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during travel creation.");
        }
    }

    public async Task<ServiceResult<ItineraryActivity>> DeleteItineraryActivity(int id)
    {
        try
        {
            var activity = await _unitOfWork.ItineraryActivity
                                       .GetByIdAsync(id);

            if (activity == null)
            {
                return ServiceResult<ItineraryActivity>.Failure(ErrorType.NotFound, $"Itinerary activity with ID {id} not found.");
            }

            activity.IsDeleted = true;
            activity.UpdatedBy = "12345";
            activity.UpdatedDate = DateTime.Now;

            await _unitOfWork.ItineraryActivity.UpdateAsync(activity);
            var affectedRows = await _unitOfWork.SaveChangesAsync();

            if (affectedRows > 0)
            {
                return ServiceResult<ItineraryActivity>.Success(activity);
            }
            else
            {
                return ServiceResult<ItineraryActivity>.Failure(ErrorType.DependencyConstraint, "No changes were applied. Activity was not deleted.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while editing Itinerary Activity with Id: {Id}", id);
            return ServiceResult<ItineraryActivity>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during Travel Activity deletion.");
        }
    }

    public async Task UpdateSortPosition(ItinerarySectionOrActivityUpdateSortDto request)
    {
        // Logic to find a string between prev and next
        // Example: Between "a" and "b" could be "an"
        string newSortOrder = LexoRankSort.GetBetween(request.PrevSortOrder, request.NextSortOrder);

        var activity = await _unitOfWork.ItineraryActivity
                              .GetByIdAsync(request.Id);

        activity.SortOrder = newSortOrder;
        await _unitOfWork.SaveChangesAsync();
    }

    //public async Task<ServiceResult<IEnumerable<ActivityDto>> GetActivityBySection(int id)
    //{
    //    try
    //    {
    //        var travelActivity = await _activityRepository.get(id);
    //        var travelActivityDto = _mapper.Map<ActivityDto>(travelActivity);
    //        return ServiceResult<ActivityDto>.Success(travelActivityDto);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Failed to get Travel Activity. DTO: {@id}", id);
    //        return ServiceResult<ActivityDto>.Failure("An unexpected error occurred during travel creation.");
    //    }
    //}

}
