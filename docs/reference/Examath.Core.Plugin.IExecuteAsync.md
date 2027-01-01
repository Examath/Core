# <a id="Examath_Core_Plugin_IExecuteAsync"></a> Interface IExecuteAsync

Namespace: [Examath.Core.Plugin](Examath.Core.Plugin.md)  
Assembly: Examath.Core.dll  

Represents a plugin that has asynchronous code that can be executed by user command

```csharp
public interface IExecuteAsync
```

## Methods

### <a id="Examath_Core_Plugin_IExecuteAsync_Execute_Examath_Core_Environment_Env_"></a> Execute\(Env\)

Execute the plugin code asynchronously

```csharp
Task Execute(Env e)
```

#### Parameters

`e` [Env](Examath.Core.Environment.Env.md)

The environment to execute on

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

