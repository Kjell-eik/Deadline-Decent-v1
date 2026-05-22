# Deadline Descent Implementation Notes

This Unity project is a polished vertical slice for the CSE360 Production GDD. It keeps the original gameplay scope small: clear connected student-life rooms, survive with 3 health, and reach the final exit.

## Scenes

- `Assets/DeadlineDescent/Scenes/MainMenu.unity`: title screen, goal, controls, Start, and Exit.
- `Assets/DeadlineDescent/Scenes/GameScene.unity`: the playable game with Room 1 - Cafeteria, Room 2 - Lecture Hall, and Room 3 - Student Apartment.

Both scenes are included in Build Settings. The menu loads `GameScene`, and restart reloads `GameScene`.

## Game Flow

1. Start from the main menu.
2. Enter the cafeteria.
3. Move, dodge, and shoot professor enemies.
4. When all enemies in the room are defeated, the door turns green and unlocks.
5. After clearing the cafeteria, choose the lecture hall door or the study room door.
6. Cleared rooms unlock their return doors, so the player can move back through completed rooms.
7. Clear the lecture hall and enter the final green exit to win.
8. If health reaches 0, the game over panel appears.

## Controls

- Move: WASD or arrow keys
- Shoot: Spacebar or left mouse button
- Restart after win or game over: R or the Restart button
- Return to menu: Menu button on the end-state panel

## Main Scripts

- `GameManager`: game state, health, room entry, win, game over, restart, and menu return.
- `PlayerController`: top-down movement, facing direction, bounds, and damage flash.
- `PlayerShooting`: player projectile firing.
- `Projectile`: projectile movement, lifetime, and enemy damage.
- `EnemyController`: readable professor chase behavior, contact damage, hit flash, and defeat.
- `RoomManager`: enemy tracking, room clear state, door unlocking, and room-clear feedback.
- `DoorController`: locked/unlocked visuals, locked-door feedback, room transition, and final exit.
- `UIManager`: HUD health, objective text, feedback banner, game over panel, and win panel.
- `AudioManager`: event sound effects and quiet background loop.
- `CameraController`: follows the player and clamps to the active room.
- `SimplePixelBobAnimator`: tiny idle/walk or floating motion for readable pixel characters.
- `DirectionalSpriteAnimator`: selects simple directional idle/walk Animator states from character movement.

## Feedback And UI

- Health is always visible during gameplay as text plus three pixel heart icons.
- Objective text states the current room goal.
- A short feedback banner confirms room entry, locked doors, room clear, and door unlocks.
- Player damage and enemy hits use visual flash feedback.
- Player and professor visuals use simple directional sprite-swap clips on the `PixelVisual` child, plus a small bob animation on that same child transform.
- Directional walk/idle clips use readable pixel timing around 5 FPS.
- Locked doors are red; unlocked doors are green and pulse when opened.
- End panels clearly explain win/game over and restart.

## Room Structure And Colliders

- Each room uses a tiled floor sprite, a continuous wall border, and a small number of cover props.
- `Wall_North`, `Wall_South`, `Wall_West`, `Wall_East`, and the four corner wall pieces in each room have solid `BoxCollider2D` components.
- Cafeteria tables, lecture desks, and study room cover props are intentional cover props with solid `BoxCollider2D` components.
- Projectiles are trigger colliders, but they destroy themselves when touching a non-trigger wall or cover prop.
- Doors use trigger `BoxCollider2D` components so the player can interact with them after the room is cleared.

## Audio

All current audio is self-made placeholder audio generated inside the project:

- Shooting sound
- Enemy hit sound
- Enemy defeated sound
- Player damage sound
- Door unlock sound
- Win sound
- Game over sound
- Quiet background loop

## How To Test In Unity

1. Open the project folder in Unity 6000.4.7f1.
2. Open `Assets/DeadlineDescent/Scenes/MainMenu.unity`.
3. Press Play.
4. Click Start or press Space/Enter.
5. Confirm movement, shooting, enemy damage, health loss, door unlocks, room transition, win, game over, and restart.
6. Confirm the Console has no compile errors or missing references.

## Build Test

Use File > Build Profiles to build a Windows executable, or run:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.4.7f1\Editor\Unity.exe" -projectPath "C:\Users\stefa\Documents\Deadline Decent" -quit -batchmode -nographics -buildWindows64Player "C:\Users\stefa\Documents\Deadline Decent\Build_Windows\DeadlineDescent.exe"
```

After the build finishes, launch `Build_Windows/DeadlineDescent.exe` and test the same flow outside the editor.

## Exporting

Unity package:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.4.7f1\Editor\Unity.exe" -projectPath "C:\Users\stefa\Documents\Deadline Decent" -quit -batchmode -nographics -executeMethod DeadlineDescent.EditorTools.DeadlineDescentProjectGenerator.ExportFinalPackage
```

Project zip:

```powershell
Compress-Archive -Path Assets,Packages,ProjectSettings,.gitignore,.gitattributes -DestinationPath Exports\DeadlineDescent_FinalProject.zip -Force
```

## Known Limitations

- Art and audio are polished placeholders, not final production assets.
- Enemy behavior is intentionally simple chase movement for readability and assignment stability.
- Room tables/desks are solid cover, with low obstacle density so simple chase enemies can still reach the player.
- Enemy projectiles, upgrades, procedural generation, inventory, and boss systems are intentionally out of scope.
- The build is designed for Windows PC.

## Asset Credits

All sprites, documentation figures, and sound effects are self-made placeholders generated inside this project for CSE360 coursework. No external asset license is required for the current content.
