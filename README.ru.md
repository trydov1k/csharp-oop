# Проектирование на C# · Ulearn

[English](README.md) · **Русский**

Здесь я собираю решения задач курса «Проектирование на C#» на платформе Ulearn. Курс я прохожу в рамках университетской дисциплины «Объектно-ориентированное программирование». В [OOP.sln](OOP.sln) собраны 26 проектов на разных этапах готовности.

## Первый пример — как записать историю операций со стеком

Как записывать каждое добавление и удаление, если сам стек ничего не знает о журнале? В [ObservableStack.cs](Delegates.Observers/ObservableStack.cs) стек сообщает об изменениях через событие `OnChanged`. Метод `StackOperationsLogger.SubscribeOn` подписывается на него и собирает историю.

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

В [тестах](Delegates.Observers/ObservableStack_should.cs) проверяются пустой журнал и порядок операций. Чтобы запустить оба теста через NUnitLite, выполните из корня репозитория

```sh
dotnet run --project Delegates.Observers
```

## Проекты по темам

| Тема | Примеры |
| --- | --- |
| Инкапсуляция | [RationalNumbers](Incapsulation.RationalNumbers/) · [Weights](Incapsulation.Weights/) · [Failures](Incapsulation.Failures/) · [EnterpriseTask](Incapsulation.EnterpriseTask/) |
| Наследование | [Geometry](Inheritance.Geometry/) · [MapObjects](Inheritance.MapObjects/) · [DataStructure](Inheritance.DataStructure/) |
| Обобщения | [BinaryTrees](Generics.BinaryTrees/) · [Tables](Generics.Tables/) · [Robots](Generics.Robots/) |
| Делегаты и события | [Observers](Delegates.Observers/) · [TreeTraversal](Delegates.TreeTraversal/) · [Reports](Delegates.Reports/) · [PairsAnalysis](Delegates.PairsAnalysis/) |
| Рефлексия и деревья выражений | [Randomness](Reflection.Randomness/) · [Differentiation](Reflection.Differentiation/) |
| Принципы проектирования | [ControlDigit](SRP.ControlDigit/) · [FractalPainter](DI-container.FractalPainter/) |
| Моделирование предметной области и API | [Taxi](Ddd.Taxi/) · [Graph](FluentApi.Graph/) |
| Прикладные задачи | [BankApi](BankApi/) · [Photoshop](Photoshop/) |
| Управление ресурсами и IDisposable | [API](Memory.Api/) · [Таймеры](Memory.Timers/) |
| Потоки данных | [Чтение ресурсов](Streams.Resources/) · [Сжатие данных](Streams.Compression/) |

## Сборка

Для сборки используйте .NET 10 SDK. Часть проектов рассчитана на .NET 8. Для их запуска также понадобится среда выполнения .NET 8.

В ветке `main` задание [Streams.Compression](Streams.Compression/CustomCompressionStream.cs) ещё в работе. Из-за отсутствующих реализаций абстрактных членов `Stream` полная сборка пока не проходит. Примеры можно собирать по отдельности.

```sh
dotnet build Delegates.Observers
```

Для следующего примера сравните [модель заказа такси](Ddd.Taxi/Domain/TaxiOrder.cs) и [тесты переходов между состояниями](Ddd.Taxi/Domain/TaxiOrder_Should.cs).
