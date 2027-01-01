# <a id="Examath_Core_Controls_DirectoryPicker"></a> Class DirectoryPicker

Namespace: [Examath.Core.Controls](Examath.Core.Controls.md)  
Assembly: Examath.Core.dll  

Represents a control for picking directories

```csharp
public class DirectoryPicker : Control, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DispatcherObject](https://learn.microsoft.com/dotnet/api/system.windows.threading.dispatcherobject) ← 
[DependencyObject](https://learn.microsoft.com/dotnet/api/system.windows.dependencyobject) ← 
[Visual](https://learn.microsoft.com/dotnet/api/system.windows.media.visual) ← 
[UIElement](https://learn.microsoft.com/dotnet/api/system.windows.uielement) ← 
[FrameworkElement](https://learn.microsoft.com/dotnet/api/system.windows.frameworkelement) ← 
[Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control) ← 
[DirectoryPicker](Examath.Core.Controls.DirectoryPicker.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient)

## Fields

### <a id="Examath_Core_Controls_DirectoryPicker_DirectoryChangedEvent"></a> DirectoryChangedEvent

When `Directory` is changed

```csharp
public static readonly RoutedEvent DirectoryChangedEvent
```

#### Field Value

 [RoutedEvent](https://learn.microsoft.com/dotnet/api/system.windows.routedevent)

### <a id="Examath_Core_Controls_DirectoryPicker_DirectoryProperty"></a> DirectoryProperty

Backing property for `Directory`

```csharp
public static readonly DependencyProperty DirectoryProperty
```

#### Field Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

## Properties

### <a id="Examath_Core_Controls_DirectoryPicker_Directory"></a> Directory

Gets or sets the location of the selected directory

```csharp
public string Directory { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Examath_Core_Controls_DirectoryPicker_OnApplyTemplate"></a> OnApplyTemplate\(\)

Finds template parts

```csharp
public override void OnApplyTemplate()
```

### <a id="Examath_Core_Controls_DirectoryPicker_OnDirectoryChanged_System_String_System_String_"></a> OnDirectoryChanged\(string, string\)

Raises `DirectoryChangedEvent`

```csharp
protected virtual void OnDirectoryChanged(string oldDirectory, string newDirectory)
```

#### Parameters

`oldDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`newDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Controls_DirectoryPicker_DirectoryChanged"></a> DirectoryChanged

triggered when `Directory` changes

```csharp
public event RoutedPropertyChangedEventHandler<string> DirectoryChanged
```

#### Event Type

 [RoutedPropertyChangedEventHandler](https://learn.microsoft.com/dotnet/api/system.windows.routedpropertychangedeventhandler\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

