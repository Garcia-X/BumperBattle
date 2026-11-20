# BumperBattle

**A 3D Multiplayer Bumper Car Battle Game**

**Developer:** Xavier Garcia  
**Engine:** Unity 6  
**Language:** C#  
**Project Status:** Active Development

---

## 1. Project Overview

BumperBattle is a 3D multiplayer bumper car game where players compete in an arena and attempt to knock opposing drivers out of their vehicles.

The game combines arcade-style driving with physics-based collisions and ragdoll characters. Players control bumper cars, crash into opponents, and try to survive or earn points through successful knockouts.

The current development goal is to create an online multiplayer game supporting **2–8 players**, with multiple arenas, customizable characters, different game modes, and configurable match rules.

## 2. Developer and Responsibilities

**Xavier Garcia - Solo Developer**

BumperBattle is currently being developed as an individual project. All programming, testing, design, and project management are handled by Xavier Garcia.

### Development Responsibilities

- **Gameplay Programming:** Vehicle movement, acceleration, braking, steering, and collision detection.
- **Physics Systems:** Crash-test dummy ragdolls, driver attachments, vehicle stability, and knockout physics.
- **Multiplayer Networking:** Network player spawning, player ownership, synchronized movement, Unity Relay, and online connections.
- **Game Design:** Game modes, match rules, scoring, respawning, and victory conditions.
- **Level Design:** Arena layouts, playable boundaries, obstacles, and dynamic spawning.
- **Character Customization:** Planning cosmetic options, including hats and other accessories.
- **Testing and Debugging:** Testing vehicle behavior, collision physics, multiplayer connections, and gameplay stability.
- **Version Control:** Maintaining the GitHub repository, commits, and project documentation.

## 3. Current Development Progress

### Vehicle Physics and Controls
- Implemented bumper car acceleration, braking, reversing, and steering.
- Added vehicle stability and handling adjustments.
- Created reusable bumper car prefabs.

### Crash Dummy and Knockout System
- Created physics-based crash-test dummy drivers.
- Attached drivers to their seats and steering wheels using physics joints.
- Implemented collision-based knockouts.
- Added directional ejection and ragdoll movement.

### Multiplayer Networking
- Implemented multiplayer using Unity Netcode for GameObjects.
- Added independent player controls and player-specific cameras.
- Synchronized bumper car movement across connected players.
- Implemented synchronized knockout events.
- Added online hosting and joining through Unity Relay using join codes.

### Arena and Spawning
- Created a test arena for gameplay development.
- Implemented playable-zone boundaries.
- Developed dynamic spawn-location calculations.
- Added obstacle clearance, ground detection, and player separation checks.
- Added predictive spawn safety calculations based on moving vehicles.

The current multiplayer prototype has been successfully tested with two players. Support for larger matches is still in development.

## 4. Gameplay Demonstration

The following video demonstrates BumperBattle's current gameplay development.

**[Watch BumperBattle Gameplay Demo on YouTube](https://youtu.be/VL59uRqP9E0?is=24jUCD3cV8D17Tny)**

The video provides a look at the project's current prototype and gameplay mechanics.

## 5. Planned Game Modes

### Last Driver Standing

Players begin with **5 lives** and attempt to eliminate opponents by knocking their drivers out of their bumper cars.

Players lose a life when knocked out and respawn if they have lives remaining. The last surviving player wins.

### Knockout Frenzy

Players compete in a **5-minute match** to earn the highest number of knockouts.

Players respawn after being eliminated and continue competing until the match ends.

### Planned Match Settings

| Setting | Current Target |
|---|---|
| Player Count | 2–8 |
| Last Driver Standing Lives | 5 |
| Knockout Frenzy Duration | 5 minutes |
| Respawn Delay | 5 seconds |
| Respawn Protection | 3 seconds |
| Tied Matches | Overtime |
| Double Knockouts | Allowed |

These rules are development targets. The complete scoring, respawning, and victory systems are still being implemented.

## 6. Future Development Goals

- Complete the match management, scoring, respawning, and victory systems.
- Expand multiplayer testing and support to eight players.
- Develop additional arenas with different obstacles and layouts.
- Implement a dedicated main menu and multiplayer lobby.
- Allow hosts to select maps, game modes, and match rules.
- Add character customization, including hats and cosmetics.
- Improve character animations, visual effects, sound, and gameplay presentation.
- Continue multiplayer performance testing and physics optimization.

## 7. Development Tools and Technologies

| Tool | Purpose |
|---|---|
| Unity 6 | Game development engine |
| C# | Gameplay and networking programming |
| Netcode for GameObjects | Multiplayer object synchronization |
| Unity Transport | Network communication |
| Unity Relay | Online connections and join codes |
| Cinemachine | Player-following cameras |
| Git and GitHub | Version control and project management |

## 8. Current Project Status

BumperBattle is an active work-in-progress.

The core vehicle physics, crash-test dummy knockouts, and two-player online multiplayer functionality are operational.

Current development is focused on dynamic spawn safety, match rules, scoring, and preparing the game for larger multiplayer matches.

The long-term goal is to create a complete multiplayer bumper car game with competitive game modes, multiple arenas, character customization, and a polished user interface.

---

**Developed by Xavier Garcia**  
*3D Game Development Project*
