# GearMaster Gear Generator (GMGG) for Onshape

<img src="assets/GMGG%20logo.svg" alt="GMGG logo" width="160">

GearMaster Gear Generator (GMGG) is an Onshape custom feature (FeatureScript) that generates involute gears directly in a Part Studio. It covers spur, helical, double helical, profile-shifted, internal, rack, bevel and worm gears, hypoid ring and pinion pairs, and GT2 timing belt pulleys. Each is one fully parametric feature that updates when you edit it.

GMGG is derived from the [GF Gear Generator](https://github.com/CenturySturgeon/GF-Gear-Generator) add-in for Autodesk Fusion by CenturySturgeon, and covers every gear type that add-in offers. It is an independent project and is not affiliated with or endorsed by the GF Gear Generator authors.

**Onshape document:** <https://cad.onshape.com/documents/1154a106e8a4327509bb5077/w/2bc1a8559a9c343cbfafe5a7/e/de5ce1d97fdc296bd0a099ef>

## Gear types

| Gear type | Options |
|---|---|
| Spur gear | Profile shift X (−1 to 1), centre bore |
| Helical gear | Single or double helical, radial or normal system, left/right hand, profile shift, centre bore |
| Internal gear | Standard (involute tooth spaces) or non-standard (convex teeth), spur or helical, single or double helical |
| Rack | Straight, helical or double helical, 1–1000 teeth, rack thickness and backing height |
| Bevel gear | One gear per feature, any bevel (pitch cone) angle from 2° to 88°, straight, spiral or double spiral teeth, centre bore |
| Worm drive | Worm plus helical wheel or hobbed wheel, placed in mesh, left/right hand |
| Hypoid gear pair | Ring gear and pinion (crown wheel and pinion) placed in mesh, adjustable axis offset from 0 to a quarter of the ring diameter, ring spiral angle 0–45°, left/right-hand pinion, bores, both parts or one |
| Timing belt pulley | GT2 2 mm, 3 mm or 5 mm belts, flanges (none, both, top or bottom), hub on top with optional set screw hole, centre bore, groove clearance |

All gear types share these options (pulleys use the belt profile instead of tooth size and pressure angle, and groove clearance instead of backlash):
- **Tooth size:** Metric module or English diametral pitch.
- **Pressure angle:** 14.5°–30°.
- **Backlash allowance:** thins the teeth so printed gears don't bind.
- **Fast compute:** fewer points and loft sections, for quick previews.
- **Placement:** on any mate connector.
- **Spec text:** shown as feature info, and optionally as a label sketch.

## Quick start

**Option A: add it from the public document**

1. In any Part Studio, click **Add custom features** (the `+` icon on the feature toolbar).
2. Paste the [Onshape document link](https://cad.onshape.com/documents/1154a106e8a4327509bb5077/w/2bc1a8559a9c343cbfafe5a7/e/de5ce1d97fdc296bd0a099ef) into the search box, or search for "GearMaster".
3. Select **GearMaster Gear Generator** from the published version **v1.1.0**. It now appears on your toolbar, and each gear you add shows up as "GMGG" in the feature list.

When a newer version is published, Onshape highlights the link icon next to your GMGG features; click it to update.

**Option B: use the source**

1. In your own document, create a **Feature Studio** tab.
2. Replace its contents with [`src/GMGG.fs`](src/GMGG.fs) and click **Commit**. If Onshape reports a version error, keep the first two lines of your new Feature Studio and paste the rest below them.
3. In a Part Studio of the same document, **GearMaster Gear Generator** appears on the custom features menu.

## Conventions

- **Gear axis:** gears are built around the Z axis, starting at Z = 0. Use **Location (mate connector)** to place them anywhere else.
- **Helix hand:** a helical gear with **Clockwise (left-hand)** off is right-hand. External helical pairs and spiral bevel pairs need opposite hands. Internal gears and racks use the same setting as the pinion they mesh with.
- **Racks:** the pitch line lies on Y = 0 with teeth pointing +Y, so a mating gear's centre sits at Y = pitch radius.
- **Bevel gears:** the flat back face sits on the Top plane, centred on the origin, and the cone narrows towards +Z, with a tooth centred on +X. The feature info shows the cone apex height ("Apex at Z"), which you need when pairing two bevel gears.
- **Worm drives:** the wheel sits on Z, and the worm runs along X at the correct centre distance and at mid-height of the wheel.
- **Hypoid pairs:** the ring gear sits on Z with its back face on the Top plane, teeth up. The pinion's axis runs along X, at Y = −offset for a left-hand pinion and Y = +offset for a right-hand one, at the height given in the feature info ("Pinion axis at Z"). The module is the ring's, at its outer edge.
- **Backlash:** each part's teeth lose half the allowance at the pitch circle. Give both mating parts the same value to get that total backlash.
- **Timing belt pulleys:** stacked up from Z = 0 as bottom flange, toothed section, top flange, hub. A groove is centred on +X, and the set screw hole points along +X. The feature info gives the pitch diameter, the outside diameter and the belt centre height ("Belt centre at Z").

The illustrated user guide is [docs/GMGG-Instructions.pdf](docs/GMGG-Instructions.pdf); it is also the Instructions tab of the Onshape document.

See [docs/meshing.md](docs/meshing.md) for centre distances, phasing, pairing bevel gears, and the difference between the radial and normal systems and the two internal gear forms.

## Limits and messages

GMGG checks a design before it builds it. If something can't work, the error says what is wrong, highlights the setting and gives the value that does work, for example:

> The backlash allowance would leave almost nothing of the teeth. To fix it with the other settings unchanged: backlash allowance up to 2.34 mm.

When a gear does build, the feature info ends with **Limits with these settings**: how far you can still go with that gear. These depend on each other, so they change as you edit. The fixed ranges are:

| Setting | Range | What usually limits it sooner |
|---|---|---|
| Module / diametral pitch | 0.05–200 mm / 0.1–600 | |
| Number of teeth | 6–250 (racks 1–1000, hypoid pinion 5–100, hypoid ring 12–250) | GT2 5 mm pulleys need 7 or more |
| Pressure angle | 14.5°–30° | Large angles close the gaps between the teeth and make them pointed, mostly on worms and hypoid pairs with a large offset |
| Backlash allowance | 0–10 mm | About 1–2.5 × module, less at large pressure angles |
| Profile shift X | −1 to 1 | Pointed teeth on small tooth counts |
| Helix angle | 0°–89° (bevel 0°–75°, hypoid ring 0°–45°) | The teeth may not twist around the gear too many times, so tall gears with few teeth allow less |
| Face width / cone distance | 0.1–0.5 | |
| Worm | Core radius at least 0.1 × module, at most 400 turns | |
| Hypoid axis offset | 0 to a quarter of the ring diameter | A large pressure or spiral angle |
| Groove clearance (pulleys) | 0–1 mm | Neighbouring grooves meet: often at 0.05–0.4 mm |
| Bores | Reduced automatically, with a warning, so that a rim stays under the teeth | |

If Onshape itself refuses to build a gear that is within these limits, GMGG retries it in a different way. If that fails too, it says so and suggests what to change; please [report](../../issues) such cases.

## Testing status

The table shows which gear types have been regenerated in Onshape. The **Examples** folder of the Onshape document has Part Studios for each type. Please [report problems](../../issues) with the error text from the feature dialog.

| Gear type | Regenerates in Onshape |
|---|---|
| Spur gear (incl. bore) | ✅ tested |
| Helical / double helical | ✅ tested |
| Internal (standard / non-standard, spur / helical) | ✅ tested |
| Rack (straight / helical / double helical) | ✅ tested |
| Bevel gear (straight, spiral, double spiral) | ✅ tested |
| Worm drive (helical / hobbed) | ✅ tested |
| Hypoid gear pair | ⏳ not yet tested |
| Timing belt pulley (GT2 2 / 3 / 5 mm) | ✅ tested |

## Known limitations

- **Undercut:** gears with few teeth are not undercut the way a cutting tool would undercut them, because the root trochoid isn't modelled. GMGG shows a note when this applies; a positive profile shift avoids it.
- **Bevel tooth form:** bevel teeth use Tredgold's back-cone approximation, not true spherical involutes. Spiral teeth sweep that profile along a logarithmic spiral with a constant spiral angle; industrially cut spiral bevels have slightly different tooth surfaces. Both are fine for printing and light duty.
- **Worm form:** worms are single-start, with a straight-sided (ZA) axial profile.
- **Non-standard internal gears:** they reproduce GF's convex-tooth form, which reduces trimming interference when the pinion has nearly as many teeth as the ring. Its flanks are not conjugate to the pinion, so prefer the standard form unless you need it.
- **Hypoid pairs:** 90° shafts only. The teeth touch along their full length, without the slight crowning that real axle gears get to tolerate misalignment, so leave some backlash. The pinion is made without a shaft. Ratios of 2:1 and up work best; with nearly equal tooth counts, use a ring spiral angle near 30°.
- **Pulley grooves:** Gates does not publish the GT2 pulley groove. GMGG cuts the belt tooth itself (arc dimensions from the belt makers' tables), with the pulley's tooth tips rounded by the belt's root fillet, as most printable GT2 pulleys do. Use **Groove clearance** if a printed pulley grips the belt too tightly.
- **Helical accuracy:** helical and spiral teeth are built by lofting through rotated sections. Turn off **Fast compute** for final geometry.

## Credits

GMGG is based on the [GF Gear Generator](https://github.com/CenturySturgeon/GF-Gear-Generator) for Autodesk Fusion, © 2022 CenturySturgeon, used under the BSD 3-Clause License. Its author also runs [STLGears.com](https://www.stlgears.com).

## Contributing

Bug reports, test results and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) and our [Code of Conduct](CODE_OF_CONDUCT.md).

## License

BSD 3-Clause. See [LICENSE](LICENSE). Copyright © 2026 GitMasterLoL; portions © 2022 CenturySturgeon (the GF Gear Generator, from which GMGG is derived).

The documentation and images in this repository (`docs/` and `assets/`) are available under the same BSD 3-Clause terms. You can use, change and share GMGG, including commercially, without asking permission, as long as you keep the copyright notice and license text.
