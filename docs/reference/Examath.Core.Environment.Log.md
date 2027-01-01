# <a id="Examath_Core_Environment_Log"></a> Class Log

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents the method of outputting to a section inside an `Env` console.

```csharp
public class Log : OutputBase
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OutputBase](Examath.Core.Environment.OutputBase.md) ← 
[Log](Examath.Core.Environment.Log.md)

#### Inherited Members

[OutputBase.OutBlock\(Block, ConsoleStyle, string\)](Examath.Core.Environment.OutputBase.md\#Examath\_Core\_Environment\_OutputBase\_OutBlock\_System\_Windows\_Documents\_Block\_Examath\_Core\_Environment\_ConsoleStyle\_System\_String\_), 
[OutputBase.OutException\(Exception, string\)](Examath.Core.Environment.OutputBase.md\#Examath\_Core\_Environment\_OutputBase\_OutException\_System\_Exception\_System\_String\_), 
[OutputBase.Out\(object, ConsoleStyle\)](Examath.Core.Environment.OutputBase.md\#Examath\_Core\_Environment\_OutputBase\_Out\_System\_Object\_Examath\_Core\_Environment\_ConsoleStyle\_)

## Remarks

Only `OutException` is thread safe. Call the other methods from the UI thread.

## Constructors

### <a id="Examath_Core_Environment_Log__ctor_System_Windows_Documents_FlowDocument_System_String_"></a> Log\(FlowDocument, string\)

Initialises a new `Log`

```csharp
public Log(FlowDocument parent, string title = "")
```

#### Parameters

`parent` [FlowDocument](https://learn.microsoft.com/dotnet/api/system.windows.documents.flowdocument)

The `FlowDocument` that this Log will be inserted into

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

Optional heading for this `Log`

#### Remarks

Use the wrapper `StartLog` instead

## Properties

### <a id="Examath_Core_Environment_Log_Output"></a> Output

The section containing the displayed output of this class

```csharp
public Section Output { get; set; }
```

#### Property Value

 [Section](https://learn.microsoft.com/dotnet/api/system.windows.documents.section)

## Methods

### <a id="Examath_Core_Environment_Log_EndTiming_System_String_"></a> EndTiming\(string\)

Stops the stopwatch if it's still running and updates the label for this interval.

```csharp
public void EndTiming(string postScript = "")
```

#### Parameters

`postScript` [string](https://learn.microsoft.com/dotnet/api/system.string)

A message appended to the end of the timing label

### <a id="Examath_Core_Environment_Log_Out_System_Object_Examath_Core_Environment_ConsoleStyle_"></a> Out\(object, ConsoleStyle\)

Displays a standalone uniformly-formatted message to the console.

```csharp
public override void Out(object message, ConsoleStyle type = ConsoleStyle.Unset)
```

#### Parameters

`message` [object](https://learn.microsoft.com/dotnet/api/system.object)

The message to output

`type` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

#### Remarks

Use `OutBlock` if custom or dynamic content is needed.

### <a id="Examath_Core_Environment_Log_OutBlock_System_Windows_Documents_Block_Examath_Core_Environment_ConsoleStyle_System_String_"></a> OutBlock\(Block, ConsoleStyle, string\)

Outputs a Paragraph to this section. For custom-formatted messages

```csharp
public override void OutBlock(Block block, ConsoleStyle type = ConsoleStyle.Unset, string tooltip = "")
```

#### Parameters

`block` [Block](https://learn.microsoft.com/dotnet/api/system.windows.documents.block)

The paragraph to output

`type` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

The type of message, similar to Out()

`tooltip` [string](https://learn.microsoft.com/dotnet/api/system.string)

The tooltip to be attached to this block

#### Remarks

Use `Out` if formatting is not needed.

### <a id="Examath_Core_Environment_Log_StartTiming_System_String_"></a> StartTiming\(string\)

Starts the stopwatch, then creates a new paragraph inside the output `Section` to display the progress.

```csharp
public void StartTiming(string label)
```

#### Parameters

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

The label used for this interval, as displayed

#### Remarks

If an interval is already running, `EndTiming` is automatically called.

### <a id="Examath_Core_Environment_Log_UpdateTiming_System_String_"></a> UpdateTiming\(string\)

Edits the label for the most recent timing if `label` is provided, 
and updates the elapsed timestamp

```csharp
public void UpdateTiming(string label = "")
```

#### Parameters

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

The new text the label for the current timing output to have

