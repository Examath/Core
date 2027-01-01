# <a id="Examath_Core_Environment_AskerGroupOptions"></a> Class AskerGroupOptions

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents the options of an `AskerGroup`

```csharp
public class AskerGroupOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AskerGroupOptions](Examath.Core.Environment.AskerGroupOptions.md)

## Constructors

### <a id="Examath_Core_Environment_AskerGroupOptions__ctor_System_String_System_Boolean_"></a> AskerGroupOptions\(string, bool\)

Creates a new `AskerGroupOptions` instance

```csharp
public AskerGroupOptions(string header = "Group", bool isExpanded = false)
```

#### Parameters

`header` [string](https://learn.microsoft.com/dotnet/api/system.string)

The heading of the group

`isExpanded` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether the group starts expanded

## Properties

### <a id="Examath_Core_Environment_AskerGroupOptions_Header"></a> Header

Gets the heading of the group

```csharp
public string Header { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_AskerGroupOptions_IsExpanded"></a> IsExpanded

Gets whether the group starts expanded

```csharp
public bool IsExpanded { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

