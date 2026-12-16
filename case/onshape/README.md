# HALO-90 Onshape reference for SolidCraft

Captured 2026-12-16 from [halo-90-accel, Main](https://cad.onshape.com/documents/3b7504cf0e16bda94d1bc3df/w/62a7c53907fa1412f8767f29/e/6babe7b9beada46c84f9400f) in the local Git checkout on `1v0`. Main is a live workspace. Its revision may differ from the hardware revision in Git.

## Where to start

Use the STEP files as reference solids and the FeatureScript files as a guide to rebuilding sketches, dimensions and operations in SolidCraft. The STEP files preserve shape and placement. Editable constraints, feature history and assembly mates need to be recreated. The parametric SolidCraft models rebuilt from these files, and how closely they match, are in [case/solidcraft](../solidcraft/).

| Component | Reference | What to rebuild or check |
| --- | --- | --- |
| Storage case | [Both halves](step/case.step), [top](parts/caseTop.step), [bottom](parts/caseBottom.step), [script](featurescript/case.fs) | 39 × 74 × 16.4 mm together. The script has 18 sketches, 21 extrudes and 7 circular patterns. Promote the repeated dimensions and pocket sizes to shared parameters. The older case files one level up are a different size. |
| Alignment tools | [Both bodies](step/Part-Studio-2.step), [base](parts/alignBase.step), [top](parts/alignTop.step), [script](featurescript/Part-Studio-2.fs) | Each is 26.6 × 40 mm in plan. Base height is 8 mm and top height is 11 mm. Recreate 22 in-context references against the hoop, PCB and holder geometry. The source sets 0.2 mm clearance. |
| Cover | [STEP](step/cover.step), [script](featurescript/cover.fs) | 24 mm nominal PCB, 0.1 mm clearance, 1.2 mm wall. Both earwire values follow the wall thickness. |
| Hoop | [STEP](step/earringHoop.step), [script](featurescript/earringHoop.fs) | 0.1 mm clearance, 0.4 mm nozzle and 0.2 mm layer. Keep printing parameters independent from the PCB dimensions. |
| Magnets | [2 × 1](step/2x1-N35.step), [5 × 3](step/5x3-N35.step) | Diameter × height in mm. Edge fillet radii are 0.1 and 0.2 mm respectively. The FDM case assembly places two small and four large magnets. |
| Arrow | [STEP](step/arrow.step), [script](featurescript/arrow.fs) | One sketch and one extrusion, 12 × 18 × 0.2 mm envelope. |
| Battery | [Modified cell](step/CR-2032-v1.step), [script](featurescript/CR-2032-v1.fs) | The imported 20 × 3.2 mm reference has a subsequent sketch and extrusion. The resulting envelope is 20 × 3.3 mm. |
| PCB and components | [Onshape STEP](step/halo-90-accel.step), [original import](imports/halo-90-accel.step), [KiCad project](../../pcb/) | Use as fit references. The script calls an Onshape import. The original matches the existing case/halo-90-accel.step byte for byte. Verify against the intended KiCad revision before printing. |
| Leverback | [Onshape STEP](step/leverback.step), [original](imports/leverback1.STEP), [repo alternative](../../pcb/components/leverbackEarwire/leverback_earwire.step) | Onshape has two closed solids and five open shells. The files named leverback-1 and leverback-2 contain only the closed bodies. The original imports as surfaces. The repo alternative has three solids and a different envelope. Verify the actual hinge, wire and attachment geometry before using it. |
| Magnet gluing jigs | [Existing top jig](../magnetJig.STEP), [assembly notes](../../readme.md#magnets) | The project manual describes a pair. The top jig is labeled MJ_Top. No separate bottom jig or matching jig feature history was identified in this Onshape document. Derive and check both against the chosen case revision. |

## Assembly checks

- [FDM case](step/earringFDMcase.step) expands to 785 solids. The STEP file reuses two magnet shapes for six placements. The assembled case spans 74 × 39 × 16.4 mm in assembly axes.
- [Earring with holder](step/earringW-holder.step) expands to 779 solids. It contains the PCB assembly, hoop, alignment base and a battery positioned off the board. The alignment top is in Part Studio 2. Use the holder assembly as a layout reference.
- [Assembly locations](assembly-locations.csv) lists selected bounding box centers and spans in each assembly's own axes. These are measurements, not mate definitions. Both boards measure 24 mm across and the PCB solid alone measures 0.71 mm thick. The KiCad stackup and cover script use a nominal 0.8 mm. Check the finished board including outer layers before setting the fit.

## Files and verification

- [STEP](step/) contains ten nonempty Part Studios and two assemblies. [Parts](parts/) contains six closed solids extracted with FreeCAD 1.1.3, retaining their studio placements. [Originals](imports/) contains the four files in CAD Imports.
- [FeatureScript](featurescript/) contains all eleven Part Studios, including empty Part Studio 1. Six came from the attached scripts, one from the inline PCB snippet with formatting normalized, and four from Show code. The scripts use version 3149 and retain Onshape-specific identifiers. Imported files do not automatically resolve those references. [Named variables](variables.csv) preserves the source spelling and formulas. Dimensions embedded in sketches and feature dialogs are in the scripts.
- [STLs](stl/) are FreeCAD tessellations for prototyping in millimetres, with 0.01 mm linear and 0.15 rad angular deflection. All twelve passed the mesh solid check. Preserve the STEP files for modeling. Orient each mesh in the slicer before printing.
- [Drawing PDF](drawing/Drawing-1.pdf) and [DXF](drawing/Drawing-1.dxf) are Onshape exports. Confirm scale and units before using drawing geometry.
- [Geometry checks](geometry.csv) record FreeCAD validity, solid counts, axis-aligned spans and volumes for all 22 STEP files. Open surfaces can pass validity checks. Volumes are omitted for the mixed or surface-only leverback files. Assembly volumes do not establish fit. The six extracted STEP files were reimported and their volumes compared. No physical fit, motion or print test has been performed.
