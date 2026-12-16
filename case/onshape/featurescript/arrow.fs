FeatureScript 3149;
import(path : "onshape/std/geometry.fs", version : "3149.0");

annotation { "Default Units" : ["cubicMillimeter", "degree", "degreePerSecond", "gram", "gramPerCubicCentimeter", "hertz", "joule", "kilopascal", "meterPerSecondSquared", "millimeter", "newton", "newtonMeter", "second", "squareMillimeter"] }
export function main()
{
    return build({});
}

export function build()
{
    return buildPrivate({});
}

export function build(configuration is map)
{
    return buildPrivate(configuration);
}

const buildPrivate = definePartStudio(function(context is Context, configuration is map, lookup is function)
    precondition
    {
    }
    {
        const id is Id = newId();
        annotation { 'unused' : true }
        var features = {};
        features.FrxUIB1uDJeJAh3_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFrxUIB1uDJeJAh3_0 = { "cFjwNDPmxXa4.bottom" : [-0.0012216495143664563, 0.012, 1.0, 0.0, -0.0012783504856335433, 0.003721649514366456], "cFjwNDPmxXa4.top" : [-1.0309277245686741E-4, 0.0, 1.0, 0.0, -0.002396907227543134, 0.002603092772456869], "cFjwNDPmxXa4.left" : [-0.0025, 0.005030927778152869, -3.6739403974420594E-16, -1.0, -0.006969072221847132, 0.005030927778152869], "cFjwNDPmxXa4.right" : [0.0025000000000000005, 0.005835051510484818, -3.6739403974420594E-16, -1.0, -0.006164948489515182, 0.005835051510484818], "QWMxg3sRy9bw" : [-0.003, 0.0, -1.0, 0.0, -0.003, 0.003], "Sq39dJfCnydX" : [-0.002791911626982929, -0.003208088373017073, 0.7071067811865477, -0.7071067811865475, -0.00453692208641218, 0.003948359287826391], "nB9ugpeVraHG" : [0.0024347648928290783, -0.0035652351071709214, 0.7071067811865476, 0.7071067811865476, -0.0034432775326287586, 0.005042003841609813], "t5V4J8g2yKtR" : [0.003639175189232578, 1.9961667467546274E-19, -1.0, -5.485217509343305E-17, -0.002360824810767422, 0.003639175189232578] };
                    {
                    }
                    var hdizeNmUFYbsCa_query;
                    hdizeNmUFYbsCa_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S3.7$TopplaneOpS9$queryTypeS5$DUMMY",id);
                    annotation { "Feature Name" : "Sketch 1" }
                    var sketch = newSketch(context, id + "FrxUIB1uDJeJAh3_0", { "sketchPlane" : qUnion([hdizeNmUFYbsCa_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3029_VERSION_BUMP });
                    skLineSegment(sketch, "cFjwNDPmxXa4.bottom", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "cFjwNDPmxXa4.top", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "cFjwNDPmxXa4.left", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "cFjwNDPmxXa4.right", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "QWMxg3sRy9bw", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "Sq39dJfCnydX", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "nB9ugpeVraHG", { "construction" : false, "index" : "7" });
                    skLineSegment(sketch, "t5V4J8g2yKtR", { "construction" : false, "index" : "8" });
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.perpendicular", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "cFjwNDPmxXa4.top", "localSecond" : "cFjwNDPmxXa4.left" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "cFjwNDPmxXa4.bottom", "localSecond" : "cFjwNDPmxXa4.top" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.parallel.2", { "constraintType" : ConstraintType.PARALLEL, "index" : "2", "name" : "", "localFirst" : "cFjwNDPmxXa4.left", "localSecond" : "cFjwNDPmxXa4.right" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "cFjwNDPmxXa4.top" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.corner0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "cFjwNDPmxXa4.bottom.start", "localSecond" : "cFjwNDPmxXa4.left.start" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "cFjwNDPmxXa4.bottom.end", "localSecond" : "cFjwNDPmxXa4.right.start" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.corner2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "cFjwNDPmxXa4.top.start", "localSecond" : "cFjwNDPmxXa4.left.end" });
                    }
                    {
                        skConstraint(sketch, "cFjwNDPmxXa4.corner3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "cFjwNDPmxXa4.top.end", "localSecond" : "cFjwNDPmxXa4.right.end" });
                    }
                    {
                        var pNUVUBlnxTPLiM_query;
                        pNUVUBlnxTPLiM_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "QWMxg3sRy9bw.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "QWMxg3sRy9bw.start", "externalSecond" : qUnion([pNUVUBlnxTPLiM_query]) });
                    }
                    {
                        skConstraint(sketch, "QWMxg3sRy9bw.endSnap0", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "2", "name" : "", "localFirst" : "QWMxg3sRy9bw" });
                    }
                    {
                        skConstraint(sketch, "Sq39dJfCnydX.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "Sq39dJfCnydX.start", "localSecond" : "QWMxg3sRy9bw.end" });
                    }
                    {
                        var nTXgsikqEfvKok_query;
                        nTXgsikqEfvKok_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "Sq39dJfCnydX.endSnap0", { "constraintType" : ConstraintType.VERTICAL, "index" : "1", "name" : "", "localFirst" : "Sq39dJfCnydX.end", "externalSecond" : qUnion([nTXgsikqEfvKok_query]) });
                    }
                    {
                        skConstraint(sketch, "nB9ugpeVraHG.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "nB9ugpeVraHG.start", "localSecond" : "Sq39dJfCnydX.end" });
                    }
                    {
                        var WPtzUAxtmyzcjg_query;
                        WPtzUAxtmyzcjg_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "nB9ugpeVraHG.endSnap0", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "3", "name" : "", "localFirst" : "nB9ugpeVraHG.end", "externalSecond" : qUnion([WPtzUAxtmyzcjg_query]) });
                    }
                    {
                        skConstraint(sketch, "t5V4J8g2yKtR.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "t5V4J8g2yKtR.start", "localSecond" : "nB9ugpeVraHG.end" });
                    }
                    {
                        skConstraint(sketch, "t5V4J8g2yKtR.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "t5V4J8g2yKtR.end", "localSecond" : "QWMxg3sRy9bw.start" });
                    }
                    {
                        skConstraint(sketch, "djxcQiWivsU7", { "constraintType" : ConstraintType.EQUAL, "index" : "1", "name" : "", "localFirst" : "t5V4J8g2yKtR", "localSecond" : "QWMxg3sRy9bw" });
                    }
                    {
                        skConstraint(sketch, "9E3WqKSj5okN", { "constraintType" : ConstraintType.MIDPOINT, "index" : "1", "name" : "", "localEntity1" : "cFjwNDPmxXa4.top", "localEntity2" : "QWMxg3sRy9bw.start" });
                    }
                    {
                        skConstraint(sketch, "c1kFPeHuAAUa", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "QWMxg3sRy9bw.end", "localSecond" : "nB9ugpeVraHG.end", "direction" : DimensionDirection.HORIZONTAL, "length" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.7593069313297132, "labelDistance" : -0.0035150167532265186 * meter });
                    }
                    {
                        skConstraint(sketch, "T5UcOuKdc4Xw", { "constraintType" : ConstraintType.DISTANCE, "index" : "2", "name" : "", "localFirst" : "Sq39dJfCnydX.end", "localSecond" : "QWMxg3sRy9bw.start", "direction" : DimensionDirection.VERTICAL, "length" : { 'value' : try(6 * millimeter), 'expression' : "6 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.7894307977339357, "labelDistance" : -0.008260714821517467 * meter });
                    }
                    {
                        skConstraint(sketch, "mj7E60tKm0NZ", { "constraintType" : ConstraintType.LENGTH, "index" : "1", "name" : "", "localFirst" : "cFjwNDPmxXa4.bottom", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.33099105438500326, "labelDistance" : -7.132020426427431E-4 * meter });
                    }
                    {
                        skConstraint(sketch, "kgIFVd0lrJTW", { "constraintType" : ConstraintType.LENGTH, "index" : "2", "name" : "", "localFirst" : "cFjwNDPmxXa4.left", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.3614597120396803, "labelDistance" : 0.0012625262048095469 * meter });
                    }
                    skSetInitialGuess(sketch, initialGuessFrxUIB1uDJeJAh3_0);
                    skSolve(sketch);
                }
            };
        try(features.FrxUIB1uDJeJAh3_0(id));
        features.Fs5lks4YbkrnuvZ_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var MeXJhtzJvFPpSH_query;
                    MeXJhtzJvFPpSH_query=qCompressed(1.0,"&367$eJydUtty2jAU/Bn1EQb5Bn70RRCTGpMjl5CnjG0Jo7bYjiwK/vsKO3SaNHQ6fZO0u2d3JX3ybfRw5LKLbYoNxESbHXJRHjMl6irMVObh2PgTSbuG0xlKk3XyOVk86SWvlFCCt57jGcEkdmiOGJfiB2dzWR/0iU2zgdRdxH6GyK8NtRAJF0RL9qJVtexexwdAvDRKVhqoGy5754j5BoqYhynGYwfN5flL5ONjuORLb28+T05C8qShLnq5tOoHMUTvSRrcPZNVGqVPlKP2G1fFfggQMVqMTVTMv55W4fpw3maWqhuYXIoDBgNMz+gr2WABnoAdTKmDNgRSsoUpzMANCp1mxMZTJA6NFJWCgk5RFK8hWqUhvoo9U8v7pQ3OoIQcCmDA6QibYwt95zt1g1Cgh8f4XJotdG5+0gSMXxnY1HYu0lYEKAnScIR/019QwDr4bniWocO7coDtK+EfctpIinJ/O6iyN9ZyVhrdvYL3QQEzwM7tfP0d5x/hzhW/6UtfTJctd0HVse3/Tah891g2fCOzu8VfJ4CRfYj3n8NCcy8gb7GfIAgDmw==",id);
                    var kfiJWBIGorrBRw_query;
                    kfiJWBIGorrBRw_query=qCompressed(1.0,"&323$eJyNUU132jAQ/DPbIzwk23wcjS1Sk4LJSk2TU55tqaC2xq4sCv73lQ1p07Tk9SZpZnZmVu/mAdwdlGlXAScUpG6yMtfbQ2Z1tY8zm4VkRf9GRFsrPgWRbtIP6c2jO6q91VarJgxCGo3ctBykMvqHkgtTlf1Ldia1nXieAft14T6w+IY5yU43tjLtZXyELBRJunZAVSvTOydyTiGRIeGEDMewMKePyZwc4qVahjvvaXTURqU1n8H3rlU/SAK/ZSJ6/8TWIhGPXEHzVdlidw6QSF64QcXiy3Edb8rTQ+bnlbVViQGOcYJTnEWFsxvI4QR0WRu9t1jwCSSrDSZrEQ9I33iMftfytwpzLFCi4gPiDT2wVY2jbptIkKIX0vOe0EcyxSCa8DHcMxTs4aIm1MmJF5NnXug55hsWPnxTn+0VQgF3n1anrddgO8uPjkBmL3zculwThpxFAslL/SUFkvy5ZBf3VQ8kmVP9b84AjN7urge1wb2/nG5pe2vxdVCkziy/nq9fp3obp8W/8KD/Ax8WYcT+xH4CE/XvrQ==",id);
                    annotation { "Feature Name" : "Extrude 1" }
                    extrude(context, id + "Fs5lks4YbkrnuvZ_0", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([MeXJhtzJvFPpSH_query, kfiJWBIGorrBRw_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3029_VERSION_BUMP });
                }
            };
        try(features.Fs5lks4YbkrnuvZ_0(id));
        return context;
    }, millimeter, {});
