using System.Diagnostics;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Services;
using Trava.Domain.Entities;
using Trava.Domain.Interfaces;
using Trava.Utility;

namespace Trava.Application.Services;

public class ItinerarySectionsService : IItinerarySectionsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ItinerarySectionsService> _logger;
    public ItinerarySectionsService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ItinerarySectionsService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResult<ItinerarySectionDto>> AddOrUpdateItinerarySection(ItinerarySectionDto model)
    {
        //if (model.StartDate < DateTime.Now)
        //{
        //    return ServiceResult<Travel>.Failure("Departure date cannot be in the past.");
        //}
        //else if (model.StartDate > model.EndDate)
        //{
        //    return ServiceResult<Travel>.Failure("Arrival must be before the Departure Date.");
        //}
        try
        {
            ItinerarySection itinerarySection;

            if (model.Id.HasValue && model.Id > 0)
            {
                // Editing existing
                itinerarySection = await _unitOfWork.ItinerarySection.GetByIdAsync(model.Id.Value);
                if (itinerarySection == null)
                    return ServiceResult<ItinerarySectionDto>.Failure(ErrorType.NotFound, "Section not found.");


                _mapper.Map(model, itinerarySection);
                itinerarySection.UpdatedDate = DateTimeOffset.UtcNow;

                await _unitOfWork.ItinerarySection.UpdateAsync(itinerarySection);
            }
            else
            {

                var lastActivityOrder = await _unitOfWork.ItinerarySection
                  .GetLastActivityOrderBySection(model.TravelId ?? 0);

                string newOrder = LexoRankSort.GetBetween(lastActivityOrder, null);

                itinerarySection = _mapper.Map<ItinerarySection>(model);
                itinerarySection.CreatedDate = DateTimeOffset.UtcNow;
                itinerarySection.UpdatedDate = DateTimeOffset.UtcNow;
                itinerarySection.CreatedBy = "12345";
                itinerarySection.UpdatedBy = "12345";
                itinerarySection.SortOrder = newOrder;

                await _unitOfWork.ItinerarySection.AddAsync(itinerarySection);
            }

            var affectedRows = await _unitOfWork.SaveChangesAsync();

            if (affectedRows > 0)
            {
                model.Id = itinerarySection.Id;
                return ServiceResult<ItinerarySectionDto>.Success(model);
            }
            else
            {
                return ServiceResult<ItinerarySectionDto>.Failure(ErrorType.DependencyConstraint, "No changes were applied. Section was not added.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while editing ItinerarySection with Id: {Id}", model.Id);
            return ServiceResult<ItinerarySectionDto>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during Travel Section creation.");
        }
    }

    public async Task<ServiceResult<ItinerarySection>> DeleteItinerarySection(int id)
    {
        try
        {
            var section = await _unitOfWork.ItinerarySection
                                       .GetByIdAsync(id);

            if (section == null)
            {
                return ServiceResult<ItinerarySection>.Failure(ErrorType.NotFound, $"Itinerary section with ID {id} not found.");
            }

            section.IsDeleted = true;
            section.UpdatedBy = "12345";
            section.UpdatedDate = DateTime.Now;

            await _unitOfWork.ItinerarySection.UpdateAsync(section);
            var affectedRows = await _unitOfWork.SaveChangesAsync();

            if (affectedRows > 0)
            {
                return ServiceResult<ItinerarySection>.Success(section);
            }
            else
            {
                return ServiceResult<ItinerarySection>.Failure( ErrorType.DependencyConstraint, "No changes were applied. Section was not deleted.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while editing Itinerary Section with Id: {Id}", id);
            return ServiceResult<ItinerarySection>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during Travel Section deletion.");
        }
    }

    public async Task UpdateSortPosition(ItinerarySectionOrActivityUpdateSortDto request)
    {
        string newSortOrder = LexoRankSort.GetBetween(request.PrevSortOrder, request.NextSortOrder);

        var section= await _unitOfWork.ItinerarySection
                              .GetByIdAsync(request.Id);

        section.SortOrder = newSortOrder;
        await _unitOfWork.SaveChangesAsync();
    }
}
