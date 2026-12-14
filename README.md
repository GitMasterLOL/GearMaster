# GearMaster Gear Generator (GMGG) for Onshape

<img src="assets/GMGG%20logo.svg" alt="GMGG logo" width="160">

GearMaster Gear Generator (GMGG) is an Onshape custom feature (FeatureScript) that generates involute gears directly in a Part Studio. It covers spur, helical, double helical, profile-shifted, internal, rack, bevel and worm gears. Each is one fully parametric feature that updates when you edit it.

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

All types share these options:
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
3. Select **GearMaster Gear Generator** from the published version **v1.0.0**. It now appears on your toolbar, and each gear you add shows up as "GMGG" in the feature list.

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
- **Backlash:** each part's teeth lose half the allowance at the pitch circle. Give both mating parts the same value to get that total backlash.

The illustrated user guide is [docs/GMGG Instructions.pdf](docs/GMGG%20Instructions.pdf); it is also the Instructions tab of the Onshape document.

See [docs/meshing.md](docs/meshing.md) for centre distances, phasing, pairing bevel gears, and the difference between the radial and normal systems and the two internal gear forms.

## Testing status

Every gear type has been regenerated in Onshape. The **Examples** folder of the Onshape document has Part Studios for each type. Please [report problems](../../issues) with the error text from the feature dialog.

| Gear type | Regenerates in Onshape |
|---|---|
| Spur gear (incl. bore) | ✅ tested |
| Helical / double helical | ✅ tested |
| Internal (standard / non-standard, spur / helical) | ✅ tested |
| Rack (straight / helical / double helical) | ✅ tested |
| Bevel gear (straight, spiral, double spiral) | ✅ tested |
| Worm drive (helical / hobbed) | ✅ tested |

## Known limitations

- **Undercut:** gears with few teeth are not undercut the way a cutting tool would undercut them, because the root trochoid isn't modelled. GMGG shows a note when this applies; a positive profile shift avoids it.
- **Bevel tooth form:** bevel teeth use Tredgold's back-cone approximation, not true spherical involutes. Spiral teeth sweep that profile along a logarithmic spiral with a constant spiral angle; industrially cut spiral bevels have slightly different tooth surfaces. Both are fine for printing and light duty.
- **Worm form:** worms are single-start, with a straight-sided (ZA) axial profile.
- **Non-standard internal gears:** they reproduce GF's convex-tooth form, which reduces trimming interference when the pinion has nearly as many teeth as the ring. Its flanks are not conjugate to the pinion, so prefer the standard form unless you need it.
- **Helical accuracy:** helical and spiral teeth are built by lofting through rotated sections. Turn off **Fast compute** for final geometry.

## Credits

GMGG is based on the [GF Gear Generator](https://github.com/CenturySturgeon/GF-Gear-Generator) for Autodesk Fusion, © 2022 CenturySturgeon, used under the BSD 3-Clause License. Its author also runs [STLGears.com](https://www.stlgears.com).

## Contributing

Bug reports, test results and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) and our [Code of Conduct](CODE_OF_CONDUCT.md).

## License

BSD 3-Clause. See [LICENSE](LICENSE). Copyright © 2026 GitMasterLoL; portions © 2022 CenturySturgeon (the GF Gear Generator, from which GMGG is derived).

The documentation and images in this repository (`docs/` and `assets/`) are available under the same BSD 3-Clause terms. You can use, change and share GMGG, including commercially, without asking permission, as long as you keep the copyright notice and license text.
