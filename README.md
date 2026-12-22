# Berry Run

A 3D endless runner built in Unity with C#. The player runs forward automatically, moves left and right, and jumps to avoid rocks, trees and crates while collecting berries.

[Watch the demo video](https://youtu.be/n-5Q3FkvL98)

## Features

- Automatic running with free side-to-side movement and jumping
- A level generator that keeps adding map sections ahead of the player
- Obstacles, collision detection and a death animation
- Collectible berries with an on-screen counter
- Third-person camera that follows the player
- Main menu, how-to-play screen, music and sound effects

## Controls

| Action | Key |
|---|---|
| Move left | A or Left Arrow |
| Move right | D or Right Arrow |
| Jump | Space |

## Code

The 8 C# scripts are in [Assets/Scripts](Assets/Scripts).

| Script | What it does |
|---|---|
| PlayerMovement.cs | Runs the player forward, handles side movement within limits, and controls the jump |
| SegmentGenerator.cs | Places a randomly chosen map section ahead of the player every 3 seconds |
| CollisionDetect.cs | Ends the run when the player hits an obstacle, plays the death animation, and returns to the menu |
| CollectCoin.cs | Adds to the berry count and plays a sound when a berry is collected |
| MasterInfo.cs | Tracks the berry count and shows it on screen |
| CollectableRotate.cs | Spins the berries |
| MainMenu.cs, BackToMainMeny.cs | Handle menu buttons and scene changes |

## Playtesting

Playtesting showed that the death animation was not working and that the jump was too low to clear some obstacles. Both were fixed in the final version. More detail is in the [postmortem and design document](Postmortem%26DesignDoc.docx).

## Opening the Project

**This repository does not include the third-party art and audio, so the game will not look complete if you open it as is.** To see the finished game, watch the demo video.

1. Open the folder in Unity 6000.3.25f1.
2. Import TextMeshPro Essentials if Unity asks.
3. Add LowPoly Environment Pack from the Unity Asset Store.
4. Open Assets/Scenes/MainMenu.unity.

The character model and animations, crate model, music and sound effects are also left out and would need to be replaced.

## Third-Party Assets

These were used in the game and belong to their creators:

- LowPoly Environment Pack, from the Unity Asset Store
- Crate model by Max Damage (https://maximumdamage.itch.io)
- Character model and animations from Mixamo
- Music (Vibes of Freedom) and sound effects

## Future Improvements

- Increase the running speed over time
- Reuse map sections instead of creating new ones
- Add a pause menu, high scores and character customization

## About

Created by Athena Salman for a game development course (CIS 487) at the University of Michigan–Dearborn.
