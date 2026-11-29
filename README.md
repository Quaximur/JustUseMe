# JustUseMe

*A Unity 6 project template with scene management, modular bootstrap and reusable game services.*

## 🛠️ Tech Stack

[![Unity](https://img.shields.io/badge/Unity_(6000.3.15f1)-000000?style=plastic&logo=unity&logoColor=white)](https://unity.com)
[![Reflex](https://img.shields.io/badge/Reflex-6E56CF?style=plastic&logo=unity&logoColor=white)](https://github.com/Quaximur/reflex)
[![R3](https://img.shields.io/badge/R3-E91E63?style=plastic&logo=reactivex&logoColor=white)](https://github.com/Cysharp/R3)
[![UniTask](https://img.shields.io/badge/UniTask-512BD4?style=plastic&logo=unity&logoColor=white)](https://github.com/Cysharp/UniTask)
[![DevKit](https://img.shields.io/badge/DevKit-181717?style=plastic&logo=github&logoColor=white)](https://github.com/Quaximur/DevKit)
[![DevKit.UI](https://img.shields.io/badge/DevKit.UI-181717?style=plastic&logo=github&logoColor=white)](https://github.com/Quaximur/DevKit.UI)
[![Addressables](https://img.shields.io/badge/Addressables-999999?style=plastic&logo=unity&logoColor=white)](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
[![Localization](https://img.shields.io/badge/Localization-3178C6?style=plastic&logo=unity&logoColor=white)](https://docs.unity3d.com/Packages/com.unity.localization@latest)
[![Input System](https://img.shields.io/badge/Input_System-EE4C2C?style=plastic&logo=unity&logoColor=white)](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
[![AI Navigation](https://img.shields.io/badge/AI_Navigation-4A90E2?style=plastic&logo=unity&logoColor=white)](https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest)
[![URP](https://img.shields.io/badge/URP-5CC2F1?style=plastic&logo=unity&logoColor=white)](https://unity.com/srp/universal-render-pipeline)
[![NuGetForUnity](https://img.shields.io/badge/NuGetForUnity-004880?style=plastic&logo=nuget&logoColor=white)](https://github.com/GlitchEnzo/NuGetForUnity)

## 🚀 Getting Started

```bash
git clone https://github.com/Quaximur/JustUseMe.git MyGame
cd MyGame
git remote remove origin
```

## 🎮 Features & Implementation

### **Core**
- **Modular Bootstrap**: Application startup built from independent modules. (Take a look at https://github.com/vavilichev/mBuilding)
- **Scene Management**: Structured scene loading and game flow.
- **Game Services**: Settings, audio, localization and other common game systems.

### **Architecture**
- **Dependency Injection**: Reflex-based composition and module registration.
- **Async & Reactive**: UniTask and R3 integrated into the project foundation.
- **UI**: DevKit.UI with Unity UI and UI Toolkit support.

### **Quality of Life**
- Assemblies segregation.
- Common game features implementation.
- Clean reusable code.
- Common helpers and extensions for everyday Unity development.
<img width="417" height="562" alt="project assemblies scheme" src="https://github.com/user-attachments/assets/47d4fa26-82ec-4499-ac94-894bfc7a6a14" />

