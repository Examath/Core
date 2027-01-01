# <a id="Examath_Core_Environment_CheckBoxInput"></a> Class CheckBoxInput

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a question that uses a `CheckBox` in the `Asker` dialog

```csharp
public class CheckBoxInput : QuestionBlock, IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QuestionBlock](Examath.Core.Environment.QuestionBlock.md) ← 
[CheckBoxInput](Examath.Core.Environment.CheckBoxInput.md)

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

### <a id="Examath_Core_Environment_CheckBoxInput__ctor"></a> CheckBoxInput\(\)

Creates an empty question. Set `Source` and `Property` before showing it.

```csharp
public CheckBoxInput()
```

### <a id="Examath_Core_Environment_CheckBoxInput__ctor_System_Object_System_String_System_Object_"></a> CheckBoxInput\(object, string, object?\)

Creates a question meant for a `CheckBox`

```csharp
public CheckBoxInput(object source, string property, object? content = null)
```

#### Parameters

`source` [object](https://learn.microsoft.com/dotnet/api/system.object)

Source of binding

`property` [string](https://learn.microsoft.com/dotnet/api/system.string)

Property to bind

`content` [object](https://learn.microsoft.com/dotnet/api/system.object)?

Content of the CheckBox

## Properties

### <a id="Examath_Core_Environment_CheckBoxInput_Content"></a> Content

Gets or sets the content shown beside the `CheckBox`

```csharp
public object? Content { get; set; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

## Methods

### <a id="Examath_Core_Environment_CheckBoxInput_GetControl"></a> GetControl\(\)

Creates the control that displays this question

```csharp
public override Control GetControl()
```

#### Returns

 [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

The bound control

