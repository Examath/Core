# <a id="Examath_Core_Extensions_Extensions"></a> Class Extensions

Namespace: [Examath.Core.Extensions](Examath.Core.Extensions.md)  
Assembly: Examath.Core.dll  

Useful extension methods

```csharp
public static class Extensions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Extensions](Examath.Core.Extensions.Extensions.md)

## Methods

### <a id="Examath_Core_Extensions_Extensions_IsASONull_System_String_"></a> IsASONull\(string\)

Checks whether this string is null or in the ASO format for null reference

```csharp
public static bool IsASONull(this string value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)

the string to check

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

True if `value` parameter is either `IsNullOrEmpty`or is the string "null"

