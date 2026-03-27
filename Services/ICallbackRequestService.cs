using MortgageLoanAPI.Data;
using MortgageLoanAPI.DTOs;
using MortgageLoanAPI.Models;
using Microsoft.Extensions.Logging;

namespace MortgageLoanAPI.Services;

/// <summary>
/// Interface for callback request service
/// </summary>
public interface ICallbackRequestService
{
    Task<CallbackRequest> CreateCallbackRequestAsync(CallbackRequestDto request);
}

/// <summary>
/// Service for handling callback requests from customers
/// </summary>
public class CallbackRequestService : ICallbackRequestService
{
    private readonly MortgageDbContext _dbContext;
    private readonly ILogger<CallbackRequestService> _logger;

    public CallbackRequestService(
        MortgageDbContext dbContext,
        ILogger<CallbackRequestService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new callback request and stores in database
    /// </summary>
    public async Task<CallbackRequest> CreateCallbackRequestAsync(CallbackRequestDto request)
    {
        _logger.LogInformation($"Creating callback request for {request.FullName}");

        try
        {
            // Validate that loan result exists
            var loanResult = await _dbContext.LoanResults
                .FindAsync(request.LoanResultId);

            if (loanResult == null)
            {
                throw new InvalidOperationException(
                    $"LoanResult with ID {request.LoanResultId} not found");
            }

            var callbackRequest = new CallbackRequest
            {
                LoanResultId = request.LoanResultId,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                Message = request.Message,
                IsProcessed = false
            };

            _dbContext.CallbackRequests.Add(callbackRequest);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation(
                $"Callback request created with ID: {callbackRequest.Id}");

            return callbackRequest;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating callback request: {ex.Message}");
            throw;
        }
    }
}
