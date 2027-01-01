# <a id="Examath_Core_Environment_OutputBase"></a> Class OutputBase

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a method of displaying messages in a console-like rich text document

```csharp
public abstract class OutputBase
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OutputBase](Examath.Core.Environment.OutputBase.md)

#### Derived

[Env](Examath.Core.Environment.Env.md), 
[Log](Examath.Core.Environment.Log.md)

## Methods

### <a id="Examath_Core_Environment_OutputBase_Out_System_Object_Examath_Core_Environment_ConsoleStyle_"></a> Out\(object, ConsoleStyle\)

Displays a standalone uniformly-formatted message to the console.

```csharp
public abstract void Out(object message, ConsoleStyle style = ConsoleStyle.Unset)
```

#### Parameters

`message` [object](https://learn.microsoft.com/dotnet/api/system.object)

The message to output

`style` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

The style of message

#### Remarks

Use `OutBlock` if custom or dynamic content is needed.

### <a id="Examath_Core_Environment_OutputBase_OutBlock_System_Windows_Documents_Block_Examath_Core_Environment_ConsoleStyle_System_String_"></a> OutBlock\(Block, ConsoleStyle, string\)

Adds a tooltip containing either a timestamp or `tooltip` to the `block`.
This must be overridden to style and add the block.

```csharp
public virtual void OutBlock(Block block, ConsoleStyle style = ConsoleStyle.Unset, string tooltip = "")
```

#### Parameters

`block` [Block](https://learn.microsoft.com/dotnet/api/system.windows.documents.block)

The paragraph to output

`style` [ConsoleStyle](Examath.Core.Environment.ConsoleStyle.md)

The style of message, similar to Out()

`tooltip` [string](https://learn.microsoft.com/dotnet/api/system.string)

The tooltip of the block. By default the timestamp is used.

#### Remarks

Use `Out` if formatting is not needed.

### <a id="Examath_Core_Environment_OutputBase_OutException_System_Exception_System_String_"></a> OutException\(Exception, string\)

Outputs a ASO standard exception occurred message.

```csharp
public void OutException(Exception e, string context = "Unknown exception")
```

#### Parameters

`e` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

The exception that was caught

`context` [string](https://learn.microsoft.com/dotnet/api/system.string)

Provide a simplified description of where this error was caught.

#### Remarks

Use this to notify the user that an exception has been caught by a try-catch statement.
Outputs the provided `Message`,
`Source` and `TargetSite`.
This function is thread safe.

