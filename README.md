# GDIM 31 Final: 2D
## Week 9 game plan
[Final 2D group drawing](https://docs.google.com/drawings/d/1F6_DxtWxbQhEElNhlVHD6RkCS0l7VbaWNj3TLVMmbno/edit)

Midnight Pantry is a timed platformer. Move with A/D or the arrow keys, jump with W or Up, and kick with Space. Kick the cheese, donut and buger to check both pictures off the list before time runs out.

The Player checks its ground contacts before jumping. Its kick reaches in the direction the cat is facing. A Kickable item receives an impulse and reports its first kick to GameController. HUD matches the item against the rows in its checklist and marks the matching icon.

## Week 10 game plan
<img width="2087" height="1280" alt="989f4dc84d953ae295e4500778c01cff" src="https://github.com/user-attachments/assets/aad68d62-414d-4ef4-a8d4-f5da941a9fe0" />
I added an ItemRarity enum and assigned the burger to Common, the donut to Uncommon, and the cheese to Rare. I tested all three and confirmed that kicking each item increased only its matching counter.
I moved the rarity counters to the top-left corner of the HUD, gave each one a different color, and added a dark blue background. I also widened the Uncommon text box so its count would stay on the same line.
I created an ExplosionVFX prefab with a one-shot animation, a sound effect, and a TimedDestroy script to clean it up after playback. My next step is to connect it to item collisions so it plays when a kicked item hits the ground.

## Devlogs
### Milestone 1
During playtesting, I noticed that kicked items could fly out of the room. I first suspected the kick impulse was too strong, so I changed the values in script from (7, 5) to (4, 3). Th items fly a shorter distance, but the player could still walk off the edge. I realized that reducing the impulse only changed how far the item flew, didn't create a boundary fot the level. I added two narrow BoxCollider2D components to the midnight Pantry object, one at each side of the room, and left Is Trigger unchecked so they would act as solid barriers. In Player.cs(), the game finds a nearby item with TryGetComponent<Kickable>() and calls Kickable.Kick(), that methos applies the impulse with Rigidbody2D.AddForce(force, ForceMode2D.Impulse). The side colliders now stop both the player and kicked items from leaving the scene.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
The main mechanic was easy to understand, but I ran into a couple of issues that made it harder to reach the items.
Bug: The wine bottle can get stuck in the upper-right corner. It sits on the upper-right platform and is easy to miss with the kick. When the kick does not connect, the bottle can end up wedged in the corner instead of flying away.

#### Report 2
The controls were straightforward, but the small game view and fixed camera made it harder to follow the player and judge the platform layout.
Bugs:
1. The HUD relies mostly on text instead of item icons. This makes the checklist harder to scan quickly; icons would make the items easier to recognize.
2. The play area appears too small. The room and platforms are difficult to see clearly in the game window.
3. The camera does not follow the player. As the player moves and jumps, the camera stays fixed, making it harder to track the character through the level.
4. Platform collision does not work when approached from below. During an upward jump, the player passes through the platforms, so they do not behave reliably as solid platforms.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
