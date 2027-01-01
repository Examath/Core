# <a id="Examath_Core_Environment_ProgressWindow"></a> Class ProgressWindow

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

A window that displays several progress bars

```csharp
public class ProgressWindow : Window, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient, IAddChild, IComponentConnector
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
[ProgressWindow](Examath.Core.Environment.ProgressWindow.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient), 
[IAddChild](https://learn.microsoft.com/dotnet/api/system.windows.markup.iaddchild), 
[IComponentConnector](https://learn.microsoft.com/dotnet/api/system.windows.markup.icomponentconnector)

## Constructors

### <a id="Examath_Core_Environment_ProgressWindow__ctor_Examath_Core_Environment_ProgressWindowTask___"></a> ProgressWindow\(params ProgressWindowTask\[\]\)

Creates a new window with the specified `ProgressWindowTask`

```csharp
public ProgressWindow(params ProgressWindowTask[] progressWindowTasks)
```

#### Parameters

`progressWindowTasks` [ProgressWindowTask](Examath.Core.Environment.ProgressWindowTask.md)\[\]

