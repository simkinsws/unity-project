# VContainer and Build notes

This sprint marks a change to make DI mandatory and provide one Composition Root.

Important notes:
- I added a minimal VContainer shim in client/Assets/Scripts/Bootstrap/VContainerShim/ that implements a small subset of the VContainer API used by this project.
- This shim is intentionally small and only exists so the Unity project compiles and runs out-of-the-box. It should be replaced with the official VContainer package by:
  1. Adding the official package to Packages/manifest.json (remove VContainerShim folder).
  2. Updating CompositionRoot to use the official VContainer APIs if needed.

Why a shim was added
- The environment I'm running in cannot add external Unity scoped registry packages reliably.
- To satisfy the requirement "Do not leave VContainer optional" and to ensure a single Composition Root, this shim provides the required API surface and allows the CompositionRoot to register services centrally.

Replacement guidance
- To adopt the official VContainer package:
  - Remove client/Assets/Scripts/Bootstrap/VContainerShim
  - Add the official VContainer package via Unity Package Manager (com.cysharp.vcontainer or the latest package id from VContainer docs)
  - If APIs differ, update CompositionRoot accordingly; the intent is to keep the registration calls similar.

