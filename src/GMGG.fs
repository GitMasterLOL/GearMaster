FeatureScript 2384;
import(path : "onshape/std/common.fs", version : "2384.0");
ICON::import(path : "8005a6a3426650861e92b560", version : "7e80c5c3666769f6d072ae37");

/*
 * GearMaster Gear Generator (GMGG) for Onshape
 * ==============================================
 * Copyright (c) 2026, GitMasterLoL
 * https://github.com/GitMasterLoL/GearMaster
 *
 * GearMaster Gear Generator (GMGG) is a FeatureScript port of, and derived from, the GF Gear Generator
 * add-in for Autodesk Fusion (https://github.com/CenturySturgeon/GF-Gear-Generator),
 *   Copyright (c) 2022, CenturySturgeon. All rights reserved.
 * GMGG is an independent project. It is not affiliated with, or endorsed by,
 * the authors of the GF Gear Generator.
 *
 * Both works are distributed under the BSD 3-Clause License:
 *
 * Redistribution and use in source and binary forms, with or without
 * modification, are permitted provided that the following conditions are met:
 *
 * 1. Redistributions of source code must retain the above copyright notice, this
 *    list of conditions and the following disclaimer.
 *
 * 2. Redistributions in binary form must reproduce the above copyright notice,
 *    this list of conditions and the following disclaimer in the documentation
 *    and/or other materials provided with the distribution.
 *
 * 3. Neither the name of the copyright holder nor the names of its
 *    contributors may be used to endorse or promote products derived from
 *    this software without specific prior written permission.
 *
 * THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
 * AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
 * IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
 * DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
 * FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
 * DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
 * SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
 * CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
 * OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
 * OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
 *
 * ---------------------------------------------------------------------------
 * One feature covers every command of the original add-in:
 *   GF command                                   -> Gear type / options here
 *   Spur Gear                                    -> Spur gear
 *   Profile Shifted Spur Gear                    -> Spur gear, Profile shift X != 0
 *   Simple/Double Helical Gear                   -> Helical gear (+ Double helical)
 *   Profile Shifted Helical Gear                 -> Helical gear, Profile shift X != 0
 *   Internal Spur Gear                           -> Internal gear, Standard form
 *   Non-Standard Internal Spur Gear              -> Internal gear, Non-standard form
 *   Simple/Double Internal Helical Gear          -> Internal gear, Standard form, Helical
 *   Simple/Double Non-Std Internal Helical Gear  -> Internal gear, Non-standard form, Helical
 *   Straight/Helical Gear Rack                   -> Rack (Straight / Helical, optional double helical)
 *   90 deg Bevel Gears                           -> Bevel gear (one per feature, any cone angle, optional spiral/double)
 *   Worm Gear Drive (Helical / Hobbed Straight)  -> Worm drive (Helical / Hobbed)
 * Shared options: Metric (module) or English (diametral pitch), pressure angle
 * 14.5-30 deg, Radial or Normal helical system, clockwise (left-hand) twist,
 * Fast compute, and the spec text as feature info / optional label sketch.
 * Additions over GF: backlash allowance, clearance on standard internal gears,
 * placement on a mate connector, optional centre bore, named parts, meshed
 * placement of worm drives, single bevel gears with any pitch cone angle.
 *
 * Conventions: gears are built around the Z axis starting at Z = 0.
 * Default (not clockwise) helical gears are right-hand. External helical pairs
 * need opposite hands; internal pairs and racks use the same setting as the pinion.
 * Racks have their pitch line on Y = 0 with teeth pointing +Y (a mating gear's
 * centre sits at Y = pitch radius).
 */

// ------------------------------------------------------------------ enums

export enum GMGGGearType
{
    annotation { "Name" : "Spur gear" }
    SPUR,
    annotation { "Name" : "Helical gear" }
    HELICAL,
    annotation { "Name" : "Internal gear" }
    INTERNAL,
    annotation { "Name" : "Rack" }
    RACK,
    annotation { "Name" : "Bevel gear" }
    BEVEL,
    annotation { "Name" : "Worm drive" }
    WORM
}

export enum GMGGStandard
{
    annotation { "Name" : "Metric" }
    METRIC,
    annotation { "Name" : "English" }
    ENGLISH
}

export enum GMGGHelicalSystem
{
    annotation { "Name" : "Radial (transverse)" }
    RADIAL,
    annotation { "Name" : "Normal" }
    NORMAL
}

export enum GMGGInternalForm
{
    annotation { "Name" : "Standard" }
    STANDARD,
    annotation { "Name" : "Non-standard" }
    NONSTANDARD
}

export enum GMGGRackType
{
    annotation { "Name" : "Straight" }
    STRAIGHT,
    annotation { "Name" : "Helical" }
    HELICAL
}

export enum GMGGWormType
{
    annotation { "Name" : "Helical wheel" }
    HELICAL,
    annotation { "Name" : "Hobbed wheel" }
    HOBBED
}

export enum GMGGWormOutput
{
    annotation { "Name" : "Both" }
    BOTH,
    annotation { "Name" : "Worm only" }
    WORM,
    annotation { "Name" : "Wheel only" }
    WHEEL
}

// ------------------------------------------------------------------ bounds

const MODULE_BOUNDS = { (millimeter) : [0.05, 1, 200], (centimeter) : 0.1, (inch) : 0.04 } as LengthBoundSpec;
const DP_BOUNDS = { (unitless) : [0.1, 20, 600] } as RealBoundSpec;
const TEETH_BOUNDS = { (unitless) : [6, 17, 250] } as IntegerBoundSpec;
const CONE_BOUNDS = { (degree) : [2, 45, 88] } as AngleBoundSpec;
const PA_BOUNDS = { (degree) : [14.5, 20, 30] } as AngleBoundSpec;
const HELIX_BOUNDS = { (degree) : [0, 15, 89] } as AngleBoundSpec;
const X_BOUNDS = { (unitless) : [-1, 0, 1] } as RealBoundSpec;
const HEIGHT_BOUNDS = { (millimeter) : [0.01, 10, 1e5], (centimeter) : 1, (inch) : 0.5 } as LengthBoundSpec;
const THICK_BOUNDS = { (millimeter) : [0.01, 5, 1e5], (centimeter) : 0.5, (inch) : 0.25 } as LengthBoundSpec;
const WORM_LEN_BOUNDS = { (millimeter) : [0.1, 30, 1e5], (centimeter) : 3, (inch) : 1.25 } as LengthBoundSpec;
const BORE_BOUNDS = { (millimeter) : [0.01, 5, 1e5], (centimeter) : 0.5, (inch) : 0.25 } as LengthBoundSpec;
const FACE_RATIO_BOUNDS = { (unitless) : [0.1, 0.333, 0.5] } as RealBoundSpec;
const HOB_BOUNDS = { (unitless) : [1, 1, 8] } as IntegerBoundSpec;
const RACK_TEETH_BOUNDS = { (unitless) : [1, 10, 1000] } as IntegerBoundSpec;
const BACKLASH_BOUNDS = { (millimeter) : [0, 0, 10], (centimeter) : 0, (inch) : 0 } as LengthBoundSpec;

// ------------------------------------------------------------------ feature

annotation { "Feature Type Name" : "GearMaster Gear Generator",
        "Feature Name Template" : "GMGG",
        "Icon" : ICON::BLOB_DATA,
        "Description Image" : ICON::BLOB_DATA,
        "Feature Type Description" : "GMGG: spur, helical, double helical, profile-shifted, internal, rack, bevel (straight or spiral) and worm gears. Based on the GF Gear Generator for Fusion." }
