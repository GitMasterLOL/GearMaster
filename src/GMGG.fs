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
 * Not in GF: Timing belt pulley (GT2 2 mm, 3 mm and 5 mm), with optional flanges,
 * hub, bore and set screw hole.
 * Not in GF: Hypoid gear pair (ring and pinion) with an adjustable axis offset.
 * Shared options: Metric (module) or English (diametral pitch), pressure angle
 * 14.5-30 deg, Radial or Normal helical system, clockwise (left-hand) twist,
 * Fast compute, and the spec text as feature info / optional label sketch.
 * Additions over GF: backlash allowance, clearance on standard internal gears,
 * placement on a mate connector, optional centre bore, named parts, meshed
 * placement of worm drives, single bevel gears with any pitch cone angle,
 * GT2 timing belt pulleys, hypoid ring and pinion pairs.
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
    WORM,
    annotation { "Name" : "Timing belt pulley" }
    PULLEY,
    annotation { "Name" : "Hypoid gear pair" }
    HYPOID
}

export enum GMGGHypoidOutput
{
    annotation { "Name" : "Both" }
    BOTH,
    annotation { "Name" : "Ring only" }
    RING,
    annotation { "Name" : "Pinion only" }
    PINION
}

export enum GMGGBeltProfile
{
    annotation { "Name" : "GT2 2 mm (2GT)" }
    GT2_2MM,
    annotation { "Name" : "GT2 3 mm (3GT)" }
    GT2_3MM,
    annotation { "Name" : "GT2 5 mm (5GT)" }
    GT2_5MM
}

export enum GMGGFlanges
{
    annotation { "Name" : "None" }
    NONE,
    annotation { "Name" : "Both sides" }
    BOTH,
    annotation { "Name" : "Bottom only" }
    BOTTOM,
    annotation { "Name" : "Top only" }
    TOP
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
const PULLEY_WIDTH_BOUNDS = { (millimeter) : [0.1, 7, 1e5], (centimeter) : 0.7, (inch) : 0.25 } as LengthBoundSpec;
const FLANGE_THICK_BOUNDS = { (millimeter) : [0.1, 1, 1e4], (centimeter) : 0.1, (inch) : 0.04 } as LengthBoundSpec;
const FLANGE_HEIGHT_BOUNDS = { (millimeter) : [0.1, 1.5, 1e4], (centimeter) : 0.15, (inch) : 0.06 } as LengthBoundSpec;
const HUB_DIA_BOUNDS = { (millimeter) : [1, 16, 1e5], (centimeter) : 1.6, (inch) : 0.625 } as LengthBoundSpec;
const HUB_HEIGHT_BOUNDS = { (millimeter) : [0.5, 7, 1e5], (centimeter) : 0.7, (inch) : 0.25 } as LengthBoundSpec;
const SCREW_BOUNDS = { (millimeter) : [0.5, 3, 100], (centimeter) : 0.3, (inch) : 0.125 } as LengthBoundSpec;
const PINION_TEETH_BOUNDS = { (unitless) : [5, 10, 100] } as IntegerBoundSpec;
const RING_TEETH_BOUNDS = { (unitless) : [12, 41, 250] } as IntegerBoundSpec;
const HYPOID_OFFSET_BOUNDS = { (millimeter) : [0, 5, 1e4], (centimeter) : 0.5, (inch) : 0.2 } as LengthBoundSpec;
const RING_SPIRAL_BOUNDS = { (degree) : [0, 30, 45] } as AngleBoundSpec;
const RING_BORE_BOUNDS = { (millimeter) : [0.01, 20, 1e5], (centimeter) : 2, (inch) : 0.75 } as LengthBoundSpec;
const GROOVE_CLEAR_BOUNDS = { (millimeter) : [0, 0, 1], (centimeter) : 0, (inch) : 0 } as LengthBoundSpec;

// ------------------------------------------------------------------ feature

annotation { "Feature Type Name" : "GearMaster Gear Generator",
        "Feature Name Template" : "GMGG",
        "Icon" : ICON::BLOB_DATA,
        "Description Image" : ICON::BLOB_DATA,
        "Feature Type Description" : "GMGG: spur, helical, double helical, profile-shifted, internal, rack, bevel (straight or spiral) and worm gears, hypoid ring and pinion pairs, and GT2 timing belt pulleys. Based on the GF Gear Generator for Fusion." }
export const gearMasterGearGenerator = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Gear type" }
        definition.gearType is GMGGGearType;

