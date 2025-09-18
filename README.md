# Obstacle Avoidance Pathfinding Project

This C# application simulates an intelligent navigation system for field agents operating in high-security environments. Agents must avoid guards, fences, sensors, and surveillance cameras to reach mission objectives. The system presents a command-line interface (CLI) and uses the **A\* (A-star)** pathfinding algorithm to calculate safe paths in real-time.

> 🧭 Project completed for **CAB201 – Object Oriented Design** (QUT Semester 1, 2024).  
> Built using **C#** and **.NET 8.0**, following clean OOP principles, exception handling, and testable modular design.

---

## 🎯 Features

- 🧱 **Add obstacles**: Guards, Fences (North/East), Sensors (with radius), and Cameras (infinite cone vision)
- 📡 **Pathfinding**: A* algorithm finds optimal safe paths around all obstacles
- 📍 **Check location safety**: Reports safe movement directions from a location
- 🗺️ **Map visualization**: Prints a text-based grid of obstacles
- ✅ **Input validation**: Handles invalid commands, arguments, and coordinates
- ⚠️ **Dynamic obstacle interaction**: Agent blocked if within camera vision or sensor radius

---

## 🧪 Sample Commands

add guard 3 2
add fence 4 4 north 3
add sensor 2 2 2.5
add camera 3 3 east
check 4 3
map 0 0 10 10
path 1 1 8 8
exit

yaml
Copy code

---

## 🧠 Algorithms Used

- **A\* Pathfinding**:
  - Heuristic: Manhattan distance
  - Avoids all known obstacles
  - Outputs step-by-step directional path (e.g., "Head north for 2 klicks.")

- **Obstacle Detection**:
  - Guard: blocks a single square
  - Fence: blocks a line of squares in a given direction
  - Sensor: circular radius (Euclidean distance using √(x² + y²))
  - Camera: infinite-range cone (blocks all tiles in view)

---

## 🧰 Technologies Used

| Tool            | Usage                          |
|-----------------|--------------------------------|
| C#              | Core programming language      |
| .NET 8.0        | Runtime framework              |
| Object-Oriented | Modular obstacle class design  |
| Console UI      | User input/output              |
| A* Algorithm    | Pathfinding implementation     |
| Exception Handling | Robust input validation     |

---

## 📁 Class Design Overview

- `Obstacle` (abstract base class)
  - `Guard`, `Fence`, `Sensor`, `Camera` (inherit from `Obstacle`)
- `MapManager`: Holds all obstacle data and logic
- `Pathfinder`: Implements the A\* search algorithm
- `UserInterface`: Handles command parsing and output
- `Program.cs`: Entry point for the app

> All public classes/methods include XML documentation (`///`) and meaningful inline comments

---

## ✅ My Contributions

As part of this assignment, I:
- ✅ Designed and implemented the **full object-oriented structure**
- ✅ Developed all obstacle logic with **polymorphism and encapsulation**
- ✅ Implemented the **A\* pathfinding algorithm** from scratch
- ✅ Ensured full **input validation** and clean command parsing
- ✅ Created test scenarios and verified output against assignment specs
- ✅ Used exception handling (`try/catch`, custom validation) for robustness
- ✅ Followed CAB201 rubric for abstraction, cohesion, and clarity

---
