# <a id="Examath_Core_Converters_EqualityConverter"></a> Class EqualityConverter

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

Checks whether the bound value is equal to the converter parameter.

```csharp
public class EqualityConverter : IValueConverter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EqualityConverter](Examath.Core.Converters.EqualityConverter.md)

#### Implements

[IValueConverter](https://learn.microsoft.com/dotnet/api/system.windows.data.ivalueconverter)

## Remarks

Returns <code>Equals(value, parameter)</code>

## Methods

### <a id="Examath_Core_Converters_EqualityConverter_Convert_System_Object_System_Type_System_Object_System_Globalization_CultureInfo_"></a> Convert\(object, Type, object, CultureInfo\)

Checks whether `value` equals `parameter`

```csharp
public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
```

#### Parameters

`value` [object](https://learn.microsoft.com/dotnet/api/system.object)

The bound value to check

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

Not used. The result is always a `Boolean`.

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

What to check against

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

Not used

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

<code>Equals(value, parameter)</code>, so both must have the same type

### <a id="Examath_Core_Converters_EqualityConverter_ConvertBack_System_Object_System_Type_System_Object_System_Globalization_CultureInfo_"></a> ConvertBack\(object, Type, object, CultureInfo\)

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

