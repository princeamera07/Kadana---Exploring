# Run the lab

Open ArtLab.unity and press Play. Cross the luminous stripe to start Basic. Tab selects a different encounter and resets the player. Use Chaos for movement and Stress for repeated groups. Move north to enter the underpass. Use the side ramps and stairs to test falling attacks.

1. Compare the same wave with R and F1 through F4. Check player position, current swing, health and streak continuity. Repeat with multiple runners close to the camera.
2. Test both weapons against grouped enemies and across a solid wall. Verify one hit per enemy per swing, telegraph visibility and knockback. Let a brute kill the player, then press R.
3. Slide jump, dash in air and hold Space and W beside a long wall. Compare lateral input and camera comfort. Check both galleries for navigation problems.
4. For a real attack frame press Tab mid-swing. F9 captures the current view in all four styles with UI hidden. The fixed views instead use preset camera transforms and the current enemy layout. Cut and Impact preview weapon poses. Esc returns from a preset after closing Tab.
5. PNGs go to Comparisons beside the player or in the Unity project root, with Application.persistentDataPath/Comparisons as the fallback in timestamped folders. The console logs the absolute path. Match resolution and display settings for repeat tests.
6. Tools > KADANA > Windows Build compiles only ArtLab. Keep the executable beside its data directory. Launch Kadana.exe -kadanaTest -screen-fullscreen 0 -screen-width 1280 -screen-height 720 for an automated smoke run that exits on completion. Search Player.log for TRIAL. The render sample warms up for 20 frames per style and times 120 frames with the same frozen crowd. Measure live combat separately with F7.

Record machine, resolution, quality, encounter, cap and camera view with every performance result. Prioritize enemy recognition in motion over a still-frame preference.


Tools > KADANA > Record Combat Comparison records four silent 9.6-second MP4s and 36 stills including greyscale in Comparisons/Combat-HHmmss. Use G for greyscale in play. Tab includes reduced flashes. Rebuild Art And Combat Lab refreshes generated Sumi and Voltage assets. Save the scene first.