export const gearMasterGearGenerator = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Gear type" }
        definition.gearType is GMGGGearType;

        annotation { "Name" : "Standard", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.standard is GMGGStandard;

        if (definition.standard == GMGGStandard.METRIC)
        {
            annotation { "Name" : "Module" }
            isLength(definition.module, MODULE_BOUNDS);
        }
        else
        {
            annotation { "Name" : "Diametral pitch (teeth per inch)" }
            isReal(definition.diametralPitch, DP_BOUNDS);
        }

        // ---- type selectors that other parameters depend on
        if (definition.gearType == GMGGGearType.INTERNAL)
        {
            annotation { "Name" : "Internal tooth form", "UIHint" : UIHint.HORIZONTAL_ENUM,
                        "Description" : "Standard: involute tooth spaces (true conjugate internal gear). Non-standard: convex external-style teeth, as in GF's non-standard internal gears." }
            definition.internalForm is GMGGInternalForm;

            annotation { "Name" : "Helical", "Default" : false }
            definition.internalHelical is boolean;
        }
        if (definition.gearType == GMGGGearType.RACK)
        {
            annotation { "Name" : "Rack type", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.rackType is GMGGRackType;
        }
        if (definition.gearType == GMGGGearType.BEVEL)
        {
            annotation { "Name" : "Helical (spiral) teeth", "Default" : false,
                        "Description" : "Curved teeth with a constant spiral angle along the face (logarithmic spiral on the pitch cone), the bevel equivalent of a helical gear." }
            definition.bevelHelical is boolean;
        }
        if (definition.gearType == GMGGGearType.WORM)
        {
            annotation { "Name" : "Worm wheel type", "UIHint" : UIHint.HORIZONTAL_ENUM,
                        "Description" : "Helical: involute helical wheel at the worm lead angle. Hobbed: wheel blank cut by the worm (throated, conforming teeth)." }
            definition.wormType is GMGGWormType;
        }

        // ---- teeth
        if (definition.gearType == GMGGGearType.RACK)
        {
            annotation { "Name" : "Number of rack teeth" }
            isInteger(definition.rackTeeth, RACK_TEETH_BOUNDS);
        }
        else
        {
            annotation { "Name" : "Number of teeth" }
            isInteger(definition.teeth, TEETH_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.BEVEL)
        {
            annotation { "Name" : "Bevel angle (pitch cone)",
                        "Description" : "Angle between the gear axis and its pitch cone. Two meshing gears' angles add up to the shaft angle; for 90 deg shafts use atan(teeth / mating teeth). 45 deg = miter gear." }
            isAngle(definition.coneAngle, CONE_BOUNDS);
        }

        annotation { "Name" : "Pressure angle" }
        isAngle(definition.pressureAngle, PA_BOUNDS);

        // ---- size
        if (definition.gearType == GMGGGearType.SPUR || definition.gearType == GMGGGearType.HELICAL ||
            definition.gearType == GMGGGearType.INTERNAL)
        {
            annotation { "Name" : "Gear height" }
            isLength(definition.height, HEIGHT_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.INTERNAL)
        {
            annotation { "Name" : "Radial thickness", "Description" : "Ring wall thickness outside the root circle of the internal teeth." }
            isLength(definition.radialThickness, THICK_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.RACK)
        {
            annotation { "Name" : "Rack thickness", "Description" : "Face width (extrusion along Z)." }
            isLength(definition.rackThickness, HEIGHT_BOUNDS);

            annotation { "Name" : "Rack height", "Description" : "Height of the solid backing below the tooth roots." }
            isLength(definition.rackHeight, THICK_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.WORM)
        {
            annotation { "Name" : "Worm length" }
            isLength(definition.wormLength, WORM_LEN_BOUNDS);

            annotation { "Name" : "Worm drive radius", "Description" : "Root (core) radius of the worm. Pitch radius = this + 1.25 x module." }
            isLength(definition.wormRadius, THICK_BOUNDS);

            annotation { "Name" : "Worm gear height", "Description" : "Face width of the worm wheel." }
            isLength(definition.wheelHeight, HEIGHT_BOUNDS);
        }

        // ---- profile shift
        if (definition.gearType == GMGGGearType.SPUR || definition.gearType == GMGGGearType.HELICAL)
        {
            annotation { "Name" : "Profile shift coefficient X" }
            isReal(definition.profileShift, X_BOUNDS);
        }

        // ---- helix
        if (definition.gearType == GMGGGearType.HELICAL ||
            (definition.gearType == GMGGGearType.INTERNAL && definition.internalHelical) ||
            (definition.gearType == GMGGGearType.RACK && definition.rackType == GMGGRackType.HELICAL))
        {
            annotation { "Name" : "Helical system", "UIHint" : UIHint.HORIZONTAL_ENUM,
                        "Description" : "Radial: keeps spur dimensions (module is transverse). Normal: module and pressure angle are in the normal plane (standard hob tools)." }
            definition.helicalSystem is GMGGHelicalSystem;
        }
        if (definition.gearType == GMGGGearType.HELICAL ||
            (definition.gearType == GMGGGearType.INTERNAL && definition.internalHelical) ||
            (definition.gearType == GMGGGearType.RACK && definition.rackType == GMGGRackType.HELICAL) ||
            (definition.gearType == GMGGGearType.BEVEL && definition.bevelHelical))
        {
            annotation { "Name" : "Helix angle", "Description" : "For bevel gears: the spiral angle on the pitch cone." }
            isAngle(definition.helixAngle, HELIX_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.HELICAL ||
            (definition.gearType == GMGGGearType.INTERNAL && definition.internalHelical) ||
            (definition.gearType == GMGGGearType.BEVEL && definition.bevelHelical))
        {
            annotation { "Name" : "Clockwise (left-hand)", "Default" : false }
            definition.clockwise is boolean;
        }
        if (definition.gearType == GMGGGearType.HELICAL ||
            (definition.gearType == GMGGGearType.INTERNAL && definition.internalHelical) ||
            (definition.gearType == GMGGGearType.BEVEL && definition.bevelHelical) ||
            (definition.gearType == GMGGGearType.RACK && definition.rackType == GMGGRackType.HELICAL))
        {
            annotation { "Name" : "Double helical", "Default" : false }
            definition.doubleHelical is boolean;
        }
        if (definition.gearType == GMGGGearType.RACK && definition.rackType == GMGGRackType.HELICAL)
        {
            annotation { "Name" : "Flip helix direction", "Default" : false }
            definition.flipRack is boolean;
        }

        // ---- bevel
        if (definition.gearType == GMGGGearType.BEVEL)
        {
            annotation { "Name" : "Face width / cone distance" }
            isReal(definition.faceWidthRatio, FACE_RATIO_BOUNDS);
        }

        // ---- worm
        if (definition.gearType == GMGGGearType.WORM)
        {
            annotation { "Name" : "Left threaded", "Default" : false }
            definition.leftThreaded is boolean;

            if (definition.wormType == GMGGWormType.HOBBED)
            {
                annotation { "Name" : "Hobbing steps per tooth", "Description" : "1 reproduces GF (single worm position). More steps give a smoother generated tooth but regenerate slower." }
                isInteger(definition.hobSteps, HOB_BOUNDS);
            }

            annotation { "Name" : "Worm parts to create", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.wormOutput is GMGGWormOutput;
        }

        // ---- bore
        if (definition.gearType == GMGGGearType.SPUR || definition.gearType == GMGGGearType.HELICAL ||
            definition.gearType == GMGGGearType.BEVEL || definition.gearType == GMGGGearType.WORM)
        {
            annotation { "Name" : "Center bore", "Default" : false }
            definition.addBore is boolean;

            if (definition.addBore)
            {
                annotation { "Name" : "Bore diameter", "Description" : "Clamped to root diameter - 2 x module (a one-module rim under the teeth); the feature warns when it is reduced." }
                isLength(definition.boreDiameter, BORE_BOUNDS);
            }
        }

        // ---- general
        annotation { "Name" : "Backlash allowance",
                    "Description" : "Thins every tooth by half this value at the pitch circle (transverse plane). Give both mating parts the same value to get this total backlash. 0 = theoretical zero-backlash geometry." }
        isLength(definition.backlash, BACKLASH_BOUNDS);

        annotation { "Name" : "Fast compute", "Default" : true,
                    "Description" : "Fewer points per involute and fewer loft sections. Turn off for final, high-resolution geometry." }
        definition.fastCompute is boolean;

        annotation { "Name" : "Spec label sketch", "Default" : false,
                    "Description" : "Adds a sketch with the gear specification text (GF's 'ficha tecnica')." }
        definition.specLabel is boolean;

        annotation { "Name" : "Location (mate connector)", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
        definition.location is Query;
    }
    {
        const fast = definition.fastCompute;
        const nPts = fast ? 7 : 15;          // points per involute flank
        const step = fast ? 30 : 15;         // degrees of twist between loft sections
        const wormStep = fast ? 20 : 12;     // degrees between worm loft sections

        // ---- module (mm) and spec text
        var m;
        var modText;
        if (definition.standard == GMGGStandard.METRIC)
        {
            m = definition.module / millimeter;
            modText = "m=" ~ rnd(m, 4) ~ "mm";
        }
        else
        {
            m = 25.4 / definition.diametralPitch;
            modText = "DP=" ~ rnd(definition.diametralPitch, 4);
        }
        const alpha = definition.pressureAngle / radian;
        const bl = definition.backlash / millimeter;   // total backlash allowance per mating pair
        const paText = "PA=" ~ rnd(definition.pressureAngle / degree, 2) ~ "deg";
        const axisZ = line(vector(0, 0, 0) * millimeter, vector(0, 0, 1));

        var parts = [];      // [{ "q" : Query, "name" : string }]
        var spec = "";
        var labelOffset = 0; // mm, where the optional label goes (below the part)
        var warnText = "";   // shown as a feature warning
        var noteText = "";   // appended to the spec info

        // ============================================================ SPUR
        if (definition.gearType == GMGGGearType.SPUR)
        {
            const z = definition.teeth;
            const h = definition.height / millimeter;
            const X = definition.profileShift;
            const g = gearParams(z, m, alpha, 0, false, X, bl);
            warnText = joinNote(warnText, pointedNote(g));
            noteText = noteText ~ undercutNote(g);
            const pid = id + "gear";
            makePrism(context, pid + "body", spurOutline(g, nPts), 0, h, 0, 0, step);
            const body = solidsOf(pid);
            if (definition.addBore)
                warnText = joinNote(warnText, boreHole(context, pid + "bore", body, definition.boreDiameter / millimeter, g.rf, m, -1, h + 2, "Gear"));
            spec = modText ~ " " ~ paText ~ " z=" ~ z ~ (X != 0 ? " X=" ~ rnd(X, 3) : "");
            parts = append(parts, { "q" : body, "name" : "Spur gear z" ~ z ~ " " ~ modText });
            labelOffset = g.ra;
        }

        // ============================================================ HELICAL
        else if (definition.gearType == GMGGGearType.HELICAL)
        {
            const z = definition.teeth;
            const h = definition.height / millimeter;
            const X = definition.profileShift;
            const beta = definition.helixAngle / radian;
            const normalSys = definition.helicalSystem == GMGGHelicalSystem.NORMAL;
            const hand = definition.clockwise ? -1 : 1;
            const g = gearParams(z, m, alpha, beta, normalSys, X, bl);
            warnText = joinNote(warnText, pointedNote(g));
            const pid = id + "gear";
            if (beta < 1e-6)
            {
                makePrism(context, pid + "body", spurOutline(g, nPts), 0, h, 0, 0, step);
            }
            else
            {
                const root = makeCylinder(context, pid + "root", g.rf, 0, h);
                const tooth = makeHelicalElement(context, pid + "tooth", extTooth(g, nPts), h,
                    hand * tanr(beta) / g.rp, definition.doubleHelical, step);
                const copies = circularCopies(context, pid + "pat", tooth, z);
                opBoolean(context, pid + "union", { "tools" : qUnion([root, tooth, copies]),
                            "operationType" : BooleanOperationType.UNION });
            }
            const body = solidsOf(pid);
            if (definition.addBore)
                warnText = joinNote(warnText, boreHole(context, pid + "bore", body, definition.boreDiameter / millimeter, g.rf, m, -1, h + 2, "Gear"));
            spec = (normalSys ? "Normal system, " : "Radial system, ") ~ modText ~ " " ~ paText ~ " z=" ~ z ~
                " HA=" ~ rnd(definition.helixAngle / degree, 1) ~ "deg" ~ (definition.clockwise ? " LH" : " RH") ~
                (definition.doubleHelical ? " double" : "") ~ (X != 0 ? " X=" ~ rnd(X, 3) : "");
            parts = append(parts, { "q" : body, "name" : (definition.doubleHelical ? "Double helical gear z" : "Helical gear z") ~ z ~ " " ~ modText });
            labelOffset = g.ra;
        }

        // ============================================================ INTERNAL
        else if (definition.gearType == GMGGGearType.INTERNAL)
        {
            const z = definition.teeth;
            const h = definition.height / millimeter;
            const t = definition.radialThickness / millimeter;
            const helical = definition.internalHelical;
            const beta = helical ? definition.helixAngle / radian : 0;
            const normalSys = helical && definition.helicalSystem == GMGGHelicalSystem.NORMAL;
            const hand = (helical && definition.clockwise) ? -1 : 1;
            const isDouble = helical && definition.doubleHelical;
            const nonStd = definition.internalForm == GMGGInternalForm.NONSTANDARD;
            const g = gearParams(z, m, alpha, beta, normalSys, 0, bl);         // non-standard (convex) teeth
            const gv = internalVoidParams(z, m, alpha, beta, normalSys, bl);   // standard: the tooth spaces as a "gear"
            const rOut = (nonStd ? g.ra : gv.ra) + t;
            if (!nonStd && gv.tipLimited)
                noteText = noteText ~ " | Internal tooth tips limited to the base circle (diameter " ~ rnd(2 * gv.rb, 3) ~ " mm) to keep them involute";
            const twistPerMm = hand * tanr(beta) / g.rp;
            const pid = id + "gear";
            const ring = makeCylinder(context, pid + "ring", rOut, 0, h);

            if (definition.internalForm == GMGGInternalForm.STANDARD)
            {
                if (!helical || beta < 1e-6)
                {
                    const voidBody = makePrism(context, pid + "void", spurOutline(gv, nPts), -1, h + 2, 0, 0, step);
                    opBoolean(context, pid + "cut", { "targets" : ring, "tools" : voidBody,
                                "operationType" : BooleanOperationType.SUBTRACTION });
                }
                else
                {
                    const core = makeCylinder(context, pid + "core", gv.rf, -1, h + 2);
                    const tooth = makeHelicalElement(context, pid + "tooth", extTooth(gv, nPts), h,
                        twistPerMm, isDouble, step);
                    const copies = circularCopies(context, pid + "pat", tooth, z);
                    opBoolean(context, pid + "cut", { "targets" : ring, "tools" : qUnion([core, tooth, copies]),
                                "operationType" : BooleanOperationType.SUBTRACTION });
                }
            }
            else
            {
                // GF non-standard internal gear: ring from ra to ra + thickness with convex
                // (external-style) involute teeth pointing inwards.
                const hole = makeCylinder(context, pid + "hole", g.ra, -1, h + 2);
                opBoolean(context, pid + "ringcut", { "targets" : ring, "tools" : hole,
                            "operationType" : BooleanOperationType.SUBTRACTION });
                const Rc = min(g.ra + 0.5 * t, g.ra + 0.9 * g.rf);
                const tooth = makeHelicalElement(context, pid + "tooth", nsTooth(g, Rc, nPts), h,
                    twistPerMm, isDouble, step);
                const copies = circularCopies(context, pid + "pat", tooth, z);
                opBoolean(context, pid + "union", { "tools" : qUnion([ring, tooth, copies]),
                            "operationType" : BooleanOperationType.UNION });
            }
            const body = solidsOf(pid);
            spec = (helical ? (normalSys ? "Normal system, " : "Radial system, ") : "") ~ modText ~ " " ~ paText ~ " z=" ~ z ~
                (helical ? " HA=" ~ rnd(definition.helixAngle / degree, 1) ~ "deg" ~ (definition.clockwise ? " LH" : " RH") ~ (isDouble ? " double" : "") : "") ~
                " Radial thickness=" ~ rnd(t, 3) ~ "mm" ~
                (definition.internalForm == GMGGInternalForm.NONSTANDARD ? " (non-standard)" : "");
            parts = append(parts, { "q" : body, "name" : (definition.internalForm == GMGGInternalForm.NONSTANDARD ? "Non-std internal " : "Internal ") ~
                        (helical ? (isDouble ? "double helical" : "helical") : "spur") ~ " gear z" ~ z ~ " " ~ modText });
            labelOffset = rOut;
        }

        // ============================================================ RACK
        else if (definition.gearType == GMGGGearType.RACK)
        {
            const z = definition.rackTeeth;
            const W = definition.rackThickness / millimeter;
            const H = definition.rackHeight / millimeter;
            const helical = definition.rackType == GMGGRackType.HELICAL;
            const beta = helical ? definition.helixAngle / radian : 0;
            const normalSys = helical && definition.helicalSystem == GMGGHelicalSystem.NORMAL;
            const mtr = normalSys ? m / cosr(beta) : m;
            const at = normalSys ? atanr(tanr(alpha) / cosr(beta)) : alpha;
            const p = PI * mtr;
            const pid = id + "rack";
            if (PI * mtr / 2 - 2.5 * m * tanr(at) <= 0)
                throw regenError("Pressure angle too large for this rack: tooth roots overlap.", ["pressureAngle"]);
            if (PI * mtr / 2 - 2 * m * tanr(at) - bl / 2 <= 0.02 * m)
                throw regenError("Backlash allowance too large: rack teeth would have no top land.", ["backlash"]);

            if (!helical || beta < 1e-6)
            {
                const r = rackOutline(m, z, at, mtr, H, 0, bl);
                makePrism(context, pid + "body", r.segs, 0, W, 0, 0, step);
            }
            else
            {
                const shift = W * tanr(beta);
                const extra = ceil(shift / p) + 1;
                const r = rackOutline(m, z, at, mtr, H, extra, bl);
                const sgn = definition.flipRack ? -1 : 1;
                const isDouble = definition.doubleHelical;
                const slantW = isDouble ? W / 2 : W;   // double: slant up to mid-width, then mirror
                const sid = pid + "sk";
                sketchSegs(context, sid, plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1), vector(1, 0, 0)), r.segs, 0, 1);
                opExtrude(context, pid + "ext", { "entities" : qSketchRegion(sid),
                            "direction" : normalize(vector(sgn * tanr(beta), 0, 1)),
                            "endBound" : BoundingType.BLIND, "endDepth" : (slantW / cosr(beta)) * millimeter });
                opDeleteBodies(context, pid + "delsk", { "entities" : qCreatedBy(sid, EntityType.BODY) });
                if (isDouble)
                {
                    opPattern(context, pid + "mir", { "entities" : solidsOf(pid + "ext"),
                                "transforms" : [mirrorAcross(plane(vector(0, 0, W / 2) * millimeter, vector(0, 0, 1)))],
                                "instanceNames" : ["m"] });
                    opBoolean(context, pid + "halves", { "tools" : qUnion([solidsOf(pid + "ext"), solidsOf(pid + "mir")]),
                                "operationType" : BooleanOperationType.UNION });
                }
                // trim the sheared ends square
                const y0 = -1.25 * m - H - 1;
                const y1 = m + 1;
                const bid = pid + "box";
                sketchSegs(context, bid, plane(vector(0, 0, -1) * millimeter, vector(0, 0, 1), vector(1, 0, 0)), [
                            segL(vector(0, y0), vector(r.len, y0)),
                            segL(vector(r.len, y0), vector(r.len, y1)),
                            segL(vector(r.len, y1), vector(0, y1)),
                            segL(vector(0, y1), vector(0, y0))
                        ], 0, 1);
                opExtrude(context, pid + "boxext", { "entities" : qSketchRegion(bid), "direction" : vector(0, 0, 1),
                            "endBound" : BoundingType.BLIND, "endDepth" : (W + 2) * millimeter });
                opDeleteBodies(context, pid + "delbox", { "entities" : qCreatedBy(bid, EntityType.BODY) });
                opBoolean(context, pid + "trim", { "tools" : qUnion([solidsOf(pid + "ext"), solidsOf(pid + "mir"), solidsOf(pid + "boxext")]),
                            "operationType" : BooleanOperationType.INTERSECTION });
            }
            const body = solidsOf(pid);
            spec = (helical ? (normalSys ? "Normal system, " : "Radial system, ") : "") ~ modText ~ " " ~ paText ~ " z=" ~ z ~
                (helical ? " HA=" ~ rnd(definition.helixAngle / degree, 1) ~ "deg" ~ (definition.doubleHelical ? " double" : "") : "");
            parts = append(parts, { "q" : body, "name" : (helical ? (definition.doubleHelical ? "Double helical rack z" : "Helical rack z") : "Rack z") ~ z ~ " " ~ modText });
            labelOffset = 1.25 * m + H + 2 * m;
        }

        // ============================================================ BEVEL
        else if (definition.gearType == GMGGGearType.BEVEL)
        {
            const z = definition.teeth;
            const delta = definition.coneAngle / radian;
            const ratio = definition.faceWidthRatio;
            const boreD = definition.addBore ? definition.boreDiameter / millimeter : 0;
            // axis Z, cone apex at the origin, a tooth centred on +X
            const helical = definition.bevelHelical;
            const beta = helical ? definition.helixAngle / radian : 0;
            const hand = (helical && definition.clockwise) ? -1 : 1;
            const isDouble = helical && definition.doubleHelical;
            // back face on the Top plane, centred on the origin, cone narrowing towards +Z, a tooth on +X
            const res = buildBevel(context, id + "gear", z, delta, m, alpha, ratio, nPts, true, boreD, "Gear", bl,
                beta, hand, isDouble, step);
            warnText = joinNote(warnText, res.note);
            const A0 = m * z / 2 / sinr(delta);
            spec = modText ~ " " ~ paText ~ " z=" ~ z ~ " Bevel angle=" ~ rnd(definition.coneAngle / degree, 2) ~
                "deg Cone distance=" ~ rnd(A0, 3) ~ "mm Pitch dia=" ~ rnd(m * z, 3) ~ "mm Apex at Z=" ~ rnd(res.apex, 3) ~ "mm" ~
                (helical ? " Spiral angle=" ~ rnd(definition.helixAngle / degree, 1) ~ "deg" ~ (definition.clockwise ? " LH" : " RH") ~
                    (isDouble ? " double" : "") : "");
            parts = append(parts, { "q" : res.q, "name" : (isDouble ? "Double spiral bevel gear z" : (helical ? "Spiral bevel gear z" : "Bevel gear z")) ~ z ~ " " ~
                        rnd(definition.coneAngle / degree, 2) ~ "deg " ~ modText });
            labelOffset = m * z / 2 + 2 * m;
        }

        // ============================================================ WORM
        else if (definition.gearType == GMGGGearType.WORM)
        {
            const z = definition.teeth;
            const h = definition.wheelHeight / millimeter;
            const rCore = definition.wormRadius / millimeter;
            const L = definition.wormLength / millimeter;
            const lh = definition.leftThreaded ? -1 : 1;
            const rw = rCore + 1.25 * m;                 // worm pitch radius
            const gamma = atanr(m / (2 * rw));           // lead angle (single start, lead = pi*m)
            const p = PI * m;
            const g = gearParams(z, m, alpha, gamma, false, 0, bl);
            const a = g.rp + rw;                         // centre distance
            const leads = max(1, round(L / p));
            const wormPlace = toWorld(coordSystem(vector(0, a, h / 2) * millimeter, vector(0, -1, 0), vector(1, 0, 0)));

            if (definition.wormOutput != GMGGWormOutput.WHEEL)
            {
                const wq = makeWorm(context, id + "worm", m, alpha, rCore, leads, lh, nPts, wormStep, bl);
                opTransform(context, id + "wormPlace", { "bodies" : wq, "transform" : wormPlace });
                if (abs(leads * p - L) > 1e-6)
                    noteText = noteText ~ " | Worm length rounded to " ~ leads ~ " thread pitches = " ~ rnd(leads * p, 3) ~ " mm";
                parts = append(parts, { "q" : wq, "name" : "Worm " ~ modText ~ (definition.leftThreaded ? " LH" : " RH") });
            }
            if (definition.wormOutput != GMGGWormOutput.WORM)
            {
                const pid = id + "wheel";
                if (definition.wormType == GMGGWormType.HELICAL)
                {
                    const root = makeCylinder(context, pid + "root", g.rf, 0, h);
                    const tooth = makeHelicalElement(context, pid + "tooth", extTooth(g, nPts), h,
                        lh * tanr(gamma) / g.rp, false, step);
                    const copies = circularCopies(context, pid + "pat", tooth, z);
                    opBoolean(context, pid + "union", { "tools" : qUnion([root, tooth, copies]),
                                "operationType" : BooleanOperationType.UNION });
                    // phase the wheel so a tooth space faces the worm thread at mid height
                    const phi0 = PI / 2 + PI / z - lh * (h / 2) * tanr(gamma) / g.rp;
                    opTransform(context, pid + "phase", { "bodies" : solidsOf(pid), "transform" : rotationAround(axisZ, phi0 * radian) });
                }
                else
                {
                    const blank = makeCylinder(context, pid + "blank", g.ra, 0, h);
                    const leadsC = ceil((4 * sqrt(g.rp * m) + 2 * p) / p) + 1;
                    const cq = makeWorm(context, pid + "cutter", m, alpha, rCore, leadsC, lh, nPts, wormStep, -bl);   // fatter cutter -> wheel gets the backlash
                    opTransform(context, pid + "cutterPlace", { "bodies" : cq, "transform" : wormPlace });
                    const steps = definition.hobSteps;
                    var xf = [];
                    var names = [];
                    for (var k = 0; k < z; k += 1)
                    {
                        for (var i = 0; i < steps; i += 1)
                        {
                            if (k == 0 && i == 0)
                                continue;
                            const s = p * i / steps;
                            xf = append(xf, rotationAround(axisZ, (2 * PI * k / z + s / g.rp) * radian) *
                                    transform(vector(s, 0, 0) * millimeter));
                            names = append(names, "h" ~ k ~ "_" ~ i);
                        }
                    }
                    opPattern(context, pid + "hob", { "entities" : cq, "transforms" : xf, "instanceNames" : names });
                    opBoolean(context, pid + "cut", { "targets" : blank, "tools" : qUnion([cq, solidsOf(pid + "hob")]),
                                "operationType" : BooleanOperationType.SUBTRACTION });
                }
                const body = solidsOf(pid);
                if (definition.addBore)
                    warnText = joinNote(warnText, boreHole(context, pid + "bore", body, definition.boreDiameter / millimeter, g.rf, m, -1, h + 2, "Worm wheel"));
                parts = append(parts, { "q" : body, "name" : "Worm wheel z" ~ z ~ " " ~ modText });
            }
            spec = "Radial system, " ~ modText ~ " " ~ paText ~ " z=" ~ z ~ " Lead angle=" ~ rnd(gamma * 180 / PI, 2) ~
                "deg Screw radius=" ~ rnd(rCore, 3) ~ "mm Centre distance=" ~ rnd(a, 3) ~ "mm" ~
                (definition.leftThreaded ? " LH" : " RH") ~ (definition.wormType == GMGGWormType.HOBBED ? " (hobbed)" : "");
            labelOffset = g.ra;
        }

        // ============================================================ finish
        if (bl > 0)
            spec = spec ~ " Backlash=" ~ rnd(bl, 3) ~ "mm";
        var allBodies = [];
        for (var pt in parts)
        {
            setProperty(context, { "entities" : pt.q, "propertyType" : PropertyType.NAME, "value" : pt.name });
            allBodies = append(allBodies, pt.q);
        }

        var labelPlane = XY_PLANE;
        if (!isQueryEmpty(context, definition.location))
        {
            const cs = evMateConnector(context, { "mateConnector" : definition.location });
            opTransform(context, id + "place", { "bodies" : qUnion(allBodies), "transform" : toWorld(cs) });
            labelPlane = plane(cs.origin, cs.zAxis, cs.xAxis);
        }

        if (warnText != "")
            reportFeatureWarning(context, id, warnText ~ " | " ~ spec ~ noteText);
        else
            reportFeatureInfo(context, id, spec ~ noteText);

        if (definition.specLabel)
        {
            try silent
            {
                const th = max(2, 1.5 * m);
                var sk = newSketchOnPlane(context, id + "label", { "sketchPlane" : labelPlane });
                skText(sk, "spec", { "text" : spec, "fontName" : "OpenSans-Regular.ttf",
                            "firstCorner" : vector(-labelOffset, -labelOffset - 2 * th) * millimeter,
                            "secondCorner" : vector(-labelOffset + 0.6 * th * 60, -labelOffset - th) * millimeter });
                skSolve(sk);
            }
        }
    });

// ================================================================== math helpers (mm / radians)

function sinr(a is number) returns number { return sin(a * radian); }
function cosr(a is number) returns number { return cos(a * radian); }
function tanr(a is number) returns number { return tan(a * radian); }
function acosr(x is number) returns number { return acos(x) / radian; }
function atanr(x is number) returns number { return atan(x) / radian; }
function atan2r(y is number, x is number) returns number { return atan2(y, x) / radian; }
function involute(a is number) returns number { return tanr(a) - a; }

function rnd(x is number, d is number) returns string
{
    const f = 10 ^ d;
    return toString(round(x * f) / f);
}

function pol(r is number, a is number) returns Vector
{
    return vector(r * cosr(a), r * sinr(a));
}

function rot2(p is Vector, a is number) returns Vector
{
    const c = cosr(a);
    const s = sinr(a);
    return vector(c * p[0] - s * p[1], s * p[0] + c * p[1]);
}

function revArr(arr is array) returns array
{
    var out = [];
    for (var i = size(arr) - 1; i >= 0; i -= 1)
        out = append(out, arr[i]);
    return out;
}

// ================================================================== 2D segments
// A closed loop is an array of segments, each with plain (mm) 2D vectors:
//   { "t" : "L", "a", "b" }        line
//   { "t" : "A", "a", "m", "b" }   three-point arc
//   { "t" : "S", "p" : [..] }      fitted spline

function segL(a is Vector, b is Vector) returns map { return { "t" : "L", "a" : a, "b" : b }; }
function segA(a is Vector, mid is Vector, b is Vector) returns map { return { "t" : "A", "a" : a, "m" : mid, "b" : b }; }
function segS(pts is array) returns map { return { "t" : "S", "p" : pts }; }

function segStart(sg is map) returns Vector { return sg.t == "S" ? sg.p[0] : sg.a; }
function segEnd(sg is map) returns Vector { return sg.t == "S" ? sg.p[size(sg.p) - 1] : sg.b; }

function segReverse(sg is map) returns map
{
    if (sg.t == "L")
        return segL(sg.b, sg.a);
    if (sg.t == "A")
        return segA(sg.b, sg.m, sg.a);
    return segS(revArr(sg.p));
}

function drawSegs(sk is Sketch, segs is array, ang is number, scale is number)
{
    var k = 0;
    for (var sg in segs)
    {
        const eid = "e" ~ k;
        if (sg.t == "L")
        {
            skLineSegment(sk, eid, { "start" : rot2(sg.a, ang) * scale * millimeter,
                        "end" : rot2(sg.b, ang) * scale * millimeter });
        }
        else if (sg.t == "A")
        {
            skArc(sk, eid, { "start" : rot2(sg.a, ang) * scale * millimeter,
                        "mid" : rot2(sg.m, ang) * scale * millimeter,
                        "end" : rot2(sg.b, ang) * scale * millimeter });
        }
        else
        {
            var pts = [];
            for (var q in sg.p)
                pts = append(pts, rot2(q, ang) * scale * millimeter);
            skFitSpline(sk, eid, { "points" : pts });
        }
        k += 1;
    }
}

function sketchSegs(context is Context, sid is Id, pl is Plane, segs is array, ang is number, scale is number) returns Query
{
    var sk = newSketchOnPlane(context, sid, { "sketchPlane" : pl });
    drawSegs(sk, segs, ang, scale);
    skSolve(sk);
    return qSketchRegion(sid);
}

function zPlane(z is number) returns Plane
{
    return plane(vector(0, 0, z) * millimeter, vector(0, 0, 1), vector(1, 0, 0));
}

// ================================================================== solid builders

function solidsOf(pid is Id) returns Query
{
    return qBodyType(qCreatedBy(pid, EntityType.BODY), BodyType.SOLID);
}

/**
 * Solid from a closed loop between z0 and z0 + h. The loop is rotated about Z from
 * rot0 to rot0 + twist (radians). Zero twist -> extrude, otherwise loft through
 * sections spaced at most stepDeg degrees of twist apart.
 */
function makePrism(context is Context, pid is Id, segs is array, z0 is number, h is number,
    rot0 is number, twist is number, stepDeg is number) returns Query
{
    if (abs(twist) < 1e-9)
    {
        const r = sketchSegs(context, pid + "sk0", zPlane(z0), segs, rot0, 1);
        opExtrude(context, pid + "ext", { "entities" : r, "direction" : vector(0, 0, 1),
                    "endBound" : BoundingType.BLIND, "endDepth" : h * millimeter });
        opDeleteBodies(context, pid + "del", { "entities" : qCreatedBy(pid + "sk0", EntityType.BODY) });
        return solidsOf(pid + "ext");
    }
    const n = max(3, ceil(abs(twist) * 180 / PI / stepDeg) + 1);
    if (n > 240)
        throw regenError("Twist too large (" ~ rnd(abs(twist) * 180 / PI, 0) ~ " deg): reduce the helix angle or the height.", ["helixAngle"]);
    var profiles = [];
    var sketches = [];
    for (var i = 0; i < n; i += 1)
    {
        const f = i / (n - 1);
        const sid = pid + ("sk" ~ i);
        profiles = append(profiles, sketchSegs(context, sid, zPlane(z0 + h * f), segs, rot0 + twist * f, 1));
        sketches = append(sketches, qCreatedBy(sid, EntityType.BODY));
    }
    opLoft(context, pid + "loft", { "profileSubqueries" : profiles, "bodyType" : ToolBodyType.SOLID });
    opDeleteBodies(context, pid + "del", { "entities" : qUnion(sketches) });
    return solidsOf(pid + "loft");
}

/** Single or double helical element (one tooth) of height h, twist rate in rad/mm. */
function makeHelicalElement(context is Context, pid is Id, segs is array, h is number,
    twistPerMm is number, isDouble is boolean, stepDeg is number) returns Query
{
    if (!isDouble)
    {
        makePrism(context, pid + "a", segs, 0, h, 0, twistPerMm * h, stepDeg);
        return solidsOf(pid);
    }
    const hh = h / 2;
    const tw = twistPerMm * hh;
    const lower = makePrism(context, pid + "a", segs, 0, hh, 0, tw, stepDeg);
    const upper = makePrism(context, pid + "b", segs, hh, hh, tw, -tw, stepDeg);
    opBoolean(context, pid + "u", { "tools" : qUnion([lower, upper]), "operationType" : BooleanOperationType.UNION });
    return solidsOf(pid);
}

function makeCylinder(context is Context, cid is Id, r is number, z0 is number, h is number) returns Query
{
    var sk = newSketchOnPlane(context, cid + "sk", { "sketchPlane" : zPlane(z0) });
    skCircle(sk, "c", { "center" : vector(0, 0) * millimeter, "radius" : r * millimeter });
    skSolve(sk);
    opExtrude(context, cid + "ext", { "entities" : qSketchRegion(cid + "sk"), "direction" : vector(0, 0, 1),
                "endBound" : BoundingType.BLIND, "endDepth" : h * millimeter });
    opDeleteBodies(context, cid + "del", { "entities" : qCreatedBy(cid + "sk", EntityType.BODY) });
    return solidsOf(cid + "ext");
}

/** count - 1 rotated copies of body about Z (the original is instance 0). */
function circularCopies(context is Context, pid is Id, body is Query, count is number) returns Query
{
    if (count < 2)
        return qNothing();
    const axis = line(vector(0, 0, 0) * millimeter, vector(0, 0, 1));
    var xf = [];
    var names = [];
    for (var k = 1; k < count; k += 1)
    {
        xf = append(xf, rotationAround(axis, (2 * PI * k / count) * radian));
        names = append(names, "c" ~ k);
    }
    opPattern(context, pid, { "entities" : body, "transforms" : xf, "instanceNames" : names });
    return solidsOf(pid);
}

/**
 * Cuts a centre bore. The diameter is clamped so that a rim of at least one module
 * remains under the tooth roots (max bore = root diameter - 2 x module).
 * Returns a note for the user when the diameter was reduced or the bore skipped, else "".
 */
function boreHole(context is Context, bid is Id, body is Query, d is number, rRoot is number, m is number,
    z0 is number, h is number, label is string) returns string
{
    const maxD = floor(2 * (rRoot - m) * 1000) / 1000;
    if (maxD <= 0.01)
        return label ~ ": no room for a bore (root diameter " ~ rnd(2 * rRoot, 3) ~ " mm), bore skipped";
    var dUse = d;
    var note = "";
    if (d > maxD)
    {
        dUse = maxD;
        note = label ~ " bore reduced from " ~ rnd(d, 3) ~ " mm to the maximum " ~ rnd(maxD, 3) ~ " mm (root dia - 2 x module)";
    }
    const c = makeCylinder(context, bid, dUse / 2, z0, h);
    // the bore cylinder lives in the same id namespace as the gear, so exclude it from the targets
    opBoolean(context, bid + "sub", { "targets" : qSubtraction(body, c), "tools" : c,
                "operationType" : BooleanOperationType.SUBTRACTION });
    return note;
}

function joinNote(a is string, b is string) returns string
{
    if (a == "")
        return b;
    if (b == "")
        return a;
    return a ~ "; " ~ b;
}

// ================================================================== involute gear geometry

/** All lengths in mm. alpha, beta in radians. Normal system: m and alpha are normal values. */
function gearParams(z is number, m is number, alpha is number, beta is number, normalSys is boolean, X is number, j is number) returns map
{
    const mtr = normalSys ? m / cosr(beta) : m;
    const at = normalSys ? atanr(tanr(alpha) / cosr(beta)) : alpha;
    const rp = mtr * z / 2;
    return { "z" : z, "m" : m, "mt" : mtr, "an" : alpha, "at" : at, "X" : X,
            "rp" : rp, "rb" : rp * cosr(at), "ra" : rp + m * (1 + X), "rf" : rp - m * (1.25 - X),
            "dpsi" : j / (4 * rp) };   // backlash: each tooth loses j/2 of thickness at the pitch circle
}

/**
 * Tooth spaces of a standard internal gear, described as an external "void" gear:
 * void tip = internal root = rp + 1.25 m, void root = internal tip = rp - m (0.25 m clearance
 * against a standard pinion), but never below the base circle so the internal flanks stay involute.
 * Backlash widens the spaces (negative thinning of the void teeth).
 */
function internalVoidParams(z is number, m is number, alpha is number, beta is number, normalSys is boolean, j is number) returns map
{
    var g = gearParams(z, m, alpha, beta, normalSys, 0, -j);
    g.ra = g.rp + 1.25 * m;
    g.rf = max(g.rp - m, g.rb);
    g.tipLimited = g.rp - m < g.rb;
    return g;
}

/** Half tooth-thickness angle at radius r >= rb (transverse plane, includes profile shift). */
function psi(g is map, r is number) returns number
{
    const ar = acosr(min(1, g.rb / r));
    return PI / (2 * g.z) + 2 * g.X * tanr(g.an) / g.z + involute(g.at) - involute(ar) - g.dpsi;
}

/** Tip radius, truncated to a small top land when the tooth would otherwise be pointed. */
function tipRadius(g is map) returns map
{
    const land = 0.05 * g.m;
    if (g.ra * psi(g, g.ra) >= land)
        return { "r" : g.ra, "pointed" : false };
    var lo = max(g.rb, g.rf);
    var hi = g.ra;
    for (var i = 0; i < 60; i += 1)
    {
        const mid = (lo + hi) / 2;
        if (mid * psi(g, mid) > land)
            lo = mid;
        else
            hi = mid;
    }
    return { "r" : lo, "pointed" : true };
}

function pointedNote(g is map) returns string
{
    const t = tipRadius(g);
    if (t.pointed)
        return "Teeth would be pointed; tip diameter truncated to " ~ rnd(2 * t.r, 3) ~ " mm";
    return "";
}

function undercutNote(g is map) returns string
{
    const zmin = 2 * (1 - g.X) / (sinr(g.at) ^ 2);
    if (g.z < zmin - 1e-9)
        return " | z < " ~ rnd(zmin, 1) ~ ": a cut gear would be undercut (not modelled); consider a positive profile shift";
    return "";
}

/** Involute flank points from rFrom to rTo; sgn = -1 lower flank, +1 upper flank of a tooth centred at ang0. */
function flankPts(g is map, rFrom is number, rTo is number, sgn is number, n is number, ang0 is number) returns array
{
    const u0 = sqrt(max(0, (rFrom / g.rb) ^ 2 - 1));
    const u1 = sqrt(max(0, (rTo / g.rb) ^ 2 - 1));
    var pts = [];
    for (var i = 0; i < n; i += 1)
    {
        const u = u0 + (u1 - u0) * i / (n - 1);
        var r = g.rb * sqrt(1 + u * u);
        if (i == 0)
            r = rFrom;
        if (i == n - 1)
            r = rTo;
        pts = append(pts, pol(r, ang0 + sgn * psi(g, r)));
    }
    return pts;
}

/** Closed outline of a complete external gear (root circle + all teeth). */
function spurOutline(g is map, nPts is number) returns array
{
    const z = g.z;
    const rb = g.rb;
    const rf = g.rf;
    const rt = tipRadius(g).r;
    const r0 = max(rb, rf);
    const pr0 = psi(g, r0);
    if (2 * PI / z - 2 * pr0 <= 1e-6)
        throw regenError("Teeth overlap at the root circle; reduce the profile shift.", ["profileShift"]);
    const pt = psi(g, rt);
    var segs = [];
    for (var k = 0; k < z; k += 1)
    {
        const th = 2 * PI * k / z;
        if (rb > rf)
            segs = append(segs, segL(pol(rf, th - pr0), pol(rb, th - pr0)));
        segs = append(segs, segS(flankPts(g, r0, rt, -1, nPts, th)));
        segs = append(segs, segA(pol(rt, th - pt), pol(rt, th), pol(rt, th + pt)));
        segs = append(segs, segS(revArr(flankPts(g, r0, rt, 1, nPts, th))));
        if (rb > rf)
            segs = append(segs, segL(pol(rb, th + pr0), pol(rf, th + pr0)));
        const th2 = 2 * PI * (k + 1) / z;
        segs = append(segs, segA(pol(rf, th + pr0), pol(rf, th + PI / z), pol(rf, th2 - pr0)));
    }
    return segs;
}

/** One external tooth centred on +X, with a wedge reaching below the root circle (for unions/cuts). */
function extTooth(g is map, nPts is number) returns array
{
    const rb = g.rb;
    const rf = g.rf;
    const rt = tipRadius(g).r;
    const rin = max(min(rb, rf) - 0.25 * g.m, 0.3 * min(rb, rf));
    const pb = psi(g, rb);
    const pt = psi(g, rt);
    return [
            segL(pol(rin, -pb), pol(rb, -pb)),
            segS(flankPts(g, rb, rt, -1, nPts, 0)),
            segA(pol(rt, -pt), pol(rt, 0), pol(rt, pt)),
            segS(revArr(flankPts(g, rb, rt, 1, nPts, 0))),
            segL(pol(rb, pb), pol(rin, pb)),
            segA(pol(rin, pb), pol(rin, 0), pol(rin, -pb))
        ];
}

// ---- GF non-standard internal tooth -----------------------------------------
// GF builds this gear by patterning the external tooth (involute + wedge to its own
// centre) around a centre offset by ra + rf. In gear coordinates that is the mirror
// x' = ra + rf - x of the external tooth. The tooth is clipped at radius Rc (inside the ring).

function nsMap(g is map, p is Vector) returns Vector
{
    return vector(g.ra + g.rf - p[0], p[1]);
}

function nsSidePoint(g is map, rho is number) returns Vector
{
    return pol(rho, rho >= g.rb ? psi(g, rho) : psi(g, g.rb));
}

function nsRadius(g is map, rho is number) returns number
{
    const q = nsMap(g, nsSidePoint(g, rho));
    return sqrt(q[0] * q[0] + q[1] * q[1]);
}

function nsMapPts(g is map, pts is array) returns array
{
    var out = [];
    for (var q in pts)
        out = append(out, nsMap(g, q));
    return out;
}

/** One side of the convex tooth, from the clip crossing (old radius rc) to the tip. */
function nsSide(g is map, rc is number, sgn is number, nPts is number) returns array
{
    var segs = [];
    if (rc < g.rb)
    {
        const pb = psi(g, g.rb);
        segs = append(segs, segL(nsMap(g, pol(rc, sgn * pb)), nsMap(g, pol(g.rb, sgn * pb))));
        segs = append(segs, segS(nsMapPts(g, flankPts(g, g.rb, g.ra, sgn, nPts, 0))));
    }
    else
    {
        segs = append(segs, segS(nsMapPts(g, flankPts(g, rc, g.ra, sgn, nPts, 0))));
    }
    return segs;
}

function nsTooth(g is map, Rc is number, nPts is number) returns array
{
    var lo = 0;
    var hi = g.ra;
    for (var i = 0; i < 80; i += 1)
    {
        const mid = (lo + hi) / 2;
        if (nsRadius(g, mid) > Rc)
            lo = mid;
        else
            hi = mid;
    }
    const rc = (lo + hi) / 2;
    const pa = psi(g, g.ra);
    var segs = nsSide(g, rc, -1, nPts);
    segs = append(segs, segA(nsMap(g, pol(g.ra, -pa)), nsMap(g, pol(g.ra, 0)), nsMap(g, pol(g.ra, pa))));
    const upper = nsSide(g, rc, 1, nPts);
    for (var i = size(upper) - 1; i >= 0; i -= 1)
        segs = append(segs, segReverse(upper[i]));
    const pe = segEnd(segs[size(segs) - 1]);
    const ps = segStart(segs[0]);
    const angE = atan2r(pe[1], pe[0]);
    const angS = atan2r(ps[1], ps[0]);
    segs = append(segs, segA(pe, pol(Rc, (angE + angS) / 2), ps));
    return segs;
}

// ================================================================== rack

/** Transverse rack outline, pitch line on y = 0, teeth up. extra = additional teeth on each side. */
function rackOutline(m is number, z is number, at is number, mtr is number, baseH is number, extra is number, j is number) returns map
{
    const d = j / 4;   // each flank moves in by j/4 -> tooth loses j/2 at the pitch line
    const p = PI * mtr;
    const T = p / 2;
    const ta = tanr(at);
    const h = 2.25 * m;
    const y0 = -1.25 * m;
    const len = (z - 1) * p + T + 2.5 * m * ta;
    const k0 = -extra;
    const k1 = z - 1 + extra;
    const xs = k0 * p;
    const xe = k1 * p + T + 2.5 * m * ta;
    var pts = [vector(xs, y0 - baseH), vector(xe, y0 - baseH), vector(xe, y0)];
    for (var k = k1; k >= k0; k -= 1)
    {
        const x = k * p;
        pts = append(pts, vector(x + T + 2.5 * m * ta - d, y0));
        pts = append(pts, vector(x + T + 0.25 * m * ta - d, y0 + h));
        pts = append(pts, vector(x + 2.25 * m * ta + d, y0 + h));
        pts = append(pts, vector(x + d, y0));
    }
    pts = append(pts, vector(xs, y0));
    var clean = [pts[0]];
    for (var i = 1; i < size(pts); i += 1)
    {
        const q = pts[i];
        const last = clean[size(clean) - 1];
        if (abs(q[0] - last[0]) + abs(q[1] - last[1]) > 1e-9)
            clean = append(clean, q);
    }
    clean = append(clean, pts[0]);
    var segs = [];
    for (var i = 0; i < size(clean) - 1; i += 1)
        segs = append(segs, segL(clean[i], clean[i + 1]));
    return { "segs" : segs, "len" : len };
}

// ================================================================== bevel gears

/** Tooth space of the Tredgold virtual gear (back-cone development), centred on +X. */
function bevelGap(z is number, m is number, alpha is number, delta is number, nPts is number, j is number) returns array
{
    const zv = z / cosr(delta);
    const rv = m * zv / 2;
    const g = { "z" : zv, "m" : m, "mt" : m, "an" : alpha, "at" : alpha, "X" : 0,
            "rp" : rv, "rb" : rv * cosr(alpha), "ra" : rv + m, "rf" : rv - 1.25 * m, "dpsi" : j / (4 * rv) };
    const rb = g.rb;
    const rf = g.rf;
    const ra = g.ra;
    const r0 = max(rb, rf);
    const rout = ra + 1.5 * m;
    // gap half angle = pi/zv - psi(r)
    var up = [];
    const u0 = sqrt(max(0, (r0 / rb) ^ 2 - 1));
    const u1 = sqrt((ra / rb) ^ 2 - 1);
    for (var i = 0; i < nPts; i += 1)
    {
        const u = u0 + (u1 - u0) * i / (nPts - 1);
        var r = rb * sqrt(1 + u * u);
        if (i == 0)
            r = r0;
        if (i == nPts - 1)
            r = ra;
        up = append(up, pol(r, PI / zv - psi(g, r)));
    }
    var dn = [];
    for (var q in up)
        dn = append(dn, vector(q[0], -q[1]));
    const g0 = PI / zv - psi(g, r0);
    const ga = PI / zv - psi(g, ra);
    var segs = [];
    if (rb > rf)
        segs = append(segs, segL(pol(rf, g0), pol(rb, g0)));
    segs = append(segs, segS(up));
    segs = append(segs, segL(pol(ra, ga), pol(rout, ga)));
    segs = append(segs, segA(pol(rout, ga), pol(rout, 0), pol(rout, -ga)));
    segs = append(segs, segL(pol(rout, -ga), pol(ra, -ga)));
    segs = append(segs, segS(revArr(dn)));
    if (rb > rf)
        segs = append(segs, segL(pol(rb, -g0), pol(rf, -g0)));
    segs = append(segs, segA(pol(rf, -g0), pol(rf, 0), pol(rf, g0)));
    return segs;
}

/**
 * Bevel gear with pitch cone angle delta (radians), axis Z. Built with the apex at the origin, then
 * flipped so the back face lies on the XY (Top) plane centred on the origin and the cone narrows
 * towards +Z; the apex ends at Z = returned "apex".
 * toothOnX: a tooth is centred on +X (otherwise a tooth space), so two gears can be phased to mesh.
 * beta > 0 gives spiral teeth with constant spiral angle beta on the pitch cone (logarithmic spiral),
 * hand = +1 / -1, isDouble = herringbone (spiral reverses at mid face).
 */
function buildBevel(context is Context, bid is Id, z is number, delta is number, m is number, alpha is number,
    ratio is number, nPts is number, toothOnX is boolean, boreD is number, label is string, j is number,
    beta is number, hand is number, isDouble is boolean, stepDeg is number) returns map
{
    const cd = cosr(delta);
    const sd = sinr(delta);
    const A0 = m * z / 2 / sd;                       // cone distance
    const F = ratio * A0;
    const k = (A0 - F) / A0;
    const rp = m * z / 2;
    const H = A0 * cd;

    // ---- blank (revolved) in the XZ half plane; b = back-cone direction (cd, -sd)
    const P = vector(rp, H);
    const bv = vector(cd, -sd);
    const TL = P + bv * m;
    const RL = P - bv * (1.25 * m);
    const TS = TL * k;
    const RS = RL * k;
    const Q = P - bv * (2.25 * m);
    const Apt = vector(0, RS[1]);
    const Bpt = vector(0, Q[1]);
    const blankSk = bid + "blanksk";
    sketchSegs(context, blankSk, plane(vector(0, 0, 0) * millimeter, vector(0, -1, 0), vector(1, 0, 0)), [
                segL(TL, TS), segL(TS, RS), segL(RS, Apt), segL(Apt, Bpt), segL(Bpt, Q), segL(Q, TL)
            ], 0, 1);
    opRevolve(context, bid + "blank", { "entities" : qSketchRegion(blankSk),
                "axis" : line(vector(0, 0, 0) * millimeter, vector(0, 0, 1)), "angleForward" : 2 * PI * radian });
    opDeleteBodies(context, bid + "delblank", { "entities" : qCreatedBy(blankSk, EntityType.BODY) });
    const blank = solidsOf(bid + "blank");

    // ---- tooth-space cutter: back-cone tooth space lofted toward the apex
    const gap = bevelGap(z, m, alpha, delta, nPts, j);
    const Cz = H + rp * sd / cd;                     // back-cone apex on the axis
    const gdir = vector(sd, 0, cd);
    const bdir = vector(cd, 0, -sd);
    const s1 = 1 + 2 * m / A0;
    const s2 = max(0.05, k - 2 * m / A0);
    // spiral: sections turned about the axis by phi(s) = lnTw * ln(s), s = distance from apex / A0.
    // On the developed pitch cone this is a logarithmic spiral with constant angle beta to the generators.
    const lnTw = hand * tanr(beta) / sd;
    var cutter;
    if (!isDouble || beta < 1e-9)
    {
        const sec = spiralSections(s1, s2, lnTw, 0, stepDeg);
        cutter = bevelCutter(context, bid + "cutA", gap, Cz, gdir, bdir, sec.s, sec.phi);
    }
    else
    {
        const smid = (1 + k) / 2;                    // middle of the face width
        const outer = spiralSections(s1, smid, lnTw, 0, stepDeg);
        const inner = spiralSections(smid, s2, lnTw, smid, stepDeg);
        const ca = bevelCutter(context, bid + "cutA", gap, Cz, gdir, bdir, outer.s, outer.phi);
        const cb = bevelCutter(context, bid + "cutB", gap, Cz, gdir, bdir, inner.s, inner.phi);
        opBoolean(context, bid + "cutU", { "tools" : qUnion([ca, cb]), "operationType" : BooleanOperationType.UNION });
        cutter = qUnion([solidsOf(bid + "cutA"), solidsOf(bid + "cutB")]);
    }
    const axis = line(vector(0, 0, 0) * millimeter, vector(0, 0, 1));
    if (toothOnX)
        opTransform(context, bid + "phase", { "bodies" : cutter, "transform" : rotationAround(axis, (PI / z) * radian) });
    const copies = circularCopies(context, bid + "pat", cutter, z);
    opBoolean(context, bid + "cut", { "targets" : blank, "tools" : qUnion([cutter, copies]),
                "operationType" : BooleanOperationType.SUBTRACTION });
    const body = solidsOf(bid);
    var note = "";
    if (boreD > 0)
        note = boreHole(context, bid + "bore", body, boreD, RS[0], m, 0, Q[1] + m, label);
    // flip: back face (z = Q[1]) onto the Top plane, apex up at z = Q[1]
    opTransform(context, bid + "flip", { "bodies" : body,
                "transform" : transform(vector(0, 0, Q[1]) * millimeter) *
                    rotationAround(line(vector(0, 0, 0) * millimeter, vector(1, 0, 0)), PI * radian) });
    return { "q" : body, "note" : note, "apex" : Q[1] };
}

/** Rotate a 3D direction about the Z axis by a (radians). */
function rotZ3(v is Vector, a is number) returns Vector
{
    const c = cosr(a);
    const s = sinr(a);
    return vector(c * v[0] - s * v[1], s * v[0] + c * v[1], v[2]);
}

/** Spiral turn angle at cone scale s; mirrorAt > 0 reverses the spiral beyond that scale (double helix). */
function spiralPhi(s is number, lnTw is number, mirrorAt is number) returns number
{
    if (mirrorAt > 0)
        return lnTw * (2 * log(mirrorAt) - log(s));
    return lnTw * log(s);
}

/** Section scales and turn angles for one cutter loft from scale sa to sb. */
function spiralSections(sa is number, sb is number, lnTw is number, mirrorAt is number, stepDeg is number) returns map
{
    var n = 2;
    if (abs(lnTw) > 1e-12)
        n = max(5, ceil(abs(spiralPhi(sb, lnTw, mirrorAt) - spiralPhi(sa, lnTw, mirrorAt)) * 180 / PI / stepDeg) + 1);
    if (n > 240)
        throw regenError("Spiral twist too large: reduce the helix angle or the face width.", ["helixAngle"]);
    var ss = [];
    var ph = [];
    for (var i = 0; i < n; i += 1)
    {
        const sc = sa + (sb - sa) * i / (n - 1);
        ss = append(ss, sc);
        ph = append(ph, spiralPhi(sc, lnTw, mirrorAt));
    }
    return { "s" : ss, "phi" : ph };
}

/** Loft the back-cone tooth space through sections at scales sList, each turned phiList[i] about Z. */
function bevelCutter(context is Context, cid is Id, gap is array, Cz is number, gdir is Vector, bdir is Vector,
    sList is array, phiList is array) returns Query
{
    var profiles = [];
    var sketches = [];
    for (var i = 0; i < size(sList); i += 1)
    {
        const sid = cid + ("s" ~ i);
        const pl = plane(vector(0, 0, Cz * sList[i]) * millimeter, rotZ3(gdir, phiList[i]), rotZ3(bdir, phiList[i]));
        profiles = append(profiles, sketchSegs(context, sid, pl, gap, 0, sList[i]));
        sketches = append(sketches, qCreatedBy(sid, EntityType.BODY));
    }
    opLoft(context, cid + "loft", { "profileSubqueries" : profiles, "bodyType" : ToolBodyType.SOLID });
    opDeleteBodies(context, cid + "del", { "entities" : qUnion(sketches) });
    return solidsOf(cid + "loft");
}

// ================================================================== worm

/** Transverse section of a single-start worm with straight-sided (ZA) axial profile, thread centred on +X. */
function wormSection(m is number, alpha is number, rCore is number, nPts is number, j is number) returns array
{
    const rw = rCore + 1.25 * m;
    const rtip = rw + m;
    var up = [];
    var dn = [];
    for (var i = 0; i < nPts; i += 1)
    {
        var r = rCore + (rtip - rCore) * i / (nPts - 1);
        if (i == 0)
            r = rCore;
        if (i == nPts - 1)
            r = rtip;
        const th = wormTheta(m, alpha, rw, r, j);
        up = append(up, pol(r, th));
        dn = append(dn, pol(r, -th));
    }
    const tc = wormTheta(m, alpha, rw, rCore, j);
    const tt = wormTheta(m, alpha, rw, rtip, j);
    return [
            segS(up),
            segA(pol(rtip, tt), pol(rtip, 0), pol(rtip, -tt)),
            segS(revArr(dn)),
            segA(pol(rCore, -tc), pol(rCore, PI), pol(rCore, tc))
        ];
}

/**
 * Angular half-extent of the thread at radius r (axial half thickness / lead * 2 pi).
 * j thins the thread by j/2 axially at the pitch line (negative j makes it fatter).
 */
function wormTheta(m is number, alpha is number, rw is number, r is number, j is number) returns number
{
    return PI / 2 - 2 * (r - rw) * tanr(alpha) / m - j / (2 * m);
}

/** Worm in local coordinates: axis +Z, centred on z = 0, thread centred on +X at z = 0. */
function makeWorm(context is Context, wid is Id, m is number, alpha is number, rCore is number,
    leads is number, lh is number, nPts is number, stepDeg is number, j is number) returns Query
{
    const rw = rCore + 1.25 * m;
    if (wormTheta(m, alpha, rw, rCore, j) >= PI)
        throw regenError("Pressure angle (or negative backlash on the hob) too large for the worm thread.", ["pressureAngle"]);
    if (wormTheta(m, alpha, rw, rw + m, j) <= 0.02)
        throw regenError("Backlash allowance too large: the worm thread would have no top land.", ["backlash"]);
    const p = PI * m;
    const segs = wormSection(m, alpha, rCore, nPts, j);
    const zs = -leads * p / 2;
    const piece = makePrism(context, wid + "lead", segs, zs, p, lh * 2 * PI * zs / p, lh * 2 * PI, stepDeg);
    if (leads > 1)
    {
        var xf = [];
        var names = [];
        for (var k = 1; k < leads; k += 1)
        {
            xf = append(xf, transform(vector(0, 0, k * p) * millimeter));
            names = append(names, "l" ~ k);
        }
        opPattern(context, wid + "pat", { "entities" : piece, "transforms" : xf, "instanceNames" : names });
        opBoolean(context, wid + "union", { "tools" : qUnion([piece, solidsOf(wid + "pat")]),
                    "operationType" : BooleanOperationType.UNION });
    }
    return solidsOf(wid);
}