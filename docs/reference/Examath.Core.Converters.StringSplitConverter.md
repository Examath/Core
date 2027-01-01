# <a id="Examath_Core_Converters_StringSplitConverter"></a> Class StringSplitConverter

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

Splits a string and returns one of its parts

```csharp
public class StringSplitConverter : IValueConverter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StringSplitConverter](Examath.Core.Converters.StringSplitConverter.md)

#### Implements

[IValueConverter](https://learn.microsoft.com/dotnet/api/system.windows.data.ivalueconverter)

## Methods

### <a id="Examath_Core_Converters_StringSplitConverter_Convert_System_Object_System_Type_System_Object_System_Globalization_CultureInfo_"></a> Convert\(object, Type, object, CultureInfo\)

Splits `value` and returns one part

```csharp
public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
```

#### Parameters

`value` [object](https://learn.microsoft.com/dotnet/api/system.object)

The value to split. Must not be null.

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

Not used

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

A `StringSplitConverterParameter`. Otherwise the text before the first space is returned.

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

Not used

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

The chosen part, or the last part if there are too few

### <a id="Examath_Core_Converters_StringSplitConverter_ConvertBack_System_Object_System_Type_System_Object_System_Globalization_CultureInfo_"></a> ConvertBack\(object, Type, object, CultureInfo\)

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

