# <a id="Examath_Core_Plugin_PluginHost"></a> Class PluginHost

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Loads and runs an `IPlugin`, and exposes its state for display

```csharp
public abstract class PluginHost : ObservableObject, INotifyPropertyChanged, INotifyPropertyChanging
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[PluginHost](Examath.Core.Plugin.PluginHost.md)

#### Derived

[ExternalPluginHost](Examath.Core.Plugin.ExternalPluginHost.md), 
[InternalPluginHost](Examath.Core.Plugin.InternalPluginHost.md)

#### Implements

[INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged), 
[INotifyPropertyChanging](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanging)

## Constructors

### <a id="Examath_Core_Plugin_PluginHost__ctor_Examath_Core_Environment_Env_"></a> PluginHost\(Env\)

Creates a new plugin host

```csharp
public PluginHost(Env env)
```

#### Parameters

`env` [Env](Examath.Core.Environment.Env.md)

The environment the plugin runs in

#### Remarks

This does not load the plugin

## Fields

### <a id="Examath_Core_Plugin_PluginHost_EMPTY_NAME"></a> EMPTY\_NAME

What to display if there is no `IPlugin` loaded

```csharp
protected const string EMPTY_NAME = "----"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Plugin_PluginHost__Type"></a> \_Type

The type of `IPlugin` to initialise

```csharp
protected Type? _Type
```

#### Field Value

 [Type](https://learn.microsoft.com/dotnet/api/system.type)?

## Properties

### <a id="Examath_Core_Plugin_PluginHost_CanExecute"></a> CanExecute

gets whether the plugin supports `IExecute` or `IExecuteAsync`

```csharp
public bool CanExecute { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Plugin_PluginHost_Colour"></a> Colour

Gets or sets the colour of the plugin. This is set to `Colour` whenever a method in `IPlugin` is executed

```csharp
public Color Colour { get; set; }
```

#### Property Value

 [Color](https://learn.microsoft.com/dotnet/api/system.windows.media.color)

### <a id="Examath_Core_Plugin_PluginHost_ExecuteCommand"></a> ExecuteCommand

Gets an `IAsyncRelayCommand` instance wrapping `ExecuteAsync`.

```csharp
[ExcludeFromCodeCoverage]
public IAsyncRelayCommand ExecuteCommand { get; }
```

#### Property Value

 [IAsyncRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.iasyncrelaycommand)

### <a id="Examath_Core_Plugin_PluginHost_FileName"></a> FileName

Gets the filename this plugin was loaded from. This is not the file location.

```csharp
public abstract string FileName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Plugin_PluginHost_IsPluginLoaded"></a> IsPluginLoaded

Gets or sets whether the `IPlugin` assembly and instance is loaded

```csharp
public bool IsPluginLoaded { get; protected set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Plugin_PluginHost_Name"></a> Name

Gets the name of the `IPlugin` instance,
or <code>----</code> if none existed

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Plugin_PluginHost_ReloadCommand"></a> ReloadCommand

Gets an `IAsyncRelayCommand` instance wrapping `ReloadAsync`.

```csharp
[ExcludeFromCodeCoverage]
public IAsyncRelayCommand ReloadCommand { get; }
```

#### Property Value

 [IAsyncRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.iasyncrelaycommand)

### <a id="Examath_Core_Plugin_PluginHost_RenameCommand"></a> RenameCommand

Gets an `IRelayCommand` instance wrapping `Rename`.

```csharp
[ExcludeFromCodeCoverage]
public IRelayCommand RenameCommand { get; }
```

#### Property Value

 [IRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.irelaycommand)

### <a id="Examath_Core_Plugin_PluginHost_Tooltip"></a> Tooltip

Gets the tooltip of this plugin. This is set to `Tooltip` on setup

```csharp
public object Tooltip { get; set; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

### <a id="Examath_Core_Plugin_PluginHost__Env"></a> \_Env

The `Env` to run the plugin in

```csharp
protected Env _Env { get; set; }
```

#### Property Value

 [Env](Examath.Core.Environment.Env.md)

### <a id="Examath_Core_Plugin_PluginHost__Plugin"></a> \_Plugin

The initialised plugin

```csharp
protected IPlugin? _Plugin { get; set; }
```

#### Property Value

 [IPlugin](Examath.Core.Plugin.IPlugin.md)?

## Methods

### <a id="Examath_Core_Plugin_PluginHost_CallSetup"></a> CallSetup\(\)

Tries to call `Setup`

```csharp
public void CallSetup()
```

### <a id="Examath_Core_Plugin_PluginHost_CheckCanExecute"></a> CheckCanExecute\(\)

Checks whether the plugin is not null and implements `IExecute` or `IExecuteAsync`,
and updates the execute command.

```csharp
protected void CheckCanExecute()
```

### <a id="Examath_Core_Plugin_PluginHost_CreateInstanceOfPluginType"></a> CreateInstanceOfPluginType\(\)

Creates an instance of `_Type` if it is not null and sets it to the `_Plugin` if it is not null. 
Then updates `Name`, `Color` and `CanExecute`

```csharp
protected void CreateInstanceOfPluginType()
```

#### Remarks

The type must be `IPlugin`. Afterwards, `CallSetup` synchronously.

### <a id="Examath_Core_Plugin_PluginHost_ExecuteAsync"></a> ExecuteAsync\(\)

Executes the `IExecute` plugin in a try/catch loop

```csharp
[RelayCommand(CanExecute = "CanExecute")]
public Task ExecuteAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Plugin_PluginHost_Load"></a> Load\(\)

Load the plugin

```csharp
public abstract void Load()
```

### <a id="Examath_Core_Plugin_PluginHost_ReloadAsync"></a> ReloadAsync\(\)

Reinitialises the internal plugin

```csharp
[RelayCommand]
public virtual Task ReloadAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="Examath_Core_Plugin_PluginHost_Rename"></a> Rename\(\)

Shows an `Asker` dialog to modify this `Name`

```csharp
[RelayCommand]
public void Rename()
```

