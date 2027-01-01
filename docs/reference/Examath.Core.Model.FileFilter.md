# <a id="Examath_Core_Model_FileFilter"></a> Struct FileFilter

Namespace: [Examath.Core.Model](Examath.Core.Model.md)  
Assembly: Examath.Core.dll  

Represents an extension filter for file dialogs

```csharp
public struct FileFilter
```

## Constructors

### <a id="Examath_Core_Model_FileFilter__ctor_System_String_System_String___"></a> FileFilter\(string, params string\[\]\)

Creates a new file filter of the specified `patterns`
for `FileDialog`,
where the `header` and `patterns` are displayed to the user.

```csharp
public FileFilter(string header, params string[] patterns)
```

#### Parameters

`header` [string](https://learn.microsoft.com/dotnet/api/system.string)

Text displayed to the user. Do not include pattern

`patterns` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

Filter pattern(s), e.g. <code>*.txt</code>

#### Remarks

If patterns should not be automatically displayed,
use `#ctor`

### <a id="Examath_Core_Model_FileFilter__ctor_System_String_System_Boolean_System_String___"></a> FileFilter\(string, bool, params string\[\]\)

Creates a new file filter of the specified `patterns`
for `FileDialog`,
 where the `header`, and `patterns` are displayed to the user
 if `showPattensInHeader` is true.

```csharp
public FileFilter(string header, bool showPattensInHeader, params string[] patterns)
```

#### Parameters

`header` [string](https://learn.microsoft.com/dotnet/api/system.string)

Text displayed to the user

`showPattensInHeader` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether patterns should be shown in the header in brackets

`patterns` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

Filter pattern(s), e.g. <code>*.txt</code>

## Fields

### <a id="Examath_Core_Model_FileFilter_All"></a> All

Returns the file filter for all files (<code>*.*</code>)

```csharp
public static readonly FileFilter All
```

#### Field Value

 [FileFilter](Examath.Core.Model.FileFilter.md)

### <a id="Examath_Core_Model_FileFilter_Text"></a> Text

Returns the file filter for text files (<code>*.txt</code>)

```csharp
public static readonly FileFilter Text
```

#### Field Value

 [FileFilter](Examath.Core.Model.FileFilter.md)

### <a id="Examath_Core_Model_FileFilter_WpfImages"></a> WpfImages

Image formats supported by `Bitmap`

```csharp
public static readonly FileFilter WpfImages
```

#### Field Value

 [FileFilter](Examath.Core.Model.FileFilter.md)

### <a id="Examath_Core_Model_FileFilter_Xml"></a> Xml

Returns the file filter for xml files (<code>*.xml</code>)

```csharp
public static readonly FileFilter Xml
```

#### Field Value

 [FileFilter](Examath.Core.Model.FileFilter.md)

## Methods

### <a id="Examath_Core_Model_FileFilter_GetFirstExtension"></a> GetFirstExtension\(\)

Gets the extension of the first pattern

```csharp
public readonly string GetFirstExtension()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The extension as a string, including the dot. e.g: <code>.txt</code>

### <a id="Examath_Core_Model_FileFilter_Join_Examath_Core_Model_FileFilter___"></a> Join\(params FileFilter\[\]\)

Joins the specified file filters into a single string.

```csharp
public static string Join(params FileFilter[] fileFilters)
```

#### Parameters

`fileFilters` [FileFilter](Examath.Core.Model.FileFilter.md)\[\]

The list of `FileFilter`s to combine

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

A string of extensions  in the format expected by 
the `FileDialog`

### <a id="Examath_Core_Model_FileFilter_ToString"></a> ToString\(\)

Returns the string representation of this file filter in the format expected by
the `FileDialog`

```csharp
public override readonly string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

