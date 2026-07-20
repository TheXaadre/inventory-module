# Inventory Management Module — Architecture Notes

## Structure
```
Models/       -> InventoryItem, UpdateQuantityRequest (plain DTOs)
Services/     -> IInventoryApiService (abstraction), InventoryApiService (real HTTP),
                  MockInventoryApiService (in-memory, used for this exercise)
ViewModels/   -> InventoryListViewModel, InventoryDetailViewModel (MVVM, CommunityToolkit.Mvvm)
Views/        -> InventoryListPage, InventoryDetailPage (XAML, no logic beyond binding)
Tests/        -> xUnit + Moq tests for ViewModel business logic
```

## Key decisions

**Separation of concerns.** Views only bind — no business logic in code-behind.
ViewModels never touch HttpClient directly; they depend on `IInventoryApiService`.
This is what makes the ViewModels unit-testable without spinning up a real HTTP
stack or a UI.

**Result<T> instead of exceptions for expected failures.** API failures (network,
non-2xx, timeout) are modeled as a `Result<T>` return value rather than relying on
callers to catch exceptions. It makes error handling explicit and testable — a
test can assert on `result.IsSuccess` without needing to trigger a real exception.

**DI throughout.** Services, ViewModels, and Pages are all resolved via the
built-in .NET DI container (`MauiProgram.cs`). Swapping `MockInventoryApiService`
for the real `InventoryApiService` is a one-line change with zero impact on
ViewModels or Views — this is the Dependency Inversion Principle (the "D" in
SOLID) in practice.

**Mock API instead of DB.** Per the instructions, no DB layer is implemented.
`MockInventoryApiService` simulates the REST API in memory, including simulated
latency, so the app behaves realistically without a real backend.

**Shell navigation with query properties.** `GoToAsync` passes `ItemId` as a
route parameter; `InventoryDetailViewModel` picks it up via `[QueryProperty]`
and loads the item itself, rather than passing a full object reference across
pages. Keeps navigation decoupled from a specific item instance.

## What I'd add with more time
- A `IConnectivityService` abstraction over `Connectivity.Current` for a genuinely
  testable "are we online" check before hitting the API.
- Optimistic UI update on save, with rollback on failure.
- A proper toast/snackbar via a platform-specific service rather than
  `DisplayAlert`, since MAUI doesn't ship a built-in toast API.
- Validation as a small dedicated class (`QuantityValidator`) if rules grew
  beyond "not negative" — e.g. max quantity, business-specific constraints.
