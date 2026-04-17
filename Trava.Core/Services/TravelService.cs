using AutoMapper;
using Microsoft.Extensions.Logging;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Repositories;
using Trava.Core.Interfaces.Services;
using Trava.Domain.Entities;
using Trava.Domain.Interfaces;
using Trava.Utility;
using Trava.Domain.Enums;


namespace Trava.Application.Services;

public class TravelService : ITravelService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITravelRepository _travelRepository;
    private readonly ILogger<TravelService> _logger;
    public TravelService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ITravelRepository travelRepository,
        ILogger<TravelService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _travelRepository = travelRepository;
        _logger = logger;
    }

    public async Task<ServiceResult<TravelDto>> AddOrUpdateTravel(TravelDto model)
    {
        // 1. Business Validation (Moved outside of the try block)
        // It's cleaner to handle common business validation before touching the database.
        if (model.StartDate < DateTime.Now)
        {
            return ServiceResult<TravelDto>.Failure(ErrorType.Validation, "Departure date cannot be in the past.");
        } else if (model.StartDate > model.EndDate)
        {
            return ServiceResult<TravelDto>.Failure(ErrorType.Validation, "Arrival must be before the Departure Date.");
        }

        // You could also validate model fields that might not be covered by data annotations
        //if (string.IsNullOrWhiteSpace(model.Title))
        //{
        //    return ServiceResult<Travel>.Failure("Travel title is required.");
        //}
        var userId = "12345";
        try
        {
            Travel travel = new Travel
            {
                Title = model.Title,
                Description = model.Description,
                StartOrDepartureDate= model.StartDate,
                EndOrArrivalDate = model.EndDate,
                PrimaryType = model.PrimaryType ?? TravelType.None,
                Status = model.StartDate == null ? Status.Draft : Status.Upcoming,
                UpdatedBy = userId, //TODO
                UpdatedDate = DateTime.UtcNow,
              
            };

            if (model.Id > 0)
            {
                await _unitOfWork.Travel.UpdateAsync(travel);
            }
            else
            {
                travel.CreatedDate = DateTime.UtcNow;
                travel.CreatedBy = userId; //TODO
                travel.ItinerarySections = new List<ItinerarySection>
                {
                    new ItinerarySection
                    {
                        Title = "Default",
                        IsDefaultSection = true,
                        CreatedBy = userId,
                        CreatedDate = DateTime.UtcNow,
                        UpdatedBy = userId,
                        UpdatedDate = DateTime.UtcNow,
                    }
                };
                await _unitOfWork.Travel.AddAsync(travel);
            }

            var rowsAffected = await _unitOfWork.SaveChangesAsync();
            if (rowsAffected > 0)
            {
                model.Id = travel.Id;
                return ServiceResult<TravelDto>.Success(model);
            }
            else
            {
                // Handle the case where SaveChangesAsync returns 0 (no changes were made)
                // This suggests a logic error or concurrency issue, but not a fatal exception.
                return ServiceResult<TravelDto>.Failure(ErrorType.DependencyConstraint, "No changes were applied to the database. Travel was not added.");
            }
        }
        catch (Exception ex)
        {
            // 5. Robust Logging and Generic Failure
            // Use structured logging (curly braces) for the DTO data.
            _logger.LogError(ex, "Failed to add Travel. DTO: {@TravelDto}", model);

            // Return a generic, non-specific error message to the client for security.
            return ServiceResult<TravelDto>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during travel creation.");
        }
    }

    //public async Task<ServiceResult<Travel>> AddTravel(TravelDto model)
    //{
    //    // 1. Business Validation (Moved outside of the try block)
    //    // It's cleaner to handle common business validation before touching the database.
    //    if (model.StartDate < DateTime.Now)
    //    {
    //        return ServiceResult<Travel>.Failure("Departure date cannot be in the past.");
    //    }
    //    else if (model.StartDate > model.EndDate)
    //    {
    //        return ServiceResult<Travel>.Failure("Arrival must be before the Departure Date.");
    //    }

    //    // You could also validate model fields that might not be covered by data annotations
    //    //if (string.IsNullOrWhiteSpace(model.Title))
    //    //{
    //    //    return ServiceResult<Travel>.Failure("Travel title is required.");
    //    //}

    //    try
    //    {
    //        Travel trip = new Travel
    //        {
    //            Title = model.Title,
    //            Description = model.Description,
    //            CreatedBy = "54321", //model.UserId, // Assuming UserId is passed or derived
    //            CreatedDate = DateTime.UtcNow,
    //            UpdatedBy = "54321",
    //            StartDate = model.StartDate,
    //            EndDate = model.EndDate,
    //            PrimaryType = model.PrimaryType ?? TravelType.None,
    //            Status = model.StartDate == null ? Status.Draft : Status.Upcoming,
    //        };

    //        await _unitOfWork.Travel.AddAsync(trip);
    //        var rowsAffected = await _unitOfWork.SaveChangesAsync();
    //        if (rowsAffected > 0)
    //        {
    //            return ServiceResult<Travel>.Success(trip);
    //        }
    //        else
    //        {
    //            // Handle the case where SaveChangesAsync returns 0 (no changes were made)
    //            // This suggests a logic error or concurrency issue, but not a fatal exception.
    //            return ServiceResult<Travel>.Failure("No changes were applied to the database. Travel was not added.");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // 5. Robust Logging and Generic Failure
    //        // Use structured logging (curly braces) for the DTO data.
    //        _logger.LogError(ex, "Failed to add Travel. DTO: {@TravelDto}", model);

    //        // Return a generic, non-specific error message to the client for security.
    //        return ServiceResult<Travel>.Failure("An unexpected error occurred during travel creation.");
    //    }
    //}

    public async Task<ServiceResult<Travel>> GetTravels(TravelDto model)
    {
        // 1. Business Validation (Moved outside of the try block)
        // It's cleaner to handle common business validation before touching the database.
        if (model.StartDate < DateTime.Now)
        {
            return ServiceResult<Travel>.Failure(ErrorType.Validation, "Departure date cannot be in the past.");
        }

        // You could also validate model fields that might not be covered by data annotations
        //if (string.IsNullOrWhiteSpace(model.Title))
        //{
        //    return ServiceResult<Travel>.Failure("Travel title is required.");
        //}

        try
        {
            var travels = await _travelRepository.GetAllAsync();

            Travel trip = new Travel
            {
                Title = model.Title,
                Description = model.Description,
                CreatedBy = "User", //model.UserId, // Assuming UserId is passed or derived
                CreatedDate = DateTime.UtcNow // Use UTC for all timestamps
                //trip.StartDate = model.StartDate;
                //trip.EndDate = model.EndDate;
                //trip.Budget = model.Budget ?? 0;
                //trip.Type = Domain.Enums.Type.Ride;
                //trip.Status = model.StartDate == null || model.EndDate == null ? Status.Draft : Status.Upcoming;
            };

            await _unitOfWork.Travel.AddAsync(trip);
            var rowsAffected = await _unitOfWork.SaveChangesAsync();
            if (rowsAffected > 0)
            {
                return ServiceResult<Travel>.Success(trip);
            }
            else
            {
                // Handle the case where SaveChangesAsync returns 0 (no changes were made)
                // This suggests a logic error or concurrency issue, but not a fatal exception.
                return ServiceResult<Travel>.Failure(ErrorType.DependencyConstraint, "No changes were applied to the database. Travel was not added.");
            }
        }
        catch (Exception ex)
        {
            // 5. Robust Logging and Generic Failure
            // Use structured logging (curly braces) for the DTO data.
            _logger.LogError(ex, "Failed to add Travel. DTO: {@TravelDto}", model);

            // Return a generic, non-specific error message to the client for security.
            return ServiceResult<Travel>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during travel creation.");
        }
    }
    
    public async Task<ServiceResult<TravelPlanDto>> GetTravel(int id)
    {
        try
        {
            var travelPlan = await _travelRepository.GetTravelByIdAsync(id);
            var travelPlanDto = _mapper.Map<TravelPlanDto>(travelPlan);
            return ServiceResult<TravelPlanDto>.Success(travelPlanDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add Travel. DTO: {@TravelDto}", null);
            return ServiceResult<TravelPlanDto>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during travel creation.");
        }
    }

    public async Task<ServiceResult<IEnumerable<TravelDto>>> GetTravelByUser(string userId)
    {
        try
        {
            var travelCatalog = await _travelRepository.GetByTravelsByUserIdAsync(userId);
            var mappedTravels = _mapper.Map<IEnumerable<TravelDto>>(travelCatalog);

            return ServiceResult<IEnumerable<TravelDto>>.Success(mappedTravels);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add Travel. DTO: {@TravelDto}", null);
            return ServiceResult<IEnumerable<TravelDto>>.Failure(ErrorType.InternalServerError, "An unexpected error occurred during travel creation.");
        }
    }


    //public async Task<ServiceResult<TravelDto>> GetTravelWithSections(int travelId)
    //{
    //    try
    //    {
    //        var travelSection = await _travelRepository.GetTravelByIdAsync(travelId);
    //        var mappedTravels = _mapper.Map<TravelDto>(travelSection);
    //        return ServiceResult<TravelDto>.Success(mappedTravels);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Failed to get Travel. DTO: {@TravelDto}", null);
    //        return ServiceResult<TravelDto>.Failure("An unexpected error occurred during travel retrieval.");
    //    }
    //}

}
