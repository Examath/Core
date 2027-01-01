# <a id="Examath_Core_Environment_Env"></a> Class Env

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents an environment in which code and users can interact.

```csharp
public class Env : OutputBase
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OutputBase](Examath.Core.Environment.OutputBase.md) ← 
[Env](Examath.Core.Environment.Env.md)

#### Inherited Members

[OutputBase.OutBlock\(Block, ConsoleStyle, string\)](Examath.Core.Environment.OutputBase.md\#Examath\_Core\_Environment\_OutputBase\_OutBlock\_System\_Windows\_Documents\_Block\_Examath\_Core\_Environment\_ConsoleStyle\_System\_String\_), 
[OutputBase.Out\(object, ConsoleStyle\)](Examath.Core.Environment.OutputBase.md\#Examath\_Core\_Environment\_OutputBase\_Out\_System\_Object\_Examath\_Core\_Environment\_ConsoleStyle\_), 
[OutputBase.OutException\(Exception, string\)](Examath.Core.Environment.OutputBase.md\#Examath\_Core\_Environment\_OutputBase\_OutException\_System\_Exception\_System\_String\_)

## Examples

Display the console in a window whose DataContext has an <code>Env</code> property:

<pre><code class="lang-xaml">&lt;FlowDocumentScrollViewer Document="{Binding Env.Output}"/&gt;</code></pre>

Then make it the default and write to it:

<pre><code class="lang-csharp">Env.Default = Env;
Env.Default.Out("Ready", ConsoleStyle.NewBlockStyle);</code></pre>

## Remarks

This includes:

## Constructors

### <a id="Examath_Core_Environment_Env__ctor"></a> Env\(\)

Creates a new `Env` set to the default console style resource.

```csharp
public Env()
```

## Properties

### <a id="Examath_Core_Environment_Env_ClearCommand"></a> ClearCommand

Gets an `IRelayCommand` instance wrapping `Clear`.

```csharp
[ExcludeFromCodeCoverage]
public IRelayCommand ClearCommand { get; }
```

#### Property Value

 [IRelayCommand](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.input.irelaycommand)

### <a id="Examath_Core_Environment_Env_ConsoleEntriesMaxLength"></a> ConsoleEntriesMaxLength

Gets or sets the maximum number of blocks allowed in the console.

```csharp
public int ConsoleEntriesMaxLength { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Remarks

If the number of blocks exceed this when a new block is added, then the first block will be removed.

### <a id="Examath_Core_Environment_Env_Default"></a> Default

An `Env` singleton.

```csharp
public static Env Default { get; set; }
```

#### Property Value

 [Env](Examath.Core.Environment.Env.md)

### <a id="Examath_Core_Environment_Env_Model"></a> Model

Generic object for storing any kind of data

```csharp
public object? Model { get; set; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

### <a id="Examath_Core_Environment_Env_Output"></a> Output

Gets or sets output of this console

```csharp
public FlowDocument Output { get; set; }
```

#### Property Value

 [FlowDocument](https://learn.microsoft.com/dotnet/api/system.windows.documents.flowdocument)

## Methods

### <a id="Examath_Core_Environment_Env_Ask_Examath_Core_Environment_AskerOptions_Examath_Core_Environment_IAskerBlock___"></a> Ask\(AskerOptions?, params IAskerBlock\[\]\)

Use `Show` instead.

```csharp
public bool Ask(AskerOptions? askerOptions, params IAskerBlock[] askerBlocks)
```

#### Parameters

`askerOptions` [AskerOptions](Examath.Core.Environment.AskerOptions.md)?

The `AskerOptions` for the dialog. Use null for default.

`askerBlocks` [IAskerBlock](Examath.Core.Environment.IAskerBlock.md)\[\]

`IAskerBlock`s to display in this dialog

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

The result of the dialog. True if true and false if (false or null).

### <a id="Examath_Core_Environment_Env_Clear"></a> Clear\(\)

Clears all blocks in the `Output`

```csharp
[RelayCommand]
public void Clear()
```

### <a id="Examath_Core_Environment_Env_In_System_String_System_String_"></a> In\(string, string\)

Creates and shows a new `Asker` dialog
with a single `StringQ` (`String`, `TextBoxInput`) question

```csharp
public string In(string question = "Enter input", string defaultValue = "")
```

#### Parameters

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

Title of dialog

`defaultValue` [string](https://learn.microsoft.com/dotnet/api/system.string)

The default string value shown in the dialog, by default an empty string

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The text in the box when the dialog closed, even if the user closed the window instead of pressing Ok. This may be blank.

### <a id="Examath_Core_Environment_Env_Out_System_Object_Examath_Core_Environment_ConsoleStyle_"></a> Out\(object, ConsoleStyle\)

Outputs a string to this environment console.

```csharp
public override void Out(object message, ConsoleStyle style = ConsoleStyle.Unset)
```

#### Parameters

`message` [object](https://learn.microsoft.com/dotnet/api/system.object)

The string to print to the console

`style` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

The style of message

#### Remarks

This is thread safe.

### <a id="Examath_Core_Environment_Env_OutBlock_System_Windows_Documents_Block_Examath_Core_Environment_ConsoleStyle_System_String_"></a> OutBlock\(Block, ConsoleStyle, string\)

Outputs a `Block` to this environment console. For custom-formatted messages

```csharp
public override void OutBlock(Block block, ConsoleStyle style = ConsoleStyle.Unset, string tooltip = "")
```

#### Parameters

`block` [Block](https://learn.microsoft.com/dotnet/api/system.windows.documents.block)

The section to output

`style` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

The style of message

`tooltip` [string](https://learn.microsoft.com/dotnet/api/system.string)

An optional tooltip for the block. By default the timestamp is added.

#### Remarks

Use `Out` if formatting is not needed.
If the block already exists inside `Output`, then it's moved to last.
This is not thread safe. Call it from the UI thread.

### <a id="Examath_Core_Environment_Env_StartLog_System_String_"></a> StartLog\(string\)

Creates a new `Log` and adds it to this console as a `Section`

```csharp
public Log StartLog(string title = "")
```

#### Parameters

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

Optional heading for this `Log`

#### Returns

 [Log](Examath.Core.Environment.Log.md)

The new `Log`

#### Remarks

This is not thread safe. Call it from the UI thread.

### <a id="Examath_Core_Environment_Env_BlockOutputted"></a> BlockOutputted

Occurs when a new block is outputted to the console.

```csharp
public event EventHandler? BlockOutputted
```

#### Event Type

 [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler)?

