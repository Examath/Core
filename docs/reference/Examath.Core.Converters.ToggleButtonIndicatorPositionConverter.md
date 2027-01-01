# <a id="Examath_Core_Converters_ToggleButtonIndicatorPositionConverter"></a> Class ToggleButtonIndicatorPositionConverter

Namespace: [Examath.Core.Converters](Examath.Core.Converters.md)  
Assembly: Examath.Core.dll  

Class to support animation of the ToggleButton

```csharp
public class ToggleButtonIndicatorPositionConverter : IMultiValueConverter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ToggleButtonIndicatorPositionConverter](Examath.Core.Converters.ToggleButtonIndicatorPositionConverter.md)

#### Implements

[IMultiValueConverter](https://learn.microsoft.com/dotnet/api/system.windows.data.imultivalueconverter)

## Methods

### <a id="Examath_Core_Converters_ToggleButtonIndicatorPositionConverter_Convert_System_Object___System_Type_System_Object_System_Globalization_CultureInfo_"></a> Convert\(object\[\], Type, object, CultureInfo\)

Takes in desired position and height of element, 
and returns the thickness required to drive the margin of the
contrast style toggle button

```csharp
public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
```

#### Parameters

`values` [object](https://learn.microsoft.com/dotnet/api/system.object)\[\]

First value should be the double indicating position. 
Second value should be a double indicating actual height of the control.

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

`parameter` [object](https://learn.microsoft.com/dotnet/api/system.object)

`culture` [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)

### <a id="Examath_Core_Converters_ToggleButtonIndicatorPositionConverter_ConvertBack_System_Object_System_Type___System_Object_System_Globalization_CultureInfo_"></a> ConvertBack\(object, Type\[\], object, CultureInfo\)

Not implemented.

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

