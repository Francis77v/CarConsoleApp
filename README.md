# 🏎️ Stack-Based Car Management Console App

This is a simple **C# console application** that demonstrates the use of **Stacks** and basic data structure operations like **Push**, **Pop**, and **Peek**.  
It simulates a small car management system where you can **add**, **undo**, **redo**, and **peek** car entries — all managed through stack operations.

---

## 🚀 Features

### 1. Add Car (`Push`)
- Adds a new `Car` object on top of the main stack (`carStack`).
- Automatically increments the car ID based on the last added car.
- Each car has:
  - `carId` → unique identifier (integer)
  - `carName` → name of the car (string)
  - `carColor` → color of the car (string)

### 2. Undo (`Pop`)
- Removes the last added car from the main stack (`carStack`).
- Moves it to the `redoCarStack` so that it can be redone later.

### 3. Redo (`Push` from redo stack)
- Restores the last undone car from the `redoCarStack` back into the main `carStack`.

### 4. Peek
- Shows the **most recently added car** (the one currently on top of the stack).
- Uses `Peek()` to inspect the top item **without removing it**.

---

## 🧠 Data Structures Used

| Data Structure | Purpose | Operations | Complexity |
|----------------|----------|-------------|-------------|
| `Stack<Car>` | Holds all cars added by the user | `Push()`, `Pop()`, `Peek()` | O(1) |
| `Stack<Car>` (redoCarStack) | Holds undone cars for redo functionality | `Push()`, `Pop()` | O(1) |

All core operations run in **constant time (O(1))**, demonstrating efficient stack behavior.

---

## 🧩 Code Example

```csharp
var carStack = new Stack<Car>();
var redoCarStack = new Stack<Car>();

carStack.Push(new Car(1, "Toyota", "Red"));
carStack.Push(new Car(2, "Egg", "Black"));
// ...

// Add new car
var lastCar = carStack.Peek();
int id = lastCar.carId + 1;
carStack.Push(new Car(id, "NewCar", "Gray"));

// Undo last action
var undo = carStack.Pop();
redoCarStack.Push(undo);

// Redo
var redo = redoCarStack.Pop();
carStack.Push(redo);

// Peek top car
var topCar = carStack.Peek();
Console.WriteLine($"{topCar.carId} : {topCar.carName}");


What do you want to do?
1. Add car.
2. Undo.
3. Redo.
4. Peek car.

> 4
7 : Byd

> 2   // Undo
> 4
6 : Kia

> 3   // Redo
> 4
7 : Byd
