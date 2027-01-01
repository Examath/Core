# <a id="Examath_Core_Converters_MultiplyConverter"></a> Class MultiplyConverter

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

Multibinding converter for multiplying several values.

```csharp
public class MultiplyConverter : IMultiValueConverter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MultiplyConverter](Examath.Core.Converters.MultiplyConverter.md)

#### Implements

[IMultiValueConverter](https://learn.microsoft.com/dotnet/api/system.windows.data.imultivalueconverter)

## Remarks

Adapted from code by Jason Frank, 2013 https://stackoverflow.com/questions/2186933/wpf-animation-binding-to-the-to-attribute-of-storyboard-animation/14164245#14164245

## Methods

### <a id="Examath_Core_Converters_MultiplyConverter_Convert_System_Object___System_Type_System_Object_System_Globalization_CultureInfo_"></a> Convert\(object\[\], Type, object, CultureInfo\)

Multiplies all `Double` values, and the `parameter` if it is also a `Double`

```csharp
public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
```

#### Parameters

`values` [object](https://learn.microsoft.com/dotnet/api/system.object)\[\]

The values to multiply. Other types are ignored.

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

Not used

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

An optional extra factor

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

Not used

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

The product

### <a id="Examath_Core_Converters_MultiplyConverter_ConvertBack_System_Object_System_Type___System_Object_System_Globalization_CultureInfo_"></a> ConvertBack\(object, Type\[\], object, CultureInfo\)

Not supported

```csharp
public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
```

#### Parameters

`value` [object](https://learn.microsoft.com/dotnet/api/system.object)

`targetTypes` [Type](https://learn.microsoft.com/dotnet/api/system.type)\[\]

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)\[\]

#### Exceptions

 [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

Always thrown

