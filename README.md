# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
After creating the terrain, I tested the game but the deer is not moving. I found it's a collider problem, so I set the player character 0.5 units above the ground.

### Milestone 2
I playtested the game for several times and noticed that the camera shakes violently from side to side under certain conditions. I paused the test, but the camera continues to shake without any player input. I suppose it is a problem related to rigidbody settings. Thus, I modified Player.Awake() to lock the physical rotation of the character, so that it only rotates based on mouse input.

## Playtesting Reports
### Milestone 1
#### Report 1
Basic mechanics of this game works good. The level seems polished and goal is clear. However, I noticed that the player character moves quite slow, and I suspect this is a Update() problem, or they used some time related codes in an unusual manner.

#### Report 2
Their game is well-polished, despite that some large items could bounce into the air, but I suppose that is a hard-to-fix collider problem directly related to Unity's collider mechanics. Also, I noticed that the katamari keeps growing even if an item bounced out after been captured.

### Milestone 2
#### Report 1
Player movement is a bit glitchy. And the level is short but challenging. I tried many times to get on the left platform from here but I can't. The game objective is very clear though. I also like the checklist you did. The cat often get stuck while moving. It could stuck while moving horizontally or when it bounce a wall. I suppose it is a collider problem.

#### Report 2
The game added the scoreboard feature as required, but they haven't fix the movement problem I mentioned last time. Beside that, the new features added are promising.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)