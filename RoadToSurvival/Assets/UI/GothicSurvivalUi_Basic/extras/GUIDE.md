# Gothic Survival UI: guide

Vector UI and HUD kit by Cocotas Lab for gothic horror and survival games. Every piece is drawn as SVG: one warm
soot-black outline colour (never pure black) outside every shape, matte fills in OKLCH colour ramps, a dull light
edge along the top and a darker lip along the bottom. Dark, dirty and minimal: thin frames of blackened iron with
small chamfered corners, domed rivets and square forged nails, rust eating in from the corners and strap-hinge
brackets with spear tips on the big panels. Faces are worn oxblood or brown leather with saddle stitching, stained
parchment, bone and cracked dark glass. Colour is rare and always means something: blood red = health and the main
action, candle amber = light, XP, coins and selection, cold blue = mana, pale green = stamina, violet = sanity and
curses. Light comes from the top left. No filters, masks, clip paths, gradients or live text in the SVG files, so
they open the same in Godot, Unity, browsers and editors.

255 sprites in 18 categories:

- **buttons** (24): button_primary_normal, button_primary_hover, button_primary_pressed, button_primary_disabled, button_secondary_normal, button_secondary_hover, button_secondary_pressed, button_secondary_disabled, ...
- **icons** (56): heart, heart_empty, coin, gem, key, star, star_empty, settings, ...
- **mobile** (46): joystick_base, joystick_knob, joystick_knob_pressed, dpad_4, dpad_4_up, dpad_4_right, dpad_4_down, dpad_4_left, ...
- **status** (12): status_bleeding, status_poisoned, status_frostbite, status_burning, status_cursed, status_starving, status_rested, status_warded, ...
- **weapons** (6): rusty_hatchet, crossbow, silver_dagger, wooden_stake, scythe, cleaver
- **slots** (8): slot_legendary, slot_epic, slot_rare, slot_uncommon, slot_empty, slot_hover, slot_selected, slot_locked
- **survival** (15): banner_event, need_dial_frame, need_fill_hunger, need_fill_thirst, need_fill_warmth, need_fill_sanity, lantern_frame, lantern_fill_oil, ...
- **consumables** (6): tonic, herb_bundle, bread_loaf, waterskin, dried_meat, garlic
- **panels** (14): panel_iron, panel_leather, panel_parchment, panel_titled, panel_glass, panel_inset, panel_dialog, panel_tooltip, ...
- **counters** (7): counter_coins, counter_gems, counter_lives, counter_score, counter_timer, counter_nights, counter_plate
- **materials** (8): bones, cloth_scraps, rope, iron_scraps, planks, silver_ore, wolfsbane, raven_feather
- **fx** (7): coin_spin, heart_pulse, candle_flicker, crack_spread, embers, loading_hourglass, blood_drip
- **textures** (4): texture_iron, texture_leather, texture_parchment, texture_stone
- **tabs** (2): tab_active, tab_inactive
- **controls** (13): toggle_off, toggle_on, checkbox_off, checkbox_on, radio_off, radio_on, slider_track, slider_fill, ...
- **vials** (5): vial_frame, vial_fill_health, vial_fill_sanity, vial_crack_1, vial_crack_2
- **bars** (10): bar_frame, bar_fill_health, bar_fill_mana, bar_fill_stamina, bar_fill_xp, bar_level_frame, bar_level_fill, bar_stain_frame, ...
- **arrows** (12): arrow_up, arrow_right, arrow_down, arrow_left, chevron_up, chevron_right, chevron_down, chevron_left, ...

## Files and sizes

- `sprites/`: PNG at **@1x**. Sizes are in points: 1 px at @1x = 1 pt on a phone or 1 CSS px on desktop.
- `x2/`, `x4/`: the same PNGs (and sheets) at @2x and @4x, **rendered from the vector**, not upscaled.
  Use @2x on most phones and Retina screens, @4x for big tablets or when you scale the UI up.
- `svg/`: the vector source of every sprite and frame (same folders and names). Each file has named
  layers (`outline`, `lip`, `iron`, `face`, `rivets`, `rust`, `stitches`, `cracks`...) so recolouring is a
  find-and-replace on the hex values below.
- `sheets/`: one sprite sheet per category with a JSON of rectangles; `sheets/animations/` has one strip per
  animation (frames left to right).

Engine tips:

