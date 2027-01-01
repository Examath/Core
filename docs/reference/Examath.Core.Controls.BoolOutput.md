# <a id="Examath_Core_Controls_BoolOutput"></a> Class BoolOutput

Namespace: [Examath.Core.Controls](Examath.Core.Controls.md)  
Assembly: Examath.Core.dll  

A label that is coloured when true

```csharp
public class BoolOutput : Control, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DispatcherObject](https://learn.microsoft.com/dotnet/api/system.windows.threading.dispatcherobject) ← 
[DependencyObject](https://learn.microsoft.com/dotnet/api/system.windows.dependencyobject) ← 
[Visual](https://learn.microsoft.com/dotnet/api/system.windows.media.visual) ← 
[UIElement](https://learn.microsoft.com/dotnet/api/system.windows.uielement) ← 
[FrameworkElement](https://learn.microsoft.com/dotnet/api/system.windows.frameworkelement) ← 
[Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control) ← 
[BoolOutput](Examath.Core.Controls.BoolOutput.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient)

## Fields

### <a id="Examath_Core_Controls_BoolOutput_IsCheckedProperty"></a> IsCheckedProperty

Backing property for `IsChecked`: 
Gets or sets whether the output is 'on'

```csharp
public static readonly DependencyProperty IsCheckedProperty
```

#### Field Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

### <a id="Examath_Core_Controls_BoolOutput_TextProperty"></a> TextProperty

Backing property for `Text`: 
Gets or sets the text displayed on the control

```csharp
public static readonly DependencyProperty TextProperty
```

#### Field Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

### <a id="Examath_Core_Controls_BoolOutput_TrueTextProperty"></a> TrueTextProperty

Backing property for `TrueText`: 
Gets or sets the text displayed when `IsChecked` is false.

```csharp
public static readonly DependencyProperty TrueTextProperty
```

#### Field Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

## Properties

### <a id="Examath_Core_Controls_BoolOutput_IsChecked"></a> IsChecked

Gets or sets whether the output is 'on'

```csharp
public bool IsChecked { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Controls_BoolOutput_Text"></a> Text

Gets or sets the text displayed on the control

```csharp
public string Text { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Controls_BoolOutput_TrueText"></a> TrueText

Gets or sets the text displayed when `IsChecked` is false.

```csharp
public string? TrueText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Remarks

If `TrueText` is null then `Text` is displayed always.

