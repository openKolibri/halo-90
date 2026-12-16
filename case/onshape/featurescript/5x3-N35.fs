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
        features.Fg0SPiqkibzMx5X_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFg0SPiqkibzMx5X_0 = { "MX2EFzGAPCzA" : [0.0, 0.0, 1.0, 0.0, 0.0025, -1.0] };
                    {
                    }
                    var xYHSuBuzKQQeGg_query;
                    xYHSuBuzKQQeGg_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S3.7$TopplaneOpS9$queryTypeS5$DUMMY",id);
                    annotation { "Feature Name" : "Sketch 1" }
                    var sketch = newSketch(context, id + "Fg0SPiqkibzMx5X_0", { "sketchPlane" : qUnion([xYHSuBuzKQQeGg_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "MX2EFzGAPCzA", { "construction" : false, "index" : "1" });
                    {
                        var kvUZYfQAPlWUfI_query;
                        kvUZYfQAPlWUfI_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "MX2EFzGAPCzA.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "MX2EFzGAPCzA.center", "externalSecond" : qUnion([kvUZYfQAPlWUfI_query]) });
                    }
                    {
                        skConstraint(sketch, "dPzR1ib7GvYS", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "MX2EFzGAPCzA", "length" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "labelRatio" : 1.9158490446185001, "labelAngle" : -0.018635596377270074 * radian });
                    }
                    skSetInitialGuess(sketch, initialGuessFg0SPiqkibzMx5X_0);
                    skSolve(sketch);
                }
            };
        try(features.Fg0SPiqkibzMx5X_0(id));
        features.FiB4TwLw8zDBNY2_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var RrUrJFfxgeobhD_query;
                    RrUrJFfxgeobhD_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fg0SPiqkibzMx5X_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$MX2EFzGAPCzAR5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD1R5C7S4$FACER7R8R9R12RcR13",id);
                    annotation { "Feature Name" : "Extrude 1" }
                    extrude(context, id + "FiB4TwLw8zDBNY2_0", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([RrUrJFfxgeobhD_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(3 * millimeter), 'expression' : "3 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : true, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FiB4TwLw8zDBNY2_0(id));
        features.FgeMno1FveveeA5_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var eRTjxSpBuzeEGX_query;
                    eRTjxSpBuzeEGX_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fg0SPiqkibzMx5X_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$MX2EFzGAPCzAR4R5R6R7S7$isStartFR8CbA1S11.9$FiB4TwLw8zDBNY2_0opExtrudeRbS8$CAP_EDGE",id);
                    var sEIYNxHtSbmLMH_query;
                    sEIYNxHtSbmLMH_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fg0SPiqkibzMx5X_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$MX2EFzGAPCzAR4R5R6R7S7$isStartTR8CbA1S11.9$FiB4TwLw8zDBNY2_0opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Fillet 1" }
                    fillet(context, id + "FgeMno1FveveeA5_1", { "filletType" : FilletType.EDGE, "entities" : qUnion([eRTjxSpBuzeEGX_query, sEIYNxHtSbmLMH_query]), "side1Face" : qUnion([]), "side2Face" : qUnion([]), "centerFaces" : qUnion([]), "tangentPropagation" : true, "blendControlType" : BlendControlType.RADIUS, "crossSection" : FilletCrossSection.CIRCULAR, "radius" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "nonCircularRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "width" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "rho" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "magnitude" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "defaultsChanged" : true, "isAsymmetric" : false, "otherRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipAsymmetric" : false, "isPartial" : false, "startPartialType" : EndTypePartialFillet.PERCENTAGE, "startPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "startPartialEntity" : qUnion([]), "partialFirstEdgeTotalParameter" : { 'value' : try(0.01), 'expression' : "0.01" }.value, "partialOppositeParameter" : true, "useTrimmedFirstBound" : false, "secondBound" : false, "endPartialType" : EndTypePartialFillet.PERCENTAGE, "endPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endPartialEntity" : qUnion([]), "useTrimmedSecondBound" : false, "partialSecondEdgeTotalParameter" : { 'value' : try(0.99), 'expression' : "0.99" }.value, "isVariable" : false, "vertexSettings" : [], "pointOnEdgeSettings" : [], "smoothTransition" : false, "allowEdgeOverflow" : true, "keepEdges" : qUnion([]), "smoothCorners" : false, "smoothCornerExceptions" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FgeMno1FveveeA5_1(id));
        return context;
    }, millimeter, {});
