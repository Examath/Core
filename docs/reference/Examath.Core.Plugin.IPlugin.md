# <a id="Examath_Core_Plugin_IPlugin"></a> Interface IPlugin

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Represents an interface for a plugin

```csharp
public interface IPlugin
```

## Examples

<pre><code class="lang-csharp">public class Echo : Plugin, IExecute
{
    public override object Tooltip =&gt; "Repeats a message";

    public void Execute(Env e) =&gt; e.Out(e.In("Enter message to echo"));
}</code></pre>

## Properties

### <a id="Examath_Core_Plugin_IPlugin_Colour"></a> Colour

The colour of the plugin, generally meant to be the foreground of any UI linked to this plugin instance

```csharp
Color Colour { get; }
```

#### Property Value

 [Color](https://learn.microsoft.com/dotnet/api/system.windows.media.color)

### <a id="Examath_Core_Plugin_IPlugin_Tooltip"></a> Tooltip

A string that appears as the plugin's tooltip

```csharp
object Tooltip { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

## Methods

### <a id="Examath_Core_Plugin_IPlugin_Setup_Examath_Core_Environment_Env_"></a> Setup\(Env\)

Method to call after this plugin is initialised.

```csharp
void Setup(Env e)
```

#### Parameters

`e` [Env](Examath.Core.Environment.Env.md)

The `Env` to run in

#### Remarks

Constructors should not be used, hence this method is provided for overriding.

