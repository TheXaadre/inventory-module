using InventoryModule.interfaces;
using InventoryModule.Models;
using System.Net.Http.Json;

namespace InventoryModule.Services
{
    /// <summary>
    /// Real implementation, talking to the REST API via a typed HttpClient
    /// (registered through AddHttpClient in MauiProgram.cs, so BaseAddress
    /// and any auth headers are configured in one place).
    /// </summary>
    public class InventoryApiService : IInventoryApiService
    {
        private readonly HttpClient _httpClient;

        public InventoryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Result<List<InventoryItem>>> GetInventoryItemsAsync(CancellationToken ct = default)
        {
            try
            {
                var items = await _httpClient.GetFromJsonAsync<List<InventoryItem>>("api/inventory", ct);
                return Result<List<InventoryItem>>.Success(items ?? new List<InventoryItem>());
            }
            catch (HttpRequestException ex)
            {
                return Result<List<InventoryItem>>.Failure($"Network error: {ex.Message}");
            }
            catch (TaskCanceledException)
            {
                return Result<List<InventoryItem>>.Failure("Request timed out.");
            }
            catch (Exception ex)
            {
                return Result<List<InventoryItem>>.Failure($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<InventoryItem>> UpdateQuantityAsync(int itemId, int newQuantity, CancellationToken ct = default)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync(
                    $"api/inventory/{itemId}",
                    new UpdateQuantityRequest { CurrentQuantity = newQuantity },
                    ct);

                if (!response.IsSuccessStatusCode)
                {
                    return Result<InventoryItem>.Failure($"API returned {(int)response.StatusCode}: {response.ReasonPhrase}");
                }

                var updated = await response.Content.ReadFromJsonAsync<InventoryItem>(cancellationToken: ct);
                return Result<InventoryItem>.Success(updated!);
            }
            catch (HttpRequestException ex)
            {
                return Result<InventoryItem>.Failure($"Network error: {ex.Message}");
            }
            catch (TaskCanceledException)
            {
                return Result<InventoryItem>.Failure("Request timed out.");
            }
            catch (Exception ex)
            {
                return Result<InventoryItem>.Failure($"Unexpected error: {ex.Message}");
            }
        }
    }
}
