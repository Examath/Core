# <a id="Examath_Core_Utils_HSV"></a> Class HSV

Namespace: [Examath.Core.Utils](Examath.Core.Utils.md)  
Assembly: Examath.Core.dll  

Helper class to convert from HSV to RGB values,
and generate random colors using the HSV space

```csharp
public class HSV
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HSV](Examath.Core.Utils.HSV.md)

## Methods

### <a id="Examath_Core_Utils_HSV_GetRandomColor_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_System_Random_"></a> GetRandomColor\(float, float, float, float, float, float, Random?\)

Generate a random color

```csharp
public static Color GetRandomColor(float hueMin = 0, float hueMax = 360, float saturationMin = 0.7, float saturationMax = 1, float valueMin = 0.7, float valueMax = 1, Random? random = null)
```

#### Parameters

`hueMin` [float](https://learn.microsoft.com/dotnet/api/system.single)

Minimum hue between 0 and 360 degrees

`hueMax` [float](https://learn.microsoft.com/dotnet/api/system.single)

Maximum hue between 0 and 360 degrees

`saturationMin` [float](https://learn.microsoft.com/dotnet/api/system.single)

Minimum chroma between 0 and 1

`saturationMax` [float](https://learn.microsoft.com/dotnet/api/system.single)

Maximum chroma between 0 and 1

`valueMin` [float](https://learn.microsoft.com/dotnet/api/system.single)

Minimum rightness between 0 and 1

`valueMax` [float](https://learn.microsoft.com/dotnet/api/system.single)

Maximum rightness between 0 and 1

`random` [Random](https://learn.microsoft.com/dotnet/api/system.random)?

Override the Random Number Generator

#### Returns

 [Color](https://learn.microsoft.com/dotnet/api/system.windows.media.color)

A `Color`

### <a id="Examath_Core_Utils_HSV_ToColor_System_Single_System_Single_System_Single_System_Single_"></a> ToColor\(float, float, float, float\)

Creates a color using specified HSVA values.

```csharp
public static Color ToColor(float hue, float saturation, float value, float alpha = 1)
```

#### Parameters

`hue` [float](https://learn.microsoft.com/dotnet/api/system.single)

Hue between 0 and 360 degrees

`saturation` [float](https://learn.microsoft.com/dotnet/api/system.single)

Chroma between 0 and 1

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

Brightness between 0 and 1

`alpha` [float](https://learn.microsoft.com/dotnet/api/system.single)

Transparency between 0 and 1

#### Returns

 [Color](https://learn.microsoft.com/dotnet/api/system.windows.media.color)

A `Color`

#### Remarks

From https://stackoverflow.com/a/1626232/10701111

