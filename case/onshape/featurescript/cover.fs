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
        features.FkOiEJdlBglBtnu_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FkOiEJdlBglBtnu_0", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "pcbDia", "lengthValue" : { 'value' : try(24 * millimeter), 'expression' : "24 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(24 * millimeter), 'expression' : "24 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FkOiEJdlBglBtnu_0(id));
        features.FviS54V9xDggY1X_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FviS54V9xDggY1X_0", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "clearance", "lengthValue" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FviS54V9xDggY1X_0(id));
        features.FJ17gc6uqBiwuml_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FJ17gc6uqBiwuml_0", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "wallThickness", "lengthValue" : { 'value' : try(1.2 * millimeter), 'expression' : "1.2 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(1.2 * millimeter), 'expression' : "1.2 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FJ17gc6uqBiwuml_0(id));
        features.FfjHjwndlRN81qY_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFfjHjwndlRN81qY_0 = { "Kbst3jUh4C4x" : [0.0, 0.0, 1.0, 0.0, 0.012, -1.0], "SVTpQXaYBuhE.0" : [0.0, 0.0, 1.0, 0.0, 0.0121, -1.0], "TXCMeOIGiELy.0" : [0.0, 0.0, 1.0, 0.0, 0.0133, -1.0], "SVTpQXaYBuhE.distance" : [3.141592653589793, 3.141592653589793], "SVTpQXaYBuhE.0.offset" : [0.0, 0.0, 0.0, 0.0], "TXCMeOIGiELy.distance" : [3.141592653589793, 3.141592653589793], "TXCMeOIGiELy.0.offset" : [0.0, 0.0, 0.0, 0.0] };
                    {
                    }
                    var HXMhHxDZLbYgQh_query;
                    HXMhHxDZLbYgQh_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S3.7$TopplaneOpS9$queryTypeS5$DUMMY",id);
                    annotation { "Feature Name" : "Sketch 1" }
                    var sketch = newSketch(context, id + "FfjHjwndlRN81qY_0", { "sketchPlane" : qUnion([HXMhHxDZLbYgQh_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "Kbst3jUh4C4x", { "construction" : true, "index" : "1" });
                    skCircle(sketch, "SVTpQXaYBuhE.0", { "construction" : false, "index" : "2" });
                    skCircle(sketch, "TXCMeOIGiELy.0", { "construction" : false, "index" : "3" });
                    {
                        var ThhvYVgXKSFWOz_query;
                        ThhvYVgXKSFWOz_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "Kbst3jUh4C4x.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "Kbst3jUh4C4x.center", "externalSecond" : qUnion([ThhvYVgXKSFWOz_query]) });
                    }
                    {
                        skConstraint(sketch, "Z2pGvlJUoO3d", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "Kbst3jUh4C4x", "length" : { 'value' : try(lookup('pcbDia')), 'expression' : "#pcbDia" }.value, "labelRatio" : 1.3115461027922681, "labelAngle" : 0.24293869034782556 * radian });
                    }
                    {
                        skConstraint(sketch, "SVTpQXaYBuhE.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "Kbst3jUh4C4x", "localSecond" : "SVTpQXaYBuhE.0", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('clearance')), 'expression' : "#clearance" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.49999999999999567, "labelDistance" : 1.0532429383367696E-35 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "SVTpQXaYBuhE.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "1", "name" : "", "localOffset" : "SVTpQXaYBuhE.0", "localMaster" : "Kbst3jUh4C4x", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "TXCMeOIGiELy.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "2", "name" : "", "localFirst" : "SVTpQXaYBuhE.0", "localSecond" : "TXCMeOIGiELy.0", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('wallThickness')), 'expression' : "#wallThickness" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.5, "labelDistance" : 0.0 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "TXCMeOIGiELy.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "2", "name" : "", "localOffset" : "TXCMeOIGiELy.0", "localMaster" : "SVTpQXaYBuhE.0", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    skSetInitialGuess(sketch, initialGuessFfjHjwndlRN81qY_0);
                    skSolve(sketch);
                }
            };
        try(features.FfjHjwndlRN81qY_0(id));
        features.FgUfUBK5n33ucln_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FgUfUBK5n33ucln_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "pcbThickness", "lengthValue" : { 'value' : try(0.8 * millimeter), 'expression' : "0.8 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(0.8 * millimeter), 'expression' : "0.8 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FgUfUBK5n33ucln_1(id));
        features.FgqRxjJ86sFarNu_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FgqRxjJ86sFarNu_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "cavityHeight", "lengthValue" : { 'value' : try(1.8 * millimeter), 'expression' : "1.8 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(1.8 * millimeter), 'expression' : "1.8 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FgqRxjJ86sFarNu_1(id));
        features.FHeqtaoDGrb4xZA_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var gxKascwSnIjzms_query;
                    gxKascwSnIjzms_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA2A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0R5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD-1A2C0M5R4C0M5R5R6R7R8R9RbRcRdReSc.-14$TXCMeOIGiELyR5R6R7R8R9R12RcR13D1R5C7S4$FACER7R8R9R12RcR13",id);
                    annotation { "Feature Name" : "Extrude 1" }
                    extrude(context, id + "FHeqtaoDGrb4xZA_0", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([gxKascwSnIjzms_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(lookup('pcbThickness') + lookup('cavityHeight')), 'expression' : "#pcbThickness+#cavityHeight" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FHeqtaoDGrb4xZA_0(id));
        features.F2EiSCmONqk4OPg_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessF2EiSCmONqk4OPg_1 = { "BREWei2TabSV.0" : [0.0, 8.1439012143298985E-19, 1.0, 0.0, 0.0133, -1.0] };
                    {
                    }
                    var ZclkKEixrzgRhZ_query;
                    ZclkKEixrzgRhZ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0C0M5R4R5R6R7R8RaRbRcRdSc.-13$TXCMeOIGiELyR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 2" }
                    var sketch = newSketch(context, id + "F2EiSCmONqk4OPg_1", { "sketchPlane" : qUnion([ZclkKEixrzgRhZ_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "BREWei2TabSV.0", { "construction" : false, "index" : "1" });
                    {
                        var lpXnEdYmvaKmmo_query;
                        lpXnEdYmvaKmmo_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0C0M5R4R5R6R7R8RaRbRcRdSc.-13$TXCMeOIGiELyR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbS8$CAP_FACE",id);
                        var sicjfNDXWqmqAx_query;
                        sicjfNDXWqmqAx_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$TXCMeOIGiELy0R4R5R6R7S7$isStartFR8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "BREWei2TabSV.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "BREWei2TabSV.0", "externalSecond" : qUnion([qCoEdge(lpXnEdYmvaKmmo_query, sicjfNDXWqmqAx_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    skSetInitialGuess(sketch, initialGuessF2EiSCmONqk4OPg_1);
                    skSolve(sketch);
                }
            };
        try(features.F2EiSCmONqk4OPg_1(id));
        features.F2HROcnWwWQU9UM_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var MzckXAhvEapUpE_query;
                    MzckXAhvEapUpE_query=qCompressed(1.0,"&22f$eJxlUV1T4yAU/TPsYzshpl+PJCEto03ihVGzLxka2Ba1SUqo2n+/tF11nH1hgMP5uvyKJ+j+qO1pPeE4RMoMcr8x26N0pmtT6STB6/B/RJx6zedIFGVxVywrv9WtM87ogYQkTAKvtkFKW/OmVWa7/eVGXh+dzuRYIvp14BGi6ZJ6ys4MrrOnf/IJUCJYkXug67W9ODMVh4gpgjnG4ynKQmp4si/yw0tUlNsavxuri54v0OHc6iKkEL+lIlnVNBdMVFyj4UW7ZncNwBRvxhjFQB+1CYXc8IcAJjCFGcxhkTTeaaTGM2T2vTWtg4bPEFuXwHKR4mtXiPw6heA8K/DBblABbMlyclentKR5SvOk8pE6a7amla8DwRfaTxffZ6RR9ud59fzeqlfI5/hQ1QE0oED7jCMcIf4g+vsnWcXHHf2k+zxm4E5al30rLVC20gcnu3RpN9HHb1IHXU8/nD0q7Sv42ZKyPg/9OwTg0Hvhm3SEYZLM/KdkJKE/sb/j3bBv",id);
                    var QPcXELxqVViwOW_query;
                    QPcXELxqVViwOW_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M6R0A1M2R1S13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0R7R8R9RaS7$isStartFRbCeA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeReS8$CAP_EDGER7R8R9RaRbCeA1S11.7$F2EiSCmONqk4OPg_1imprintReS7$IMPRINTD1R7C9S4$FACER9RaRbR1cReR1d",id);
                    var xenoaFgSnGZOKp_query;
                    xenoaFgSnGZOKp_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0C0M5R4R5R6R7R8RaRbRcRdSc.-13$TXCMeOIGiELyR4C6S4$BODYR6R7R8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 2" }
                    extrude(context, id + "F2HROcnWwWQU9UM_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([MzckXAhvEapUpE_query, QPcXELxqVViwOW_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(lookup('wallThickness')), 'expression' : "#wallThickness" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([xenoaFgSnGZOKp_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F2HROcnWwWQU9UM_1(id));
        features.FuWRgOT7omCJYya_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FuWRgOT7omCJYya_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "supportRingOD", "lengthValue" : { 'value' : try(20 * millimeter), 'expression' : "20 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(20 * millimeter), 'expression' : "20 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FuWRgOT7omCJYya_1(id));
        features.FinREo8D4i7eyDW_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FinREo8D4i7eyDW_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "supportRingID", "lengthValue" : { 'value' : try(14 * millimeter), 'expression' : "14 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(14 * millimeter), 'expression' : "14 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FinREo8D4i7eyDW_1(id));
        features.FLA0eDeuTAJ2srX_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFLA0eDeuTAJ2srX_1 = { "I1CMHqt3PQDQ.0.0" : [0.0, -7.409113134841487E-19, 1.0, 0.0, 0.0121, -1.0], "Gdg9uxi6zOrg.0" : [0.0, 0.0], "CfkXUqlv3Rnc.0" : [0.0, 0.0], "HA0OjolF2UCi" : [0.0, -7.409113134841487E-19, 1.0, 0.0, 0.01, -1.0], "IjYnpj07Rymu" : [0.0, 0.0, 1.0, 0.0, 0.007, -1.0] };
                    {
                    }
                    var kEHfbnKgqlSsQY_query;
                    kEHfbnKgqlSsQY_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartTR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 3" }
                    var sketch = newSketch(context, id + "FLA0eDeuTAJ2srX_1", { "sketchPlane" : qUnion([kEHfbnKgqlSsQY_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skCircle(sketch, "I1CMHqt3PQDQ.0.0", { "construction" : false, "index" : "1" });
                    skPoint(sketch, "Gdg9uxi6zOrg.0", { "construction" : false, "index" : "1" });
                    skPoint(sketch, "CfkXUqlv3Rnc.0", { "construction" : false, "index" : "2" });
                    skCircle(sketch, "HA0OjolF2UCi", { "construction" : false, "index" : "2" });
                    skCircle(sketch, "IjYnpj07Rymu", { "construction" : false, "index" : "3" });
                    {
                        var LrVOPOuRBzYvOS_query;
                        LrVOPOuRBzYvOS_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartTR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                        var QlflrgbusRVysK_query;
                        QlflrgbusRVysK_query=qCompressed(1.0,"&231$eJxlkFtz2jAQhf+M+ghjOeb26IsMnhYbVkooffHIlgpKwDKyKOHfR8YznSZ9k3bnfOec/RZN0PYqzX09oRUS0qg/UqRGn0M/9twM+0iojp8rdbhyq3STcMtDvPb/37B7Kyl+QgVkyywPf5QJ2ZA8IXm8pwukjTqohp+6ED/AHMnGKnvvVRFH5O+HBogkS+LSHFVntRmGcxQDCVlW5G6hW2kelpmIfJSJEFOMx1OU/n5dvd4acYJ8ji/70rspI4vWuV/6ig+QQPQ7YfGqJDnL2J5K1L1JWx+HAJmg9Rgj+sLa7U++j65H4sEknrlQaRgTmMEcFnE9GC5QupIXy3WyNFXw/issPd2Sd2uuQkLtGtId2bCyF7rKU8D93cCHJwiGI8AEpp+RI4lSnygan4v88hYUm0OJoQYB0uUa4QBFQHZS+YxX9MXJcdDr6QypjlpuLPsHheeOtYKibna33fZ58bzuWf0lw80j1Bf7ke+NZ65UpfVJ8ka30fBwmgXKckaAkph9ABgSsZw=",id);
                        skConstraint(sketch, "I1CMHqt3PQDQ.0.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "I1CMHqt3PQDQ.0.0", "externalSecond" : qUnion([qCoEdge(LrVOPOuRBzYvOS_query, QlflrgbusRVysK_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var QLXNIhmWrMbsuQ_query;
                        QLXNIhmWrMbsuQ_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "Gdg9uxi6zOrg.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Gdg9uxi6zOrg.0", "externalSecond" : qUnion([QLXNIhmWrMbsuQ_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var PSAjtlHJQNgSVv_query;
                        PSAjtlHJQNgSVv_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "CfkXUqlv3Rnc.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "CfkXUqlv3Rnc.0", "externalSecond" : qUnion([PSAjtlHJQNgSVv_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "HA0OjolF2UCi.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "HA0OjolF2UCi.center", "localSecond" : "I1CMHqt3PQDQ.0.0.center" });
                    }
                    {
                        skConstraint(sketch, "IjYnpj07Rymu.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "IjYnpj07Rymu.center", "localSecond" : "Gdg9uxi6zOrg.0" });
                    }
                    {
                        skConstraint(sketch, "XZPYVRfzKATF", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "HA0OjolF2UCi", "length" : { 'value' : try(lookup('supportRingOD')), 'expression' : "#supportRingOD" }.value, "labelRatio" : 0.7690022590727825, "labelAngle" : -2.2390463227230346 * radian });
                    }
                    {
                        skConstraint(sketch, "6Bp0sREYAcr6", { "constraintType" : ConstraintType.DIAMETER, "index" : "2", "name" : "", "localFirst" : "IjYnpj07Rymu", "length" : { 'value' : try(lookup('supportRingID')), 'expression' : "#supportRingID" }.value, "labelRatio" : 0.6315339475518041, "labelAngle" : -2.707992689295811 * radian });
                    }
                    skSetInitialGuess(sketch, initialGuessFLA0eDeuTAJ2srX_1);
                    skSolve(sketch);
                }
            };
        try(features.FLA0eDeuTAJ2srX_1(id));
        features.FoVoceVn4YbIT3n_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var QvcvxvrbHeXorq_query;
                    QvcvxvrbHeXorq_query=qCompressed(1.0,"&197$eJxlT9tSwjAQ/Zn4CNNESuExpC1EgeImzsgTU5qMBO3FNNXp3xuKw+j4srO757J77hYheuq07TehwAQp0+bl0bx2uTN1Fecup3hD/iOyb7SYIZntsnW23PtWV844o1tKKGGBdzsipa351Cq1dTls8iupv4gXOUpug5igJF4mXnIyratt/2PPIKGSZ1sP1I22w2WuFgRxRbHAeDxF6ZoGOtadpA+ktS8H/GWszhoxRx+XVIORQuIxkWx1SLaSy73QqH3TrjhdH+BKFGhFg+xcv6fkmRkIYQoRzGDOCn9mpMYRMmVjTeWgEBHimx3wrYzxNShMhnoTwREKUKC9Kz/vq+YcRNCX3S8CJp6B7+MRhpBFPnxKWfIX+wZOgILW",id);
                    var sQRKVAXUHDzGmE_query;
                    sQRKVAXUHDzGmE_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0C0M5R4R5R6R7R8RaRbRcRdSc.-13$TXCMeOIGiELyR4C6S4$BODYR6R7R8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 3" }
                    extrude(context, id + "FoVoceVn4YbIT3n_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([QvcvxvrbHeXorq_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(lookup('cavityHeight')), 'expression' : "#cavityHeight" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([sQRKVAXUHDzGmE_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FoVoceVn4YbIT3n_1(id));
        features.FScO1z7b2V7WJ07_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FScO1z7b2V7WJ07_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "earwireHole", "lengthValue" : { 'value' : try(lookup('wallThickness')), 'expression' : "#wallThickness" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(lookup('wallThickness')), 'expression' : "#wallThickness" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FScO1z7b2V7WJ07_1(id));
        features.FaeJW4pxfedMVHi_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FaeJW4pxfedMVHi_1", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "earwireWallThickness", "lengthValue" : { 'value' : try(lookup('wallThickness')), 'expression' : "#wallThickness" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(lookup('wallThickness')), 'expression' : "#wallThickness" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FaeJW4pxfedMVHi_1(id));
        features.F4UZAchOVkctwte_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessF4UZAchOVkctwte_1 = { "9vOktaJe158I" : [-0.0068370839913533404, 0.017516078469962365, 1.0, 1.2246467991473532E-16, 0.005503157247406599, -1.0, -1.1986522125136474, -0.21821264084092046], "YSNwgUuiRTZ9" : [-2.3087669866023784E-19, 0.016, 1.0, -2.721325642378409E-16, 0.0015, -1.0, 0.2182126408409206, 2.923380012748873], "DNvObkQnmMT9" : [0.0068370839913533404, 0.017516078469962365, 1.0, 0.0, 0.005503157247406599, -1.0, -2.923380012748873, -1.9429404410761457], "d28TP1eOLx6E" : [-7.182839392716467E-19, 0.006163082560447822, 0.0, 1.0, -0.006163082560447822, 0.009836917439552178], "1BrsJCJN8Z7T" : [-2.3087669866023784E-19, 0.016, 1.0, 0.0, 5.0E-4, -1.0], "9vOktaJe158I.startSnap0" : [1.9429404410761457], "DNvObkQnmMT9.endSnap0" : [1.1986522125136474], "WRY5pR2hfbbQ" : [1.1986522125136474, -1.9429404410761457], "Scgce9R2WRfP" : [1.9429404410761457, -1.1986522125136476], "NWOZR69aSp6w" : [-0.21821264084092046, 2.9233800127488734], "cwV8Tvxi0Zyq" : [-2.923380012748873, 0.21821264084092046], "IIJH5SZQpjSv0" : [1.9429404410761457], "H8cxb7OMI2l5" : [2.5625241929345752, 2.5625241929345735] };
                    {
                    }
                    var XXTEJEPZNtWVKe_query;
                    XXTEJEPZNtWVKe_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 4" }
                    var sketch = newSketch(context, id + "F4UZAchOVkctwte_1", { "sketchPlane" : qUnion([XXTEJEPZNtWVKe_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skArc(sketch, "9vOktaJe158I", { "construction" : false, "index" : "1" });
                    skArc(sketch, "YSNwgUuiRTZ9", { "construction" : false, "index" : "2" });
                    skArc(sketch, "DNvObkQnmMT9", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "d28TP1eOLx6E", { "construction" : true, "index" : "1" });
                    skCircle(sketch, "1BrsJCJN8Z7T", { "construction" : false, "index" : "4" });
                    {
                        var QSsecJYknctSjj_query;
                        QSsecJYknctSjj_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4R5R6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "9vOktaJe158I.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "9vOktaJe158I.start", "externalSecond" : qUnion([QSsecJYknctSjj_query]) });
                    }
                    {
                        skConstraint(sketch, "YSNwgUuiRTZ9.startSnap0", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "YSNwgUuiRTZ9.start", "localSecond" : "9vOktaJe158I.end" });
                    }
                    {
                        skConstraint(sketch, "YSNwgUuiRTZ9.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "YSNwgUuiRTZ9.end", "localSecond" : "9vOktaJe158I.end" });
                    }
                    {
                        skConstraint(sketch, "DNvObkQnmMT9.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "DNvObkQnmMT9.start", "localSecond" : "YSNwgUuiRTZ9.start" });
                    }
                    {
                        var vNPJIvkhwnPUIA_query;
                        vNPJIvkhwnPUIA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                        var IDFSBVwIJpXWjb_query;
                        IDFSBVwIJpXWjb_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4R5R6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "DNvObkQnmMT9.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "DNvObkQnmMT9.end", "externalSecond" : qUnion([qCoEdge(vNPJIvkhwnPUIA_query, IDFSBVwIJpXWjb_query)]) });
                    }
                    {
                        var fTcfwhenxaflRb_query;
                        fTcfwhenxaflRb_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                        var vuxSvhZgAlotZQ_query;
                        vuxSvhZgAlotZQ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4R5R6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "WRY5pR2hfbbQ", { "constraintType" : ConstraintType.TANGENT, "index" : "1", "name" : "", "externalFirst" : qUnion([qCoEdge(fTcfwhenxaflRb_query, vuxSvhZgAlotZQ_query)]), "localSecond" : "DNvObkQnmMT9" });
                    }
                    {
                        var DdRWRLcBGuIZXy_query;
                        DdRWRLcBGuIZXy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                        var MmLptyXVQeUnUW_query;
                        MmLptyXVQeUnUW_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4R5R6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "Scgce9R2WRfP", { "constraintType" : ConstraintType.TANGENT, "index" : "2", "name" : "", "externalFirst" : qUnion([qCoEdge(DdRWRLcBGuIZXy_query, MmLptyXVQeUnUW_query)]), "localSecond" : "9vOktaJe158I" });
                    }
                    {
                        skConstraint(sketch, "NWOZR69aSp6w", { "constraintType" : ConstraintType.TANGENT, "index" : "3", "name" : "", "localFirst" : "9vOktaJe158I", "localSecond" : "YSNwgUuiRTZ9" });
                    }
                    {
                        skConstraint(sketch, "cwV8Tvxi0Zyq", { "constraintType" : ConstraintType.TANGENT, "index" : "4", "name" : "", "localFirst" : "DNvObkQnmMT9", "localSecond" : "YSNwgUuiRTZ9" });
                    }
                    {
                        var jyWYJNwlbZKFSM_query;
                        jyWYJNwlbZKFSM_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "d28TP1eOLx6E.startSnap0", { "constraintType" : ConstraintType.VERTICAL, "index" : "1", "name" : "", "localFirst" : "d28TP1eOLx6E.start", "externalSecond" : qUnion([jyWYJNwlbZKFSM_query]) });
                    }
                    {
                        skConstraint(sketch, "d28TP1eOLx6E.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "d28TP1eOLx6E.end", "localSecond" : "YSNwgUuiRTZ9.center" });
                    }
                    {
                        skConstraint(sketch, "psXz3x9R9ChX", { "constraintType" : ConstraintType.VERTICAL, "index" : "2", "name" : "", "localFirst" : "d28TP1eOLx6E" });
                    }
                    {
                        skConstraint(sketch, "cBDlWz7m3DFT", { "constraintType" : ConstraintType.EQUAL, "index" : "1", "name" : "", "localFirst" : "DNvObkQnmMT9", "localSecond" : "9vOktaJe158I" });
                    }
                    {
                        var AAZnotFoggShab_query;
                        AAZnotFoggShab_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_FACE",id);
                        var bdDstnUVguccMk_query;
                        bdDstnUVguccMk_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4R5R6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "IIJH5SZQpjSv0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "9vOktaJe158I.start", "externalSecond" : qUnion([qCoEdge(AAZnotFoggShab_query, bdDstnUVguccMk_query)]) });
                    }
                    {
                        skConstraint(sketch, "1BrsJCJN8Z7T.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "1BrsJCJN8Z7T.center", "localSecond" : "YSNwgUuiRTZ9.center" });
                    }
                    {
                        skConstraint(sketch, "DbVwYPSQ2OdD", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "1BrsJCJN8Z7T", "length" : { 'value' : try(lookup('earwireHole')), 'expression' : "#earwireHole" }.value, "labelRatio" : 4.057474147735084, "labelAngle" : 0.36462821429101355 * radian });
                    }
                    {
                        skConstraint(sketch, "H8cxb7OMI2l5", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "1BrsJCJN8Z7T", "localSecond" : "YSNwgUuiRTZ9", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('earwireWallThickness')), 'expression' : "#earwireWallThickness" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.5280064379388952, "labelDistance" : 3.717944828436141E-4 * meter });
                    }
                    {
                        var dPXfzBvcVMAfFL_query;
                        dPXfzBvcVMAfFL_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "ErqsKFVzebeb0", { "constraintType" : ConstraintType.VERTICAL, "index" : "3", "name" : "", "localFirst" : "d28TP1eOLx6E.end", "externalSecond" : qUnion([dPXfzBvcVMAfFL_query]) });
                    }
                    {
                        skConstraint(sketch, "5VMMR8SE7mcL", { "constraintType" : ConstraintType.LENGTH, "index" : "1", "name" : "", "localFirst" : "d28TP1eOLx6E", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(16 * millimeter), 'expression' : "16 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.8538781431537937, "labelDistance" : 8.86882131453604E-4 * meter });
                    }
                    {
                        var damVEprJuIMNYq_query;
                        damVEprJuIMNYq_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "TX1VKget4r5q", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "externalFirst" : qUnion([damVEprJuIMNYq_query]), "localSecond" : "d28TP1eOLx6E.start" });
                    }
                    skSetInitialGuess(sketch, initialGuessF4UZAchOVkctwte_1);
                    skSolve(sketch);
                }
            };
        try(features.F4UZAchOVkctwte_1(id));
        features.F7arQo3UY7wrswc_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var JeMkjkyrBUVxph_query;
                    JeMkjkyrBUVxph_query=qCompressed(1.0,"&35c$eJyFkt1y2jAQhV9GvYRB/gF8KWxBTINFVgIKNx5jaUBDsYktoLx9hCkpadPJjcfS7vl296y+DXz0clTVZeJz7CCp62y/1ptjZnRZRJnJCJ44/0bE5aB4Hwk2Zc9stLS/qjDaaFUTnzhhx9LWSKpKn5QcVuW+ucluSZereJAh+n7gHqLRiFrJVtemrC6/8SFQImKW2EB5UFVTOZYDB8WSYI5xu4uG3mxF8i2b73JzNirFZ10pduABer1O1YAk4t+pCJ9SmohYLLlC9U6ZfHtrIJY8R8GJ7Uw2Vtjvx+BDF3rQhyDMbZmWbPeQ3h8qXRjIeQ/FkynEiYha+DYpeM33XQVryEGCstglT86b2VGDWAUPCdixGdiNvgZEyYmtdy/FfiI+AQD2vyTgQVWPw3HSX/XE/wndhtCFznXdYL11EYN4FCfkOY3olCYRTcKldbWs9EYX2c+a4I8lG6/sSloKDR2qebhnyevOY9NNiu/NtDEaAF0o7Yhszeedu9qaqmtussoM/4ACy3kClheL8+JlFswmKS4P9JepjlLZPdjXQabp9dncmwYHXOLcDSH2hAHbGmGPd9GcgqA/Hoa3s9glUuA0FICzv2TStua6j165nvXqUwObCh4akpB+jL0Bn+wDLA==",id);
                    var rcLyydaDaTiZLy_query;
                    rcLyydaDaTiZLy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0C0M5R4R5R6R7R8RaRbRcRdSc.-13$TXCMeOIGiELyR4C6S4$FACER6R7S7$isStartTR8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbS8$CAP_FACE",id);
                    var KzJQlskssMGtXG_query;
                    KzJQlskssMGtXG_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$SVTpQXaYBuhE0C0M5R4R5R6R7R8RaRbRcRdSc.-13$TXCMeOIGiELyR4C6S4$BODYR6R7R8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 4" }
                    extrude(context, id + "F7arQo3UY7wrswc_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([JeMkjkyrBUVxph_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_SURFACE, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([rcLyydaDaTiZLy_query]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([KzJQlskssMGtXG_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F7arQo3UY7wrswc_1(id));
        features.FEVrZ6CACDJgl9t_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFEVrZ6CACDJgl9t_1 = { "Zlt5b2hF883H.0.0" : [0.016324727494272058, -1.9999999999998318E-6, 0.0, -1.0, -0.0038019999999999985, -1.9999999999998292E-6], "Zlt5b2hF883H.0.1" : [0.017516078469962365, 0.0, -1.0, 0.0, 0.001191350975690307, 0.005126465354184659], "Zlt5b2hF883H.0.2" : [0.012389613115777706, -1.9999999999998318E-6, 0.0, 1.0, 1.99999999999983E-6, 0.0038019999999999994], "Zlt5b2hF883H.0.3" : [0.017516078469962365, 0.0038000000000000004, 1.0, 0.0, -0.005126465354184659, -0.001191350975690307], "sNSX9ddJzpff.0" : [0.0175, -1.9999999999998318E-6, 0.0, -0.9999999999999999, -0.003801999999999999, -1.9999999999998297E-6], "iVUR2dXajM7D" : [0.012389613115777706, 0.0020826004617708026, 1.0, 0.0, 0.0020826004617708026, -1.0, -1.5707963267948966, -0.33393535472048674], "hQSC5y1H0ogS" : [0.016324727494272058, 7.173995382291978E-4, 1.0, -1.8369701987210297E-16, 0.0020826004617708026, -1.0, 1.5707963267948968, 2.8076572988693065], "5U6kVhqkM0DX" : [0.016451951515763855, 0.0028000000000000004, 1.0, 0.0, -1.2722402149179662E-4, 0.001048048484236147], "K5qlPMBST6xT" : [0.01691236374713603, -2.541098841762901E-21, 1.0, 0.0, -5.876362528639718E-4, 5.876362528639718E-4], "iVUR2dXajM7D.midSnap0" : [-1.5707963267948966], "NsKQsDbSJOPO" : [1.5707963267948968], "8uymKWFPQSBR" : [-0.33393535472048674, 2.8076572988693065], "60clW0SidMMO" : [-1.5707963267948966] };
                    {
                    }
                    var TJkTLnNbooDscD_query;
                    TJkTLnNbooDscD_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S5.7$RightplaneOpS9$queryTypeS5$DUMMY",id);
                    annotation { "Feature Name" : "Sketch 5" }
                    var sketch = newSketch(context, id + "FEVrZ6CACDJgl9t_1", { "sketchPlane" : qUnion([TJkTLnNbooDscD_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                    skLineSegment(sketch, "Zlt5b2hF883H.0.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "Zlt5b2hF883H.0.1", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "Zlt5b2hF883H.0.2", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "Zlt5b2hF883H.0.3", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "sNSX9ddJzpff.0", { "construction" : false, "index" : "5" });
                    skArc(sketch, "iVUR2dXajM7D", { "construction" : false, "index" : "1" });
                    skArc(sketch, "hQSC5y1H0ogS", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "5U6kVhqkM0DX", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "K5qlPMBST6xT", { "construction" : false, "index" : "7" });
                    {
                        var qraeXECalQRqRB_query;
                        qraeXECalQRqRB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IC0M5R4R5R6R7R8RaRbRcRdSc$YSNwgUuiRTZ9R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$CAP_VERTEX",id);
                        var iFzJxZnhcMsiEQ_query;
                        iFzJxZnhcMsiEQ_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var IZznRsbveyIEsS_query;
                        IZznRsbveyIEsS_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IC0M5R4R5R6R7R8RaRbRcRdSc$YSNwgUuiRTZ9R4R5R6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "Zlt5b2hF883H.0.0.start", "externalVertex" : qUnion([qraeXECalQRqRB_query]), "externalVertexEdge" : qUnion([qCoEdge(iFzJxZnhcMsiEQ_query, IZznRsbveyIEsS_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var olSdqulnbwSDRB_query;
                        olSdqulnbwSDRB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IC0M5R4R5R6R7R8RaRbRcRdSc$YSNwgUuiRTZ9R4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$CAP_VERTEX",id);
                        var SJwPkjPOMsEvxF_query;
                        SJwPkjPOMsEvxF_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var vCHcjvyTcTwvds_query;
                        vCHcjvyTcTwvds_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IC0M5R4R5R6R7R8RaRbRcRdSc$YSNwgUuiRTZ9R4R5R6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "Zlt5b2hF883H.0.0.end", "externalVertex" : qUnion([olSdqulnbwSDRB_query]), "externalVertexEdge" : qUnion([qCoEdge(SJwPkjPOMsEvxF_query, vCHcjvyTcTwvds_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var RmKxVOCfnQsTFG_query;
                        RmKxVOCfnQsTFG_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var xoMWWuJYUPwBsB_query;
                        xoMWWuJYUPwBsB_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IC0M5R4R5R6R7R8RaRbRcRdSc$YSNwgUuiRTZ9R4R5R6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_EDGE",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Zlt5b2hF883H.0.0", "externalSecond" : qUnion([qCoEdge(RmKxVOCfnQsTFG_query, xoMWWuJYUPwBsB_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Zlt5b2hF883H.0.1.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "Zlt5b2hF883H.0.0.end", "localSecond" : "Zlt5b2hF883H.0.1.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var BydqSLbWyrYXuD_query;
                        BydqSLbWyrYXuD_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0C0M5R4R5R6R7R8CbA1S11.-d$F4UZAchOVkctwte_1RbRcRdSc$9vOktaJe158IR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$CAP_VERTEX",id);
                        var qDOEJcxrHPHuSf_query;
                        qDOEJcxrHPHuSf_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var uGgVwvmBhaUioU_query;
                        uGgVwvmBhaUioU_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4R5R6R7S7$isStartFR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.1.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "Zlt5b2hF883H.0.1.end", "externalVertex" : qUnion([BydqSLbWyrYXuD_query]), "externalVertexEdge" : qUnion([qCoEdge(qDOEJcxrHPHuSf_query, uGgVwvmBhaUioU_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var HwgGIUhSccOPte_query;
                        HwgGIUhSccOPte_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var XYVaEWNHOmdUnz_query;
                        XYVaEWNHOmdUnz_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4R5R6R7S7$isStartFR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.1.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Zlt5b2hF883H.0.1", "externalSecond" : qUnion([qCoEdge(HwgGIUhSccOPte_query, XYVaEWNHOmdUnz_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Zlt5b2hF883H.0.2.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "Zlt5b2hF883H.0.1.end", "localSecond" : "Zlt5b2hF883H.0.2.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var DMepLKYGLnKSrk_query;
                        DMepLKYGLnKSrk_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0C0M5R4R5R6R7R8CbA1S11.-d$F4UZAchOVkctwte_1RbRcRdSc$9vOktaJe158IR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$CAP_VERTEX",id);
                        var CQWfhABbKKzqrW_query;
                        CQWfhABbKKzqrW_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var KeGpDMITFaWbAW_query;
                        KeGpDMITFaWbAW_query=qCompressed(1.0,"&2ca$eJyVkEFz2jAQhf/M9giDhB3bR9sIcBvbIJlQcvEIWwEFsECIOPz7CDzTtOn00JOkXb33vt1vkQvzi9DX1GVrqIWWb6Iea3UIcTxIXTroToYw1PLMD2u5uXAjVTPihocoxX93iutRMDSEnCaTJAsfyxGZkWxEsnjFAlBabmTD9+cQ3Y05iMZIc72pIg7k14M5QEYTYqm28myU7oo+xJSERZJntqGOQt8jkzrCkNQhYgj1H2D88jp9bZt6TzMfnVbloJVa5EebfrqNejeqgf0gRTwtSVYkxYoJOO+EqbYdQFKzqo+g+BmnIk8mkjxeB9SNPQs1DmNCPerTIK66wADGU3EyXI0meu28P4flQB3Ju9GXWtDKTsiWZFaUN+F9p+i2N4rpkDrdEqhLH/607AkYYyJZfMiz087JZ5sS0YrWVFiuHnIgomQpJC74mj1ZOXK+6JFvDaY0r5plu5wvgkV6N0De18899NL37AhrpfaCN+oYdRcL7kJK6OS/mJ3Fc1ht86ddZVojPpkheMt3hn8XyPWTf/F6XM/VcLHyWn1uq0/e33N62O/3sBVgDBYxgCQrCGUkLj4AowbbHQ==",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.2.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "Zlt5b2hF883H.0.2.end", "externalVertex" : qUnion([DMepLKYGLnKSrk_query]), "externalVertexEdge" : qUnion([qCoEdge(CQWfhABbKKzqrW_query, KeGpDMITFaWbAW_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var HMRQYkjjcgMxbp_query;
                        HMRQYkjjcgMxbp_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var zFYEEHJlZCHwEn_query;
                        zFYEEHJlZCHwEn_query=qCompressed(1.0,"&2ca$eJyVkEFz2jAQhf/M9giDhB3bR9sIcBvbIJlQcvEIWwEFsECIOPz7CDzTtOn00JOkXb33vt1vkQvzi9DX1GVrqIWWb6Iea3UIcTxIXTroToYw1PLMD2u5uXAjVTPihocoxX93iutRMDSEnCaTJAsfyxGZkWxEsnjFAlBabmTD9+cQ3Y05iMZIc72pIg7k14M5QEYTYqm28myU7oo+xJSERZJntqGOQt8jkzrCkNQhYgj1H2D88jp9bZt6TzMfnVbloJVa5EebfrqNejeqgf0gRTwtSVYkxYoJOO+EqbYdQFKzqo+g+BmnIk8mkjxeB9SNPQs1DmNCPerTIK66wADGU3EyXI0meu28P4flQB3Ju9GXWtDKTsiWZFaUN+F9p+i2N4rpkDrdEqhLH/607AkYYyJZfMiz087JZ5sS0YrWVFiuHnIgomQpJC74mj1ZOXK+6JFvDaY0r5plu5wvgkV6N0De18899NL37AhrpfaCN+oYdRcL7kJK6OS/mJ3Fc1ht86ddZVojPpkheMt3hn8XyPWTf/F6XM/VcLHyWn1uq0/e33N62O/3sBVgDBYxgCQrCGUkLj4AowbbHQ==",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.2.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Zlt5b2hF883H.0.2", "externalSecond" : qUnion([qCoEdge(HMRQYkjjcgMxbp_query, zFYEEHJlZCHwEn_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Zlt5b2hF883H.0.3.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "Zlt5b2hF883H.0.2.end", "localSecond" : "Zlt5b2hF883H.0.3.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Zlt5b2hF883H.0.3.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "Zlt5b2hF883H.0.0.start", "localSecond" : "Zlt5b2hF883H.0.3.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var BsMfrvJKddibPj_query;
                        BsMfrvJKddibPj_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        var ddejoLEBsWPLRB_query;
                        ddejoLEBsWPLRB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$9vOktaJe158IR4R5R6R7S7$isStartTR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "Zlt5b2hF883H.0.3.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Zlt5b2hF883H.0.3", "externalSecond" : qUnion([qCoEdge(BsMfrvJKddibPj_query, ddejoLEBsWPLRB_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var VuJnGUnVnHRksj_query;
                        VuJnGUnVnHRksj_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$YSNwgUuiRTZ9R4C6S4$FACER6R7R8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbSa$SWEPT_FACE",id);
                        skConstraint(sketch, "sNSX9ddJzpff.0.silh", { "constraintType" : ConstraintType.SILHOUETTED, "index" : "1", "name" : "", "silhouetteType" : SketchSilhouetteDisambiguation.ANTI_ALIGNED, "localCurve" : "sNSX9ddJzpff.0", "externalFace" : qUnion([VuJnGUnVnHRksj_query]) });
                    }
                    {
                        skConstraint(sketch, "iVUR2dXajM7D.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "iVUR2dXajM7D.start", "localSecond" : "Zlt5b2hF883H.0.1.end" });
                    }
                    {
                        skConstraint(sketch, "iVUR2dXajM7D.midSnap0", { "constraintType" : ConstraintType.TANGENT, "index" : "1", "name" : "", "localFirst" : "iVUR2dXajM7D", "localSecond" : "Zlt5b2hF883H.0.1" });
                    }
                    {
                        skConstraint(sketch, "hQSC5y1H0ogS.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "hQSC5y1H0ogS.end", "localSecond" : "iVUR2dXajM7D.end" });
                    }
                    {
                        skConstraint(sketch, "5U6kVhqkM0DX.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "5U6kVhqkM0DX.start", "localSecond" : "hQSC5y1H0ogS.start" });
                    }
                    {
                        skConstraint(sketch, "5U6kVhqkM0DX.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "5U6kVhqkM0DX.end", "localSecond" : "sNSX9ddJzpff.0" });
                    }
                    {
                        skConstraint(sketch, "5U6kVhqkM0DX.endSnap1", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "5U6kVhqkM0DX", "localSecond" : "sNSX9ddJzpff.0" });
                    }
                    {
                        skConstraint(sketch, "NsKQsDbSJOPO", { "constraintType" : ConstraintType.TANGENT, "index" : "2", "name" : "", "localFirst" : "5U6kVhqkM0DX", "localSecond" : "hQSC5y1H0ogS" });
                    }
                    {
                        skConstraint(sketch, "8uymKWFPQSBR", { "constraintType" : ConstraintType.TANGENT, "index" : "3", "name" : "", "localFirst" : "iVUR2dXajM7D", "localSecond" : "hQSC5y1H0ogS" });
                    }
                    {
                        var WfXrKYxuPSyrPs_query;
                        WfXrKYxuPSyrPs_query=qCompressed(1.0,"&21b$eJxlUFtzojAU/jOnjzqGQtVHLgGZLWBPaF37wgSS2rRKMOJa//0GmdmZdt/O7budu8CDp7M018xjNQhp1B8pYqMPvhPO7Iw4INSJH2q1O/Ne6TbiPfdJ5vy/Ka+dZOQeCkyTNPcfq4iuaR7RPNyyJWijdqrl+5NPbsQcZNur/jqgAg70X8NcoFFCrZt3deq1GYcLCJH6ZVrkdqE7aW6SqQgcSIVPGCHTB4jfPlYfl1bsMV+Q47aaXZSRRWfVj0PEG5EA9ouW4aqieZmWWybh9Cn75n00kArWTAmUv8NMFmmi6ON1hl44t6ZiP6Q4xwUuw2YUXEK8ksee6ygxtfv16lcz3dGv3pyFxMYmZBu6LqsBOERGMvwNHbxHd3wCevjwnXIiIXaoYuGhyI+fbrHeVQQbFCitrwlxIUC6kcopec1eLJy4P/BkYQlWWDTt5rJ5el4+ZzcCMv95PCFv07mNUGu9l7zVXTAW1rgHGcWE/gWq4apW",id);
                        var lclXpbrLmGjSPU_query;
                        lclXpbrLmGjSPU_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FfjHjwndlRN81qY_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$TXCMeOIGiELy0R4R5R6R7S7$isStartTR8CbA1S11.9$FHeqtaoDGrb4xZA_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "60clW0SidMMO", { "constraintType" : ConstraintType.TANGENT, "index" : "4", "name" : "", "externalFirst" : qUnion([qCoEdge(WfXrKYxuPSyrPs_query, lclXpbrLmGjSPU_query)]), "localSecond" : "iVUR2dXajM7D" });
                    }
                    {
                        var TMBXuwlKxHwtcU_query;
                        TMBXuwlKxHwtcU_query=qCompressed(1.0,"&299$eJx9kF+TmjAUxb9M+riOQRB45E9wsQX0BtbRFyZARjOswIYo9dsXZGa3nU77luT+7jkn55troP2Ny0dk0AJVXIo7rwLZXh3NW0ZrijVUiZ5dC3G+MSXaxmeKOTjS/p6kj45TvEIJhJswdn7kPtmR2Cexd6Q2aqU4i4a99w4ehQ3KEG+UUI9py2WIfF6ojoi/IWOai+hVK+dHC3lAnDRM4nHQdlw+LcPK1VBYOZhivFijQCOCetck/qj1ZHfO8SAkT7rR/WP64lOoQvQ7Sb3XnMRpmB4pR33NVXmZA4QVLRcYuUAOXGgpK+jbEgzPHEMFjkfABIuaSPRUMakCsL1y9rZH71dIyuYwHPaZnUU5bjvyU8lbxaGc0ju7fFKYSgU8FQgarEB3DMDLqRAwYD3Jf2m+cBTo2ckpL8lbXapB8RxDCRVwWiL7ntSKbTk2rPDPdcDFJ3Wk8XDObgLSk/1vyo/vSVHvm2uU/ofCruy33ja2TmY6Elh/IthIf0uMxx5MJvftKjuag+yH8hkZW18LM/yiaQtzbK1o23fOmrZz58PYlYEiAhvyCzAx0MA=",id);
                        var JCmCGGhGAUTOLQ_query;
                        JCmCGGhGAUTOLQ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$YSNwgUuiRTZ9R4R5R6R7S7$isStartTR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "UGARJ3ELKKig", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "externalFirst" : qUnion([qCoEdge(TMBXuwlKxHwtcU_query, JCmCGGhGAUTOLQ_query)]), "localSecond" : "5U6kVhqkM0DX", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('earwireWallThickness')), 'expression' : "#earwireWallThickness" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.4941142496758418, "labelDistance" : -0.0016481426563101677 * meter });
                    }
                    {
                        skConstraint(sketch, "K5qlPMBST6xT.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "K5qlPMBST6xT.start", "localSecond" : "Zlt5b2hF883H.0.0.end" });
                    }
                    {
                        skConstraint(sketch, "K5qlPMBST6xT.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "K5qlPMBST6xT.end", "localSecond" : "sNSX9ddJzpff.0.end" });
                    }
                    {
                        skConstraint(sketch, "UaTUrrcBpv530", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "hQSC5y1H0ogS.start", "localSecond" : "Zlt5b2hF883H.0.0" });
                    }
                    {
                        skConstraint(sketch, "57x1dobb9XbF", { "constraintType" : ConstraintType.EQUAL, "index" : "1", "name" : "", "localFirst" : "iVUR2dXajM7D", "localSecond" : "hQSC5y1H0ogS" });
                    }
                    skSetInitialGuess(sketch, initialGuessFEVrZ6CACDJgl9t_1);
                    skSolve(sketch);
                }
            };
        try(features.FEVrZ6CACDJgl9t_1(id));
        features.F23BsV4BOmGOtaA_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var TSXjfEiBjRcRBs_query;
                    TSXjfEiBjRcRBs_query=qCompressed(1.0,"&28a$eJyNkFtz2jAQhf/M9hGPV/gCj0YWwW2Nk5XKJHnJGEsFtQFTo7Tjfx/ZpJ30On1b7bd79hy9WcRw82S6vowlMtD2XB+2dvdUO9se89rVGZbsd6L6k5EzUNV19b66uvOlOTrrrDlnUcZ4WCZyC9p09qvRy649+E4s68tQPywvahA/HjICkV8Jv7K3Z9d2/Ys8J5Gpolp70J5MN14u9IJBoTOUiEECS7Hp7hOe8fzt7nHuHvCb7Ux1knP4MqQahTTId0Lx1YNYq0LdSQPnz8Y1+4uBQssmwGCCEdw/unjL9svZbLoKKRyiExKjacbGUDH5cIThWMaUUEozmtOWGtJkZAP7G8njHldhu5MU81QmsBGkxO1lkjfe9kQHKdjDqbNHR403WqyVICm4yif4P2cmOB3cBgjoKUYvGBPPMc3x1crQkykU5TX5K4Tz7/qEzS9jxKJX/K8J7eYDMX1bfyrT/J8KhOxP/OP4LREsMy5+Zs+d3sIv",id);
                    var aoWKhARhmhUZYy_query;
                    aoWKhARhmhUZYy_query=qCompressed(1.0,"&331$eJx9Utty2jAQ/Rn1EcYrLNs8GlkEJzWQlcqQvGSMpWAPF4Nx2rpfX9lkaJpC36Tds+ey0pcRI49vpmoSJoESXZzS3apYv6V1Ue6jtE5DSOi/HdUcjAyIms1nX2d3T/Zo9nVRF+YUspByJ/HkimhTFd+NHlflzlaYTM+gph0epURcLtIlIroTdiQvTnVZNe/0HEWo4tnUNsqDqTrlWI8oiXUIEqDvkbFYVM8eD3l0v94O6xf4UVRmdpBDcmxTdUSayAeh+ORFTFWsnqQhp42ps/xsINYy60O/By553tZsRfNxEAwmDjptdASkOAhpF4qhG9qK0x0ZeuhjgENcYYYajcxI/ig5a2DilGuJjPvSIwuBSizPSJ5Z2z3d90mxO1TFvsbMGo2nSqAUXEU9uMgMbsv0YNC67QOBm0Ye2HE7T0ZSeT+VBYD7jgDPQsCP4MNUW5M+iZM5WitILyZusXe7Ok3lcqj1/a/D6+snMqQewvD8DdBFoJ9XiRB8kGnv9GYS9s3bLPLjJnGi5ZUkVuiK+h9ypP9x1/bBXJ3vXs8l45CLv3u/AQc18Ds=",id);
                    annotation { "Feature Name" : "Extrude 5" }
                    extrude(context, id + "F23BsV4BOmGOtaA_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([TSXjfEiBjRcRBs_query, aoWKhARhmhUZYy_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.THROUGH_ALL, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : true, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : true, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F23BsV4BOmGOtaA_1(id));
        features.F1z9qCAeqRJsY10_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var uSbSminaaXhWws_query;
                    uSbSminaaXhWws_query=qCompressed(1.0,"&231$eJxlkFtz2jAQhf+M+ghjOeb26IsMnhYbVkooffHIlgpKwDKyKOHfR8YznSZ9k3bnfOec/RZN0PYqzX09oRUS0qg/UqRGn0M/9twM+0iojp8rdbhyq3STcMtDvPb/37B7Kyl+QgVkyywPf5QJ2ZA8IXm8pwukjTqohp+6ED/AHMnGKnvvVRFH5O+HBogkS+LSHFVntRmGcxQDCVlW5G6hW2kelpmIfJSJEFOMx1OU/n5dvd4acYJ8ji/70rspI4vWuV/6ig+QQPQ7YfGqJDnL2J5K1L1JWx+HAJmg9Rgj+sLa7U++j65H4sEknrlQaRgTmMEcFnE9GC5QupIXy3WyNFXw/issPd2Sd2uuQkLtGtId2bCyF7rKU8D93cCHJwiGI8AEpp+RI4lSnygan4v88hYUm0OJoQYB0uUa4QBFQHZS+YxX9MXJcdDr6QypjlpuLPsHheeOtYKibna33fZ58bzuWf0lw80j1Bf7ke+NZ65UpfVJ8ka30fBwmgXKckaAkph9ABgSsZw=",id);
                    var chAFDAXOEdyBnM_query;
                    chAFDAXOEdyBnM_query=qCompressed(1.0,"&22d$eJxlkEFzmzAQhf+MeozHksEORyFETBuDs5Lt+sQIUB01NiICN/W/rzAz7Ux602rnvfe9/RKH6OWq3W0Tigo12plfukmdvVDC5pulwAQ1pleXypyuajC2TdSgKN6Q/zfy1mmBF6iA7CnL6XOZ8C3PE56zo4iQdeZkWnXuKfbGoVBIt4MZbqMqVoj/HUSAePLEPc2r6Qfrps9HxIBTmRW5X9hOu3tk1sQEZQ3FAuPZEqWEG8EuRf7+FhTbU4k/jNNF59Pfx4p3owaJb1yydclzmcmj0Kh/00P9OgFkjahnGMXAD9oQqSqxn0PIVh4qpYzDCh7FCpleDMoNEiJWT9mRz15DUbeHj8PLLtptSmw7/ntw10ZDPdLTbTk6jN0BjwcEAgsIpmtACMvR+5/hg0bpM53rRF8l/Up6973EUEMDWtRoTefFT3tOyY4ZL8XBJy32OHZva71vg2OVyUU7iv3JxYFv5Z3jU+ID/jFb+RaVtWetWtvF08OrIpTlkoPgTP4BfdKwDw==",id);
                    annotation { "Feature Name" : "Fillet 2" }
                    fillet(context, id + "F1z9qCAeqRJsY10_1", { "filletType" : FilletType.EDGE, "entities" : qUnion([uSbSminaaXhWws_query, chAFDAXOEdyBnM_query]), "side1Face" : qUnion([]), "side2Face" : qUnion([]), "centerFaces" : qUnion([]), "tangentPropagation" : true, "blendControlType" : BlendControlType.RADIUS, "crossSection" : FilletCrossSection.CIRCULAR, "radius" : { 'value' : try(1 * millimeter), 'expression' : "1 mm" }.value, "nonCircularRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "width" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "rho" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "magnitude" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "defaultsChanged" : true, "isAsymmetric" : false, "otherRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipAsymmetric" : false, "isPartial" : false, "startPartialType" : EndTypePartialFillet.PERCENTAGE, "startPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "startPartialEntity" : qUnion([]), "partialFirstEdgeTotalParameter" : { 'value' : try(0.01), 'expression' : "0.01" }.value, "partialOppositeParameter" : true, "useTrimmedFirstBound" : false, "secondBound" : false, "endPartialType" : EndTypePartialFillet.PERCENTAGE, "endPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endPartialEntity" : qUnion([]), "useTrimmedSecondBound" : false, "partialSecondEdgeTotalParameter" : { 'value' : try(0.99), 'expression' : "0.99" }.value, "isVariable" : false, "vertexSettings" : [], "pointOnEdgeSettings" : [], "smoothTransition" : false, "allowEdgeOverflow" : true, "keepEdges" : qUnion([]), "smoothCorners" : false, "smoothCornerExceptions" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F1z9qCAeqRJsY10_1(id));
        features.FidL1jIG3DZy9xt_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var VUiCFLggHTksif_query;
                    VUiCFLggHTksif_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F2EiSCmONqk4OPg_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$BREWei2TabSV0R4R5R6R7S7$isStartFR8CbA1S11.9$F2HROcnWwWQU9UM_1opExtrudeRbS8$CAP_EDGE",id);
                    var rPUXhitDHHufAX_query;
                    rPUXhitDHHufAX_query=qCompressed(1.0,"&217$eJxlkVFz6iAQhf8MfWynxMSYR0KIjW2TCtQ7+pJBYJSpSkqw1n9fYmbuzO19g905e76ze5cnYHnW7vqasC1Q2pkvrUpnjyjCj6EGI6BML45bszsLb+ypEF4g+Br93+HXTjM4AQ2t5lWNXtqCvJG6IDVeswxYZ3bmJA49grfBAuiTN/46qHIByN8PiwEp5iTQ7E3vrRuLM4ApQbxq6tCwnXY3y0rlEagUggzChyko4/cNkvtm9SH9xesWXozTTRfcP4eIt0EKsGfC8VNLal7xNdOg/9Be7keASjEJYO76BV7Us03KaYLTQFQiTGhKZzTDcnTLQJkKt7ST93V6cf1FttB25Nu7s9JUhnjsD3nj7SAc8lI4LI1GdELjcQM0odN/R95rUJKV20wxwsVid8h8C6mkiuoAtV8ynFzh06PdsSCF8S8tDPGjSd6v4rw5zptwpJsYpr987qF8SAP91tqDFifb5eMjMGegqjmhjGD+AyonqWQ=",id);
                    var EuEliwNWurHpAy_query;
                    EuEliwNWurHpAy_query=qCompressed(1.0,"&217$eJxlkd1y2yAQhV+GXiYTZMmKLhFCjtpaSgC7sW80GBib8Q8KwlX99kHWTGea3sHunD3f2f2WJ+Dtqt1tmbAdUNqZ31qVzp5RhJ9CDUZAmV6cd2Z/Fd7YSyG8QHAZ/d/ht04zOAMNrRZVjX62BXkldUFqvGEZsM7szUWcegTvgwXQF2/8bVTlApC/HxYDUixIoDmY3ls3FZ8BpgTxqqlDw3ba3S0rlUegUggyCB/noIxXWyQPzfoo/eB1CwfjdNMF948x4n2QAuwH4filJTWv+IZp0B+1l4cJoFJMgg2rh/3qaijfZjTBaSAqESY0pc80w3Jyy0CZCvdmZ6tNOrh+kC20Hfnj3VVpKkM89ou88nYUjnkpHJdGIzqj8bQBmtD5vyMfNCjJ2m3nGOHi+/6U+RZSSRXVASpZzY/rw8dx+VS8BymMv2hhiB/N8n4d58150YQj3cUw/eLzAOVjGuh31p60uNgunx6BOQNVzQllBPNP2PaqHQ==",id);
                    var xCHGptkUxIQefa_query;
                    xCHGptkUxIQefa_query=qCompressed(1.0,"&217$eJxlkd1y2yAQhV+GXiYTZMmyLhFCrtxaSgA7sW80GBib8Q8KwnX99kXWTGea3sHunD3f2f2WJ+Dtqt19mbAdUNqZX1qVzp5RhF9CDUZAmV6cd2Z/Fd7YSyG8QHAZ/d/h904zOAENreZVjX62BXkldUFqvGEZsM7szUWcegQfgwXQF2/8fVDlApC/HxYDUsxJoDmY3ls3FmcAU4J41dShYTvtHpaVyiNQKQQZhM9TUMarLZKHZn2U/uZ1C2/G6aYL7p9DxMcgBdgPwvH3ltS84humQX/UXh5GgEoxCWDu+gVe1LNtymmC00BUIkxoSmc0w3J0y0CZCvdmJ6tNenP9TbbQduS3d1elqQzx2Dt55e0gHPJSOCyNRnRC43EDNKHTf0c+aVCStdtOMcLFYn/KfAuppIrqAJWspsf14fO4fCk+ghTGX7QwxI8meb+O8+Y8b8KRHmKYfvF5gvI5DfQ7a09aXGyXj4/AnIGq5oQygvkfMCmpcw==",id);
                    var dpHQpBTJYrckhR_query;
                    dpHQpBTJYrckhR_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F4UZAchOVkctwte_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$1BrsJCJN8Z7TR4R5R6R7S7$isStartTR8CbA1S11.9$F7arQo3UY7wrswc_1opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Fillet 1" }
                    fillet(context, id + "FidL1jIG3DZy9xt_1", { "filletType" : FilletType.EDGE, "entities" : qUnion([VUiCFLggHTksif_query, rPUXhitDHHufAX_query, EuEliwNWurHpAy_query, xCHGptkUxIQefa_query, dpHQpBTJYrckhR_query]), "side1Face" : qUnion([]), "side2Face" : qUnion([]), "centerFaces" : qUnion([]), "tangentPropagation" : true, "blendControlType" : BlendControlType.RADIUS, "crossSection" : FilletCrossSection.CIRCULAR, "radius" : { 'value' : try(0.5 * millimeter), 'expression' : "0.5 mm" }.value, "nonCircularRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "width" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "rho" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "magnitude" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "defaultsChanged" : true, "isAsymmetric" : false, "otherRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipAsymmetric" : false, "isPartial" : false, "startPartialType" : EndTypePartialFillet.PERCENTAGE, "startPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "startPartialEntity" : qUnion([]), "partialFirstEdgeTotalParameter" : { 'value' : try(0.01), 'expression' : "0.01" }.value, "partialOppositeParameter" : true, "useTrimmedFirstBound" : false, "secondBound" : false, "endPartialType" : EndTypePartialFillet.PERCENTAGE, "endPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endPartialEntity" : qUnion([]), "useTrimmedSecondBound" : false, "partialSecondEdgeTotalParameter" : { 'value' : try(0.99), 'expression' : "0.99" }.value, "isVariable" : false, "vertexSettings" : [], "pointOnEdgeSettings" : [], "smoothTransition" : false, "allowEdgeOverflow" : true, "keepEdges" : qUnion([]), "smoothCorners" : false, "smoothCornerExceptions" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FidL1jIG3DZy9xt_1(id));
        return context;
    }, millimeter, {});
