using System;
using Microsoft.AspNetCore.Mvc;
using MortgageLoanAPI.DTOs;
using MortgageLoanAPI.Services;

namespace MortgageLoanAPI.Controllers;

/// <summary>
/// Controller for loan-related API endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LoanController : ControllerBase
{
    private readonly ILoanCalculationService _loanCalculationService;
    private readonly ICallbackRequestService _callbackRequestService;
    private readonly ILogger<LoanController> _logger;

    public LoanController(
        ILoanCalculationService loanCalculationService,
        ICallbackRequestService callbackRequestService,
        ILogger<LoanController> logger)
    {
        _loanCalculationService = loanCalculationService;
        _callbackRequestService = callbackRequestService;
        _logger = logger;
    }

    /// <summary>
    /// POST api/loan/calculate
    /// Calculates loan eligibility and maximum loan amount based on customer income
    /// </summary>
    /// <param name="request">Loan calculation request with customer financial details</param>
    /// <returns>Loan calculation response with results and assumptions</returns>
    /// <response code="200">Returns calculated loan details</response>
    /// <response code="400">If request data is invalid</response>
    /// <response code="500">If server error occurs during calculation</response>
    [HttpPost("calculate")]
    public async Task<ActionResult<LoanResponseDto>> CalculateLoan(
        [FromBody] LoanRequestDto request)
    {
        try
        {
            _logger.LogInformation("Received loan calculation request");

            // Validate request
            if (!ModelState.IsValid)
            {
                return BadRequest(new 
                { 
                    message = "Invalid request data",
                    errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            // Call service
            var result = await _loanCalculationService.CalculateLoanAsync(request);

            _logger.LogInformation(
                $"Loan calculation completed. LoanRequestId: {result.LoanRequestId}");

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning($"Bad request: {ex.Message}");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error calculating loan: {ex.Message}");
            return StatusCode(500, new 
            { 
                message = "An error occurred while calculating loan",
                details = ex.Message 
            });
        }
    }

    /// <summary>
    /// POST api/loan/callback-request
    /// Creates a callback request from customer for further assistance
    /// </summary>
    /// <param name="request">Callback request with customer contact information</param>
    /// <returns>Confirmation of callback request creation</returns>
    /// <response code="201">If callback request is created successfully</response>
    /// <response code="400">If request data is invalid</response>
    /// <response code="404">If loan result not found</response>
    /// <response code="500">If server error occurs</response>
    [HttpPost("callback-request")]
    public async Task<ActionResult<object>> CreateCallbackRequest(
        [FromBody] CallbackRequestDto request)
    {
        try
        {
            _logger.LogInformation(
                $"Received callback request for LoanResultId: {request.LoanResultId}");

            if (!ModelState.IsValid)
            {
                return BadRequest(new 
                { 
                    message = "Invalid request data",
                    errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.PhoneNumber) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new 
                { 
                    message = "FullName, PhoneNumber, and Email are required"
                });
            }

            var callbackRequest = await _callbackRequestService
                .CreateCallbackRequestAsync(request);

            _logger.LogInformation(
                $"Callback request created. CallbackRequestId: {callbackRequest.Id}");

            return CreatedAtAction(nameof(CreateCallbackRequest), 
                new { id = callbackRequest.Id },
                new
                {
                    id = callbackRequest.Id,
                    message = "Callback request created successfully. We will contact you shortly.",
                    loanResultId = callbackRequest.LoanResultId,
                    createdAt = callbackRequest.CreatedAt
                });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning($"Loan result not found: {ex.Message}");
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating callback request: {ex.Message}");
            return StatusCode(500, new 
            { 
                message = "An error occurred while creating callback request",
                details = ex.Message 
            });
        }
    }

    /// <summary>
    /// GET api/loan/health
    /// Health check endpoint
    /// </summary>
    /// <returns>Health status</returns>
    [HttpGet("health")]
    public ActionResult<object> HealthCheck()
    {
        return Ok(new 
        { 
            status = "healthy",
            timestamp = DateTime.UtcNow
        });
    }
}
