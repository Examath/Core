# <a id="Examath_Core_Controls_FilePicker"></a> Class FilePicker

Namespace: [Examath.Core.Controls](Examath.Core.Controls.md)  
Assembly: Examath.Core.dll  

A text box with a browse button for choosing a file

```csharp
public class FilePicker : Control, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DispatcherObject](https://learn.microsoft.com/dotnet/api/system.windows.threading.dispatcherobject) ← 
[DependencyObject](https://learn.microsoft.com/dotnet/api/system.windows.dependencyobject) ← 
[Visual](https://learn.microsoft.com/dotnet/api/system.windows.media.visual) ← 
[UIElement](https://learn.microsoft.com/dotnet/api/system.windows.uielement) ← 
[FrameworkElement](https://learn.microsoft.com/dotnet/api/system.windows.frameworkelement) ← 
[Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control) ← 
[FilePicker](Examath.Core.Controls.FilePicker.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient)

## Remarks

Set `Tag` to name the file in the title of the browse dialog.

## Fields

### <a id="Examath_Core_Controls_FilePicker_FileNameChangedEvent"></a> FileNameChangedEvent

Identifies the routed event raised when `FileName` changes

```csharp
public static readonly RoutedEvent FileNameChangedEvent
```

#### Field Value

 [RoutedEvent](https://learn.microsoft.com/dotnet/api/system.windows.routedevent)

### <a id="Examath_Core_Controls_FilePicker_FileNameProperty"></a> FileNameProperty

Identifies the `FileName` dependency property

```csharp
public static readonly DependencyProperty FileNameProperty
```

#### Field Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

### <a id="Examath_Core_Controls_FilePicker_IsAbsoluteFileNamePropertyKey"></a> IsAbsoluteFileNamePropertyKey

Identifies the read-only `IsAbsoluteFileName` dependency property

```csharp
public static readonly DependencyPropertyKey IsAbsoluteFileNamePropertyKey
```

#### Field Value

 [DependencyPropertyKey](https://learn.microsoft.com/dotnet/api/system.windows.dependencypropertykey)

### <a id="Examath_Core_Controls_FilePicker_UseSaveFileDialogProperty"></a> UseSaveFileDialogProperty

Identifies the `UseSaveFileDialog` dependency property

```csharp
public static readonly DependencyProperty UseSaveFileDialogProperty
```

#### Field Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

## Properties

### <a id="Examath_Core_Controls_FilePicker_Directory"></a> Directory

Gets or sets the folder the browse dialog opens in, which is removed from the start of `FileName`

```csharp
public string Directory { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Controls_FilePicker_ExtensionFilter"></a> ExtensionFilter

Gets or sets the file type filter, e.g. <code>Text files|*.txt|All files|*.*</code>

```csharp
public string ExtensionFilter { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Controls_FilePicker_FileName"></a> FileName

Gets or sets the chosen file

```csharp
public string FileName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Remarks

Relative to `Directory` if the user picks a file inside it, otherwise a full path.

### <a id="Examath_Core_Controls_FilePicker_IsAbsoluteFileName"></a> IsAbsoluteFileName

Gets whether `FileName` is a full path. Updated automatically.

```csharp
public bool IsAbsoluteFileName { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Controls_FilePicker_UseSaveFileDialog"></a> UseSaveFileDialog

Gets or sets whether to browse with a save dialog, which allows new files, instead of an open dialog

```csharp
public bool UseSaveFileDialog { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="Examath_Core_Controls_FilePicker_OnApplyTemplate"></a> OnApplyTemplate\(\)

When overridden in a derived class, is invoked whenever application code or internal processes call `ApplyTemplate`.

```csharp
public override void OnApplyTemplate()
```

### <a id="Examath_Core_Controls_FilePicker_OnFileNameChanged_System_String_System_String_"></a> OnFileNameChanged\(string, string\)

Updates `IsAbsoluteFileName` and raises `TextChanged`

```csharp
protected virtual void OnFileNameChanged(string oldFileName, string newFileName)
```

#### Parameters

`oldFileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

The previous file name

`newFileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

The new file name

### <a id="Examath_Core_Controls_FilePicker_TextChanged"></a> TextChanged

Occurs when `FileName` changes

```csharp
public event RoutedPropertyChangedEventHandler<string> TextChanged
```

#### Event Type

 [RoutedPropertyChangedEventHandler](https://learn.microsoft.com/dotnet/api/system.windows.routedpropertychangedeventhandler\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

