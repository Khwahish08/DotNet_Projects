using System.Collections.Concurrent;

namespace TaxiBookingSystem.Services.Implementations
{
    public class RideResponseTracker : IRideResponseTracker
    {
        private readonly ConcurrentDictionary<Guid, TaskCompletionSource<bool>> _pendingRequests = new();
        private readonly ILogger<RideResponseTracker> _logger;

        public RideResponseTracker(ILogger<RideResponseTracker> logger)
        {
            _logger = logger;
        }

        public async Task<bool> WaitForResponseAsync(Guid rideRequestId, int timeoutSeconds)
        {
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingRequests[rideRequestId] = tcs;

            _logger.LogInformation("Waiting for response on ride request {RideRequestId} with timeout {TimeoutSeconds}s", rideRequestId, timeoutSeconds);

            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds));
            var completedTask = await Task.WhenAny(tcs.Task, timeoutTask);

            _pendingRequests.TryRemove(rideRequestId, out _);

            if (completedTask == timeoutTask)
            {
                _logger.LogWarning("Ride request {RideRequestId} timed out after {TimeoutSeconds}s", rideRequestId, timeoutSeconds);
                return false;
            }

            var result = await tcs.Task;
            _logger.LogInformation("Ride request {RideRequestId} completed with result {Result}", rideRequestId, result);
            return result;
        }

        public void SetAccepted(Guid rideRequestId)
        {
            if (_pendingRequests.TryGetValue(rideRequestId, out var tcs))
            {
                tcs.TrySetResult(true);
                _logger.LogInformation("Ride request {RideRequestId} marked as accepted", rideRequestId);
            }
        }

        public void SetRejected(Guid rideRequestId)
        {
            if (_pendingRequests.TryGetValue(rideRequestId, out var tcs))
            {
                tcs.TrySetResult(false);
                _logger.LogInformation("Ride request {RideRequestId} marked as rejected", rideRequestId);
            }
        }
    }
}