using InventoryModule.Models;

namespace InventoryModule.interfaces
{
    /// <summary>
    /// Abstraction over the inventory API. ViewModels depend on this interface,
    /// 
    /// </summary>
    public interface IInventoryApiService
    {
        Task<Result<List<InventoryItem>>> GetInventoryItemsAsync(CancellationToken ct = default);
        Task<Result<InventoryItem>> UpdateQuantityAsync(int itemId, int newQuantity, CancellationToken ct = default);
    }

    /// <summary>
    /// Simple Result wrapper so failures are explicit return values
    /// bubbling up. Makes error handling in the ViewModel a lot cleaner and more testable
    ///
    /// </summary>
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? ErrorMessage { get; }

        private Result(bool isSuccess, T? value, string? errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorMessage = errorMessage;
        }

        public static Result<T> Success(T value) => new(true, value, null);
        public static Result<T> Failure(string errorMessage) => new(false, default, errorMessage);
    }
}