- **Godot 4:** import the PNG with filter *Linear* and *Mipmaps* on, or import the SVG directly and set the
  import *Scale*. For 9-slices use `NinePatchRect` (or `StyleBoxTexture`) with the margins below; for the pieces
  marked *tile*, set that axis's stretch mode to *Tile Fit*. `TextureProgressBar` takes a bar frame as *Under* and
  its fill as *Progress* (fill mode Left to Right; Bottom to Top for the vials and the lantern oil; *Clockwise*
  with the need dials).
- **Unity:** Texture Type *Sprite (2D and UI)*, Filter *Bilinear*, compression off for crisp UI. Set the
  9-slice borders in the Sprite Editor with the margins below (times 2 or 4 for `x2/`, `x4/`); Image Type *Sliced*,
  or *Tiled* for the pieces marked *tile*. Bars: an Image with Image Type *Filled*, Fill Method *Horizontal*
  (*Vertical*, origin Bottom, for vials and oil; *Radial 360*, origin Top, clockwise, for the need dials).
- **Web:** use the SVG files, or the PNGs with `srcset` (1x, 2x, 4x).

## Buttons

Every button comes as `_normal`, `_hover` (also for keyboard / gamepad focus), `_pressed` and `_disabled`, on the
same canvas, so swapping the texture is enough. Pressed: the plate sinks 3 px onto its lip and the face darkens
(move the label 3 px down too). Disabled: grey with a softer outline. Labels are not baked in: put your text on top
(see *Font* and *Text areas*). Four kinds: `primary` (stitched oxblood leather, the main action; its stitches tile
every 8 px), `secondary` (blackened iron), `bone` (stained parchment, use ink-coloured text) and `glass` (cracked
dark glass). Square (`button_icon_*`, 56 px, soot face) and round (`button_round_*`, 64 px, riveted, with a
candle-lit notch) buttons take any 32 px icon, centred on the face (face centre y 25.5 and y 29.5; +3 when pressed).

## 9-slice margins

Margins are the fixed borders in @1x pixels: left, top, right, bottom (Godot *patch margins*, Unity *border*).
Multiply by 2 or 4 for `x2/` and `x4/`. *horizontal* pieces stretch in width only (keep their height),
*vertical* in height only. Rust, stains, cracks, rivets, nails and the strap-hinge brackets sit inside the fixed
corners, and every middle band was checked column by column at 1x, 2x and 4x, so the pieces stretch without
smearing. Pieces with a **tile** period have a pattern in their middle band (stitching every 8 px, chain links and
torn hems every 16 px, torn edges and stain clots every 32 px): repeat that band instead of stretching it (Godot
*Tile Fit*, Unity *Tiled*); the band is a whole number of periods and continues seamlessly into the corners. The
same data is in `extras/nine_slice.json`.

