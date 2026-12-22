# Progress • 22 December 2026

Inspected template and package versions. Preserved SampleScene and the project build list. Built separate ArtLab scene, district prefab, player and enemy runtime, tuning, six profiles, print shader, procedural sounds, effects and comparison tools. Ten concepts ranked in ART_DIRECTION_RESEARCH.md. Run with Tools > KADANA > Run Trial in the saved lab scene. This will enter and leave Play Mode automatically.

## Editor verification

Unity 6000.0.68f1. Final Play Mode trial passed roster totals 10/18/38/72, 16 navigation spawns, preservation of camera position, first enemy health and active count through capture, one katana hit for 35, hammer elimination, a 16-kill streak using scripted damage, forced death and restart, then a live AI damage check. Eight active enemies and 74 HP after six seconds. First two attacks were injected into the combat queue. The other streak kills used direct damage. No human input test yet.

Six PNGs from the same fixed crowd view are in Comparisons/20261222-194212-574. Earlier comparison 20261222-194037-053 predates the more distinct shoulders, boots and environmental markings.

## Rendering sample

GTX 1650, Editor Game View 1153 × 492, VSync off, fixed Crowd camera, 16 agents, simulation frozen, 20 warmup frames then 120 measured frames per style. Values are one short sample in order. Draw and triangle counters are last-frame readings.

|Profile|Mean FPS|Draws|Triangles|
|---|---:|---:|---:|
|Neutral|170.4|1588|278213|
|Sunprint|164.7|1595|277445|
|Red Ink|171.9|1579|295489|
|Bit Rust|181.8|1588|275945|
|Orchid|189.6|1587|289745|
|Night Press|193.1|1589|275795|

These readings cannot establish 60 FPS in live combat at desktop resolution. The first hidden Windows run suppressed rendering. Its FPS and captures were discarded. The initial editor captures also exposed shader warmup placeholders. The corrected capture routine waits for shader compilation.

## Next pass

Prioritize a full-speed session in Sunprint and Red Ink. Time the route, assess airborne control and wall exits, check whether the visor and chest marks remain readable during windup, and measure frame times under Stress at 1080p. Track simultaneous renderer count before adding more enemy detail.

## Windows

The final standalone Windows x64 build succeeded at Builds/Kadana/Kadana.exe. A batch run completed the roster, navigation, state, weapon, streak, death, reset and live enemy damage checks. Eight agents were active with player HP at 74. Graphics were suppressed in that session. The verified screenshots and rendering figures above are from Editor Play Mode.

## Two-style combat revision • 22 December 2026

Active styles now use F1 Sumi and F2 Voltage. ArtLab.unity keeps the old neutral mapping for the existing Sector prefab. DualLab.cs and LabBuilder.cs configure ArtStyles/Sumi and ArtStyles/Voltage. Original materials and profiles remain intact.

- Rendering changes span ArtStyleManager, ArtStyleProfile, ImpressionPass, Ruins and the Wash, Panels, Impression, Horizon and Marks shaders. A camera-scoped URP RenderGraph pass reads depth and normals. Stroke and stamp masks are evaluated procedurally.
- Gameplay changes span Lab, Tuning, Console, Director, Sculpt, Melee, EdgeArc, Strikes and Feedback. Tests include Trial and CombatReel.
- Comparisons/Duel-204250 contains the final videos and paired images. Both passed the eight scripted scenarios. The reel runs at a fixed simulation rate with staged enemies for melee, a seeded empowered state and active AI in the horde. Audio is omitted. Live navigation and hit feedback were also checked in a separate smoke test.
- GTX 1650, VSync off, 1153 × 492 Editor. After 30 warm-up frames the 24-agent live sample measured Sumi 191.5 FPS, worst 8.9 ms, and Voltage 186.3 FPS, worst 11.4 ms over 240 frames each. The player was stationary and invincible. The 16-agent frozen crowd averaged 184.6 and 170.3 FPS respectively. Frame counts during offline capture are excluded.
Final Windows x64 build succeeded. The hidden standalone trial passed gameplay checks. Draws were suppressed, so use Editor measurements above. Both recorded MP4s contain 288 frames at 30 FPS each.

## Retro texture variants • 22 December 2026

Added Editor/PixelLab.cs, Shaders/TexelSurface.hlsl, Scripts/UI/ShortcutGuide.cs and two profile folders. The Wash, Panels, Horizon and Marks shaders use an optional local keyword for retro surfaces and VFX. Tile projection uses scaled object space for moving meshes. Each base style controls its variants decorations and characters. The HUD, capture, trial and recording loops support all four slots.

Editor only. No player build. Original Sumi, Voltage and Builds/Kadana files compared byte-for-byte by digest. The GTX 1650 trial at 1920 × 962 passed all four profile assignments, camera and health continuity, point textures and effect keywords, melee, death, reset and live AI damage. Live 24-agent measurements in profile order were 41.8, 66.8, 127.5 and 129.2 FPS over 240 frames each. Editor focus changed during the first capture. Treat timing as a short sample, not a ranking. Captures are in Comparisons/20261222-211205-690. The compact guide was visible in the 1153 × 492 Game View. Expanded controls and the full four-style video suite still need a manual review.
