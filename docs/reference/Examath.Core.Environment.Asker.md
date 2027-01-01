# <a id="Examath_Core_Environment_Asker"></a> Class Asker

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

A dialog that asks the user one or more questions

```csharp
public class Asker : Window, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient, IAddChild, IComponentConnector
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
[Asker](Examath.Core.Environment.Asker.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient), 
[IAddChild](https://learn.microsoft.com/dotnet/api/system.windows.markup.iaddchild), 
[IComponentConnector](https://learn.microsoft.com/dotnet/api/system.windows.markup.icomponentconnector)

## Examples

<pre><code class="lang-csharp">StringQ name = new(label: "Name");
BoolQ isUrgent = new(content: "Urgent");

if (Asker.Show(new("New task", canCancel: true), name, isUrgent))
{
    Env.Default.Out($"{name.Value}, urgent: {isUrgent.Value}");
}</code></pre>

## Remarks

Answers are written back even if the dialog is cancelled, so check the result of `Show` before using them.

## Constructors

### <a id="Examath_Core_Environment_Asker__ctor_Examath_Core_Environment_AskerOptions_Examath_Core_Environment_IAskerBlock___"></a> Asker\(AskerOptions?, params IAskerBlock\[\]\)

Creates a new dialog

```csharp
public Asker(AskerOptions? askerOptions, params IAskerBlock[] askerBlocks)
```

#### Parameters

`askerOptions` [AskerOptions](Examath.Core.Environment.AskerOptions.md)?

An `AskerOptions` object containing custom properties. 
Set to null to use default settings

`askerBlocks` [IAskerBlock](Examath.Core.Environment.IAskerBlock.md)\[\]

A list of blocks for this dialog

## Methods

### <a id="Examath_Core_Environment_Asker_OnActivated_System_EventArgs_"></a> OnActivated\(EventArgs\)

Initialises the dialog, and loads all the controls

```csharp
protected override void OnActivated(EventArgs e)
```

#### Parameters

`e` [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs)

### <a id="Examath_Core_Environment_Asker_OnClosing_System_ComponentModel_CancelEventArgs_"></a> OnClosing\(CancelEventArgs\)

Allows for the removal of bindings

```csharp
protected override void OnClosing(CancelEventArgs e)
```

#### Parameters

`e` [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs)

### <a id="Examath_Core_Environment_Asker_Show_Examath_Core_Environment_AskerOptions_Examath_Core_Environment_IAskerBlock___"></a> Show\(AskerOptions?, params IAskerBlock\[\]\)

Creates and shows a new `Asker` dialog

```csharp
public static bool Show(AskerOptions? askerOptions, params IAskerBlock[] askerBlocks)
```

#### Parameters

`askerOptions` [AskerOptions](Examath.Core.Environment.AskerOptions.md)?

The `AskerOptions` for the dialog. Use null for default.

`askerBlocks` [IAskerBlock](Examath.Core.Environment.IAskerBlock.md)\[\]

`IAskerBlock`s to display in this dialog

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

The result of the dialog. True if true and false if (false or null).