| Sprite | Size | Left | Top | Right | Bottom | Stretch | Tile |
|---|---|---|---|---|---|---|---|
| banner_event | 320x64 | 32 | 0 | 32 | 0 | horizontal | horizontal, 32 px |
| banner_notice | 256x64 | 32 | 0 | 32 | 0 | horizontal | horizontal, 32 px |
| bar_fill_health | 208x32 | 20 | 0 | 20 | 0 | horizontal |  |
| bar_fill_mana | 208x32 | 20 | 0 | 20 | 0 | horizontal |  |
| bar_fill_stamina | 208x32 | 20 | 0 | 20 | 0 | horizontal |  |
| bar_fill_xp | 208x32 | 20 | 0 | 20 | 0 | horizontal |  |
| bar_frame | 208x32 | 40 | 0 | 40 | 0 | horizontal |  |
| bar_level_fill | 240x40 | 56 | 0 | 16 | 0 | horizontal |  |
| bar_level_frame | 240x40 | 56 | 0 | 16 | 0 | horizontal |  |
| bar_stain_fill_health | 208x32 | 24 | 0 | 24 | 0 | horizontal | horizontal, 32 px |
| bar_stain_fill_sanity | 208x32 | 24 | 0 | 24 | 0 | horizontal | horizontal, 32 px |
| bar_stain_frame | 208x32 | 24 | 0 | 24 | 0 | horizontal | horizontal, 32 px |
| button_bone_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_bone_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_bone_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_bone_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_glass_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_glass_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_glass_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_glass_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_primary_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal | horizontal, 8 px |
| button_primary_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal | horizontal, 8 px |
| button_primary_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal | horizontal, 8 px |
| button_primary_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal | horizontal, 8 px |
| button_secondary_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| counter_coins | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_gems | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_lives | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_nights | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_plate | 160x48 | 24 | 0 | 24 | 0 | horizontal |  |
| counter_score | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_timer | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| craft_bench_row | 288x80 | 32 | 0 | 32 | 0 | horizontal |  |
| divider | 160x16 | 28 | 0 | 28 | 0 | horizontal |  |
| divider_chain | 160x16 | 24 | 0 | 24 | 0 | horizontal | horizontal, 16 px |
| dropdown | 200x48 | 24 | 0 | 48 | 0 | horizontal |  |
| dropdown_item_selected | 200x40 | 28 | 0 | 16 | 0 | horizontal |  |
| panel_dialog | 192x112 | 52 | 24 | 24 | 40 | both |  |
| panel_glass | 128x128 | 32 | 32 | 32 | 32 | both |  |
| panel_inset | 96x96 | 20 | 20 | 20 | 20 | both |  |
| panel_iron | 128x128 | 32 | 32 | 32 | 32 | both |  |
| panel_leather | 128x128 | 32 | 32 | 32 | 32 | both | both, 8 px |
| panel_parchment | 128x128 | 32 | 32 | 32 | 32 | both |  |
| panel_titled | 160x160 | 32 | 52 | 32 | 32 | both | horizontal, 8 px |
| panel_tooltip | 96x48 | 16 | 16 | 16 | 16 | both |  |
| scrollbar_thumb | 24x64 | 0 | 16 | 0 | 16 | vertical |  |
| scrollbar_track | 24x160 | 0 | 14 | 0 | 14 | vertical |  |
| slider_fill | 160x24 | 14 | 0 | 14 | 0 | horizontal |  |
| slider_track | 160x24 | 14 | 0 | 14 | 0 | horizontal |  |
| tab_active | 128x48 | 24 | 0 | 24 | 0 | horizontal | horizontal, 8 px |
| tab_inactive | 128x48 | 24 | 0 | 24 | 0 | horizontal |  |
| tabbar_bg | 96x80 | 32 | 32 | 32 | 0 | both |  |
| title_banner | 256x64 | 48 | 0 | 48 | 0 | horizontal | horizontal, 16 px |

## Bars, vials, dials and the lantern

Frames and fills are separate files on the **same canvas**: draw the frame, then the fill at the same position.
Straight bars: either crop the fill to `x + w * value`, or (nicer, the ends stay whole) 3-slice the fill canvas and
shrink its width by `w * (1 - value)` with the fill's own margins. Fill areas (@1x):

| Frame | Fills | Fill area x, y, w, h |
|---|---|---|
| bar_frame | bar_fill_health, bar_fill_mana, bar_fill_stamina, bar_fill_xp | 16, 10, 176, 11 |
| bar_level_frame | bar_level_fill | 50, 15, 178, 11 |
| bar_stain_frame | bar_stain_fill_health, bar_stain_fill_sanity | 15, 9, 178, 14 |
| lantern_frame | lantern_fill_oil (crop from the top), then lantern_flame | 20, 68, 24, 16 |
| slider_track | slider_fill (knob: slider_knob, centred on the end) | 10.4, 10, 139.2, 4.8 |
| vial_frame | vial_fill_health, vial_fill_sanity (crop from the top), then vial_crack_1 or _2 on top | 9.8, 30, 28.4, 58.2 |

- **Cracked-glass bars:** `bar_frame` is an iron casing around a glass tube with cracks in its two 40 px ends; the
  liquid fills have a bright meniscus line, so they read on any background.
- **Stain bars:** `bar_stain_frame` is a torn strip of soot-stained cloth nailed at both ends; `bar_stain_fill_health`
  and `_sanity` are smeared stains with soft torn edges and dark clots. Both tile every 32 px; crop the fill or
  3-slice it with tiling.
- **Vials:** draw `vial_frame`, then a `vial_fill_*` cropped from the top (keep the rows below
  `y = 30 + 58.2 * (1 - value)`), then a crack overlay when the character is hurt: `vial_crack_1` (first damage),
  `vial_crack_2` (badly cracked, chipped). `crack_spread` (fx) animates a fresh crack on any glass.
- **Need dials:** `need_dial_frame` (64 px) + one `need_fill_hunger`, `_thirst`, `_warmth` or `_sanity`, revealed
  clockwise from 12 o'clock (centre 32, 32; ring radius 20.4 to 27.4), and the matching 32 px icon (`hunger`,
  `thirst`, `warmth`, `sanity`) at (16, 16). The ring has 8 segments, so it also reads as eighths.
