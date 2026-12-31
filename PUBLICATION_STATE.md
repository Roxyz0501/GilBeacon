# Publication state

## 2027-01-01 — Gil Beacon 1.0.0.7 command reference and bilingual listing

- Public preview [v1.0.0.7](https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.7) and [ZIP](https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.7/GilBeacon-1.0.0.7.zip). Source/tag `2f461a77d3fe91bb9eb83c162e4656a5d8bd5424`. ZIP 331,182 bytes with eight files. SHA-256 `2d04393e1379674c2eb65359cec1012beb9cf20ec1b6afd0e22d6a43d97444b6`.
- Settings → Commands → Language settings → Support. No external plugin dependencies. The single registered input `/gilbeacon` opens the settings window. No arguments or subcommand columns. The three shared UI sources match the canonical files byte for byte.
- Release rebuild with zero warnings/errors, 50,191 regression checks (73 persistence) and 77 offline UI checks passed. Seven languages, help, exact click-only copy text, tab ordering and language restoration verified with simulated host and clipboard. Font character maps covered all command text. Live game layout and the system clipboard were not exercised. See VALIDATION.md.
- Repository, PNG and downloaded ZIP returned HTTP 200. ZIP matched the local hash. The shared index commit `29c069c748c09460d1794d3ade7c467a8b88c42a` changed only GilBeacon after refetching on conflict. All 24 other entries were preserved. Parsed Punchline and Description matched in both languages across the tagged source, downloaded ZIP, GitHub main and the pinned public index for 1.0.0.7. The default raw main URL initially served cached 1.0.0.6.

## 2026-12-12 — Gil Beacon 1.0.0.6 visible listing optimization

- Public preview [v1.0.0.6](https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.6) and [ZIP](https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.6/GilBeacon-1.0.0.6.zip). Source/tag `a6aa224a2aabe41deb8d9aa24944fbdb9383feb5`. ZIP 327,342 bytes, eight allowlisted files, SHA-256 `81ad1aada3ad73fcaba29768fd9c363f19b6ce678b21a5b9af165f5864ebb96d`.
- Skips offscreen sorting, reuses stable visible price order and per-listing profit labels, checks live UTF-8 row values and layout each draw. No changes to NPC price rules, persistence, templates, local standard sources or embedded common code (start/end SHA-256 comparison).
- Release rebuild clean. 50,191 checks including 73 persistence checks passed. Synthetic .NET 10.0.12 Release comparison, 100 offers and 10 profitable visible rows, median of 7 × 10,000 frames after warmup. 845.2 → 111.7 ns/frame and 1,272 → 0 managed bytes/frame. 20,000 replay frames with 96,918 labels matched. See VALIDATION.md for workloads and limits. Live game rendering, timing and lifecycle unverified.
- Public repo, PNG and ZIP returned HTTP 200. Anonymous download matched the packaged DLL/manifest 1.0.0.6 archive hash. Shared index commit `87ebac3911697f0460c607ab72afeb94244b84e1` changed only GilBeacon, preserving all 18 other entries. Connector main, pinned raw and refreshed public main confirmed 1.0.0.6 and all three URLs. Prior CDN cache initially served 1.0.0.5.

## 2026-11-23 — Gil Beacon 1.0.0.5 shared dependency information

- Release: https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.5
- ZIP: https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.5/GilBeacon-1.0.0.5.zip
- Source/tag: `3598823d0c27aa5735dc77aa84932ac9c9736b50`; ZIP 325,169 bytes, eight allowlisted files; SHA-256 `8EC3AC804A680A6653912BA1563D3FFE140A3BB6691595D19B499307F2451DA8`.
- Canonical StandardPluginInfo.cs and StandardPluginTabs.cs copied byte-identically. One info instance and explicit trailing-tab call installed; zero actual external plugin dependencies means null info callback and no Information tab, installed-plugin enumeration or extra requests. Existing Settings/Language/Support UI retained.
- 33,165 regression checks passed, including 73 persistence checks; clean Release zero warnings/errors. Empty definition/null callback/call-site/manifest assertions and canonical byte identity verified. NPC highlight/readiness/persistence unchanged. Public README/NOTICE cleaned of reference-only history while retaining required reused-code notices. See VALIDATION.md; live-game rendering/lifecycle remain unverified.
- Public repository/icon HTTP200 (image/png), anonymous ZIP hash matched. Index commit `fbc75cad902d79d95111fae5699e52a080547ccf`: pinned raw and connector verified1.0.0.5; all17 other entries preserved after refetching concurrent-update conflicts. Normal raw main initially cached1.0.0.4.
- Published under standing authorization and explicit follow-up. Connector used for source/index/records; CLI only for unsupported Release/assets. Release text contains user-facing changes only. No production data or installed DLL modified; shared templates untouched.


