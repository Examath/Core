# <a id="Examath_Core_Plugin_ObservableValidatorPlugin"></a> Class ObservableValidatorPlugin

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Basic implementation of `IPlugin` that also implements property changes and validation

```csharp
public abstract class ObservableValidatorPlugin : ObservableValidator, INotifyPropertyChanged, INotifyPropertyChanging, INotifyDataErrorInfo, IPlugin
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[ObservableValidator](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observablevalidator) ← 
[ObservableValidatorPlugin](Examath.Core.Plugin.ObservableValidatorPlugin.md)

#### Implements

[INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged), 
[INotifyPropertyChanging](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanging), 
[INotifyDataErrorInfo](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifydataerrorinfo), 
[IPlugin](Examath.Core.Plugin.IPlugin.md)

## Properties

### <a id="Examath_Core_Plugin_ObservableValidatorPlugin_Colour"></a> Colour

The colour of the plugin, generally meant to be the foreground of any UI linked to this plugin instance

```csharp
public virtual Color Colour { get; set; }
```

#### Property Value

 [Color](https://learn.microsoft.com/dotnet/api/system.windows.media.color)

### <a id="Examath_Core_Plugin_ObservableValidatorPlugin_Tooltip"></a> Tooltip

A string that appears as the plugin's tooltip

```csharp
public virtual object Tooltip { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

## Methods

### <a id="Examath_Core_Plugin_ObservableValidatorPlugin_Setup_Examath_Core_Environment_Env_"></a> Setup\(Env\)

Method to call after this plugin is initialised.

```csharp
public virtual void Setup(Env e)
```

#### Parameters

`e` [Env](Examath.Core.Environment.Env.md)

The `Env` to run in

#### Remarks

Constructors should not be used, hence this method is provided for overriding.

