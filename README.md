# Project Casa

**An early-stage 3D game prototype in Unity 6, set in a Casablanca-inspired open world.**

![Unity](https://img.shields.io/badge/Unity_6-URP-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)

> Personal project, in early development. The core character controller works, and the structure for missions, NPCs, vehicles and inventory is in place.

---

## Implemented

- **Third-person player controller** built on `CharacterController`: walk and run speeds, jumping, gravity, ground checks, smoothed movement and an input deadzone
- **Mouse-look camera** with clamped pitch and a locked cursor
- **Universal Render Pipeline** with separate PC and mobile renderer profiles
- Unity's new **Input System** action map

## Planned

Missions · NPCs · vehicles · inventory · UI. Each one already has a folder in `Assets/Scripts/`.

## Getting started

1. Install **Unity 6** (`6000.5.1f1` or a compatible version) through Unity Hub.
2. Clone the repository and open the folder as a project in Unity Hub.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

```bash
git clone https://github.com/iBlackFoxprod/ProjectCasa.git
```

## Project structure

```text
Assets/
  Scripts/
    Player/      # PlayerController, CameraController
    Missions/  NPC/  Vehicles/  Inventory/  UI/  Managers/  Utilities/
  Scenes/        # SampleScene
  Settings/      # URP assets (PC and mobile)
  Models/  Materials/  Prefabs/  Audio/  Animations/
```

## Author

**Ali Bouzid**, Software Engineer · [LinkedIn](https://www.linkedin.com/in/alibouzid/) · [Portfolio](https://alibouzid.is-a.dev)
