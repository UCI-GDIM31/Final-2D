# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. A difficult challenge I find is that my player character keep spin around the world when they move. The solve that I found is to lock the z axis on the rigibody 2d. Another problem that have is to make the character to do the jump animation due it not playing. The key solve is that in the player script inside of update I put in it own area with the condition that it is not grounded so any time on the air would play jump animation.

   When kicking the items I often find that player character got fly over that would lead to the trigger for the require item to not get market. the solve that find is how the rigibody interactive with one another that lead me to confuse with the use of the player and items rigibody that by that lead to the opposite effects so go into the code switch around the means to correct places. The final error was that of the ui of the check list that often lead to not checking the items to not being in the right spot. the solve to this problem is to use a prefab that get connect to the game controller to to put the require item to the ui and put the require item put them into a list that when it is kick.  

### Milestone 2
1. A small problem that I found is that points don't multiple by rarity into thee final point. The solution that found was simple that by in the game controller script in the endgame method with the int equal I put a () for the int variable for uncommon and rare and in that I * 2 or 3. it was a really simple that find in my notes for that class and some YouTube video. Another problem that I find is that of the text for the points that didn't include "common: " and etc. that does explain itself in game play. So the solution that find is that of hud script I make new variables of strings and where the text point update method I put the string + with the point update string.

## Playtesting Reports
### Milestone 1
#### Report 1
1. Nikolai: Player movement is a bit glitchy. And the level is short but challenging. I tired many times to get on the left platform from here but I can't. The game objective is very clear through. I also like the checklist you did. The cat often get stuck while moving. It could stuck while moving horizontally or when it bounce a wall. I suppose it is a collider problem.

#### Report 2
1. Amani: Everything appears to be working fine. The only bug I noticed is that the animations play really fast.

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
