# Zombie Apocalypse UI: guide

Vector UI and HUD kit by Cocotas Lab for zombie survival games. Every piece is drawn as SVG: one dirty olive-black
outline colour (never pure black) outside every shape, matte fills in OKLCH colour ramps, a bare-metal edge along the
top where the paint is worn and a darker lip along the bottom. Scavenged and patched: scratched galvanized steel and
army paint worn down at the edges, held together with silver duct tape (torn ends, lengthwise fibres), hex bolts on
washers with rust running down from them, plywood boards, taped-up notebook pages and biohazard placards. Blood is
only dried, darkened decoration (splatter and drips in a corner), never gore. Colour is rare and always means
something: safety orange = the main action, focus and selection; dried-blood red = health and danger; toxic green =
infection and zombies; caution yellow = XP, coins and warnings; battery blue = energy and radio; teal = stamina;
olive drab = secondary. Light comes from the top left. No filters, masks, clip paths, gradients or live text in the
SVG files, so they open the same in Godot, Unity, browsers and editors.

299 sprites in 19 categories:

- **buttons** (24): button_primary_normal, button_primary_hover, button_primary_pressed, button_primary_disabled, button_secondary_normal, button_secondary_hover, button_secondary_pressed, button_secondary_disabled, ...
- **monitor** (5): monitor_irregular, monitor_steady, monitor_fast, monitor_flatline, monitor_frame
- **icons** (64): heart, heart_empty, coin, gem, key, star, star_empty, settings, ...
- **items** (30): pistol, crowbar, baseball_bat, fire_axe, machete, ammo_box, shotgun_shells, canned_beans, ...
- **mobile** (46): joystick_base, joystick_knob, joystick_knob_pressed, dpad_4, dpad_4_up, dpad_4_right, dpad_4_down, dpad_4_left, ...
- **panels** (15): panel_steel, panel_corrugated, panel_plywood, panel_note, panel_titled, panel_inset, panel_dialog, panel_tooltip, ...
- **infection** (4): infection_dial_frame, infection_dial_fill, bar_infection_frame, bar_infection_fill
- **slots** (8): slot_legendary, slot_epic, slot_rare, slot_uncommon, slot_empty, slot_hover, slot_selected, slot_locked
- **decals** (9): splatter_large, splatter_medium, splatter_small, blood_drips_edge, claw_marks, damage_corner, tape_corner, tape_piece, ...
- **bars** (10): bar_frame, bar_fill_health, bar_fill_energy, bar_fill_stamina, bar_fill_xp, bar_fill_infection, bar_level_frame, bar_level_fill, ...
- **signs** (7): sign_biohazard, sign_danger, sign_no_entry, sign_safe_zone, sign_plate, banner_alert, banner_notice
- **counters** (12): counter_coins, counter_gems, counter_lives, counter_score, counter_timer, counter_ammo, counter_days, counter_kills, ...
- **status** (12): status_infected, status_bleeding, status_hungry, status_thirsty, status_exhausted, status_hidden, status_noisy, status_adrenaline, ...
- **map** (14): map_pin_safehouse, map_pin_supplies, map_pin_horde, map_pin_radio, map_pin_objective, map_pin_infection, map_pin_player, spray_x, ...
- **controls** (13): toggle_off, toggle_on, checkbox_off, checkbox_on, radio_off, radio_on, slider_track, slider_fill, ...
- **tabs** (2): tab_active, tab_inactive
- **fx** (7): coin_spin, heart_pulse, blood_drip, splatter_hit, toxic_bubbles, noise_ping, loading_biohazard
- **textures** (5): texture_corrugated, texture_steel, texture_plywood, texture_concrete, texture_tape
- **arrows** (12): arrow_up, arrow_right, arrow_down, arrow_left, chevron_up, chevron_right, chevron_down, chevron_left, ...

## Files and sizes

- `sprites/`: PNG at **@1x**. Sizes are in points: 1 px at @1x = 1 pt on a phone or 1 CSS px on desktop.
- `x2/`, `x4/`: the same PNGs (and sheets) at @2x and @4x, **rendered from the vector**, not upscaled.
  Use @2x on most phones and Retina screens, @4x for big tablets or when you scale the UI up.
