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
        features.FkeCAcRyV8fQ7cS = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "Import 1" }
                    importForeign(context, id + "FkeCAcRyV8fQ7cS", { "dependsOnBlob" : true, "blobData" : e2246a41b900d127c261d6341::mc8607f2cf415f4543e8a8a7d::BLOB_DATA as CADImportData, "flatten" : false, "specifyUnits" : false, "specifyMaterialData" : false, "yAxisIsUp" : false, "importAppearances" : true, "importMaterialDensity" : false, "allowFaultyParts" : true, "createComposite" : false, "compositeName" : "CR-2032 v1", "fixSingleCompositeEmptyName" : false, "maxAssembliesToCreate" : 100.0, "asVersion" : FeatureScriptVersionNumber.V3029_VERSION_BUMP });
                }
            };
        try(features.FkeCAcRyV8fQ7cS(id));
        features.FXywYw3SZTrmpD0_84 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFXywYw3SZTrmpD0_84 = { "Q4kR8DXvN9yF" : [-6.872685480630025E-5, 0.0023954040370881557, -0.028679330864972787, 0.999588663391666, -0.002396389759924249, 0.002396389759924249], "XEshmykkpEVR" : [-0.0010456957268157531, 0.005641180090606213, 0.0022344669906589035, 0.0, 0.002750847954303026], "iHUYxbOGxsY0" : [-0.008928517248932438, -2.207289217039959E-4, 0.017791060773131702, 3.2526065174565133E-18, 0.0033109005307778716] };
                    {
                    }
                    var LPSUhgKQepelTy_query;
                    LPSUhgKQepelTy_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONS9$importTagD14Sb$operationIdB2$IdA1Sf.8$FkeCAcRyV8fQ7cSimportOpS9$queryTypeS6$IMPORT",id);
                    annotation { "Feature Name" : "Sketch 1" }
                    var sketch = newSketch(context, id + "FXywYw3SZTrmpD0_84", { "sketchPlane" : qUnion([LPSUhgKQepelTy_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3029_VERSION_BUMP });
                    skLineSegment(sketch, "Q4kR8DXvN9yF", { "construction" : true, "index" : "1" });
                    skText(sketch, "XEshmykkpEVR", { "index" : "1", "fontName" : "OpenSans-Regular.ttf", "text" : "+", "mirrorHorizontal" : false, "mirrorVertical" : false });
                    skText(sketch, "iHUYxbOGxsY0", { "index" : "2", "fontName" : "OpenSans-Regular.ttf", "text" : "CR-2032", "mirrorHorizontal" : false, "mirrorVertical" : false });
                    {
                        var kLRnyqIAirvAFd_query;
                        kLRnyqIAirvAFd_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "Q4kR8DXvN9yF.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "Q4kR8DXvN9yF.start", "externalSecond" : qUnion([kLRnyqIAirvAFd_query]) });
                    }
                    {
                        skConstraint(sketch, "XEshmykkpEVR.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "XEshmykkpEVR.sketch_text.baseline" });
                    }
                    {
                        skConstraint(sketch, "iHUYxbOGxsY0.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "2", "name" : "", "localFirst" : "iHUYxbOGxsY0.sketch_text.baseline" });
                    }
                    skSetInitialGuess(sketch, initialGuessFXywYw3SZTrmpD0_84);
                    skSolve(sketch);
                }
            };
        try(features.FXywYw3SZTrmpD0_84(id));
        features.FgpDzRm4sETMug7_84 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var FFLzzGjGCBuxUD_query;
                    FFLzzGjGCBuxUD_query = qSketchRegion(id + "FXywYw3SZTrmpD0_84", true);
                    var JOMuwpJeYbeVDa_query;
                    JOMuwpJeYbeVDa_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$BODYSb$historyTypeS8$CREATIONS9$importTagD-0.5Sb$operationIdB2$IdA1Sf.8$FkeCAcRyV8fQ7cSimportOpS9$queryTypeS6$IMPORT",id);
                    annotation { "Feature Name" : "Extrude 1" }
                    extrude(context, id + "FgpDzRm4sETMug7_84", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([FFLzzGjGCBuxUD_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([JOMuwpJeYbeVDa_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3029_VERSION_BUMP });
                }
            };
        try(features.FgpDzRm4sETMug7_84(id));
        return context;
    }, millimeter, {});
