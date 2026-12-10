# Virtual Fashion Fitting Room

A real-time virtual fitting room built in Unity for the **Physics Engine Showcase** course (graphics track), Turku University of Applied Sciences, Master's programme in Virtual Worlds.

The player tries on clothes and jewellery, customises colours and stripe patterns, switches between day and night, saves the look, and finishes with a checkout screen. The jewellery theme comes from my own jewellery export business.

- **Author:** Zaiying
- **Engine:** Unity 6.6 (6000.6.5f1), Universal Render Pipeline (URP)
- **Showcase:** Tuesday 15 December 2026

## Running the project

**Packaged build**

1. Open the `Build_DecFinal` folder.
2. Run `Virtual Fashion Fitting Room.exe`.
3. The game starts in a 1920×1080 window (16:9, not resizable).

**From the Unity Editor**

1. Install Unity **6000.6.5f1** (Windows Build Support module).
2. Clone this repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/MainMenuScene` and press Play. The scenes are in the build settings, so the full loop works in the Editor.

## Game loop

`MainMenuScene` → `FittingRoomScene` → **Finish and Checkout** → result screen ("Thank you for Trying!") → **Return to Main Menu**.

## Controls (fitting room)

| Panel | Button | What it does |
|---|---|---|
| Clothes | Try On Hat / Shirt / Dress | Puts the item on the mannequin |
| Colour | Edit: A / Edit: B | Chooses which of the two shirt colours the swatches change |
| Colour | Red, Blue, Green, Pink, Purple | Tints the worn items only |
| Colour | Reset | Restores the original colours |
| Colour | Stripes slider | Changes the number of stripes on the shirt |
| Outfits | Clear, Evening, Casual, Random | Outfit presets |
| Jewellery | Try On Necklace / Bangle / Ring | Adds jewellery; the ring also appears on the spinning pedestal |
| My Look | Save / Load | Saves or restores the current outfit |
| Top | Day/Night | Smooth blend between day and night lighting |
| Top | Settings | Graphics settings menu |
| Top | Finish and Checkout | Goes to the result screen |

## Main features

- **Outfit and accessory system**: `OutfitManager` and `AccessoryCtrl` handle clothes, presets and jewellery. Button icons are generated with `IconGenerator`.
- **Colour customiser**: `ColorCustomizer` tints the worn shirt and dress. Material instances are created per object, so the original material assets are never changed.
- **Custom Shader Graph, two-tone pattern**: `SG_TwoTonePattern` with `_ColorA`, `_ColorB` and `_Stripes` properties, driven from script and from the Stripes slider.
- **VFX Graph sparkle**: GPU particle burst `VFX_Sparkle` with a custom Shader Graph glow `SG_SparkleGlow`, triggered by `SparkleTrigger` when an item is tried on.
- **Day / night**: custom skybox (no Unity default skybox) with a blend between day and night lighting, controlled by `WeatherController`.
- **Level of detail**: the ring model is prepared from a CAD source and has several LOD levels.
- **Save and load**: the outfit is written as JSON to `Application.persistentDataPath` (`outfit.json`) with `JsonUtility`, and restored by `MenuOutfitLoader`.
- **UI**: nine-slice sprites, layout groups, Canvas Scaler (1920×1080), `ButtonFeedback`, `PanelPop`, `SceneNav` for scene changes, `GraphicsMenu` for quality settings.
- **Interior**: chair, stool, tables, clothing rack with shoes and a gold dress, ring pedestal with `RingSpinner`, mirror spotlights, and four showroom models plus a mannequin (NextGen Furniture Pack and other imported assets).
- **Lighting**: directional light, baked lightmaps, reflection probe and several spot lights.

A complete list of features with their micro-credential values is handed over at the start of the presentation.

## Project structure

```
Assets/
  Animations/
  Characters/
  Materials/
  Prefabs/          Prefab_Character and other prefabs
  Scenes/           MainMenuScene, FittingRoomScene
  Scripts/          gameplay and UI scripts
  Settings/         URP settings
  Shaders/          Shader Graph assets
  UI/               sprites and UI assets
  VFX/              VFX Graph assets
  Fonts/
  (clothing, jewellery and furniture asset folders)
```

## Technical notes

- Render pipeline: URP. The sparkle shader uses Shader Graph's "Support VFX Graph" option.
- The VFX asset's *Initial Event Name* is `None`, so the effect only plays when `SendEvent("OnPlay")` is called.
- Only finished assets are in this repository. Blender and PSD source files are kept locally.
- `Assets/_Recovery` is an Unity auto-recovery folder and is not part of the project.

## Credits

Clothing, jewellery, furniture and character assets are imported from asset sources; the list is in the presentation hand-over sheet. Generative AI tools were used as a development aid.
