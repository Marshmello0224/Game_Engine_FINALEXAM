# Game_Engine_FINALEXAM

Scene Setup
- Scene is meant to be a low level recreation with mostly primitives to convey the original idea. Uses modern controls and code to give it a modern and fresh feel. Kept the same sort of colours because in a simple setting I find them to be quite effective. Final build has small issues, enemy will sometimes break and run into the wall forever, and I couldn't find a fix

Singleton and factory
- The singleton is inside the player controller/movement script and makes sure that only one instance is available. It makes sure that the player is never duplicated somehow and only exists once per game state.
- A wave generator exists that was going to be my simple factory design, but I didn't utilize my time super effectively so I didn't have time to properly implement

Observer and State
- The Enemy has two waypoints that it may travel between, to add some more variety to this modern imagining of Space Invaders. In the script, it sees can detect waypoints and travel between them as a path. Then in Unity, I made two empty game objects that I added to the Waypoint list.
- The State function is in the enemy so that it can target the player. It detects the players position if the player enters it's sight range, which is customizable. If the player is not within it's sight range, it patrols between it's waypoints

Dirty Flag and Object Pooling
- Object pooling "exists" within the enemy script, but it isn't really used fully. It basically detects whether or not 

Plugin/DLL
- used https://assetstore.unity.com/packages/tools/gui/runtime-inspector-hierarchy-111349 as my plugin. It's a runtime hierarchy inspector. Nothing crazy but I figured it'd help with development

Enemy Script is modified from GED course project.

Wave generator is modified from my background generator script from the GED course project.

Player Movement script is reused from a player controller script from an in-class activity I made. Should be GameEngineActivity-2 I believe.

For the bullet and player shoot scripts, I used the two scripts from https://discussions.unity.com/t/unity-2d-shooting-870937/870937 with minor modifications to fit my game. Namely changing depreciated elements and changing which axis the bullet travels.
