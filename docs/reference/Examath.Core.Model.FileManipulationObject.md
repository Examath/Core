# <a id="Examath_Core_Model_FileManipulationObject"></a> Class FileManipulationObject

Namespace: [Examath.Core.Model](Examath.Core.Model.md)  
Assembly: Examath.Core.dll  

Represents a viewmodel with data associated with a file

```csharp
public abstract class FileManipulationObject : ObservableObject, INotifyPropertyChanged, INotifyPropertyChanging
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[FileManipulationObject](Examath.Core.Model.FileManipulationObject.md)

#### Derived

[XMLFileObject<T\>](Examath.Core.Model.XMLFileObject\-1.md)

#### Implements

[INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged), 
[INotifyPropertyChanging](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanging)

## Remarks

<p>
    Exposes a `FileLocation` property and `Open`, `Save` and `SaveAs` commands.
    The `SaveFileAsync`, `LoadFile` and `LoadFileAsync` methods must be implemented by derived types.
</p>

## Constructors

### <a id="Examath_Core_Model_FileManipulationObject__ctor_Examath_Core_Model_FileFilter___"></a> FileManipulationObject\(params FileFilter\[\]\)

Creates a view model associated with a file with the specified `FileFilter`

```csharp
public FileManipulationObject(params FileFilter[] fileFilters)
```

#### Parameters

`fileFilters` [FileFilter](Examath.Core.Model.FileFilter.md)\[\]

The file filter (excluding importers and exporters) of the data file of this model

## Properties

### <a id="Examath_Core_Model_FileManipulationObject_ChangesCount"></a> ChangesCount

Gets the number of changes that have been made since last save

```csharp
public int ChangesCount { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Examath_Core_Model_FileManipulationObject_FileLocation"></a> FileLocation

The property storing the location of this file.

```csharp
public string? FileLocation { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="Examath_Core_Model_FileManipulationObject_FileName"></a> FileName

Gets the file name, including extension, of the file given by `FileLocation`

```csharp
public string? FileName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="Examath_Core_Model_FileManipulationObject_IsModified"></a> IsModified

Gets whether this model has been modified

```csharp
public bool IsModified { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Remarks

To set as modified, call `NotifyChange`

### <a id="Examath_Core_Model_FileManipulationObject_LastChangeDescription"></a> LastChangeDescription

Gets a string showing what the last modification was, and how many unsaved changes there are

```csharp
public string LastChangeDescription { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Model_FileManipulationObject_OpenCommand"></a> OpenCommand

Gets an `IAsyncRelayCommand` instance wrapping `Open`.

```csharp
[ExcludeFromCodeCoverage]
public IAsyncRelayCommand OpenCommand { get; }
```

#### Property Value

 [IAsyncRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.iasyncrelaycommand)

### <a id="Examath_Core_Model_FileManipulationObject_SaveAsCommand"></a> SaveAsCommand

Gets an `IAsyncRelayCommand` instance wrapping `SaveAs`.

```csharp
[ExcludeFromCodeCoverage]
public IAsyncRelayCommand SaveAsCommand { get; }
```

#### Property Value

 [IAsyncRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.iasyncrelaycommand)

### <a id="Examath_Core_Model_FileManipulationObject_SaveCommand"></a> SaveCommand

Gets an `IAsyncRelayCommand` instance wrapping `Save`.

```csharp
[ExcludeFromCodeCoverage]
public IAsyncRelayCommand SaveCommand { get; }
```

#### Property Value

 [IAsyncRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.iasyncrelaycommand)

## Methods

### <a id="Examath_Core_Model_FileManipulationObject_CanSave"></a> CanSave\(\)

Gets or sets whether

```csharp
public bool CanSave()
```

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Model_FileManipulationObject_CreateFile"></a> CreateFile\(\)

Create a new, blank file

```csharp
public abstract void CreateFile()
```

### <a id="Examath_Core_Model_FileManipulationObject_CreateOrOpen"></a> CreateOrOpen\(\)

Repeatedly prompts the user till a valid existing file is opened 
or a new file is made, setting

```csharp
public Task CreateOrOpen()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

#### Remarks

Use `TryLoad`, `Open` where possible for friendlier user experience.

### <a id="Examath_Core_Model_FileManipulationObject_IsUserReadyToPartWithCurrentFile"></a> IsUserReadyToPartWithCurrentFile\(\)

If this file `IsModified`, a `ShowUnsavedChangesPrompt`
is shown and if the user intends to save, either the `Save` 
or `SaveAs` commands are called.

```csharp
public Task<bool> IsUserReadyToPartWithCurrentFile()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

False if user intends to cancel their command

#### Examples

Implement in MainWindow.xaml.cs by:

<pre><code class="lang-csharp">#region Closing
private bool _IsReadyToClose = false;

protected override async void OnClosing(CancelEventArgs e)
{
	// Avoid Refire
	if (_IsReadyToClose) return;
	base.OnClosing(e);

	// If dirty
	if (_VM != null &amp;&amp; _VM.IsModified)
	{
		// Temp cancel Closing
		e.Cancel = true;

		if (await _VM.IsUserReadyToPartWithCurrentFile())
		{
			// Restart closing
			_IsReadyToClose = true;
			Application.Current.Shutdown();
		}
	}
}

#endregion</code></pre>

### <a id="Examath_Core_Model_FileManipulationObject_LoadFile"></a> LoadFile\(\)

Loads the data from the file at `FileLocation`. This method may throw exceptions.

```csharp
public abstract void LoadFile()
```

### <a id="Examath_Core_Model_FileManipulationObject_LoadFileAsync"></a> LoadFileAsync\(\)

Loads the data from the file at `FileLocation` asynchronously. This method may throw exceptions.

```csharp
public abstract Task LoadFileAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Model_FileManipulationObject_NotifyChange_System_Object_System_EventArgs_"></a> NotifyChange\(object?, EventArgs?\)

Updates `SaveCommand` can execute and other properties

```csharp
public void NotifyChange(object? label = null, EventArgs? e = null)
```

#### Parameters

`label` [object](https://learn.microsoft.com/dotnet/api/system.object)?

The object that made the last change. It's ToString is added to `LastChangeDescription` if it is not null

`e` [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs)?

### <a id="Examath_Core_Model_FileManipulationObject_OnLoadError_System_Exception_"></a> OnLoadError\(Exception\)

Shows a `Messager` for error `e`. Override for custom prompt.

```csharp
protected virtual void OnLoadError(Exception e)
```

#### Parameters

`e` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

The error to display

### <a id="Examath_Core_Model_FileManipulationObject_Open"></a> Open\(\)

Opens a `OpenFileDialog` and attempts to load the user-selected file asynchronously inside a try-catch block.

```csharp
[RelayCommand]
public Task Open()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

#### Remarks

Checks if `IsUserReadyToPartWithCurrentFile` before executing. 
Also sets `FileLocation` to the result of the dialog if successfully loaded.

### <a id="Examath_Core_Model_FileManipulationObject_Open_System_String_System_Boolean_"></a> Open\(string, bool\)

Attempts to load the file `newFileLocation` asynchronously inside a try-catch block.

```csharp
public Task Open(string newFileLocation, bool checkIfUserReadyToPartWithCurrentFile = false)
```

#### Parameters

`newFileLocation` [string](https://learn.microsoft.com/dotnet/api/system.string)

The specified new file location

`checkIfUserReadyToPartWithCurrentFile` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether to check if the user want to save any unsaved changes

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

#### Remarks

Checks if `IsUserReadyToPartWithCurrentFile` before executing. 
Also sets `FileLocation` if successful.

### <a id="Examath_Core_Model_FileManipulationObject_ResetNotifyChanges_System_String_"></a> ResetNotifyChanges\(string\)

Resets properties associated with `NotifyChange`

```csharp
public void ResetNotifyChanges(string label = "Saved")
```

#### Parameters

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

Label for `LastChangeDescription`, by default 'Saved'

### <a id="Examath_Core_Model_FileManipulationObject_Save"></a> Save\(\)

Calls `SaveFileAsync` inside a try-catch block

```csharp
[RelayCommand(CanExecute = "CanSave")]
public Task Save()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Model_FileManipulationObject_SaveAs"></a> SaveAs\(\)

Opens a `SaveFileDialog` and then calls `SaveFileAsync`

```csharp
[RelayCommand]
public Task SaveAs()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

#### Remarks

Also sets `FileLocation` to the result of the dialog.

### <a id="Examath_Core_Model_FileManipulationObject_SaveFile"></a> SaveFile\(\)

Saves the data to a file at `FileLocation`

```csharp
public abstract void SaveFile()
```

### <a id="Examath_Core_Model_FileManipulationObject_SaveFileAsync"></a> SaveFileAsync\(\)

Saves the data to a file at `FileLocation` asynchronously. This method may throw exceptions.

```csharp
public abstract Task SaveFileAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Model_FileManipulationObject_ShowUnsavedChangesPrompt"></a> ShowUnsavedChangesPrompt\(\)

Shows a `Messager` to tell if user intends to save, discard or cancel
any unsaved changes. Override for custom prompting behaviour.

```csharp
protected virtual DialogResult ShowUnsavedChangesPrompt()
```

#### Returns

 [DialogResult](https://learn.microsoft.com/dotnet/api/system.windows.forms.dialogresult)

The result of the `YesNoCancel`

### <a id="Examath_Core_Model_FileManipulationObject_TryLoad"></a> TryLoad\(\)

Attempts to synchronously `LoadFileAsync` this object from the file at `FileLocation`. This method may throw exceptions.

```csharp
public bool TryLoad()
```

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

True if file exists and is isLoaded without error, and false otherwise.

#### Remarks

Call for autoloading at application startup
No dialogs are created to inform the user if this works or fails, use `Open` if some user control is required.

