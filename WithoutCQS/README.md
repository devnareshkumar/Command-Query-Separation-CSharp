# Without CQS Example

## Overview
This example demonstrates **violations of the Command-Query Separation principle** and the problems they cause.

## The Problems

### 1. GetAndRemoveFirstItem() - Query with Side Effect

```csharp
public CartItem GetAndRemoveFirstItem()
{
    if (_items.Count == 0)
        return null;

    var item = _items[0];
    _items.RemoveAt(0);  // Hidden side effect!
    return item;
}
```

**Problem**: Method name suggests it's querying for the first item, but it also removes it from the cart. This is unpredictable and breaks CQS.

### 2. AddItem() - Command that Returns Data

```csharp
public CartItem AddItem(string productId, int quantity, decimal price)
{
    var newItem = new CartItem { ... };
    _items.Add(newItem);  // State change
    return newItem;  // Also returns data
}
```

**Problem**: Method changes state (adding to cart) AND returns data (the added item). This violates CQS by mixing responsibilities.

### 3. GetItemCount() - Query with Hidden Side Effect

```csharp
public int GetItemCount()
{
    _items.RemoveAll(item => item.IsExpired());  // Hidden cleanup!
    return _items.Count;
}
```

**Problem**: Appears to be a simple query but secretly removes expired items. Calling it twice might return different values!

## Issues Demonstrated

❌ **Unpredictable Behavior** - Same method call produces different results  
❌ **Hidden Side Effects** - Queries that secretly modify state  
❌ **Difficult Debugging** - Can't safely inspect state  
❌ **Hard to Test** - Queries aren't pure functions  
❌ **Poor Maintainability** - Unclear what each method really does

## Running the Example

```bash
dotnet build
dotnet run
```

## What You'll See

The output demonstrates:
- How `GetItemCount()` can return different values on consecutive calls
- How `GetAndRemoveFirstItem()` removes items while "just checking"
- Why this makes code unpredictable and hard to maintain

## Key Takeaway

⚠️ Mixing commands and queries creates confusing, unpredictable code that's hard to debug and maintain.

👉 See the `WithCQS` example for the correct approach!