- **Lantern:** `lantern_frame` (64 x 96) with an oil window in its base: draw `lantern_fill_oil` cropped from the top
  (rows below `y = 68 + 16 * (1 - value)`), then the `lantern_flame` animation on the same canvas. The mockups shrink
  the flame toward its wick (32, 56) as the oil runs out (scale 0.55 + 0.45 * oil).

## Text areas

Where runtime text or an item icon goes (@1x, relative to the sprite). Counters and readouts: right-align the number.
Slots: 40 px items fit the inventory slots exactly; the 80 px `craft_result_slot` takes a 56 px item or a 32 px icon.

| Sprite | x, y, w, h |
|---|---|
| banner_event | 36, 14, 248, 30 |
| banner_notice | 36, 14, 184, 30 |
| bar_level_frame | 12, 10, 20, 20 |
| button_bone_normal | 22, 8, 116, 30 |
| button_glass_normal | 22, 8, 116, 30 |
| button_primary_normal | 22, 8, 116, 30 |
| button_secondary_normal | 22, 8, 116, 30 |
| counter_coins | 52, 13, 92, 20 |
| counter_gems | 52, 13, 92, 20 |
| counter_lives | 52, 13, 92, 20 |
| counter_nights | 52, 13, 92, 20 |
| counter_plate | 16, 13, 128, 20 |
| counter_score | 52, 13, 92, 20 |
| counter_timer | 52, 13, 92, 20 |
| craft_result_slot | 12, 11, 56, 56 |
| dropdown | 16, 8, 134, 28 |
| need_dial_frame | 16, 16, 32, 32 |
| panel_dialog | 18, 16, 156, 58 |
| panel_glass | 14, 14, 100, 100 |
| panel_iron | 12.6, 12.6, 102.8, 98.8 |
| panel_leather | 12.6, 12.6, 102.8, 98.8 |
| panel_parchment | 12.6, 12.6, 102.8, 98.8 |
| panel_titled | 26, 13, 108, 22 |
| panel_tooltip | 12, 9, 72, 28 |
| slot_empty | 12, 11, 40, 40 |
| slot_epic | 12, 11, 40, 40 |
| slot_hover | 12, 11, 40, 40 |
| slot_legendary | 12, 11, 40, 40 |
| slot_locked | 12, 11, 40, 40 |
| slot_rare | 12, 11, 40, 40 |
| slot_selected | 12, 11, 40, 40 |
| slot_uncommon | 12, 11, 40, 40 |
| status_frame_bad | 8, 8, 32, 32 |
| status_frame_good | 8, 8, 32, 32 |
| status_frame_neutral | 8, 8, 32, 32 |
| tab_active | 20, 14, 88, 28 |
| tab_inactive | 20, 22, 88, 24 |
| title_banner | 40, 14, 176, 26 |

## Theme pieces

- **Status effects:** `status_frame_bad` (oxblood rim), `_good` (moss) and `_neutral` (iron), 48 px, with a 32 px
  icon at (8, 8): `status_bleeding`, `_poisoned`, `_frostbite`, `_burning`, `_cursed`, `_starving`, `_rested`,
  `_warded`. **Time left:** draw `status_timer` over the frame at about 60% opacity (Godot `modulate.a = 0.6`, Unity
  colour alpha 0.6); its 12 frames are the 12 twelfths of the duration, so pick frame `floor(12 * elapsed / duration)`.
  The shade is opaque in the file on purpose, so you choose how dark it gets.
- **Crafting:** `craft_bench_row` (a wooden workbench plank with iron brackets, 3-slice) holds the ingredient slots;
  `craft_plus` goes between ingredients and `craft_arrow` points at `craft_result_slot` (80 px, brass rim).
- **Banners:** `banner_event` (torn oxblood cloth, bone text) and `banner_notice` (torn parchment, ink text) are nailed
  up at both ends; their torn edges tile every 32 px. `title_banner` hangs a torn cloth from an iron rod.
- **Moon phases:** `moon_phase` (8 frames: 0 = new moon, 4 = full) for a day / night clock; pick the frame for the
  current night, or play it slowly. `counter_nights` counts the nights survived.
- **Glass panel:** `panel_glass` is opaque in the file; draw it at about 85% opacity for see-through glass.
- **Slots:** riveted iron slots with a torn leather pad: `slot_empty`, `_hover` (bone brackets), `_selected` (brass rim,
  candle brackets), `_locked` (chained shut) and rarity frames with stitching in a thread colour and a wax seal:
  `slot_uncommon` (moss), `slot_rare` (cold blue), `slot_epic` (violet), `slot_legendary` (candle amber, with a
  candle light on top).
