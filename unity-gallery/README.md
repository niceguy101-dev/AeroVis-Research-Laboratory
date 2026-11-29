# AeroVis — Unity cinematic artwork gallery

A separate Unity 6-compatible art-gallery prototype for the existing HDRP project. It generates four abstract fictional display sculptures, dark metallic materials, an exhibition stage, a camera and a black/cyan presentation interface. A separate civilian space-launch vignette is a theatrical animation, not a flight model.

## Install (two scripts, no Blender work)

1. Download the repository ZIP using the GitHub Code menu, then extract it.
2. In Finder, locate your existing Unity project (the folder containing Assets, Packages and ProjectSettings).
3. Copy unity-gallery/Assets/AeroVis/Scripts/AeroVisGallery.cs into your project's Assets/AeroVis/Scripts folder.
4. Create Assets/AeroVis/Editor if necessary, and copy unity-gallery/Assets/AeroVis/Editor/AeroVisGalleryBuilder.cs there.
5. Return to Unity and let it compile the scripts. Check the Console for any errors.
6. From the macOS Unity menu select AeroVis > Build cinematic artwork gallery. Save your existing scene if prompted.
7. The tool creates and saves a separate gallery scene in Assets/AeroVis/Generated. It does not overwrite your existing ocean scene.
8. Press Play. Choose a sculpture, switch camera angles, pause or restart, or view the separate civilian launch vignette.

## Limitations

This is source code for an untested procedural-art prototype, not a complete high-detail asset pack or a finished game. Its primitive-based shapes and lighting may require artistic refinement. HDRP rendering, lighting and materials need verification in your local editor; the repository connector cannot run Unity or inspect your Mac. There are no actual weapon geometry specifications, engineering models, guidance, targeting, weapon launch simulations, damage models, or real-world flight predictions. The original browser demo and artwork folder are unchanged.

The generated scene and materials are created locally by Unity, not already committed as binary assets.
