# Meshing guide

How to place GMGG parts so they mesh. Notation:

- `m`: module as entered (for English input, m = 25.4 / diametral pitch, in mm)
- `z`: number of teeth
- `β`: helix angle
- `mt`: transverse module, equal to `m` in the radial system and `m / cos β` in the normal system
- `rp`: pitch radius, `mt × z / 2`

Every GMGG gear is built around the Z axis with a tooth centred on the +X axis at Z = 0. Rotations below are about the gear's own axis.

## Rules for every mating pair

- **Same tooth size:** same module (or diametral pitch) and the same pressure angle.
- **Same helix settings:** for helical parts, the same helical system (radial or normal) and the same helix angle.
- **Same backlash:** give both parts the same **Backlash allowance**. Each part is thinned by half of it, so the pair ends up with exactly that much play.

## External spur or helical pair

- **Centre distance:** `a = (z1 + z2) × mt / 2`
- **Placement:** keep gear 1 at the origin. Put gear 2's centre at `(a, 0)` and rotate it by `180° + 180° / z2`, so that one of its tooth spaces faces gear 1's tooth.
- **Helical hands:** the two gears need opposite hands, so turn **Clockwise (left-hand)** on for exactly one of them.
- **Profile shift:** with X1 + X2 = 0 the centre distance above still holds. Any other sum changes the working centre distance. Solve `inv αw = 2 (X1 + X2) tan αn / (z1 + z2) + inv αt` for αw, then use `a = (z1 + z2) mt cos αt / (2 cos αw)`. Here `αn` is the pressure angle you entered, `αt` the transverse one (equal for spur and radial-system gears), and `inv x = tan x − x`.

## Internal gear with a spur or helical pinion

- **Centre distance:** `a = (z_ring − z_pinion) × mt / 2`
- **Placement:** put the pinion's centre at `(a, 0)`.
  - **Standard form:** the ring has a tooth space on +X, so the pinion meshes as placed.
  - **Non-standard form:** the ring has a tooth on +X, so rotate the pinion by `180° / z_pinion`.
- **Helical hands:** the ring and pinion use the same hand.
- **Rotation:** both gears turn in the same direction, with ratio `z_ring / z_pinion`.
- **Tooth-count difference:** keep `z_ring − z_pinion` at about 10–12 or more at 20° pressure angle, and more at 14.5°. Smaller differences risk the ring's tooth tips hitting the pinion teeth (trimming interference). The non-standard form is GF's answer for those cases.

### Standard vs non-standard internal form

| | Standard | Non-standard |
|---|---|---|
| Tooth shape | Concave involute flanks; each space is the shape of an external tooth | Convex external-style teeth pointing inward |
| Meshing | True involute contact, constant ratio | Approximate; flanks are not conjugate |
| Clearance | 0.25 × m at tip and root | As in GF |
| Use when | Almost always | The pinion has nearly as many teeth as the ring, or you need to match a GF design |

The standard form's tooth tips sit at `rp − m` but never inside the base circle. For small rings, about 33 teeth or fewer at 20°, the tips are cut back to the base circle so the flanks stay involute. The feature info says when this happens.

## Rack and pinion

- **Rack geometry:** the rack's pitch line is Y = 0, teeth point +Y, and the first tooth starts at X = 0.
- **Pinion centre:** put it at `(x, rp)`, where `x = (k + ½) × p + p/4 + 1.25 × m × tan αt` places it over the space between rack teeth `k` and `k + 1`. Here `p = π × mt` and `αt` is the transverse pressure angle (`α` in the radial system).
- **Pinion rotation:** rotate the pinion by −90° so one of its teeth points down into that space.
- **Helical racks:** a default helical rack meshes with a default (right-hand) helical pinion sitting above it. If you flip the pinion's hand, tick **Flip helix direction** on the rack.

## Bevel gears

GMGG makes one bevel gear per feature. Each gear sits with its flat back face on the Top plane, centred on the origin, and the cone narrows towards +Z. A tooth is centred on +X. The feature info shows where the cone's apex is ("Apex at Z = …").

- **Angles:** the bevel (pitch cone) angles of two meshing gears add up to the shaft angle Σ.
  - **90° shafts:** `δ1 = atan(z1 / z2)` and `δ2 = 90° − δ1`. Equal tooth counts give 45° miter gears.
  - **Any shaft angle:** `tan δ1 = sin Σ / (z2 / z1 + cos Σ)` and `δ2 = Σ − δ1`.
- **Matching settings:** use the same module, pressure angle, face-width ratio and backlash on both gears. Their cone distances and face widths then match.
- **Spiral teeth:** use the same spiral (helix) angle on both gears with opposite **Clockwise** settings. For a double spiral, tick **Double helical** on both.

