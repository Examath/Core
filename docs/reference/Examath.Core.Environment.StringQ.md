# <a id="Examath_Core_Environment_StringQ"></a> Class StringQ

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a question that accepts a `String` using a `TextBox`

```csharp
public class StringQ : Question<string, TextBoxInput>, IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Question<string, TextBoxInput\>](Examath.Core.Environment.Question\-2.md) ← 
[StringQ](Examath.Core.Environment.StringQ.md)

#### Implements

[IQuestionBlock](Examath.Core.Environment.IQuestionBlock.md), 
[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

#### Inherited Members

[Question<string, TextBoxInput\>.Label](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_Label), 
[Question<string, TextBoxInput\>.HelpText](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_HelpText), 
[Question<string, TextBoxInput\>.IsFocused](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_IsFocused), 
[Question<string, TextBoxInput\>.UpdateSourceTrigger](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_UpdateSourceTrigger), 
[Question<string, TextBoxInput\>.Value](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_Value), 
[Question<string, TextBoxInput\>.ToString\(\)](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_ToString)

## Constructors

### <a id="Examath_Core_Environment_StringQ__ctor_System_String_System_String_"></a> StringQ\(string, string\)

Creates a new question that accepts a `String` using a `TextBox`

```csharp
public StringQ(string defaultValue = "", string label = "")
```

#### Parameters

`defaultValue` [string](https://learn.microsoft.com/dotnet/api/system.string)

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

