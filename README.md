# Software Design in C# · Ulearn

**English** · [Русский](README.ru.md)

My solutions to exercises from Ulearn’s “Проектирование на C#” (Software Design in C#) course, part of my university studies in object-oriented programming. The [OOP.sln](OOP.sln) solution contains 26 projects at different stages of completion.

## First example — logging stack operations

How can you record every push and pop without making the stack responsible for logging? In [ObservableStack.cs](Delegates.Observers/ObservableStack.cs), the stack raises an `OnChanged` event. A separate logger subscribes through `StackOperationsLogger.SubscribeOn` and records the changes.

```csharp
var stack = new ObservableStack<int>();
var logger = new StackOperationsLogger();
logger.SubscribeOn(stack);

stack.Push(1);
stack.Push(2);
stack.Pop();
stack.Push(10);

Console.WriteLine(logger.GetLog()); // +1+2-2+10
```

The [tests](Delegates.Observers/ObservableStack_should.cs) check the empty log and the sequence of recorded operations. Run both with NUnitLite from the repository root.

```sh
dotnet run --project Delegates.Observers
```

## Projects by topic

| Topic | Examples |
| --- | --- |
| Encapsulation | [RationalNumbers](Incapsulation.RationalNumbers/) · [Weights](Incapsulation.Weights/) · [Failures](Incapsulation.Failures/) · [EnterpriseTask](Incapsulation.EnterpriseTask/) |
| Inheritance | [Geometry](Inheritance.Geometry/) · [MapObjects](Inheritance.MapObjects/) · [DataStructure](Inheritance.DataStructure/) |
| Generics | [BinaryTrees](Generics.BinaryTrees/) · [Tables](Generics.Tables/) · [Robots](Generics.Robots/) |
| Delegates and events | [Observers](Delegates.Observers/) · [TreeTraversal](Delegates.TreeTraversal/) · [Reports](Delegates.Reports/) · [PairsAnalysis](Delegates.PairsAnalysis/) |
| Reflection and expression trees | [Randomness](Reflection.Randomness/) · [Differentiation](Reflection.Differentiation/) |
| Design principles | [ControlDigit](SRP.ControlDigit/) · [FractalPainter](DI-container.FractalPainter/) |
| Domain modeling and API design | [Taxi](Ddd.Taxi/) · [Graph](FluentApi.Graph/) |
| Applied exercises | [BankApi](BankApi/) · [Photoshop](Photoshop/) |
| Resource management and IDisposable | [API](Memory.Api/) · [Timers](Memory.Timers/) |
| Data streams | [Resource stream](Streams.Resources/) · [Compression stream](Streams.Compression/) |

## Build

Build with the .NET 10 SDK. Some projects target .NET 8 and also require the .NET 8 runtime to run.

The [Streams.Compression](Streams.Compression/CustomCompressionStream.cs) exercise on `main` is still in progress. Missing implementations of abstract `Stream` members prevent a full solution build. You can build individual projects independently.

```sh
dotnet build Delegates.Observers
```

For another example, compare the [taxi order model](Ddd.Taxi/Domain/TaxiOrder.cs) with its [tests](Ddd.Taxi/Domain/TaxiOrder_Should.cs).
