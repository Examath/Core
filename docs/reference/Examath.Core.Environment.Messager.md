# <a id="Examath_Core_Environment_Messager"></a> Class Messager

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a simple dialog box, with optional yes/no/cancel.
You may Messager.Out to show the dialog.

```csharp
public class Messager : Window, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient, IAddChild, IComponentConnector
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DispatcherObject](https://learn.microsoft.com/dotnet/api/system.windows.threading.dispatcherobject) ← 
[DependencyObject](https://learn.microsoft.com/dotnet/api/system.windows.dependencyobject) ← 
[Visual](https://learn.microsoft.com/dotnet/api/system.windows.media.visual) ← 
[UIElement](https://learn.microsoft.com/dotnet/api/system.windows.uielement) ← 
[FrameworkElement](https://learn.microsoft.com/dotnet/api/system.windows.frameworkelement) ← 
[Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control) ← 
[ContentControl](https://learn.microsoft.com/dotnet/api/system.windows.controls.contentcontrol) ← 
[Window](https://learn.microsoft.com/dotnet/api/system.windows.window) ← 
[Messager](Examath.Core.Environment.Messager.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient), 
[IAddChild](https://learn.microsoft.com/dotnet/api/system.windows.markup.iaddchild), 
[IComponentConnector](https://learn.microsoft.com/dotnet/api/system.windows.markup.icomponentconnector)

## Constructors

### <a id="Examath_Core_Environment_Messager__ctor"></a> Messager\(\)

Creates a new message dialog

```csharp
public Messager()
```

## Properties

### <a id="Examath_Core_Environment_Messager_IsCancelButtonVisible"></a> IsCancelButtonVisible

Gets or sets whether the cancel button is shown

```csharp
public bool IsCancelButtonVisible { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Environment_Messager_IsNoButtonVisible"></a> IsNoButtonVisible

Gets or sets whether the no button is visible

```csharp
public bool IsNoButtonVisible { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Environment_Messager_MessageStyle"></a> MessageStyle

Gets or sets the style for the text display

```csharp
public ConsoleStyle MessageStyle { get; set; }
```

#### Property Value

 [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

### <a id="Examath_Core_Environment_Messager_NoButtonText"></a> NoButtonText

Gets or sets the text for the 'no' button

```csharp
public string NoButtonText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_Messager_Result"></a> Result

Gets whether the 'Yes' button was pressed

```csharp
public DialogResult Result { get; }
```

#### Property Value

 [DialogResult](https://learn.microsoft.com/dotnet/api/system.windows.forms.dialogresult)

### <a id="Examath_Core_Environment_Messager_Text"></a> Text

Gets or sets the message shown in this dialog

```csharp
public string Text { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_Messager_YesButtonText"></a> YesButtonText

Gets or sets the text for the 'Ok' or 'Yes' button

```csharp
public string YesButtonText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Examath_Core_Environment_Messager_OnActivated_System_EventArgs_"></a> OnActivated\(EventArgs\)

Initialises the dialog, and loads all the controls

```csharp
protected override void OnActivated(EventArgs e)
```

#### Parameters

`e` [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs)

### <a id="Examath_Core_Environment_Messager_Out_System_String_System_String_Examath_Core_Environment_ConsoleStyle_System_Boolean_System_Boolean_System_String_System_String_"></a> Out\(string, string, ConsoleStyle, bool, bool, string, string\)

Creates a new `Messager` dialog and shows it to the user.

```csharp
public static DialogResult Out(string text, string title = "Message", ConsoleStyle messageStyle = ConsoleStyle.Unset, bool isCancelButtonVisible = false, bool isNoButtonVisible = false, string yesButtonText = "", string noButtonText = "")
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

The content of the dialog

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

The title of the dialog window

`messageStyle` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

The style of the message

`isCancelButtonVisible` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

When true the cancel button is visible

`isNoButtonVisible` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

When true the no button is visible

`yesButtonText` [string](https://learn.microsoft.com/dotnet/api/system.string)

Overrides the yes button text. By default this is 'Ok' or 'Yes' if the no button is visible

`noButtonText` [string](https://learn.microsoft.com/dotnet/api/system.string)

Sets the text of the no button, and ensures it is visible

#### Returns

 [DialogResult](https://learn.microsoft.com/dotnet/api/system.windows.forms.dialogresult)

`Yes` if the Ok or Yes button is clicked, 
`No` if the No button is clicked and 
`Cancel` if the cancel button is clicked or the dialog is closed

#### Remarks

Note that this returns `Yes` if either the Ok or Yes button is clicked.

### <a id="Examath_Core_Environment_Messager_OutException_System_Exception_System_String_System_Boolean_System_Boolean_System_String_System_String_"></a> OutException\(Exception, string, bool, bool, string, string\)

Shows the message of an exception in an error-styled dialog

```csharp
public static DialogResult OutException(Exception e, string context = "", bool isCancelButtonVisible = false, bool isNoButtonVisible = false, string yesButtonText = "", string noButtonText = "")
```

#### Parameters

`e` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

The exception to show

`context` [string](https://learn.microsoft.com/dotnet/api/system.string)

Currently unused

`isCancelButtonVisible` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

When true the cancel button is visible

`isNoButtonVisible` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

When true the no button is visible

`yesButtonText` [string](https://learn.microsoft.com/dotnet/api/system.string)

Overrides the yes button text

`noButtonText` [string](https://learn.microsoft.com/dotnet/api/system.string)

Sets the text of the no button, and ensures it is visible

#### Returns

 [DialogResult](https://learn.microsoft.com/dotnet/api/system.windows.forms.dialogresult)

The same results as `Out`

