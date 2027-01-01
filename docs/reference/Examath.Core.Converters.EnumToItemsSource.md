# <a id="Examath_Core_Converters_EnumToItemsSource"></a> Class EnumToItemsSource

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

A XAML markup extension that exposes the values of an enum type as an
enumerable of descriptors (Value + Label). Useful for binding enum
values to ItemsControl-based controls such as ComboBox.

```csharp
public class EnumToItemsSource : MarkupExtension
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MarkupExtension](https://learn.microsoft.com/dotnet/api/system.windows.markup.markupextension) ← 
[EnumToItemsSource](Examath.Core.Converters.EnumToItemsSource.md)

## Remarks

Based on https://stackoverflow.com/a/17405771/10701111

## Constructors

### <a id="Examath_Core_Converters_EnumToItemsSource__ctor"></a> EnumToItemsSource\(\)

Initializes an empty `EnumToItemsSource`

```csharp
public EnumToItemsSource()
```

### <a id="Examath_Core_Converters_EnumToItemsSource__ctor_System_Type_"></a> EnumToItemsSource\(Type\)

Initializes a new instance of `EnumToItemsSource` for the
specified `type`.

```csharp
public EnumToItemsSource(Type type)
```

#### Parameters

`type` [Type](https://learn.microsoft.com/dotnet/api/system.type)

The enum `Type` to expose. Cannot be null.

#### Exceptions

 [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

Thrown when `type` is null.

 [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

Thrown when `type` is not an enum.

## Methods

### <a id="Examath_Core_Converters_EnumToItemsSource_ProvideValue_System_IServiceProvider_"></a> ProvideValue\(IServiceProvider\)

Returns an enumerable of `EnumValue` instances representing
each value of the configured enum type. Suitable for use as an
ItemsSource in XAML bindings.

```csharp
public override object? ProvideValue(IServiceProvider serviceProvider)
```

#### Parameters

`serviceProvider` [IServiceProvider](https://learn.microsoft.com/dotnet/api/system.iserviceprovider)

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

