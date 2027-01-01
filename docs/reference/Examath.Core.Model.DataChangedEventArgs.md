# <a id="Examath_Core_Model_DataChangedEventArgs"></a> Class DataChangedEventArgs

Namespace: [Examath.Core.Model](Examath.Core.Model.md)  
Assembly: Examath.Core.dll  

Represents an event argument for when critical data is changed

```csharp
public class DataChangedEventArgs
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DataChangedEventArgs](Examath.Core.Model.DataChangedEventArgs.md)

## Constructors

### <a id="Examath_Core_Model_DataChangedEventArgs__ctor_System_Object_System_String_"></a> DataChangedEventArgs\(object?, string?\)

Creates a simple `DataChangedEventArgs` with a target `obj` and `property`

```csharp
public DataChangedEventArgs(object? obj, string? property)
```

#### Parameters

`obj` [object](https://learn.microsoft.com/dotnet/api/system.object)?

The object that was modified

`property` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The property of `obj` that was modified

## Properties

### <a id="Examath_Core_Model_DataChangedEventArgs_Created"></a> Created

Gets when the change was made

```csharp
public DateTime Created { get; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="Examath_Core_Model_DataChangedEventArgs_Object"></a> Object

Gets the object that was modified

```csharp
public object? Object { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

### <a id="Examath_Core_Model_DataChangedEventArgs_Property"></a> Property

Gets the property that was changed

```csharp
public string? Property { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="Examath_Core_Model_DataChangedEventArgs_ToString"></a> ToString\(\)

Returns the string representation of this event

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

