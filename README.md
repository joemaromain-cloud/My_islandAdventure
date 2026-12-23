# My_islandAdventure
it includes most of my codes used in island adventure. Mostly for the event system and GamePlay
# Island Adventure (Unity 6 / C#)

An open-world island delivery and time-trial buggy racing game built in Unity 6 using C#. Players explore a 5000x5000 island, manage fuel and loans, complete timed delivery missions, and unlock progressive racing tracks.

## Core Architecture (`allscripts/`)

* **Persistent State & Disk Serialization (`persistobj.cs`):** Implements a thread-safe Singleton (`DontDestroyOnLoad`) paired with `JsonUtility` and `System.IO` to serialize player coins, active loans, fuel levels, tutorial flags, and unlocked track progression to `save.json`.
* **Arcade Vehicle Physics (`wheels.cs`, `raceWheels.cs`):** Custom `WheelCollider` controller featuring speed-dependent steering curves, torque-based fuel consumption, velocity clamping, and real-time wheel mesh pose synchronization.
* **Mission & Economy Loop (`childNpc.cs`, `refuel.cs`, `race.cs`):** Manages timed beacon deliveries, tier scaling, automatic loan repayment thresholds, dynamic fuel purchasing, and race entry validation.
* **Multi-Map Progression & UI (`nextLevel.cs`, `nextTrigger.cs`, `FuelBarUI.cs`, `gamePanel.cs`, `leaverace.cs`):** Controls single-scene track switching, coroutine-based finish transitions, smoothed UI fuel gauges, and pause/scene state management.

## Controls

* **W / A / S / D:** Accelerate, steer, reverse
* **Space:** Handbrake
* **Esc:** Pause / Resume
* **L:** Leave Race Menu

## Tech Stack

* **Engine:** Unity 6 (URP)
* **Language:** C# (.NET)
* **Systems:** Unity Input System, TextMeshPro, `JsonUtility` File Persistence
