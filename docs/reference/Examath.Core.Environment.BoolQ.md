# <a id="Examath_Core_Environment_BoolQ"></a> Class BoolQ

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a question that accepts a `Boolean` using a `CheckBox`

```csharp
public class BoolQ : Question<bool, CheckBoxInput>, IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Question<bool, CheckBoxInput\>](Examath.Core.Environment.Question\-2.md) ← 
[BoolQ](Examath.Core.Environment.BoolQ.md)

#### Implements

[IQuestionBlock](Examath.Core.Environment.IQuestionBlock.md), 
[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

#### Inherited Members

[Question<bool, CheckBoxInput\>.HelpText](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_HelpText), 
[Question<bool, CheckBoxInput\>.IsFocused](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_IsFocused), 
[Question<bool, CheckBoxInput\>.Label](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_Label), 
[Question<bool, CheckBoxInput\>.ToString\(\)](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_ToString), 
[Question<bool, CheckBoxInput\>.UpdateSourceTrigger](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_UpdateSourceTrigger), 
[Question<bool, CheckBoxInput\>.Value](Examath.Core.Environment.Question\-2.md\#Examath\_Core\_Environment\_Question\_2\_Value)

## Constructors

### <a id="Examath_Core_Environment_BoolQ__ctor_System_Boolean_System_Object_"></a> BoolQ\(bool, object?\)

Creates a new question that accepts a `Boolean` using a `CheckBox`

```csharp
public BoolQ(bool defaultValue = false, object? content = null)
```

#### Parameters

`defaultValue` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`content` [object](https://learn.microsoft.com/dotnet/api/system.object)?

