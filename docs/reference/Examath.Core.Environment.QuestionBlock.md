# <a id="Examath_Core_Environment_QuestionBlock"></a> Class QuestionBlock

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Base class for questions that bind a control in the `Asker` dialog to a property of an object

```csharp
public abstract class QuestionBlock : IQuestionBlock, IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QuestionBlock](Examath.Core.Environment.QuestionBlock.md)

#### Derived

[CheckBoxInput](Examath.Core.Environment.CheckBoxInput.md), 
[ComboBoxInput](Examath.Core.Environment.ComboBoxInput.md), 
[FilePickerInput](Examath.Core.Environment.FilePickerInput.md), 
[ListTextBoxInput](Examath.Core.Environment.ListTextBoxInput.md), 
[TextBoxInput](Examath.Core.Environment.TextBoxInput.md)

#### Implements

[IQuestionBlock](Examath.Core.Environment.IQuestionBlock.md), 
[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

## Constructors

### <a id="Examath_Core_Environment_QuestionBlock__ctor"></a> QuestionBlock\(\)

Creates an empty question. Set `Source` and `Property` before showing it.

```csharp
public QuestionBlock()
```

### <a id="Examath_Core_Environment_QuestionBlock__ctor_System_Object_System_String_System_String_System_Windows_DependencyProperty_"></a> QuestionBlock\(object, string, string, DependencyProperty\)

Creates a question bound to a property

```csharp
public QuestionBlock(object source, string property, string label, DependencyProperty displayDependencyProperty)
```

#### Parameters

`source` [object](https://learn.microsoft.com/dotnet/api/system.object)

Source of binding

`property` [string](https://learn.microsoft.com/dotnet/api/system.string)

Property to bind

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

Label of the question

`displayDependencyProperty` [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)

The property of the control that displays the answer

## Properties

### <a id="Examath_Core_Environment_QuestionBlock_Converter"></a> Converter

Gets or sets the optional converter used between the answer and the control

```csharp
public IValueConverter? Converter { get; set; }
```

#### Property Value

 [IValueConverter](https://learn.microsoft.com/dotnet/api/system.windows.data.ivalueconverter)?

### <a id="Examath_Core_Environment_QuestionBlock_ConverterParameter"></a> ConverterParameter

Gets or sets the parameter to be used on the converter

```csharp
public object ConverterParameter { get; set; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

### <a id="Examath_Core_Environment_QuestionBlock_DisplayDependencyProperty"></a> DisplayDependencyProperty

Gets or sets the property of the control that displays the answer, e.g. `TextProperty`

```csharp
public DependencyProperty? DisplayDependencyProperty { get; set; }
```

#### Property Value

 [DependencyProperty](https://learn.microsoft.com/dotnet/api/system.windows.dependencyproperty)?

### <a id="Examath_Core_Environment_QuestionBlock_HelpText"></a> HelpText

Gets or sets the tooltip of the question

```csharp
public string HelpText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_QuestionBlock_IsFocused"></a> IsFocused

Gets or sets whether this question should be focused first

```csharp
public bool IsFocused { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Environment_QuestionBlock_Label"></a> Label

Gets or sets the always visible label for the question

```csharp
public string Label { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_QuestionBlock_Property"></a> Property

Gets or sets the name of the property on `Source` that holds the answer

```csharp
public string Property { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_QuestionBlock_Source"></a> Source

Gets or sets the object that holds the answer

```csharp
public object? Source { get; set; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)?

### <a id="Examath_Core_Environment_QuestionBlock_UpdateSourceTrigger"></a> UpdateSourceTrigger

Gets or sets when the answer is written back to its source

```csharp
public UpdateSourceTrigger UpdateSourceTrigger { get; set; }
```

#### Property Value

 [UpdateSourceTrigger](https://learn.microsoft.com/dotnet/api/system.windows.data.updatesourcetrigger)

## Methods

### <a id="Examath_Core_Environment_QuestionBlock_Finish_System_Windows_Controls_Control_"></a> Finish\(Control\)

Writes the answer back to `Source` and clears the bindings

```csharp
public virtual void Finish(Control control)
```

#### Parameters

`control` [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

The control created by `GetControl`

#### Remarks

Called whenever the dialog closes, including when it is cancelled.

### <a id="Examath_Core_Environment_QuestionBlock_GetControl"></a> GetControl\(\)

Creates the control that displays this question

```csharp
public abstract Control GetControl()
```

#### Returns

 [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

The bound control

### <a id="Examath_Core_Environment_QuestionBlock_Initialise_System_Windows_Controls_Control_"></a> Initialise\(Control\)

Creates and returns a bound control for display in the `Asker` dialog

```csharp
protected virtual Control Initialise(Control control)
```

#### Parameters

`control` [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

The control to apply the binding to

#### Returns

 [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

The control for display in the `Asker` dialog