        if (definition.gearType == GMGGGearType.PULLEY)
        {
            annotation { "Name" : "Belt profile" }
            definition.beltProfile is GMGGBeltProfile;
        }
        else
        {
            annotation { "Name" : "Standard", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.standard is GMGGStandard;

            if (definition.standard == GMGGStandard.METRIC)
            {
                annotation { "Name" : "Module", "Description" : "0.05 to 200 mm." }
                isLength(definition.module, MODULE_BOUNDS);
            }
            else
            {
                annotation { "Name" : "Diametral pitch (teeth per inch)", "Description" : "0.1 to 600." }
                isReal(definition.diametralPitch, DP_BOUNDS);
            }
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
            annotation { "Name" : "Number of rack teeth", "Description" : "1 to 1000." }
            isInteger(definition.rackTeeth, RACK_TEETH_BOUNDS);
        }
        else if (definition.gearType == GMGGGearType.HYPOID)
        {
            annotation { "Name" : "Pinion teeth", "Description" : "5 to 100." }
            isInteger(definition.pinionTeeth, PINION_TEETH_BOUNDS);

            annotation { "Name" : "Ring gear teeth", "Description" : "12 to 250, and at least as many as the pinion." }
            isInteger(definition.ringTeeth, RING_TEETH_BOUNDS);

            annotation { "Name" : "Axis offset",
                        "Description" : "Distance between the pinion's axis and the ring gear's axis. 0 = the axes cross (a spiral bevel pair). A larger offset gives a bigger pinion with steeper teeth and more sliding. Car axles use roughly 10-20% of the ring diameter. At most a quarter of the ring diameter, less for some settings: the feature info shows the limit." }
            isLength(definition.hypoidOffset, HYPOID_OFFSET_BOUNDS);

            annotation { "Name" : "Ring spiral angle", "Description" : "Spiral angle of the ring gear's teeth at mid face. The pinion's angle follows from this and the offset; the feature info shows it. 0 to 45 deg." }
            isAngle(definition.ringSpiral, RING_SPIRAL_BOUNDS);

            annotation { "Name" : "Left-hand pinion", "Default" : true,
                        "Description" : "On: left-hand pinion and right-hand ring gear, the usual car arrangement. Off: the mirror image. The pinion moves to the other side of the ring's axis, because each hand only works with the offset on one side." }
            definition.leftPinion is boolean;

            annotation { "Name" : "Parts to create", "UIHint" : UIHint.HORIZONTAL_ENUM }
            definition.hypoidOutput is GMGGHypoidOutput;
        }
        else
        {
            annotation { "Name" : "Number of teeth", "Description" : "6 to 250." }
            isInteger(definition.teeth, TEETH_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.BEVEL)
        {
            annotation { "Name" : "Bevel angle (pitch cone)",
                        "Description" : "Angle between the gear axis and its pitch cone. Two meshing gears' angles add up to the shaft angle; for 90 deg shafts use atan(teeth / mating teeth). 45 deg = miter gear. 2 to 88 deg." }
            isAngle(definition.coneAngle, CONE_BOUNDS);
        }

        if (definition.gearType != GMGGGearType.PULLEY)
        {
            annotation { "Name" : "Pressure angle", "Description" : "14.5 to 30 deg. Large angles make the teeth pointed and close the gaps between them; the feature then says which angle still works." }
            isAngle(definition.pressureAngle, PA_BOUNDS);
        }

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
            annotation { "Name" : "Worm length", "Description" : "Rounded to whole thread turns, at most 400 of them." }
            isLength(definition.wormLength, WORM_LEN_BOUNDS);

            annotation { "Name" : "Worm drive radius", "Description" : "Root (core) radius of the worm. Pitch radius = this + 1.25 x module. At least 0.1 x module." }
            isLength(definition.wormRadius, THICK_BOUNDS);

            annotation { "Name" : "Worm gear height", "Description" : "Face width of the worm wheel." }
            isLength(definition.wheelHeight, HEIGHT_BOUNDS);
        }
        if (definition.gearType == GMGGGearType.PULLEY)
        {
            annotation { "Name" : "Toothed width", "Description" : "Length of the toothed section along Z. About the belt width + 1 mm." }
            isLength(definition.pulleyWidth, PULLEY_WIDTH_BOUNDS);

            annotation { "Name" : "Flanges", "Default" : GMGGFlanges.BOTH }
            definition.pulleyFlanges is GMGGFlanges;

            if (definition.pulleyFlanges != GMGGFlanges.NONE)
            {
                annotation { "Name" : "Flange thickness" }
                isLength(definition.flangeThickness, FLANGE_THICK_BOUNDS);

                annotation { "Name" : "Flange height", "Description" : "How far the flanges stand above the pulley's outside diameter." }
                isLength(definition.flangeHeight, FLANGE_HEIGHT_BOUNDS);
            }

            annotation { "Name" : "Hub", "Default" : false,
                        "Description" : "Plain cylinder on top of the pulley, e.g. for a set screw." }
            definition.pulleyHub is boolean;

            if (definition.pulleyHub)
            {
                annotation { "Name" : "Hub diameter", "Description" : "Must be larger than the bore." }
                isLength(definition.hubDiameter, HUB_DIA_BOUNDS);

                annotation { "Name" : "Hub height" }
                isLength(definition.hubHeight, HUB_HEIGHT_BOUNDS);

                annotation { "Name" : "Set screw hole", "Default" : false,
                            "Description" : "Radial hole along +X through one side of the hub, at mid-height." }
                definition.setScrew is boolean;

                if (definition.setScrew)
                {
                    annotation { "Name" : "Set screw hole diameter", "Description" : "For example 2.5 mm to tap M3, or 3.2 mm for a heat-set insert or a nut trap. At most 0.9 x the hub height and hub diameter." }
                    isLength(definition.setScrewDiameter, SCREW_BOUNDS);
                }
            }
        }

        // ---- profile shift
        if (definition.gearType == GMGGGearType.SPUR || definition.gearType == GMGGGearType.HELICAL)
        {
            annotation { "Name" : "Profile shift coefficient X", "Description" : "-1 to 1." }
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
            annotation { "Name" : "Helix angle", "Description" : "For bevel gears: the spiral angle on the pitch cone. 0 to 89 deg (bevel gears up to 75). How far it can go depends on the height and tooth count: the feature info shows the limit." }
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

        // ---- bevel, hypoid
        if (definition.gearType == GMGGGearType.BEVEL || definition.gearType == GMGGGearType.HYPOID)
        {
            annotation { "Name" : "Face width / cone distance", "Description" : "0.1 to 0.5; about 1/3 is usual." }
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
            definition.gearType == GMGGGearType.BEVEL || definition.gearType == GMGGGearType.WORM ||
            definition.gearType == GMGGGearType.PULLEY)
        {
            annotation { "Name" : "Center bore", "Default" : false }
            definition.addBore is boolean;

            if (definition.addBore)
            {
                annotation { "Name" : "Bore diameter", "Description" : "Clamped so a rim is left under the teeth: root diameter - 2 x module for gears, groove bottom diameter - 2 x tooth depth (at least 1 mm) for pulleys. The feature warns when it is reduced." }
                isLength(definition.boreDiameter, BORE_BOUNDS);
            }
        }

        if (definition.gearType == GMGGGearType.HYPOID)
        {
            annotation { "Name" : "Ring gear bore", "Default" : false }
            definition.addRingBore is boolean;

            if (definition.addRingBore)
            {
                annotation { "Name" : "Ring gear bore diameter", "Description" : "Clamped to leave one module of material inside the teeth; the feature warns when it is reduced." }
                isLength(definition.ringBoreDiameter, RING_BORE_BOUNDS);
            }

            annotation { "Name" : "Pinion bore", "Default" : false }
            definition.addPinionBore is boolean;

            if (definition.addPinionBore)
            {
                annotation { "Name" : "Pinion bore diameter", "Description" : "Clamped to leave one module of material under the teeth at the small end; the feature warns when it is reduced." }
                isLength(definition.pinionBoreDiameter, BORE_BOUNDS);
            }
        }

        // ---- general
        if (definition.gearType == GMGGGearType.PULLEY)
        {
            annotation { "Name" : "Groove clearance",
                        "Description" : "Makes every groove this much wider on each side and this much deeper. 0 = the belt tooth shape; 0.05-0.1 mm helps if a printed pulley grips the belt too tightly. The feature info shows the largest value for your tooth count." }
            isLength(definition.grooveClearance, GROOVE_CLEAR_BOUNDS);
        }
        else
        {
            annotation { "Name" : "Backlash allowance",
                        "Description" : "Thins every tooth by half this value at the pitch circle (transverse plane). Give both mating parts the same value to get this total backlash. 0 = theoretical zero-backlash geometry. The feature info shows the largest value for your settings." }
            isLength(definition.backlash, BACKLASH_BOUNDS);

            annotation { "Name" : "Fast compute", "Default" : true,
                        "Description" : "Fewer points per involute and fewer loft sections. Turn off for final, high-resolution geometry." }
            definition.fastCompute is boolean;
        }

        annotation { "Name" : "Spec label sketch", "Default" : false,
                    "Description" : "Adds a sketch with the gear specification text (GF's 'ficha tecnica')." }
        definition.specLabel is boolean;

        annotation { "Name" : "Location (mate connector)", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
        definition.location is Query;
    }
    {
        try
        {
            buildGear(context, id, definition);
        }
        catch (e)
        {
            // our own messages pass through; anything else gets one that a user can act on
            if (e is map && e.gmgg == true)
                throw e;
            throw kernelStop("build this gear");
        }
    });

function buildGear(context is Context, id is Id, definition is map)
{
    const isPulley = definition.gearType == GMGGGearType.PULLEY;
    const fast = isPulley || definition.fastCompute;   // pulleys are all arcs: nothing to refine
    const nPts = fast ? 7 : 15;          // points per involute flank
    const step = fast ? 30 : 15;         // degrees of twist between loft sections
    const wormStep = fast ? 20 : 12;     // degrees between worm loft sections

    // ---- module (mm) and spec text
    var m;
    var modText;
    if (isPulley)
    {
        m = beltProfile(definition.beltProfile).p / PI;   // module equivalent, only used for the label size
        modText = "";
    }
    else if (definition.standard == GMGGStandard.METRIC)
    {
        m = definition.module / millimeter;
        modText = "m=" ~ rnd(m, 4) ~ "mm";
    }
    else
    {
        m = 25.4 / definition.diametralPitch;
        modText = "DP=" ~ rnd(definition.diametralPitch, 4);
    }
    const alpha = isPulley ? 0 : definition.pressureAngle / radian;
    const bl = isPulley ? 0 : definition.backlash / millimeter;   // total backlash allowance per mating pair
    const paText = isPulley ? "" : "PA=" ~ rnd(definition.pressureAngle / degree, 2) ~ "deg";
    const axisZ = line(vector(0, 0, 0) * millimeter, vector(0, 0, 1));

    var parts = [];      // [{ "q" : Query, "name" : string }]
    var spec = "";
    var labelOffset = 0; // mm, where the optional label goes (below the part)
    var warnText = "";   // shown as a feature warning
    var noteText = "";   // appended to the spec info
    var limits = "";     // the largest values that still work, appended to the spec info

    // ============================================================ SPUR
    if (definition.gearType == GMGGGearType.SPUR)
    {
        const z = definition.teeth;
        const h = definition.height / millimeter;
        const X = definition.profileShift;
        const design = { "kind" : "external", "z" : z, "m" : m, "alpha" : alpha, "beta" : 0, "normalSys" : false, "X" : X, "j" : bl,
                "h" : h, "isDouble" : false, "stepDeg" : step };
        requireBuildable(design, ["j", "alpha", "X", "z"]);
        const g = gearParams(z, m, alpha, 0, false, X, bl);
        limits = limitsNote(design, { "j" : 10 }, boreLimit(g.rf - m));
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
        const design = { "kind" : "external", "z" : z, "m" : m, "alpha" : alpha, "beta" : beta, "normalSys" : normalSys, "X" : X, "j" : bl,
                "h" : h, "isDouble" : definition.doubleHelical, "stepDeg" : step };
        requireBuildable(design, ["j", "beta", "h", "alpha", "X", "z"]);
        const g = gearParams(z, m, alpha, beta, normalSys, X, bl);
        limits = limitsNote(design, { "j" : 10, "beta" : 89 * PI / 180 }, boreLimit(g.rf - m));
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
            joinAll(context, pid, "union", root, qUnion([tooth, copies]), "join the teeth to the gear");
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
        const design = { "kind" : "internal", "nonStd" : nonStd, "z" : z, "m" : m, "alpha" : alpha, "beta" : beta, "normalSys" : normalSys, "X" : 0,
                "j" : bl, "h" : h, "isDouble" : isDouble, "stepDeg" : step };
        requireBuildable(design, helical ? ["j", "beta", "h", "alpha", "z"] : ["j", "alpha", "z"]);
        limits = limitsNote(design, helical ? { "j" : 10, "beta" : 89 * PI / 180 } : { "j" : 10 }, "");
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
                cutAll(context, pid, "cut", ring, voidBody, "cut the internal teeth");
            }
            else
            {
                const core = makeCylinder(context, pid + "core", gv.rf, -1, h + 2);
                const tooth = makeHelicalElement(context, pid + "tooth", extTooth(gv, nPts), h,
                    twistPerMm, isDouble, step);
                const copies = circularCopies(context, pid + "pat", tooth, z);
                cutAll(context, pid, "cut", ring, qUnion([core, tooth, copies]), "cut the internal teeth");
            }
        }
        else
        {
            // GF non-standard internal gear: ring from ra to ra + thickness with convex
            // (external-style) involute teeth pointing inwards.
            const hole = makeCylinder(context, pid + "hole", g.ra, -1, h + 2);
            cutAll(context, pid, "ringcut", ring, hole, "hollow out the ring");
            const Rc = min(g.ra + 0.5 * t, g.ra + 0.9 * g.rf);
            const tooth = makeHelicalElement(context, pid + "tooth", nsTooth(g, Rc, nPts), h,
                twistPerMm, isDouble, step);
            const copies = circularCopies(context, pid + "pat", tooth, z);
            joinAll(context, pid, "union", ring, qUnion([tooth, copies]), "join the teeth to the ring");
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
        const design = { "kind" : "rack", "m" : m, "alpha" : alpha, "beta" : beta, "normalSys" : normalSys, "j" : bl, "W" : W };
        requireBuildable(design, helical ? ["j", "alpha", "beta", "W"] : ["j", "alpha"]);
        limits = limitsNote(design, helical ? { "j" : 10, "beta" : 89 * PI / 180 } : { "j" : 10 }, "");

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
                joinAll(context, pid, "halves", solidsOf(pid + "ext"), solidsOf(pid + "mir"), "join the two halves of the rack");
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
            if (!tryBoolean(context, pid + "trim", { "tools" : qUnion([solidsOf(pid + "ext"), solidsOf(pid + "mir"), solidsOf(pid + "boxext")]),
                        "operationType" : BooleanOperationType.INTERSECTION }))
                throw kernelStop("trim the ends of the rack");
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
        const design = { "kind" : "bevel", "z" : z, "m" : m, "alpha" : alpha, "delta" : delta, "beta" : beta, "j" : bl, "ratio" : ratio,
                "isDouble" : isDouble, "stepDeg" : step };
        requireBuildable(design, helical ? ["j", "alpha", "beta", "ratio", "z"] : ["j", "alpha", "z"]);
        limits = limitsNote(design, helical ? { "j" : 10, "beta" : 89 * PI / 180 } : { "j" : 10 },
            boreLimit(((m * z / 2) - 1.25 * m * cosr(delta)) * (1 - ratio) - m));
        // back face on the Top plane, centred on the origin, cone narrowing towards +Z, a tooth on +X
        const res = buildBevel(context, id + "gear", z, delta, m, alpha, ratio, nPts, true, boreD, "Gear", bl,
            beta, hand, isDouble, step);
        warnText = joinNote(warnText, res.note);
        const virtual = bevelVirtualGear(z, m, alpha, delta, bl);
        if (psi(virtual, virtual.ra) < 0)
            warnText = joinNote(warnText, "The teeth come to a point, so they end up a little lower than usual");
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
        if (rCore < 0.1 * m)
            throw stopWith("The worm's core is too thin for its thread. To fix it: worm drive radius of at least " ~ rnd(ceil(100 * m) / 1000, 3) ~ " mm.", ["wormRadius"]);
        const design = { "kind" : "worm", "z" : z, "m" : m, "alpha" : alpha, "j" : bl, "rCore" : rCore, "L" : L,
                "isHobbed" : definition.wormType == GMGGWormType.HOBBED };
        requireBuildable(design, ["j", "alpha", "L", "z"]);
        const g = gearParams(z, m, alpha, gamma, false, 0, bl);
        limits = limitsNote(design, { "j" : 10, "alpha" : 30 * PI / 180 }, definition.wormOutput == GMGGWormOutput.WORM ? "" : boreLimit(g.rf - m));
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
                joinAll(context, pid, "union", root, qUnion([tooth, copies]), "join the teeth to the gear");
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
                cutAll(context, pid, "cut", blank, qUnion([cq, solidsOf(pid + "hob")]), "cut the worm wheel's teeth");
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

    // ============================================================ PULLEY
    else if (definition.gearType == GMGGGearType.PULLEY)
    {
        const bp = beltProfile(definition.beltProfile);
        const z = definition.teeth;
        const W = definition.pulleyWidth / millimeter;
        const clr = definition.grooveClearance / millimeter;
        const design = { "kind" : "pulley", "belt" : bp, "z" : z, "clr" : clr };
        requireBuildable(design, ["clr", "z"]);
        const pg = pulleyGroove(bp, z, clr);
        const wall = max(1, bp.h);                   // material kept between the grooves and the bore
        limits = limitsNote(design, { "clr" : 1 }, boreLimit(pg.rBottom - wall));
        const pid = id + "gear";
        const flanges = definition.pulleyFlanges;
        const tf = flanges == GMGGFlanges.NONE ? 0 : definition.flangeThickness / millimeter;
        const rFl = flanges == GMGGFlanges.NONE ? 0 : pg.ro + definition.flangeHeight / millimeter;
        const hub = definition.pulleyHub;
        const rHub = hub ? definition.hubDiameter / millimeter / 2 : 0;
        const hHub = hub ? definition.hubHeight / millimeter : 0;

        // stacked up from Z = 0: bottom flange, toothed section, top flange, hub
        var zc = 0;
        var pieces = [];
        if (flanges == GMGGFlanges.BOTH || flanges == GMGGFlanges.BOTTOM)
        {
            pieces = append(pieces, makeCylinder(context, pid + "flangeB", rFl, zc, tf));
            zc += tf;
        }
        const zTeeth = zc;
        pieces = append(pieces, makePrism(context, pid + "body", pulleyOutline(pg), zTeeth, W, 0, 0, step));
        zc += W;
        if (flanges == GMGGFlanges.BOTH || flanges == GMGGFlanges.TOP)
        {
            pieces = append(pieces, makeCylinder(context, pid + "flangeT", rFl, zc, tf));
            zc += tf;
        }
        const zHub = zc;
        if (hub)
        {
            pieces = append(pieces, makeCylinder(context, pid + "hub", rHub, zHub, hHub));
            zc += hHub;
        }
        const total = zc;
        if (size(pieces) > 1)
            joinAll(context, pid, "union", pieces[0], qUnion(subArray(pieces, 1)), "join the pulley's parts");
        const body = solidsOf(pid);

        var boreUsed = 0;
        if (definition.addBore)
        {
            // keep a wall of at least the tooth depth (and 1 mm) under the grooves
            const maxD = floor(2 * (pg.rBottom - wall) * 1000) / 1000;
            const res = boreHoleMax(context, pid + "bore", body, definition.boreDiameter / millimeter, maxD, -1, total + 2,
                "Pulley", "groove bottom dia - 2 x " ~ rnd(wall, 3) ~ " mm wall");
            warnText = joinNote(warnText, res.note);
            boreUsed = res.d;
        }
        if (hub && rHub < boreUsed / 2 + 0.2)
            throw stopWith("The bore would cut the whole hub away. To fix it: hub diameter of at least " ~ rnd(boreUsed + 0.4, 3) ~ " mm.", ["hubDiameter"]);
        if (hub && definition.setScrew)
        {
            const ds = definition.setScrewDiameter / millimeter;
            if (ds > 0.9 * min(hHub, 2 * rHub))
                throw stopWith("The set screw hole does not fit in the hub. To fix it: set screw hole up to " ~ rnd(roundInside(0.9 * min(hHub, 2 * rHub)), 4) ~
                        " mm, or a hub at least " ~ rnd(ds / 0.9 + 0.005, 2) ~ " mm high and wide.", ["setScrewDiameter", "hubHeight", "hubDiameter"]);
            const sid = pid + "screwSk";
            var sk = newSketchOnPlane(context, sid, { "sketchPlane" : plane(vector(0, 0, zHub + hHub / 2) * millimeter, vector(1, 0, 0), vector(0, 1, 0)) });
            skCircle(sk, "c", { "center" : vector(0, 0) * millimeter, "radius" : ds / 2 * millimeter });
            skSolve(sk);
            opExtrude(context, pid + "screw", { "entities" : qSketchRegion(sid), "direction" : vector(1, 0, 0),
                        "endBound" : BoundingType.BLIND, "endDepth" : (rHub + 1) * millimeter });
            opDeleteBodies(context, pid + "screwDel", { "entities" : qCreatedBy(sid, EntityType.BODY) });
            const tool = solidsOf(pid + "screw");
            cutAll(context, pid, "screwCut", qSubtraction(body, tool), tool, "cut the set screw hole");
        }

        spec = bp.name ~ " z=" ~ z ~ " Pitch dia=" ~ rnd(2 * pg.rp, 3) ~ "mm OD=" ~ rnd(2 * pg.ro, 3) ~ "mm Toothed width=" ~
            rnd(W, 3) ~ "mm Belt centre at Z=" ~ rnd(zTeeth + W / 2, 3) ~ "mm" ~
            (clr > 0 ? " Groove clearance=" ~ rnd(clr, 3) ~ "mm" : "");
        parts = append(parts, { "q" : body, "name" : bp.name ~ " pulley z" ~ z });
        labelOffset = max(max(pg.ro, rFl), rHub);
    }

    // ============================================================ HYPOID
    else if (definition.gearType == GMGGGearType.HYPOID)
    {
        const z1 = definition.pinionTeeth;
        const z2 = definition.ringTeeth;
        const off = definition.hypoidOffset / millimeter;
        const b2 = definition.ringSpiral / radian;
        const hs = definition.leftPinion ? -1 : 1;
        if (z2 < z1)
            throw stopWith("The ring gear needs at least as many teeth as the pinion (" ~ z1 ~ ").", ["ringTeeth", "pinionTeeth"]);
        const design = { "kind" : "hypoid", "z1" : z1, "z2" : z2, "m" : m, "off" : off, "alpha" : alpha, "b2" : b2,
                "ratio" : definition.faceWidthRatio, "j" : bl, "deep" : false };
        requireBuildable(design, ["off", "alpha", "j", "b2", "ratio"]);
        const g = hypoidDesign(z1, z2, m, off, alpha, b2, definition.faceWidthRatio, bl);
        const pinionSpiral = g.p.b1 * 180 / PI;
        const ringShape = hypoidRingBlank(g);
        const blank = hypoidPinionBlank(g);
        const pinionRoot = hypoidRadius(g, blank.bi[0], g.kCut).r;     // under the teeth at the small end
        limits = limitsNote(design, { "off" : 0.25 * m * z2, "j" : 10 },
            "ring " ~ boreLimit(ringShape.rToe - m) ~ ", pinion " ~ boreLimit(pinionRoot - m));
        const axisHeight = -ringShape.zBack;         // pinion axis above the ring's back face

        if (definition.hypoidOutput != GMGGHypoidOutput.PINION)
        {
            const rid = id + "ring";
            makeHypoidRing(context, rid, g, ringShape.pts, hs, nPts, fast ? 5 : 9);
            const ring = solidsOf(rid);
            opTransform(context, rid + "up", { "bodies" : ring, "transform" : transform(vector(0, 0, axisHeight) * millimeter) });
            if (definition.addRingBore)
                warnText = joinNote(warnText, boreHoleMax(context, rid + "bore", ring, definition.ringBoreDiameter / millimeter,
                            floor(2 * (ringShape.rToe - m) * 1000) / 1000, -1, ringShape.zTop + axisHeight + 2, "Ring gear", "inner root dia - 2 x module").note);
            parts = append(parts, { "q" : ring, "name" : "Hypoid ring gear z" ~ z2 ~ " " ~ modText ~ (definition.leftPinion ? " RH" : " LH") });
        }
        if (definition.hypoidOutput != GMGGHypoidOutput.RING)
        {
            const pid = id + "pinion";
            if (blank.pointed)
                warnText = joinNote(warnText, "Pinion teeth would be pointed, so their tips are lowered");
            makeHypoidPinion(context, pid, g, blank, hs, nPts, wormStep);
            const pinion = solidsOf(pid);
            if (definition.addPinionBore)
                warnText = joinNote(warnText, boreHoleMax(context, pid + "bore", pinion, definition.pinionBoreDiameter / millimeter,
                            floor(2 * (pinionRoot - m) * 1000) / 1000, blank.bi[0] - m, blank.bo[0] - blank.bi[0] + 2 * m,
                            "Pinion", "small-end root dia - 2 x module").note);
            opTransform(context, pid + "place", { "bodies" : pinion,
                        "transform" : toWorld(coordSystem(vector(0, hs * off, axisHeight) * millimeter, vector(0, 1, 0), vector(1, 0, 0))) });
            parts = append(parts, { "q" : pinion, "name" : "Hypoid pinion z" ~ z1 ~ " " ~ modText ~ (definition.leftPinion ? " LH" : " RH") });
        }
        if (pinionSpiral > 60)
            noteText = noteText ~ " | Large offset: the pinion's teeth are very steep, so expect a lot of sliding friction";
        spec = modText ~ " " ~ paText ~ " z=" ~ z1 ~ "/" ~ z2 ~ " Offset=" ~ rnd(off, 3) ~ "mm Ring pitch dia=" ~ rnd(m * z2, 3) ~
            "mm Pinion axis at Z=" ~ rnd(axisHeight, 3) ~ "mm Spiral angle ring=" ~ rnd(definition.ringSpiral / degree, 1) ~
            "deg pinion=" ~ rnd(pinionSpiral, 1) ~ "deg" ~ (definition.leftPinion ? " LH pinion" : " RH pinion");
        labelOffset = m * z2 / 2 + 2 * m;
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

    for (var made in parts)
    {
        // a part in several pieces means that a cut went through the teeth
        const pieces = size(evaluateQuery(context, made.q));
        if (pieces == 0)
            throw kernelStop("build the part \"" ~ made.name ~ "\"");
        if (pieces > 1)
            warnText = joinNote(warnText, made.name ~ " came out in " ~ pieces ~ " separate pieces; please report this with your settings");
    }

    if (warnText != "")
        reportFeatureWarning(context, id, warnText ~ " | " ~ spec ~ noteText ~ limits);
    else
        reportFeatureInfo(context, id, spec ~ noteText ~ limits);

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
}

// ================================================================== limits and messages
// A design is described by a map "d" with a "kind" and plain numbers (mm, radians). problemOf(d) says what is wrong
// with it before anything is built, and limitOf() uses the same checks to find the largest value that still works.
// That gives both the error messages ("... up to 27.3 deg") and the limits shown in the feature info.

/** Parameters that can be the reason for a problem: dialog field, wording, smallest value, display scale and unit. */
const LIMIT_INFO = {
        "alpha" : { "field" : "pressureAngle", "text" : "pressure angle", "low" : 14.5 * PI / 180, "scale" : 180 / PI, "unit" : " deg" },
        "j" : { "field" : "backlash", "text" : "backlash allowance", "low" : 0, "scale" : 1, "unit" : " mm" },
        "X" : { "field" : "profileShift", "text" : "profile shift X", "low" : 0, "scale" : 1, "unit" : "" },
        "beta" : { "field" : "helixAngle", "text" : "helix angle", "low" : 0, "scale" : 180 / PI, "unit" : " deg" },
        "h" : { "field" : "height", "text" : "gear height", "low" : 0, "scale" : 1, "unit" : " mm" },
        "W" : { "field" : "rackThickness", "text" : "rack thickness", "low" : 0, "scale" : 1, "unit" : " mm" },
        "ratio" : { "field" : "faceWidthRatio", "text" : "face width / cone distance", "low" : 0.1, "scale" : 1, "unit" : "" },
        "L" : { "field" : "wormLength", "text" : "worm length", "low" : 0, "scale" : 1, "unit" : " mm" },
        "clr" : { "field" : "grooveClearance", "text" : "groove clearance", "low" : 0, "scale" : 1, "unit" : " mm" },
        "off" : { "field" : "hypoidOffset", "text" : "axis offset", "low" : 0, "scale" : 1, "unit" : " mm" },
        "b2" : { "field" : "ringSpiral", "text" : "ring spiral angle", "low" : 0, "scale" : 180 / PI, "unit" : " deg" }
    };

const MAX_SECTIONS = 240;     // loft sections per tooth
const MAX_WORM_TURNS = 400;
const MAX_SLANT_TEETH = 500;  // extra teeth a slanted rack is built with before its ends are trimmed

/** An error of our own. The mark tells it apart from kernel errors when it is caught on the way out. */
function stopWith(text is string, fields is array) returns map
{
    var e = regenError(text, fields);
    e.gmgg = true;
    return e;
}

/** Round towards zero to three significant digits, so that a rounded limit is still inside the limit. */
function roundInside(v is number) returns number
{
    const s = v < 0 ? -1 : 1;
    const a = abs(v);
    if (a < 1e-9)
        return 0;
    var unit = 1;
    while (a / unit >= 1000)
        unit *= 10;
    while (a / unit < 100)
        unit /= 10;
    const n = floor(a / unit + 1e-9);
    return s * (unit >= 1 ? n * unit : n / round(1 / unit));
}

/**
 * The value of key between its harmless end and "far" that still works, rounded to the safe side; undefined if even
 * the harmless end has a problem. Returns far itself when that works.
 */
function limitOf(d is map, key is string, far is number)
{
    if (d.kind != "hypoid" || key == "j" && !d.deep)
        return searchLimit(d, key, far);
    // Hypoid pairs: a quick search first, then the slower check makes sure of the result. Close to the limit the pinion's
    // shape changes fast, so the value given stays 3% inside it.
    var quick = d;
    quick.deep = false;
    var sure = d;
    sure.deep = true;
    var v = searchLimit(quick, key, far);
    if (v == undefined)
        return undefined;
    var trial = sure;
    trial[key] = v;
    if (problemOf(trial) != "")
        v = searchLimit(sure, key, v);
    if (v == undefined || v == far)
        return v;
    const low = LIMIT_INFO[key].low;
    const inside = roundInside((low + 0.97 * (v - low)) * LIMIT_INFO[key].scale) / LIMIT_INFO[key].scale;
    trial[key] = inside;
    return problemOf(trial) == "" ? inside : v;
}

function searchLimit(d is map, key is string, far is number)
{
    const info = LIMIT_INFO[key];
    var t = d;
    t[key] = far;
    if (problemOf(t) == "")
        return far;
    t[key] = info.low;
    if (problemOf(t) != "")
        return undefined;
    var good = info.low;
    var bad = far;
    for (var i = 0; i < 12; i += 1)
    {
        const mid = (good + bad) / 2;
        t[key] = mid;
        if (problemOf(t) == "")
            good = mid;
        else
            bad = mid;
    }
    const shown = roundInside(good * info.scale) / info.scale;
    if (abs(shown) < abs(info.low))
        return info.low;
    t[key] = shown;
    return problemOf(t) == "" ? shown : good;
}

/** Smallest number of teeth from d.z up to most that works, or undefined. */
function fewestTeeth(d is map, most is number)
{
    var t = d;
    t.z = most;
    if (problemOf(t) != "")
        return undefined;
    var bad = d.z;
    var good = most;
    while (good - bad > 1)
    {
        const mid = floor((good + bad) / 2);
        t.z = mid;
        if (problemOf(t) == "")
            good = mid;
        else
            bad = mid;
    }
    return good;
}

function limitWords(key is string, v is number) returns string
{
    const info = LIMIT_INFO[key];
    return info.text ~ (v < 0 ? " down to " : " up to ") ~ rnd(v * info.scale, 4) ~ info.unit;
}

/** Stops with a message that names the problem and, for each of keys that can cure it on its own, the value that does. */
function requireBuildable(d is map, keys is array)
{
    var full = d;
    full.deep = true;                                // only hypoid pairs have a slower second check
    const problem = problemOf(full);
    if (problem == "")
        return;
    var cures = "";
    var fields = [];
    for (var key in keys)
    {
        if (key == "z")
        {
            const n = fewestTeeth(d, 250);
            if (n != undefined)
            {
                cures = cures ~ (cures == "" ? "" : ", or ") ~ "at least " ~ n ~ " teeth";
                fields = append(fields, "teeth");
            }
            continue;
        }
        const v = limitOf(full, key, d[key]);
        if (v != undefined && v != d[key] && (v != 0 || key == "j" || key == "off" || key == "clr" || key == "X"))
        {
            cures = cures ~ (cures == "" ? "" : ", or ") ~ limitWords(key, v);
            fields = append(fields, LIMIT_INFO[key].field);
        }
    }
    if (cures == "")
        throw stopWith(problem ~ ". " ~ combinedCure(full, keys), []);
    throw stopWith(problem ~ ". To fix it with the other settings unchanged: " ~ cures ~ ".", fields);
}

/** For problems that no single change cures: a set of changes that works together. */
function combinedCure(d is map, keys is array) returns string
{
    // bring the parameters to their harmless ends one after the other until the design works ...
    var t = d;
    var used = [];
    for (var key in keys)
    {
        if (problemOf(t) == "")
            break;
        if (key == "z")
        {
            const n = fewestTeeth(t, 250);
            if (n != undefined)
                t.z = n;
        }
        else if (abs(t[key]) > abs(LIMIT_INFO[key].low))
        {
            t[key] = LIMIT_INFO[key].low;
            used = append(used, key);
        }
    }
    if (problemOf(t) != "")
        return "No combination close to these settings works: start again from the default values and change one at a time.";
    // ... then give each of them back as much as it can have
    var text = "";
    for (var key in used)
    {
        const v = limitOf(t, key, d[key]);
        t[key] = v == undefined ? LIMIT_INFO[key].low : v;
        if (t[key] != d[key])
            text = text ~ (text == "" ? "" : " together with ") ~ limitWords(key, t[key]);
    }
    if (t.z != d.z)
        text = text ~ (text == "" ? "" : " together with ") ~ "at least " ~ t.z ~ " teeth";
    return "This needs more than one change: " ~ text ~ ".";
}

/** " | Limits here: ..." for the feature info. ends maps each key to the dialog's own maximum (only tighter limits are shown). */
function limitsNote(d is map, ends is map, extra is string) returns string
{
    var out = "";
    for (var entry in ends)
    {
        const v = limitOf(d, entry.key, entry.value);
        if (v != undefined && abs(v) < abs(entry.value))
            out = out ~ (out == "" ? "" : ", ") ~ limitWords(entry.key, v);
    }
    if (extra != "")
        out = out ~ (out == "" ? "" : ", ") ~ extra;
    return out == "" ? "" : " | Limits with these settings: " ~ out;
}

/** Text for the largest centre bore that leaves the given wall radius; "" when there is no room for one. */
function boreLimit(rMax is number) returns string
{
    return rMax < 0.01 ? "bore: no room" : "bore up to " ~ rnd(floor(2 * rMax * 100) / 100, 2) ~ " mm";
}

/** What is wrong with a design, as the start of a sentence; "" when it can be built. */
function problemOf(d is map) returns string
{
    if (d.kind == "external")
        return externalProblem(d, gearParams(d.z, d.m, d.alpha, d.beta, d.normalSys, d.X, d.j));
    if (d.kind == "internal")
        return internalProblem(d);
    if (d.kind == "rack")
        return rackProblem(d);
    if (d.kind == "bevel")
        return bevelProblem(d);
    if (d.kind == "worm")
        return wormProblem(d);
    if (d.kind == "pulley")
        return pulleyGroove(d.belt, d.z, d.clr).problem;
    if (d.off > 0.25 * d.m * d.z2 + 1e-9)
        return "The axis offset is more than a quarter of the ring gear's diameter";
    const g = hypoidDesign(d.z1, d.z2, d.m, d.off, d.alpha, d.b2, d.ratio, d.j);
    const p = hypoidProblem(g);
    return p == "" && d.deep ? hypoidPinionProblem(g) : p;
}

/** Loft sections one tooth needs for a helix angle beta over height h (0 when straight). */
function twistProblem(beta is number, h is number, rp is number, isDouble is boolean, stepDeg is number) returns string
{
    const turn = tanr(beta) * (isDouble ? h / 2 : h) / rp * 180 / PI;
    if (turn / stepDeg + 2 > MAX_SECTIONS)
        return "The teeth would twist " ~ rnd(turn / 360, 1) ~ " turns around the gear, which is too much to build";
    return "";
}

function externalProblem(d is map, g is map) returns string
{
    if (g.at > 75 * PI / 180)
        return "In the Normal system this helix angle stretches the teeth out of shape";
    const r0 = max(g.rb, g.rf);
    if (g.rf < 0.2 * g.m)
        return "Nothing would be left under the teeth";
    if (r0 * psi(g, r0) < 0.3 * g.m || g.rp * psi(g, max(g.rp, r0)) < 0.1 * g.m)
        return d.j > 0 ? "The backlash allowance would leave almost nothing of the teeth" : "The teeth would be too thin";
    if (r0 * (PI / g.z - psi(g, r0)) < 0.02 * g.m)
        return "The gaps between the teeth would close up at the root";
    if (tipRadius(g).r < g.rf + 1.3 * g.m)
        return "The teeth would come to a point before reaching a useful height";
    return twistProblem(d.beta, d.h, g.rp, d.isDouble, d.stepDeg);
}

function internalProblem(d is map) returns string
{
    if (d.nonStd)
    {
        const ge = gearParams(d.z, d.m, d.alpha, d.beta, d.normalSys, 0, d.j);
        if (ge.ra * psi(ge, ge.ra) < 0.01 * ge.m)
            return "The ring's teeth would come to a point";
        return externalProblem(d, ge);
    }
    const g = internalVoidParams(d.z, d.m, d.alpha, d.beta, d.normalSys, d.j);
    if (g.at > 75 * PI / 180)
        return "In the Normal system this helix angle stretches the teeth out of shape";
    if (g.rf * (PI / g.z - psi(g, g.rf)) < 0.05 * g.m)
        return "The ring's teeth would come to a point";
    if (tipRadius(g).r < g.rp + 0.5 * g.m)
        return "The ring's tooth spaces would come to a point";
    return twistProblem(d.beta, d.h, g.rp, d.isDouble, d.stepDeg);
}

function rackProblem(d is map) returns string
{
    const mtr = d.normalSys ? d.m / cosr(d.beta) : d.m;
    const at = d.normalSys ? atanr(tanr(d.alpha) / cosr(d.beta)) : d.alpha;
    if (PI * mtr / 2 - 2.5 * d.m * tanr(at) < 0.02 * d.m)
        return "The gaps between the teeth would close up at the root";
    if (PI * mtr / 2 - 2 * d.m * tanr(at) - d.j / 2 < 0.05 * d.m)
        return "The teeth would come to a point";
    if (d.W * tanr(d.beta) / (PI * mtr) > MAX_SLANT_TEETH)
        return "The teeth would slant across " ~ rnd(d.W * tanr(d.beta) / (PI * mtr), 0) ~ " tooth pitches, which is too much to build";
    return "";
}

function bevelProblem(d is map) returns string
{
    const g = bevelVirtualGear(d.z, d.m, d.alpha, d.delta, d.j);
    const r0 = max(g.rb, g.rf);
    if (r0 * (PI / g.z - psi(g, r0)) < 0.04 * d.m)
        return "The gaps between the teeth would close up at the root";
    if (g.rp * psi(g, max(r0, g.rp + 0.4 * d.m)) < 0.04 * d.m)
        return "The teeth would come to a point before reaching a useful height";
    const twist = bevelTwist(d);
    if (twist / d.stepDeg + 2 > MAX_SECTIONS)
        return "The teeth would twist " ~ rnd(twist / 360, 1) ~ " turns around the gear, which is too much to build";
    if (d.beta > 75 * PI / 180)
        return "The spiral angle is too steep for a bevel gear";
    return "";
}

/** Degrees that a spiral bevel tooth winds around the gear. */
function bevelTwist(d is map) returns number
{
    const s = d.m / (d.m * d.z / 2 / sinr(d.delta));
    const twist = tanr(d.beta) / sinr(d.delta) * (log(1 + 2 * s) - log(max(0.05, 1 - d.ratio - 2 * s))) * 180 / PI;
    return d.isDouble ? twist / 2 : twist;
}

function wormProblem(d is map) returns string
{
    const rw = d.rCore + 1.25 * d.m;
    const cutter = d.isHobbed ? -d.j : d.j;
    if (max(wormTheta(d.m, d.alpha, rw, d.rCore, d.j), wormTheta(d.m, d.alpha, rw, d.rCore, cutter)) > PI - 0.05)
        return "The gaps between the worm's threads would close up at the root";
    if (wormTheta(d.m, d.alpha, rw, rw + d.m, d.j) < 0.05)
        return "The worm's thread would come to a point";
    if (d.L / (PI * d.m) > MAX_WORM_TURNS)
        return "The worm would have " ~ rnd(d.L / (PI * d.m), 0) ~ " turns, which is too many to build";
    if (d.isHobbed)
        return "";
    const p = externalProblem({ "j" : d.j, "beta" : 0, "h" : 0, "isDouble" : false, "stepDeg" : 30 }, gearParams(d.z, d.m, d.alpha, atanr(d.m / (2 * rw)), false, 0, d.j));
    return p == "" ? "" : p ~ " on the worm wheel";
}

// ------------------------------------------------------------------ kernel operations that must not fail quietly

/** Message for an operation the kernel refused although the design is inside the limits. */
function kernelStop(what is string) returns map
{
    return stopWith("Onshape could not " ~ what ~ ". These settings are inside GMGG's limits, so this is most likely a rounding problem: " ~
            "switch Fast compute on or off, or change one size slightly (for example the module by 0.001 mm). " ~
            "If it keeps failing, please report it with your settings at github.com/GitMasterLOL/GearMaster/issues.", []);
}

/** One boolean; false when the kernel refuses it (nothing has changed then). */
function tryBoolean(context is Context, bid is Id, def is map) returns boolean
{
    var done = false;
    try
    {
        opBoolean(context, bid, def);
        done = true;
    }
    catch
    {
        done = false;
    }
    return done;
}

/** Cut tools out of targets one at a time; false when one of them fails. */
function tryCutEach(context is Context, bid is Id, targets is Query, tools is Query) returns boolean
{
    var i = 0;
    for (var tool in evaluateQuery(context, tools))
    {
        if (!tryBoolean(context, bid + ("t" ~ i), { "targets" : targets, "tools" : tool, "operationType" : BooleanOperationType.SUBTRACTION }))
            return false;
        i += 1;
    }
    return true;
}

/** Subtract tools from targets: all at once, else one at a time, else stop with a readable message. */
function cutAll(context is Context, pid is Id, name is string, targets is Query, tools is Query, what is string)
{
    if (tryBoolean(context, pid + name, { "targets" : targets, "tools" : tools, "operationType" : BooleanOperationType.SUBTRACTION }))
        return;
    if (!tryCutEach(context, pid + (name ~ "Each"), targets, tools))
        throw kernelStop(what);
}

/** Union of tools, the first of which is main: all at once, else one at a time, else stop with a readable message. */
function joinAll(context is Context, pid is Id, name is string, main is Query, others is Query, what is string)
{
    if (tryBoolean(context, pid + name, { "tools" : qUnion([main, others]), "operationType" : BooleanOperationType.UNION }))
        return;
    var i = 0;
    for (var part in evaluateQuery(context, others))
    {
        if (!tryBoolean(context, pid + (name ~ "Each") + ("t" ~ i), { "tools" : qUnion([main, part]), "operationType" : BooleanOperationType.UNION }))
            throw kernelStop(what);
        i += 1;
    }
}

/** Solid loft through profiles, or stop with a readable message. */
function loftSolid(context is Context, lid is Id, profiles is array, what is string)
{
    var done = false;
    try
    {
        opLoft(context, lid, { "profileSubqueries" : profiles, "bodyType" : ToolBodyType.SOLID });
        done = true;
    }
    catch
    {
        done = false;
    }
    if (!done)
        throw kernelStop(what);
}

// ================================================================== math helpers (mm / radians)

function sinr(a is number) returns number { return sin(a * radian); }
function cosr(a is number) returns number { return cos(a * radian); }
function tanr(a is number) returns number { return tan(a * radian); }
function asinr(x is number) returns number { return asin(x) / radian; }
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

/** An arc that bulges less than 0.00002 mm: too flat for the sketcher, so it is drawn as a line. */
function isFlatArc(sg is map, scale is number) returns boolean
{
    const c = sg.b - sg.a;
    const v = sg.m - sg.a;
    return abs(c[0] * v[1] - c[1] * v[0]) * scale < 2e-5 * sqrt(c[0] * c[0] + c[1] * c[1]);
}

function drawSegs(sk is Sketch, segs is array, ang is number, scale is number)
{
    var k = 0;
    for (var sg in segs)
    {
        const eid = "e" ~ k;
        if (sg.t == "L" || sg.t == "A" && isFlatArc(sg, scale))
        {
            skLineSegment(sk, eid, { "start" : rot2(sg.a, ang) * scale * millimeter,
                        "end" : rot2(sg.b, ang) * scale * millimeter });
        }
        else if (sg.t == "A" && !isFlatArc(sg, scale))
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
        throw stopWith("The teeth would twist " ~ rnd(abs(twist) / (2 * PI), 1) ~ " turns, which is too much to build: use a smaller helix angle or height.", ["helixAngle"]);
    var profiles = [];
    var sketches = [];
    for (var i = 0; i < n; i += 1)
    {
        const f = i / (n - 1);
        const sid = pid + ("sk" ~ i);
        profiles = append(profiles, sketchSegs(context, sid, zPlane(z0 + h * f), segs, rot0 + twist * f, 1));
        sketches = append(sketches, qCreatedBy(sid, EntityType.BODY));
    }
    loftSolid(context, pid + "loft", profiles, "shape the teeth");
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
    joinAll(context, pid, "u", lower, upper, "join the two halves of a double helical tooth");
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
    return boreHoleMax(context, bid, body, d, maxD, z0, h, label, "root dia - 2 x module").note;
}

/** Cuts a centre bore of diameter d, clamped to maxD. Returns { "note" : string, "d" : diameter cut (0 = none) }. */
function boreHoleMax(context is Context, bid is Id, body is Query, d is number, maxD is number,
    z0 is number, h is number, label is string, limitText is string) returns map
{
    if (maxD <= 0.01)
        return { "note" : label ~ ": no room for a bore (" ~ limitText ~ "), bore skipped", "d" : 0 };
    var dUse = d;
    var note = "";
    if (d > maxD)
    {
        dUse = maxD;
        note = label ~ " bore reduced from " ~ rnd(d, 3) ~ " mm to the maximum " ~ rnd(maxD, 3) ~ " mm (" ~ limitText ~ ")";
    }
    const c = makeCylinder(context, bid, dUse / 2, z0, h);
    // the bore cylinder lives in the same id namespace as the gear, so exclude it from the targets
    cutAll(context, bid, "sub", qSubtraction(body, c), c, "cut the bore");
    return { "note" : note, "d" : dUse };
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
        throw stopWith("The gaps between the teeth would close up at the root: use a smaller pressure angle or a profile shift closer to 0.", ["pressureAngle"]);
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

/** Tredgold's virtual spur gear on the developed back cone. */
function bevelVirtualGear(z is number, m is number, alpha is number, delta is number, j is number) returns map
{
    const zv = z / cosr(delta);
    const rv = m * zv / 2;
    return { "z" : zv, "m" : m, "mt" : m, "an" : alpha, "at" : alpha, "X" : 0,
            "rp" : rv, "rb" : rv * cosr(alpha), "ra" : rv + m, "rf" : rv - 1.25 * m, "dpsi" : j / (4 * rv) };
}

/** Tooth space of the Tredgold virtual gear (back-cone development), centred on +X. */
function bevelGap(z is number, m is number, alpha is number, delta is number, nPts is number, j is number) returns array
{
    const g = bevelVirtualGear(z, m, alpha, delta, j);
    const zv = g.z;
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
    const blank = bevelBlank(context, bid, "blank", [TL, TS, RS, Q]);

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
        joinAll(context, bid, "cutU", ca, cb, "join the two halves of a double spiral tooth");
        cutter = qUnion([solidsOf(bid + "cutA"), solidsOf(bid + "cutB")]);
    }
    const axis = line(vector(0, 0, 0) * millimeter, vector(0, 0, 1));
    if (toothOnX)
        opTransform(context, bid + "phase", { "bodies" : cutter, "transform" : rotationAround(axis, (PI / z) * radian) });
    const copies = circularCopies(context, bid + "pat", cutter, z);
    const spaces = qUnion([cutter, copies]);
    if (!tryBoolean(context, bid + "cut", { "targets" : blank, "tools" : spaces, "operationType" : BooleanOperationType.SUBTRACTION }))
    {
        // The slot floors run exactly through the blank's inner edge RS, and for some sizes rounding makes that cut
        // fail. Try again with the edge 0.1 x module lower, which changes nothing on the teeth.
        opDeleteBodies(context, bid + "delFailed", { "entities" : blank });
        const relieved = bevelBlank(context, bid, "blankB", [TL, TS, RS - bv * (0.1 * m * k), Q]);
        cutAll(context, bid, "cutB", relieved, spaces, "cut the bevel gear's teeth");
    }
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

/** Revolved bevel blank through the outer tip, inner tip, inner edge and back edge points (radius, z). */
function bevelBlank(context is Context, bid is Id, name is string, p is array) returns Query
{
    const blankSk = bid + (name ~ "sk");
    const inner = vector(0, p[2][1]);
    const back = vector(0, p[3][1]);
    sketchSegs(context, blankSk, plane(vector(0, 0, 0) * millimeter, vector(0, -1, 0), vector(1, 0, 0)), [
                segL(p[0], p[1]), segL(p[1], p[2]), segL(p[2], inner), segL(inner, back), segL(back, p[3]), segL(p[3], p[0])
            ], 0, 1);
    opRevolve(context, bid + name, { "entities" : qSketchRegion(blankSk),
                "axis" : line(vector(0, 0, 0) * millimeter, vector(0, 0, 1)), "angleForward" : 2 * PI * radian });
    opDeleteBodies(context, bid + ("del" ~ name), { "entities" : qCreatedBy(blankSk, EntityType.BODY) });
    return solidsOf(bid + name);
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
        throw stopWith("The spiral would twist too far to build: use a smaller helix angle or face width.", ["helixAngle"]);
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
    loftSolid(context, cid + "loft", profiles, "shape the bevel gear's teeth");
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
        throw stopWith("The gaps between the worm's threads would close up at the root: use a smaller pressure angle.", ["pressureAngle"]);
    if (wormTheta(m, alpha, rw, rw + m, j) <= 0.02)
        throw stopWith("The worm's thread would come to a point: use a smaller backlash allowance.", ["backlash"]);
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
        joinAll(context, wid, "union", piece, solidsOf(wid + "pat"), "join the worm's turns");
    }
    return solidsOf(wid);
}

// ================================================================== timing belt pulleys
// Belt tooth data (mm) from the belt makers' tables (MISUMI 2GT, 3GT, EV5GT):
//   p pitch, pld pitch line differential (belt land to pitch line), h tooth depth,
//   r1 root fillet, r2 flank arc, r3 tip arc, b offset of each flank arc's centre
//   from the tooth centreline. Each flank arc is centred on the land line, on the
//   far side of the centreline, and is tangent to the tip arc.

function beltProfile(prof is GMGGBeltProfile) returns map
{
    if (prof == GMGGBeltProfile.GT2_3MM)
        return { "name" : "GT2 3mm", "p" : 3, "pld" : 0.381, "h" : 1.14, "r1" : 0.25, "r2" : 1.52, "r3" : 0.85, "b" : 0.61 };
    if (prof == GMGGBeltProfile.GT2_5MM)
        return { "name" : "GT2 5mm", "p" : 5, "pld" : 0.5715, "h" : 1.93, "r1" : 0.51, "r2" : 2.54, "r3" : 1.37, "b" : 1.03 };
    return { "name" : "GT2 2mm", "p" : 2, "pld" : 0.254, "h" : 0.75, "r1" : 0.15, "r2" : 1.00, "r3" : 0.555, "b" : 0.40 };
}

function unit2(v is Vector) returns Vector
{
    return v / sqrt(v[0] * v[0] + v[1] * v[1]);
}

function len2(v is Vector) returns number
{
    return sqrt(v[0] * v[0] + v[1] * v[1]);
}

/** Midpoint of the shorter arc from a to b on the circle (c, r). */
function arcMid(c is Vector, r is number, a is Vector, b is Vector) returns Vector
{
    return c + r * unit2(unit2(a - c) + unit2(b - c));
}

function mirY(v is Vector) returns Vector
{
    return vector(v[0], -v[1]);
}

/**
 * Groove of a pulley with z teeth, centred on +X. The belt tooth is placed rigidly, its
 * land line tangent to the outside circle (radius ro = pitch radius - pld). The pulley's
 * tooth tips are rounded with the belt's root fillet r1, tangent to the outside circle
 * and to the flank. clr widens the groove by clr on each side and deepens it by clr.
 * Points are given for the +Y side; the -Y side is their mirror.
 */
function pulleyGroove(bp is map, z is number, clr is number) returns map
{
    const rp = z * bp.p / (2 * PI);
    const ro = rp - bp.pld;
    const r1 = bp.r1;
    const r2 = bp.r2 + clr;
    const r3 = bp.r3 + clr;
    const d = bp.r2 - bp.r3;                    // flank centre to tip centre (internal tangency)
    const yc = sqrt(d * d - bp.b * bp.b);       // tip centre below the land line
    const F = vector(ro, -bp.b);                // centre of the +Y flank arc
    const T = vector(ro - yc, 0);               // centre of the tip arc
    const p3 = F + (T - F) * (r2 / d);          // flank meets tip
    // fillet centre C: |C| = ro - r1 and |C - F| = r2 + r1, on the +Y side
    const R0 = ro - r1;
    const R1 = r2 + r1;
    const dF = len2(F);
    const a = (R0 * R0 - R1 * R1 + dF * dF) / (2 * dF);
    const hh2 = R0 * R0 - a * a;
    if (hh2 <= 0)
        return { "problem" : "The belt's grooves do not fit on this pulley" };
    const P = F * (a / dF);
    const perp = vector(F[1], -F[0]) / dF;
    const c1 = P + perp * sqrt(hh2);
    const c2 = P - perp * sqrt(hh2);
    const C = c1[1] > c2[1] ? c1 : c2;
    const p2 = F + (C - F) * (r2 / R1);         // flank meets fillet
    const p1 = C * (ro / R0);                   // fillet meets the outside circle
    const rBottom = ro - yc - r3;
    if (atan2r(p1[1], p1[0]) >= PI / z - 1e-4 || p2[1] <= p3[1] || rBottom <= 0.1)
        return { "problem" : "Neighbouring belt grooves would overlap" };
    return { "problem" : "", "z" : z, "rp" : rp, "ro" : ro, "rBottom" : rBottom,
            "p1" : p1, "pf" : arcMid(C, r1, p1, p2), "p2" : p2, "pk" : arcMid(F, r2, p2, p3), "p3" : p3,
            "bottom" : vector(rBottom, 0) };
}

/** Closed outline of the toothed section: per groove five arcs, then an arc of the outside circle. */
function pulleyOutline(pg is map) returns array
{
    const z = pg.z;
    var segs = [];
    for (var k = 0; k < z; k += 1)
    {
        const th = 2 * PI * k / z;
        const th2 = 2 * PI * (k + 1) / z;
        segs = append(segs, segA(rot2(mirY(pg.p1), th), rot2(mirY(pg.pf), th), rot2(mirY(pg.p2), th)));
        segs = append(segs, segA(rot2(mirY(pg.p2), th), rot2(mirY(pg.pk), th), rot2(mirY(pg.p3), th)));
        segs = append(segs, segA(rot2(mirY(pg.p3), th), rot2(pg.bottom, th), rot2(pg.p3, th)));
        segs = append(segs, segA(rot2(pg.p3, th), rot2(pg.pk, th), rot2(pg.p2, th)));
        segs = append(segs, segA(rot2(pg.p2, th), rot2(pg.pf, th), rot2(pg.p1, th)));
        segs = append(segs, segA(rot2(pg.p1, th), pol(pg.ro, th + PI / z), rot2(mirY(pg.p1), th2)));
    }
    return segs;
}

// ================================================================== hypoid gears
// Ring gear and offset pinion, 90 deg shafts. The ring is built first; the pinion is then worked out
// from it: every pinion tooth space is the shape the ring's teeth sweep through the pinion as the two
// turn at a constant ratio (the envelope), so the flanks are conjugate at any offset.
//
// Working frame (before the hand sign is applied): ring axis = Z, teeth up; pinion axis parallel to X
// at y = +offset, z = 0. The pinion turns by tau while the ring turns by tau / u, u = z2 / z1.
// Ring points are described by A (distance from the pitch-cone apex along the cone) and w (height above
// the pitch cone); every ring dimension scales with A, so a level k = w / A is a cone through the apex.

/** Pitch point for a given ring pitch angle gam: the pinion size that makes the pitch cones roll with the ring's spiral angle b2. */
function hypoidPitchPoint(a is number, u is number, r2 is number, b2 is number, gam is number) returns map
{
    const sg = sinr(gam);
    const cg = cosr(gam);
    // L = distance from the pitch point to the pinion axis along the common normal
    var L = r2 / (u * sg);
    if (a > 0)
    {
        // secant steps; the slip is nearly linear in L
        var L0 = L;
        var f0 = hypoidSlip(L0, a, u, r2, b2, sg, cg);
        L = 1.2 * L0;
        for (var i = 0; i < 20; i += 1)
        {
            const f1 = hypoidSlip(L, a, u, r2, b2, sg, cg);
            if (abs(f1) < 1e-12 * r2 || f1 == f0)
                break;
            const next = max(0.5 * r2 / (u * sg), L - f1 * (L - L0) / (f1 - f0));
            L0 = L;
            f0 = f1;
            L = next;
        }
    }
    const eta = asinr(min(0.999, a / (r2 + L * cg)));            // where the pitch point sits around the ring
    const d1 = asinr(cg * cosr(eta));                // pinion pitch cone angle
    const r1 = L * cosr(d1);                         // pinion mean pitch radius
    const b1 = a > 0 ? acosr(min(1, r2 * cosr(b2) / (u * r1))) : b2;
    return { "L" : L, "eta" : eta, "d1" : d1, "r1" : r1, "b1" : b1, "h" : L * sg };
}

/** Sliding at the pitch point across the ring's tooth direction; zero at the right pinion size. */
function hypoidSlip(L is number, a is number, u is number, r2 is number, b2 is number, sg is number, cg is number) returns number
{
    const s = min(0.999, a / (r2 + L * cg));
    return u * L * sg * sqrt(1 - s * s) - r2 - tanr(b2) * u * L * s;
}

/** Limit pressure angle and natural lengthwise tooth curvature (1 / radius) at the pitch point. */
function hypoidLimit(p is map, r2 is number, b2 is number, gam is number) returns map
{
    const R1 = p.r1 / sinr(p.d1);
    const R2 = r2 / sinr(gam);
    const t1 = tanr(p.d1);
    const t2 = tanr(gam);
    const tl = -t1 * t2 / cosr(p.b1 - b2) * (R1 * sinr(p.b1) - R2 * sinr(b2)) / (R1 * t1 + R2 * t2);
    const al = atanr(tl);
    const curv = (-tl * (tanr(p.b1) / (R1 * t1) + tanr(b2) / (R2 * t2)) + 1 / (R1 * cosr(p.b1)) - 1 / (R2 * cosr(b2))) *
        cosr(al) / (tanr(p.b1) - tanr(b2));
    return { "al" : al, "curv" : curv };
}

function hypoidCurvature(a is number, u is number, r2 is number, b2 is number, gam is number) returns number
{
    return hypoidLimit(hypoidPitchPoint(a, u, r2, b2, gam), r2, b2, gam).curv;
}

/** All dimensions of a hypoid pair. m = outer transverse module of the ring, j = total backlash. */
function hypoidDesign(z1 is number, z2 is number, m is number, a is number, alpha is number, b2 is number,
    ratio is number, j is number) returns map
{
    const u = z2 / z1;
    const re2 = m * z2 / 2;
    const r2 = re2 * (1 - ratio / 2);                // mean pitch radius of the ring
    const rc = 1.1 * r2 * sqrt(1 + u * u) / u;       // tooth curve radius: 1.1 x the mean cone distance without offset

    // ring pitch angle: the one whose natural tooth curvature is 1 / rc. Without offset: atan(u).
    var gam = atanr(u);
    var al = 0;
    if (a > 1e-4 * r2)
    {
        var x0 = max(0.35 * gam, gam - 0.6);
        var x1 = min(gam + 0.15, 1.53);
        var f0 = hypoidCurvature(a, u, r2, b2, x0) * rc - 1;
        var f1 = hypoidCurvature(a, u, r2, b2, x1) * rc - 1;
        gam = f0 <= 0 ? x0 : x1;                     // when there is no solution between the ends
        if (f0 > 0 && f1 < 0)
        {
            // false position; the end that stays put twice in a row is pulled in (Illinois rule)
            var moved = 0;
            for (var i = 0; i < 30; i += 1)
            {
                gam = (x0 * f1 - x1 * f0) / (f1 - f0);
                const f = hypoidCurvature(a, u, r2, b2, gam) * rc - 1;
                if (abs(f) < 1e-7 || x1 - x0 < 1e-10)
                    break;
                if (f > 0)
                {
                    x0 = gam;
                    f0 = f;
                    if (moved == 1)
                        f1 = f1 / 2;
                    moved = 1;
                }
                else
                {
                    x1 = gam;
                    f1 = f;
                    if (moved == 2)
                        f0 = f0 / 2;
                    moved = 2;
                }
            }
        }
        al = hypoidLimit(hypoidPitchPoint(a, u, r2, b2, gam), r2, b2, gam).al;
    }
    const p = hypoidPitchPoint(a > 1e-4 * r2 ? a : 0, u, r2, b2, gam);
    const sg = sinr(gam);
    const cg = cosr(gam);
    const R2 = r2 / sg;

    // tooth depths at mid face: short ring addendum, long pinion addendum (needed for few pinion teeth)
    const mn = 2 * r2 * cosr(b2) / z2;
    const ha2 = 2 * mn * (0.21 + 0.29 / (u * u));
    const ha1 = 2 * mn - ha2;
    const c = 0.25 * mn;

    // ring flanks: involutes on the back cone; index 0 = side towards -psi, 1 = side towards +psi
    const a0 = max(alpha + al, 0.01);                // flank pressure angles (normal), balanced about the limit angle
    const at = [atanr(tanr(a0) / cosr(b2)), atanr(tanr(alpha - al) / cosr(b2))];
    const half = PI / (2 * z2) + (ha2 - mn) * tanr(alpha) / (cosr(b2) * r2);   // half tooth angle at the pitch cone
    const dc = sqrt(R2 * R2 + rc * rc - 2 * R2 * rc * sinr(b2));
    var g = { "z1" : z1, "z2" : z2, "u" : u, "a" : a, "gam" : gam, "sg" : sg, "cg" : cg, "tg" : sg / cg,
            "r2" : r2, "re2" : re2, "R2" : R2, "Ai" : (re2 * (1 - ratio)) / sg, "Ao" : re2 / sg,
            "p" : p, "thP" : atan2r(r2 * sinr(p.eta) - a, p.h), "zap" : R2 * cg - p.h, "rc" : rc, "dc" : dc, "th0" : acosr((R2 * R2 + dc * dc - rc * rc) / (2 * R2 * dc)),
            "mn" : mn, "a0" : alpha + al, "b2" : b2, "half" : half, "dj" : j / (4 * r2),
            "cb" : [sg / cg * cosr(at[0]), sg / cg * cosr(at[1])], "ia" : [involute(at[0]), involute(at[1])],
            "kTip" : ha2 / R2, "kCut" : (ha2 + c) / R2, "kRoot" : -(ha1 + c) / R2, "kWork" : -ha1 / R2 };
    // the ring's teeth are lengthened by the clearance to cut the pinion's roots; stop short of a point
    if (hypoidTopWidth(g, g.kCut) < 0.08)
    {
        var good = g.kTip;
        var bad = g.kCut;
        for (var i = 0; i < 12; i += 1)
        {
            const mid = (good + bad) / 2;
            if (hypoidTopWidth(g, mid) < 0.08)
                bad = mid;
            else
                good = mid;
        }
        g.kCut = good;
    }
    return g;
}

/** Width of the ring's tooth at level k, in mean normal modules (without backlash). */
function hypoidTopWidth(g is map, k is number) returns number
{
    return (hypoidHalf(g, k, 0) + hypoidHalf(g, k, 1)) * cosr(g.b2) * g.r2 / g.mn;
}

/** Why a pair cannot be built ("" = it can). */
function hypoidProblem(g is map) returns string
{
    if (g.a0 < 3 * PI / 180)
        return "One side of the teeth would be almost upright";
    if (g.p.b1 > 72 * PI / 180)
        return "The pinion's teeth would slant " ~ rnd(g.p.b1 * 180 / PI, 0) ~ " deg, too much to work";
    // widths of the ring's tooth space at the root and of its tooth at the tip, in mean normal modules
    const cb = cosr(g.b2) * g.r2 / g.mn;
    if ((2 * PI / g.z2 - hypoidHalf(g, g.kRoot, 0) - hypoidHalf(g, g.kRoot, 1) + 2 * g.dj) * cb < 0.12)
        return "The gaps between the ring gear's teeth would close up at the root";
    if ((hypoidHalf(g, g.kTip, 0) + hypoidHalf(g, g.kTip, 1) - 2 * g.dj) * cb < 0.12)
        return "The ring gear's teeth would come to a point";
    if ((g.Ao - g.Ai + 4 * g.mn) * g.sg * tanr(g.p.b1) / g.p.r1 > 24)
        return "The pinion's teeth would twist too many turns to build";
    return "";
}

/** Slower check of the pinion's real tooth spaces at five places along the teeth, with the same rules as the model. */
function hypoidPinionProblem(g is map) returns string
{
    const b = hypoidPinionBlank(g);
    var before = [0, 0];
    for (var i = 0; i < 5; i += 1)
    {
        const x = b.xa + (b.xb - b.xa) * i / 4;
        const rTip = b.base + b.slope * (x - b.x0);
        const c0 = hypoidCorner(g, x, rTip, 0, 3);
        const c1 = hypoidCorner(g, x, rTip, 1, 3);
        const now = [c0.rc - c0.root.r, c1.rc - c1.root.r];
        const shared = min(size(c0.pts), size(c1.pts));
        if (i > 0 && max(abs(now[0] - before[0]), abs(now[1] - before[1])) > 0.5 * g.mn ||
            isBent(c0.pts) || isBent(c1.pts) || !isOpenSpace(subArray(c0.pts, 0, shared), subArray(c1.pts, 0, shared)))
            return "The pinion's teeth would not come out in a usable shape";
        before = now;
    }
    for (var w in [hypoidWidths(g, b.xa, b.base + b.slope * (b.xa - b.x0), 3), hypoidWidths(g, b.xb, b.base + b.slope * (b.xb - b.x0), 3)])
    {
        if (w[2] <= 0 || w[0] >= 2 * PI / g.z1)
            return "The pinion's teeth would not come out in a usable shape";
    }
    return "";
}

/** Angle about the ring axis of the tooth centre line (a circular arc on the developed pitch cone) at cone distance A. */
function hypoidTrace(g is map, A is number) returns number
{
    const q = (A * A + g.dc * g.dc - g.rc * g.rc) / (2 * A * g.dc);
    return g.p.eta - (acosr(max(-1, min(1, q))) - g.th0) / g.sg;
}

/** Half tooth angle of the ring at level k = w / A, side 0 or 1 (no backlash). */
function hypoidHalf(g is map, k is number, side is number) returns number
{
    const r = max(g.tg + k, g.cb[side]);
    const ar = acosr(min(1, g.cb[side] / r));
    return g.half + (g.ia[side] - involute(ar)) / g.cg;
}

/**
 * Pinion body angle whose point at (x, r) lies on ring flank side when the pinion has carried it to angle th
 * (measured about the pinion axis from straight down). The tooth space edge is the extreme over th.
 */
function hypoidAngle(g is map, x is number, r is number, th is number, side is number) returns number
{
    const y = g.a + r * sinr(th);
    const rho = sqrt(x * x + y * y);
    const d = g.zap + r * cosr(th);
    const A = rho * g.sg + d * g.cg;
    const w = rho * g.cg - d * g.sg;
    const e = hypoidHalf(g, w / A, side) + g.dj;     // the pinion's share of the backlash
    return th - g.u * (atan2r(y, x) - hypoidTrace(g, A) - (side == 1 ? e : -e));
}

/** Distance from the pinion axis to the ring cone at level k, at axial position x and angle th. */
function hypoidReach(g is map, x is number, th is number, k is number) returns number
{
    const T = (g.sg + k * g.cg) / (g.cg - k * g.sg);
    const T2 = T * T;
    const s = sinr(th);
    const c = cosr(th);
    const qa = s * s - T2 * c * c;
    const qb = g.a * s - T2 * g.zap * c;
    const qc = x * x + g.a * g.a - T2 * g.zap * g.zap;
    const disc = qb * qb - qa * qc;
    const den = disc < 0 ? 0 : sqrt(disc) - qb;      // written so that it stays valid where qa passes through 0
    return den < 1e-9 * g.r2 ? 1e6 * g.r2 : qc / den;   // far away when this direction never meets the cone
}

/** Smallest hypoidReach over th: the pinion radius at x that just touches the ring cone at level k. */
function hypoidRadius(g is map, x is number, k is number) returns map
{
    const h = 0.01;
    var t = g.thP;
    var f = hypoidReach(g, x, t, k);
    for (var i = 0; i < 12; i += 1)
    {
        const fa = hypoidReach(g, x, t - h, k);
        const fb = hypoidReach(g, x, t + h, k);
        const d2 = (fa - 2 * f + fb) / (h * h);
        const d1 = (fb - fa) / (2 * h);
        const dt = max(-0.15, min(0.15, d2 > 1e-9 ? -d1 / d2 : (d1 > 0 ? -0.15 : 0.15)));
        t = max(g.thP - 0.6, min(g.thP + 0.6, t + dt));
        f = hypoidReach(g, x, t, k);
        if (abs(dt) < 1e-5)
            break;
    }
    return { "r" : f, "th" : t };
}

/**
 * Body angle of the pinion tooth-space edge on one side at (x, r): the extreme of hypoidAngle over th, limited to
 * where the ring's (cutter-length) teeth reach. th = starting guess, thRoot = angle of deepest reach at this x.
 * Returns the edge angle "phi" and the th where the ring forms it.
 */
function hypoidEdge(g is map, x is number, r is number, side is number, th is number, thRoot is number) returns map
{
    const h = 0.01;
    const want = side == 1 ? -1 : 1;                 // side 1 is a maximum, side 0 a minimum
    var t = th;
    var f = hypoidAngle(g, x, r, t, side);
    for (var i = 0; i < 12; i += 1)
    {
        const fa = hypoidAngle(g, x, r, t - h, side);
        const fb = hypoidAngle(g, x, r, t + h, side);
        const d1 = want * (fb - fa) / (2 * h);
        const d2 = want * (fa - 2 * f + fb) / (h * h);
        var dt = d2 > 1e-6 ? -d1 / d2 : (d1 > 0 ? -0.1 : 0.1);
        dt = max(-0.12, min(0.12, dt));
        t = max(-1.1, min(0.9, t + dt));
        f = hypoidAngle(g, x, r, t, side);
        if (abs(dt) < 1e-4)
            break;
    }
    const over = hypoidReach(g, x, t, g.kCut) - r;   // positive: the ring's teeth are too short to reach this point
    if (over > 0)
    {
        // beyond the ring's tooth tips: the tip edge forms this point
        var ok = thRoot;
        var no = t;
        for (var i = 0; i < 26; i += 1)
        {
            const mid = (ok + no) / 2;
            if (hypoidReach(g, x, mid, g.kCut) > r)
                no = mid;
            else
                ok = mid;
        }
        t = ok;
        f = hypoidAngle(g, x, r, t, side);
    }
    return { "phi" : f, "th" : t, "over" : over };
}

/**
 * Walks down one side of the pinion's tooth space at x from the tip until the ring's teeth no longer reach, and closes in
 * on that corner in "steps" halvings. Returns the corner radius "rc" and the points passed on the way.
 */
function hypoidCorner(g is map, x is number, rTip is number, side is number, steps is number) returns map
{
    const root = hypoidRadius(g, x, g.kCut);
    const top = hypoidEdge(g, x, rTip, side, root.th, root.th);
    var above = { "r" : rTip, "th" : top.th };
    var rc = root.r;
    var pts = [pol(rTip, top.phi - PI / 2)];
    for (var i = 1; i < 9; i += 1)
    {
        const r = rTip + (root.r - rTip) * i / 8;
        const e = hypoidEdge(g, x, r, side, above.th, root.th);
        if (e.over > 0)
        {
            var low = r;
            for (var q = 0; q < steps; q += 1)
            {
                const mid = (low + above.r) / 2;
                const c = hypoidEdge(g, x, mid, side, above.th, root.th);
                if (c.over > 0)
                    low = mid;
                else
                    above = { "r" : mid, "th" : c.th };
            }
            rc = above.r;
            break;
        }
        above = { "r" : r, "th" : e.th };
        pts = append(pts, pol(r, e.phi - PI / 2));
    }
    return { "root" : root, "top" : top, "rc" : rc, "pts" : pts };
}

/**
 * One side of the pinion's tooth space at x for the model: "flank" from the tip down to the corner where the ring's
 * tooth tips take over, and "fillet" from there to the root. Two curves, because a single one would wiggle at the corner.
 */
function hypoidSide(g is map, x is number, rTip is number, side is number, n is number) returns map
{
    const found = hypoidCorner(g, x, rTip, side, 9);
    const root = found.root;
    var guess = found.top;
    var rc = found.rc;
    rc = max(root.r + 0.06 * g.mn, min(rc, rTip - 0.5 * g.mn));
    var flank = [];
    for (var i = 0; i < n; i += 1)
    {
        guess = hypoidEdge(g, x, rTip + (rc - rTip) * i / (n - 1), side, guess.th, root.th);
        flank = append(flank, pol(rTip + (rc - rTip) * i / (n - 1), guess.phi - PI / 2));
    }
    var fillet = [flank[n - 1]];
    for (var i = 1; i < 5; i += 1)
    {
        const r = root.r + (rc - root.r) * (1 - i / 4) ^ 2;
        guess = hypoidEdge(g, x, r, side, guess.th, root.th);
        fillet = append(fillet, pol(r, guess.phi - PI / 2));
    }
    return { "flank" : flank, "fillet" : fillet, "root" : root.r, "corner" : rc - root.r };
}

/** Width of the pinion's tooth at (x, r), along the circle. */
function hypoidLand(g is map, x is number, r is number, thRoot is number) returns number
{
    const e0 = hypoidEdge(g, x, r, 0, thRoot, thRoot);
    const e1 = hypoidEdge(g, x, r, 1, thRoot, thRoot);
    return (2 * PI / g.z1 - (e1.phi - e0.phi)) * r;
}

/** Angular width of the pinion's tooth space at x, at n radii from the tip down to the root. */
function hypoidWidths(g is map, x is number, rTip is number, n is number) returns array
{
    const root = hypoidRadius(g, x, g.kCut);
    var guess = [root.th, root.th];
    var widths = [];
    for (var i = 0; i < n; i += 1)
    {
        // closer together near the root, where the ring's tooth tips round the space
        const f = 1 - i / (n - 1);
        const r = root.r + (rTip - root.r) * (0.35 * f + 0.65 * f * f);
        const e0 = hypoidEdge(g, x, r, 0, guess[0], root.th);
        const e1 = hypoidEdge(g, x, r, 1, guess[1], root.th);
        guess = [e0.th, e1.th];
        widths = append(widths, e1.phi - e0.phi);
    }
    return widths;
}

/** Axial position (from the ring axis) and radius of the pinion pitch line where it meets cone distance A of the ring. */
function hypoidPitchLine(g is map, A is number) returns Vector
{
    const rp = A * g.sg;
    const h = A * g.cg - g.zap;                      // pitch cone depth below the pinion axis
    const s = g.a / (rp + h * g.cg / g.sg);
    return vector(rp * sqrt(1 - s * s), sqrt((rp * s - g.a) ^ 2 + h * h));
}

/**
 * Pinion blank: tip line (straight), face ends square to the pitch cone, and the axial range the tooth-space
 * cutter has to cover. The tip clears the ring's roots by 0.25 x mean normal module, and is lowered where the
 * teeth would come to a point.
 */
function hypoidPinionBlank(g is map) returns map
{
    const gen = vector(cosr(g.p.d1), sinr(g.p.d1));
    const nrm = vector(-gen[1], gen[0]);
    const over = 0.4 * g.mn;                         // a little longer than the ring's face at both ends
    const pi = hypoidPitchLine(g, g.Ai) - gen * over;
    const po = hypoidPitchLine(g, g.Ao) + gen * over;
    const landMin = 0.2 * g.mn;
    var rt = [];
    var pointed = false;
    const xs = [pi[0], (pi[0] + po[0]) / 2, po[0]];
    for (var x in xs)
    {
        var r = hypoidRadius(g, x, g.kWork).r;
        const root = hypoidRadius(g, x, g.kCut);
        if (hypoidLand(g, x, r, root.th) < landMin)
        {
            pointed = true;
            var lo = root.r + 0.5 * g.mn;
            var hi = r;
            for (var i = 0; i < 14; i += 1)
            {
                const mid = (lo + hi) / 2;
                if (hypoidLand(g, x, mid, root.th) < landMin)
                    hi = mid;
                else
                    lo = mid;
            }
            r = lo;
        }
        rt = append(rt, r);
    }
    const slope = (rt[2] - rt[0]) / (xs[2] - xs[0]);
    const base = rt[0] + min(0, rt[1] - (rt[0] + rt[2]) / 2);
    // where the end faces (through pi / po along nrm) meet the tip line r = base + slope (x - xs[0])
    const ti = pi + nrm * ((base + slope * (pi[0] - xs[0]) - pi[1]) / (nrm[1] - slope * nrm[0]));
    const to = po + nrm * ((base + slope * (po[0] - xs[0]) - po[1]) / (nrm[1] - slope * nrm[0]));
    // toe and heel faces run down to just below the tooth roots, then square to the axis
    const depth = 2.25 * g.mn;
    const bi = ti - nrm * (depth * 1.05);
    const bo = to - nrm * (depth + 1.2 * g.mn);
    return { "ti" : ti, "to" : to, "bi" : vector(bi[0], max(bi[1], 0.05 * ti[1])), "bo" : vector(bo[0], max(bo[1], 0.05 * to[1])),
            "base" : base, "slope" : slope, "x0" : xs[0], "xa" : ti[0] - 0.3 * g.mn, "xb" : bo[0] + 0.3 * g.mn, "pointed" : pointed };
}

/** The pinion in local coordinates: axis Z, z = distance from the ring's axis. hs = +1 or -1 (hand). */
function makeHypoidPinion(context is Context, pid is Id, g is map, b is map, hs is number, nPts is number, stepDeg is number)
{
    const blankSk = pid + "blanksk";
    sketchSegs(context, blankSk, plane(vector(0, 0, 0) * millimeter, vector(0, -1, 0), vector(1, 0, 0)), hypoidLoop([
                    vector(b.ti[1], b.ti[0]), vector(b.to[1], b.to[0]), vector(b.bo[1], b.bo[0]), vector(0, b.bo[0]),
                    vector(0, b.bi[0]), vector(b.bi[1], b.bi[0])]), 0, 1);
    opRevolve(context, pid + "blank", { "entities" : qSketchRegion(blankSk),
                "axis" : line(vector(0, 0, 0) * millimeter, vector(0, 0, 1)), "angleForward" : 2 * PI * radian });
    opDeleteBodies(context, pid + "delblank", { "entities" : qCreatedBy(blankSk, EntityType.BODY) });
    const blank = solidsOf(pid + "blank");

    // one tooth space, lofted through sections square to the pinion axis
    const twist = (b.xb - b.xa) * tanr(g.p.b1) / g.p.r1;
    const ns = max(5, ceil(twist * 180 / PI / stepDeg) + 1);
    var corner0 = 0;                                 // fillet heights of the previous section
    var corner1 = 0;
    var profiles = [];
    var sketches = [];
    for (var i = 0; i < ns; i += 1)
    {
        const x = b.xa + (b.xb - b.xa) * i / (ns - 1);
        const rTip = b.base + b.slope * (x - b.x0);
        const e0 = hypoidSide(g, x, rTip, 0, nPts);
        const e1 = hypoidSide(g, x, rTip, 1, nPts);
        const isFolded = i > 0 && max(abs(e0.corner - corner0), abs(e1.corner - corner1)) > 0.7 * g.mn;
        if (isFolded || !isOpenSpace(e0.flank, e1.flank) || !isOpenSpace(e0.fillet, e1.fillet) || isBent(e0.flank) || isBent(e1.flank))
            throw stopWith("The pinion's teeth would not come out in a usable shape. " ~ (g.u < 2 ?
                        "This happens when the two tooth counts are close. To fix it: more ring teeth, a smaller face width, or a ring spiral angle near 30 deg." :
                        "To fix it: a smaller axis offset or face width, or a pressure angle near 20 deg."),
                g.u < 2 ? ["ringTeeth", "faceWidthRatio", "ringSpiral"] : ["hypoidOffset", "faceWidthRatio", "pressureAngle"]);
        corner0 = e0.corner;
        corner1 = e1.corner;
        const t0 = e0.flank[0];
        const t1 = e1.flank[0];
        const r0 = e0.fillet[4];
        const r1 = e1.fillet[4];
        const out = 1 + 0.8 * g.mn / rTip;           // the cutter goes this much beyond the tips
        const segs = [
                segS(e0.flank),
                segS(e0.fillet),
                segA(r0, e0.root * unit2(r0 + r1), r1),
                segS(revArr(e1.fillet)),
                segS(revArr(e1.flank)),
                segL(t1, t1 * out),
                segA(t1 * out, rTip * out * unit2(t0 + t1), t0 * out),
                segL(t0 * out, t0)
            ];
        const sid = pid + ("s" ~ i);
        profiles = append(profiles, sketchSegs(context, sid, zPlane(x), flipSegs(segs, hs), 0, 1));
        sketches = append(sketches, qCreatedBy(sid, EntityType.BODY));
    }
    loftSolid(context, pid + "loft", profiles, "shape the teeth");
    opDeleteBodies(context, pid + "del", { "entities" : qUnion(sketches) });
    const cutter = solidsOf(pid + "loft");
    const copies = circularCopies(context, pid + "pat", cutter, g.z1);
    cutAll(context, pid, "cut", blank, qUnion([cutter, copies]), "cut the pinion's teeth");
}

/** True when side 1 of a tooth space stays ahead of side 0 all the way down. */
function isOpenSpace(side0 is array, side1 is array) returns boolean
{
    for (var i = 0; i < size(side0); i += 1)
    {
        if (side0[i][0] * side1[i][1] - side0[i][1] * side1[i][0] <= 0)
            return false;
    }
    return true;
}

/** True when a flank turns by more than 30 deg at one of its points. */
function isBent(pts is array) returns boolean
{
    for (var i = 2; i < size(pts); i += 1)
    {
        const v = pts[i - 1] - pts[i - 2];
        const w = pts[i] - pts[i - 1];
        if (v[0] * w[0] + v[1] * w[1] < 0.866 * len2(v) * len2(w))
            return true;
    }
    return false;
}

/** Closed loop of straight lines through pts. */
function hypoidLoop(pts is array) returns array
{
    var segs = [];
    for (var i = 0; i < size(pts); i += 1)
        segs = append(segs, segL(pts[i], pts[(i + 1) % size(pts)]));
    return segs;
}

/** Mirror a loop in its x axis when hs is -1. */
function flipSegs(segs is array, hs is number) returns array
{
    if (hs > 0)
        return segs;
    var out = [];
    for (var sg in segs)
    {
        if (sg.t == "S")
        {
            var pts = [];
            for (var q in sg.p)
                pts = append(pts, vector(-q[0], q[1]));
            out = append(out, segS(pts));
        }
        else if (sg.t == "A")
            out = append(out, segA(vector(-sg.a[0], sg.a[1]), vector(-sg.m[0], sg.m[1]), vector(-sg.b[0], sg.b[1])));
        else
            out = append(out, segL(vector(-sg.a[0], sg.a[1]), vector(-sg.b[0], sg.b[1])));
    }
    return out;
}

/**
 * Point of the ring's tooth space in the plane square to the pitch cone at cone distance A, as (sideways, up).
 * psiG = angle of that plane, k = level. side 0 / 1: the flank bounding the space.
 */
function hypoidGapPoint(g is map, A is number, psiG is number, k is number, side is number) returns Vector
{
    var y = 0;
    var w = k * A;
    for (var i = 0; i < 7; i += 1)
    {
        const xr = A * g.sg + w * g.cg;
        const rho = sqrt(xr * xr + y * y);
        const d = A * g.cg - w * g.sg;
        const A1 = rho * g.sg + d * g.cg;
        w += k * A1 - (rho * g.cg - d * g.sg);
        const e = hypoidHalf(g, k, side) - g.dj;
        const edge = hypoidTrace(g, A1) + (side == 1 ? e : 2 * PI / g.z2 - e);
        y = xr * tanr(edge - psiG);
    }
    return vector(y, w);
}

/** Point of the ring blank as (radius, z) at cone distance A and level k. */
function hypoidCone(g is map, A is number, k is number) returns Vector
{
    return vector(A * (g.sg + k * g.cg), g.zap - A * (g.cg - k * g.sg));
}

/** Ring blank outline: tip and root cones through the apex, ends square to the pitch cone, flat back. */
function hypoidRingBlank(g is map) returns map
{
    const TI = hypoidCone(g, g.Ai, g.kTip);
    const TO = hypoidCone(g, g.Ao, g.kTip);
    // the inner edge sits a little below the slot floors: a floor that runs exactly through it makes the cut fail at random
    const RI = hypoidCone(g, g.Ai, g.kRoot - 0.15 * g.mn / g.Ai);
    const Q = hypoidCone(g, g.Ao, g.kRoot - 2 * g.mn / g.Ao);
    return { "pts" : [TI, TO, Q, vector(0, Q[1]), vector(0, RI[1]), RI], "zBack" : Q[1], "zTop" : RI[1], "rToe" : RI[0] };
}

/** The ring gear in the working frame: axis Z, teeth up. */
function makeHypoidRing(context is Context, rid is Id, g is map, blankPts is array, hs is number, nPts is number, nSec is number)
{
    const blankSk = rid + "blanksk";
    sketchSegs(context, blankSk, plane(vector(0, 0, 0) * millimeter, vector(0, -1, 0), vector(1, 0, 0)), hypoidLoop(blankPts), 0, 1);
    opRevolve(context, rid + "blank", { "entities" : qSketchRegion(blankSk),
                "axis" : line(vector(0, 0, 0) * millimeter, vector(0, 0, 1)), "angleForward" : 2 * PI * radian });
    opDeleteBodies(context, rid + "delblank", { "entities" : qCreatedBy(blankSk, EntityType.BODY) });
    const blank = solidsOf(rid + "blank");

    // ---- one tooth space, lofted through planes square to the pitch cone
    const A0 = g.Ai - 1.7 * g.mn;
    const A1 = g.Ao + 1.7 * g.mn;
    var profiles = [];
    var sketches = [];
    for (var i = 0; i < nSec; i += 1)
    {
        const A = A0 + (A1 - A0) * i / (nSec - 1);
        const psiG = hypoidTrace(g, A) + PI / g.z2;
        var e0 = [];
        var e1 = [];
        for (var q = 0; q < nPts; q += 1)
        {
            const k = g.kRoot + (g.kTip - g.kRoot) * q / (nPts - 1);
            e0 = append(e0, hypoidGapPoint(g, A, psiG, k, 0));
            e1 = append(e1, hypoidGapPoint(g, A, psiG, k, 1));
        }
        const t0 = e0[nPts - 1];
        const t1 = e1[nPts - 1];
        const top = max(t0[1], t1[1]) + 0.8 * g.mn;
        const segs = [
                segS(e1),
                segL(t1, vector(t1[0], top)),
                segL(vector(t1[0], top), vector(t0[0], top)),
                segL(vector(t0[0], top), t0),
                segS(revArr(e0)),
                segL(e0[0], e1[0])
            ];
        const an = hs * psiG;
        const side = vector(-sinr(an), cosr(an), 0);
        const pl = plane(vector(A * g.sg * cosr(an), A * g.sg * sinr(an), g.zap - A * g.cg) * millimeter,
            vector(g.sg * cosr(an), g.sg * sinr(an), -g.cg), side);
        const sid = rid + ("s" ~ i);
        profiles = append(profiles, sketchSegs(context, sid, pl, flipSegs(segs, hs), 0, 1));
        sketches = append(sketches, qCreatedBy(sid, EntityType.BODY));
    }
    loftSolid(context, rid + "loft", profiles, "shape the ring gear's teeth");
    opDeleteBodies(context, rid + "del", { "entities" : qUnion(sketches) });
    const cutter = solidsOf(rid + "loft");
    const copies = circularCopies(context, rid + "pat", cutter, g.z2);
    cutAll(context, rid, "cut", blank, qUnion([cutter, copies]), "cut the ring gear's teeth");
}
