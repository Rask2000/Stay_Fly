# Stay_Fly
## Overview

The idea is being a fly stuck inside a home, the goal is for the player to figure out that they need to escape and get outside. In a more finished version music would evolve more and there would be ambient pieces with meditative guiding voices that give metaphorical hints.  
An NPC walks around the house and goes about their day while opening and closing windows leaving the chance to get out for a window of time.

Main parts of the game:  
player \- a fly controlled by wasd for directions while space is the button to fly.

camera \- attached to the player moving with it, heavily distorted for fly view and feeling more extreme even when little.

NPC \- The NPC walks about randomly, takes breaks and opens a window, goes somewhere and then back to close it.

windows \- this is the possibility of escape. windows can allow you to escape and complete the game.

lamps \- artificial lights affect insects, it disrupts them and they get trapped by it. fly too close to a lamp and you get pulled into the trap.

## Running it (at own risk: can result chronic hand to face rubbing)

Have Unity installed.  
download or clone the project.

## Parts

scripts:  
[CameraExposure.cs](http://CameraExposure.cs): makes the exposure of light for the camera go up when you get close to a lamp. Using the post processing “volume” component. it does this to the lamps that have the [LampAttractor.cs](http://LampAttractor.cs) script.

[FlyMovement.cs](http://FlyMovement.cs):  first try of the movement, ended up doing [Movement.cs](http://Movement.cs) instead.

[Movement.cs](http://Movement.cs): for the control and movement of the fly character. It uses wasd, forward, left, back and right and space for flying up, while letting go of the space bar will result in gravity taking over. 

[FlyTilt.cs](http://FlyTilt.cs): This script makes the fly and camera tilt when turning.  
This one caused some trouble, and the only way I figured to fix it was to make multiple child elements for the fly, the rotation and movement, to avoid them all interfering, as the rotation and movement at the same time made it all flip and not turn back to rest position. 

[LampAttractor.cs](http://LampAttractor.cs): flies are attracted to lights, so is this one. if you get too close to a lamp you get pulled in slowly and magnetically.

[NPCBehvaiour.cs](http://NPCBehvaiour.cs): controls the behaviour of the NPC, this is how the NPC is told to go to random points and wait around, open a window, do something and close the window.

[OpenCloseWindow.cs](http://OpenCloseWindow.cs): This goes on the windows that should be possible to open and close. it opens them by a selected amount.

[WindowManager.cs](http://WindowManager.cs): Keeps track of the windows. is being used to make sure that only one window can be open at a time.

[WingFlap.cs](http://WingFlap.cs): a temporary solution to have the wings move without having good assets. I had a fly with wings all as one solid, and then wings as well. I placed the wings on the fly and this script makes them wiggle when flying.

Assets:  
fly from Meshy.  
NPC from Mixamo.  
home \- Unity pack.  
theme music \- made it from scratch. Sampled and manipulated (heavily processed sound design approach) bunch of fly sounds.

| Task | Time it Took (in hours) |
| :---- | :---- |
| Setup \- unity \+ github | 0.5 |
| Conceptualization of game idea | 0.5 |
| Searching for 3D models \- fly, house and NPC | 1 |
| Making camera movement controls and initial testing | 1 |
| Player movement the tilt and flying | 1.5 |
| Combining player movement with camera orientation \- having the movement work and fly \+ camera tilt without making separate parts bug   | 1 |
| npc movement \+ navigation | 2 |
| window opening and closing (stuggling with the assets and the npc not getting to it) | 1.5 |
| Making theme music from scratch using fly sounds \+ mix/mastering | 2 |
| Collisions and bugfixing, some elements seems to be unity bugs of ending up inside a collider | 1 |
| Playtesting and bugfixing | 1 |
| Code documentation (did not add the comments during the making of the project, so i revisit the scripts long after to read and write) | 2 |
| Making readme | 0.5 |
| **All** | **15,5** |

