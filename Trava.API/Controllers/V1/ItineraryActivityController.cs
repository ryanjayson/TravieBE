using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Trava.Application.Services;
using Trava.Core.Dto;
using Trava.Core.Interfaces.Services;

namespace Trava.API.Controllers.V1;

[ApiController]
[Route("api/[controller]")]
public class ItineraryActivityController : ControllerBase
{
    private readonly IItineraryActivityService _itinerayActivityService;

    public ItineraryActivityController(
        IItineraryActivityService itinerayActivityService
    )
    {
        _itinerayActivityService = itinerayActivityService;
    }


    #region Post

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Post([FromBody] ItineraryActivityDto activity)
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

        var result = await _itinerayActivityService.AddOrUpdateItineraryActivity(activity);

        if (result.IsSuccess)
        {
            //TODO add mapping to result data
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
        await _itinerayActivityService.UpdateSortPosition(request);
        //return Ok(new { newSortOrder = request.SortOrder });
        return Ok();
    }

    #endregion

    #region Put
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put([FromBody] ItineraryActivityDto activity)
    {
        var result = await _itinerayActivityService.AddOrUpdateItineraryActivity(activity);
        return Ok(new { result });

    }
    #endregion

    #region Get

    //[HttpGet("/section/{id:int}")]
    //public async Task<IActionResult> GetBySectionId(int id)
    //{
    //    var activityResponse = await _itinerayActivityService.GetItineraryActivity(id);

    //    if (activityResponse == null)
    //    {
    //        return NotFound();
    //    }

    //    return Ok(activityResponse);
    //}


    //[HttpGet("{id:int}")]
    //public async Task<IActionResult> Get(int id)
    //{
    //    var activityResponse = await _itinerayActivityService.GetItineraryActivity(id);

    //    if (activityResponse == null)
    //    {
    //        return NotFound();
    //    }

    //    return Ok(activityResponse);
    //}
    #endregion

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
        var activityResponse = await _itinerayActivityService.GetItineraryActivity(id);

        if (activityResponse == null)
        {
            return NotFound();
        }
        return Ok(activityResponse);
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

        var result = await _itinerayActivityService.DeleteItineraryActivity(id);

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
