# Changelog

All notable changes to GearMaster Gear Generator (GMGG) are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and GMGG uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html). Each release has a matching published version of the [Onshape document](https://cad.onshape.com/documents/1154a106e8a4327509bb5077) and a GitHub release, both named after the version number (for example `v1.0.0`).

What the version numbers mean for GMGG:

- **Major** (2.0.0): gears made with an earlier version may change or fail to regenerate after updating, for example because a parameter was renamed or removed, or the same inputs now give different geometry.
- **Minor** (1.1.0): new gear types or options. Existing gears regenerate unchanged.
- **Patch** (1.0.1): bug fixes and documentation only.

## [Unreleased]

## [1.1.0] - 2026-12-23

Two new gear types: hypoid ring and pinion pairs, and GT2 timing belt pulleys. It also adds clear limits and error messages for every gear type. Gears that built correctly with v1.0.0 regenerate unchanged. Published on Onshape as version **v1.1.0**.

### Added

- **Hypoid gear pair** gear type: a ring gear and pinion (crown wheel and pinion) in mesh, with an adjustable **Axis offset**. An offset of 0 gives a spiral bevel pair. The pinion's teeth are worked out from the ring's, so the ratio stays constant at any offset. Options: ring spiral angle, left- or right-hand pinion, ring and pinion bores, and creating both parts or only one. If the offset is too large, the error gives the largest one that works.
- **Timing belt pulley** gear type for GT2 belts with 2 mm, 3 mm or 5 mm pitch (2GT, 3GT, 5GT). Options: toothed width, flanges on both sides, the bottom or the top, a hub on top with an optional radial set screw hole, a centre bore, and a groove clearance for printed pulleys. The feature info gives the pitch diameter, outside diameter and belt centre height.
- **Clear limits and error messages for every gear type.** Designs are checked before they are built. An error now says what is wrong, highlights the setting and gives the largest (or smallest) value that works, or the combination of changes when one is not enough. The feature info shows the limits for the current settings, and the dialog tooltips show the allowed ranges.

### Fixed

- **Bevel gears that failed for no visible reason**, with "Boolean operation failed", for example module 3 mm with a 30° pressure angle. The tooth spaces ran exactly through the inner edge of the blank, so rounding decided whether the cut worked. GMGG now retries with that edge 0.1 × module lower, which leaves the teeth unchanged.
- Other cuts and joins that Onshape refuses are retried one tooth at a time before GMGG gives up.
- Settings that used to give crossed, vanishing or paper-thin teeth now stop with a message: very large backlash, extreme helix angles in the Normal system, bevel spiral angles above 75°, and very thin worm cores.
- "Teeth overlap at the root circle; reduce the profile shift" no longer appears for problems that have nothing to do with profile shift.

### Documentation

- README: new section on limits and messages.
- `docs/GMGG-Instructions.pdf`: new pages for hypoid pairs and timing belt pulleys, and an updated overview and last page.
- `docs/meshing.md`: new sections on hypoid pairs (placement, choosing an offset, matching settings) and timing belt pulleys (pitch diameter, belt length).
- README: fixed the link to the instructions PDF.

### Known limitations

- Hypoid pairs have 90° shafts only, and the pinion is made without a shaft. The teeth touch along their full length, without the slight crowning of real axle gears, so leave some backlash.
- Hypoid pairs with nearly equal tooth counts, little spiral and a wide face can lose the shape of the pinion's teeth. GMGG then says so; ratios of 2:1 and up are not affected in normal use.
- Pulley grooves follow the belt's tooth shape, because Gates does not publish the GT2 pulley groove. Use **Groove clearance** if a printed pulley grips the belt too tightly.

## [1.0.0] - 2026-12-15

First public release, published on Onshape as version **v1.0.0**.

GMGG is a FeatureScript port of the [GF Gear Generator](https://github.com/CenturySturgeon/GF-Gear-Generator) add-in for Autodesk Fusion by CenturySturgeon. All 11 GF commands are covered by one custom feature, **GearMaster Gear Generator**, with a **Gear type** selector.

### Gear types

- **Spur gear:** profile shift from −1 to 1.
- **Helical gear:** single or double helical (herringbone), radial or normal system, left or right hand, profile shift.
- **Internal gear:** standard (involute tooth spaces) or non-standard (GF's convex teeth), spur or helical, single or double helical.
- **Rack:** straight, helical or double helical.
- **Bevel gear:** straight, spiral or double spiral teeth.
- **Worm drive:** worm with a helical wheel or a hobbed wheel.

### Options for every gear type

- Tooth size as metric module or English diametral pitch.
- Pressure angle from 14.5° to 30°.
- **Fast compute** for quick previews with fewer points and loft sections.
- **Spec text** shown as feature info, with an optional label sketch.

### Added (compared with GF Gear Generator)

- **Backlash allowance** for every gear type. Each part is thinned by half the value at the pitch circle, so two mating parts with the same value give that total backlash.
- **Clearance on standard internal gears** of 0.25 × module at tip and root. Tooth tips are kept outside the base circle so the flanks stay involute.
- **Optional centre bore** on spur, helical and bevel gears and worm wheels. A bore that is too large is clamped to root diameter − 2 × module, with a warning.
- **Double helical racks** (herringbone), and racks from 1 to 1000 teeth.
- **Spiral bevel teeth**, single or double spiral, with a constant spiral angle.
- **Placement on a mate connector** for every gear type. Worm drives are created already in mesh.
- **Named parts**, so each part appears in the parts list with its type, tooth count and module (for example "Spur gear z20 m=2mm").
- **Toolbar icon and tooltip image** (the GMGG logo).

### Changed (compared with GF Gear Generator)

- **Bevel gears** are made one per feature from a pitch cone angle (2° to 88°) instead of as a pair, so any shaft angle works. Each gear sits with its flat back face on the Top plane, centred on the origin, with the cone narrowing towards +Z. The feature info gives the cone apex height for pairing two gears.

### Documentation

- README with a quick start, conventions and testing status.
- `docs/meshing.md`: centre distances, phasing, bevel pairing, radial vs normal systems, and the two internal gear forms.
- `docs/GMGG Instructions.pdf`: illustrated guide to every gear type, also the Instructions tab of the Onshape document.
- **Examples** folder in the Onshape document, with a Part Studio for each gear type.
- Contributing guide, code of conduct, and issue templates.

### Known limitations

- Gears with few teeth are not undercut the way a cutting tool would undercut them, because the root trochoid is not modelled. GMGG shows a note when this applies; a positive profile shift avoids it.
- Bevel teeth use Tredgold's back-cone approximation, not true spherical involutes.
- Worms are single-start, with a straight-sided (ZA) axial profile.
- Non-standard internal gears are not conjugate to their pinion. Prefer the standard form unless you need the convex teeth.
- Helical and spiral teeth are built by lofting through rotated sections. Turn off **Fast compute** for final geometry.

### Notes

- Onshape document versions V1 to V4 were development snapshots made before this release. Use v1.0.0 or later.

[Unreleased]: https://github.com/GitMasterLOL/GearMaster/compare/v1.1.0...HEAD
[1.1.0]: https://github.com/GitMasterLOL/GearMaster/releases/tag/v1.1.0
[1.0.0]: https://github.com/GitMasterLOL/GearMaster/releases/tag/v1.0.0