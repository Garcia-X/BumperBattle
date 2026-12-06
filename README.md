# BumperBattle

**A 3D Multiplayer Bumper Car Battle Game**

**BUILT TO COLLIDE**

**Developer:** Xavier Garcia  
**Engine:** Unity 6  
**Language:** C#  
**Version:** 1.0.0  
**Project Status:** Academic Release Complete - Future Development Planned

---

## 1. Project Overview

BumperBattle is a 3D online multiplayer bumper car game where players compete in an arena and attempt to knock opposing drivers out of their vehicles.

The game combines arcade-style driving with physics-based collisions and ragdoll characters. Players control customizable bumper cars, crash into opponents, and use momentum, positioning, and timing to survive or earn points through successful knockouts.

The completed academic version supports **2–8 players**, three unique arenas, two competitive game modes, customizable characters, persistent multiplayer lobbies, and configurable match rules.

Originally developed as an independent academic game development project, BumperBattle is intended to continue development toward a potential commercial release on Steam.

## 2. Developer and Responsibilities

**Xavier Garcia - Solo Developer**

BumperBattle was developed as an individual project. Programming, game design, asset integration, testing, and project management were handled by Xavier Garcia.

### Development Responsibilities

- **Gameplay Programming:** Vehicle movement, acceleration, braking, steering, collision detection, and knockout mechanics.
- **Physics Systems:** Crash-test dummy ragdolls, driver attachments, vehicle stability, and directional ejection physics.
- **Multiplayer Networking:** Network player spawning, player ownership, synchronized movement, Unity Relay, and persistent multiplayer sessions.
- **Game Design:** Game modes, configurable match rules, scoring, respawning, overtime, and victory conditions.
- **Level Design:** Three unique arenas, environmental lighting, obstacle placement, playable boundaries, and dynamic spawning.
- **Character Customization:** Vehicle colors, driver colors, 100 selectable hats, custom face drawing, and persistent player profiles.
- **Interface Development:** Main menu, customization interface, multiplayer lobby, gameplay HUD, pause menu, and match results.
- **Audio and Visual Effects:** Gameplay sound effects, arena-specific soundtracks, environmental ambience, collision effects, and spawn protection visuals.
- **Testing and Debugging:** Gameplay regression testing, multiplayer synchronization, external playtesting, and performance assessment.
- **Version Control:** Maintaining the GitHub repository, development commits, release branches, and project documentation.

## 3. Completed Development Features

### Vehicle Physics and Controls

- Implemented bumper car acceleration, braking, reversing, and steering.
- Added vehicle stability and arcade-style handling adjustments.
- Created reusable bumper car prefabs.
- Implemented physics-based vehicle collisions.
- Added collision strength and direction calculations.
- Integrated dynamic vehicle audio and collision feedback.

### Crash Dummy and Knockout System

- Created physics-based crash-test dummy drivers.
- Attached drivers to their seats and steering wheels using physics joints.
- Implemented collision-based knockouts.
- Added directional ejection and ragdoll movement.
- Implemented knockout scoring and player elimination.
- Added configurable respawn delays and temporary spawn protection.

### Multiplayer Networking

- Implemented multiplayer using Unity Netcode for GameObjects.
- Added independent player controls and player-specific cameras.
- Synchronized bumper car movement across connected players.
- Implemented server-authoritative knockout events and scoring.
- Added online hosting and joining through Unity Relay using join codes.
- Implemented support for up to eight connected players.
- Added synchronized player display names and character customization.
- Implemented persistent multiplayer lobbies.
- Added rematches, arena switching, and return-to-lobby functionality.

### Arena and Spawning

- Developed three unique playable arenas.
- Implemented playable-zone boundaries.
- Developed dynamic spawn-location calculations.
- Added obstacle clearance, ground detection, and player separation checks.
- Added predictive spawn safety calculations based on moving vehicles.
- Implemented arena-specific lighting, materials, obstacles, and environmental details.
- Added camera collision avoidance to prevent cameras from moving outside enclosed arenas.

### Character and Vehicle Customization

- Implemented customizable vehicle colors.
- Implemented customizable driver colors.
- Added 100 selectable hats.
- Developed a custom face drawing system.
- Added customizable player display names.
- Implemented persistent local customization profiles.
- Added an interactive garage showcase.
- Synchronized cosmetic selections and custom face textures across multiplayer clients.

