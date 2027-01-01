# <a id="Examath_Core_Plugin_PluginLoadContext"></a> Class PluginLoadContext

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Represents a load context for Examath Plugins

```csharp
public class PluginLoadContext : AssemblyLoadContext
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AssemblyLoadContext](https://learn.microsoft.com/dotnet/api/system.runtime.loader.assemblyloadcontext) ← 
[PluginLoadContext](Examath.Core.Plugin.PluginLoadContext.md)

## Constructors

### <a id="Examath_Core_Plugin_PluginLoadContext__ctor_System_String_"></a> PluginLoadContext\(string\)

Create a new plugin load context

```csharp
public PluginLoadContext(string pluginPath)
```

#### Parameters

`pluginPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

Path of the plugin's main assembly, used to find its dependencies

## Methods

### <a id="Examath_Core_Plugin_PluginLoadContext_Load_System_Reflection_AssemblyName_"></a> Load\(AssemblyName\)

When overridden in a derived class, allows an assembly to be resolved based on its `AssemblyName`.

```csharp
protected override Assembly? Load(AssemblyName assemblyName)
```

#### Parameters

`assemblyName` [AssemblyName](https://learn.microsoft.com/dotnet/api/system.reflection.assemblyname)

The object that describes the assembly to be resolved.

#### Returns

 [Assembly](https://learn.microsoft.com/dotnet/api/system.reflection.assembly)?

The resolved assembly, or <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>.

### <a id="Examath_Core_Plugin_PluginLoadContext_LoadUnmanagedDll_System_String_"></a> LoadUnmanagedDll\(string\)

Allows derived class to load an unmanaged library by name.

```csharp
protected override nint LoadUnmanagedDll(string unmanagedDllName)
```

#### Parameters

`unmanagedDllName` [string](https://learn.microsoft.com/dotnet/api/system.string)

Name of the unmanaged library. Typically this is the filename without its path or extensions.

#### Returns

 [nint](https://learn.microsoft.com/dotnet/api/system.intptr)

A handle to the loaded library, or `Zero`.

