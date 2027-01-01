# <a id="Examath_Core_Utils_XML"></a> Class XML

Namespace: [Examath.Core.Utils](Examath.Core.Utils.md)  
Assembly: Examath.Core.dll  

Utilities for loading XML files

```csharp
public static class XML
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[XML](Examath.Core.Utils.XML.md)

## Methods

### <a id="Examath_Core_Utils_XML_LoadAsync__1_System_String_"></a> LoadAsync<T\>\(string\)

Deserialize an XML file to `T` object asynchronously
using a one-time `XmlSerializer`

```csharp
public static Task<T?> LoadAsync<T>(string fileLocation)
```

#### Parameters

`fileLocation` [string](https://learn.microsoft.com/dotnet/api/system.string)

Location of xml file

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<T?\>

The object

#### Type Parameters

`T` 

The type to deserialize to

### <a id="Examath_Core_Utils_XML_Save__1_System_String___0_System_Xml_XmlWriterSettings_"></a> Save<T\>\(string, T, XmlWriterSettings?\)

Serialize an object of type `T` to an XML file synchronously

```csharp
public static void Save<T>(string fileLocation, T data, XmlWriterSettings? xmlWriterSettings = null)
```

#### Parameters

`fileLocation` [string](https://learn.microsoft.com/dotnet/api/system.string)

Location of xml file

`data` T

The object to serialize

`xmlWriterSettings` [XmlWriterSettings](https://learn.microsoft.com/dotnet/api/system.xml.xmlwritersettings)?

The settings to use. If this is null, then the default settings are used

#### Type Parameters

`T` 

The type to serialize from

#### Remarks

Use `SaveAsync``  for asynchronous saving.
This method does not catch any exceptions.

### <a id="Examath_Core_Utils_XML_SaveAsync__1_System_String___0_System_Xml_XmlWriterSettings_"></a> SaveAsync<T\>\(string, T, XmlWriterSettings?\)

Serialize an object of type `T` to an XML file asynchronously

```csharp
public static Task SaveAsync<T>(string fileLocation, T data, XmlWriterSettings? xmlWriterSettings = null)
```

#### Parameters

`fileLocation` [string](https://learn.microsoft.com/dotnet/api/system.string)

Location of xml file

`data` T

The object to serialize

`xmlWriterSettings` [XmlWriterSettings](https://learn.microsoft.com/dotnet/api/system.xml.xmlwritersettings)?

The settings to use. If this is null, then the default settings are used

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

#### Type Parameters

`T` 

The type to serialize from

#### Remarks

Use `Save`` for synchronous saving.
This method does not catch any exceptions.

### <a id="Examath_Core_Utils_XML_TryLoadAsync__1_System_String_"></a> TryLoadAsync<T\>\(string\)

Calls `LoadAsync`` within a try-catch block,

```csharp
public static Task<T?> TryLoadAsync<T>(string fileLocation)
```

#### Parameters

`fileLocation` [string](https://learn.microsoft.com/dotnet/api/system.string)

Location of xml file

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<T?\>

The object, or default if an error occurred

#### Type Parameters

`T` 

The type to deserialize to

