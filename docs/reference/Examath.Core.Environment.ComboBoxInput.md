# <a id="Examath_Core_Environment_ComboBoxInput"></a> Class ComboBoxInput

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a question that uses a `ComboBox` in the `Asker` dialog

```csharp
public class ComboBoxInput : QuestionBlock, IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QuestionBlock](Examath.Core.Environment.QuestionBlock.md) ← 
[ComboBoxInput](Examath.Core.Environment.ComboBoxInput.md)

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

### <a id="Examath_Core_Environment_ComboBoxInput__ctor"></a> ComboBoxInput\(\)

Creates an empty question. Set `Source` and `Property` before showing it.

```csharp
public ComboBoxInput()
```

### <a id="Examath_Core_Environment_ComboBoxInput__ctor_System_Object_System_String_System_Collections_IEnumerable_System_String_"></a> ComboBoxInput\(object, string, IEnumerable, string\)

Creates a question meant for a `ComboBox`

```csharp
public ComboBoxInput(object source, string property, IEnumerable itemsSource, string label = "")
```

#### Parameters

`source` [object](https://learn.microsoft.com/dotnet/api/system.object)

Source of binding

`property` [string](https://learn.microsoft.com/dotnet/api/system.string)

Property to bind to the selected item

`itemsSource` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

The items the user can choose from

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

Optional label

## Properties

### <a id="Examath_Core_Environment_ComboBoxInput_ItemsSource"></a> ItemsSource

Gets or sets the items the user can choose from

```csharp
public IEnumerable? ItemsSource { get; set; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)?

## Methods

### <a id="Examath_Core_Environment_ComboBoxInput_GetControl"></a> GetControl\(\)

Creates the control that displays this question

```csharp
public override Control GetControl()
```

#### Returns

 [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

The bound control

