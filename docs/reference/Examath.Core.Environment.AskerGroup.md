# <a id="Examath_Core_Environment_AskerGroup"></a> Class AskerGroup

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Groups several blocks inside an `Expander` in the `Asker` dialog

```csharp
public class AskerGroup : IAskerBlock
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AskerGroup](Examath.Core.Environment.AskerGroup.md)

#### Implements

[IAskerBlock](Examath.Core.Environment.IAskerBlock.md)

## Constructors

### <a id="Examath_Core_Environment_AskerGroup__ctor_Examath_Core_Environment_AskerGroupOptions_Examath_Core_Environment_IAskerBlock___"></a> AskerGroup\(AskerGroupOptions?, params IAskerBlock\[\]\)

Creates a group of blocks

```csharp
public AskerGroup(AskerGroupOptions? askerGroupOptions, params IAskerBlock[] askerBlocks)
```

#### Parameters

`askerGroupOptions` [AskerGroupOptions](Examath.Core.Environment.AskerGroupOptions.md)?

The header and initial state. Use null for default.

`askerBlocks` [IAskerBlock](Examath.Core.Environment.IAskerBlock.md)\[\]

The blocks to display in this group

## Methods

### <a id="Examath_Core_Environment_AskerGroup_FinishBlocks_System_Windows_Controls_ListBox_Examath_Core_Environment_IAskerBlock___"></a> FinishBlocks\(ListBox, IAskerBlock\[\]\)

Finishes each block, which writes back the answers. Does nothing if any block is null.

```csharp
public static void FinishBlocks(ListBox listbox, IAskerBlock[] _AskerBlocks)
```

#### Parameters

`listbox` [ListBox](https://learn.microsoft.com/dotnet/api/system.windows.controls.listbox)

The list filled by `PopulateBlocks`

`_AskerBlocks` [IAskerBlock](Examath.Core.Environment.IAskerBlock.md)\[\]

The same blocks that were added

### <a id="Examath_Core_Environment_AskerGroup_PopulateBlocks_System_Windows_Controls_ListBox_Examath_Core_Environment_IAskerBlock___"></a> PopulateBlocks\(ListBox, IAskerBlock\[\]\)

Adds the control of each block to a `ListBox`, skipping null blocks

```csharp
public static void PopulateBlocks(ListBox listBox, IAskerBlock[] _AskerBlocks)
```

#### Parameters

`listBox` [ListBox](https://learn.microsoft.com/dotnet/api/system.windows.controls.listbox)

The list to add to

`_AskerBlocks` [IAskerBlock](Examath.Core.Environment.IAskerBlock.md)\[\]

The blocks to add

