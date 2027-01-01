# <a id="Examath_Core_Model_ObjectLinkingException"></a> Class ObjectLinkingException

Namespace: [Examath.Core.Model](Examath.Core.Model.md)  
Assembly: Examath.Core.dll  

Represents an exception thrown when an object reference for a
specific identifier could not be found during initialization.

```csharp
public sealed class ObjectLinkingException : Exception, ISerializable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[ObjectLinkingException](Examath.Core.Model.ObjectLinkingException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

## Constructors

### <a id="Examath_Core_Model_ObjectLinkingException__ctor_System_Object_System_Object_System_Type_"></a> ObjectLinkingException\(object, object, Type\)

Creates a `ObjectLinkingException` specifying the subject, target identifier and type.

```csharp
public ObjectLinkingException(object subject, object targetIdentifier, Type targetType)
```

#### Parameters

`subject` [object](https://learn.microsoft.com/dotnet/api/system.object)

The object attempting to make a link using it's `TargetIdentifier`

`targetIdentifier` [object](https://learn.microsoft.com/dotnet/api/system.object)

The ID of the target object that cannot be found

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

The type of the target object

### <a id="Examath_Core_Model_ObjectLinkingException__ctor_System_Object_System_Object_System_Type_System_Exception_"></a> ObjectLinkingException\(object, object, Type, Exception\)

Creates a `ObjectLinkingException` specifying the subject, target identifier and type, and inner exception.

```csharp
public ObjectLinkingException(object subject, object targetIdentifier, Type targetType, Exception innerException)
```

#### Parameters

`subject` [object](https://learn.microsoft.com/dotnet/api/system.object)

The object attempting to make a link using it's `TargetIdentifier`

`targetIdentifier` [object](https://learn.microsoft.com/dotnet/api/system.object)

The ID of the target object that cannot be found

`targetType` [Type](https://learn.microsoft.com/dotnet/api/system.type)

The type of the target object

`innerException` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

<inheritdoc></inheritdoc>

## Properties

### <a id="Examath_Core_Model_ObjectLinkingException_Subject"></a> Subject

The object attempting to make a link using it's `TargetIdentifier`

```csharp
public object Subject { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

### <a id="Examath_Core_Model_ObjectLinkingException_TargetIdentifier"></a> TargetIdentifier

The ID of the target object that cannot be found

```csharp
public object TargetIdentifier { get; }
```

#### Property Value

 [object](https://learn.microsoft.com/dotnet/api/system.object)

### <a id="Examath_Core_Model_ObjectLinkingException_TargetType"></a> TargetType

The type of the target object

```csharp
public Type TargetType { get; }
```

#### Property Value

 [Type](https://learn.microsoft.com/dotnet/api/system.type)

