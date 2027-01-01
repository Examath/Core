# <a id="Examath_Core_Utils_Between"></a> Class Between

Namespace: [Examath.Core.Utils](Examath.Core.Utils.md)  
Assembly: Examath.Core.dll  

Conditional operator that checks if a value is within a range

```csharp
public static class Between
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Between](Examath.Core.Utils.Between.md)

## Methods

### <a id="Examath_Core_Utils_Between_Exclusive__1___0___0___0_"></a> Exclusive<T\>\(T, T, T\)

Determines whether `target` is between `min` and `max` exclusively

```csharp
public static bool Exclusive<T>(T min, T target, T max) where T : IComparable<T>
```

#### Parameters

`min` T

The minimum value `target` may have

`target` T

The target of the conditional operation

`max` T

The maximum value `target` may have

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

True if `min` &lt; `target` &lt; `max`, false otherwise

#### Type Parameters

`T` 

The `IComparable` object to compare

### <a id="Examath_Core_Utils_Between_Inclusive__1___0___0___0_"></a> Inclusive<T\>\(T, T, T\)

Determines whether `target` is between `min` and `max` inclusively

```csharp
public static bool Inclusive<T>(T min, T target, T max) where T : IComparable<T>
```

#### Parameters

`min` T

The minimum value `target` may have

`target` T

The target of the conditional operation

`max` T

The maximum value `target` may have

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

True if `min` &lt;= `target` &lt;= `max`, false otherwise

#### Type Parameters

`T` 

The `IComparable` object to compare

