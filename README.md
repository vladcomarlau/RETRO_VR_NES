# Retro VR NES Emulator

The project is an immersive virtual reality experience that allows users to play classic NES (Nintendo Entertainment System) titles in a simulated 3D space. 

The player is placed in an interactive environment (a retro room with a CRT TV or an arcade room) and has the freedom to physically interact with the virtual equipment.

## Demo video
[![Demo video](https://img.youtube.com/vi/LhAoFMpw-wg/0.jpg)](https://www.youtube.com/watch?v=LhAoFMpw-wg)

## Core Features

- **Game Selection and Running:** Interactive menu for loading NES games. The emulator's video output is mapped in real-time onto the screens of the 3D objects in the Unity scene.
- **VR Locomotion:** Teleportation-based movement system that allows space exploration and optimal positioning of the user.
- **Environment Interaction:** Using VR controllers to physically press the console buttons, the screens' control elements, and the menu interface.

## Technologies Used

- **Hardware:** Meta Quest 2
- **Game Engine:** [Unity](https://unity.com/)
- **VR Framework:** Meta XR Core / OpenXR
- **Emulation System:** [UNES](https://github.com/ls9512/UNES) (Unity NES Emulator)

## Team
- RUCSĂNDOIU Andrei
- COMÂRLĂU Vlad-Constantin

## Setup and Running
> [!WARNING]
> Task specific files are in /Assets/Project/

1. **Requirements:**
   * Unity Hub with a compatible Unity version (LTS recommended).
   * *Android Build Support* module and *Meta XR SDK* installed.
   * Meta Quest 2 headset configured in *Developer* mode.

2. **Installation:**
   ```bash
   git clone https://github.com/vladcomarlau/RETRO_VR_NES
   ```

3. **Running:**
   * Open the project in Unity.
   * Ensure the Meta XR Core SDK and UNES packages are imported correctly.
   * Connect the Meta Quest 2 headset and compile the application using *Build and Run*.
   * If device is still unauthorized
     /Users/user/Library/Android/sdk/platform-tools/adb devices
  
     Reset RSA for adb:
     ```bash
     /Users/user/Library/Android/sdk/platform-tools/adb kill-server
     rm -f ~/.android/adbkey ~/.android/adbkey.pub
     /Users/user/Library/Android/sdk/platform-tools/adb start-server
     ```
     Install the apk on the Quest:
     ```bash
     /Users/user/Library/Android/sdk/platform-tools/adb install -r 1.apk
     ```

## License

The project uses [UNES](https://github.com/ls9512/UNES) for emulation.
