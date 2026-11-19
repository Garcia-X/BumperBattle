# BumperBattle

## Developer

**Xavier Garcia**  
Solo Developer

BumperBattle is currently being developed by one person rather than a traditional development group. All current development, testing, and project management are handled by Xavier Garcia.

## Game Description

BumperBattle is a 3D multiplayer bumper car game being developed in Unity 6. Players drive bumper cars around an arena and try to knock opposing drivers out of their vehicles.

The game focuses on physics-based collisions, ragdoll characters, and competitive multiplayer gameplay. The goal is to create a fun arcade-style experience where players can compete in different arenas, customize their characters, and play multiple game modes.

The current target is to support 2–8 players in online matches.

## Current Development Progress

The project currently includes:

- Physics-based bumper car driving with acceleration, braking, reversing, and steering.
- Crash-test dummy drivers with ragdoll physics.
- Collision detection that determines when a driver is knocked out.
- Directional driver ejection during collisions.
- Online multiplayer using Unity Relay and join codes.
- Networked player spawning, independent vehicle controls, and player-specific cameras.
- Knockout events synchronized between players.
- A dynamic spawn-location system that checks arena boundaries, obstacles, and nearby vehicles.

The current prototype has been successfully tested with two players. Support for larger matches is still being developed.

## Planned Game Modes

### Last Driver Standing

Players start with five lives and lose one each time they are knocked out. Players continue respawning until only one remains.

### Knockout Frenzy

Players compete in a five-minute match to earn as many knockouts as possible. The player with the highest score wins.

Both game modes are planned features and are not yet fully implemented.

## Development Responsibilities

**Xavier Garcia - Solo Developer**

- **Programming:** Vehicle controls, collision detection, ragdoll physics, knockouts, and multiplayer systems.
- **Game Design:** Gameplay mechanics, game modes, scoring, respawning, and balancing.
- **Level Design:** Arena layouts, playable boundaries, and obstacle placement.
- **Character Systems:** Crash-test dummy physics, driver attachments, and planned customization.
- **Networking:** Player ownership, synchronized vehicle movement, Unity Relay, and online connections.
- **Testing and Debugging:** Gameplay testing, physics adjustments, multiplayer validation, and bug fixing.
- **Project Management:** GitHub repository maintenance, version control, and development planning.

## Development Tools

- Unity 6
- C#
- Netcode for GameObjects
- Unity Transport
- Unity Relay
- Git and GitHub

## Current Gameplay Demonstration

Gameplay can currently be demonstrated directly in Unity.

The prototype supports two players connecting to the same match, independently driving bumper cars, and knocking opposing drivers out through collisions.

**Gameplay Video:** [Add video link if available]

## Future Development Goals

- Complete dynamic spawning for 2–8 players.
- Implement match scoring, respawning, and victory conditions.
- Create additional arenas with different layouts and obstacles.
- Develop a dedicated main menu and multiplayer lobby.
- Add configurable match rules and map selection.
- Implement character customization, including hats and cosmetics.
- Improve visual presentation, sound effects, and gameplay polish.

## Current Project Status

BumperBattle is an active work-in-progress. The core driving, physics, and two-player online multiplayer systems are functional.

Current development is focused on expanding the match system, improving spawn safety, and preparing the game for matches with up to eight players.
