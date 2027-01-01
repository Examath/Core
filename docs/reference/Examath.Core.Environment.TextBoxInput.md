# <a id="Examath_Core_Environment_TextBoxInput"></a> Class TextBoxInput

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a question that uses a `TextBox` in the `Asker` dialog

```csharp
public class TextBoxInput : QuestionBlock, IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QuestionBlock](Examath.Core.Environment.QuestionBlock.md) ← 
[TextBoxInput](Examath.Core.Environment.TextBoxInput.md)

#### Implements

[IQuestionBlock](Examath.Core.Environment.IQuestionBlock.md), 
[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

#### Inherited Members

[QuestionBlock.Source](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_Source), 
[QuestionBlock.Property](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_Property), 
[QuestionBlock.Label](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_Label), 
[QuestionBlock.DisplayDependencyProperty](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_DisplayDependencyProperty), 
[QuestionBlock.HelpText](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_HelpText), 
[QuestionBlock.IsFocused](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_IsFocused), 
[QuestionBlock.UpdateSourceTrigger](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_UpdateSourceTrigger), 
[QuestionBlock.Converter](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_Converter), 
[QuestionBlock.ConverterParameter](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_ConverterParameter), 
[QuestionBlock.Initialise\(Control\)](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_Initialise\_System\_Windows\_Controls\_Control\_), 
[QuestionBlock.GetControl\(\)](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_GetControl), 
[QuestionBlock.Finish\(Control\)](Examath.Core.Environment.QuestionBlock.md\#Examath\_Core\_Environment\_QuestionBlock\_Finish\_System\_Windows\_Controls\_Control\_)

## Constructors

### <a id="Examath_Core_Environment_TextBoxInput__ctor"></a> TextBoxInput\(\)

Creates an empty question. Set `Source` and `Property` before showing it.

```csharp
public TextBoxInput()
```

### <a id="Examath_Core_Environment_TextBoxInput__ctor_System_Object_System_String_System_String_"></a> TextBoxInput\(object, string, string\)

Creates a question meant for a `TextBox`

```csharp
public TextBoxInput(object source, string property, string label = "")
```

#### Parameters

`source` [object](https://learn.microsoft.com/dotnet/api/system.object)

Source of binding

`property` [string](https://learn.microsoft.com/dotnet/api/system.string)

Property to bind

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

Optional label

## Methods

### <a id="Examath_Core_Environment_TextBoxInput_GetControl"></a> GetControl\(\)

Creates the control that displays this question

```csharp
public override Control GetControl()
```

#### Returns

 [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

