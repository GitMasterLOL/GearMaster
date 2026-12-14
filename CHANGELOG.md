# Changelog

All notable changes to GearMaster Gear Generator (GMGG) are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and GMGG uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html). Each release has a matching published version of the [Onshape document](https://cad.onshape.com/documents/1154a106e8a4327509bb5077) and a GitHub release, both named after the version number (for example `v1.0.0`).

What the version numbers mean for GMGG:

- **Major** (2.0.0): gears made with an earlier version may change or fail to regenerate after updating, for example because a parameter was renamed or removed, or the same inputs now give different geometry.
- **Minor** (1.1.0): new gear types or options. Existing gears regenerate unchanged.
- **Patch** (1.0.1): bug fixes and documentation only.

## [Unreleased]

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

[Unreleased]: https://github.com/GitMasterLOL/GearMaster/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/GitMasterLOL/GearMaster/releases/tag/v1.0.0