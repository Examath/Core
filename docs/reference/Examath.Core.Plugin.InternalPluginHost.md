# <a id="Examath_Core_Plugin_InternalPluginHost"></a> Class InternalPluginHost

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Hosts an `IPlugin` defined at compile-time

```csharp
public class InternalPluginHost : PluginHost, INotifyPropertyChanged, INotifyPropertyChanging
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[PluginHost](Examath.Core.Plugin.PluginHost.md) ← 
[InternalPluginHost](Examath.Core.Plugin.InternalPluginHost.md)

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

### <a id="Examath_Core_Plugin_InternalPluginHost__ctor_Examath_Core_Environment_Env_System_Type_"></a> InternalPluginHost\(Env, Type\)

Creates a new `PluginHost` to host a single plugin

```csharp
public InternalPluginHost(Env env, Type type)
```

#### Parameters

`env` [Env](Examath.Core.Environment.Env.md)

The `Env` context the `IPlugin` will run in

`type` [Type](https://learn.microsoft.com/dotnet/api/system.type)

The class of this internal plugin. This class should implement `IPlugin`

#### Remarks

This does not actually load the plugin. `Load`

## Properties

### <a id="Examath_Core_Plugin_InternalPluginHost_FileName"></a> FileName

Gets the filename this plugin was loaded from. This is not the file location.
 (in this case, internal)

```csharp
public override string FileName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Examath_Core_Plugin_InternalPluginHost_Load"></a> Load\(\)

Initialises and loads the actual `Plugin` from provided type

```csharp
public override void Load()
```

