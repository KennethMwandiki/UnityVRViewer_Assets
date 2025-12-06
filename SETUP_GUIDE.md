# Unity OpenXR VR Video Viewer - Setup Guide

## Prerequisites
*   Unity Hub installed.
*   Unity Editor (2021.3 LTS or newer recommended).

## Step 1: Open Project
1.  Open Unity Hub.
2.  Click **Open** -> **Add project from disk**.
3.  Select this folder (`UnityVRViewer_Assets`).
4.  Unity will generate the `Library` and other folders.

## Step 2: Install Packages
1.  Go to `Window` -> `Package Manager`.
2.  Install:
    *   **OpenXR Plugin**
    *   **XR Interaction Toolkit**
    *   **Input System**

## Step 3: Configure XR Settings
1.  Go to `Edit` -> `Project Settings` -> `XR Plug-in Management`.
2.  Enable **OpenXR** for your target platform (Android/PC).
3.  Add Interaction Profiles (e.g., Oculus Touch).

## Step 4: Scene Setup
1.  In your scene, delete the **Main Camera**.
2.  Right-click -> `XR` -> `XR Origin (VR)`.
3.  Create a large **Sphere** (Scale 100, 100, 100).
4.  Create a Material using `Skybox/Panoramic` shader and apply it to the Sphere.
5.  Add a **Video Player** component to the Sphere.
6.  Set Render Mode to **Material Override**.
7.  Add `SimpleVideoController` script to the Sphere.
8.  Create an empty object `InputManager`, add `GlobalVRInput`, and link the controller and input actions.

## Step 5: Build & Run
*   Build for your target platform and deploy!
