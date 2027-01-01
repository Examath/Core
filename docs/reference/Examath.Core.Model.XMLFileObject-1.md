# <a id="Examath_Core_Model_XMLFileObject_1"></a> Class XMLFileObject<T\>

Namespace: [Examath.Core.Model](Examath.Core.Model.md)  
Assembly: Examath.Core.dll  

Represents a ViewModel that can be loaded from and saved to an XML file of type `T`

```csharp
public abstract class XMLFileObject<T> : FileManipulationObject, INotifyPropertyChanged, INotifyPropertyChanging where T : ObservableObject
```

#### Type Parameters

`T` 

The type of model

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[FileManipulationObject](Examath.Core.Model.FileManipulationObject.md) ← 
[XMLFileObject<T\>](Examath.Core.Model.XMLFileObject\-1.md)

#### Implements

[INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged), 
[INotifyPropertyChanging](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanging)

#### Inherited Members

[FileManipulationObject.CanSave\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_CanSave), 
[FileManipulationObject.ChangesCount](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_ChangesCount), 
[FileManipulationObject.CreateFile\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_CreateFile), 
[FileManipulationObject.CreateOrOpen\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_CreateOrOpen), 
[FileManipulationObject.FileLocation](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_FileLocation), 
[FileManipulationObject.FileName](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_FileName), 
[FileManipulationObject.IsModified](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_IsModified), 
[FileManipulationObject.IsUserReadyToPartWithCurrentFile\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_IsUserReadyToPartWithCurrentFile), 
[FileManipulationObject.LastChangeDescription](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_LastChangeDescription), 
[FileManipulationObject.LoadFileAsync\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_LoadFileAsync), 
[FileManipulationObject.LoadFile\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_LoadFile), 
[FileManipulationObject.NotifyChange\(object?, EventArgs?\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_NotifyChange\_System\_Object\_System\_EventArgs\_), 
[FileManipulationObject.OnLoadError\(Exception\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_OnLoadError\_System\_Exception\_), 
[FileManipulationObject.OpenCommand](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_OpenCommand), 
[FileManipulationObject.Open\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_Open), 
[FileManipulationObject.Open\(string, bool\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_Open\_System\_String\_System\_Boolean\_), 
[FileManipulationObject.ResetNotifyChanges\(string\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_ResetNotifyChanges\_System\_String\_), 
[FileManipulationObject.SaveAsCommand](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_SaveAsCommand), 
[FileManipulationObject.SaveAs\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_SaveAs), 
[FileManipulationObject.SaveCommand](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_SaveCommand), 
[FileManipulationObject.SaveFileAsync\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_SaveFileAsync), 
[FileManipulationObject.SaveFile\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_SaveFile), 
[FileManipulationObject.Save\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_Save), 
[FileManipulationObject.ShowUnsavedChangesPrompt\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_ShowUnsavedChangesPrompt), 
[FileManipulationObject.TryLoad\(\)](Examath.Core.Model.FileManipulationObject.md\#Examath\_Core\_Model\_FileManipulationObject\_TryLoad)

## Examples

<pre><code class="lang-csharp">public class NotesFile : XMLFileObject&lt;Notes&gt;
{
    public NotesFile() : base(new FileFilter("Notes", "*.xml")) { }

    public override void CreateFile() =&gt; Data = new();
}</code></pre>

## Constructors

### <a id="Examath_Core_Model_XMLFileObject_1__ctor_Examath_Core_Model_FileFilter___"></a> XMLFileObject\(params FileFilter\[\]\)

Creates a view model associated with a file with the specified `FileFilter`

```csharp
public XMLFileObject(params FileFilter[] fileFilter)
```

#### Parameters

`fileFilter` [FileFilter](Examath.Core.Model.FileFilter.md)\[\]

The file filter (excluding importers and exporters) of the data file of this model

## Properties

### <a id="Examath_Core_Model_XMLFileObject_1_Data"></a> Data

Gets or sets the data this `FileManipulationObject` holds

```csharp
public T? Data { get; set; }
```

#### Property Value

 T?

### <a id="Examath_Core_Model_XMLFileObject_1_XmlWriterSettings"></a> XmlWriterSettings

Gets or sets the settings used for the `XmlWriter`

```csharp
public XmlWriterSettings XmlWriterSettings { get; set; }
```

#### Property Value

 [XmlWriterSettings](https://learn.microsoft.com/dotnet/api/system.xml.xmlwritersettings)

## Methods

### <a id="Examath_Core_Model_XMLFileObject_1_Data_PropertyChanged_System_Object_System_ComponentModel_PropertyChangedEventArgs_"></a> Data\_PropertyChanged\(object?, PropertyChangedEventArgs\)

Called when Data.PropertyChanged called

```csharp
protected virtual void Data_PropertyChanged(object? sender, PropertyChangedEventArgs e)
```

#### Parameters

`sender` [object](https://learn.microsoft.com/dotnet/api/system.object)?

`e` [PropertyChangedEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.propertychangedeventargs)

### <a id="Examath_Core_Model_XMLFileObject_1_InitialiseData"></a> InitialiseData\(\)

Called when `Data` is changed

```csharp
public virtual void InitialiseData()
```

### <a id="Examath_Core_Model_XMLFileObject_1_LoadFile"></a> LoadFile\(\)

Deserializes XML data from the file at `FileLocation` to `Data`.

```csharp
public override void LoadFile()
```

### <a id="Examath_Core_Model_XMLFileObject_1_LoadFileAsync"></a> LoadFileAsync\(\)

Deserializes XML data from the file at `FileLocation` to `Data` asynchronously.

```csharp
public override Task LoadFileAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Model_XMLFileObject_1_SaveFile"></a> SaveFile\(\)

Serialises `Data` to the file at `FileLocation`

```csharp
public override void SaveFile()
```

### <a id="Examath_Core_Model_XMLFileObject_1_SaveFileAsync"></a> SaveFileAsync\(\)

Serialises `Data` to the file at `FileLocation` asynchronously

```csharp
public override Task SaveFileAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