- **Items** (40 px): `weapons/`, `consumables/` (food, drink, tonic, herbs) and `materials/` (crafting).
- **Textures:** `texture_iron`, `_leather`, `_parchment` and `_stone` are seamless 64 px tiles for backgrounds.

## Mobile kit

- Every touch control is **at least 64 pt** at @1x: joystick base 128, knob 64, d-pads 128, action buttons 72,
  pause 64, tab bar 80 tall. Keep at least 8 pt between neighbouring buttons.
- **Joystick:** `joystick_base` (a riveted, rusting iron ring) + `joystick_knob` (stitched leather with a bone boss)
  on its centre; the knob may travel 32 pt from the centre. Swap to `joystick_knob_pressed` while the thumb is down.
- **D-pads:** `dpad_4` (forged iron cross) and `dpad_8` (8 petals), each with one sprite per pressed direction
  (`dpad_4_up`, `dpad_8_down_left`...; the pressed arm lights candle amber). Hit test by angle from the centre:
  4 sectors of 90 degrees, or 8 of 45.
- **Action buttons:** `button_a`, `_b`, `_x`, `_y` (all four the same soot-faced iron disc, the letter is the only
  difference), the icon versions `button_jump`, `_attack`, `_interact`, `_dash`, and two survival actions
  `button_torch` and `button_block`; each with `_pressed`.
- **Tab bar:** `tabbar_bg` stretched to the screen width and down into the home-indicator area,
  `tabbar_item_active` behind the selected tab's icon, `tabbar_badge` for notifications.
- **Safe areas** used in the mockups (iPhone-size screen, 844 x 390 pt landscape, 390 x 844 pt portrait):
  landscape keeps 47 pt clear on the left and right (notch) and 21 pt at the bottom (home indicator);
  portrait keeps 47 pt at the top and 34 pt at the bottom. HUD pieces sit 16 pt inside those insets.
  Read the real insets from the device at runtime (Godot `DisplayServer.get_display_safe_area()`,
  Unity `Screen.safeArea`).
- Landscape layout: health and stamina bars top-left with the four need dials under them, an event banner
  top-centre, the moon, pause and status effects top-right, joystick bottom-left, a three-slot hotbar bottom-centre,
  attack + block + torch + interact bottom-right. Portrait: the same top rows with a stain bar for sanity, a coin
  counter, a four-slot hotbar, 8-way d-pad bottom-left, A/B/X/Y diamond bottom-right, tab bar.

## Animations

| Animation | Frames | fps | Loop |
|---|---|---|---|
| status_timer | 12 | 12 | no |
| lantern_flame | 6 | 8 | yes |
| moon_phase | 8 | 2 | yes |
| coin_spin | 8 | 12 | yes |
| heart_pulse | 6 | 10 | yes |
| candle_flicker | 6 | 8 | yes |
| crack_spread | 6 | 12 | no |
| embers | 8 | 10 | yes |
| loading_hourglass | 8 | 6 | yes |
| blood_drip | 6 | 8 | yes |

`status_timer` is driven by the effect's timer and `moon_phase` by the night count, not played at a fixed speed.
`crack_spread` plays once (keep its last frame); `lantern_flame` sits in `lantern_frame`.

## Cursors

Hotspots (@1x): `cursor_arrow` (5, 4), an iron pointer; `cursor_hand` and `cursor_hand_click` (13, 3), a worn
leather glove; `cursor_target` (16, 16), a thorned blood-red reticle for enemies. Times 2 or 4 for the bigger sizes.

## Font

