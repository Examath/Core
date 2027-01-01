# <a id="Examath_Core_Environment_AskerOptions"></a> Class AskerOptions

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Representing additional options for this dialog

```csharp
public class AskerOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AskerOptions](Examath.Core.Environment.AskerOptions.md)

## Constructors

### <a id="Examath_Core_Environment_AskerOptions__ctor_System_String_System_Boolean_"></a> AskerOptions\(string, bool\)

Creates a new `AskerOptions` instance

```csharp
public AskerOptions(string title = "Input needed", bool canCancel = false)
```

#### Parameters

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

Sets the title of the dialog window

`canCancel` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether or not the cancel button is visible

## Properties

### <a id="Examath_Core_Environment_AskerOptions_CanCancel"></a> CanCancel

Whether or not the cancel button is visible

```csharp
public bool CanCancel { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Environment_AskerOptions_Title"></a> Title

Sets the title of the dialog window

```csharp
public string Title { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