## 2026-10-25 — Gil Beacon 1.0.0.4 full review fixes

- Release: https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.4
- ZIP: https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.4/GilBeacon-1.0.0.4.zip
- Source/tag: `90f571762e92d535bc8e84e22d2cf762cf42a166`; ZIP 328,520 bytes, nine allowlisted files; SHA-256 `5DE5C5E1FACA875CFA4082CB1A6E6D9C38BABC1074C97A01B9679C3C472F078D`.
- Fixed stale NPC price after item-sheet exception; displayed item identity and row quality must match; managed highlight failures back off five seconds and stop after three consecutive errors with manual retry; reject non-finite/reversed bounds. Unknown settings schemas block writes rather than restoring older data; backup generation overflow rejected before replacement.
- 33,165 checks passed, including repeated cache/idle/stopped frames and 73 persistence checks. Clean Release zero warnings/errors. Same item read 10,000 times invokes sheet reader once; unchanged configuration writes remain zero. Canonical tabs byte-identical; source/package scans passed. Review details: REVIEW_2026-10-25.md.
- Public repository/icon HTTP200 (image/png), anonymous ZIP hash matched. Index commit `be8393c5e21be7d599bc5eda3785d71c30bc921c`: connector/pinned raw verified1.0.0.4, all13 other entries unchanged. Normal raw main initially cached1.0.0.3.
- Published under standing project update authorization. Source/index/records use connector; CLI only for unsupported Release/assets. No production data or installed DLL modified. Live native row mapping, HQ image state, scrolling/DPI/lifecycle and physical SSD writes remain unverified.


## 2026-10-22 — Gil Beacon 1.0.0.3 persistence safeguards published

- Release: https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.3
- ZIP: https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.3/GilBeacon-1.0.0.3.zip
- Source/tag: `6fb3085f7d2533f7d1fae44c7b7cfb1478ade3ac`; ZIP 323,868 bytes, eight allowlisted files; SHA-256 `7ED050C6A74F77A053AFF8ED25995EE49A1D585FFE81932917178262D5CCE838`.
- 60-second changed-only settings, logout/Dispose flush, atomic validated replacement, three valid backups, corruption recovery and bounded failure/manual retry. NPC calculations and highlight method unchanged. No transaction history or empty HistoryFiles tab.
- 20,133 checks passed (69 persistence); clean Release zero warnings/errors. Unchanged 8-hour simulation zero writes; 600 edits plus logout/Dispose: three commits, 133 logical payload bytes. Canonical tabs byte-identical and source/package scans passed.
- Public repository/icon HTTP200 (image/png); anonymous ZIP hash matched. Shared index commit `0d9b55163d7ae17ad85061f420346407b95f34bd`: pinned URL and connector verified1.0.0.3, all12 other entries preserved. Normal raw main URL initially cached1.0.0.2.
- Published at the user's explicit request. Connector used for source/index/records; CLI only for unsupported Release/asset operations. No production migration or installed-DLL replacement. Live-game lifecycle/rendering and physical SSD writes remain unverified; see PERSISTENCE_VERIFICATION.md.

- 2026-10-23 completion: normal public main index now returns 1.0.0.3 (HTTP 200). Publication records resumed after the prior approval-review usage-limit interruption.

## 2026-10-20 — Gil Beacon 1.0.0.2 materia pricing and incremental highlights