The mockups use **Grenze Gotisch** (variable: weight 100-900), an irregular blackletter that stays readable in mixed
case, under the SIL Open Font License 1.1, free for commercial games:
https://fonts.google.com/specimen/Grenze+Gotisch. The license text is in `extras/fonts/GrenzeGotisch-OFL.txt`; the
font file itself is not included, download it from that page. Use mixed case (blackletter capitals are hard to read
in a row): weight 800 for titles, 700 for buttons and labels, 500-600 for body text.
Labels on leather, iron, glass and soot: bone (#e7e2da) with a #120a08 outline about 1/8 of the font size.
Text on parchment (`button_bone_*`, `panel_parchment`, `banner_notice`): #120a08. Readouts: coins in
#f5d49f, warnings in #924e4b.

## Palette

`extras/palette.gpl` (GIMP, Aseprite, Krita, Inkscape) and `extras/palette.png`. Ramps were built in OKLCH:
each hue keeps its hue and steps evenly in lightness (hi, light, base, shade, lip).

| Name | Hex |
|---|---|
| ink | #120a08 |
| ink_soft | #5f5957 |
| label | #e7e2da |
| iron_hi | #66686b |
| iron_light | #57595d |
| iron_base | #45484b |
| iron_shade | #333538 |
| iron_lip | #222425 |
| rust_hi | #b8856b |
| rust_light | #b06f4d |
| rust_base | #9d5b38 |
| rust_shade | #84462b |
| rust_lip | #653222 |
| leather_hi | #594941 |
| leather_light | #513d32 |
| leather_base | #443026 |
| leather_shade | #34231b |
| leather_lip | #211510 |
| blood_hi | #924e4b |
| blood_light | #8c3836 |
| blood_base | #7c2526 |
| blood_shade | #5f1b1f |
| blood_lip | #401217 |
| bone_hi | #f1efeb |
| bone_light | #e5e1d8 |
| bone_base | #d8d0bf |
| bone_shade | #c6beac |
| bone_lip | #b4ac9c |
| parchment_hi | #e1dace |
| parchment_light | #d9cbb4 |
| parchment_base | #cebb9d |
| parchment_shade | #bda88d |
| parchment_lip | #a9947f |
| glass_hi | #3f4848 |
| glass_light | #333e3e |
| glass_base | #283333 |
| glass_shade | #1d2526 |
| glass_lip | #111718 |
| soot_hi | #2b2928 |
| soot_light | #23201f |
| soot_base | #191616 |
| soot_shade | #0e0c0c |
| soot_lip | #050404 |
| candle_hi | #f5e8d3 |
| candle_light | #f5d49f |
| candle_base | #f7bc4e |
| candle_shade | #ed9f3f |
| candle_lip | #d88441 |
| brass_hi | #bba889 |
| brass_light | #ae966d |
| brass_base | #9b8257 |
| brass_shade | #876a48 |
| brass_lip | #6d523a |
| silver_hi | #d3d4d5 |
| silver_light | #c2c4c6 |
| silver_base | #aeb1b4 |
| silver_shade | #999d9f |
| silver_lip | #86898b |
| moss_hi | #8b9c7e |
| moss_light | #778c66 |
| moss_base | #647a52 |
| moss_shade | #4d6442 |
| moss_lip | #374c33 |
| bile_hi | #cacca3 |
| bile_light | #babc86 |
| bile_base | #a7a96f |
| bile_shade | #949260 |
| bile_lip | #7e7953 |
| frost_hi | #90b0c4 |
| frost_light | #76a0ba |
| frost_base | #608da8 |
| frost_shade | #4f758f |
| frost_lip | #405b72 |
| violet_hi | #866ea1 |
| violet_light | #79599a |
| violet_base | #674688 |
| violet_shade | #4e356c |
| violet_lip | #33254a |
| ember_hi | #e1a98d |
| ember_light | #ee874e |
| ember_base | #e06c22 |
| ember_shade | #c5541b |
| ember_lip | #a2401f |
| wood_hi | #826f61 |
| wood_light | #775f4e |
| wood_base | #68503d |
| wood_shade | #533e30 |
| wood_lip | #3d2c23 |
| grey_hi | #aca9a8 |
| grey_light | #9c9897 |
| grey_base | #898583 |
| grey_shade | #74706f |
| grey_lip | #5f5c5b |
| candle_core | #f8f2dd |
| crack_light | #aec2c3 |

## Mockups

`extras/mockups/` shows the kit in use, built only from this pack's sprites (9-slices stretched with the
margins above; the graveyard, the forest, the stone walls, the wanderer and the wolves are context and are not part
of the kit):

- `main_menu.png` (1280 x 720, @1x): title banner, menu on an iron panel, settings buttons, night counter, a notice
- `mobile_hud_landscape.png` (844 x 390 pt at @2x): bars, need dials, event banner, status effects, joystick, hotbar
- `mobile_hud_portrait.png` (390 x 844 pt at @2x): stain bar, need dials, hotbar, 8-way d-pad, A/B/X/Y, tab bar
- `inventory_shop.png` (1280 x 720, @1x): leather tabs, rarity slots, tooltip, item detail, the peddler's shop
- `camp_crafting.png` (1280 x 720, @1x): needs, vials, lantern, status effects, recipe list and workbench
