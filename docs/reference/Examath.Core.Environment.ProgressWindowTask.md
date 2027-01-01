# <a id="Examath_Core_Environment_ProgressWindowTask"></a> Class ProgressWindowTask

Namespace: [Examath.Core.Environment](Examath.Core.Environment.md)  
Assembly: Examath.Core.dll  

Represents the value of a progress bar in the `ProgressWindow`

```csharp
public class ProgressWindowTask : ObservableObject, INotifyPropertyChanged, INotifyPropertyChanging, IProgress<double>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObservableObject](https://learn.microsoft.com/dotnet/api/communitytoolkit.mvvm.componentmodel.observableobject) ← 
[ProgressWindowTask](Examath.Core.Environment.ProgressWindowTask.md)

#### Implements

[INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged), 
[INotifyPropertyChanging](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanging), 
[IProgress<double\>](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)

## Constructors

### <a id="Examath_Core_Environment_ProgressWindowTask__ctor_System_String_System_Double_"></a> ProgressWindowTask\(string, double\)

Creates a new `ProgressWindowTask` with the specified `header` and `Maximum` with the value set to zero

```csharp
public ProgressWindowTask(string header = "", double maximum = 1)
```

#### Parameters

`header` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maximum` [double](https://learn.microsoft.com/dotnet/api/system.double)

## Properties

### <a id="Examath_Core_Environment_ProgressWindowTask_Header"></a> Header

Gets the header of the progress bar

```csharp
public string Header { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Examath_Core_Environment_ProgressWindowTask_Maximum"></a> Maximum

Gets or sets the maximum value of the progress bar

```csharp
public double Maximum { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Examath_Core_Environment_ProgressWindowTask_Value"></a> Value

Gets or sets the current value of the progress bar

```csharp
public double Value { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

## Methods

### <a id="Examath_Core_Environment_ProgressWindowTask_Increment"></a> Increment\(\)

Increase value by 1

```csharp
public void Increment()
```

### <a id="Examath_Core_Environment_ProgressWindowTask_Report_System_Double_"></a> Report\(double\)

Reports a value, safely marshaling the property change to the WPF dispatcher.

```csharp
public void Report(double value)
```

#### Parameters

`value` [double](https://learn.microsoft.com/dotnet/api/system.double)

The new progress value.

