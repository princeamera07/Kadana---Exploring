# KADANA • Missing Sock Games

This is the PC first-person melee art lab. Compare visual choices in a shared combat space. Keep the five-level campaign, bosses and progression out of this project. Katana and sledgehammer are the only main weapons. The hand is a short shove.

Unity 6000.0.68f1, URP 17.0.4, Input System 1.18.0, AI Navigation 2.0.10. The starting project had the template SampleScene, readme scripts and default settings. The lab lives entirely under Assets/KADANA. Windows output goes to Builds/Kadana. The original build list is preserved.

Scenes/ArtLab.unity references Prefabs/Sector.prefab, ScriptableObjects/Balance.asset and six ArtStyleProfile assets. Edit the actual prefab or scene. Tools > KADANA > Build Art Lab opens the existing scene and generates one if absent. The generator intentionally preserves existing assets.

Lab is a partial MonoBehaviour. Core runs the controller, Combat handles strikes, Enemies drives waves and agents, Audio includes transient effects, UI handles the panel and camera comparisons. Tests/Trial.cs runs only with the test launch flag. Styles use a common shader and independent materials, sky, grading and mesh choices. Keep cosmetic randomness separate from the seeded encounter deck.
Current revision supersedes the six-style experiment. ArtLab activates Sumi and Voltage only. The original neutral asset maps prefab surface roles. Keep all six legacy profiles archived. See DEVELOPMENT_PROGRESS.md for the revised test record.
Current selection now includes F3 Pixel Sumi and F4 Pixel Voltage alongside F1 Sumi and F2 Voltage. Use Tools > KADANA > Refresh Pixel Styles in the saved ArtLab scene to regenerate only the pixel variants. H expands the shortcut guide. The existing Windows player predates the pixel styles.
