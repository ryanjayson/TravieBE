using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Services;
using Trava.Domain.Enums;
using Trava.Domain.Interfaces;

namespace Trava.API.Controllers.V1;

[ApiController]
//[ApiVersion("1.0")]
//[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[Produces("application/json")]
public class TravelController : ControllerBase
{
    private readonly ITravelService _travelService;

    public TravelController(
        ITravelService travelService)
    {
        _travelService = travelService;
    }

    #region Get
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)] // Successfully returns the resource
    [ProducesResponseType(StatusCodes.Status404NotFound)] // Resource not found
    [ProducesResponseType(StatusCodes.Status401Unauthorized)] // If authorization is required
    public async Task<IActionResult> Get(int id)
    {
        // 1. Authorization/Security Check (Optional, but often needed in production)
        // Example: Ensure the user only views their own trip
        // if (!_authorizationService.CanUserViewTrip(User, id))
        // {
        //     return Unauthorized(); 
        // }

        // 2. Service/Repository Call
        //var trip = await _unitOfWork.Travel.GetByIdAsync(id);
        var tripResponse = await _travelService.GetTravel(id);
        
        // 3. Not Found Handling
        if (tripResponse == null)
        {
            // Return 404 Not Found, standard for missing resources
            return NotFound();
        }

        // 4. Mapping Entity to DTO (Crucial for production security and contract)
        // Use a mapper (like AutoMapper) or manual mapping to create the DTO

        // 5. Standard Success Response
        // Return 200 OK with the DTO object
        return Ok(tripResponse);
    }
    #endregion

    #region GetTravelPlan
    [HttpGet("{travelId:int}/plan")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> TravelPlan(int travelId)
    {
        // 1. Authorization/Security Check (Optional, but often needed in production)
        // Example: Ensure the user only views their own trip
        // if (!_authorizationService.CanUserViewTrip(User, id))
        // {
        //     return Unauthorized(); 
        // }

        // 2. Service/Repository Call
        //var trip = await _unitOfWork.Travel.GetByIdAsync(id);
        var tripResponse = await _travelService.GetTravel(travelId);

        // 3. Not Found Handling
        if (tripResponse == null)
        {
            // Return 404 Not Found, standard for missing resources
            return NotFound();
        }

        // 4. Mapping Entity to DTO (Crucial for production security and contract)
        // Use a mapper (like AutoMapper) or manual mapping to create the DTO

        // 5. Standard Success Response
        // Return 200 OK with the DTO object
        return Ok(tripResponse);
    }
    #endregion

    #region GetTravelsByUser
    [HttpGet("catalog")] // Example route: GET /api/travel/user
    //[Authorize] // Ensures only authenticated users can access this endpoint
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)] // If the user exists but has no trips (though 200 with an empty list is common)
    public async Task<ActionResult<IEnumerable<TravelDto>>> GetTravelsByUser(string userId)
    {
        // 1. Get the UserId from the authenticated token/claims
        // This is safer than passing the ID in the route, preventing users from fetching others' data.
        //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //if (userIdClaim == null || !int.TryParse(userIdClaim, out int currentUserId))
        //{
        //    // This should ideally be caught by [Authorize], but it's a fail-safe
        //    return Unauthorized();
        //}

        // 2. Service/Repository Call to fetch the collection
        // The service layer handles the actual database query using the UserId.
        //var travels = await _travelService.GetTravelsByUserIdAsync(currentUserId);
        var travelCatalog = await _travelService.GetTravelByUser(userId);


        // Check if the list is null (though a service should return an empty list if none are found)
        if (travelCatalog == null)
        {
            // If a user exists but has no trips, returning an empty list is usually preferred (200 OK)
            // If you MUST return 404, it would be here, but 200 is cleaner.
            return Ok(Enumerable.Empty<TravelDto>());
        }

        // 3. Mapping Entity Collection to DTO Collection
        // Ensures internal data structure is not exposed.
        // 4. Standard Success Response
        // Returns 200 OK with the list (which may be empty).
        return Ok(travelCatalog);
    }
    #endregion

    #region Post
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Post([FromBody] TravelDto model)
    {
        // 1. Model Validation Check
        if (!ModelState.IsValid)
        {
            // Return 400 Bad Request with validation errors
            return BadRequest(ModelState);
        }


        //TODO
        // Optional: Add Authorization/Authentication check (e.g., check user ID)
        // if (!User.Identity.IsAuthenticated)
        // {
        //     return Unauthorized();
        // }

        // 2. Service Execution
        var result = await _travelService.AddOrUpdateTravel(model);

        // 3. Service Result Handling (Assuming 'result' contains status/error info)
        if (result.IsSuccess)
        {
            // Return 201 Created with the Data property
            //TODO add mapping to result data
            return CreatedAtAction(nameof(Get), new { id = result.Data?.Id }, result);
        }
        else
        {
            // Return 400 Bad Request with the ErrorMessage
            return BadRequest(new { Error = result.ErrorMessage });
        }
    }


    #endregion

    #region Put
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, [FromBody] TravelDto dto)
    {
        // 1. Basic validation (Model state check)
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // 2. Ensure the ID in the route matches the ID in the body (consistency check)
        if (id != dto.Id)
        {
            return BadRequest("ID mismatch between route and body.");
        }

        // 3. Call the Service Layer (The service handles the transaction)
        var result = await _travelService.AddOrUpdateTravel(dto);

        // 4. Translate ServiceResult to HTTP status code
        if (!result.IsSuccess)
        {
            return BadRequest(result.ErrorMessage);
        }

        // Standard REST response for a successful PUT that modifies a resource
        return NoContent(); // 204 No Content is ideal when returning no body
    }

    #endregion

    #region Commented

    //[HttpGet]
    //public async Task<IActionResult> GetTravels([FromQuery] string? status)
    //{
    //    if (!string.IsNullOrWhiteSpace(status))
    //    {
    //        var statusList = status
    //            .Split(',', StringSplitOptions.RemoveEmptyEntries)
    //            .Select(s => Enum.TryParse<Status>(s.Trim(), true, out var parsed) ? parsed : (Status?)null)
    //            .Where(s => s.HasValue)
    //            .Select(s => s!.Value)
    //            .ToList();

    //        if (statusList.Any())
    //        {
    //            var travels = await _unitOfWork.Travel.GetByStatusesAsync(statusList);
    //            return Ok(travels);
    //        }
    //    }

    //    var allTrips = await _unitOfWork.Travel.GetAllAsync();
    //    return Ok(allTrips);
    //}

    //[HttpGet("{tripid:int}/detail")]
    //public async Task<IActionResult> GetDetails(int tripid)
    //{
    //    var tripSections = await _unitOfWork.ItinerarySection.GetByTravelIdAsync(tripid);
    //    if (tripSections == null) return NotFound();
    //    var sections = _mapper.Map<List<ItinerarySectionDto>>(tripSections);

    //    return Ok(sections);
    //}


    //[HttpGet("{tripid:int}/sections")]
    //public async Task<IActionResult> GetSections(int tripid)
    //{
    //    var tripSections = await _unitOfWork.ItinerarySection.GetByTravelIdAsync(tripid);
    //    if (tripSections == null) return NotFound();
    //    var sections = _mapper.Map<List<ItinerarySectionDto>>(tripSections);

    //    return Ok(sections);
    //}

    //[HttpGet("{tripid:int}/checklist")]
    //public async Task<IActionResult> GetChecklist(int tripid)
    //{
    //    var tripSections = await _unitOfWork.ItinerarySection.GetByTravelIdAsync(tripid);
    //    if (tripSections == null) return NotFound();
    //    var sections = _mapper.Map<List<ItinerarySectionDto>>(tripSections);

    //    return Ok(sections);
    //}

    //[HttpGet("{tripid:int}/members")]
    //public async Task<IActionResult> GetMembers(int tripid)
    //{
    //    var tripSections = await _unitOfWork.ItinerarySection.GetByTravelIdAsync(tripid);
    //    if (tripSections == null) return NotFound();
    //    var sections = _mapper.Map<List<ItinerarySectionDto>>(tripSections);

    //    return Ok(sections);
    //}

    //[HttpGet("{tripid:int}/settings")]
    //public async Task<IActionResult> GetSettings(int tripid)
    //{
    //    var tripSections = await _unitOfWork.ItinerarySection.GetByTravelIdAsync(tripid);
    //    if (tripSections == null) return NotFound();
    //    var sections = _mapper.Map<List<ItinerarySectionDto>>(tripSections);

    //    return Ok(sections);
    //}
    #endregion

}
