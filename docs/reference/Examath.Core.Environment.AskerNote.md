# <a id="Examath_Core_Environment_AskerNote"></a> Class AskerNote

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Outputs an `Object`, as a `Label`, in the `Asker` dialog

```csharp
public class AskerNote : IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AskerNote](Examath.Core.Environment.AskerNote.md)

#### Implements

[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

## Constructors

### <a id="Examath_Core_Environment_AskerNote__ctor_System_Object_System_String_"></a> AskerNote\(object, string\)

Defines an `AskerNote` with the specified `content`

```csharp
public AskerNote(object content, string contentStringFormat = "")
```

#### Parameters

`content` [object](https://learn.microsoft.com/dotnet/api/system.object)

The content of the displayed `Label`

`contentStringFormat` [string](https://learn.microsoft.com/dotnet/api/system.string)

Sets the `ContentStringFormat` of the displayed `Label`

### <a id="Examath_Core_Environment_AskerNote__ctor_System_Object_System_String_System_String_"></a> AskerNote\(object, string, string\)

Defines an `AskerNote` bound to the specified `source`

```csharp
public AskerNote(object source, string property, string contentStringFormat = "")
```

#### Parameters

`source` [object](https://learn.microsoft.com/dotnet/api/system.object)

Source of binding

`property` [string](https://learn.microsoft.com/dotnet/api/system.string)

Property to bind

`contentStringFormat` [string](https://learn.microsoft.com/dotnet/api/system.string)

Sets the `ContentStringFormat` of the displayed `Label`

## Methods

### <a id="Examath_Core_Environment_AskerNote_Finish_System_Windows_Controls_Control_"></a> Finish\(Control\)

Clears bindings if any

```csharp
public void Finish(Control control)
```

#### Parameters

`control` [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

### <a id="Examath_Core_Environment_AskerNote_GetControl"></a> GetControl\(\)

Creates a Element associated with this AskerBlock

```csharp
public Control GetControl()
```

#### Returns

 [Control](https://learn.microsoft.com/dotnet/api/system.windows.controls.control)

