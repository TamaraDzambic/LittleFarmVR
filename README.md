# Little Farm VR

Little Farm VR is a mobile farming simulation game developed in Unity as part of the *Virtual Reality Systems* course at the Faculty of Technical Sciences, University of Novi Sad.

The game allows players to manage a small farm, grow crops, take care of chickens, collect products, and fulfill customer orders.

Little Farm VR supports both Google Cardboard VR and standard mobile gameplay, allowing players to experience the farm with or without a VR headset.

## Gameplay

The main objective is to fulfill customer orders by producing and delivering farm products.

Players can perform various farming activities:

- **Planting:** Select and plant different crops using a seed bag.
- **Watering:** Water planted crops to start their growth.
- **Harvesting:** Collect fully grown crops using a sickle.
- **Feeding chickens:** Feed chickens using corn and wait for egg production.
- **Collecting eggs:** Collect eggs once they are ready.
- **Managing inventory:** Carry collected products with limited inventory capacity.
- **Delivering products:** Deposit harvested crops and eggs at the market.
- **Fulfilling orders:** Complete customer requests by delivering the required products.

The game includes an introductory tutorial that guides players through the basic mechanics before transitioning into free play with randomly generated customer orders.

## Game Modes

Little Farm VR provides two gameplay modes.

### VR Mode

Designed for mobile devices using Google Cardboard.

The player interacts with the environment through head movement and gaze-based controls, without requiring an external controller.

### Phone Mode

A non-VR alternative that allows players to experience the same farming mechanics directly on a mobile phone.

The player uses touchscreen controls for navigation and interaction.

## Locomotion

The game implements several movement mechanisms to provide different ways of navigating the virtual environment.

### Look-to-Walk

A continuous locomotion mechanism that allows players to move by tilting their head downward.

The movement direction depends on the player's viewing orientation.

### On-Rails Movement

A guided locomotion mechanism used during the introductory tutorial.

The player follows a predefined path while learning about the farm and its mechanics.

## VR Comfort

Several features have been implemented to improve comfort during virtual reality gameplay and reduce the risk of motion sickness.

- **Dynamic vignette:** Reduces peripheral vision during continuous movement.
- **Smooth acceleration and deceleration:** Prevents sudden changes in movement speed.
- **Controlled movement speed:** Limits movement speed to provide a more comfortable experience.


These mechanisms help reduce visual discomfort caused by movement in virtual reality.

## Interaction System

VR interactions are primarily based on gaze direction and dwell time.

Players select interactive elements by looking at them and activate certain actions by maintaining their gaze for a specified duration.

Visual progress indicators provide feedback during gaze-based interactions.

The game also supports automatic proximity-based interactions for farming tools and other interactive objects.

## User Interface

The game includes:

- Main menu with VR and Phone mode selection.
- Introductory tutorial with instructions.
- Inventory and tool indicators.
- Crop growth and chicken status indicators.
- Customer order display and progress tracking.
- Pause menu with options to resume and restart.
- VR view recentering.

The VR interface is adapted to stereoscopic rendering and gaze-based interaction.

## Audio

Little Farm VR includes an audio system that provides feedback for gameplay actions and contributes to the farm atmosphere.

Audio features include:

- Background music.
- Farm ambience.
- Spatial chicken sounds.
- UI selection and activation sounds.
- New order and order completion notifications.
- Tool pickup and drop sounds.
- Planting, watering, and harvesting sounds.
- Chicken feeding and egg collection sounds.
- Product delivery sounds.

## Technologies

- **Game engine:** Unity 2022.3.15f1
- **Programming language:** C#
- **VR SDK:** Google Cardboard XR Plugin
- **Target platform:** Android
- **Development environment:** Visual Studio 2022
- **Version control:** Git and GitHub

## Getting Started

1. Clone the repository.
2. Open the project using Unity Hub.
3. Select Unity Editor version `2022.3.15f1`.
4. Open the project's main scene.
5. Run the game in the Unity Editor or build it for Android.
6. Select VR or Phone mode from the main menu.

For VR gameplay, a compatible Android device and a Google Cardboard headset are required.

