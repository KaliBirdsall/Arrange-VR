# Arrange

A reflective VR still life for Meta Quest, built in Unity. Visitors pick up floating flowers and place them in a vase. Each flower adds its own sound to a layered soundscape, and once the arrangement is complete, the scene fades into a second room.

[Case study](https://www.kalibirdsall.com/arrange)

![Arrange screenshot](bloomingFlowers.jpg)

## How it's built

- **Unity** with the **XR Interaction Toolkit**, for Meta Quest
- **C#** scripts for the core interactions
- Built as a solo project: I designed the experience and interactions, then used Claude Code to write and debug the C#, and refined it through user testing.

## Scripts

| Script | What it does |
| --- | --- |
| `ArrangementZone.cs` | The vase. When a flower is placed inside, it plays the flower's sound, triggers its animation and particles, and stops it floating. Caps the soundscape at 6 flowers by fading out the oldest sound. Removing a flower reverses everything. |
| `FloatHover.cs` | Makes each flower gently bob in the air until it's grabbed or placed in the vase. Listens for grab and release events from the XR Interaction Toolkit. |
| `RoomTransition.cs` | Counts the flowers in the vase. Once 6 are placed, it waits, fades to black, stops all sound, moves the player to the second room and fades back in. Cancels if a flower is removed first. |

## User testing

In the first test, a tester thought the flower sounds were a background soundtrack rather than something he was creating. I added a visual response when each flower is placed in the vase to make that cause and effect visible, and narrowed the trigger zone to just inside the vase.

Designed and built by [Kali Birdsall](https://www.kalibirdsall.com).

