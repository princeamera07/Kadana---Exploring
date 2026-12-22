# Open checks

- Models, motion, audio and effects are procedural prototypes. Enemy bodies share a base silhouette with different proportions and attachments. The lab currently reads as a stylized industrial district. Damage to the street and mutation detail need a dedicated art pass.
- The fixed camera buttons reuse the current encounter layout. Cut and Impact show staged weapon poses. Capture during an actual swing for contact particles and a real attack frame.
- The comparison trial verifies a subset of state, movement and combat. Full input playtesting, slide clearance, wall exits, stair pursuit, falling hits, long streaks and sustained stress performance remain open.
- Navigation uses a runtime bake. Destroyed crates leave conservative navigation holes until reload. There is no guarantee of bit-identical avoidance or physics across different frame rates. R resets the seeded roster and spawn generator.
- The first encounter begins after crossing the refuge stripe. Encounter lengths and the 2–3 minute target have not been timed. The short Basic test can end quickly.
- The initial renderer count is high. Evaluate batching limb parts and limiting shadow casters on small details. Hidden Windows sessions can suppress rendering. Ignore measurements with zero draw calls. Use the editor trial or a visible player for visual evaluation.
- The lab menu builds only the lab scene. The standard Unity project build list still points at SampleScene. Use Tools > KADANA > Windows Build to rebuild the lab.
Two-style follow-up — Manual controller feel, prolonged high streaks and 1080p frame pacing still need evaluation. The wash, vegetation, character meshes and glove animation are procedural. The two styles share the same arena skeleton. Use a fresh Play session after a runtime script recompile. A mid-play script reload invalidated the original pools during development. The editor now reinitializes the play scene after a domain reload. Normal F1 and F2 switches do not reload it.