- `svg/`: the vector source of every sprite and frame (same folders and names). Each file has named
  layers (`outline`, `lip`, `paint`, `worn_edge`, `wear`, `tape`, `bolts`, `splatter`...) so recolouring is a
  find-and-replace on the hex values below.
- `sheets/`: one sprite sheet per category with a JSON of rectangles; `sheets/animations/` has one strip per
  animation (frames left to right).

Engine tips:

- **Godot 4:** import the PNG with filter *Linear* and *Mipmaps* on, or import the SVG directly and set the
  import *Scale*. For 9-slices use `NinePatchRect` (or `StyleBoxTexture`) with the margins below; for the pieces
  marked *tile*, set that axis's stretch mode to *Tile Fit*. `TextureProgressBar` takes a bar frame as *Under* and
  its fill as *Progress* (fill mode Left to Right; *Clockwise* for the infection dial).
- **Unity:** Texture Type *Sprite (2D and UI)*, Filter *Bilinear*, compression off for crisp UI. Set the
  9-slice borders in the Sprite Editor with the margins below (times 2 or 4 for `x2/`, `x4/`); Image Type *Sliced*,
  or *Tiled* for the pieces marked *tile*. Bars: an Image with Image Type *Filled*, Fill Method *Horizontal*
  (*Radial 360*, origin Top, clockwise, for the infection dial).
- **Web:** use the SVG files, or the PNGs with `srcset` (1x, 2x, 4x).

## Buttons

Every button comes as `_normal`, `_hover` (also for keyboard / gamepad focus), `_pressed` and `_disabled`, on the
same canvas, so swapping the texture is enough. Pressed: the plate sinks 3 px onto its lip and the paint darkens
(move the label 3 px down too). Disabled: grey with a softer outline. Labels are not baked in: put your text on top
(see *Font* and *Text areas*). Four kinds, each a painted steel sheet with a strip of duct tape round both ends:
`primary` (safety orange, the main action: **use dark text**), `secondary` (olive drab, chalk text), `danger`
(dried-blood red, chalk text: quit, delete, attack) and `steel` (bare scratched galvanized steel: **dark text**). The
tape, chips, rust and the small dried splatter all sit inside the 28 px ends, so the buttons stretch to any width.
Square (`button_icon_*`, 56 px, dark steel) and round (`button_round_*`, 64 px, a bolted lid with an orange paint
mark) buttons take any 32 px icon, centred on the face (face centre y 25.4 and y 29.5; +3 when pressed).

## 9-slice margins

