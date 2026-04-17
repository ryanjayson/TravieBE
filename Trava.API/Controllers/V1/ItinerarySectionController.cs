using Microsoft.AspNetCore.Mvc;
using Trava.Application.Services;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Services;
using Trava.Domain.Interfaces;

namespace Trava.API.Controllers.V1;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ItinerarySectionController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IItinerarySectionsService _itinerarySectionsService;

    public ItinerarySectionController(
        IUnitOfWork unitOfWork,
        IItinerarySectionsService itinerarySectionsService
    )
    {
        _unitOfWork = unitOfWork;
        _itinerarySectionsService = itinerarySectionsService;
    }

    #region Post
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Post([FromBody] ItinerarySectionDto model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        //TODO
        // Optional: Add Authorization/Authentication check (e.g., check user ID)
        // if (!User.Identity.IsAuthenticated)
        // {
        //     return Unauthorized();
        // }

        // 2. Service Execution
        var result = await _itinerarySectionsService.AddOrUpdateItinerarySection(model);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(Get), new { id = result.Data?.Id }, result);
        }
        else
        {
            return BadRequest(new { Error = result.ErrorMessage });
        }
    }

    [HttpPost("move")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MoveActivity([FromBody] ItinerarySectionOrActivityUpdateSortDto request)
    {
        await _itinerarySectionsService.UpdateSortPosition(request);
        //return Ok(new { newSortOrder = request.SortOrder });
        return Ok();
    }


    #endregion

    #region Put
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put([FromBody] ItinerarySectionDto model)
    {
        var result = await _itinerarySectionsService.AddOrUpdateItinerarySection(model);

        if (!result.IsSuccess)
        {
            return BadRequest(result.ErrorMessage);
        }

        // Standard REST response for a successful PUT that modifies a resource
        return NoContent(); // 204 No Content is ideal when returning no body


    }
    #endregion

    #region Get
    [HttpGet("{tripid}")]
    public async Task<IActionResult> GetTripSectionsAndActivities(int tripId)
    {
        var tripSections = await _unitOfWork.ItinerarySection.GetByTravelIdAsync(tripId);
        if (tripSections == null) return NotFound();
        return Ok(tripSections);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var trip = await _unitOfWork.ItinerarySection.GetByIdAsync(id);
        if (trip == null) return NotFound();
        return Ok(trip);
    }

    [HttpGet("{sectionid:int}/activities")]
    public async Task<IActionResult> GetSectionActivities(int sectionid)
    {
        var sectionActivities = await _unitOfWork.ItineraryActivity.GetAllAsync();
        if (sectionActivities == null) return NotFound();
        return Ok(sectionActivities);
    }

    #endregion

    #region DELETE

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] // Success
    [ProducesResponseType(StatusCodes.Status404NotFound)] // Resource not found
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // Bad input/validation
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid ID provided. ID must be a positive integer.");
        }

        var result = await _itinerarySectionsService.DeleteItinerarySection(id);

        if (!result.IsSuccess)
        {
            // If the service indicates the resource wasn't found (e.g., trying to delete ID 999)
            if (result.ErrorType == ErrorType.NotFound) // Assuming you use a structured error type
            {
                // DELETE is idempotent: returning 404 or 204 are both acceptable if the resource doesn't exist.
                // Returning 204 is often cleaner to confirm the state matches the request (it's gone).
                return NoContent();
            }

            // Handle other specific errors (e.g., dependency errors)
            return BadRequest(result.ErrorMessage);
        }

        // 4. Success Response: 204 No Content
        // This is the ideal response for a successful DELETE that does not return a body.
        return NoContent();
    }
    #endregion

}
