# Berry Run

A 3D endless runner made in Unity with C#. The player runs forward automatically, moves left and right, and jumps to avoid rocks, trees, and crates while collecting berries.

**[Watch the gameplay demo on YouTube](https://youtu.be/n-5Q3FkvL98)**

## Features

- Automatic running with free side-to-side movement and jumping
- Map sections that are added ahead of the player as they run
- Obstacles, collision detection, and a death animation
- Berry collection with an on-screen counter
- Third-person camera that follows the player
- Main menu and How to Play screens
- Sound effects and background music

## Controls

| Action | Key |
|---|---|
| Move left | A or Left Arrow |
| Move right | D or Right Arrow |
| Jump | Spacebar |

## How It Works

All scripts are in `Assets/Scripts`.

| Script | What it does |
|---|---|
| `PlayerMovement.cs` | Runs the player forward and handles side movement, jumping, and animations |
| `SegmentGenerator.cs` | Picks a random map section every 3 seconds and places it ahead of the player |
| `CollisionDetect.cs` | Stops the player on a hit, plays the death animation, and returns to the menu |
| `CollectCoin.cs` | Collects a berry, plays a sound, and adds to the count |
| `CollectableRotate.cs` | Spins the berries |
| `MasterInfo.cs` | Keeps the berry count and shows it on screen |
| `MainMenu.cs`, `BackToMainMeny.cs` | Menu buttons and scene changes |

## Playtesting

A playtest showed that the death animation did not work correctly and that the jump was too low to clear some obstacles. I fixed the animation and raised the jump height.

The design document and postmortem are in `Postmortem&DesignDoc.docx`.

## Opening the Project

1. Clone this repository.
2. Open it in Unity Hub with Unity 6.3 (6000.3.25f1).
3. Open `Assets/Scenes/MainMenu.unity`.

Third-party models, character files, and audio are not included, because their licenses do not allow sharing the raw files. The scenes will show missing assets until these are added back. The demo video shows the complete game.

## Asset Credits

- **Environment:** LowPoly Environment Pack
- **Character and character animations:** Mixamo
- **Crate model:** Max Damage (https://maximumdamage.itch.io)
- **Music:** Vibes of Freedom

## Future Improvements

- Reuse map sections instead of creating new ones
- Increase the running speed over time
- Add a pause menu, high scores, and character customization

## About

Created by Athena Salman as a course project for CIS 487 at the University of Michigan–Dearborn.
