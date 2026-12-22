# ImmerSAVER VR

A VR experience about rabies awareness, built with Unity for Meta Quest, including a view of rabies cases by Cebu barangay.

## What you do in it

- **Get bitten and respond.** After a dog bite, choose what to do next.
- **Clean the wound.** Wash with soap and running water, then apply antiseptic and a bandage.
- **Visit the Animal Bite Center.** Report the bite and start post-exposure treatment.
- **Explore the Command Center.** See the rabies situation in Cebu City by barangay and year, with vaccination and education campaign figures.

## Requirements

- Unity **6000.1.7f1** with Android Build Support
- Meta XR SDK 81 (restored by the Package Manager)
- A Meta Quest headset with developer mode, for device builds (Android API 32)

## Open and run

1. Clone the repository (the checkout is over 2 GB with Git history).
2. In Unity Hub, add the repository root. `Project_RabiesVR/` is not the project.
3. Open `Assets/Scenes/Welcome Screen.unity` and press Play.
4. For a headset build, switch the platform to Android and use Build and Run.

## Scenes in the build

1. Welcome Screen
2. Command Center
3. Urban
4. Bathroom
5. CR
6. Animal Bite Center

Other scenes in `Assets/Scenes/` are not part of the build.

## Layout

| Path | Holds |
|---|---|
| `Assets/Script/` | Project C# scripts |
| `Assets/Scenes/` | Scenes |
| `Assets/StreamingAssets/BarangayRabiesData.csv` | Cases by barangay and year |
| Other folders in `Assets/` | Art, audio and third-party packages |

## Known issues (from reading the code; not tested in Unity)

- `CebuDataManager` expects `Barangay,Year,Cases` rows, but the CSV has one column per year, so it is likely to throw when Command Center loads.
- The CSV is read with `File.ReadAllLines` from StreamingAssets. On Android that path is inside the APK, so the data is likely not to load on a headset. Use `UnityWebRequest`.

## Third-party content

The repository includes third-party assets and a video. They keep their own licences.
