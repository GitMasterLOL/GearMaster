# Changelog

All notable changes to GearMaster Gear Generator (GMGG) are listed here. Each release corresponds to an Onshape document version.

## [Unreleased]

## [1.0.0] - 2026-12-15

Onshape version: **v1.0.0** (published FeatureScript).

First release. A FeatureScript port of the GF Gear Generator for Autodesk Fusion, covering all 11 of its commands:
spur, profile-shifted spur, simple and double helical, profile-shifted helical, standard and non-standard internal
(spur and helical), straight and helical racks, bevel gears, and worm drives with helical or hobbed wheels.

### Added (compared with GF)
- **Backlash allowance** for every gear type. Each part is thinned by half the value at the pitch circle.
- **Clearance on standard internal gears:** 0.25 × module at tip and root. Tooth tips are kept outside the base circle so the flanks stay involute.
- **Racks** accept 1–1000 teeth and can be double helical (herringbone).
- **Optional centre bore**, clamped to root diameter − 2 × module with a warning.
- **Bevel gears** are made one per feature from a bevel (pitch cone) angle, so any shaft angle works, not only 90°. Each sits with its back face on the Top plane.
- **Spiral bevel teeth**, single or double (herringbone), with a constant spiral angle.
- **Placement** on a mate connector. Worm drives are created already in mesh.
- **Named parts**; the spec text is shown as feature info, with an optional label sketch.
- **Toolbar icon and tooltip image** (GMGG logo), an illustrated instructions PDF, and an Examples folder in the Onshape document.
