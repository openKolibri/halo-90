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
        features.FoF63UeCs8WLDN0_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FoF63UeCs8WLDN0_0", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "clearence", "lengthValue" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FoF63UeCs8WLDN0_0(id));
        features.FnNRJZdXrt55xhL_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FnNRJZdXrt55xhL_0", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "nozzleThickness", "lengthValue" : { 'value' : try(0.4 * millimeter), 'expression' : "0.4 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(0.4 * millimeter), 'expression' : "0.4 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FnNRJZdXrt55xhL_0(id));
        features.FeCb0S2eedhdv7P_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFeCb0S2eedhdv7P_0 = { "bccZab7xrFbm" : [0.0, 0.0, 1.0, 0.0, 0.012, -1.0], "px75UitO3IKG.0" : [0.0, 0.0, 1.0, 0.0, 0.0121, -1.0], "Mwt9MvC8vjsK.0" : [0.0, 0.0, 1.0, 0.0, 0.0133, -1.0], "px75UitO3IKG.distance" : [3.141592653589793, 3.141592653589793], "px75UitO3IKG.0.offset" : [0.0, 0.0, 0.0, 0.0], "Mwt9MvC8vjsK.distance" : [3.141592653589793, 3.141592653589793], "Mwt9MvC8vjsK.0.offset" : [0.0, 0.0, 0.0, 0.0] };
                    {
                    }
                    var UtLhZIAqUYtyaA_query;
                    UtLhZIAqUYtyaA_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S3.7$TopplaneOpS9$queryTypeS5$DUMMY",id);
                    annotation { "Feature Name" : "Sketch 1" }
                    var sketch = newSketch(context, id + "FeCb0S2eedhdv7P_0", { "sketchPlane" : qUnion([UtLhZIAqUYtyaA_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "bccZab7xrFbm", { "construction" : true, "index" : "1" });
                    skCircle(sketch, "px75UitO3IKG.0", { "construction" : false, "index" : "2" });
                    skCircle(sketch, "Mwt9MvC8vjsK.0", { "construction" : false, "index" : "3" });
                    {
                        var yhXPdDuwHWxWfq_query;
                        yhXPdDuwHWxWfq_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "bccZab7xrFbm.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "bccZab7xrFbm.center", "externalSecond" : qUnion([yhXPdDuwHWxWfq_query]) });
                    }
                    {
                        skConstraint(sketch, "1FDXDMHR6cXS", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "bccZab7xrFbm", "length" : { 'value' : try(24 * millimeter), 'expression' : "24 mm" }.value, "labelRatio" : 0.6554983685289937, "labelAngle" : 0.1730703227702944 * radian });
                    }
                    {
                        skConstraint(sketch, "px75UitO3IKG.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "bccZab7xrFbm", "localSecond" : "px75UitO3IKG.0", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('clearence')), 'expression' : "#clearence" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.5, "labelDistance" : -9.62964972193618E-35 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "px75UitO3IKG.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "1", "name" : "", "localOffset" : "px75UitO3IKG.0", "localMaster" : "bccZab7xrFbm", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "Mwt9MvC8vjsK.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "2", "name" : "", "localFirst" : "px75UitO3IKG.0", "localSecond" : "Mwt9MvC8vjsK.0", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('nozzleThickness') * 3), 'expression' : "#nozzleThickness*3" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.5, "labelDistance" : 0.0 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "Mwt9MvC8vjsK.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "2", "name" : "", "localOffset" : "Mwt9MvC8vjsK.0", "localMaster" : "px75UitO3IKG.0", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    skSetInitialGuess(sketch, initialGuessFeCb0S2eedhdv7P_0);
                    skSolve(sketch);
                }
            };
        try(features.FeCb0S2eedhdv7P_0(id));
        features.FMaWDw8wciywT7J_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var LcOixTvNOaOeoy_query;
                    LcOixTvNOaOeoy_query=qCompressed(1.0,"&19e$eJxlUEtzgjAQ/jPbow6JInrEEG3GIjZJD54cIDs17SgUIpZ/3xQ7Tju97Ozu99jHwzKE5ws2fRoqQsHYNj8V9vWSO1udk9zlMUnpf0T3Nao56GyXPWXrvU/x7Kyz2MY0pizwbgUYbGyHZtVUp6GT30j9t3iZA78Xago8WXMvOdrWVU3/Y88kj7XIth6oamyGycIsKQgTE0XIeAYrZEWgKKI5mi7aHYKrbTCr1QI+vq8ajAyoDdfs8cC3Wui9Qmjf0ZXH2wLCqHJMoP6MwhfrsonYrAMZypmM5FwuWOknjcw4AnuqG3t2slQRiHQnxVYnI3I7Vk6HeFfJQpbSSPTOIzKF9OoWacfm3Vu7+UUi1LPIJCEyZJH/wSpm/C/0Bc9GhE4=",id);
                    annotation { "Feature Name" : "Extrude 1" }
                    extrude(context, id + "FMaWDw8wciywT7J_0", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([LcOixTvNOaOeoy_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(0.8 * millimeter), 'expression' : "0.8 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FMaWDw8wciywT7J_0(id));
        features.FFf57qWEXPVdBPU_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFFf57qWEXPVdBPU_1 = { "u64MaHFFeELl.0" : [0.0, -8.1439012143298985E-19, 1.0, 0.0, 0.0133, -1.0], "SmE21NjrhqwE" : [0.0, -8.1439012143298985E-19, 1.0, 0.0, 0.011, -1.0] };
                    {
                    }
                    var xLOHvyLvbGtdjb_query;
                    xLOHvyLvbGtdjb_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$FACER6R7S7$isStartTR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 2" }
                    var sketch = newSketch(context, id + "FFf57qWEXPVdBPU_1", { "sketchPlane" : qUnion([xLOHvyLvbGtdjb_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "u64MaHFFeELl.0", { "construction" : false, "index" : "1" });
                    skCircle(sketch, "SmE21NjrhqwE", { "construction" : false, "index" : "2" });
                    {
                        var xXTBWEnKnRWzzP_query;
                        xXTBWEnKnRWzzP_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$Mwt9MvC8vjsK0R4C6S4$FACER6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_FACE",id);
                        var KWtwIJYicRCfPn_query;
                        KWtwIJYicRCfPn_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$Mwt9MvC8vjsK0R4R5R6R7S7$isStartTR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "u64MaHFFeELl.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "u64MaHFFeELl.0", "externalSecond" : qUnion([qCoEdge(xXTBWEnKnRWzzP_query, KWtwIJYicRCfPn_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "SmE21NjrhqwE.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "SmE21NjrhqwE.center", "localSecond" : "u64MaHFFeELl.0.center" });
                    }
                    {
                        skConstraint(sketch, "sam2h1ZhMM9h", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "SmE21NjrhqwE", "length" : { 'value' : try(22 * millimeter), 'expression' : "22 mm" }.value, "labelRatio" : 0.773394455071678, "labelAngle" : 2.0713278202313408 * radian });
                    }
                    skSetInitialGuess(sketch, initialGuessFFf57qWEXPVdBPU_1);
                    skSolve(sketch);
                }
            };
        try(features.FFf57qWEXPVdBPU_1(id));
        features.FFtwZnl8VR7SIXC_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FFtwZnl8VR7SIXC_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "layerThickness", "lengthValue" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FFtwZnl8VR7SIXC_1(id));
        features.F7Xt0nodSDSUDUT_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var uaGkJZDHlNpIdW_query;
                    uaGkJZDHlNpIdW_query=qCompressed(1.0,"&22f$eJxlUdty4iAYfpl/L3VCNEYvMSGWrTks0Ha9ymBgK7PVpARr8/ZF7WE6vWGAj+/082sZwZ+jtkMecRSCMr3cb83jUTrTHlLpJEZ5+BMRQ6f5HERZletytfFbfXDGGd3jEIdJ4NW2oLQ1L1pltt1fbuT10XAmLyWQzwOfAklXxFN2pnetHd7lE0awoGXhgbbT9uJM1TIEqjDiCI1nkGX/ovj5gfyt7tWyuqvRyVhddnwBz+dWFyEF/JaI5KYmhaBiwzX0/7VrdtcAVPFmjOA4m+byJss0WT8FLGIzFrM5WySNdxqpcQxm31lzcKzhMdC8YrQQ6Qhdy7KpX2csOA+L+WQTKBld0QKv65RUpEhJkWx8ptaaR3OQTz1GF9p3G19opCHTyTbgodZqp17iqg5YwxTTPuQITaF7jaM748oJvV190H0g03MnrRNfSgvIcvmQnuanxgwnEf+ug7Yjr84elfYd/HBxVZ+n/hWCodB7oUmKWJTE/lMynJDv0BsJAq97",id);
                    var FLPvMHfvcraOjK_query;
                    FLPvMHfvcraOjK_query=qCompressed(1.0,"&22c$eJxlUd1y4iAYfZlvL3VCbIxeYkIs25pkgbbrVQYDrbSriQQb8/ZF3W2nszcMcDh/Hz8WEfw6ajusIo5CUKaTu415OUpnmn0qncRoFf6PiKHVfAaiKIv7Yrn2W713xhnd4RCHSeDVNqC0Ne9aZbbZXW7k9dFwJi8kkM8DvwGSLomnbE3nGjv8lU8YwYIWuQeaVtuLM1WLEKjCiCM0nkKWPUfx4Yn8Lh/VonyoUG+sLlo+h8O51UVIAb8jIrmtSC6oWHMN3Zt29fYagCpeA9+REOWvdnvoCYvYlMVsxuZJ7W1GahyD2bXW7B2reQx0VTKai3SErk3ZjV+nLDhPivlYEygYXdIc31cpKUmekjxZ+0CNNS9mL/90GF1o3218m5GGTCebgIdaq616j8sqYDVTTPN6jKA9xdGDccWE3i2Df2yfx3TcSevEl9AcspV8SvtZX5uhF/HPKmhacnL2qLSv4AeLy+o88a8MDIXeCk0Y8sGS2P9IhhPyHfsA1aKvYg==",id);
                    var KWyddbWQJDfDCx_query;
                    KWyddbWQJDfDCx_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$BODYR6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 2" }
                    extrude(context, id + "F7Xt0nodSDSUDUT_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([uaGkJZDHlNpIdW_query, FLPvMHfvcraOjK_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(lookup('layerThickness') * 3), 'expression' : "#layerThickness*3" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([KWyddbWQJDfDCx_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F7Xt0nodSDSUDUT_1(id));
        features.FPhCWrqbsIo1JJp_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFPhCWrqbsIo1JJp_1 = { "0h0m1NPJZIUb.0" : [0.0, 7.409113134841487E-19, 1.0, 0.0, 0.0117, -1.0], "meri9TCAkZxf.0" : [0.0, 8.1439012143298985E-19, 1.0, 0.0, 0.0133, -1.0], "0h0m1NPJZIUb.distance" : [3.141592653589793, 3.141592653589793], "0h0m1NPJZIUb.0.offset" : [0.0, 0.0, 0.0, 0.0] };
                    {
                    }
                    var mCNorbuVYSSPhF_query;
                    mCNorbuVYSSPhF_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 3" }
                    var sketch = newSketch(context, id + "FPhCWrqbsIo1JJp_1", { "sketchPlane" : qUnion([mCNorbuVYSSPhF_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "0h0m1NPJZIUb.0", { "construction" : false, "index" : "1" });
                    skCircle(sketch, "meri9TCAkZxf.0", { "construction" : false, "index" : "2" });
                    {
                        var AgWjSmCjtjCZBf_query;
                        AgWjSmCjtjCZBf_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0R4C6S4$FACER6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_FACE",id);
                        var dLfVrAGvZMWlzd_query;
                        dLfVrAGvZMWlzd_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0R4R5R6R7S7$isStartFR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "0h0m1NPJZIUb.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "externalFirst" : qUnion([qCoEdge(AgWjSmCjtjCZBf_query, dLfVrAGvZMWlzd_query)]), "localSecond" : "0h0m1NPJZIUb.0", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(-lookup('layerThickness') * 2), 'expression' : "-#layerThickness*2" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.49999999999999784, "labelDistance" : 1.0532429383367696E-34 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        var yNabQZSIghwcwy_query;
                        yNabQZSIghwcwy_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0R4C6S4$FACER6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_FACE",id);
                        var uJSDpXVnrJUnEy_query;
                        uJSDpXVnrJUnEy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0R4R5R6R7S7$isStartFR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "0h0m1NPJZIUb.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "1", "name" : "", "localOffset" : "0h0m1NPJZIUb.0", "externalMaster" : qUnion([qCoEdge(yNabQZSIghwcwy_query, uJSDpXVnrJUnEy_query)]), "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        var DgACXLAheLLCuO_query;
                        DgACXLAheLLCuO_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_FACE",id);
                        var unnPGrIqTbKpGP_query;
                        unnPGrIqTbKpGP_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$Mwt9MvC8vjsK0R4R5R6R7S7$isStartFR8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "meri9TCAkZxf.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "meri9TCAkZxf.0", "externalSecond" : qUnion([qCoEdge(DgACXLAheLLCuO_query, unnPGrIqTbKpGP_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    skSetInitialGuess(sketch, initialGuessFPhCWrqbsIo1JJp_1);
                    skSolve(sketch);
                }
            };
        try(features.FPhCWrqbsIo1JJp_1(id));
        features.FNzkdfY9re1l8hA_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var ahDsunYpJQHouV_query;
                    ahDsunYpJQHouV_query = qSketchRegion(id + "FPhCWrqbsIo1JJp_1", true);
                    var RbbHZIOZXKaubE_query;
                    RbbHZIOZXKaubE_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$BODYR6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 3" }
                    extrude(context, id + "FNzkdfY9re1l8hA_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([ahDsunYpJQHouV_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(lookup('layerThickness') * 2), 'expression' : "#layerThickness*2" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([RbbHZIOZXKaubE_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FNzkdfY9re1l8hA_1(id));
        features.FgacFJctbzQl043_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var YsfKcodAEVQDSw_query;
                    YsfKcodAEVQDSw_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$0h0m1NPJZIUb0R4R5R6R7S7$isStartFR8CbA1S11.9$FNzkdfY9re1l8hA_1opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Chamfer 1" }
                    chamfer(context, id + "FgacFJctbzQl043_1", { "entities" : qUnion([YsfKcodAEVQDSw_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(lookup('layerThickness') * 1.5), 'expression' : "#layerThickness*1.5" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FgacFJctbzQl043_1(id));
        features.FRcTlDdOPfVWusa_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFRcTlDdOPfVWusa_1 = { "MHPe6gUVCi4k" : [0.0, 0.0077079245019486915, 0.0, 1.0, -0.0077079245019486915, 0.008292075498051308], "F9V9AAJWgZxr.cCircle" : [-1.260415731527142E-18, 0.016, 1.0, -1.3357305251535084E-15, 0.0012000000000000001, -1.0], "F9V9AAJWgZxr.seed" : [0.0011999999999999995, 0.015999999999999997, -1.8369701987210312E-16, 1.0, -6.928203230275494E-4, 6.928203230275563E-4], "F9V9AAJWgZxr.pattern.0.1.0" : [6.000000000000071E-4, 0.017039230484541323, -0.8660254037844386, 0.4999999999999999, -6.92820323027548E-4, 6.928203230275429E-4], "F9V9AAJWgZxr.pattern.0.2.0" : [-5.99999999999994E-4, 0.01703923048454133, -0.8660254037844387, -0.5, -6.928203230275494E-4, 6.928203230275576E-4], "F9V9AAJWgZxr.pattern.0.3.0" : [-0.001200000000000002, 0.015999999999999997, 6.123233995736797E-17, -1.0, -6.928203230275529E-4, 6.928203230275529E-4], "F9V9AAJWgZxr.pattern.0.4.0" : [-5.999999999999924E-4, 0.014960769515458671, 0.8660254037844386, -0.5000000000000003, -6.928203230275543E-4, 6.9282032302755E-4], "F9V9AAJWgZxr.pattern.0.5.0" : [-2.5317368349724246E-4, 0.014468189459626038, 0.8660254037844385, 0.5000000000000003, 2.923397886377225E-4, 0.0016779804346928216], "F9V9AAJWgZxr.midPoint" : [0.0012, 0.016], "7XtSaWigNfKe" : [-0.0017595261619247585, 0.014338051936354759, -0.5, -0.8660254037844387, -0.0011190523238495188, 0.0014713283652483442], "cs82oPaWzc4h" : [0.0023081313579000145, 0.013387839863629326, 0.5000000000000004, -0.8660254037844385, -0.0022162627158000313, 3.7411797329782166E-4], "SlzM2XeBCTFb.cCircle" : [-1.2739375526704677E-18, 0.016, 0.9999633639671315, -0.008559831980721133, 6.000000000000008E-4, -1.0], "SlzM2XeBCTFb.seed" : [2.9999999999999455E-4, 0.016519615242270667, -0.8660254037844387, 0.5, -3.4641016151378467E-4, 3.464101615137682E-4], "SlzM2XeBCTFb.pattern.0.1.0" : [-4.3437548338138177E-4, 0.01644203352076794, -0.8660254037844387, -0.5, -5.015736045192265E-4, 1.912467185083243E-4], "SlzM2XeBCTFb.pattern.0.2.0" : [-6.000000000000033E-4, 0.015844836556994524, -1.6653345369377348E-16, -1.0, -5.015736045192523E-4, 1.9124671850829708E-4], "SlzM2XeBCTFb.pattern.0.3.0" : [-1.6562451661860078E-4, 0.0154028030362266, 0.8660254037844387, -0.5000000000000001, -5.015736045192549E-4, 1.9124671850829974E-4], "SlzM2XeBCTFb.pattern.0.4.0" : [4.343754833814027E-4, 0.015557966479232077, 0.8660254037844388, 0.4999999999999996, -5.015736045192569E-4, 1.9124671850829518E-4], "SlzM2XeBCTFb.pattern.0.5.0" : [5.999999999999995E-4, 0.016155163443005487, -1.8369701987210297E-16, 1.0, -5.015736045192662E-4, 1.9124671850828667E-4], "SlzM2XeBCTFb.midPoint" : [3.0000000000000057E-4, 0.016519615242270663], "RgceqZLzUYba.startSnap0" : [1.7595229660753535], "s2Qjw75KrPCl.endSnap0" : [1.3820696875144407], "F9V9AAJWgZxr.tangent" : [1.3357305251535084E-15], "SlzM2XeBCTFb.tangent" : [1.0557574877116112] };
                    {
                    }
                    var GvxsNCdhjxFunx_query;
                    GvxsNCdhjxFunx_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$0h0m1NPJZIUb0C0M5R4R5R6R7R8RaRbRcRdSc.-13$meri9TCAkZxfR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$FNzkdfY9re1l8hA_1opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 4" }
                    var sketch = newSketch(context, id + "FRcTlDdOPfVWusa_1", { "sketchPlane" : qUnion([GvxsNCdhjxFunx_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skLineSegment(sketch, "MHPe6gUVCi4k", { "construction" : true, "index" : "1" });
                    skCircle(sketch, "F9V9AAJWgZxr.cCircle", { "construction" : true, "index" : "5" });
                    skLineSegment(sketch, "F9V9AAJWgZxr.seed", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "F9V9AAJWgZxr.pattern.0.1.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "F9V9AAJWgZxr.pattern.0.2.0", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "F9V9AAJWgZxr.pattern.0.3.0", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "F9V9AAJWgZxr.pattern.0.4.0", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "F9V9AAJWgZxr.pattern.0.5.0", { "construction" : false, "index" : "7" });
                    skPoint(sketch, "F9V9AAJWgZxr.midPoint", { "construction" : true, "index" : "1" });
                    skLineSegment(sketch, "7XtSaWigNfKe", { "construction" : false, "index" : "8" });
                    skLineSegment(sketch, "cs82oPaWzc4h", { "construction" : false, "index" : "9" });
                    skCircle(sketch, "SlzM2XeBCTFb.cCircle", { "construction" : true, "index" : "6" });
                    skLineSegment(sketch, "SlzM2XeBCTFb.seed", { "construction" : false, "index" : "10" });
                    skLineSegment(sketch, "SlzM2XeBCTFb.pattern.0.1.0", { "construction" : false, "index" : "11" });
                    skLineSegment(sketch, "SlzM2XeBCTFb.pattern.0.2.0", { "construction" : false, "index" : "12" });
                    skLineSegment(sketch, "SlzM2XeBCTFb.pattern.0.3.0", { "construction" : false, "index" : "13" });
                    skLineSegment(sketch, "SlzM2XeBCTFb.pattern.0.4.0", { "construction" : false, "index" : "14" });
                    skLineSegment(sketch, "SlzM2XeBCTFb.pattern.0.5.0", { "construction" : false, "index" : "15" });
                    skPoint(sketch, "SlzM2XeBCTFb.midPoint", { "construction" : true, "index" : "2" });
                    {
                        var duvGUMBlHRNGnt_query;
                        duvGUMBlHRNGnt_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "3BgJbJfwB70p.centerSnap0", { "constraintType" : ConstraintType.VERTICAL, "index" : "1", "name" : "", "localFirst" : "F9V9AAJWgZxr.cCircle.center", "externalSecond" : qUnion([duvGUMBlHRNGnt_query]) });
                    }
                    {
                        var JanXuFZraSeJCi_query;
                        JanXuFZraSeJCi_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "MHPe6gUVCi4k.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "MHPe6gUVCi4k.start", "externalSecond" : qUnion([JanXuFZraSeJCi_query]) });
                    }
                    {
                        skConstraint(sketch, "MHPe6gUVCi4k.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "MHPe6gUVCi4k.end", "localSecond" : "F9V9AAJWgZxr.cCircle.center" });
                    }
                    {
                        skConstraint(sketch, "fYRsQt02Xx2t", { "constraintType" : ConstraintType.LENGTH, "index" : "1", "name" : "", "localFirst" : "MHPe6gUVCi4k", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(16 * millimeter), 'expression' : "16 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.861908820857028, "labelDistance" : 0.004378116689622402 * meter });
                    }
                    {
                        var OfykoMZkhyjtNH_query;
                        OfykoMZkhyjtNH_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$meri9TCAkZxf0R4R5R6R7S7$isStartFR8CbA1S11.9$FNzkdfY9re1l8hA_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RgceqZLzUYba.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "7XtSaWigNfKe.end", "externalSecond" : qUnion([OfykoMZkhyjtNH_query]) });
                    }
                    {
                        var lyUlniTeSdJgTz_query;
                        lyUlniTeSdJgTz_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$0h0m1NPJZIUb0C0M5R4R5R6R7R8RaRbRcRdSc.-13$meri9TCAkZxfR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$FNzkdfY9re1l8hA_1opExtrudeRbS8$CAP_FACE",id);
                        var IJSdJnBcUnGZgv_query;
                        IJSdJnBcUnGZgv_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$meri9TCAkZxf0R4R5R6R7S7$isStartFR8CbA1S11.9$FNzkdfY9re1l8hA_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "s2Qjw75KrPCl.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "cs82oPaWzc4h.end", "externalSecond" : qUnion([qCoEdge(lyUlniTeSdJgTz_query, IJSdJnBcUnGZgv_query)]) });
                    }
                    {
                        skConstraint(sketch, "F9V9AAJWgZxr.snapInference", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "F9V9AAJWgZxr.cCircle.center", "localSecond" : "F9V9AAJWgZxr.midPoint" });
                    }
                    {
                        skConstraint(sketch, "F9V9AAJWgZxr.pattern.pattern", { "constraintType" : ConstraintType.CIRCULAR_PATTERN, "index" : "1", "name" : "", "patterng" : { 'value' : try(roundWithinTolerance(3)), 'expression' : "" }.value, "patternc1" : { 'value' : try(roundWithinTolerance(6)), 'expression' : "" }.value, "previouspatternc1" : { 'value' : try(roundWithinTolerance(6)), 'expression' : "" }.value, "maximumpatterng" : { 'value' : try(roundWithinTolerance(3)), 'expression' : "" }.value, "openPattern" : false, "localInstance0,0" : "F9V9AAJWgZxr.seed", "localInstance1,0" : "F9V9AAJWgZxr.seed.start", "localInstance2,0" : "F9V9AAJWgZxr.seed.end", "localInstance0,1" : "F9V9AAJWgZxr.pattern.0.1.0", "localInstance1,1" : "F9V9AAJWgZxr.pattern.0.1.0.start", "localInstance2,1" : "F9V9AAJWgZxr.pattern.0.1.0.end", "localInstance0,2" : "F9V9AAJWgZxr.pattern.0.2.0", "localInstance1,2" : "F9V9AAJWgZxr.pattern.0.2.0.start", "localInstance2,2" : "F9V9AAJWgZxr.pattern.0.2.0.end", "localInstance0,3" : "F9V9AAJWgZxr.pattern.0.3.0", "localInstance1,3" : "F9V9AAJWgZxr.pattern.0.3.0.start", "localInstance2,3" : "F9V9AAJWgZxr.pattern.0.3.0.end", "localInstance0,4" : "F9V9AAJWgZxr.pattern.0.4.0", "localInstance1,4" : "F9V9AAJWgZxr.pattern.0.4.0.start", "localInstance2,4" : "F9V9AAJWgZxr.pattern.0.4.0.end", "localInstance0,5" : "F9V9AAJWgZxr.pattern.0.5.0", "localInstance1,5" : "F9V9AAJWgZxr.pattern.0.5.0.start", "localInstance2,5" : "F9V9AAJWgZxr.pattern.0.5.0.end", "localPivot" : "F9V9AAJWgZxr.cCircle.center", "labelDistance" : 0.0011942642462385573 * meter, "labelAngle" : 0.0 * radian });
                    }
                    {
                        skConstraint(sketch, "F9V9AAJWgZxr.tangent", { "constraintType" : ConstraintType.TANGENT, "index" : "5", "name" : "", "localFirst" : "F9V9AAJWgZxr.cCircle", "localSecond" : "F9V9AAJWgZxr.seed" });
                    }
                    {
                        skConstraint(sketch, "F9V9AAJWgZxr.midPointConstraint", { "constraintType" : ConstraintType.MIDPOINT, "index" : "1", "name" : "", "localEntity1" : "F9V9AAJWgZxr.midPoint", "localEntity2" : "F9V9AAJWgZxr.seed" });
                    }
                    {
                        skConstraint(sketch, "F9V9AAJWgZxr.snap1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "F9V9AAJWgZxr.pattern.0.1.0.start", "localSecond" : "F9V9AAJWgZxr.seed.end" });
                    }
                    {
                        skConstraint(sketch, "F9V9AAJWgZxr.snap2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "F9V9AAJWgZxr.pattern.0.2.0.start", "localSecond" : "F9V9AAJWgZxr.pattern.0.1.0.end" });
                    }
                    {
                        skConstraint(sketch, "7XtSaWigNfKe.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "7XtSaWigNfKe.start", "localSecond" : "F9V9AAJWgZxr.pattern.0.3.0.end" });
                    }
                    {
                        skConstraint(sketch, "cs82oPaWzc4h.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "cs82oPaWzc4h.start", "localSecond" : "F9V9AAJWgZxr.seed.start" });
                    }
                    {
                        skConstraint(sketch, "8XtwzEKrl30V", { "constraintType" : ConstraintType.EQUAL, "index" : "1", "name" : "", "localFirst" : "cs82oPaWzc4h", "localSecond" : "7XtSaWigNfKe" });
                    }
                    {
                        skConstraint(sketch, "dBVN43zy3RQm", { "constraintType" : ConstraintType.ANGLE, "index" : "1", "name" : "", "localFirst" : "cs82oPaWzc4h", "localSecond" : "F9V9AAJWgZxr.pattern.0.5.0", "angle" : { 'value' : try(90 * degree), 'expression' : "90 deg" }.value, "clockwise" : true, "aligned" : false, "flipped" : false, "labelAngle" : -0.6757997789029562 * radian, "labelDistance" : -7.066610410630182E-4 * meter });
                    }
                    {
                        skConstraint(sketch, "SlzM2XeBCTFb.cCircle.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "localFirst" : "SlzM2XeBCTFb.cCircle.center", "localSecond" : "MHPe6gUVCi4k.end" });
                    }
                    {
                        skConstraint(sketch, "SlzM2XeBCTFb.pattern.pattern", { "constraintType" : ConstraintType.CIRCULAR_PATTERN, "index" : "2", "name" : "", "patterng" : { 'value' : try(roundWithinTolerance(3)), 'expression' : "" }.value, "patternc1" : { 'value' : try(roundWithinTolerance(6)), 'expression' : "" }.value, "previouspatternc1" : { 'value' : try(roundWithinTolerance(6)), 'expression' : "" }.value, "maximumpatterng" : { 'value' : try(roundWithinTolerance(3)), 'expression' : "" }.value, "openPattern" : false, "localInstance0,0" : "SlzM2XeBCTFb.seed", "localInstance1,0" : "SlzM2XeBCTFb.seed.start", "localInstance2,0" : "SlzM2XeBCTFb.seed.end", "localInstance0,1" : "SlzM2XeBCTFb.pattern.0.1.0", "localInstance1,1" : "SlzM2XeBCTFb.pattern.0.1.0.start", "localInstance2,1" : "SlzM2XeBCTFb.pattern.0.1.0.end", "localInstance0,2" : "SlzM2XeBCTFb.pattern.0.2.0", "localInstance1,2" : "SlzM2XeBCTFb.pattern.0.2.0.start", "localInstance2,2" : "SlzM2XeBCTFb.pattern.0.2.0.end", "localInstance0,3" : "SlzM2XeBCTFb.pattern.0.3.0", "localInstance1,3" : "SlzM2XeBCTFb.pattern.0.3.0.start", "localInstance2,3" : "SlzM2XeBCTFb.pattern.0.3.0.end", "localInstance0,4" : "SlzM2XeBCTFb.pattern.0.4.0", "localInstance1,4" : "SlzM2XeBCTFb.pattern.0.4.0.start", "localInstance2,4" : "SlzM2XeBCTFb.pattern.0.4.0.end", "localInstance0,5" : "SlzM2XeBCTFb.pattern.0.5.0", "localInstance1,5" : "SlzM2XeBCTFb.pattern.0.5.0.start", "localInstance2,5" : "SlzM2XeBCTFb.pattern.0.5.0.end", "localPivot" : "SlzM2XeBCTFb.cCircle.center", "labelDistance" : 6.197157046607028E-4 * meter, "labelAngle" : 1.0557574877116127 * radian });
                    }
                    {
                        skConstraint(sketch, "SlzM2XeBCTFb.tangent", { "constraintType" : ConstraintType.TANGENT, "index" : "6", "name" : "", "localFirst" : "SlzM2XeBCTFb.cCircle", "localSecond" : "SlzM2XeBCTFb.seed" });
                    }
                    {
                        skConstraint(sketch, "SlzM2XeBCTFb.midPointConstraint", { "constraintType" : ConstraintType.MIDPOINT, "index" : "2", "name" : "", "localEntity1" : "SlzM2XeBCTFb.midPoint", "localEntity2" : "SlzM2XeBCTFb.seed" });
                    }
                    {
                        skConstraint(sketch, "SlzM2XeBCTFb.snap1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "13", "name" : "", "localFirst" : "SlzM2XeBCTFb.pattern.0.1.0.start", "localSecond" : "SlzM2XeBCTFb.seed.end" });
                    }
                    {
                        skConstraint(sketch, "SlzM2XeBCTFb.snap2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "14", "name" : "", "localFirst" : "SlzM2XeBCTFb.pattern.0.2.0.start", "localSecond" : "SlzM2XeBCTFb.pattern.0.1.0.end" });
                    }
                    {
                        skConstraint(sketch, "xdxM5SiHKH2W", { "constraintType" : ConstraintType.VERTICAL, "index" : "2", "name" : "", "localFirst" : "SlzM2XeBCTFb.pattern.0.5.0" });
                    }
                    {
                        skConstraint(sketch, "emZ7IxCdNk7y", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "SlzM2XeBCTFb.pattern.0.5.0", "localSecond" : "F9V9AAJWgZxr.seed", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 1.9745478981836897, "labelDistance" : -0.0016013316959142682 * meter });
                    }
                    skSetInitialGuess(sketch, initialGuessFRcTlDdOPfVWusa_1);
                    skSolve(sketch);
                }
            };
        try(features.FRcTlDdOPfVWusa_1(id));
        features.Fr7IX8DchSH6jYn_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var LiQPMpzaYHXgsG_query;
                    LiQPMpzaYHXgsG_query=qCompressed(1.0,"&332$eJx1UluXmjAQ/jPpox6C4uUxQrBsFeiEunVfOEii5ngBA+6u++s7oG672/aJMF9mvsvky8Qh38/KXOaOoDaRusoOK705Z7Uujl5WZ4zO7b+R5FIqMSJJFEezaLrEozrWutaqYj1mu9Z8IFZEKqOflfRNccCKI7LrpUvTPMkIf/8RfcK9KceWra7qwlxu413gLAmiEIGiVKZlDuTEJoFkVFDaHRAf8mTvySheLx7PVZbSF21UVIoxOTWu2kGSiG88cb+mPEyCZCkUqXaqzrdXAYEUeZcS9/BC5XO8KIpwYYHV2AYKNqCd1pADfYYVqz06MIAhjGAMK8hBghI5gU2uTk+ztx/LVQaOOxQDsuCQ8J/Xm26OkjuyOyT6UBp9rCFHkUGYcBDcTbwOvebW0LTfmwRBeySCYBqEbJZ6POahx0N3ib2F0Rt9zPYVox9FtVSYTkcRP966j+a0qoKCPjyUKb3L7XZonxxwQePEZbun1/W9XaDAStSZqf3fk8bED992cr0cG0X3oy1LaVHy19qcpUIfuCkWp80KMaB34Q7q9tCdg0rxKXgWUtD+LTc6QCV06NE/smxqSB/MY8BcgI7vwQO1P12DnnPHMTGwR//dGEJt92dm6FkNusYx/5zdrrBPfObyj9gvha/2qw==",id);
                    var OBtRsOEsqbVmnD_query;
                    OBtRsOEsqbVmnD_query=qCompressed(1.0,"&412$eJyVUtt22jAQ/Bn1kRzWF8CPwhbUJLGdlUtKXji2JUDlYkc2IeTrKy5JSJue0zxZ1s6MZmf3W98ld1up97cuB4sIVWfrXM23WaPKTZA1GYVb6+9Kuq8k75E0TuKbeDgxR7lpVKNkTV1q+W2jlhMhtXqSYqDL9fEmO4H2B3I/I+zthzuEBUNmKAtVN6Xen+V9ZDQN48gUykrq48uh6FskFBQ4wFWHDLBIV4GIk9n4fltnU9gpLeOKe+Tx0NVRSBB+zVL/+5RFaZhOuCT1UjbF4mQgFLwgdn8+ykezXb/brtDFDnaxh55fmGda4qpL1LrSatNgwbskvE0wjNKgBcdOO+gcuntnYY4FCpS8uALir3cgnpJxWUbjNrYPaSKghTa1TjmhQ81N718SBOeFfHy4efkxyTN0/S7vkDHDlP08I8EypjxiDDHkzE8D+D/d2rr7teu61zrxVwYAxYUegkC4pJ0ubYTZa8tG+s9uEKRhvQLO3zOGg01iDIdhRG+mAUtYFLDInxjjpVZztclWNYWPXo/hmxm3JBkkC/9eP+Z1WMJoVE3hLeAW9MjarJmX+nT58Dx7pZsxqZo3mW4G70oeGUQvSzGbeFrCqregUygr9tzorZAmRLNvNJkeFvGiOe4a34GJ1jVOzUIH7U/Dmn05LMu5BNjZG8DO0S5Oil8eiu19fAcdQCf/jOMed8khA+qzj7XfE/41pw==",id);
                    var qgvGKPRgpXCfkR_query;
                    qgvGKPRgpXCfkR_query=qCompressed(1.0,"&333$eJx1kl13ojAQhv9M9lKPQVC5jCG4tBXohGPXveEgiZX1Axqw1v31O6B2t+3ZK8JM3pln3sm3qUMej9qc546kFlFFne1XxfMxa4ry4GVNxujc+ppJzpWWE5JEcfQQzZZ41IemaApdsyGz+GA+kiuitCletfJNuceII7PLpXMrnmZEvP9ImwhvJlCyKeqmNOdreQ6CJUEUYqKstOk6B2pqkUAxKintj4gPebLzVBSvF0/HOkvpqTA6qqRLXtqpukKKyHuR8O+pCJMgWUpN6q1u8s0FIFAy71PC9yeqXuNFWYaLAQzasYGCBThON5ADNsPIoDs6MIIxTMCFFeSgQMuc1Nbjr9PYuTcx34HDx3JEFgIS8eNyk+eI3FP9MSn2lSkODeQIGYSJACl44tGLbW2X7nslkHRIIghmQcgeUk/EIvREyJcoLU3xXByyXc3oR6auE5rT08SPN/zJvKzqoKR3d1VKb7T9HrXJHvfjJpxtf76tb3KJfLVsMtP4fyu5xA9/b9V66RpNd5MNS2lZibfGHJXGMXBRLE7bDaI/7+AOcns4nIOk+BKAutiD2lff6AhR6Njr0X/MbIMIEMxjQGPAWt+cB2p9ugZD+5ZHz8Ca/HdlmOrUn1t3crD0Bexr7W6HNvEZFx9zfwDkvPcq",id);
                    var orVohtsQomXLyb_query;
                    orVohtsQomXLyb_query=qCompressed(1.0,"&2bd$eJytkl9vwiAUxb8Me2wjtbX2kf5zddM6IBr3YmhBJZttR3Gb335Yjdniku3BkBAu55zf5SbchR542gt1mHgEOoDLlu0KudkzLesqZpohOHGuFXpoBBkCms/yx3y0NEdRaamlaNEAOVHP0ArAhZLvgqeq3nU37GQ6HMMhA8mlIC5I4lFiIlvZ6lodzvgIJ4hm+dQIdSNU1znjoQMyjiCB0B6AFJf0Neb5bD1f7Fu2gh9SibwhAXg7TtWBOCAPCY3uV8mUZnRJBGhfhC63pwdknJSgH27GxXj9Efq9Bnt4gH08xEFUmjYWt30gd42SlcYl8UE2meFsSmMLnibFbrdfUrjAJeZYkNJ2QRrMA4TGi83zp2qF4N9s0DE+2I//wljQt30bmmXBAjRMa6GqHrwmYcj+gbIgO4LOuP5tMO5tMN6vGOxFvvkiKYqSn9oXvlPQ7Q==",id);
                    var RLcVbvQnOhOtoy_query;
                    RLcVbvQnOhOtoy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FFf57qWEXPVdBPU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$u64MaHFFeELl0C0M5R4R5R6R7R8RaRbRcRdSc$SmE21NjrhqwER4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$F7Xt0nodSDSUDUT_1opExtrudeRbS8$CAP_FACE",id);
                    var oQcMeomdVusApp_query;
                    oQcMeomdVusApp_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$BODYR6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 4" }
                    extrude(context, id + "Fr7IX8DchSH6jYn_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([LiQPMpzaYHXgsG_query, OBtRsOEsqbVmnD_query, qgvGKPRgpXCfkR_query, orVohtsQomXLyb_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_SURFACE, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([RLcVbvQnOhOtoy_query]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([oQcMeomdVusApp_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.Fr7IX8DchSH6jYn_1(id));
        features.Fsj97VV8w8HkNwN_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFsj97VV8w8HkNwN_1 = { "wwAEKPAv4yFI.0" : [0.017385640646055106, -6.020000000000001E-4, 0.0, 0.9999999999999999, 2.000000000000048E-6, 0.0018019999999999987], "nQKFKQIkPIq3.0" : [0.01530717967697245, -6.020000000000001E-4, 0.0, 1.0, 2.0000000000000486E-6, 0.0018019999999999998], "zi06lOS5ISs7.0" : [0.013063844194741065, 0.0012000000000000001], "zc7GuLo84nJI.0" : [0.017385640646055106, -6.020000000000001E-4, 0.0, 0.9999999999999999, 2.000000000000048E-6, 0.0018019999999999987], "xmG0ualC936l" : [0.01595954506019707, 3.9999999999999975E-4, -1.0, -1.2246467991473532E-16, -0.0014260955858580344, 0.002095700865456006], "3XvpBQVpGyut" : [0.013603085409534206, 6.607587852068596E-4, -0.7071067811865476, 0.7071067811865475, -3.687686105474739E-4, 7.626022393510032E-4], "igOBvRHPhUHb" : [0.017385640646055103, 6.999999999999993E-4, 0.0, -1.0, -4.999999999999995E-4, 2.9999999999999943E-4], "CH26gG1VhXSe" : [0.015224742420398084, 0.0011999999999999995, -1.0, 3.010420832260679E-16, -0.0021608982256570188, 0.0021608982256570188] };
                    {
                    }
                    var FTcAuQnXZqufnS_query;
                    FTcAuQnXZqufnS_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S5.7$RightplaneOpS9$queryTypeS5$DUMMY",id);
                    annotation { "Feature Name" : "Sketch 5" }
                    var sketch = newSketch(context, id + "Fsj97VV8w8HkNwN_1", { "sketchPlane" : qUnion([FTcAuQnXZqufnS_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skLineSegment(sketch, "wwAEKPAv4yFI.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "nQKFKQIkPIq3.0", { "construction" : false, "index" : "2" });
                    skPoint(sketch, "zi06lOS5ISs7.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "zc7GuLo84nJI.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "xmG0ualC936l", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "3XvpBQVpGyut", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "igOBvRHPhUHb", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "CH26gG1VhXSe", { "construction" : false, "index" : "7" });
                    {
                        var fNxOvxyFimCmcw_query;
                        fNxOvxyFimCmcw_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$CAP_VERTEX",id);
                        var TsHiutUwPLohDg_query;
                        TsHiutUwPLohDg_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var wFXpCIgpdQXgFn_query;
                        wFXpCIgpdQXgFn_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "wwAEKPAv4yFI.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "wwAEKPAv4yFI.0.start", "externalVertex" : qUnion([fNxOvxyFimCmcw_query]), "externalVertexEdge" : qUnion([qCoEdge(TsHiutUwPLohDg_query, wFXpCIgpdQXgFn_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ELhYMsxKXJgZUZ_query;
                        ELhYMsxKXJgZUZ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$CAP_VERTEX",id);
                        var bjybRdsyxCemoR_query;
                        bjybRdsyxCemoR_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var rvNlZcrEqPzXYm_query;
                        rvNlZcrEqPzXYm_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "wwAEKPAv4yFI.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "wwAEKPAv4yFI.0.end", "externalVertex" : qUnion([ELhYMsxKXJgZUZ_query]), "externalVertexEdge" : qUnion([qCoEdge(bjybRdsyxCemoR_query, rvNlZcrEqPzXYm_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var tevsNsnIBIwwvj_query;
                        tevsNsnIBIwwvj_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var cKUYdmpNwXZncL_query;
                        cKUYdmpNwXZncL_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "wwAEKPAv4yFI.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "wwAEKPAv4yFI.0", "externalSecond" : qUnion([qCoEdge(tevsNsnIBIwwvj_query, cKUYdmpNwXZncL_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var fDXkXZfQxDGRrN_query;
                        fDXkXZfQxDGRrN_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA3C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$4C0M5R4R5R6R7R8RaRbRcRdSc$7XtSaWigNfKeR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$CAP_VERTEX",id);
                        var qmqrJwreFsrZxo_query;
                        qmqrJwreFsrZxo_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var UtcvUgkEMjWMUv_query;
                        UtcvUgkEMjWMUv_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA3C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$4C0M5R4R5R6R7R8RaRbRcRdSc$7XtSaWigNfKeR4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "nQKFKQIkPIq3.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "nQKFKQIkPIq3.0.start", "externalVertex" : qUnion([fDXkXZfQxDGRrN_query]), "externalVertexEdge" : qUnion([qCoEdge(qmqrJwreFsrZxo_query, UtcvUgkEMjWMUv_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var oAgmmJzPVAgfCl_query;
                        oAgmmJzPVAgfCl_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA3C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$4C0M5R4R5R6R7R8RaRbRcRdSc$7XtSaWigNfKeR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$CAP_VERTEX",id);
                        var PsXpEAGdWiWEdu_query;
                        PsXpEAGdWiWEdu_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var NoqcDgQCieTavF_query;
                        NoqcDgQCieTavF_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA3C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$4C0M5R4R5R6R7R8RaRbRcRdSc$7XtSaWigNfKeR4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "nQKFKQIkPIq3.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "nQKFKQIkPIq3.0.end", "externalVertex" : qUnion([oAgmmJzPVAgfCl_query]), "externalVertexEdge" : qUnion([qCoEdge(PsXpEAGdWiWEdu_query, NoqcDgQCieTavF_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var lYPmYtFMChOFXg_query;
                        lYPmYtFMChOFXg_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var HScMzvROZArgDx_query;
                        HScMzvROZArgDx_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA3C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern03C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$4C0M5R4R5R6R7R8RaRbRcRdSc$7XtSaWigNfKeR4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "nQKFKQIkPIq3.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "nQKFKQIkPIq3.0", "externalSecond" : qUnion([qCoEdge(lYPmYtFMChOFXg_query, HScMzvROZArgDx_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var NsFwnDaKrnZOzy_query;
                        NsFwnDaKrnZOzy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$meri9TCAkZxf0C0M5R4R5R6R7R8CbA1S11.-d$FRcTlDdOPfVWusa_1RbRcRdSc$7XtSaWigNfKeR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$CAP_VERTEX",id);
                        skConstraint(sketch, "zi06lOS5ISs7.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "zi06lOS5ISs7.0", "externalSecond" : qUnion([NsFwnDaKrnZOzy_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "zc7GuLo84nJI.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "wwAEKPAv4yFI.0.start", "localSecond" : "zc7GuLo84nJI.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "zc7GuLo84nJI.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "wwAEKPAv4yFI.0.end", "localSecond" : "zc7GuLo84nJI.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var jKcGvWtpwgYzBI_query;
                        jKcGvWtpwgYzBI_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01R4C6S4$FACER6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_FACE",id);
                        var fXpGDJnBNNhoyU_query;
                        fXpGDJnBNNhoyU_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "zc7GuLo84nJI.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "zc7GuLo84nJI.0", "externalSecond" : qUnion([qCoEdge(jKcGvWtpwgYzBI_query, fXpGDJnBNNhoyU_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var RIebwlcfDwTLnk_query;
                        RIebwlcfDwTLnk_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$F9V9AAJWgZxrpattern01C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$2R4R5R6R7R8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "xmG0ualC936l.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "xmG0ualC936l.start", "externalSecond" : qUnion([RIebwlcfDwTLnk_query]) });
                    }
                    {
                        skConstraint(sketch, "xmG0ualC936l.endSnap0", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "xmG0ualC936l" });
                    }
                    {
                        skConstraint(sketch, "3XvpBQVpGyut.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "3XvpBQVpGyut.start", "localSecond" : "xmG0ualC936l.end" });
                    }
                    {
                        skConstraint(sketch, "3XvpBQVpGyut.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "3XvpBQVpGyut.end", "localSecond" : "zi06lOS5ISs7.0" });
                    }
                    {
                        var GaWgXiJrhPquBf_query;
                        GaWgXiJrhPquBf_query=qCompressed(1.0,"&2f8$eJx1kN12ojAUhV/mzKUugyJyGSBY6IhMwtTqDSuQKEwVaIhT7dMPyGrnb3mXk+yz8+39xTHh21mq68pkGQipyp9S+Ko+YcOdrOYMGSDKlp+y8nDmuqwrj2uO0cr4/yW5NpKhKaxpsAwi/DX1SEwij0TultlQq/JQVvzY3oxNxkFWutTXfsvhQD4HNgPiLUlHU5StrtVwuQCXEpwE66h7qBupbl8GwjEgEBgxhMZz8OPC3ajXrA1qFIZNit5KJddN9/trH/FmJIA9ksR9SEmUBMmWSWhfpM6LASAQLB8jmBSTE4ricBd8zyY9LjXpnFp0QW2a0ZwKKjvdCM3g1DVmJy5+2V321HStjt7HLum1zIKyZZor7VPbzQdIG/zo/UXst7aS6LgocIrqhly0OgtJ8z4mjtPeoW+for5patApneFuMv5G+fAcSfBpnhw9sY73T5tzy1P0AQlT5xBm4f7NsSbNP0mQ+IzSUdtPNsbh5rC7qFZKcU87MtDY6qOP0a2AhmstVYXueoP1rBnflIdo/yjvq/J2YdQx37zns6JToEGCrOSPnCgDX1nB88LLC/Yw/7GtbkER/70wiEeG3UHakNX1UfKqbpzh0DVsworQJfkFO5Ps1g==",id);
                        var XDnzDGxWChmXYo_query;
                        XDnzDGxWChmXYo_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$7XtSaWigNfKeR4R5R6R7S7$isStartTR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "ZwhpzgZv0H2t", { "constraintType" : ConstraintType.ANGLE, "index" : "1", "name" : "", "externalFirst" : qUnion([qCoEdge(GaWgXiJrhPquBf_query, XDnzDGxWChmXYo_query)]), "localSecond" : "3XvpBQVpGyut", "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "clockwise" : true, "aligned" : true, "flipped" : true, "labelAngle" : -0.320182667122432 * radian, "labelDistance" : -2.3674564690516757E-4 * meter });
                    }
                    {
                        skConstraint(sketch, "iw8OuwcJ4hJR", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "xmG0ualC936l", "localSecond" : "wwAEKPAv4yFI.0.start", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('layerThickness') * 5), 'expression' : "#layerThickness*5" }.value, "halfSpace0" : DimensionHalfSpace.LEFT, "labelRatio" : 0.6981451295716823, "labelDistance" : 0.0022207096812789963 * meter });
                    }
                    {
                        skConstraint(sketch, "igOBvRHPhUHb.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "igOBvRHPhUHb.start", "localSecond" : "wwAEKPAv4yFI.0.end" });
                    }
                    {
                        skConstraint(sketch, "igOBvRHPhUHb.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "igOBvRHPhUHb.end", "localSecond" : "xmG0ualC936l.start" });
                    }
                    {
                        skConstraint(sketch, "CH26gG1VhXSe.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "CH26gG1VhXSe.start", "localSecond" : "zc7GuLo84nJI.0.end" });
                    }
                    {
                        skConstraint(sketch, "CH26gG1VhXSe.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "CH26gG1VhXSe.end", "localSecond" : "zi06lOS5ISs7.0" });
                    }
                    skSetInitialGuess(sketch, initialGuessFsj97VV8w8HkNwN_1);
                    skSolve(sketch);
                }
            };
        try(features.Fsj97VV8w8HkNwN_1(id));
        features.F3Y10wkxvxMnpgk_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var xWFvTefiKXWzsr_query;
                    xWFvTefiKXWzsr_query=qCompressed(1.0,"&2e7$eJyFUctu4jAU/RnPEhSbvFga44DFkMC1hdpVFWJP8VAeTULT/H1NaCuqFnUTOeee17X/jAK0PJmynQcSE6Rtle/W9vGU1/awH+d1TvGcfJ+o9mhkjFS2yP5mk3t3NPva1tZU1KeEec5tjbQp7YvRSXnYdUh+IbVn8ShH/PNH+oiPJ9xJNraqD2X7bs+AUyWy1A0OR1N2yUKPCBKaYolxP0RJ9X8YrVZxE0+3aZM+4MaWJjvKIXo+b9UZaSRnXLHpA0+VUPfSoGpr6mJzKSC0LPoYNQ3lswV98dtEeBBACBHEMGSFS+rpfoTs7ljafQ2FjJCYL0Ckaowvu4LffT9FsIYCNBhn3MM+2i9nyWwptgvxPLgiYeJYeDDuXVzC2y7odTfxTvkTGw7CJ/DOTwIYCAwo+ShAHRID1hCwSIZoxUHxu6sgdyGuMAfJmQIcXMu8Tgb433Uv4tD8e1kH/lqWTUn4OMGrzZ00t8t6QIqfU7+udIMV/NQt6Lb3UUIZ/zp7A3nb3Mg=",id);
                    var htoxljSUjjNpHw_query;
                    htoxljSUjjNpHw_query=qCompressed(1.0,"&2e3$eJx9UNtS6jAU/ZmcR5kmpbfHEkLJcGhhJ9PBJ6c0GYkI1LaI/XtDUQ9nFN+Svddlr/Vn5KHlUdfd3BOYIGWaYrc2j8eiNYf9uGiLGM/J943sKi1CJLNF9jdL7u1T71vTGt3Ew5hQx6qtkdK1edVqUh92/aS4gLozeVQg9vURQ8TGCbOUjWnaQ919yFNgseRZaheHSte9M1cjgriKscB44KNJ8xQFeR6ewuk2PaUP+GRqnVUiQi/nVL2QQmLGJJ0+sFRyeS80ara6LTeXA7gS5QCj/XI2mS35dsFfXAc88CGAECJaWqc7NQiQ2VW12bdQigDx+QJ4Kse4z+rD8JzvHwnWUIICLUr0tkucY/FMI9d/BudcJmAg4MbkUhPYugA7gEPwaCB8lDOQbPWhg4m1i5C1YiAYleM7fE0Lb9q6q9dqtMyrpDu2FoCLK0HAa8DXtMvQBaw+xYE4t/e/xaVT4j8mON+shP4tLil/vEpdochN1I+3e31/QzSJKft/9w55PNyg",id);
                    var QFgCbfbBfKFZKa_query;
                    QFgCbfbBfKFZKa_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$BODYR6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 7" }
                    extrude(context, id + "F3Y10wkxvxMnpgk_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([xWFvTefiKXWzsr_query, htoxljSUjjNpHw_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.THROUGH_ALL, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : true, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([QFgCbfbBfKFZKa_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F3Y10wkxvxMnpgk_1(id));
        features.F9QqbH95wIG9cNH_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var CQpZIhEsjkmaPC_query;
                    CQpZIhEsjkmaPC_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FPhCWrqbsIo1JJp_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$meri9TCAkZxf0R4R5R6R7S7$isStartFR8CbA1S11.9$FNzkdfY9re1l8hA_1opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Chamfer 3" }
                    chamfer(context, id + "F9QqbH95wIG9cNH_1", { "entities" : qUnion([CQpZIhEsjkmaPC_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(lookup('nozzleThickness') * 2), 'expression' : "#nozzleThickness*2" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F9QqbH95wIG9cNH_1(id));
        features.FPZOL5XTsNXfK9w_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFPZOL5XTsNXfK9w_1 = { "N8LJEs22vaKr.0.0" : [0.0, -6.505213034913027E-19, 1.0, 0.0, 0.0121, -1.0, -7.837451955630196, -1.5707963267948966], "N8LJEs22vaKr.0.2" : [0.0, -7.409113134841487E-19, 1.0, 0.0, 0.0121, -1.0, -7.837451955630196, -1.5707963267948966], "mvCP1zFn0icV" : [-0.003815275551801335, 0.002202750366865093, -0.8660254037844392, 0.4999999999999992, -0.004405500733730195, 0.007694499266269802], "CJwQUXd5bwdd" : [-0.005239453692895929, -0.0030250000000000502, -0.8660254037844383, -0.5000000000000008, -0.00605000000000009, 0.006049999999999912], "oza7euSDtSBW" : [0.0052394536928960294, 0.003025000000000105, 0.8660254037844384, 0.5000000000000004, -0.0060500000000002045, 0.006049999999999794], "9hLKZjfLXuPy" : [0.006661674320525883, -0.0038461194622092286, 0.8660254037844392, -0.4999999999999992, -0.007692238924418468, 0.004407761075581529], "cx9GGuXal3Ws" : [0.006998147085086568, -6.505213034913027E-19, 1.0, 0.0, -0.006998147085086568, 0.005101852914913432], "KfCeRNKE3LmB.0.2" : [0.0, -7.409113134841487E-19, 1.0, 0.0, 0.0121, -1.0, -7.837451955630196, -1.5707963267948966], "JSCPF4wAYF4G.0" : [0.0, -7.409113134841487E-19, 1.0, 0.0, 0.0121, -1.0], "mvCP1zFn0icV.endSnap0" : [2.6179938779914953], "CJwQUXd5bwdd.endSnap0" : [-2.6179938779914935], "oza7euSDtSBW.endSnap0" : [0.5235987755982996], "9hLKZjfLXuPy.endSnap0" : [-0.523598775598298], "cx9GGuXal3Ws.endSnap1" : [7.47024875973934E-18] };
                    {
                    }
                    var eQbyOMjSVRLBWT_query;
                    eQbyOMjSVRLBWT_query=qCompressed(1.0,"&334$eJx1kVmXojAQhf9M5lGPQRZ5ZAk2dotMglu/cAKJQrcSDHHU+fUDcnqc5fiWpG7d+urmm2uA72cub3ODZIBxWf7gLJDi6GjeaG4SqAFWNvSYlfszVaWofKqoA+fa/5XkVnMCx2CBw2kYOW+pj2IU+SjytsQGQpb7sqKH5m5sEAp4pUp167pcCtDvC9EB8qeopSnKRgnZP06Ah5GThIuoLYiay/vIkLkaCJkDCYRDEwTBzrBOa7SJV8yNlym8lJIv6nb6qVvxbsQAeUWJ95KiKAmTLeGg+eQqL3qAkJF8CMHZ1Of0JQg4ejuMOlxsYBNbeIJtnOEcM8xJDsgRaTD6kMXpgrDhWS154Hio0xELlA1RVKoA217eA9ogsDZqVAlGfLL0l0kKRY2uSp4Zx3m3ohOnnUOXPIZdyljDY6w75t8MX4YDDoK48NbylDWhgLNZncIvuuEA6uDY/qedeM7n+3X33ALnycFni3i3Wp8b+rAAY3c/y2a7i2uN6n9S0B6D2q3tle04s/X+/Sobztkz7UDTh1YHNoR3vJoqxWUFn3qDNi9C1+U+2r3y56q8mWgipuufuV60CthLoPVH9gNIQSCtcDPx84K8mB/b6r4opI+GXjzQ8hbSBpkQB04rUbv9of0hA8wRnqJf2sD+CA==",id);
                    annotation { "Feature Name" : "Sketch 7" }
                    var sketch = newSketch(context, id + "FPZOL5XTsNXfK9w_1", { "sketchPlane" : qUnion([eQbyOMjSVRLBWT_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skArc(sketch, "N8LJEs22vaKr.0.0", { "construction" : false, "index" : "1" });
                    skArc(sketch, "N8LJEs22vaKr.0.2", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "mvCP1zFn0icV", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "CJwQUXd5bwdd", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "oza7euSDtSBW", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "9hLKZjfLXuPy", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "cx9GGuXal3Ws", { "construction" : true, "index" : "5" });
                    skArc(sketch, "KfCeRNKE3LmB.0.2", { "construction" : false, "index" : "4" });
                    skCircle(sketch, "JSCPF4wAYF4G.0", { "construction" : false, "index" : "5" });
                    {
                        var ZoJuOAJWNHFKwX_query;
                        ZoJuOAJWNHFKwX_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0R4C6S4$FACER6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_FACE",id);
                        var jcjgrbxiXADTNG_query;
                        jcjgrbxiXADTNG_query=qCompressed(1.0,"&257$eJxlUMty2jAU/ZnbJYxlbAxLP2TiJhhXEiVZeYSlBrVgGVmE8PeR8bTTtDvp3nPP60sSwreLNLd1SPcgpFFvUuRGn2I/9dwM+SBUz0979XrhVuk245bHaO3/v2G3TlI0gw0pVkUZP9UZrnCZ4TJ9oUvQRr2qlh/7GN2JOcjWKnsbrhIO+M+HBoCzFXZuDqq32ozDBaQEx6zYlG6hO2nukoVIfChEjChC0znkMt171JdSHMRbVNXeVRm56Zz6eYh4JxJAHzFLH2pcsoK9UAn9L2mbw2igELSZIujeo3Cr7GZWPK48EqaRM5XHKSYRWZBl2oyCS8jXfJddF9dG3a4s+lp7usPv1lyEJI1LSHe4YvVw6CLPCRp6Iz6ZkWBsl4Rk/plyIiHPf4TReYefq+8iqbY1Ig0RRDpfExTAZR6s+UOeS/x0/ExBEP+NBHrCPip/msP5ih0CBQOERqB6armx7C9BtIA8erZeqwXN6DbbskFx6Duu7tb/MTnx0TRy0fdaHyVvdZeMD3ezhKJkmFCcsg9WmbxT",id);
                        skConstraint(sketch, "N8LJEs22vaKr.0.2.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "N8LJEs22vaKr.0.2", "externalSecond" : qUnion([qCoEdge(ZoJuOAJWNHFKwX_query, jcjgrbxiXADTNG_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "mvCP1zFn0icV.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "mvCP1zFn0icV.start", "localSecond" : "N8LJEs22vaKr.0.0.center" });
                    }
                    {
                        skConstraint(sketch, "mvCP1zFn0icV.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "mvCP1zFn0icV.end", "localSecond" : "N8LJEs22vaKr.0.2" });
                    }
                    {
                        skConstraint(sketch, "CJwQUXd5bwdd.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "CJwQUXd5bwdd.start", "localSecond" : "N8LJEs22vaKr.0.0.center" });
                    }
                    {
                        skConstraint(sketch, "CJwQUXd5bwdd.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "CJwQUXd5bwdd.end", "localSecond" : "N8LJEs22vaKr.0.2" });
                    }
                    {
                        skConstraint(sketch, "oza7euSDtSBW.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "oza7euSDtSBW.start", "localSecond" : "N8LJEs22vaKr.0.0.center" });
                    }
                    {
                        skConstraint(sketch, "oza7euSDtSBW.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "oza7euSDtSBW.end", "localSecond" : "N8LJEs22vaKr.0.2" });
                    }
                    {
                        skConstraint(sketch, "9hLKZjfLXuPy.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "9hLKZjfLXuPy.start", "localSecond" : "N8LJEs22vaKr.0.0.center" });
                    }
                    {
                        skConstraint(sketch, "9hLKZjfLXuPy.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "9hLKZjfLXuPy.end", "localSecond" : "N8LJEs22vaKr.0.2" });
                    }
                    {
                        skConstraint(sketch, "IREjCW0uqCcX", { "constraintType" : ConstraintType.ANGLE, "index" : "1", "name" : "", "localFirst" : "oza7euSDtSBW", "localSecond" : "9hLKZjfLXuPy", "angle" : { 'value' : try(60 * degree), 'expression' : "60 deg" }.value, "clockwise" : true, "aligned" : true, "flipped" : false, "labelAngle" : -0.1272965104846398 * radian, "labelDistance" : 4.817997739826876E-4 * meter });
                    }
                    {
                        skConstraint(sketch, "gMXrDNeZaWnr", { "constraintType" : ConstraintType.ANGLE, "index" : "2", "name" : "", "localFirst" : "mvCP1zFn0icV", "localSecond" : "CJwQUXd5bwdd", "angle" : { 'value' : try(60 * degree), 'expression' : "60 deg" }.value, "clockwise" : false, "aligned" : true, "flipped" : false, "labelAngle" : 0.140486852952646 * radian, "labelDistance" : -2.5633622447971544E-4 * meter });
                    }
                    {
                        skConstraint(sketch, "75SY1mYxheZh", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "9hLKZjfLXuPy", "localSecond" : "mvCP1zFn0icV" });
                    }
                    {
                        skConstraint(sketch, "cx9GGuXal3Ws.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "cx9GGuXal3Ws.start", "localSecond" : "N8LJEs22vaKr.0.0.center" });
                    }
                    {
                        skConstraint(sketch, "cx9GGuXal3Ws.endSnap0", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "cx9GGuXal3Ws" });
                    }
                    {
                        skConstraint(sketch, "cx9GGuXal3Ws.endSnap1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "cx9GGuXal3Ws.end", "localSecond" : "N8LJEs22vaKr.0.2" });
                    }
                    {
                        skConstraint(sketch, "qxMdhrld83i5", { "constraintType" : ConstraintType.ANGLE, "index" : "3", "name" : "", "localFirst" : "cx9GGuXal3Ws", "localSecond" : "oza7euSDtSBW", "angle" : { 'value' : try(30 * degree), 'expression' : "30 deg" }.value, "clockwise" : false, "aligned" : true, "flipped" : false, "labelAngle" : 0.08245291101614285 * radian, "labelDistance" : 0.0027891021189823725 * meter });
                    }
                    {
                        skConstraint(sketch, "KfCeRNKE3LmB.0.2.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "localFirst" : "N8LJEs22vaKr.0.2.start", "localSecond" : "KfCeRNKE3LmB.0.2.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "KfCeRNKE3LmB.0.2.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "13", "name" : "", "localFirst" : "N8LJEs22vaKr.0.2.end", "localSecond" : "KfCeRNKE3LmB.0.2.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var xhAZNWjudFuHZL_query;
                        xhAZNWjudFuHZL_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0R4C6S4$FACER6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_FACE",id);
                        var iYVPfZYUisdmAf_query;
                        iYVPfZYUisdmAf_query=qCompressed(1.0,"&257$eJxlUMty2jAU/ZnbJYxlbAxLP2TiJhhXEiVZeYSlBrVgGVmE8PeR8bTTtDvp3nPP60sSwreLNLd1SPcgpFFvUuRGn2I/9dwM+SBUz0979XrhVuk245bHaO3/v2G3TlI0gw0pVkUZP9UZrnCZ4TJ9oUvQRr2qlh/7GN2JOcjWKnsbrhIO+M+HBoCzFXZuDqq32ozDBaQEx6zYlG6hO2nukoVIfChEjChC0znkMt171JdSHMRbVNXeVRm56Zz6eYh4JxJAHzFLH2pcsoK9UAn9L2mbw2igELSZIujeo3Cr7GZWPK48EqaRM5XHKSYRWZBl2oyCS8jXfJddF9dG3a4s+lp7usPv1lyEJI1LSHe4YvVw6CLPCRp6Iz6ZkWBsl4Rk/plyIiHPf4TReYefq+8iqbY1Ig0RRDpfExTAZR6s+UOeS/x0/ExBEP+NBHrCPip/msP5ih0CBQOERqB6armx7C9BtIA8erZeqwXN6DbbskFx6Duu7tb/MTnx0TRy0fdaHyVvdZeMD3ezhKJkmFCcsg9WmbxT",id);
                        skConstraint(sketch, "KfCeRNKE3LmB.0.2.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "KfCeRNKE3LmB.0.2", "externalSecond" : qUnion([qCoEdge(xhAZNWjudFuHZL_query, iYVPfZYUisdmAf_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "1cuSpKycvHPY", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "1", "name" : "", "localFirst" : "N8LJEs22vaKr.0.0", "localSecond" : "KfCeRNKE3LmB.0.2" });
                    }
                    {
                        skConstraint(sketch, "JjUhLDiQQMNn", { "constraintType" : ConstraintType.COINCIDENT, "index" : "14", "name" : "", "localFirst" : "N8LJEs22vaKr.0.0.end", "localSecond" : "N8LJEs22vaKr.0.2.end" });
                    }
                    {
                        skConstraint(sketch, "nRkLvRZAArzZ", { "constraintType" : ConstraintType.COINCIDENT, "index" : "15", "name" : "", "localFirst" : "N8LJEs22vaKr.0.0.start", "localSecond" : "N8LJEs22vaKr.0.2.start" });
                    }
                    {
                        var ZasuubbTHXpzMM_query;
                        ZasuubbTHXpzMM_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S5.7$RightplaneOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "6hNg8Ypi3ycJ", { "constraintType" : ConstraintType.COINCIDENT, "index" : "16", "name" : "", "externalFirst" : qUnion([ZasuubbTHXpzMM_query]), "localSecond" : "N8LJEs22vaKr.0.0.end" });
                    }
                    {
                        var oyWJvgNpONtohu_query;
                        oyWJvgNpONtohu_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S5.7$RightplaneOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "5wQYfrfb4VzD", { "constraintType" : ConstraintType.COINCIDENT, "index" : "17", "name" : "", "externalFirst" : qUnion([oyWJvgNpONtohu_query]), "localSecond" : "N8LJEs22vaKr.0.0.start" });
                    }
                    {
                        var AFmeMsSxxKHIrs_query;
                        AFmeMsSxxKHIrs_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FFf57qWEXPVdBPU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$u64MaHFFeELl0C0M5R4R5R6R7R8RaRbRcRdSc$SmE21NjrhqwER4C6S4$FACER6R7S7$isStartTR8CbA1S11.9$F7Xt0nodSDSUDUT_1opExtrudeRbS8$CAP_FACE",id);
                        var OPTlDQFpDoBJFC_query;
                        OPTlDQFpDoBJFC_query=qCompressed(1.0,"&257$eJxlUMty2jAU/ZnbJYxlbAxLP2TiJhhXEiVZeYSlBrVgGVmE8PeR8bTTtDvp3nPP60sSwreLNLd1SPcgpFFvUuRGn2I/9dwM+SBUz0979XrhVuk245bHaO3/v2G3TlI0gw0pVkUZP9UZrnCZ4TJ9oUvQRr2qlh/7GN2JOcjWKnsbrhIO+M+HBoCzFXZuDqq32ozDBaQEx6zYlG6hO2nukoVIfChEjChC0znkMt171JdSHMRbVNXeVRm56Zz6eYh4JxJAHzFLH2pcsoK9UAn9L2mbw2igELSZIujeo3Cr7GZWPK48EqaRM5XHKSYRWZBl2oyCS8jXfJddF9dG3a4s+lp7usPv1lyEJI1LSHe4YvVw6CLPCRp6Iz6ZkWBsl4Rk/plyIiHPf4TReYefq+8iqbY1Ig0RRDpfExTAZR6s+UOeS/x0/ExBEP+NBHrCPip/msP5ih0CBQOERqB6armx7C9BtIA8erZeqwXN6DbbskFx6Duu7tb/MTnx0TRy0fdaHyVvdZeMD3ezhKJkmFCcsg9WmbxT",id);
                        skConstraint(sketch, "JSCPF4wAYF4G.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "JSCPF4wAYF4G.0", "externalSecond" : qUnion([qCoEdge(AFmeMsSxxKHIrs_query, OPTlDQFpDoBJFC_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    skSetInitialGuess(sketch, initialGuessFPZOL5XTsNXfK9w_1);
                    skSolve(sketch);
                }
            };
        try(features.FPZOL5XTsNXfK9w_1(id));
        features.FjAWf9OkI2pwFgb_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var jaMGvnPxgdFYmI_query;
                    jaMGvnPxgdFYmI_query=qCompressed(1.0,"&3aa$eJyNUsGWmkAQ/JnJUR+NIHpEGAyrAtuDBnPhITOuk0RRQI35+gzomnU3h73whumq6qru+TIyyfNRlJeZyUAnXFbZdiVfjlkti52b1ZkNM/1jJb7sBRuQOIzCaTheqqPY1bKWorINW3e0WZ+tCBelPAnulcVW3Zgsu4IuDXmUEXr/YQah7pgqykZWdVFebvIOUjv2w0AVir0o284+H+nE5zYwgG6feNH3cGomcRUk68nwnMJZliLcsyE5NKlaIU7YhMbO15QGsR8vmSDVT1Hnm6sBn7O8C90OGCQYTJ9opeunbFJqqDXREVDHnq23oUxU4RC09mhiHy0c4BBXmCNHwXKyPTkR/PF2mswXaDoW65MFxZgmV6STK9sd3rWI3O5LuasxV0b9IKbIqBO7HfhcG+fp/DxPuLk6c64AYNwQ0FcQsFx4w2rumEX8WYSqEcL6uh40EPT3EREGr4DWQwu8YRj0SIj+2A/saerSiAYuDZyl8l+U8kXusl+VDY+O27hqSx1BPG9tWodvNIkWfBTNU7hnYVuqQ/Cj3BzO9JWq/MqK1VlZe/9UhsSzklrbFZy5bO7O4xSKPf1dl0cuVET1WuwobZ5RE+zjUBCG76aCuvEwjvxxHKhrb7bRMxvAp2WHd1lFfJTtDZrPWrX+L7F9NgbxbIc+1v4CBScU4g==",id);
                    var uruoaMUXfcxlIv_query;
                    uruoaMUXfcxlIv_query=qCompressed(1.0,"&3aa$eJyNUt16mkAQfZntpX4M8qOXCIulItBZTDA3fAhr3LSKAsbYp++CJlbTi9zN7pyZOefMfBvr5OeBV6eZzkAlhaizzVI8H7JGlFsnazILZurnTHzacTYkcRiFfjhZyJBvG9EIXluapdrKzGBLUvBKvPLCrcqN/NFZdgad2uJxRujHg2mEOhMqS9aibsrqdGlvI7ViLwxkotzxqpvsFWOVeIUFDKBvEDd6Cn09iesgWU1HxxSOouLhjo3IvlXVNSoIm9LY/p7SIPbiBeOk/sWbfH0m4BUs70O/BxoJhv4PWqvqazatFFRa6Qio4sBSO1E6SnEIShfqaKCJQxzhEnMskLOclH8ykx+Y07DxI+q2yQzyQDGmyRlp55J2r+ibRGx2ldg2mEuiXhBTZNSOHfjalNHanz69rPzkEJ0kALQLAgwJAdPpwT9l7ScziTeLUA5CGJ3XgxqCeisRIbvO7zCXNIMBCdGbeIHlpw6NaODQwF5I6mUlnsU2+11bcMu2UyoX1OPEdVe6uX+kSfRQjKN5Ch862IaqELxU6/2RvpdKqqJmTVY17rXLiLhm0ijbsmAOmzvzOIVyR9+a6lBwqU4eihWl7QW1mj4bgrC6MwRVKX91dSK/XzYCf7fqvI5Bh/py76vLsvC+98CQANSU/5LqzkYjrmXT29xftAEVOQ==",id);
                    var XEWZOSqJIXkZnW_query;
                    XEWZOSqJIXkZnW_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$BODYR6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 5" }
                    extrude(context, id + "FjAWf9OkI2pwFgb_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([jaMGvnPxgdFYmI_query, uruoaMUXfcxlIv_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_NEXT, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([XEWZOSqJIXkZnW_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FjAWf9OkI2pwFgb_1(id));
        features.FwcjVmdYH0mb6rY_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var nQdlSLfASGfriI_query;
                    nQdlSLfASGfriI_query=qCompressed(1.0,"&220$eJxlkFFTozAUhf/M3UedBkuRRwhBM1pgk9RWXxhK0jZqCQ3UWn/9hjKzM+pbbu6cc75z/8Q+/D0qe57P+BqksvpDydSafeThydznyAOpu2q/1ttj1WvTJFVfRWju/d6Ic6s4uoGc0TuaRY9lQgqSJSTDzzwEY/VWN9V7F6GLcQWq6XV/HlRxBeT/wKdAkjviaHa6640dP28BMxIJmmduYVplL5FUxh5QGSGO0PUM0nTjB4clWRVPMi4WJTppq/LWpR+GihcjCfyBCHxfkkxQ8cwVdG+qr3cjAJW8Br4nHspe7e5wIszHgSNKI0xYwG5ZiOsxLYQ0WPWTxkie8EWyECUyLfns7VEqVrt6fEkKUQ7CoS9Dw9GYx27YdLwA89nsu+WVgrR4yR/9leiy1eYhPJWI1Uwy5aD2H7hAX2kz0fWTk6LpDy1y9V+j5SbM36jXntLt+iJGwY+cK1RfB45+bcy7qhrTxuPDMYdAM0EYJ1i4yp2WKvH+AdN7rIw=",id);
                    var yKcMpbAqiiDTDS_query;
                    yKcMpbAqiiDTDS_query=qCompressed(1.0,"&220$eJxlkM1u2zAQhF+GPSYIFcuKjvpZpURiSSXp2slFoEXaZhKLMkXXdZ++lAUUaHLjcjEz3+y3NEQ/TspeFnO2QVJZ/UvJwppDEmR3i5DhAEk9iMNG707CadPlwokEL4KvG37pFcP3qKLkkZTJc5NDDWUOZfbCYmSs3ulOfAwJvhoLpDqn3WVUpQLBv4HNEOSP4Gn2enDGTp8PKKOQcFKVfmF6Za+RRKYBIjLBDOPbOSqKbRgdV7Cuf8q0Xjb4rK2qep9+HCtejSRiT8Cz7w2UnPAXptDwrly7nwCIZC1iBwhw+Wb3xzPQMIs8UZFkQCP6QOOsndJiVERrd9cZyXK2zJe8waaH386epKKtr8dWUPNmFI59KR6PRgN6T2fTBWhI5/9b3ihU1K/Vc7jmQ7nePsXnBtOWSqo8lPkjInViuWPpykvx7JMW+/pvyWobV+8k6M/FbnMV4+hTzg1ubyNPvzHmQ4nO9On08MwxIiUHyiDjvvKgpcrxX+eIrLY=",id);
                    var gSDBhVEMmowrse_query;
                    gSDBhVEMmowrse_query=qCompressed(1.0,"&220$eJxlkF9zojAUxb9M+thOQ0XKI39Cm1GBvYkr+sIgiRpbCQZc12+/QWZ2pu1bbu6cc37nPoQu+nWR5raYsi0S0qg/UiRGnwInel64DDtIqK46bdX+UvVKN3HVVwFeOD83/NZKhl9QBvSNpsG8jElO0pik0Zr5SBu1V0312QX4blwh2fSqvw2qsELk/8AmiMRvxNIcVNdrM36+oghIwGmW2oVupblHUhE6iIoAM4yfpihJdq53XpEi/y3CfFniqzIya236eah4NxKIzQiP3kuScsrXTKLuQ/b1YQSggtWInYiD06M5nK8E3MizREkQEfDgFfyoHtN8lHhF/9xowWK2jJe8xLolf3tzERJqW4+tSM7LQTj0BTwcDRx4gcl4AXBh+tXyUaIk32Rzt+BdWuxm/rXEUIMAaaH8w3y2Oe7mxSW/WSmefNNiW/8YrHZ+9kGd9prst3cx9r7lPOL6ybP0W60/ZdXoNhwfltlHNOUEGIm4rdwpIWP8D95rrKg=",id);
                    var OnxysyMkXuIhla_query;
                    OnxysyMkXuIhla_query=qCompressed(1.0,"&220$eJxlkEFTgzAUhP9MPOoYWoocIQSNWsAkteiFAZK2UUtooGL/vaHMOKPe8vJmd799F6ELno7SnJYLVgEhjfqUIjZ6Hzjoeuky6AChunJfqe2x7JVuorIvA7h0/m/4qZUMzkBKyS1JgsciwhlOIpygF+YDbdRWNeVHF8CzcQlk06v+NKrCEuCfgc0Bjm6xpdmprtdm+rwBiOKAkzSxC91Kc44kInQAEQFkEF4tQBxvXO+wxnn2LMJsVcBBGZm2Nv0wVjwbCcAeMEd3BU444S9Mgu5d9vVuAiCC1YDtsQOTN7M7DJi6yLNEcYAw9egN9VE9pfkg9vL+utGCRWwVrXgBdYu/enMUkta2HlvjjBejcOxL4Xg06tAZnU8XoC5d/La8lCDOXtNHN+ddkm8e/KGAtKaCSguF7oenVS7cahDCSuH8jxba+m/BeuOn78Rph3hbncXQ+5NzCesrz9JXWn/IstFtOD0ssw9IwjFlGHFbuVNCRs4320KsoQ==",id);
                    annotation { "Feature Name" : "Chamfer 2" }
                    chamfer(context, id + "FwcjVmdYH0mb6rY_1", { "entities" : qUnion([nQdlSLfASGfriI_query, yKcMpbAqiiDTDS_query, gSDBhVEMmowrse_query, OnxysyMkXuIhla_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(lookup('nozzleThickness') * 3), 'expression' : "#nozzleThickness*3" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FwcjVmdYH0mb6rY_1(id));
        features.Fuu1CaFEnr13Try_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var KkBNbjQCaJElkb_query;
                    KkBNbjQCaJElkb_query=qCompressed(1.0,"&3ca$eJx9k0uTojAUhf9MZolFQAWWCEFxRrQTxteGAhKFRoEO+Opf3wGmux2nnBV5nHvvOV+KH6MBeDkxfpsNSAQo4+mZUYcXR1Ox5NkAy+13SKACaFqFxyjdn8I6LXI7rEMTzpR/b/xbyQhUwRy7Y9czfwU2WiDPRp61IQYoeLpP8/BQdQNICFhep/WtqRqFAH1tSB8ge4yEqySt6oJ3hzqwMDJ9d+6Ji6JkvB3p0pECXGpCAmFvCJxFYq34W1S5BZxOywBeUs7mpZj+1kRtG1FAfiLfmgTI811/QxioMlbHSWfApSTuQSAn8hF6i+nW/R3JLY8BHmIN69jAEY4xxUzoJNgHR0HO8C0z2153eGBpwr1jWqjREg2kFalDXjvYsOLOpAEc7z2ju43BGTzoiRnAokTXmp8ow3ET01wETYeGPoYNaaxgFfdNsVP+tvLZU2LAwbF/sOl8sVuuTlUYwC+Two+xNExzutpvr7xijD7kgfSPVlLkntaE6sE2WhnWNeM5/J9eUtS7CuWZNH4QksP7TFmzkeU7Uf95f/2hrJHBTgc1/w4AjIDDNXet23FCJsPXTd4SgOF3QSeWFCoyGiAqigML86IcdQuBfgBmCI9R6+aeO3wOvXo1tOVSv+iTzLt439CBuj6Xo5dlOb6d6kcLn37VDZQv2fV8neXlPmuKxT9BVmjht+//MFFShwLGriepMhBKA7iejzBBlv8BlqwiIQ==",id);
                    var yRRNyBWdAHbgbF_query;
                    yRRNyBWdAHbgbF_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fsj97VV8w8HkNwN_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$xmG0ualC936lC0M5R5R6R7R8R9RbRcRdReSc$3XvpBQVpGyutR5R6R7R8R9CcA1S11.9$F3Y10wkxvxMnpgk_1opExtrudeRcSa$SWEPT_EDGER5R6R7R8R9CcA1S-15.7.9$booleanopBooleanRcS4$COPY",id);
                    annotation { "Feature Name" : "Chamfer 4" }
                    chamfer(context, id + "Fuu1CaFEnr13Try_1", { "entities" : qUnion([KkBNbjQCaJElkb_query, yRRNyBWdAHbgbF_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.4 * millimeter), 'expression' : "0.4 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3044_SWEEP_EXTEND_OPTION_REVERT });
                }
            };
        try(features.Fuu1CaFEnr13Try_1(id));
        features.FemAOGq1ElrCZCz_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFemAOGq1ElrCZCz_1 = { "WuvlDQ9yRlcR" : [-1.3010426069826053E-18, -0.007653589838486225, 1.699911589774889E-16, 1.0, -0.007653589838486225, 0.007653589838486224], "qYqyNDWfNqVf.bottom" : [8.673617379884035E-18, -0.0153649147038914, -1.0, 0.0, -9.999999999996616E-5, 1.0000000000003382E-4], "qYqyNDWfNqVf.top" : [8.673617379884035E-18, -0.006635085296108603, -1.0, 0.0, -9.999999999996616E-5, 1.0000000000003382E-4], "qYqyNDWfNqVf.left" : [9.999999999997484E-5, -0.011, 0.0, 1.0, -0.004364914703891401, 0.004364914703891397], "qYqyNDWfNqVf.right" : [-1.0000000000002514E-4, -0.011, 0.0, 1.0, -0.004364914703891401, 0.004364914703891397], "qYqyNDWfNqVf.middle" : [8.673617379884035E-18, -0.011] };
                    {
                    }
                    var kzzqbHPvvnidtu_query;
                    kzzqbHPvvnidtu_query=qCompressed(1.0,"&34d$eJx9UcmWojAU/Zn0Eo9BAVkyBMUukE5wqg0nkKhUKWCIXVpf3yDHLss+9i7Dnd59P2wN/DpxcQk0kgLGRf6bM0+UB0t1+oFOoApYXtNDmm9PVOZl4VJJLRio//7El4oTOAAz7I/90HpJXBSh0EWhsyYmKEW+zQu6r6/CGqGAFzKXl5ZlU4D+XsgQIHeMmjS7vJal6B5HwMHIiv1Z2HyUFRdXS5/ZKvCZBQmEPR143kYzjku0ihbMjuYJ/MgFn1WN+7Ed8SrEAPmJYmeSoDD24zXhoH7nMtt1AXxGsh4EJ30Y0InncfSy77dxsYZ1bOARNnGKM8wwJxkgB6TC8E3sjh8Ia47RJPcsB7U4YoC8JpIK6WHTybqAJvCMlewXJSMumbvzOIFlhc5SnBjHWTuiFSWtQts8hm3LWMUDPLT07xluggoHXrRzluKY1n4Jp9Mqgbd0PQUOwaHZpxk71vvrefNcAmfx3mWzaLNYnmp6J9HMYy5My5out69nUXPOHrpQb1hFHfSM1rIHr8YVlZKLAv4Pr6j6HUN9Bs0egGT/Gagrbjuxlw6f66cPtBYGOxw07paiQAo8YfirkZvtyER/WxfXBiD9InRgZdBvZjRBWpZ7TouysrtDszoNBAiP0R/ZJP6f",id);
                    annotation { "Feature Name" : "Sketch 6" }
                    var sketch = newSketch(context, id + "FemAOGq1ElrCZCz_1", { "sketchPlane" : qUnion([kzzqbHPvvnidtu_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3083_BUMP });
                    skLineSegment(sketch, "WuvlDQ9yRlcR", { "construction" : true, "index" : "1" });
                    skLineSegment(sketch, "qYqyNDWfNqVf.bottom", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "qYqyNDWfNqVf.top", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "qYqyNDWfNqVf.left", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "qYqyNDWfNqVf.right", { "construction" : false, "index" : "5" });
                    skPoint(sketch, "qYqyNDWfNqVf.middle", { "construction" : true, "index" : "1" });
                    {
                        var JPIgaqUyKffxYX_query;
                        JPIgaqUyKffxYX_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$SlzM2XeBCTFbpattern03C0M5R4R5R6R7R8RaRbRcRdS-12.-13.-14.1.-14$4R4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbSa$CAP_VERTEX",id);
                        skConstraint(sketch, "WuvlDQ9yRlcR.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "WuvlDQ9yRlcR.start", "externalSecond" : qUnion([JPIgaqUyKffxYX_query]) });
                    }
                    {
                        var blaGFPIdOTfRow_query;
                        blaGFPIdOTfRow_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FFf57qWEXPVdBPU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$u64MaHFFeELl0R4R5R6R7S7$isStartFR8CbA1S11.9$F7Xt0nodSDSUDUT_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "WuvlDQ9yRlcR.endSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "1", "name" : "", "localFirst" : "WuvlDQ9yRlcR.end", "externalSecond" : qUnion([blaGFPIdOTfRow_query]) });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.mid1", { "constraintType" : ConstraintType.MIDPOINT, "index" : "1", "name" : "", "localMidpoint" : "qYqyNDWfNqVf.middle", "localEntity1" : "qYqyNDWfNqVf.top.start", "localEntity2" : "qYqyNDWfNqVf.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.mid2", { "constraintType" : ConstraintType.MIDPOINT, "index" : "2", "name" : "", "localMidpoint" : "qYqyNDWfNqVf.middle", "localEntity1" : "qYqyNDWfNqVf.top.end", "localEntity2" : "qYqyNDWfNqVf.bottom.start" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.perpendicular", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "qYqyNDWfNqVf.top", "localSecond" : "qYqyNDWfNqVf.left" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "qYqyNDWfNqVf.bottom", "localSecond" : "qYqyNDWfNqVf.top" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.parallel.2", { "constraintType" : ConstraintType.PARALLEL, "index" : "2", "name" : "", "localFirst" : "qYqyNDWfNqVf.left", "localSecond" : "qYqyNDWfNqVf.right" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "qYqyNDWfNqVf.top" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.corner0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "qYqyNDWfNqVf.bottom.start", "localSecond" : "qYqyNDWfNqVf.left.start" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "qYqyNDWfNqVf.bottom.end", "localSecond" : "qYqyNDWfNqVf.right.start" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.corner2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "qYqyNDWfNqVf.top.start", "localSecond" : "qYqyNDWfNqVf.left.end" });
                    }
                    {
                        skConstraint(sketch, "qYqyNDWfNqVf.corner3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "qYqyNDWfNqVf.top.end", "localSecond" : "qYqyNDWfNqVf.right.end" });
                    }
                    {
                        var quddYdMALHgxKx_query;
                        quddYdMALHgxKx_query=qCompressed(1.0,"&28e$eJyFUU13mzAQ/DPqMXmRYkw48iFcagJEkmOcCw+QsOXEBgu5xP++wjTJe+mht9Xu7Mzs6IdngaezUJfHOa0AF0r+FjxU7cG/Mx2IAJd9eajk9lxq2R6DUpcufET/TtilExTeg5REiyhx4yLAGU4CnPgb6oBWya08lm+9Cw2xRUsgjlrqy7jllQB/PugM4GCBjZed7HWrpuYD8Al2WZQmZtB2Ql0lI+4hEHEXUghv5yAMG8s+rXGePXMvWxVwkEqknVE/jQdeiTigS8z8nwVOWMQ2VID+Veh6NxmIOK0BPWAEk73anQZMLDInNnmgNpA91aXSIXH8elJ0QGjn+u7YchrQVbBiBWw7/K7VmQtSj57drBiPIXCMjCDTYmmWxuliY8prAFL0LhoT+cCQezKbMvrQ/hK8ESDMXtLYylmf5M3SGQpIasKJMLb9X8PTKudWNXBOLN82QYauj78xQBPT3l03TvoaoW4It9VIYb6DrnHGinHjf24IrD9FnV28fNk3cX7OLgaB0F8ImhkI+n7CDWxubRNb1bZvojy2nTcVxoAFaBZH7A8A080N",id);
                        skConstraint(sketch, "qYqyNDWfNqVf.middle.positionSnap0", { "constraintType" : ConstraintType.MIDPOINT, "index" : "3", "name" : "", "localEntity1" : "qYqyNDWfNqVf.middle", "externalEntity2" : qUnion([quddYdMALHgxKx_query]) });
                    }
                    {
                        var WuiXqpNhVIaLvA_query;
                        WuiXqpNhVIaLvA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FRcTlDdOPfVWusa_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.7.1.1.-14$SlzM2XeBCTFbpattern04R4R5R6R7S7$isStartFR8CbA1S11.9$Fr7IX8DchSH6jYn_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "qYqyNDWfNqVf.cornerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "qYqyNDWfNqVf.bottom.start", "externalSecond" : qUnion([WuiXqpNhVIaLvA_query]) });
                    }
                    {
                        skConstraint(sketch, "a2jk33TUFQON", { "constraintType" : ConstraintType.LENGTH, "index" : "1", "name" : "", "localFirst" : "qYqyNDWfNqVf.bottom", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : -2.1161689578375187, "labelDistance" : -2.1863056617178397E-4 * meter });
                    }
                    skSetInitialGuess(sketch, initialGuessFemAOGq1ElrCZCz_1);
                    skSolve(sketch);
                }
            };
        try(features.FemAOGq1ElrCZCz_1(id));
        features.FJiJQT2ZEIJs5IL_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var tJtPKwQFYVwnSW_query;
                    tJtPKwQFYVwnSW_query=qCompressed(1.0,"&607$eJyNU113ojAU/DPZRz0mgNRHhGDZKtAbVOyLB0iotCqKuK799RvQWtrV3R54gOTO3Jn78aOvoce9KI4jjWGCeLaLVnH2vI/KLF9bURkZeET+vgmOG8HuUOD53tAbzOSnWJdZmYmdoRnE7Iy6LEZcFNkvwe0iX8kTjUWnoGMF7keIXn6Yiqg1oBKyyHZlXhzP9CZQI3A8V17kG1HUmR3eJ8jhBmYYt7vIFivDG2wxXRbmk/k2x4esEN6G9dC2clUTccQeaGDez6kbOMGMCbR7FWWyOAlwOEvaKtrOtkfXmqbudpIuRVpCp3IOGAgoBqk9aaAaSuXt/Y5hBXngDBzXGM4t6lPXoq45k8nzInvO1tFyZ+AaqEEXdLiDnpmclLcEsiEJlhb3/HQy3e+iOYYEOAipRm9j+bRwgtjybURC0TcDO95EZSmKdUd9Z2M6ynasjIrS/iDuIbvQnfDOShbsvvsyW89xvqG/y2LPBSRVUQ1/XlX7sy6Iz9lbWJFljfOyzFeAO6CZOuuiCYWAhg0LLd6W2VebIluXkraHHDegwKgZWC18qVY9CaA2awZYvuRfZbFTTd9OaehPeN8ff5QFsRUl2H0pFtsDvUBx1DDfIhjZelh21jlnFhtb46DGY/65nXXybwvyn7yhFgY7N0wfeoeGIPPn4XEcci0+cF4XSkW2YdIvDJWmF2Oa9rxXh2wO9nNcUchtYFPqB/MK8X89oKiXtL3F8OHpJR2Ge/8oI5ToPSSRIQr/YqKlKHKgerKl+VJE63zTP31ICRpi/tAJ6jYDIWcaUmUimoUb2aszOW7OyAfZaFBFo7W3pkhDcgkW31qkG56xeqGL5DrE1UqcF0P5PACAk1ObibSiX3EDRP+YSlDjG1Gq+GIaNOUdKt2Cxm/YIdUVFjc4u50rtB9FrIBfaKEb1XmBdK+LaqClm09oUNOKQGL1q26aM3M+/QPQhr8v",id);
                    var lgiGUPMbcgzkIX_query;
                    lgiGUPMbcgzkIX_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FeCb0S2eedhdv7P_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$px75UitO3IKG0C0M5R4R5R6R7R8RaRbRcRdSc.-13$Mwt9MvC8vjsKR4C6S4$BODYR6R7R8CbA1S11.9$FMaWDw8wciywT7J_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 6" }
                    extrude(context, id + "FJiJQT2ZEIJs5IL_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([tJtPKwQFYVwnSW_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.THROUGH_ALL, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([lgiGUPMbcgzkIX_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3083_BUMP });
                }
            };
        try(features.FJiJQT2ZEIJs5IL_1(id));
        return context;
    }, millimeter, {});
