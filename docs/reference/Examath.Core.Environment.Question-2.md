# <a id="Examath_Core_Environment_Question_2"></a> Class Question<T, B\>

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents a generic question and stores the answer

```csharp
public class Question<T, B> : IQuestionBlock, IAskerBlock where B : QuestionBlock, new()
```

#### Type Parameters

`T` 

The type of the answer

`B` 

The `IQuestionBlock` control to display the question

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Question<T, B\>](Examath.Core.Environment.Question\-2.md)

#### Implements

[IQuestionBlock](Examath.Core.Environment.IQuestionBlock.md), 
[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

## Constructors

### <a id="Examath_Core_Environment_Question_2__ctor__0_System_String_"></a> Question\(T, string\)

Creates a new question

```csharp
public Question(T defaultValue, string label = "")
```

#### Parameters

`defaultValue` T

The default answer

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

The label for this question

## Properties

### <a id="Examath_Core_Environment_Question_2_HelpText"></a> HelpText

Gets or sets the tooltip of the question

```csharp
public string HelpText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_Question_2_IsFocused"></a> IsFocused

Gets or sets whether this question should be focused first

```csharp
public bool IsFocused { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Examath_Core_Environment_Question_2_Label"></a> Label

Gets or sets the always visible label for the question

```csharp
public string Label { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_Question_2_UpdateSourceTrigger"></a> UpdateSourceTrigger

Gets or sets the `UpdateSourceTrigger` of the binding between the answer and control

```csharp
public UpdateSourceTrigger UpdateSourceTrigger { get; set; }
```

#### Property Value

 [UpdateSourceTrigger](https://learn.microsoft.com/dotnet/api/system.windows.data.updatesourcetrigger)

### <a id="Examath_Core_Environment_Question_2_Value"></a> Value

Gets or sets the answer of this question

```csharp
public T Value { get; set; }
```

#### Property Value

 T

## Methods

### <a id="Examath_Core_Environment_Question_2_ToString"></a> ToString\(\)

Returns the string representation of the answer `Value` to this question

```csharp
public override string? ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

