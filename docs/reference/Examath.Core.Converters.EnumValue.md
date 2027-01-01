# <a id="Examath_Core_Converters_EnumValue"></a> Class EnumValue

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

Simple descriptor that pairs an enum value with a display name.

```csharp
public class EnumValue
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EnumValue](Examath.Core.Converters.EnumValue.md)

## Constructors

### <a id="Examath_Core_Converters_EnumValue__ctor_System_Object_System_String_"></a> EnumValue\(object, string\)

Creates a new `EnumValue`.

```csharp
public EnumValue(object value, string displayName)
```

#### Parameters

`value` [object](https://learn.microsoft.com/dotnet/api/system.object)

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="Examath_Core_Converters_EnumValue_Label"></a> Label

The user-facing display name for the value.

```csharp
public string Label { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Converters_EnumValue_Value"></a> Value

The underlying enum value.

```csharp
public object Value { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

## Methods

### <a id="Examath_Core_Converters_EnumValue_ToString"></a> ToString\(\)

Returns the `Label`.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

