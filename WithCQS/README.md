# With CQS Example

## Overview
This example demonstrates **proper Command-Query Separation** and its benefits.

## The Solution

### Commands (ShoppingCartCommands.cs)

All commands change state and return `void`:

```csharp
public void AddItem(string productId, int quantity, decimal price)
{
    var newItem = new CartItem { ... };
    _items.Add(newItem);
    // No return - it's a command!
}

public void RemoveItem(string productId)
{
    var item = _items.FirstOrDefault(i => i.ProductId == productId);
    if (item != null)
    {
        _items.Remove(item);
    }
    // Returns void - purely changes state
}
```

### Queries (ShoppingCartQueries.cs)

All queries return data without any side effects:

```csharp
public int GetItemCount()
{
    return _items.Count;
    // Pure query - no state changes
}

public decimal GetTotalPrice()
{
    return _items.Sum(item => item.Price * item.Quantity);
    // Calculates and returns - doesn't modify anything
}
```

## Architecture

```
ShoppingCartCommands          ShoppingCartQueries
    (State Changes)              (Data Retrieval)
         ↓                              ↓
    AddItem()                      GetItemCount()
    RemoveItem()                   GetTotalPrice()
    ClearCart()                    GetAllItems()
    UpdateQuantity()               HasItem()
         ↓                              ↓
    [Shared Data: List<CartItem>]
```

## Benefits Demonstrated

✅ **Predictability**
- Call `GetItemCount()` 100 times → Same result every time
- No surprises or hidden behavior

✅ **No Hidden Side Effects**
- Queries are pure functions
- Commands explicitly change state
- Clear separation of concerns

✅ **Easy Debugging**
- Safely inspect state with queries
- No risk of changing data while debugging

✅ **Better Testability**
- Test commands: Verify state changes
- Test queries: Verify returned data
- No need to test both in every method

✅ **Thread Safety**
- Queries can run concurrently
- Only commands need synchronization

✅ **Caching Opportunities**
- Query results can be cached
- Cache invalidation only on commands

## Running the Example

```bash
dotnet build
dotnet run
```

## What You'll See

The output demonstrates:
- Commands that modify state (return void)
- Queries that retrieve data (no side effects)
- Predictable behavior when calling queries multiple times
- Clear separation making code easy to understand

## Key Takeaway

✅ By separating commands and queries, we create predictable, maintainable code where:
- Commands explicitly change state
- Queries safely return data
- No hidden surprises or side effects

This is the power of Command-Query Separation!
