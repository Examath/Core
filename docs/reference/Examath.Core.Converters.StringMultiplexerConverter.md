# <a id="Examath_Core_Converters_StringMultiplexerConverter"></a> Class StringMultiplexerConverter

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

Picks one of several strings in the converter parameter using a boolean or integer value

```csharp
public class StringMultiplexerConverter : IValueConverter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StringMultiplexerConverter](Examath.Core.Converters.StringMultiplexerConverter.md)

#### Implements

[IValueConverter](https://learn.microsoft.com/dotnet/api/system.windows.data.ivalueconverter)

## Fields

### <a id="Examath_Core_Converters_StringMultiplexerConverter_Separator"></a> Separator

The separator used in the parameter

```csharp
public const char Separator = '|'
```

#### Field Value

 [char](https://learn.microsoft.com/dotnet/api/system.char)

## Methods

### <a id="Examath_Core_Converters_StringMultiplexerConverter_Convert_System_Object_System_Type_System_Object_System_Globalization_CultureInfo_"></a> Convert\(object, Type, object, CultureInfo\)

Multiplexes the `value` with the `parameter`

```csharp
public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
```

#### Parameters

`value` [object](https://learn.microsoft.com/dotnet/api/system.object)

The boolean or integer value to multiplex with

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

Not used

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

A string with multiplexer outputs separated by '|' `Separator`

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

Not used

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

The chosen string. False and true select the first and second.

### <a id="Examath_Core_Converters_StringMultiplexerConverter_ConvertBack_System_Object_System_Type_System_Object_System_Globalization_CultureInfo_"></a> ConvertBack\(object, Type, object, CultureInfo\)

Not supported

```csharp
public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
```

#### Parameters

`value` [object](https://learn.microsoft.com/dotnet/api/system.object)

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

#### Exceptions

 [NotImplementedException](https://learn.microsoft.com/dotnet/api/system.notimplementedexception)

Always thrown