### User Interface

- Developed a complete main menu.
- Added character and vehicle customization menus.
- Implemented match creation and joining interfaces.
- Added arena selection with map previews.
- Developed a persistent multiplayer lobby interface.
- Implemented a gameplay scoreboard and personal lives indicator.
- Added countdowns, knockout notifications, and match announcements.
- Implemented an in-game pause menu and audio settings.
- Added match results, victory, defeat, and rematch interfaces.

### Audio and Visual Effects

- Implemented dynamic vehicle motor sounds.
- Added collision, knockout, and respawn sound effects.
- Implemented arena-specific music and environmental ambience.
- Added independent music and ambience volume controls for each arena.
- Integrated persistent Master, Music, and SFX volume settings.
- Added collision sparks and heavy impact effects.
- Implemented knockout shockwaves and respawn effects.
- Added visible spawn protection shields.
- Implemented subtle camera shake during significant collisions.

## 4. Gameplay Demonstration

### Official Gameplay Trailer

The official BumperBattle trailer showcases the completed v1.0.0 academic version.

[![BumperBattle Official Gameplay Trailer](https://img.youtube.com/vi/zqodTIx8gYI/maxresdefault.jpg)](https://youtu.be/zqodTIx8gYI)

**[Watch BumperBattle Official Gameplay Trailer on YouTube](https://youtu.be/zqodTIx8gYI)**

The trailer demonstrates character customization, all three playable arenas, online multiplayer, physics-based collisions, ragdoll knockouts, respawning, and match results.

### Original Development Prototype

**[Watch BumperBattle's Original Gameplay Demo on YouTube](https://youtu.be/VL59uRqP9E0?is=24jUCD3cV8D17Tny)**

The original gameplay demonstration is retained as a development milestone. It shows the early vehicle physics, ragdoll mechanics, and multiplayer prototype before the additional gameplay systems and environments were completed.

## 5. Game Modes

### Last Driver Standing

Players begin with a configurable number of lives and attempt to eliminate opponents by knocking their drivers out of their bumper cars.

Players lose a life when knocked out and respawn if they have lives remaining. Temporary spawn protection allows returning players to safely re-enter combat.

The last surviving player wins.

### Knockout Rush

Players compete in a timed match to earn the highest number of knockouts.

Players continue respawning throughout the match, allowing for continuous combat and aggressive gameplay.

The player with the highest knockout count at the end of the match wins.

### Configurable Match Settings

| Setting | Available Configuration |
|---|---|
| Player Count | 2–8 players |
| Game Mode | Last Driver Standing or Knockout Rush |
| Arena | Impact Lab, The Backrooms, or The Grid |
| Last Driver Standing Lives | Configurable |
| Knockout Rush Duration | Configurable |
| Respawn Delay | Configurable |
| Spawn Protection | Configurable |
| Overtime | Enabled or Disabled |
| Double Knockouts | Enabled or Disabled |

All match settings are controlled by the host through the match creation interface.

Hosts can modify match settings and select different arenas after returning to the multiplayer lobby without requiring players to reconnect.

## 6. Playable Arenas

### Impact Lab

**Built for Impact**

Impact Lab is an industrial collision testing facility featuring steel walls, observation windows, hazard markings, overhead lighting, and neon accents.

The open arena layout encourages direct combat, high-speed collisions, and unrestricted vehicle movement.

- Industrial environment
- Open combat layout
- Observation windows and sector markings
- Arcade-style electronic soundtrack
- Industrial machinery ambience

### The Backrooms

**Nowhere to Hide**

The Backrooms is a liminal environment featuring yellow wallpaper, carpeted floors, fluorescent ceiling lights, interior walls, and asymmetrical corridors.

The arena encourages tactical movement, ambushes, and unpredictable encounters around corners.

- Asymmetrical obstacle layout
- Interior corridors and restricted sightlines
- Fluorescent lighting
- Yellow wallpaper and carpet textures
- Unsettling environmental ambience
- No background music

### The Grid

**Collision Redefined**

The Grid is a futuristic digital arena inspired by neon science-fiction environments.

Reflective flooring, cyan and orange lighting, illuminated columns, and symmetrical obstacles create a visually distinct combat environment.

- Reflective black flooring
- Neon cyan and orange barriers
- Symmetrical physical obstacles
- Illuminated floor grid
- Cinematic electronic soundtrack
- Digital environmental ambience

## 7. Technical Implementation

### Vehicle Physics

Vehicle movement is implemented using Unity rigidbody physics and custom C# vehicle controllers.

The driving system handles acceleration, braking, reversing, steering, and vehicle stability while maintaining an arcade-style driving experience.

### Collision Detection

The knockout system evaluates multiple collision characteristics rather than treating every vehicle contact as a successful knockout.

Collision speed, impact impulse, and impact direction are evaluated to distinguish powerful collisions from minor contact and glancing impacts.

Qualifying collisions trigger driver ejection and knockout scoring.

### Ragdoll Physics

Crash-test dummy drivers use rigidbodies and physics joints to create articulated characters.

Drivers are attached to their vehicles through seat and steering-wheel connections during normal gameplay.

When a knockout occurs, these connections are released and physical forces produce directional ejection and ragdoll movement.

This allows knockout animations to respond dynamically to collisions rather than relying entirely on predetermined animation sequences.

### Multiplayer Architecture

BumperBattle uses a host-client multiplayer architecture built with Unity Netcode for GameObjects, Unity Transport, and Unity Relay.

The host maintains authority over important gameplay decisions, including collision outcomes, scoring, spawning, and match progression.

Unity Relay allows players on different networks to connect using join codes without requiring dedicated server hardware or manual port forwarding.

### Dynamic Spawning

Spawn positions are evaluated using multiple safety checks.

These include:

- Playable arena boundaries
- Ground detection
- Obstacle clearance
- Separation from other players
- Nearby vehicle movement
- Predictive spawn safety calculations

Temporary spawn protection further reduces the likelihood of immediate knockouts after respawning.

### Customization Synchronization

Player customization is stored locally and synchronized across connected multiplayer clients.

Vehicle colors, driver colors, hats, and display names are shared through the multiplayer networking system.

Custom face drawings are transferred as image data using chunked network messages and validation.

### Camera System

Cinemachine provides independent third-person cameras for each player.

Camera collision avoidance prevents the camera from moving through arena walls and obstacles.

Subtle rotational camera feedback is applied during significant collisions without changing the underlying vehicle physics.

### Automated Development Tools

Custom Unity Editor tools were developed to simplify arena construction and gameplay asset configuration.

These tools include:

- Impact Lab arena builder
- Backrooms arena builder
- The Grid arena builder
- Automated gameplay audio configuration
- Automated visual effects configuration

The arena builders support adjustable dimensions and automated environmental construction, reducing repetitive manual work.

Centralized audio and visual effects catalogs allow gameplay presentation settings to be adjusted without repeatedly modifying gameplay scripts.

## 8. Development Tools and Technologies

| Tool | Purpose |
|---|---|
| Unity 6 | Game development engine |
| C# | Gameplay and networking programming |
| Universal Render Pipeline | Materials, lighting, and rendering |
| Unity Rigidbody Physics | Vehicle movement and physical collisions |
| Configurable Joints | Driver attachments and ragdoll physics |
| Netcode for GameObjects | Multiplayer object synchronization |
| Unity Transport | Network communication |
| Unity Relay | Online connections and join codes |
| Unity Authentication | Player authentication |
| Cinemachine | Player-following cameras and collision avoidance |
| TextMesh Pro | Interface and environmental typography |
| Unity Particle System | Gameplay visual effects |
| Unity Audio Mixer | Music and sound effect volume management |
| Unity Profiler | Performance assessment |
| Unity Recorder | Cinematic gameplay recording |
| Git and GitHub | Version control and project management |

## 9. Development and Testing

BumperBattle was developed incrementally, with individual gameplay systems implemented and tested before being integrated into the complete game.

Development progressed through vehicle physics, ragdoll behavior, multiplayer networking, dynamic spawning, match management, customization, interface development, arena construction, audio, visual effects, and standalone release preparation.

### Testing and Verification

- Vehicle handling and stability testing
- Collision detection and knockout testing
- Ragdoll ejection and respawn testing
- Dynamic spawn safety testing
- Host and client synchronization testing
- Player customization persistence testing
- Custom face synchronization testing
- Cross-arena gameplay regression testing
- Match scoring and victory condition testing
- Persistent lobby and rematch testing
- Gameplay audio and visual effects testing
- Performance profiling
- Standalone Windows build testing
- External online multiplayer testing

### External Multiplayer Testing

The standalone Windows build was successfully tested with three simultaneous players.

External testing identified a remote player display name synchronization issue. This was corrected in version 0.9.1 by improving reliable player identity synchronization between clients and the host.

Additional collision testing confirmed consistent knockout behavior across multiple host and client collision scenarios.

The game supports eight-player lobbies, although full eight-player external stress testing remains a future development objective.

## 10. Known Limitations

- Full eight-player external stress testing has not yet been completed.
- Online multiplayer requires an active internet connection.
- The host must remain connected for the multiplayer session to continue.
- Public matchmaking is not currently implemented.
- Steam integration is not included in the academic version.
- Advanced player name moderation is not currently implemented.
- An intermittent Unity Netcode shutdown exception was observed during Editor testing.

These limitations are documented for future development and do not prevent normal gameplay within the tested multiplayer configurations.

## 11. Version History

| Version | Development Milestone |
|---|---|
| Development Prototype | Initial vehicle physics, ragdolls, and multiplayer systems |
| v0.9.0 | First standalone Windows release candidate |
| v0.9.1 | Remote player identity synchronization correction |
| v1.0.0 | Completed academic version |

### Academic Version Preservation

The completed academic version is preserved through the following GitHub branch and version tag:

- **Branch:** `academic-release`
- **Tag:** `v1.0.0-academic`

This checkpoint preserves the original academic submission and its development history.

Future development will continue separately from the preserved academic version.

## 12. Future Development Goals

The academic development objectives have been completed. Future development will focus on expanding BumperBattle into a more widely distributable independent multiplayer game.

Potential future development goals include:

- Complete full eight-player multiplayer stress testing.
- Implement Steamworks integration.
- Add automatic Steam username detection.
- Implement advanced player name moderation.
- Develop public matchmaking and lobby discovery.
- Develop additional arenas with unique layouts and mechanics.
- Introduce additional competitive game modes.
- Expand vehicle and character customization options.
- Improve accessibility and graphics configuration options.
- Continue multiplayer performance testing and optimization.
- Prepare the game for commercial distribution through Steam.

These features are outside the scope of the completed academic version.

## 13. Distribution and Availability

BumperBattle is not currently available for general public distribution.

The v1.0.0 academic version was created for educational purposes, development testing, and project presentation.

This GitHub repository serves as a record of the project's development, technical implementation, version history, and academic milestones.

Future public distribution is planned through Steam. Additional information regarding availability, pricing, and release dates will be announced as development progresses.

## 14. Asset Credits

BumperBattle combines original gameplay programming, custom-built environments, and third-party game assets.

### Music and Environmental Audio

- **Punch Your Way Through:** Impact Lab soundtrack.
- **Atmospheric Descent by TomMusic:** The Grid soundtrack, from the Fluorescent Horizons music pack.
- Original procedurally synthesized environmental ambience for all three arenas.

### Sound Effects

- Kenney Impact Sounds
- Kenney Interface Sounds
- Kenney Sci-Fi Sounds
- Kenney Digital Audio
- Cozy Vehicles & Garage SFX
- Vehicles & Machines Free 40

### Visual Effects

- Gabriel Aguiar Productions - Free Quick Effects Vol. 1
- Scene Teleportation Kit

Additional third-party models, cosmetic assets, fonts, and materials are subject to their respective asset licenses.

Third-party assets remain the property of their respective creators. Their inclusion in BumperBattle does not grant independent redistribution rights.

## 15. Current Project Status

**BumperBattle v1.0.0 - Academic Release Complete**

The academic version of BumperBattle is a functional standalone online multiplayer game featuring:

- 2–8 player multiplayer support
- Three unique playable arenas
- Two competitive game modes
- Physics-based vehicle combat
- Ragdoll driver knockouts
- Dynamic respawning
- Persistent multiplayer lobbies
- Configurable match rules
- Customizable vehicles and drivers
- 100 selectable hats
- Custom face drawing
- Gameplay audio and visual effects
- Complete menus and gameplay interfaces

The project has undergone extensive gameplay regression testing and successful three-player external multiplayer testing.

The completed academic version is preserved on GitHub, while future development will focus on expanding the game and preparing it for potential commercial distribution through Steam.

---

**BUMPERBATTLE**

**BUILT TO COLLIDE**

**Developed by Xavier Garcia**  
*3D Game Development Project - 2026*
