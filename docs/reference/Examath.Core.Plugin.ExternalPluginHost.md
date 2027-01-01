# <a id="Examath_Core_Plugin_ExternalPluginHost"></a> Class ExternalPluginHost

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Loads, hosts and runs an `IPlugin` derivative from a file

```csharp
public class ExternalPluginHost : PluginHost, INotifyPropertyChanged, INotifyPropertyChanging
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[PluginHost](Examath.Core.Plugin.PluginHost.md) ← 
[ExternalPluginHost](Examath.Core.Plugin.ExternalPluginHost.md)

#### Implements

[INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged), 
[INotifyPropertyChanging](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanging)

#### Inherited Members

[PluginHost.CallSetup\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_CallSetup), 
[PluginHost.CanExecute](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_CanExecute), 
[PluginHost.CheckCanExecute\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_CheckCanExecute), 
[PluginHost.Colour](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_Colour), 
[PluginHost.CreateInstanceOfPluginType\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_CreateInstanceOfPluginType), 
[PluginHost.EMPTY\_NAME](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_EMPTY\_NAME), 
[PluginHost.ExecuteAsync\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_ExecuteAsync), 
[PluginHost.ExecuteCommand](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_ExecuteCommand), 
[PluginHost.FileName](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_FileName), 
[PluginHost.IsPluginLoaded](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_IsPluginLoaded), 
[PluginHost.Load\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_Load), 
[PluginHost.Name](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_Name), 
[PluginHost.ReloadAsync\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_ReloadAsync), 
[PluginHost.ReloadCommand](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_ReloadCommand), 
[PluginHost.RenameCommand](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_RenameCommand), 
[PluginHost.Rename\(\)](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_Rename), 
[PluginHost.Tooltip](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_Tooltip), 
[PluginHost.\_Env](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_\_Env), 
[PluginHost.\_Plugin](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_\_Plugin), 
[PluginHost.\_Type](Examath.Core.Plugin.PluginHost.md\#Examath\_Core\_Plugin\_PluginHost\_\_Type)

## Constructors

### <a id="Examath_Core_Plugin_ExternalPluginHost__ctor_Examath_Core_Environment_Env_System_String_"></a> ExternalPluginHost\(Env, string\)

Creates a new host to load and run a range of `IPlugin` derivatives
in the specified `env`

```csharp
public ExternalPluginHost(Env env, string fileLocation)
```

#### Parameters

`env` [Env](Examath.Core.Environment.Env.md)

The environment given as context to the plugin. 
This includes the console and form.

`fileLocation` [string](https://learn.microsoft.com/dotnet/api/system.string)

The location of the .dll to load this plugin from

## Fields

### <a id="Examath_Core_Plugin_ExternalPluginHost__CompilationWriteTime"></a> \_CompilationWriteTime

The time when the currently loaded plugin compilation file was last written to.

```csharp
public DateTime _CompilationWriteTime
```

#### Field Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

## Properties

### <a id="Examath_Core_Plugin_ExternalPluginHost_AliveInstances"></a> AliveInstances

Gets or sets

```csharp
public int AliveInstances { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Examath_Core_Plugin_ExternalPluginHost_FileLocation"></a> FileLocation

Gets the location to load (and update) this plugin from

```csharp
public string FileLocation { get; protected set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Plugin_ExternalPluginHost_FileName"></a> FileName

Gets the file name of this plugin

```csharp
public override string FileName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Plugin_ExternalPluginHost_OldPluginContextReferences"></a> OldPluginContextReferences

Gets a list of weak references to old assembly contexts, indicating whether plugins unloaded properly

```csharp
public List<WeakReference> OldPluginContextReferences { get; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[WeakReference](https://learn.microsoft.com/dotnet/api/system.weakreference)\>

## Methods

### <a id="Examath_Core_Plugin_ExternalPluginHost_Load"></a> Load\(\)

Loads and creates an instance of the `IPlugin` from the provided `Assembly` at `FileLocation`

```csharp
public override void Load()
```

### <a id="Examath_Core_Plugin_ExternalPluginHost_ReloadAsync"></a> ReloadAsync\(\)

Reloads the plugin if the compilation is newer

```csharp
public override Task ReloadAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Plugin_ExternalPluginHost_UnloadAsync_Examath_Core_Environment_Log_"></a> UnloadAsync\(Log?\)

Discards the plugin and then calls `Unload`

```csharp
public Task UnloadAsync(Log? log = null)
```

#### Parameters

`log` [Log](Examath.Core.Environment.Log.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

