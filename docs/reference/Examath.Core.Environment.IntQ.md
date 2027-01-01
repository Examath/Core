# <a id="Examath_Core_Environment_IntQ"></a> Class IntQ

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a question that accepts an `Int32` using a `TextBox`

```csharp
public class IntQ : Question<int, TextBoxInput>, IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Question<int, TextBoxInput\>](Examath.Core.Environment.Question\-2.md) ← 
[IntQ](Examath.Core.Environment.IntQ.md)

#### Implements

[IQuestionBlock](Examath.Core.Environment.IQuestionBlock.md), 
[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

#### Inherited Members

[Question<int, TextBoxInput\>.Label](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_Label), 
[Question<int, TextBoxInput\>.HelpText](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_HelpText), 
[Question<int, TextBoxInput\>.IsFocused](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_IsFocused), 
[Question<int, TextBoxInput\>.UpdateSourceTrigger](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_UpdateSourceTrigger), 
[Question<int, TextBoxInput\>.Value](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_Value), 
[Question<int, TextBoxInput\>.ToString\(\)](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_ToString)

## Constructors

### <a id="Examath_Core_Environment_IntQ__ctor_System_Int32_System_String_"></a> IntQ\(int, string\)

Creates a new question that accepts an `Int32` using a `TextBox`

```csharp
public IntQ(int defaultValue = 0, string label = "")
```

#### Parameters

`defaultValue` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