Margins are the fixed borders in @1x pixels: left, top, right, bottom (Godot *patch margins*, Unity *border*).
Multiply by 2 or 4 for `x2/` and `x4/`. *horizontal* pieces stretch in width only (keep their height),
*vertical* in height only. Tape, splatter, rust, scratches, chips and bolts sit inside the fixed corners, and every
middle band was checked column by column at 1x, 2x and 4x, so the pieces stretch without smearing. Pieces with a
**tile** period have a pattern in their middle band (tape weave and corrugation every 8 px, plywood planks, barbed
wire and map dashes every 16 px, the notice's torn edge every 32 px): repeat that band instead of stretching it
(Godot *Tile Fit*, Unity *Tiled*); the band is a whole number of periods and continues seamlessly into the corners.
The same data is in `extras/nine_slice.json`.

| Sprite | Size | Left | Top | Right | Bottom | Stretch | Tile |
|---|---|---|---|---|---|---|---|
| banner_alert | 320x64 | 48 | 0 | 48 | 0 | horizontal |  |
| banner_notice | 256x64 | 48 | 0 | 48 | 0 | horizontal | horizontal, 32 px |
| bar_fill_energy | 208x32 | 26 | 0 | 26 | 0 | horizontal |  |
| bar_fill_health | 208x32 | 26 | 0 | 26 | 0 | horizontal |  |
| bar_fill_infection | 208x32 | 26 | 0 | 26 | 0 | horizontal |  |
| bar_fill_stamina | 208x32 | 26 | 0 | 26 | 0 | horizontal |  |
| bar_fill_xp | 208x32 | 26 | 0 | 26 | 0 | horizontal |  |
| bar_frame | 208x32 | 40 | 0 | 40 | 0 | horizontal |  |
| bar_heartbeat_frame | 208x32 | 40 | 0 | 40 | 0 | horizontal | horizontal, 8 px |
| bar_infection_fill | 240x40 | 56 | 0 | 24 | 0 | horizontal | horizontal, 16 px |
| bar_infection_frame | 240x40 | 56 | 0 | 40 | 0 | horizontal |  |
| bar_level_fill | 240x40 | 56 | 0 | 40 | 0 | horizontal |  |
| bar_level_frame | 240x40 | 56 | 0 | 40 | 0 | horizontal |  |
| button_danger_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_danger_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_danger_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_danger_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_primary_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_primary_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_primary_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_primary_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_secondary_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_steel_disabled | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_steel_hover | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_steel_normal | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| button_steel_pressed | 160x56 | 28 | 0 | 28 | 0 | horizontal |  |
| counter_ammo | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_coins | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_days | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_gems | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_kills | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_lives | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_plate | 160x48 | 24 | 0 | 24 | 0 | horizontal |  |
| counter_score | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_survivors | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| counter_timer | 160x48 | 56 | 0 | 24 | 0 | horizontal |  |
| divider | 160x16 | 28 | 0 | 28 | 0 | horizontal |  |
| divider_barbed | 160x24 | 24 | 0 | 24 | 0 | horizontal | horizontal, 16 px |
| divider_tape | 160x16 | 24 | 0 | 24 | 0 | horizontal | horizontal, 8 px |
| dropdown | 200x48 | 24 | 0 | 48 | 0 | horizontal |  |
| dropdown_item_selected | 200x40 | 28 | 0 | 16 | 0 | horizontal |  |
| panel_corrugated | 128x128 | 32 | 32 | 32 | 32 | both | horizontal, 8 px |
| panel_dialog | 192x112 | 52 | 24 | 24 | 40 | both |  |
| panel_inset | 96x96 | 20 | 20 | 20 | 20 | both |  |
| panel_note | 128x128 | 32 | 32 | 32 | 32 | both | vertical, 8 px |
| panel_plywood | 128x128 | 32 | 32 | 32 | 32 | both | vertical, 16 px |
| panel_steel | 128x128 | 32 | 32 | 32 | 32 | both |  |
| panel_titled | 160x160 | 32 | 52 | 32 | 32 | both | horizontal, 8 px |
| panel_tooltip | 96x48 | 16 | 16 | 16 | 16 | both |  |
| route_dashed | 64x16 | 8 | 0 | 8 | 0 | horizontal | horizontal, 16 px |
| scrollbar_thumb | 24x64 | 0 | 16 | 0 | 16 | vertical |  |
| scrollbar_track | 24x160 | 0 | 14 | 0 | 14 | vertical |  |
| sign_plate | 160x48 | 24 | 0 | 24 | 0 | horizontal |  |
| slider_fill | 160x24 | 14 | 0 | 14 | 0 | horizontal |  |
| slider_track | 160x24 | 14 | 0 | 14 | 0 | horizontal |  |
| tab_active | 128x48 | 24 | 0 | 24 | 0 | horizontal |  |
| tab_inactive | 128x48 | 24 | 0 | 24 | 0 | horizontal |  |
| tabbar_bg | 96x80 | 32 | 32 | 32 | 0 | both |  |
| tape_strip | 96x16 | 24 | 0 | 24 | 0 | horizontal | horizontal, 8 px |
| title_banner | 256x64 | 48 | 0 | 48 | 0 | horizontal |  |

## Bars and the infection dial

Frames and fills are separate files on the **same canvas**: draw the frame, then the fill at the same position.
Straight bars: either crop the fill to `x + w * value`, or (nicer, the ends stay whole) 3-slice the fill canvas and
shrink its width by `w * (1 - value)` with the fill's own margins. Fill areas (@1x):

| Frame | Fills | Fill area x, y, w, h |
|---|---|---|
| bar_frame | bar_fill_health, bar_fill_energy, bar_fill_stamina, bar_fill_xp, bar_fill_infection | 22, 10, 164, 12 |
| bar_heartbeat_frame | bar_heartbeat_fill (crop only: don't stretch a trace) | 22, 10, 164, 12 |
| bar_infection_frame | bar_infection_fill | 54, 15, 168, 11 |
| bar_level_frame | bar_level_fill | 54, 15, 168, 11 |
| slider_track | slider_fill (knob: slider_knob, centred on the end) | 10.4, 10, 139.2, 4.8 |

- **Heartbeat bar:** `bar_heartbeat_frame` is a monitor strip (dark screen, faint grid every 8 px, tile it);
  `bar_heartbeat_fill` is a red trace with one beat every 32 px on a lit screen. Crop it to the value.
- **Infection:** `bar_infection_frame` has a biohazard badge at its left end; its bubbling fill tiles every 16 px.
  `infection_dial_frame` (64 px) + `infection_dial_fill`, revealed clockwise from 12 o'clock (centre 32, 32; ring
  radius 18.8 to 25.2). The ring has 8 segments: show whole segments for eighths (the mockups round down).

## Heart monitor (the irregular-heartbeat health meter)

`monitor_frame` (224 x 72) is the empty monitor: a taped-up steel housing with a cracked screen (trace area
x 12-172, y 10-56, baseline y 37), a heart lamp and a BPM readout well (text area x 182-210, y 38-56, right-align
the number). Four animations of 20 frames at 10 fps show the trace sweeping across the screen, with the old sweep
dimmer ahead of the bright head and the lamp flashing on each beat:

- `monitor_steady`: healthy, about 60 bpm (2 beats per sweep);
- `monitor_fast`: hurt or running, about 150 bpm (5 beats);
- `monitor_irregular`: badly hurt or infected: beats arrive early and late with uneven heights;
- `monitor_flatline`: dead or knocked out (the lamp stays dark).

Switch animation by health (for example above 60% steady, 25-60% fast, below 25% or infected irregular, 0
flatline) and keep the frame index when you switch, so the sweep does not jump. The state reads without colour: it
is the rhythm, not the trace colour, that changes.

## Text areas

Where runtime text or an item icon goes (@1x, relative to the sprite). Counters and readouts: right-align the number.
Slots: 40 px items fit the inventory slots exactly.

| Sprite | x, y, w, h |
|---|---|
| banner_alert | 40, 14, 240, 30 |
| banner_notice | 40, 16, 176, 28 |
| bar_level_frame | 12, 10, 20, 20 |
| button_danger_normal | 28, 8, 104, 32 |
| button_primary_normal | 28, 8, 104, 32 |
| button_secondary_normal | 28, 8, 104, 32 |
| button_steel_normal | 28, 8, 104, 32 |
| counter_ammo | 52, 13, 88, 20 |
| counter_coins | 52, 13, 88, 20 |
| counter_days | 52, 13, 88, 20 |
| counter_gems | 52, 13, 88, 20 |
| counter_kills | 52, 13, 88, 20 |
| counter_lives | 52, 13, 88, 20 |
| counter_plate | 16, 13, 124, 20 |
| counter_score | 52, 13, 88, 20 |
| counter_survivors | 52, 13, 88, 20 |
| counter_timer | 52, 13, 88, 20 |
| dropdown | 16, 9, 132, 25 |
| monitor_frame | 182, 38, 28, 18 |
| panel_corrugated | 12.6, 12.6, 102.8, 98.8 |
| panel_dialog | 18, 16, 152, 58 |
| panel_note | 30, 18, 86, 94 |
| panel_plywood | 12.6, 12.6, 102.8, 98.8 |
| panel_steel | 12.6, 12.6, 102.8, 98.8 |
| panel_titled | 26, 16, 108, 20 |
| panel_tooltip | 12, 9, 72, 28 |
| sign_plate | 16, 10, 128, 26 |
| slot_empty | 12, 10, 40, 40 |
| slot_epic | 12, 10, 40, 40 |
| slot_hover | 12, 10, 40, 40 |
| slot_legendary | 12, 10, 40, 40 |
| slot_locked | 12, 10, 40, 40 |
| slot_rare | 12, 10, 40, 40 |
| slot_selected | 12, 10, 40, 40 |
| slot_uncommon | 12, 10, 40, 40 |
| tab_active | 22, 12, 84, 30 |
| tab_inactive | 22, 20, 84, 26 |
| title_banner | 40, 16, 176, 28 |

## Theme pieces

- **Slots:** bolted steel slots around a dark crate well: `slot_empty`, `_hover` (chalk brackets), `_selected`
  (safety-orange rim), `_locked` (taped shut with a padlock) and rarity frames with a spray-painted band and tally
  marks, so rarity also reads without colour: `slot_uncommon` (toxic green, 1 mark), `slot_rare` (battery blue, 2),
  `slot_epic` (violet, 3), `slot_legendary` (caution yellow, 4).
- **Status effects:** `status_frame_bad` (dried-blood rim and a down-notch), `_good` (battery-blue rim and an up-notch)
  and `_neutral` (dark steel), 48 px, with a 32 px pictogram at (8, 8): `status_infected`, `_bleeding`, `_hungry`,
  `_thirsty`, `_exhausted`, `_hidden`, `_noisy`, `_adrenaline`. **Time left:** draw `status_timer` over the frame at
  about 60% opacity; its 12 frames are the 12 twelfths of the duration, so pick frame `floor(12 * elapsed / duration)`.
- **Decals:** `splatter_large`, `_medium`, `_small`, `blood_drips_edge` (hang it under a panel's top edge),
  `claw_marks`, `damage_corner` (show it in a screen corner when the player is hurt; flip it for the other corners),
  and the duct tape kit: `tape_corner`, `tape_piece`, `tape_strip` (3-slice, tile 8) and `ornament_tape_x`.
- **Signs and banners:** `sign_biohazard`, `sign_danger`, `sign_no_entry`, `sign_safe_zone` (64 px) and the blank
  `sign_plate` (3-slice, dark text). `banner_alert` (a dried-blood red sheet taped at both ends, chalk text) and
  `banner_notice` (a torn strip of paper, dark text). `title_banner` is a bolted plywood plank with broken ends.
- **Survivor map:** `map_pin_safehouse`, `_supplies`, `_horde`, `_radio`, `_objective`, `_infection` (tip at x 20,
  y 46), `map_pin_player` (rotate it to the heading), spray marks `spray_x`, `spray_arrow`, `spray_circle`,
  `spray_tally` and `route_dashed` (3-slice, tile 16).
- **Radio and noise:** `radio_signal` and `noise_level` have 5 frames each (0-4); pick the frame for the value,
  don't play them. On `noise_level` the last two arcs turn red: the horde can hear you.
- **Ammo:** `ammo_round` and `ammo_round_empty` (16 x 32) make a row of pips; `counter_ammo` shows the numbers.
- **Counters:** coins, gems, lives, score, timer, ammo, days, kills, survivors and a blank plate (3-slice).
- **Items** (40 px): weapons, food and medicine, tools and materials. Medical items use a bandage, pills, a syringe
  and a heartbeat patch: no red cross (it is a protected emblem).
- **Textures:** `texture_corrugated`, `_steel`, `_plywood`, `_concrete` and `_tape` are seamless 64 px tiles.

## Mobile kit

- Every touch control is **at least 64 pt** at @1x: joystick base 128, knob 64, d-pads 128, action buttons 72,
  pause 64, tab bar 80 tall. Keep at least 8 pt between neighbouring buttons.
- **Joystick:** `joystick_base` (a bolted steel lid with tape over the rim) + `joystick_knob` (rubber, orange cap)
  on its centre; the knob may travel 32 pt from the centre. Swap to `joystick_knob_pressed` while the thumb is down.
- **D-pads:** `dpad_4` and `dpad_8`, each with one sprite per pressed direction (`dpad_4_up`, `dpad_8_down_left`...;
  the pressed arm lights safety orange). Hit test by angle from the centre: 4 sectors of 90 degrees, or 8 of 45.
- **Action buttons:** `button_a`, `_b`, `_x`, `_y` (all four the same dark steel lid, the letter is the only
  difference), the icon versions `button_jump`, `_attack`, `_interact`, `_dash`, and two survival actions
  `button_shoot` and `button_reload`; each with `_pressed`.
- **Tab bar:** `tabbar_bg` stretched to the screen width and down into the home-indicator area,
  `tabbar_item_active` behind the selected tab's icon, `tabbar_badge` for notifications.
- **Safe areas** used in the mockups (iPhone-size screen, 844 x 390 pt landscape, 390 x 844 pt portrait):
  landscape keeps 47 pt clear on the left and right (notch) and 21 pt at the bottom (home indicator);
  portrait keeps 47 pt at the top and 34 pt at the bottom. HUD pieces sit 16 pt inside those insets.
  Read the real insets from the device at runtime (Godot `DisplayServer.get_display_safe_area()`,
  Unity `Screen.safeArea`).
- Landscape layout: the heart monitor top-left with the stamina bar and the infection dial, an alert banner
  top-centre, signal, ammo, pause, status effects and noise top-right, joystick bottom-left, a three-slot hotbar
  bottom-centre, shoot + reload + attack + interact bottom-right. Portrait: monitor and infection bar on top, ammo
  and kill counters, ammo pips, status effects, a four-slot hotbar, 8-way d-pad bottom-left, A/B/X/Y diamond
  bottom-right, tab bar.

## Animations

| Animation | Frames | fps | Loop |
|---|---|---|---|
| monitor_irregular | 20 | 10 | yes |
| monitor_steady | 20 | 10 | yes |
| monitor_fast | 20 | 10 | yes |
| monitor_flatline | 20 | 10 | yes |
| status_timer | 12 | 1 | no |
| radio_signal | 5 | 2 | no |
| noise_level | 5 | 2 | no |
| coin_spin | 8 | 12 | yes |
| heart_pulse | 6 | 10 | yes |
| blood_drip | 6 | 8 | yes |
| splatter_hit | 6 | 14 | no |
| toxic_bubbles | 8 | 8 | yes |
| noise_ping | 8 | 10 | yes |
| loading_biohazard | 12 | 12 | yes |

`status_timer`, `radio_signal` and `noise_level` are driven by a value, not played at a fixed speed.
`splatter_hit` plays once (keep its last frame).

## Cursors

Hotspots (@1x): `cursor_arrow` (5, 4), a steel pointer with an orange stripe; `cursor_hand` and `cursor_hand_click`
(13, 3), a work-gloved hand; `cursor_target` (16, 16), an orange crosshair. Times 2 or 4 for the bigger sizes.

## Font

The mockups use **Big Shoulders Stencil** (variable: weight 100-900, optical size 10-72), a condensed stencil face
like crate and road markings, under the SIL Open Font License 1.1, free for commercial games:
https://fonts.google.com/specimen/Big+Shoulders+Stencil. The license text is in
`extras/fonts/BigShouldersStencil-OFL.txt`; the font file itself is not included, download it from that page.
Weight 900 for titles, 800 for buttons and labels, 600 for body text; set the optical size to the font size.
Labels on olive, red, dark steel and grime: chalk (#f1efe5) with a #0e1109 outline about 1/8 of the font size.
Text on orange, bare steel, paper, plywood, tape and the caution-yellow sign: #0e1109. Readouts: coins in
#f8e082, heart rate in #fb7570, infection in #acde64.

## Palette

`extras/palette.gpl` (GIMP, Aseprite, Krita, Inkscape) and `extras/palette.png`. Ramps were built in OKLCH:
each hue keeps its hue and steps evenly in lightness (hi, light, base, shade, lip).

| Name | Hex |
|---|---|
| ink | #0e1109 |
| ink_soft | #5e5e59 |
| label | #f1efe5 |
| steel_hi | #a6aaad |
| steel_light | #969a9d |
| steel_base | #82878a |
| steel_shade | #6e7274 |
| steel_lip | #5a5d5f |
| plate_hi | #636668 |
| plate_light | #55585a |
| plate_base | #45484a |
| plate_shade | #343738 |
| plate_lip | #242627 |
| rust_hi | #b17f65 |
| rust_light | #a96948 |
| rust_base | #965632 |
| rust_shade | #7d4127 |
| rust_lip | #5e2d1e |
| hazard_hi | #e7b99d |
| hazard_light | #f29a62 |
| hazard_base | #ef7919 |
| hazard_shade | #d36213 |
| hazard_lip | #ae4e1e |
| olive_hi | #70725f |
| olive_light | #62654c |
| olive_base | #53553c |
| olive_shade | #42422e |
| olive_lip | #2f2f21 |
| blood_hi | #8f504e |
| blood_light | #8a3a3a |
| blood_base | #79282b |
| blood_shade | #5d1d21 |
| blood_lip | #3f1417 |
| toxic_hi | #c4eb93 |
| toxic_light | #acde64 |
| toxic_base | #96cb40 |
| toxic_shade | #74b737 |
| toxic_lip | #569e39 |
| caution_hi | #f8f0d3 |
| caution_light | #f8e082 |
| caution_base | #efcc35 |
| caution_shade | #e5af2f |
| caution_lip | #d19439 |
| battery_hi | #86aac1 |
| battery_light | #6b9ab7 |
| battery_base | #5587a5 |
| battery_shade | #456f8d |
| battery_lip | #37566f |
| violet_hi | #917bab |
| violet_light | #8662ae |
| violet_base | #744e9b |
| violet_shade | #5a3d7e |
| violet_lip | #3e2d5b |
| tape_hi | #d6d7d8 |
| tape_light | #c6c7c9 |
| tape_base | #b2b4b7 |
| tape_shade | #9da0a3 |
| tape_lip | #888c8f |
| wood_hi | #b8a28c |
| wood_light | #ad9174 |
| wood_base | #9e8061 |
| wood_shade | #896c52 |
| wood_lip | #705845 |
| paper_hi | #f8f7f4 |
| paper_light | #f4f2eb |
| paper_base | #eae4d4 |
| paper_shade | #ddd4c0 |
| paper_lip | #cfc2ae |
| grime_hi | #2f302e |
| grime_light | #272725 |
| grime_base | #1d1d1b |
| grime_shade | #121211 |
| grime_lip | #080807 |
| screen_hi | #222524 |
| screen_light | #1a1d1c |
| screen_base | #121413 |
| screen_shade | #090b0a |
| screen_lip | #030404 |
| brass_hi | #d7c198 |
| brass_light | #cbaf77 |
| brass_base | #b89a5e |
| brass_shade | #a3814f |
| brass_lip | #896744 |
| skin_hi | #a7b7a2 |
| skin_light | #92a78c |
| skin_base | #7e9377 |
| skin_shade | #667d65 |
| skin_lip | #526355 |
| concrete_hi | #959493 |
| concrete_light | #878684 |
| concrete_base | #757472 |
| concrete_shade | #626160 |
| concrete_lip | #504f4e |
| grey_hi | #b0b0ae |
| grey_light | #9fa09d |
| grey_base | #8c8c8a |
| grey_shade | #777775 |
| grey_lip | #626361 |
| vital | #fb7570 |
| vital_core | #edd9d5 |
| scratch | #c9cbcc |

## Mockups

`extras/mockups/` shows the kit in use, built only from this pack's sprites (9-slices stretched with the
margins above; the city, the street, the safehouse wall, the zombies, the cars and the survivor are context and
are not part of the kit):

- `main_menu.png` (1280 x 720, @1x): title plank, menu on a taped steel panel, settings buttons, day counter, a notice
- `mobile_hud_landscape.png` (844 x 390 pt at @2x): heart monitor, stamina, infection dial, alert, ammo, joystick, hotbar
- `mobile_hud_portrait.png` (390 x 844 pt at @2x): monitor, infection bar, counters, ammo pips, hotbar, d-pad, A/B/X/Y, tab bar
- `inventory_shop.png` (1280 x 720, @1x): tabs, rarity slots, tooltip, item note, the trader's shop
- `radio_map.png` (1280 x 720, @1x): condition (monitor, infection, bars, status), survivor map with pins, radio
