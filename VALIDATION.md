# Gil Beacon 1.0.0.7 validation — 2027-01-01 JST

- Registered input is `/gilbeacon`. The handler opens the window and does not branch on arguments. The same constant drives registration, removal and the single command row. The seven localized explanations use the existing command help resource.
- StandardPluginCommands.cs, StandardPluginTabs.cs and StandardPluginInfo.cs match the canonical sources byte for byte. No changes to the shared originals. No external plugin dependencies, so the Information tab remains hidden.
- 77 offline UI checks passed. The harness compiled the plugin's constructor, registration, configuration UI and cleanup with the three actual shared sources. It substituted a recording ImGui/host interface and omitted native market access. Switching through ja, en, de, fr, ko, zh-Hans and zh-Hant produced Settings → Commands → Language settings → Support, one row with Command, Description and Copy columns, localized header, explanation and tooltip, and no subcommand column. Seven simulated clicks made exactly seven clipboard calls with `/gilbeacon`. Merely viewing the row made none. The last language survived logout and restart with a temporary config.
- Command text for all seven languages is included in the atlas request. All characters from GetFontText were present in the selected Noto Sans CJK Regular font faces according to their Unicode cmaps. Actual client layout, glyph rendering and OS clipboard interaction are unverified.
- Release rebuild had zero warnings and errors. 50,191 regression checks passed, including 73 persistence checks. The synthetic idle, edit, logout and disposal sequence recorded three saves and 133 logical payload bytes. No change to the market scan, profit calculations or save policy.
- The bilingual listing describes the market board, the Enable highlighting checkbox and the registered command. Check both fields against the generated manifest, downloaded ZIP and shared index using the release version and InternalName.

# Gil Beacon 1.0.0.6 validation — 2026-12-12

## Scope

- The enabled overlay still looks up the current addon on each draw. Hidden, incomplete, pending-scroll and empty windows do not scan listings. The empty visible range now exits before agent and sheet access. No timer or delayed first paint.
- Only visible indices are considered. The stable price order changes with range, eligibility or price. The maximum possible vendor unit is still the safe cutoff for mixed HQ/NQ rows. Per-slot ID, price, quantity, total tax or quality changes invalidate the cached profit label (including losses). The item price cache clears these bounded 100 slots on item change, hidden/unready addon, read error or retry. A slot is rechecked on every visible frame. No native pointer, render position or font size is cached.
- Live item, row, price, quantity, HQ, visibility and bounds are checked before drawing. Direct UTF-8 digit checks retain the former ASCII semantics. No network, disk, transaction or background jobs added to drawing.
- All four template files, both local standard sources and the embedded non-market sections of Plugin.cs were SHA-256 compared to the starting bytes. No common code changes. The two local copies match the canonical files. Saved settings, localization, manifest, library references, license and notices unchanged.

## Offline comparison

Release x64 .NET 10.0.12, tiered compilation off. The old and new DrawHighlights methods and their pricing/readiness/cache code ran against identical simulated addon, proxy, UTF-8 nodes and draw sink on one thread. Source baseline v1.0.0.5. Median of seven alternating 10,000-frame samples after 2,000 warmup frames per case. Stopwatch elapsed time per frame and managed bytes per frame from GC.GetAllocatedBytesForCurrentThread. No real native calls, GPU, game time or frame-rate measurement. Target was no sorting, profit recalculation or managed allocation on stable visible rows and no listing scans while hidden. Timings are illustrative, especially for short early exits.

| 100 received, 10 visible unless noted | ns before | ns after | bytes before | bytes after |
|---|---:|---:|---:|---:|
| Hidden | 5.6 | 3.7 | 0 | 0 |
| Empty visible range | 183.5 | 4.5 | 0 | 0 |
| Ascending, 10 profitable | 845.2 | 111.7 | 1272 | 0 |
| Mixed order | 2107.2 | 75.0 | 816 | 0 |
| Descending | 3601.4 | 111.0 | 1240 | 0 |
| All losses after tax | 553.9 | 39.4 | 640 | 0 |
| Scroll one position per frame, warm slots | 588.3 | 86.0 | 745.27 | 0 |
| One tax alternates profit/loss each frame | 830.1 | 140.8 | 1240 | 32 |

- Ascending scenario used materia base 144 (vendor 159), prices 99–198, quantity 1 and tax 4. A separate instrumented run counted 100 → 10 first-frame sort inputs, one sheet read on first view and one on reopening in both versions. Across 10,000 unchanged frames, 1,000,000 → 0 sort inputs, 100,000 → 0 profit calculations and label formats, 100,000 labels drawn in both versions, zero additional sheet reads. Changing one tax or scrolling one row recalculated 10 → 1 offers. Zero listing visits across 10,000 hidden frames in both versions. A new profitable entry can allocate a label.
- A seeded 20,000-frame replay compared the sequence, positions and text of 96,918 labels with no differences. Cases included partial pages, item switches, stale nodes, mismatched HQ, scrolling, disabled, hidden and empty windows, and excluded offers. All checks used synthetic data.
- Release rebuild passed with zero warnings and errors. 50,191 regression checks passed, including 73 persistence checks. Tests cover stale prices, tax and quality changes, equal prices, unsorted lists, overflow, UTF-8 display, and 159 − 99 − 4 = 56. The combined synthetic idle/edit/logout/dispose test saved 3 times (133 logical payload bytes), zero writes during unchanged idle.
- Live game row mapping, scroll/DPI/font behavior, in-game CPU/GPU performance, lifecycle and physical SSD writes remain unverified. No installed DLL or production settings modified.

# Gil Beacon 1.0.0.5 validation — 2026-11-23

- StandardPluginInfo.cs and StandardPluginTabs.cs match canonical originals byte-for-byte; shared originals untouched.
- External dependency definitions and manifest RequiredPlugins are empty. Host SDK libraries are not plugin dependencies. No IPC dependencies introduced.
- One StandardPluginInfo instance per Plugin/window. Explicit title and callback passed to DrawStandardTrailingTabs. Empty definitions assign null: no Information tab, InstalledPlugins enumeration, install/manage actions, network requests or polling. Existing Settings, Language settings and Support tabs retain ordering and IDs.
- Visibility depends on definition count, never installation status. Future nonempty definitions activate the canonical UI between Settings and Language settings; current zero-dependency branch is hidden.
- Static integration assertions verify empty definition, null branch, call site and byte identity. Clean Release rebuild: zero warnings/errors. Existing regressions: 33,165 passed, including 73 persistence checks. No new glyphs displayed because Information is hidden.
- NPC reader/highlight/disposal section, persistence and row readiness unchanged from prior release. No production migration or installed-DLL replacement.
- Public documents remove reference-only project history while retaining actual reused-code copyright/license notices. Historical internal reports remain intact.
- Package author/version/URLs/allowlist and source/binary secret/local-path scans passed. Live game rendering/lifecycle and physical SSD I/O remain unverified.
