# GameHub3D Setup Guide

## Prerequisites

- Unity 2022 LTS or higher
- Visual Studio Code or Visual Studio
- Git
- Node.js 16+ (for backend development)
- MongoDB (local or Atlas)

## Project Setup

### 1. Clone Repository

```bash
git clone https://github.com/yasseinmahamed901-alt/GameHub3D.git
cd GameHub3D
```

### 2. Unity Setup

1. Open Unity Hub
2. Click "Open Project"
3. Select the GameHub3D folder
4. Wait for project import

### 3. Install Required Packages

- Unity Netcode for GameObjects
- TextMesh Pro
- Input System
- UI Toolkit

### 4. Project Structure Creation

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs
│   │   ├── SceneManager.cs
│   │   └── EventManager.cs
│   ├── Players/
│   │   ├── PlayerController.cs
│   │   ├── PlayerMovement.cs
│   │   └── PlayerInput.cs
│   ├── Avatar/
│   │   ├── AvatarManager.cs
│   │   ├── AvatarCustomizer.cs
│   │   └── AvatarAnimator.cs
│   ├── UI/
│   │   ├── MainMenuUI.cs
│   │   ├── AvatarUI.cs
│   │   └── HUDManager.cs
│   └── Networking/
│       ├── NetworkManager.cs
│       └── PlayerNetworkBehaviour.cs
├── Prefabs/
│   ├── Player/
│   └── UI/
├── Scenes/
│   ├── MainMenu.unity
│   ├── GameHub.unity
│   └── Game.unity
└── Resources/
    ├── Audio/
    ├── Images/
    └── Fonts/
```

## Folder Structure Creation

1. In Unity, create these folders in Assets:
   - Scripts/Core
   - Scripts/Players
   - Scripts/Avatar
   - Scripts/UI
   - Scripts/Networking
   - Scripts/Database
   - Prefabs
   - Scenes
   - Resources/Audio
   - Resources/Images
   - Resources/Fonts

## Next Steps

See PHASE1.md for Phase 1 development details.