- Release: https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.2
- ZIP: https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.2/GilBeacon-1.0.0.2.zip
- Source/tag: `9f551ad18feb10805ca0cd98d94cee6100a95232`; ZIP 311,197 bytes; SHA-256 `7CC94A3B230C1EA0459ABC4FF70B6408344448450294DDA60ABF583B5C4A2B85`.
- Materia item category applies the verified rounded-up 10% resale correction: base144 ->159, so price99 plus tax4 yields56. Ordinary qualityless items remain unchanged. Attached materia and special shop bonuses remain excluded.
- Available local rows sorted by price (maximum100); no whole-list count/update wait. Visible row price and quantity must match before immediate calculation/drawing. Cutoff uses greatest possible quality value to retain profitable later HQ rows. No network requests or database writes; one cached sheet row per item change. Limits are code-derived, not measured live.
- Clean Release zero warnings/errors; 20,064 offline checks passed. Canonical tabs byte-identical; source/package credential and local-path scans passed. Seven languages updated; ECommons layout reference documented.
- Public repository/icon HTTP200, image/png; anonymous ZIP hash matched. Index commit `60bd0d3646ab2677685a68fa4e23142fd00bfa8c`, connector and pinned URL verified1.0.0.2, all12 other entries unchanged. Normal main raw URL initially cached1.0.0.1.
- Updated live-game row mapping/speed remains unverified. No installed plugin binary replaced. Connector used for source/index/records; CLI only for unsupported Release/asset publication under standing user authorization.


## 2026-10-20 — Gil Beacon 1.0.0.1 highlight fix

- Release: https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.1
- ZIP: https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.1/GilBeacon-1.0.0.1.zip
- Source/tag: `b2cdad035818555fe717df673f7f3facc069c875`; ZIP 309,367 bytes; SHA-256 `732848443AA479DFEFB30BDB08D7B6C1E7BDDBDEE1472CD4D127ED69358D128A`.
- Read-only live diagnostics found WaitingForListings=1 despite a ready addon, 35 listings, matching list count, 10 visible renderers and no pending UI/scroll update. Removed this incorrect gate. Matching counts, addon readiness, pending UI/scroll guards and per-listing item identity remain.
- Clean Release: 0 warnings/errors; 20,049 checks passed including reported 100-gil listing versus 217-gil vendor value (112 gil profit after 5 gil tax), readiness and partial-list rejection. Source/package scans passed. Canonical tabs, HQ pricing and right-side labels preserved.
- Public repository/icon HTTP 200; anonymous ZIP hash matches local. Shared index commit `6cd6cea7d683912886876902d7206e98152cf1bc`; pinned index returns 1.0.0.1. Main raw URL initially cached 1.0.0.0.
- Final in-game rendering after update still awaits user confirmation. No game-memory writes, game input, or installed-DLL replacement performed.
- Connector used for source/index/records; CLI only for unsupported Release/assets.


## 2026-10-20 — Gil Beacon 1.0.0.0 public preview

- Published at the user's explicit request; new standalone plugin, author Roxyz0501, Apache-2.0, Dalamud API 15.
- Repository: https://github.com/Roxyz0501/GilBeacon
- Release: https://github.com/Roxyz0501/GilBeacon/releases/tag/v1.0.0.0
- ZIP: https://github.com/Roxyz0501/GilBeacon/releases/download/v1.0.0.0/GilBeacon-1.0.0.0.zip
- Source/tag commit: `5e3171baa963200b17b925c7d322464a6682aeb0`.
- ZIP: 308,973 bytes; SHA-256 `D3CA336A7FA3E49647B568C8F6B99BFF6595727DF6EDDD99BC7DB7C7B97F341C`.
- Green listing highlights and right-side total profit labels after purchase tax; HQ NPC value includes a 10% bonus rounded upward per unit. Materia/special vendor bonuses and mannequin/set sales excluded. No automated purchase/sale or added market requests.
- Seven UI languages, canonical trailing tabs and original 512x512 PNG icon. Localized font/language utilities adapted from Roxyz0501 Bait Beacon with Apache-2.0 notice.
- Clean Release: 0 warnings/errors after fresh NuGet restore; 20,039 offline arithmetic/localization checks passed. Source/package secret and local-path scans passed. Public anonymous repository and PNG returned HTTP 200 (image/png); public ZIP hash matched local.
- Live-game row mapping, sorting/scrolling, DPI, glyph rendering and NPC receipt totals remain unverified. Right-edge label clipping is disclosed.
- Final anonymous verification: both normal main and commit-pinned index URLs returned HTTP 200 with 13 entries and GilBeacon 1.0.0.0; all 12 prior entries were unchanged.
- Shared index commit: `12f98ee8b970f940831651dc87116e4f8d26fe8a`, adding GilBeacon while preserving all 12 prior entries. Normal raw URL initially cached the previous list.
- Source/index/record writes used the GitHub connector. CLI used for unsupported repository creation, binary icon upload and Release/asset operations. No installed plugin DLL replaced.

