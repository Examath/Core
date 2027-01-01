# <a id="Examath_Core_Environment_IQuestionBlock"></a> Interface IQuestionBlock

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a block that asks the user a question in the `Asker` dialog

```csharp
public interface IQuestionBlock : IAskerBlock
```

#### Implements

[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

## Properties

### <a id="Examath_Core_Environment_IQuestionBlock_HelpText"></a> HelpText

Gets or sets the tooltip of the question

```csharp
string HelpText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_IQuestionBlock_IsFocused"></a> IsFocused

Gets or sets whether this question should be focused first

```csharp
bool IsFocused { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Environment_IQuestionBlock_Label"></a> Label

Gets or sets the always visible label for the question

```csharp
string Label { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_IQuestionBlock_UpdateSourceTrigger"></a> UpdateSourceTrigger

Gets or sets when the answer is written back to its source

```csharp
UpdateSourceTrigger UpdateSourceTrigger { get; set; }
```

#### Property Value

 [UpdateSourceTrigger](https://learn.microsoft.com/dotnet/api/system.windows.data.updatesourcetrigger)