**Placing the second gear.** Keep gear 1 where it is. Create gear 2 the same way, then add a Transform feature for gear 2 with these three steps:
1. **Phase:** rotate it about the Z axis by `180° + 180° / z2`, so a tooth space faces gear 1's tooth.
2. **Join the apexes:** move it up by `(apex height of gear 1) − (apex height of gear 2)`, taking both values from the feature info. The two cone apexes now coincide.
3. **Tilt:** rotate it by `Σ` about a line through the shared apex parallel to the Y axis, in the direction that swings gear 2's back face towards +X. In right-hand-rule terms that is `−Σ` about +Y. For 90° shafts gear 2 ends up lying on its side, back face towards +X, resting on gear 1's teeth.

## Hypoid gear pairs

A hypoid pair is a ring gear and a pinion whose axes are at 90° but miss each other by the **Axis offset**. GMGG creates both already in mesh.

- **Where things are:** the ring's axis is Z and its back face is on the Top plane. The pinion's axis runs along X at the height "Pinion axis at Z" from the feature info, and at Y = −offset (left-hand pinion) or Y = +offset (right-hand pinion).
- **They are a matched set:** the pinion's teeth are the shape the ring's teeth sweep out, so they fit only the ring made with the same settings. If you make them in two features (**Ring only** and **Pinion only**), give both exactly the same values.
- **Spiral angles:** you set the ring's. The pinion's is larger, by more the bigger the offset. With no offset they are equal.
- **Pinion size:** the pinion grows with the offset, so its diameter is not `m × z`. The ratio is still exactly `z_ring / z_pinion`.
- **Choosing an offset:** 10–15% of the ring's pitch diameter is a good start. GMGG allows up to 25%, or less when the teeth would no longer work, and the error then gives the limit. More offset means more sliding and friction.
- **Offset side:** each hand of pinion works on one side only. Turn **Left-hand pinion** on or off to move the pinion to the other side.
- **Turning them:** both gears turn the same way about +X and +Z. When the pinion turns by `θ`, the ring turns by `θ × z_pinion / z_ring`.

## Worm drives

Created already in mesh:

- **Worm drives:** the worm is placed at centre distance `a = rp_wheel + r_worm`, where `r_worm` is the worm drive radius plus 1.25 × m. It runs along X at the wheel's mid-height.
  - **Helical wheel:** turned so a tooth space faces the worm thread.
  - **Hobbed wheel:** cut by the worm itself in its final position, so it always matches.

Moving one part on its own breaks the mesh. Move both together, or use the **Location** mate connector, which moves every part of the feature at once.

## Timing belt pulleys

Notation: `p` belt pitch (2, 3 or 5 mm), `z` number of pulley teeth, `PLD` pitch line differential (0.254, 0.381 and 0.5715 mm for GT2 2, 3 and 5 mm).

- **Pitch diameter:** `D = z × p / π`. This is where the belt's tension cords run, so it sets the speed ratio: `z_driven / z_driver`.
- **Outside diameter:** `D − 2 × PLD`. The belt's backing rests on it.
- **Placement:** the feature info gives "Belt centre at Z". Line up that height on both pulleys of a drive.
- **Belt length for a centre distance C:** `L ≈ 2C + π (D1 + D2) / 2 + (D1 − D2)² / (4C)`. Belts come in whole numbers of teeth, so round `L / p` to a whole number and solve back for C.
- **Same-size pulleys:** `L = 2C + z × p`, so C = (belt teeth − z) × p / 2 exactly.
- **Groove clearance:** start at 0 and add 0.05–0.1 mm only if the belt has to be forced into the grooves.

## Radial vs normal helical system

Both describe the same slanted tooth; they differ in which plane the module and pressure angle you enter apply to.

- **Radial (transverse):** the values apply in the plane perpendicular to the gear axis.
  - The pitch diameter stays `m × z`, like a spur gear, so you can swap spur gears for helical ones without changing centre distances.
  - The true tooth (normal module `m × cos β`) is smaller than entered. That size is usually non-standard, so cutting it would need special tools.
- **Normal:** the values apply perpendicular to the tooth, the way hobs and most catalogue gears are specified.
  - The tooth has the strength of a spur tooth of module `m`.
  - The gear grows: pitch diameter is `m × z / cos β`, and the transverse pressure angle is `atan(tan α / cos β)`.

Example with m = 2, z = 20, α = 20°, β = 20°:

| | Radial | Normal |
|---|---|---|
| Pitch diameter | 40.00 mm | 42.57 mm |
| Transverse module | 2.000 | 2.128 |
| Normal module | 1.879 | 2.000 |
| Transverse pressure angle | 20° | 21.17° |

**Which to use:** radial suits 3D printing or replacing spur gears in an existing layout. Normal suits machined gears, or meshing with a bought gear (check its datasheet).

## Backlash for 3D printing

At zero backlash the theoretical teeth touch on both flanks, and printed parts usually bind.

- **Starting point:** 0.1–0.3 mm for FDM prints, then adjust for your printer and material.
- **Size check:** for a pinion of pitch radius `rp`, a backlash `j` gives about `j / rp` radians of free rotation.
