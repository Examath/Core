# <a id="Examath_Core_Environment_Searcher"></a> Class Searcher

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

A dialog that allows the selection of an item from a pickable list

```csharp
public class Searcher : Window, IAnimatable, ISupportInitialize, IFrameworkInputElement, IInputElement, IQueryAmbient, IAddChild, IComponentConnector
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
[Searcher](Examath.Core.Environment.Searcher.md)

#### Implements

[IAnimatable](https://learn.microsoft.com/dotnet/api/system.windows.media.animation.ianimatable), 
[ISupportInitialize](https://learn.microsoft.com/dotnet/api/system.componentmodel.isupportinitialize), 
[IFrameworkInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iframeworkinputelement), 
[IInputElement](https://learn.microsoft.com/dotnet/api/system.windows.iinputelement), 
[IQueryAmbient](https://learn.microsoft.com/dotnet/api/system.windows.markup.iqueryambient), 
[IAddChild](https://learn.microsoft.com/dotnet/api/system.windows.markup.iaddchild), 
[IComponentConnector](https://learn.microsoft.com/dotnet/api/system.windows.markup.icomponentconnector)

## Remarks

Use the static method `Select`

## Constructors

### <a id="Examath_Core_Environment_Searcher__ctor"></a> Searcher\(\)

Creates a new searcher dialog

```csharp
public Searcher()
```

## Properties

### <a id="Examath_Core_Environment_Searcher_MultiSelect"></a> MultiSelect

Gets or sets whether this dialog supports multiple selections

```csharp
public bool MultiSelect { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Remarks

If true, `SelectedItems` is populated.

### <a id="Examath_Core_Environment_Searcher_SelectedItem"></a> SelectedItem

Gets the selected item, if any

```csharp
public object? SelectedItem { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

### <a id="Examath_Core_Environment_Searcher_SelectedItems"></a> SelectedItems

Gets a list of selected items, if `MultiSelect` is enabled

```csharp
public ObservableCollection<object> SelectedItems { get; }
```

#### Property Value

 [ObservableCollection](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.observablecollection\-1)<[object](https://learn.microsoft.com/dotnet/api/system.object)\>

## Methods

### <a id="Examath_Core_Environment_Searcher_Select_System_Collections_IList_System_String_"></a> Select\(IList, string\)

Show a dialog to prompt the user to select a single item from `dataContext`

```csharp
public static object? Select(IList dataContext, string title = "Select")
```

#### Parameters

`dataContext` [IList](https://learn.microsoft.com/dotnet/api/system.collections.ilist)

The collection or list to bind to

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

The title of the dialog window

#### Returns

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

The selected object, or null if action is cancelled

