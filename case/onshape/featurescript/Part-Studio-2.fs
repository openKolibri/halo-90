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
        features.FSLUVtYpo87hA7t_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "###name = #value" }
                    assignVariable(context, id + "FSLUVtYpo87hA7t_0", { "initEntities" : qUnion([]), "mode" : VariableMode.ASSIGNED, "variableType" : VariableType.LENGTH, "measurementMode" : VariableMeasurementMode.DISTANCE, "name" : "clearence", "lengthValue" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "angleValue" : { 'value' : try(0 * degree), 'expression' : "0 deg" }.value, "numberValue" : { 'value' : try(0), 'expression' : "0" }.value, "anyValue" : { 'value' : try(0), 'expression' : "0" }.value, "value" : { 'value' : try(0.2 * millimeter), 'expression' : "0.2 mm" }.value, "csv" : {} as TableData, "rowAccessType" : AccessType.INDEX, "rowIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowValue" : "", "rowRegexp" : false, "rowMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "rowResult" : ResultType.SINGLE, "rowLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnAccessType" : AccessType.INDEX, "columnIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnValue" : "", "columnRegexp" : false, "columnMinIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnMaxIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "columnResult" : ResultType.SINGLE, "columnLabelIndex" : { 'value' : try(roundWithinTolerance(0)), 'expression' : "0" }.value, "useConversionFactor" : false, "conversionFactor" : { 'value' : try(0), 'expression' : "0" }.value, "entityCouple" : qUnion([]), "minmax" : VariableMinMaxSelection.MINIMUM, "extendEntities" : false, "measureFromAxis" : false, "distance" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "xOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "yOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "zOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "componentSelector" : AxisWithCustom.DISTANCE, "customDirection" : qUnion([]), "customOffset" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "lengthEntities" : qUnion([]), "radius" : false, "diameterEntity" : qUnion([]), "description" : "", "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FSLUVtYpo87hA7t_0(id));
        features.FDCbqaVfOy3VQEA_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFDCbqaVfOy3VQEA_0 = { "aedAe4hmIP50.0" : [-0.010672287184619, 0.004610555527856, 0.7071067811865476, 0.7071067811865476, 0.0, 0.0042155808821116355], "RVEh0MATs8jM.0" : [0.01067228718461, 0.004610555527856, -0.7071067811865476, 0.7071067811865476, 0.0, 0.004215580882105264], "9Ve2OsL6px2k.0" : [0.01041817852473, -0.00505, -0.7966985417342308, -0.6043768969761749, 0.0, 0.003656189050297741], "LOHXosQ9wM2U.0" : [-2.204364230312392E-19, -0.020898296913423004, -1.0, 0.0, 0.015, -1.0, -2.0167379089373534, -1.1248547446524384], "YfGQc0uZ842Z.0" : [0.006900921143079, -0.006463017651247, -1.0, 0.0, 0.001, -1.0, 1.1248547446528632, 2.2197798555934534], "PiwbOsBLsN0S.0" : [-0.006900921143079, -0.006463017651247, -1.0, 0.0, 0.001, -1.0, 0.9218127979963381, 2.0167379089369337], "2jz3JWEBS8fE.0" : [-0.010418178524738, -0.00505, 0.7966985417342308, -0.6043768969761749, 1.9062650593841514E-18, 0.0036561890503041144], "Xx068JM49ufM" : [-2.2473342631272933E-15, 0.007591421356237507, 1.0, 6.12323399573802E-17, -0.007691421356235247, 0.007691421356235247], "bs3HvflBcTKR" : [0.01067228718461, -7.821256195503137E-5, 0.0, -1.0, -0.004688768089811031, 0.004779020167480185], "f1rBduPdpMEA" : [0.010566961321810885, -0.0049371331118198795, -0.7966985417342308, -0.604376896976175, -1.32202906471807E-4, 1.8674917711913966E-4], "xNNzhSsJxZdK" : [-0.010672287184619, 6.63736379395161E-5, 0.0, -1.0, -0.004544181889916484, 0.004923606367373978], "9gryt2z4X3ly" : [-0.010636580472415403, -0.004884319903305591, 0.7966985417342309, -0.604376896976175, -4.4818347634816526E-5, 2.7413373595738333E-4], "vszMJdvPHes8.0" : [0.011096551253321929, 0.005034819596567929, -0.7071067811865476, 0.7071067811865476, -2.485281374238554E-4, 0.004464109019535497], "vszMJdvPHes8.1" : [0.01127228718461, -7.821256195503131E-5, 1.2246467991473532E-16, -1.0, -0.0049372962272348905, 0.0050769670688233055], "vszMJdvPHes8.2" : [0.010929587459996592, -0.005415152236860418, -0.7966985417342309, -0.6043768969761749, -4.3014980781492195E-4, 1.8674917711914102E-4], "vszMJdvPHes8.3" : [0.010780804662915705, -0.005528019125040538, -0.796698541734231, -0.6043768969761749, 0.0, 0.003656189050298536], "vszMJdvPHes8.4" : [0.006900921143079, -0.006463017651247, -0.43130757144207477, -0.9022049538861664, 0.0016000000000000007, -1.0, -3.9885087420308137E-13, 1.0949251109397962], "vszMJdvPHes8.5" : [-2.204364230312392E-19, -0.020898296913423004, 0.43130757144245674, 0.9022049538859838, 0.0144, -1.0, 2.4454782334950804E-14, 0.891883164284889], "vszMJdvPHes8.6" : [-0.006900921143079, -0.006463017651247, -0.604376896976809, -0.79669854173375, 0.0016000000000000007, -1.0, 7.9546558142526E-13, 1.0949251109409908], "vszMJdvPHes8.7" : [-0.010780804662923705, -0.005528019125040538, 0.796698541734231, -0.6043768969761749, 0.0, 0.0036561890503049093], "vszMJdvPHes8.8" : [-0.010999206610601109, -0.005362339028346129, 0.796698541734231, -0.6043768969761749, -3.4276524897793585E-4, 2.7413373595738284E-4], "vszMJdvPHes8.9" : [-0.011272287184619001, 6.637363793951603E-5, 1.2246467991473532E-16, -1.0, -0.00479271002734034, 0.005221553268717095], "vszMJdvPHes8.10" : [-0.011096551253330929, 0.005034819596567929, 0.7071067811865476, 0.7071067811865476, -2.485281374238591E-4, 0.004464109019535496], "vszMJdvPHes8.11" : [-2.2473710025312676E-15, 0.008191421356237507, 1.0, 6.123233995736766E-17, -0.007939949493659101, 0.007939949493654596], "SXCxasfC5xax" : [0.0, 0.0, 1.0, 0.0, 0.0133, -1.0], "vszMJdvPHes8.9.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.8.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.7.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.6.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.10.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.5.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.4.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.3.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.2.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.1.offset" : [0.0, 0.0, 0.0, 0.0], "vszMJdvPHes8.0.offset" : [0.0, 0.0, 0.0, 0.0] };
                    {
                        features.FtoW3hAXXGSeSsL = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FtoW3hAXXGSeSsL", { "foreignId" : "6a966fba2a63d7f6b7ce524c" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FtoW3hAXXGSeSsL(id));
                        features.F2XyiycEPyyyMgz = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "F2XyiycEPyyyMgz", { "foreignId" : "6a966fba2a63d7f6b7ce5256" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.F2XyiycEPyyyMgz(id));
                        features.FlhwRwCKiyuSFEv = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FlhwRwCKiyuSFEv", { "foreignId" : "6a966fba2a63d7f6b7ce5255" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FlhwRwCKiyuSFEv(id));
                        features.Fe8M0JMhRLKnLLg = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "Fe8M0JMhRLKnLLg", { "foreignId" : "6a966fba2a63d7f6b7ce5251" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.Fe8M0JMhRLKnLLg(id));
                        features.FsXEoJUYR2DxJbZ = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FsXEoJUYR2DxJbZ", { "foreignId" : "6a966fba2a63d7f6b7ce5254" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FsXEoJUYR2DxJbZ(id));
                        features.FK2TnTCyKRKqmrv = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FK2TnTCyKRKqmrv", { "foreignId" : "6a966fba2a63d7f6b7ce5252" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FK2TnTCyKRKqmrv(id));
                        features.FYbs09rlgdz00mn = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FYbs09rlgdz00mn", { "foreignId" : "6a966fba2a63d7f6b7ce5253" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FYbs09rlgdz00mn(id));
                        features.Fug7oQoBvkvUiQa = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "Fug7oQoBvkvUiQa", { "foreignId" : "6a966fba2a63d7f6b7ce5257" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.Fug7oQoBvkvUiQa(id));
                    }
                    var WZBncNziEuhKYA_query;
                    WZBncNziEuhKYA_query = qCreatedBy(id + "FtoW3hAXXGSeSsL", EntityType.FACE);
                    annotation { "Feature Name" : "Sketch 1" }
                    var sketch = newSketch(context, id + "FDCbqaVfOy3VQEA_0", { "sketchPlane" : qUnion([WZBncNziEuhKYA_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "aedAe4hmIP50.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "RVEh0MATs8jM.0", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "9Ve2OsL6px2k.0", { "construction" : false, "index" : "4" });
                    skArc(sketch, "LOHXosQ9wM2U.0", { "construction" : false, "index" : "1" });
                    skArc(sketch, "YfGQc0uZ842Z.0", { "construction" : false, "index" : "2" });
                    skArc(sketch, "PiwbOsBLsN0S.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "2jz3JWEBS8fE.0", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "Xx068JM49ufM", { "construction" : false, "index" : "7" });
                    skLineSegment(sketch, "bs3HvflBcTKR", { "construction" : false, "index" : "8" });
                    skLineSegment(sketch, "f1rBduPdpMEA", { "construction" : false, "index" : "9" });
                    skLineSegment(sketch, "xNNzhSsJxZdK", { "construction" : false, "index" : "10" });
                    skLineSegment(sketch, "9gryt2z4X3ly", { "construction" : false, "index" : "11" });
                    skLineSegment(sketch, "vszMJdvPHes8.0", { "construction" : false, "index" : "12" });
                    skLineSegment(sketch, "vszMJdvPHes8.1", { "construction" : false, "index" : "13" });
                    skLineSegment(sketch, "vszMJdvPHes8.2", { "construction" : false, "index" : "14" });
                    skLineSegment(sketch, "vszMJdvPHes8.3", { "construction" : false, "index" : "15" });
                    skArc(sketch, "vszMJdvPHes8.4", { "construction" : false, "index" : "4" });
                    skArc(sketch, "vszMJdvPHes8.5", { "construction" : false, "index" : "5" });
                    skArc(sketch, "vszMJdvPHes8.6", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "vszMJdvPHes8.7", { "construction" : false, "index" : "16" });
                    skLineSegment(sketch, "vszMJdvPHes8.8", { "construction" : false, "index" : "17" });
                    skLineSegment(sketch, "vszMJdvPHes8.9", { "construction" : false, "index" : "18" });
                    skLineSegment(sketch, "vszMJdvPHes8.10", { "construction" : false, "index" : "19" });
                    skLineSegment(sketch, "vszMJdvPHes8.11", { "construction" : false, "index" : "20" });
                    skCircle(sketch, "SXCxasfC5xax", { "construction" : false, "index" : "7" });
                    {
                        var VYeYRqWuXbvBIj_query;
                        VYeYRqWuXbvBIj_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$F2XyiycEPyyyMgzimportOpS9$queryTypeS6$IMPORT",id);
                        var pvOKmorTyDhxUh_query;
                        pvOKmorTyDhxUh_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F2XyiycEPyyyMgzimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "aedAe4hmIP50.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "aedAe4hmIP50.0.start", "externalVertex" : qUnion([VYeYRqWuXbvBIj_query]), "externalVertexEdge" : qUnion([pvOKmorTyDhxUh_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var KScFoWuRAoemcw_query;
                        KScFoWuRAoemcw_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$F2XyiycEPyyyMgzimportOpS9$queryTypeS6$IMPORT",id);
                        var PXIKxRbASgyqlX_query;
                        PXIKxRbASgyqlX_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F2XyiycEPyyyMgzimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "aedAe4hmIP50.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "aedAe4hmIP50.0.end", "externalVertex" : qUnion([KScFoWuRAoemcw_query]), "externalVertexEdge" : qUnion([PXIKxRbASgyqlX_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var CzHXNtEzdrhMRL_query;
                        CzHXNtEzdrhMRL_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F2XyiycEPyyyMgzimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "aedAe4hmIP50.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "aedAe4hmIP50.0", "externalSecond" : qUnion([CzHXNtEzdrhMRL_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rZTWEpQUQnJbiO_query;
                        rZTWEpQUQnJbiO_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FlhwRwCKiyuSFEvimportOpS9$queryTypeS6$IMPORT",id);
                        var SHtMoEUSNJRtDE_query;
                        SHtMoEUSNJRtDE_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FlhwRwCKiyuSFEvimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "RVEh0MATs8jM.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RVEh0MATs8jM.0.start", "externalVertex" : qUnion([rZTWEpQUQnJbiO_query]), "externalVertexEdge" : qUnion([SHtMoEUSNJRtDE_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var tAacueuPDquKKc_query;
                        tAacueuPDquKKc_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FlhwRwCKiyuSFEvimportOpS9$queryTypeS6$IMPORT",id);
                        var puBJvDttdMHdBn_query;
                        puBJvDttdMHdBn_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FlhwRwCKiyuSFEvimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "RVEh0MATs8jM.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RVEh0MATs8jM.0.end", "externalVertex" : qUnion([tAacueuPDquKKc_query]), "externalVertexEdge" : qUnion([puBJvDttdMHdBn_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var OLLrhNbnTFmBKP_query;
                        OLLrhNbnTFmBKP_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FlhwRwCKiyuSFEvimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "RVEh0MATs8jM.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RVEh0MATs8jM.0", "externalSecond" : qUnion([OLLrhNbnTFmBKP_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var mxefGwoiCTVKFK_query;
                        mxefGwoiCTVKFK_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$Fe8M0JMhRLKnLLgimportOpS9$queryTypeS6$IMPORT",id);
                        var ulqvCNRiTCzpEU_query;
                        ulqvCNRiTCzpEU_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fe8M0JMhRLKnLLgimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "9Ve2OsL6px2k.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "9Ve2OsL6px2k.0.start", "externalVertex" : qUnion([mxefGwoiCTVKFK_query]), "externalVertexEdge" : qUnion([ulqvCNRiTCzpEU_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var iaHaoZDUZIRrLJ_query;
                        iaHaoZDUZIRrLJ_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$Fe8M0JMhRLKnLLgimportOpS9$queryTypeS6$IMPORT",id);
                        var SGZrpCdmGbNNRv_query;
                        SGZrpCdmGbNNRv_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fe8M0JMhRLKnLLgimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "9Ve2OsL6px2k.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "9Ve2OsL6px2k.0.end", "externalVertex" : qUnion([iaHaoZDUZIRrLJ_query]), "externalVertexEdge" : qUnion([SGZrpCdmGbNNRv_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var zLmXoJaLXOpSWr_query;
                        zLmXoJaLXOpSWr_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fe8M0JMhRLKnLLgimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "9Ve2OsL6px2k.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "9Ve2OsL6px2k.0", "externalSecond" : qUnion([zLmXoJaLXOpSWr_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var yLNUbPNWajHkas_query;
                        yLNUbPNWajHkas_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FsXEoJUYR2DxJbZimportOpS9$queryTypeS6$IMPORT",id);
                        var WIREJUzqacOpgX_query;
                        WIREJUzqacOpgX_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FsXEoJUYR2DxJbZimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "LOHXosQ9wM2U.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "LOHXosQ9wM2U.0.start", "externalVertex" : qUnion([yLNUbPNWajHkas_query]), "externalVertexEdge" : qUnion([WIREJUzqacOpgX_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var bAxppcvZrJdSJD_query;
                        bAxppcvZrJdSJD_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FsXEoJUYR2DxJbZimportOpS9$queryTypeS6$IMPORT",id);
                        var CXUsOlikuBGSPr_query;
                        CXUsOlikuBGSPr_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FsXEoJUYR2DxJbZimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "LOHXosQ9wM2U.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "LOHXosQ9wM2U.0.end", "externalVertex" : qUnion([bAxppcvZrJdSJD_query]), "externalVertexEdge" : qUnion([CXUsOlikuBGSPr_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var BNQCPxoYJVwQYZ_query;
                        BNQCPxoYJVwQYZ_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FsXEoJUYR2DxJbZimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "LOHXosQ9wM2U.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "LOHXosQ9wM2U.0", "externalSecond" : qUnion([BNQCPxoYJVwQYZ_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var SXKPhYIPaXIiHq_query;
                        SXKPhYIPaXIiHq_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FK2TnTCyKRKqmrvimportOpS9$queryTypeS6$IMPORT",id);
                        var yBrlJpIUYajwAr_query;
                        yBrlJpIUYajwAr_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FK2TnTCyKRKqmrvimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "YfGQc0uZ842Z.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "YfGQc0uZ842Z.0.start", "externalVertex" : qUnion([SXKPhYIPaXIiHq_query]), "externalVertexEdge" : qUnion([yBrlJpIUYajwAr_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var HRpwvIMcwbijrk_query;
                        HRpwvIMcwbijrk_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FK2TnTCyKRKqmrvimportOpS9$queryTypeS6$IMPORT",id);
                        var xQwMMtldGmMibU_query;
                        xQwMMtldGmMibU_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FK2TnTCyKRKqmrvimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "YfGQc0uZ842Z.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "17", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "YfGQc0uZ842Z.0.end", "externalVertex" : qUnion([HRpwvIMcwbijrk_query]), "externalVertexEdge" : qUnion([xQwMMtldGmMibU_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rNgfYsslXCKfLW_query;
                        rNgfYsslXCKfLW_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FK2TnTCyKRKqmrvimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "YfGQc0uZ842Z.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "18", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "YfGQc0uZ842Z.0", "externalSecond" : qUnion([rNgfYsslXCKfLW_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var iVYLZOSxjSLtNW_query;
                        iVYLZOSxjSLtNW_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FYbs09rlgdz00mnimportOpS9$queryTypeS6$IMPORT",id);
                        var skKvAsXXEMmLCg_query;
                        skKvAsXXEMmLCg_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FYbs09rlgdz00mnimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "PiwbOsBLsN0S.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "19", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "PiwbOsBLsN0S.0.start", "externalVertex" : qUnion([iVYLZOSxjSLtNW_query]), "externalVertexEdge" : qUnion([skKvAsXXEMmLCg_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var lqDzhRPUwZjEXW_query;
                        lqDzhRPUwZjEXW_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FYbs09rlgdz00mnimportOpS9$queryTypeS6$IMPORT",id);
                        var OZHUqDBHrvTUAn_query;
                        OZHUqDBHrvTUAn_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FYbs09rlgdz00mnimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "PiwbOsBLsN0S.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "20", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "PiwbOsBLsN0S.0.end", "externalVertex" : qUnion([lqDzhRPUwZjEXW_query]), "externalVertexEdge" : qUnion([OZHUqDBHrvTUAn_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var tkpatokIOBULcz_query;
                        tkpatokIOBULcz_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FYbs09rlgdz00mnimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "PiwbOsBLsN0S.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "21", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "PiwbOsBLsN0S.0", "externalSecond" : qUnion([tkpatokIOBULcz_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var JINmAFYumlxWdo_query;
                        JINmAFYumlxWdo_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$Fug7oQoBvkvUiQaimportOpS9$queryTypeS6$IMPORT",id);
                        var ERBcMyZFDzjaqg_query;
                        ERBcMyZFDzjaqg_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fug7oQoBvkvUiQaimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "2jz3JWEBS8fE.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "22", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "2jz3JWEBS8fE.0.start", "externalVertex" : qUnion([JINmAFYumlxWdo_query]), "externalVertexEdge" : qUnion([ERBcMyZFDzjaqg_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var DOcXgEsSmcyWXU_query;
                        DOcXgEsSmcyWXU_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$Fug7oQoBvkvUiQaimportOpS9$queryTypeS6$IMPORT",id);
                        var rteVWpZswcnNpV_query;
                        rteVWpZswcnNpV_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fug7oQoBvkvUiQaimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "2jz3JWEBS8fE.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "23", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "2jz3JWEBS8fE.0.end", "externalVertex" : qUnion([DOcXgEsSmcyWXU_query]), "externalVertexEdge" : qUnion([rteVWpZswcnNpV_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var XysgXiyDAghhzw_query;
                        XysgXiyDAghhzw_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fug7oQoBvkvUiQaimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "2jz3JWEBS8fE.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "24", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "2jz3JWEBS8fE.0", "externalSecond" : qUnion([XysgXiyDAghhzw_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Xx068JM49ufM.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "Xx068JM49ufM.start", "localSecond" : "aedAe4hmIP50.0.end" });
                    }
                    {
                        skConstraint(sketch, "Xx068JM49ufM.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "Xx068JM49ufM.end", "localSecond" : "RVEh0MATs8jM.0.end" });
                    }
                    {
                        skConstraint(sketch, "bs3HvflBcTKR.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "bs3HvflBcTKR.start", "localSecond" : "RVEh0MATs8jM.0.start" });
                    }
                    {
                        skConstraint(sketch, "bs3HvflBcTKR.endSnap0", { "constraintType" : ConstraintType.VERTICAL, "index" : "1", "name" : "", "localFirst" : "bs3HvflBcTKR" });
                    }
                    {
                        skConstraint(sketch, "f1rBduPdpMEA.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "f1rBduPdpMEA.start", "localSecond" : "bs3HvflBcTKR.end" });
                    }
                    {
                        skConstraint(sketch, "f1rBduPdpMEA.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "f1rBduPdpMEA.end", "localSecond" : "9Ve2OsL6px2k.0.start" });
                    }
                    {
                        skConstraint(sketch, "xNNzhSsJxZdK.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "xNNzhSsJxZdK.start", "localSecond" : "aedAe4hmIP50.0.start" });
                    }
                    {
                        skConstraint(sketch, "xNNzhSsJxZdK.endSnap0", { "constraintType" : ConstraintType.VERTICAL, "index" : "2", "name" : "", "localFirst" : "xNNzhSsJxZdK" });
                    }
                    {
                        skConstraint(sketch, "9gryt2z4X3ly.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "9gryt2z4X3ly.start", "localSecond" : "xNNzhSsJxZdK.end" });
                    }
                    {
                        skConstraint(sketch, "9gryt2z4X3ly.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "9gryt2z4X3ly.end", "localSecond" : "2jz3JWEBS8fE.0.start" });
                    }
                    {
                        skConstraint(sketch, "XDR7HcV9UdUK", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "9gryt2z4X3ly", "localSecond" : "2jz3JWEBS8fE.0" });
                    }
                    {
                        skConstraint(sketch, "Q9rUAIaRJxHJ", { "constraintType" : ConstraintType.PARALLEL, "index" : "2", "name" : "", "localFirst" : "f1rBduPdpMEA", "localSecond" : "9Ve2OsL6px2k.0" });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "vszMJdvPHes8.11.start", "localSecond" : "vszMJdvPHes8.10.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "localFirst" : "vszMJdvPHes8.10.start", "localSecond" : "vszMJdvPHes8.9.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "13", "name" : "", "localFirst" : "vszMJdvPHes8.9.end", "localSecond" : "vszMJdvPHes8.8.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "14", "name" : "", "localFirst" : "vszMJdvPHes8.1.start", "localSecond" : "vszMJdvPHes8.0.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi4", { "constraintType" : ConstraintType.COINCIDENT, "index" : "15", "name" : "", "localFirst" : "vszMJdvPHes8.8.end", "localSecond" : "vszMJdvPHes8.7.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi5", { "constraintType" : ConstraintType.COINCIDENT, "index" : "16", "name" : "", "localFirst" : "vszMJdvPHes8.11.end", "localSecond" : "vszMJdvPHes8.0.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi6", { "constraintType" : ConstraintType.COINCIDENT, "index" : "17", "name" : "", "localFirst" : "vszMJdvPHes8.4.end", "localSecond" : "vszMJdvPHes8.3.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi7", { "constraintType" : ConstraintType.COINCIDENT, "index" : "18", "name" : "", "localFirst" : "vszMJdvPHes8.2.start", "localSecond" : "vszMJdvPHes8.1.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi8", { "constraintType" : ConstraintType.COINCIDENT, "index" : "19", "name" : "", "localFirst" : "vszMJdvPHes8.3.start", "localSecond" : "vszMJdvPHes8.2.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi9", { "constraintType" : ConstraintType.COINCIDENT, "index" : "20", "name" : "", "localFirst" : "vszMJdvPHes8.5.start", "localSecond" : "vszMJdvPHes8.4.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi10", { "constraintType" : ConstraintType.COINCIDENT, "index" : "21", "name" : "", "localFirst" : "vszMJdvPHes8.6.end", "localSecond" : "vszMJdvPHes8.5.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.coi11", { "constraintType" : ConstraintType.COINCIDENT, "index" : "22", "name" : "", "localFirst" : "vszMJdvPHes8.7.end", "localSecond" : "vszMJdvPHes8.6.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "Xx068JM49ufM", "localSecond" : "vszMJdvPHes8.11", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(-lookup('clearence') * 3), 'expression' : "-#clearence*3" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.5000000000056378, "labelDistance" : -6.604423957243003E-28 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.9.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "1", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.9", "localMaster" : "Xx068JM49ufM", "localSecond" : "xNNzhSsJxZdK", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.8.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "2", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.8", "localMaster" : "Xx068JM49ufM", "localSecond" : "9gryt2z4X3ly", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.7.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "3", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.7", "localMaster" : "Xx068JM49ufM", "localSecond" : "2jz3JWEBS8fE.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.6.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "4", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.6", "localMaster" : "Xx068JM49ufM", "localSecond" : "PiwbOsBLsN0S.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.10.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "5", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.10", "localMaster" : "Xx068JM49ufM", "localSecond" : "aedAe4hmIP50.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.5.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "6", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.5", "localMaster" : "Xx068JM49ufM", "localSecond" : "LOHXosQ9wM2U.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.4.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "7", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.4", "localMaster" : "Xx068JM49ufM", "localSecond" : "YfGQc0uZ842Z.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.3.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "8", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.3", "localMaster" : "Xx068JM49ufM", "localSecond" : "9Ve2OsL6px2k.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.2.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "9", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.2", "localMaster" : "Xx068JM49ufM", "localSecond" : "f1rBduPdpMEA", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.1.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "10", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.1", "localMaster" : "Xx068JM49ufM", "localSecond" : "bs3HvflBcTKR", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "vszMJdvPHes8.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "11", "name" : "", "localOffset" : "vszMJdvPHes8.11", "localSecondOffset" : "vszMJdvPHes8.0", "localMaster" : "Xx068JM49ufM", "localSecond" : "RVEh0MATs8jM.0", "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        var hfpHnNwrsyEoyc_query;
                        hfpHnNwrsyEoyc_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "SXCxasfC5xax.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "23", "name" : "", "localFirst" : "SXCxasfC5xax.center", "externalSecond" : qUnion([hfpHnNwrsyEoyc_query]) });
                    }
                    {
                        var JwaSmRBnODnbjx_query;
                        JwaSmRBnODnbjx_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$FACESb$historyTypeS8$CREATIONS9$importTagD42Sb$operationIdB2$IdA1Sf.8$FtoW3hAXXGSeSsLimportOpS9$queryTypeS6$IMPORT",id);
                        var igiCyXYISJTgob_query;
                        igiCyXYISJTgob_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD33Sb$operationIdB2$IdA1Sf.8$FtoW3hAXXGSeSsLimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "fvoXCD9uvCLT", { "constraintType" : ConstraintType.COINCIDENT, "index" : "24", "name" : "", "externalFirst" : qUnion([qCoEdge(JwaSmRBnODnbjx_query, igiCyXYISJTgob_query)]), "localSecond" : "SXCxasfC5xax" });
                    }
                    skSetInitialGuess(sketch, initialGuessFDCbqaVfOy3VQEA_0);
                    skSolve(sketch);
                }
            };
        try(features.FDCbqaVfOy3VQEA_0(id));
        features.FRdr7Yh6RD9qL25_0 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                        features.FCSq6rFYSHUXI7W = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FCSq6rFYSHUXI7W", { "foreignId" : "6a966fba2a63d7f6b7ce524f" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FCSq6rFYSHUXI7W(id));
                    }
                    var zaERsZiCCsunhs_query;
                    zaERsZiCCsunhs_query=qCompressed(1.0,"&46c$eJyNklF3ojAQhf9M9lEPEwjqY4Ro2a1iJxzXPvVEEitnj2KBurq/fgO2XWvRs09AZube7074NmTk4dUUxwmTQInOSrVZZs+vqsrybagqxWFCv1aS487IPkniWXwfjx/tq9lWWZWZkvucBs7El0uiTZHtjR4V+caeMKlOTcd6eKiI+PiQHhHhWNiRdVZWeXF8kw9Q8CSKp7aQ70zROEd6SEmkOUiArk9GYbB8UfNVfHTnD4I/Ob+zwsQ7OSAvdapGSBP5QyTB3ZOYJlHyKA0pf5kqXZ8AIi3TLpB9+WfyXe9nd6bsO+jUsRGQostpE4ihx93mydDHHvatRbbZ5UWVqOfQZTgIUgu16vbJqMp/umu+WIylkeX9qSveYSp9Ek1mMSYIzrkUDnCJKWo0sgNulxIAZEHPts8FJmJx6mn0O7rbq32LbFtZwQGJpolAKYIkhA9O+kkcIHQ9awGe9QBmvW0J1JsxpPWpDjtwRlMfyl4Ni1YfKTvdKXq3qa/uDcFHahD6Lc4Iqxvg/hm4VWgZp+wCHKl617xOnBK5CA6qXAXsoA7v3JKRGEO7T0bywv6+odOi/W8b6LpXEn8N0jsLYsdag3ArYgurm4HqXV6YIph6De7lFV7QUvq/tB6cr5223xpSvxW0+XU9MuKB+Fz7Cw70SA0=",id);
                    var DcgTfFqtSdHbfw_query;
                    DcgTfFqtSdHbfw_query=qCompressed(1.0,"&266$eJyNkE9z2jAQxb/M9ojHK2P+HIUtiNuAyUpDySljLCVoOmDHVui4n76yIR06vfQm7b73e7v7ZRHD04dpunUskYG2bXE62LePwtnqnBau4Lhm/3ZUVxs5A5Vv88d89eyf5uyss6bljLMk9LQDaNPYi9HLpjoNleIq6nrzogDx5yPHINKV8JajbV3VdDd8QoKrLN/4RlWbZkjO9IJBpjlKxGACyzQ5vBe717yLdk+Cv4Q/bWPyWs7hvd9qAGmQ34RKHl7ERmXqWRpofxhXHq8DZFqWAYNL+2v9VV+2D6adIVJME5rSjOZJ6aNGOpiCPdWNPTsq5RSy9ZayjUpxWHZC437BT5MP99qqcap4S6P4xngNZrB01ffoyPf7lTSyfbyq8tojJz0yJ0Vhf3BCYhR9npLGPCIs7yNoTgcqSZORI4wChJAwpDiZetBOkBL7mwqZh8/BzypIikSlI/xfKAO8UomFdzRiSHjvGYoYDUU/wBiWPBF/934Di1m7fg==",id);
                    var TfUNoYVzfxSqGQ_query;
                    TfUNoYVzfxSqGQ_query=qCompressed(1.0,"&3db$eJyVklFvmzAUhf+M95gIGzDkkYCTspWQXltZ+lQBdhprSqBAM2W/foakHetIpUk8GN9zjr9j+DJ30cOrqs+JyzFBUjfZIdfPr1mry2OUtVmAE/LvRJwrxX0k0nV6ny4fzVIdW91q1QQ0IKGVUJ4jqWp9UnJRlwez4/LsIjp35nmG2PsLdxCLlsxY9rppy/p8jQ+BBSJOV2ZQVqruT47lnKBYBphjPKVoEYX5S7bZpWd788CCJ+unrlVa8Rl66Vr1QRLxb0yEd09sJWLxyBVqfqi22F8AYsmLKUan5lfyVZ7Wd6rxLbC62oCBgB2QvpALTmB2rH7pAgUPfJhBDgVIUHyCbROCwQ09TtGGgWDbiyQsDOtETj2kD1Wtjy0Uhi5eCQachSKa4D/5w3AjMoaybkX2HNnONWg39dGiLb/b+2C7XXLFm/uLKq1MLkVxsk5BGE4Tg50rJKaGEnsRHoB3e9zr9GBYAM/eKACTDzIgPhD7bf7pBfyHFeeR7XUy1cHtbhvpiJEOjLe+lW0eOnINg66din5SiKDRizRkI7jXWIML5OYf9LGJgwdNyI3DDCYxWbPRQ/tfzkGLIGR/z34D/NEcWw==",id);
                    var JVOFcoysEcywDC_query;
                    JVOFcoysEcywDC_query=qCompressed(1.0,"&31f$eJyFUVtvmzAU/jPuYxA290cCTspWQnpsZelTBdhprCmBAs3Efv3sEPWaqW/2Od/Vvpl76P5FdmPuMUyQUH15qNTTSzmo5piWQxnjnHzd8LGVLES8WBd3xfJBH+VxUIOSfezGJLFzn1VIyE6dpFh0zUFPPFZOoNGQ5yWirxfmIpouqabsVT803XiRT4DGPCtWetG0sjs7Z2JOUCZizDC2fLRIk+q53OyK0dnc0/jR/qM6WbQsQs+m1VlIIPaT8uT2ka54xh+YRP1vOdT7KUAmWG1hdOr/5j/EaX0r+zAC29QGDAScmJwLeaCLAbbPRw98CCCECCqoQYBkM+xYBGEbvCRgPtpQ4HQ7YZJah50JK0Dq0HbqOECt42UrToHRhKcz/GbwXl2DNKHpBl4+pU5wEdpZIVoMzS9nH2+3SyZZfzehilbr+ijL1wVwMEkAu5eU2NcxcZDid8nNjAUGDzoL4Gj6N3ABk4/9AZfXEwKuUsc3WtLo7wzzqysQ55MtkFAPX/2I/d/31itSX9PEERD3G9n6Uw39hmR3haO1zK+5aBEn9OPuHz2l6tE=",id);
                    var oedhRjaRwzXOIn_query;
                    oedhRjaRwzXOIn_query=qCompressed(1.0,"&328$eJyFkctyozAQRX9Gs7QLiaeXGGSHTDBOS+VxVilAcqxK2RAgniJfHwnycBJPzU5S9z19b+vX3EW3z7LpU5dhgoRq80OhHp7zTlXHOO/yEKfkZ4X3tWQB4tk6u8mWd/ooj53qlGxDJySRlXqsQEI26iTFoqkO+sVl+djUG/E8R/TjwhxE4yXVkr1qu6rp3/AR0JAn2UoXqlo2w+REzAlKRIgZxlMPLeKoeMo3u6y3N7c0vLf+qkZmNZuhJ5NqAAnEflMeXd3TFU/4HZOofZRduR8NJIKVU4xO7Ut6LU7rK9kGPlgmNmAgYIdkCOSCDgbYGo4ueOBDADMooAQBkk2wrSEBuJHPPLShwOl2bIlK7XUipj5Sh7pRxw5K7S5ZcQqMRjye4E/+OVw3aUHVdDx/iO130G4aoEVX/bH34Xa7ZJK1N2NXVmuuh5J0nQHXPjUGO28msaddYj/GZ8bNG/NNP2gvgGfjt4EDmHyPDzgAYl+2CbiIbd8ApRmyM/KfozX/22wgwflQYv1z57pExCWmsQSE/J8tvrJBb9O2LmiIPfyfgxZhRL/WXgFhQ+yo",id);
                    var MqAwskBfleSDeD_query;
                    MqAwskBfleSDeD_query=qCompressed(1.0,"&387$eJyFklGTmjAUhf9M+qhDAgR4jBBd2kXcm4x1n3aQZNdMR2GBtWN/fQO6XbtVO8NDcu85535J+DLx0cObbg6ZLzBByrTFdm1e3orOVLuk6AqGM/JvRx5qLUIk80V+n88e7VLvOtMZ3TLKSOxkVKyR0o3ZazVtqq2t+KI4ig69eVIg/mcjPMSTGbeWjWm7qjmc4mPgTKb53DaqWjfD5FRNCEoVwwLjMUXTJF6/Fsvn/OAuHzh7cn6aRue1iNBrf6ohSCHxjcv47onPZSofhUbtD92VmyNAqkQ5xmjf/sq+qv3iTrehC05/bMBAwGVkOJAPHrMVZ1j6QCGAECJYQwkKtBhh14Z44MeBoGjJQfLVURKXlnWkxgEy27oxuw5KS5fOJQfBY5ngj/jzbKux+qrpZPGSuNEp53kcomlXfXc3bLWaCS3a+6Mqr20sRWm2yEFaTBuDvRMjphYSB8kIn4H3RRH0BrAsgKN3DMDkkwxICMR979+8AP+C9SP6ppVen0r/Yw2uvpdrP3rhLs6grIo4V1TEvQnVGz9NBmI3EbjlxYsYfg8PTVnM/+79BgGJBfQ=",id);
                    var cdlZWBWRwtWfUj_query;
                    cdlZWBWRwtWfUj_query=qCompressed(1.0,"&328$eJyFkV+TmjAUxb9M+qjDDX99RIgu7SLuTca6TztA4prpKCywduinbxBn61Y7fQu55/zOueTL3CVP76rpU5cDJVK3+aHQr+95p6tjnHd5CCm9nYi+VjwgIltnj9ny2RzVsdOdVm3ohDSyUo8XRKpGn5RcNNXB3Lg8H0X9YJ7nhH18cIeweMmMZa/brmr6Cz5CFookW5lBVavmnJzIOSWJDIEDTD2yiKPiLd/sst7ePLHwxfqpG5XVfEbehq3OIEn4Nyaihxe2Eol45oq0P1RX7scCieTlFMip/ZV+laf1g2oDitawNgJStEN6XshFsxiCdT666KGPAc6wwBIlKj4B20BsdCOfe2TDULDtKIlK03Uipz7Rh7rRxw5L0y5ZCYacRSKGP/hrttEYfdV0In+NHbhwdtOALLrqu70Pt9slV7x9HFVZbbAeSdJ1hsLUNBhwLh3BMyXBjydwVXy45P5gQNMFYTY+GzoIN+sjBEjt+z0RitixBqAaUnaD/Tbb8P/KRhpch1Lrn//cjKi8xxwqIaX/Z8vPbLQDtK07Hjq+n0MWYcQ+z34DTATskg==",id);
                    var AIuDoFfUyMaAUZ_query;
                    AIuDoFfUyMaAUZ_query = qCreatedBy(id + "FCSq6rFYSHUXI7W", EntityType.FACE);
                    annotation { "Feature Name" : "Extrude 1" }
                    extrude(context, id + "FRdr7Yh6RD9qL25_0", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([zaERsZiCCsunhs_query, DcgTfFqtSdHbfw_query, TfUNoYVzfxSqGQ_query, JVOFcoysEcywDC_query, oedhRjaRwzXOIn_query, MqAwskBfleSDeD_query, cdlZWBWRwtWfUj_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_SURFACE, "oppositeDirection" : false, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([AIuDoFfUyMaAUZ_query]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : true, "offsetDistance" : { 'value' : try(-lookup('clearence')), 'expression' : "-#clearence" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FRdr7Yh6RD9qL25_0(id));
        features.Fh4cNJJwbB8Yvhd_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFh4cNJJwbB8Yvhd_1 = { "VZHpsYs9F7xc.bottom" : [0.006680268794298172, 0.0, 1.0, 0.0, -0.006680268794298172, 0.006619731205701796], "VZHpsYs9F7xc.top" : [0.006680268794298173, -0.02, 1.0, 0.0, -0.006680268794298166, 0.0016197312057018099], "VZHpsYs9F7xc.right" : [0.01329999999999997, -0.00876245723694866, 0.0, -1.0, -0.008762457236948662, 0.006237542763051418], "wY7iiZOTKeyT.bottom" : [-0.006731182336807251, 0.0, -1.0, 0.0, -0.006731182336807251, 0.00656881766319278], "wY7iiZOTKeyT.top" : [-0.00790708916709368, -0.02, -1.0, 0.0, -0.007907089167093687, 3.929108329063218E-4], "wY7iiZOTKeyT.right" : [-0.013300000000000008, -0.010446098149835785, 1.8318679906315087E-15, -1.0, -0.010446098149835785, 0.004553901850164292], "82g95YZLiVKV.0.visualSharp" : [-0.013299999999999994, -0.02], "82g95YZLiVKV.0.filletArc" : [-0.008300000000000002, -0.015000000000000067, 0.9977189731326526, -0.06750444912096873, 0.004999999999999999, -1.0, -3.0740368311047863, -1.5032405043098915], "82g95YZLiVKV.1.visualSharp" : [0.01329999999999997, -0.02], "82g95YZLiVKV.1.filletArc" : [0.008299999999999983, -0.015000000000000078, 0.9981757786114477, 0.06037478772989894, 0.005000000000000006, -1.0, -1.631207853660689, -0.0604115268657926], "oIG5Z9zvqesY.0" : [-3.1916453552468934E-17, -3.796475313163123E-18, 1.0, 0.0, 0.0133, -1.0, -1.3820696875144376, -1.759522966075352], "lxBsLoOUtATJ.0" : [-0.001847595172274465, -0.014185511935856758, -0.5000000000000001, 0.8660254037844386, -0.0012951903445489296, 0.0012951903445489316], "rSObQ1allih6.0" : [-0.0012000000000000023, -0.015999999999999997, -1.4012870921493027E-33, 1.0, -6.928203230275529E-4, 6.928203230275477E-4], "LpoUvZ3pRANO.0" : [-5.999999999999973E-4, -0.017039230484541326, -0.8660254037844385, 0.5000000000000004, -6.928203230275579E-4, 6.928203230275544E-4], "qruFmO3BugAk.0" : [6.000000000000081E-4, -0.017039230484541323, -0.8660254037844385, -0.5000000000000001, -6.928203230275457E-4, 6.928203230275576E-4], "tNXQsmDrTJoM.0" : [0.0011999999999999992, -0.016, -3.129822080702407E-16, -1.0, -6.928203230275563E-4, 6.928203230275494E-4], "BbFcTOW9lbzZ.0" : [0.001847595172274461, -0.014185511935856755, 0.5000000000000006, 0.8660254037844384, -0.0012951903445489262, 0.0012951903445489281], "CuZRpFUqOEyJ.0" : [-0.0023672104145451285, -0.014485511935856758, -0.5000000000000001, 0.8660254037844386, -0.0011344208290902523, 0.001024219915754828], "CuZRpFUqOEyJ.1" : [-0.0018000000000000021, -0.015999999999999997, -1.4012870921493027E-33, 1.0, -0.0010392304845413258, 5.320508075688755E-4], "CuZRpFUqOEyJ.2" : [-8.999999999999978E-4, -0.01755884572681199, -0.8660254037844385, 0.5000000000000004, -0.001039230484541326, 0.001039230484541332], "CuZRpFUqOEyJ.3" : [9.000000000000082E-4, -0.017558845726811986, -0.8660254037844386, -0.5000000000000002, -0.0010392304845413165, 0.0010392304845413336], "CuZRpFUqOEyJ.4" : [0.001799999999999999, -0.016, -3.129822080702407E-16, -1.0, -5.320508075688877E-4, 0.0010392304845413258], "CuZRpFUqOEyJ.5" : [0.002367210414545124, -0.014485511935856753, 0.5000000000000006, 0.8660254037844384, -0.0011344208290902488, 0.0010242199157548372], "CuZRpFUqOEyJ.6" : [-3.1916453552468934E-17, -3.796475313163123E-18, 0.1876082965826284, -0.982243924416621, 0.0139, -1.0, -6.26325583185852, -0.39738275388198], "nWpK9kXWoxOO.bottom" : [-2.787035234272633E-4, 0.0, 1.0, 0.0, -0.013021296476572767, 0.013578703523427231], "nWpK9kXWoxOO.top" : [-2.787035234272555E-4, 0.020000000000000077, 1.0, -6.366775031296245E-17, -0.008021296476572773, 0.008578703523427227], "nWpK9kXWoxOO.left" : [-0.01330000000000003, 0.010402682237327099, 0.0, 1.0, -0.010402682237327099, 0.004597317762672979], "nWpK9kXWoxOO.right" : [0.01329999999999997, 0.010353261699135342, 1.2161431189981508E-16, 1.0, -0.010353261699135342, 0.004646738300864735], "kIktEJq3T4qS.0.visualSharp" : [-0.013300000000000027, 0.020000000000000077], "kIktEJq3T4qS.0.filletArc" : [-0.00830000000000003, 0.01500000000000008, 1.0, 5.879692960177286E-17, 0.0049999999999999975, -1.0, -4.71238898038469, -3.141592653589793], "kIktEJq3T4qS.1.visualSharp" : [0.013299999999999972, 0.020000000000000077], "kIktEJq3T4qS.1.filletArc" : [0.00829999999999997, 0.015000000000000078, 1.0, 3.1041353986143944E-17, 0.0049999999999999975, -1.0, -3.1041353986143944E-17, 1.5707963267948966], "uGI474SjTHXX" : [2.841558798055798E-16], "i6rnN1ZOrjxc" : [3.141592653589793], "82g95YZLiVKV.0.tangentA" : [-1.5032405043098915], "82g95YZLiVKV.0.tangentB" : [-3.0740368311047863], "82g95YZLiVKV.1.tangentA" : [-1.6312078536606893], "82g95YZLiVKV.1.tangentB" : [-0.0604115268657926], "CuZRpFUqOEyJ.distance" : [1.5707963267948981, 2.9528660143093357], "CuZRpFUqOEyJ.5.offset" : [0.0, 0.0, 0.0, 0.0], "CuZRpFUqOEyJ.4.offset" : [0.0, 0.0, 0.0, 0.0], "CuZRpFUqOEyJ.3.offset" : [0.0, 0.0, 0.0, 0.0], "CuZRpFUqOEyJ.2.offset" : [0.0, 0.0, 0.0, 0.0], "CuZRpFUqOEyJ.1.offset" : [0.0, 0.0, 0.0, 0.0], "CuZRpFUqOEyJ.0.offset" : [0.0, 0.0, 0.0, 0.0], "kIktEJq3T4qS.0.tangentA" : [1.5707963267948966], "kIktEJq3T4qS.0.tangentB" : [3.141592653589793], "kIktEJq3T4qS.1.tangentA" : [1.5707963267948966], "kIktEJq3T4qS.1.tangentB" : [-3.1041353986143944E-17] };
                    {
                        features.FAvYHPxk2UC8lXc = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FAvYHPxk2UC8lXc", { "foreignId" : "6a966fba2a63d7f6b7ce5248" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FAvYHPxk2UC8lXc(id));
                        features.FuoCcIxgITlrGRI = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FuoCcIxgITlrGRI", { "foreignId" : "6a966fba2a63d7f6b7ce524d" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FuoCcIxgITlrGRI(id));
                        features.FkXTkShMzgXfxLS = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FkXTkShMzgXfxLS", { "foreignId" : "6a966fba2a63d7f6b7ce524b" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FkXTkShMzgXfxLS(id));
                        features.FKYREBVt9A98TIx = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FKYREBVt9A98TIx", { "foreignId" : "6a966fba2a63d7f6b7ce524a" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FKYREBVt9A98TIx(id));
                        features.FtCFpow604AipzU = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FtCFpow604AipzU", { "foreignId" : "6a966fba2a63d7f6b7ce524e" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FtCFpow604AipzU(id));
                        features.FUM1mvx7mwY36Le = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FUM1mvx7mwY36Le", { "foreignId" : "6a966fba2a63d7f6b7ce5249" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FUM1mvx7mwY36Le(id));
                    }
                    var AncNcAdLFxUWHz_query;
                    AncNcAdLFxUWHz_query=qCompressed(1.0,"&1be$eJx9UE1zgjAQ/TPbYx2CgHiMISitgE0Yp56YQKJm2gpCtNBfX9CZXjrtcfe9fR/7sHDh5aKaPvY4skHqVnwU+nARRlenQBiBUWz/RrK+VhxNIWXRMkrwOg/ohiYBTciOz6Fq9EGfxHuLHWLFLhegTkabfrxaCKA/A3eABkvKCzjq1lTNfekDYRRnUZoMQFWr5mYZyYUNkcSIIzTxIAxIcRbbfdpPty8U59anblRaD+7nsc5NSAJ/phlZ5TTJomzHFbRvypTHe4BI8nKC4Np+xU/yulmp1rfGuMxhLvPYjPlMsIKVTPJHZA9M9A9qA/oLLoG/kk60e+J2omMO8YbaISZ05PEZ6JYb0ZiQ+aS4t5tDyGQz2x09FszPa9vNraqmnWkuUrFi/A/e5KPCN9AXjlg=",id);
                    annotation { "Feature Name" : "Sketch 2" }
                    var sketch = newSketch(context, id + "Fh4cNJJwbB8Yvhd_1", { "sketchPlane" : qUnion([AncNcAdLFxUWHz_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "VZHpsYs9F7xc.bottom", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "VZHpsYs9F7xc.top", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "VZHpsYs9F7xc.right", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "wY7iiZOTKeyT.bottom", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "wY7iiZOTKeyT.top", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "wY7iiZOTKeyT.right", { "construction" : false, "index" : "8" });
                    skPoint(sketch, "82g95YZLiVKV.0.visualSharp", { "construction" : false, "index" : "1" });
                    skArc(sketch, "82g95YZLiVKV.0.filletArc", { "construction" : false, "index" : "1" });
                    skPoint(sketch, "82g95YZLiVKV.1.visualSharp", { "construction" : false, "index" : "2" });
                    skArc(sketch, "82g95YZLiVKV.1.filletArc", { "construction" : false, "index" : "2" });
                    skArc(sketch, "oIG5Z9zvqesY.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "lxBsLoOUtATJ.0", { "construction" : false, "index" : "9" });
                    skLineSegment(sketch, "rSObQ1allih6.0", { "construction" : false, "index" : "10" });
                    skLineSegment(sketch, "LpoUvZ3pRANO.0", { "construction" : false, "index" : "11" });
                    skLineSegment(sketch, "qruFmO3BugAk.0", { "construction" : false, "index" : "12" });
                    skLineSegment(sketch, "tNXQsmDrTJoM.0", { "construction" : false, "index" : "13" });
                    skLineSegment(sketch, "BbFcTOW9lbzZ.0", { "construction" : false, "index" : "14" });
                    skLineSegment(sketch, "CuZRpFUqOEyJ.0", { "construction" : false, "index" : "15" });
                    skLineSegment(sketch, "CuZRpFUqOEyJ.1", { "construction" : false, "index" : "16" });
                    skLineSegment(sketch, "CuZRpFUqOEyJ.2", { "construction" : false, "index" : "17" });
                    skLineSegment(sketch, "CuZRpFUqOEyJ.3", { "construction" : false, "index" : "18" });
                    skLineSegment(sketch, "CuZRpFUqOEyJ.4", { "construction" : false, "index" : "19" });
                    skLineSegment(sketch, "CuZRpFUqOEyJ.5", { "construction" : false, "index" : "20" });
                    skArc(sketch, "CuZRpFUqOEyJ.6", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "nWpK9kXWoxOO.bottom", { "construction" : false, "index" : "21" });
                    skLineSegment(sketch, "nWpK9kXWoxOO.top", { "construction" : false, "index" : "22" });
                    skLineSegment(sketch, "nWpK9kXWoxOO.left", { "construction" : false, "index" : "23" });
                    skLineSegment(sketch, "nWpK9kXWoxOO.right", { "construction" : false, "index" : "24" });
                    skPoint(sketch, "kIktEJq3T4qS.0.visualSharp", { "construction" : false, "index" : "3" });
                    skArc(sketch, "kIktEJq3T4qS.0.filletArc", { "construction" : false, "index" : "5" });
                    skPoint(sketch, "kIktEJq3T4qS.1.visualSharp", { "construction" : false, "index" : "4" });
                    skArc(sketch, "kIktEJq3T4qS.1.filletArc", { "construction" : false, "index" : "6" });
                    {
                        var HimIEvcDtCCjUS_query;
                        HimIEvcDtCCjUS_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "VZHpsYs9F7xc.firstSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "VZHpsYs9F7xc.bottom.start", "externalSecond" : qUnion([HimIEvcDtCCjUS_query]) });
                    }
                    {
                        skConstraint(sketch, "VZHpsYs9F7xc.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "VZHpsYs9F7xc.bottom", "localSecond" : "VZHpsYs9F7xc.top" });
                    }
                    {
                        skConstraint(sketch, "VZHpsYs9F7xc.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "VZHpsYs9F7xc.top" });
                    }
                    {
                        skConstraint(sketch, "VZHpsYs9F7xc.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "VZHpsYs9F7xc.bottom.end", "localSecond" : "VZHpsYs9F7xc.right.start" });
                    }
                    {
                        skConstraint(sketch, "wY7iiZOTKeyT.firstSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "wY7iiZOTKeyT.bottom.start", "localSecond" : "VZHpsYs9F7xc.bottom.start" });
                    }
                    {
                        skConstraint(sketch, "wY7iiZOTKeyT.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "3", "name" : "", "localFirst" : "wY7iiZOTKeyT.bottom", "localSecond" : "wY7iiZOTKeyT.top" });
                    }
                    {
                        skConstraint(sketch, "wY7iiZOTKeyT.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "2", "name" : "", "localFirst" : "wY7iiZOTKeyT.top" });
                    }
                    {
                        skConstraint(sketch, "wY7iiZOTKeyT.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "wY7iiZOTKeyT.bottom.end", "localSecond" : "wY7iiZOTKeyT.right.start" });
                    }
                    {
                        var FPQcKBwTRxzmve_query;
                        FPQcKBwTRxzmve_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4C6S4$FACER6R7R8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbSa$SWEPT_FACE",id);
                        var nrRTPyuDXkNIGy_query;
                        nrRTPyuDXkNIGy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartFR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "uGI474SjTHXX", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "externalFirst" : qUnion([qCoEdge(FPQcKBwTRxzmve_query, nrRTPyuDXkNIGy_query)]), "localSecond" : "VZHpsYs9F7xc.bottom.end" });
                    }
                    {
                        var KRXYEhadVWJIte_query;
                        KRXYEhadVWJIte_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4C6S4$FACER6R7R8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbSa$SWEPT_FACE",id);
                        var rXOQhfNnCGeyzy_query;
                        rXOQhfNnCGeyzy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartFR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "i6rnN1ZOrjxc", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "externalFirst" : qUnion([qCoEdge(KRXYEhadVWJIte_query, rXOQhfNnCGeyzy_query)]), "localSecond" : "wY7iiZOTKeyT.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "U7QOT2GpVOha", { "constraintType" : ConstraintType.COINCIDENT, "index" : "13", "name" : "", "localFirst" : "wY7iiZOTKeyT.top.start", "localSecond" : "VZHpsYs9F7xc.top.start" });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.visualSharp.lengthB.0", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "wY7iiZOTKeyT.right.start", "localSecond" : "82g95YZLiVKV.0.visualSharp", "direction" : DimensionDirection.MINIMUM, "labelRatio" : 0.6074188299321529, "labelDistance" : 0.003981521111726735 * meter, "length" : { 'value' : try(20 * millimeter), 'expression' : "20 mm" }.value, "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.visualSharp.coincidentB", { "constraintType" : ConstraintType.COINCIDENT, "index" : "14", "name" : "", "localFirst" : "82g95YZLiVKV.0.visualSharp", "localSecond" : "wY7iiZOTKeyT.right", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.visualSharp.coincident", { "constraintType" : ConstraintType.COINCIDENT, "index" : "15", "name" : "", "localFirst" : "82g95YZLiVKV.0.visualSharp", "localSecond" : "wY7iiZOTKeyT.top", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.filletArc.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "16", "name" : "", "localFirst" : "82g95YZLiVKV.0.filletArc.start", "localSecond" : "wY7iiZOTKeyT.right.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.filletArc.endSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "17", "name" : "", "localFirst" : "82g95YZLiVKV.0.filletArc.end", "localSecond" : "wY7iiZOTKeyT.top.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.tangentA", { "constraintType" : ConstraintType.TANGENT, "index" : "1", "name" : "", "localFirst" : "wY7iiZOTKeyT.top", "localSecond" : "82g95YZLiVKV.0.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.tangentB", { "constraintType" : ConstraintType.TANGENT, "index" : "2", "name" : "", "localFirst" : "wY7iiZOTKeyT.right", "localSecond" : "82g95YZLiVKV.0.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.0.radius", { "constraintType" : ConstraintType.RADIUS, "index" : "1", "name" : "", "localFirst" : "82g95YZLiVKV.0.filletArc", "length" : 5.0 * millimeter, "radiusDisplay" : RadiusDisplay.RADIAL, "labelRatio" : 0.014999999999999899, "labelAngle" : -2.3561944901923613 * radian, "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.visualSharp.coincidentB", { "constraintType" : ConstraintType.COINCIDENT, "index" : "18", "name" : "", "localFirst" : "82g95YZLiVKV.1.visualSharp", "localSecond" : "VZHpsYs9F7xc.right", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.visualSharp.coincident", { "constraintType" : ConstraintType.COINCIDENT, "index" : "19", "name" : "", "localFirst" : "82g95YZLiVKV.1.visualSharp", "localSecond" : "VZHpsYs9F7xc.top", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.filletArc.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "20", "name" : "", "localFirst" : "82g95YZLiVKV.1.filletArc.start", "localSecond" : "VZHpsYs9F7xc.top.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.filletArc.endSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "21", "name" : "", "localFirst" : "82g95YZLiVKV.1.filletArc.end", "localSecond" : "VZHpsYs9F7xc.right.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.tangentA", { "constraintType" : ConstraintType.TANGENT, "index" : "3", "name" : "", "localFirst" : "VZHpsYs9F7xc.top", "localSecond" : "82g95YZLiVKV.1.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.tangentB", { "constraintType" : ConstraintType.TANGENT, "index" : "4", "name" : "", "localFirst" : "VZHpsYs9F7xc.right", "localSecond" : "82g95YZLiVKV.1.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "82g95YZLiVKV.1.equal", { "constraintType" : ConstraintType.EQUAL, "index" : "1", "name" : "", "localFirst" : "82g95YZLiVKV.1.filletArc", "localSecond" : "82g95YZLiVKV.0.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        var CfTdScxVfOObcd_query;
                        CfTdScxVfOObcd_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4C6S4$FACER6R7R8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbSa$SWEPT_FACE",id);
                        var JrWzcyhnZHKBkO_query;
                        JrWzcyhnZHKBkO_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartFR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "oIG5Z9zvqesY.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "oIG5Z9zvqesY.0", "externalSecond" : qUnion([qCoEdge(CfTdScxVfOObcd_query, JrWzcyhnZHKBkO_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var YLCqyrniJaROcY_query;
                        YLCqyrniJaROcY_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FAvYHPxk2UC8lXcimportOpS9$queryTypeS6$IMPORT",id);
                        var aQXEiYMWBJTFtO_query;
                        aQXEiYMWBJTFtO_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FAvYHPxk2UC8lXcimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "lxBsLoOUtATJ.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "lxBsLoOUtATJ.0.start", "externalVertex" : qUnion([YLCqyrniJaROcY_query]), "externalVertexEdge" : qUnion([aQXEiYMWBJTFtO_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var oofppLVOqgxRlh_query;
                        oofppLVOqgxRlh_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FAvYHPxk2UC8lXcimportOpS9$queryTypeS6$IMPORT",id);
                        var utvexvwwnbFKdR_query;
                        utvexvwwnbFKdR_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FAvYHPxk2UC8lXcimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "lxBsLoOUtATJ.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "lxBsLoOUtATJ.0.end", "externalVertex" : qUnion([oofppLVOqgxRlh_query]), "externalVertexEdge" : qUnion([utvexvwwnbFKdR_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var SqCVqerJbDIyOe_query;
                        SqCVqerJbDIyOe_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FAvYHPxk2UC8lXcimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "lxBsLoOUtATJ.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "lxBsLoOUtATJ.0", "externalSecond" : qUnion([SqCVqerJbDIyOe_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var aFCfbEVbeXsFMy_query;
                        aFCfbEVbeXsFMy_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FuoCcIxgITlrGRIimportOpS9$queryTypeS6$IMPORT",id);
                        var GyzlccmpEWufcH_query;
                        GyzlccmpEWufcH_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FuoCcIxgITlrGRIimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "rSObQ1allih6.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "rSObQ1allih6.0.start", "externalVertex" : qUnion([aFCfbEVbeXsFMy_query]), "externalVertexEdge" : qUnion([GyzlccmpEWufcH_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var hAsioyKfSHPdRQ_query;
                        hAsioyKfSHPdRQ_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FuoCcIxgITlrGRIimportOpS9$queryTypeS6$IMPORT",id);
                        var iHJVzftNzAxpaU_query;
                        iHJVzftNzAxpaU_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FuoCcIxgITlrGRIimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "rSObQ1allih6.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "rSObQ1allih6.0.end", "externalVertex" : qUnion([hAsioyKfSHPdRQ_query]), "externalVertexEdge" : qUnion([iHJVzftNzAxpaU_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ktYqjJLjbuAGrD_query;
                        ktYqjJLjbuAGrD_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FuoCcIxgITlrGRIimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "rSObQ1allih6.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "rSObQ1allih6.0", "externalSecond" : qUnion([ktYqjJLjbuAGrD_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var AoEOyUMMrycIHS_query;
                        AoEOyUMMrycIHS_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FkXTkShMzgXfxLSimportOpS9$queryTypeS6$IMPORT",id);
                        var forrigovBwPByF_query;
                        forrigovBwPByF_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FkXTkShMzgXfxLSimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "LpoUvZ3pRANO.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "LpoUvZ3pRANO.0.start", "externalVertex" : qUnion([AoEOyUMMrycIHS_query]), "externalVertexEdge" : qUnion([forrigovBwPByF_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rvQnLgMFXmDBXD_query;
                        rvQnLgMFXmDBXD_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FkXTkShMzgXfxLSimportOpS9$queryTypeS6$IMPORT",id);
                        var BDHVLkmRiWGAYM_query;
                        BDHVLkmRiWGAYM_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FkXTkShMzgXfxLSimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "LpoUvZ3pRANO.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "9", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "LpoUvZ3pRANO.0.end", "externalVertex" : qUnion([rvQnLgMFXmDBXD_query]), "externalVertexEdge" : qUnion([BDHVLkmRiWGAYM_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var zraGkFLBqwtItD_query;
                        zraGkFLBqwtItD_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FkXTkShMzgXfxLSimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "LpoUvZ3pRANO.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "LpoUvZ3pRANO.0", "externalSecond" : qUnion([zraGkFLBqwtItD_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var sFNXQsUbUzKgew_query;
                        sFNXQsUbUzKgew_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FKYREBVt9A98TIximportOpS9$queryTypeS6$IMPORT",id);
                        var RIJrZoEbFCCcEK_query;
                        RIJrZoEbFCCcEK_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FKYREBVt9A98TIximportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "qruFmO3BugAk.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "qruFmO3BugAk.0.start", "externalVertex" : qUnion([sFNXQsUbUzKgew_query]), "externalVertexEdge" : qUnion([RIJrZoEbFCCcEK_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var gCvoWrTgpHGsdI_query;
                        gCvoWrTgpHGsdI_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FKYREBVt9A98TIximportOpS9$queryTypeS6$IMPORT",id);
                        var vFYZLztpQPKekT_query;
                        vFYZLztpQPKekT_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FKYREBVt9A98TIximportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "qruFmO3BugAk.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "qruFmO3BugAk.0.end", "externalVertex" : qUnion([gCvoWrTgpHGsdI_query]), "externalVertexEdge" : qUnion([vFYZLztpQPKekT_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var EjQvBXFxZXQdya_query;
                        EjQvBXFxZXQdya_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FKYREBVt9A98TIximportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "qruFmO3BugAk.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "qruFmO3BugAk.0", "externalSecond" : qUnion([EjQvBXFxZXQdya_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var IQNJqvTMEUEgrV_query;
                        IQNJqvTMEUEgrV_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FtCFpow604AipzUimportOpS9$queryTypeS6$IMPORT",id);
                        var aShcYpQqQCgxPr_query;
                        aShcYpQqQCgxPr_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FtCFpow604AipzUimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "tNXQsmDrTJoM.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tNXQsmDrTJoM.0.start", "externalVertex" : qUnion([IQNJqvTMEUEgrV_query]), "externalVertexEdge" : qUnion([aShcYpQqQCgxPr_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var edtIsOwbwGZpNu_query;
                        edtIsOwbwGZpNu_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FtCFpow604AipzUimportOpS9$queryTypeS6$IMPORT",id);
                        var KDhUMhlSXgBktx_query;
                        KDhUMhlSXgBktx_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FtCFpow604AipzUimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "tNXQsmDrTJoM.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tNXQsmDrTJoM.0.end", "externalVertex" : qUnion([edtIsOwbwGZpNu_query]), "externalVertexEdge" : qUnion([KDhUMhlSXgBktx_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rszedKrjNWCYmz_query;
                        rszedKrjNWCYmz_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FtCFpow604AipzUimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "tNXQsmDrTJoM.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tNXQsmDrTJoM.0", "externalSecond" : qUnion([rszedKrjNWCYmz_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var GSQNYAlNYGznqw_query;
                        GSQNYAlNYGznqw_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FUM1mvx7mwY36LeimportOpS9$queryTypeS6$IMPORT",id);
                        var GczAFMlZKSGDGj_query;
                        GczAFMlZKSGDGj_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FUM1mvx7mwY36LeimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "BbFcTOW9lbzZ.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "17", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "BbFcTOW9lbzZ.0.start", "externalVertex" : qUnion([GSQNYAlNYGznqw_query]), "externalVertexEdge" : qUnion([GczAFMlZKSGDGj_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var NREbWkrQgHaZRL_query;
                        NREbWkrQgHaZRL_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FUM1mvx7mwY36LeimportOpS9$queryTypeS6$IMPORT",id);
                        var yVmAAEKmaAiRVg_query;
                        yVmAAEKmaAiRVg_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FUM1mvx7mwY36LeimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "BbFcTOW9lbzZ.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "18", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "BbFcTOW9lbzZ.0.end", "externalVertex" : qUnion([NREbWkrQgHaZRL_query]), "externalVertexEdge" : qUnion([yVmAAEKmaAiRVg_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var LBfFRoqfPRcxZE_query;
                        LBfFRoqfPRcxZE_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FUM1mvx7mwY36LeimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "BbFcTOW9lbzZ.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "19", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "BbFcTOW9lbzZ.0", "externalSecond" : qUnion([LBfFRoqfPRcxZE_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "s2flfRC0iR5T.coinc2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "23", "name" : "", "localFirst" : "oIG5Z9zvqesY.0.end", "localSecond" : "lxBsLoOUtATJ.0.end", "sketchToolType" : SketchToolType.TRIM });
                    }
                    {
                        skConstraint(sketch, "lc5Qxyb78I0e.trimCoi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "24", "name" : "", "localFirst" : "BbFcTOW9lbzZ.0.end", "localSecond" : "oIG5Z9zvqesY.0.start", "sketchToolType" : SketchToolType.TRIM });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "25", "name" : "", "localFirst" : "CuZRpFUqOEyJ.1.end", "localSecond" : "CuZRpFUqOEyJ.0.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "26", "name" : "", "localFirst" : "CuZRpFUqOEyJ.6.end", "localSecond" : "CuZRpFUqOEyJ.0.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "27", "name" : "", "localFirst" : "CuZRpFUqOEyJ.4.end", "localSecond" : "CuZRpFUqOEyJ.3.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "28", "name" : "", "localFirst" : "CuZRpFUqOEyJ.2.end", "localSecond" : "CuZRpFUqOEyJ.1.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi4", { "constraintType" : ConstraintType.COINCIDENT, "index" : "29", "name" : "", "localFirst" : "CuZRpFUqOEyJ.3.end", "localSecond" : "CuZRpFUqOEyJ.2.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi5", { "constraintType" : ConstraintType.COINCIDENT, "index" : "30", "name" : "", "localFirst" : "CuZRpFUqOEyJ.5.start", "localSecond" : "CuZRpFUqOEyJ.4.start", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.coi6", { "constraintType" : ConstraintType.COINCIDENT, "index" : "31", "name" : "", "localFirst" : "CuZRpFUqOEyJ.6.start", "localSecond" : "CuZRpFUqOEyJ.5.end", "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.distance", { "constraintType" : ConstraintType.DISTANCE, "index" : "2", "name" : "", "localFirst" : "oIG5Z9zvqesY.0", "localSecond" : "CuZRpFUqOEyJ.6", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(lookup('clearence') * 3), 'expression' : "#clearence*3" }.value, "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "labelRatio" : 0.500000000000013, "labelDistance" : -9.204427421461888E-20 * meter, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.5.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "1", "name" : "", "localOffset" : "CuZRpFUqOEyJ.6", "localSecondOffset" : "CuZRpFUqOEyJ.5", "localMaster" : "oIG5Z9zvqesY.0", "localSecond" : "BbFcTOW9lbzZ.0", "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "halfSpace2" : DimensionHalfSpace.RIGHT, "halfSpace3" : DimensionHalfSpace.LEFT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.4.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "2", "name" : "", "localOffset" : "CuZRpFUqOEyJ.6", "localSecondOffset" : "CuZRpFUqOEyJ.4", "localMaster" : "oIG5Z9zvqesY.0", "localSecond" : "tNXQsmDrTJoM.0", "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.3.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "3", "name" : "", "localOffset" : "CuZRpFUqOEyJ.6", "localSecondOffset" : "CuZRpFUqOEyJ.3", "localMaster" : "oIG5Z9zvqesY.0", "localSecond" : "qruFmO3BugAk.0", "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.2.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "4", "name" : "", "localOffset" : "CuZRpFUqOEyJ.6", "localSecondOffset" : "CuZRpFUqOEyJ.2", "localMaster" : "oIG5Z9zvqesY.0", "localSecond" : "LpoUvZ3pRANO.0", "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.1.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "5", "name" : "", "localOffset" : "CuZRpFUqOEyJ.6", "localSecondOffset" : "CuZRpFUqOEyJ.1", "localMaster" : "oIG5Z9zvqesY.0", "localSecond" : "rSObQ1allih6.0", "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "CuZRpFUqOEyJ.0.offset", { "constraintType" : ConstraintType.OFFSET, "index" : "6", "name" : "", "localOffset" : "CuZRpFUqOEyJ.6", "localSecondOffset" : "CuZRpFUqOEyJ.0", "localMaster" : "oIG5Z9zvqesY.0", "localSecond" : "lxBsLoOUtATJ.0", "halfSpace0" : DimensionHalfSpace.RIGHT, "halfSpace1" : DimensionHalfSpace.LEFT, "halfSpace2" : DimensionHalfSpace.LEFT, "halfSpace3" : DimensionHalfSpace.RIGHT, "sketchToolType" : SketchToolType.OFFSET });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.firstSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "32", "name" : "", "localFirst" : "nWpK9kXWoxOO.bottom.start", "localSecond" : "wY7iiZOTKeyT.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.perpendicular", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "nWpK9kXWoxOO.top", "localSecond" : "nWpK9kXWoxOO.left" });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "4", "name" : "", "localFirst" : "nWpK9kXWoxOO.bottom", "localSecond" : "nWpK9kXWoxOO.top" });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.parallel.2", { "constraintType" : ConstraintType.PARALLEL, "index" : "5", "name" : "", "localFirst" : "nWpK9kXWoxOO.left", "localSecond" : "nWpK9kXWoxOO.right" });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "3", "name" : "", "localFirst" : "nWpK9kXWoxOO.top" });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.corner0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "33", "name" : "", "localFirst" : "nWpK9kXWoxOO.bottom.start", "localSecond" : "nWpK9kXWoxOO.left.start" });
                    }
                    {
                        skConstraint(sketch, "nWpK9kXWoxOO.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "34", "name" : "", "localFirst" : "nWpK9kXWoxOO.bottom.end", "localSecond" : "nWpK9kXWoxOO.right.start" });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.visualSharp.coincidentB", { "constraintType" : ConstraintType.COINCIDENT, "index" : "35", "name" : "", "localFirst" : "kIktEJq3T4qS.0.visualSharp", "localSecond" : "nWpK9kXWoxOO.left", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.visualSharp.coincident", { "constraintType" : ConstraintType.COINCIDENT, "index" : "36", "name" : "", "localFirst" : "kIktEJq3T4qS.0.visualSharp", "localSecond" : "nWpK9kXWoxOO.top", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.filletArc.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "37", "name" : "", "localFirst" : "kIktEJq3T4qS.0.filletArc.start", "localSecond" : "nWpK9kXWoxOO.top.start", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.filletArc.endSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "38", "name" : "", "localFirst" : "kIktEJq3T4qS.0.filletArc.end", "localSecond" : "nWpK9kXWoxOO.left.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.tangentA", { "constraintType" : ConstraintType.TANGENT, "index" : "5", "name" : "", "localFirst" : "nWpK9kXWoxOO.top", "localSecond" : "kIktEJq3T4qS.0.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.tangentB", { "constraintType" : ConstraintType.TANGENT, "index" : "6", "name" : "", "localFirst" : "nWpK9kXWoxOO.left", "localSecond" : "kIktEJq3T4qS.0.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.0.radius", { "constraintType" : ConstraintType.RADIUS, "index" : "2", "name" : "", "localFirst" : "kIktEJq3T4qS.0.filletArc", "length" : 4.999999999999999 * millimeter, "radiusDisplay" : RadiusDisplay.RADIAL, "labelRatio" : 0.015000000000000145, "labelAngle" : 2.356194490192345 * radian, "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.visualSharp.coincidentB", { "constraintType" : ConstraintType.COINCIDENT, "index" : "39", "name" : "", "localFirst" : "kIktEJq3T4qS.1.visualSharp", "localSecond" : "nWpK9kXWoxOO.right", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.visualSharp.coincident", { "constraintType" : ConstraintType.COINCIDENT, "index" : "40", "name" : "", "localFirst" : "kIktEJq3T4qS.1.visualSharp", "localSecond" : "nWpK9kXWoxOO.top", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.filletArc.startSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "41", "name" : "", "localFirst" : "kIktEJq3T4qS.1.filletArc.start", "localSecond" : "nWpK9kXWoxOO.right.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.filletArc.endSnap", { "constraintType" : ConstraintType.COINCIDENT, "index" : "42", "name" : "", "localFirst" : "kIktEJq3T4qS.1.filletArc.end", "localSecond" : "nWpK9kXWoxOO.top.end", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.tangentA", { "constraintType" : ConstraintType.TANGENT, "index" : "7", "name" : "", "localFirst" : "nWpK9kXWoxOO.top", "localSecond" : "kIktEJq3T4qS.1.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.tangentB", { "constraintType" : ConstraintType.TANGENT, "index" : "8", "name" : "", "localFirst" : "nWpK9kXWoxOO.right", "localSecond" : "kIktEJq3T4qS.1.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "kIktEJq3T4qS.1.equal", { "constraintType" : ConstraintType.EQUAL, "index" : "2", "name" : "", "localFirst" : "kIktEJq3T4qS.1.filletArc", "localSecond" : "kIktEJq3T4qS.0.filletArc", "sketchToolType" : SketchToolType.FILLET });
                    }
                    {
                        skConstraint(sketch, "fTgVf70xSpSk", { "constraintType" : ConstraintType.COINCIDENT, "index" : "43", "name" : "", "localFirst" : "nWpK9kXWoxOO.right", "localSecond" : "VZHpsYs9F7xc.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "bYQC33p1fnND", { "constraintType" : ConstraintType.EQUAL, "index" : "3", "name" : "", "localFirst" : "nWpK9kXWoxOO.right", "localSecond" : "VZHpsYs9F7xc.right" });
                    }
                    {
                        skConstraint(sketch, "9iM3h1JBV87Z", { "constraintType" : ConstraintType.EQUAL, "index" : "4", "name" : "", "localFirst" : "wY7iiZOTKeyT.right", "localSecond" : "nWpK9kXWoxOO.left" });
                    }
                    {
                        skConstraint(sketch, "E8nrgs1TrEdo", { "constraintType" : ConstraintType.EQUAL, "index" : "5", "name" : "", "localFirst" : "nWpK9kXWoxOO.right", "localSecond" : "wY7iiZOTKeyT.right" });
                    }
                    {
                        skConstraint(sketch, "AHXxUZOQtupl", { "constraintType" : ConstraintType.PARALLEL, "index" : "6", "name" : "", "localFirst" : "VZHpsYs9F7xc.right", "localSecond" : "nWpK9kXWoxOO.right" });
                    }
                    skSetInitialGuess(sketch, initialGuessFh4cNJJwbB8Yvhd_1);
                    skSolve(sketch);
                }
            };
        try(features.Fh4cNJJwbB8Yvhd_1(id));
        features.FDXmzN90CQKlAhU_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var zcmHEJtmHvjsPu_query;
                    zcmHEJtmHvjsPu_query=qCompressed(1.0,"&3e7$eJydkt1y2jAQhV9me4kHyX/40hiRGAJOVyoTc5MxlgqaBnBsE+q3j2zSlkzqTid31q7Ot2eP/GXswteTKpuFywkFqatsv9HbU1br42GS1VlIFvRjRzSF4iMQyX1yl9yk5lMdal1rVYVeSKOhoW1AqlK/KDktj/uukl0uNa14nAH7feAOsMkNM5Kdrupj2bzhI2ShiJOlaRwLVXaTYzmmEMuQcEIsD6Y7J1/OZufNeJS+7OQjOetSJQUP4LndqgNJ4HMmottHthSxSLmC6oeq893FQCx5btmwWt8WVVoFU/9nXh8LdNFDH0cYRLmZNZCWD3pflPpQY859iBf3GC/FhHTbeui0G/4R4QZzlKj4gNiWC6Xe7moctlkiQYp2SC8poROayqhHnFvECmBEt4Gbru/0ar4i3/XTk6rDMkc38rkHK4aCPbzpCDXeAjC+GHIWCSTuf46B6LTGYvrtOWHNzDN3SH7FRCInA3KlvBRtpM4vfi96QBw4p77W60TMVSM+QxlQYiy6/VKTP1LSG7A9bLsfl+rkSG2T02fZ/3TcN/b6WXoBjokugF7jfzXc/RQOTMOIve+9AnPlIpw=",id);
                    var hYwTuEJzyqSONj_query;
                    hYwTuEJzyqSONj_query=qCompressed(1.0,"&389$eJyNUsty2jAU/ZnbJR4k/MBLY0RqUnB6pSahm4yxRKzhYWNEUv99ZRM6aQtpd1f36Lw0+jTy4OtR1c3M44SC1Idsu9TPx8zocjfOTBaRGf0bEU2l+BBEepd+SW8WdlQ7o41Wh8iPaNyf+XwJUtX6RclJXW7txuPZ6VLTkkcZsF8H7gIb3zBLKfTBlHXzJh8ji0SSzi1QVqrunBM5opDIiHBCHB8mhZvPp9PX5Wi4eCnkE3nVtUorHsK+bdUJSeC3TMSfn9hcJGLBFRzWyuTFKUAiee4QiI/fsZp826esmfrYb2sjQYqDiHaFPHQju+l3o4c+BjjEEJeYo0RlJTzYPVS34frxofyRprV+Lgx6ccB9uGco2OOJEOc2eU86AehtVeudwdxmTeaCIWexGPfI/7j1iO+4sFEra4HEfUOJb2ESjMk7RrvjASSzO7QmSMKz/AfKAzBl9YcGUvdM9tGO+fUnyq8+EXFCWCdrw6b7gXD3vL/Sm40yUZ1fqIFk1aopa/uPLPR6FnqtJqU2TY+6QC5bI8kuua7O4kjzj/FBcBHvvoQLkyhmv2M/AZM/ChY=",id);
                    var tSAHSojlNFAIjK_query;
                    tSAHSojlNFAIjK_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 2" }
                    extrude(context, id + "FDXmzN90CQKlAhU_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([zcmHEJtmHvjsPu_query, hYwTuEJzyqSONj_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : true, "depth" : { 'value' : try(6 * millimeter), 'expression' : "6 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([tSAHSojlNFAIjK_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FDXmzN90CQKlAhU_1(id));
        features.FZ4ouP8OV8JYafg_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFZ4ouP8OV8JYafg_2 = { "tT2fSRrbWcKg.0.0" : [-2.6594599165052477E-17, -5.040937531796971E-18, 1.0, 0.0, 0.013500000000000002, -1.0, -2.9692468395470284, -1.766323669928301], "tT2fSRrbWcKg.0.1" : [-0.013300000000000011, -0.008657583690279086, 1.9145801440416378E-15, -1.0, -0.006342416309721036, 0.006342416309720912], "tT2fSRrbWcKg.0.2" : [-0.008300000000000002, -0.015000000000000067, 1.0, 0.0, 0.004999999999999999, -1.0, -3.141592653589807, -1.5707963267949012], "tT2fSRrbWcKg.0.3" : [-0.004149999999999998, -0.02, 1.0, 1.1957446257441988E-33, -0.004150000000000026, 0.012449999999999965], "tT2fSRrbWcKg.0.4" : [0.008299999999999978, -0.015000000000000078, 1.0, 0.0, 0.005000000000000009, -1.0, -1.5707963267948988, 1.6306400674182025E-14], "tT2fSRrbWcKg.0.5" : [0.01329999999999997, -0.008657583690279058, -1.4012870921493027E-33, 1.0, -0.006342416309720938, 0.006342416309721011], "tT2fSRrbWcKg.0.6" : [-3.1798769592982896E-17, -2.2220118833346594E-18, 1.0, 0.0, 0.013500000000000002, -1.0, -1.3752689836614884, -0.1723458140427644], "tT2fSRrbWcKg.0.7" : [0.0020114160330502247, -0.014301765881653463, -0.5000000000000006, -0.8660254037844385, -0.0012228320661004512, 0.0012228320661004512], "tT2fSRrbWcKg.0.8" : [0.0013999999999999993, -0.016084529946162072, -2.9960250007914747E-16, -1.0, -7.237604307034073E-4, 7.237604307034039E-4], "tT2fSRrbWcKg.0.9" : [6.999999999999997E-4, -0.017212435565298216, -0.8660254037844385, -0.5000000000000003, -8.082903768654778E-4, 8.082903768654735E-4], "tT2fSRrbWcKg.0.10" : [-6.999999999999983E-4, -0.017212435565298213, -0.8660254037844386, 0.5000000000000002, -8.082903768654774E-4, 8.082903768654796E-4], "tT2fSRrbWcKg.0.11" : [-0.0014000000000000024, -0.016084529946162072, -1.4012870921493027E-33, 1.0, -7.237604307034004E-4, 7.237604307034021E-4], "tT2fSRrbWcKg.0.12" : [-0.0020114160330502256, -0.014301765881653473, -0.5000000000000001, 0.8660254037844386, -0.0012228320661004446, 0.0012228320661004527], "xHPwqZ80SZu0.0.0" : [-3.1916453552468934E-17, -3.796475313163123E-18, 1.0, 0.0, 0.0133, -1.0], "aSCgEtLtaDmd" : [-0.013300000000000027, -0.0011575836902790277, -9.714451465470122E-16, 1.0, -0.0011575836902790286, 0.001157583690279011], "C4vxEKrL6U7i" : [0.013299999999999968, -0.0011575836902790227, 3.608224830031759E-16, 1.0, -0.001157583690279024, 0.001157583690279014], "fhxvoX3AddK0" : [-0.013300000000000029, 0.0011575836902790204, -1.4985728380111127E-15, 1.0, -0.0011575836902790193, 0.0011575836902790195], "7ZzYZlY4fQzO" : [0.013299999999999968, 0.0011575836902790147, 0.0, -1.0, -0.0011575836902790234, 0.0011575836902790234], "Xr7wxXZhcJ5S.0" : [-4.567655740079735E-17, -4.390416228305668E-18, 1.0, 0.0, 0.013500000000000002, -1.0, 0.17234581404276417, 2.9692468395470284], "nBVdFlKHpXtO.0" : [-3.1916453552468934E-17, -3.796475313163123E-18, 1.0, 0.0, 0.0133, -1.0], "aSCgEtLtaDmd.endSnap0" : [3.1415926535897927], "aSCgEtLtaDmd.endSnap1" : [3.1415926535897927], "C4vxEKrL6U7i.endSnap0" : [3.8857805861880484E-16], "C4vxEKrL6U7i.endSnap1" : [3.8857805861880484E-16] };
                    {
                    }
                    var xDDgufxJXSNqCs_query;
                    xDDgufxJXSNqCs_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                    annotation { "Feature Name" : "Sketch 3" }
                    var sketch = newSketch(context, id + "FZ4ouP8OV8JYafg_2", { "sketchPlane" : qUnion([xDDgufxJXSNqCs_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skArc(sketch, "tT2fSRrbWcKg.0.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.1", { "construction" : false, "index" : "1" });
                    skArc(sketch, "tT2fSRrbWcKg.0.2", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.3", { "construction" : false, "index" : "2" });
                    skArc(sketch, "tT2fSRrbWcKg.0.4", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.5", { "construction" : false, "index" : "3" });
                    skArc(sketch, "tT2fSRrbWcKg.0.6", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.7", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.8", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.9", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.10", { "construction" : false, "index" : "7" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.11", { "construction" : false, "index" : "8" });
                    skLineSegment(sketch, "tT2fSRrbWcKg.0.12", { "construction" : false, "index" : "9" });
                    skCircle(sketch, "xHPwqZ80SZu0.0.0", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "aSCgEtLtaDmd", { "construction" : false, "index" : "10" });
                    skLineSegment(sketch, "C4vxEKrL6U7i", { "construction" : false, "index" : "11" });
                    skLineSegment(sketch, "fhxvoX3AddK0", { "construction" : false, "index" : "12" });
                    skLineSegment(sketch, "7ZzYZlY4fQzO", { "construction" : false, "index" : "13" });
                    skArc(sketch, "Xr7wxXZhcJ5S.0", { "construction" : false, "index" : "6" });
                    skCircle(sketch, "nBVdFlKHpXtO.0", { "construction" : false, "index" : "7" });
                    {
                        var oOQtvKmsCnCdov_query;
                        oOQtvKmsCnCdov_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightC0M5R4R5R6R7R8RaRbRcRdSc.1$CuZRpFUqOEyJ6R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var tEeCWPnwqJUCPF_query;
                        tEeCWPnwqJUCPF_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var jFVpacmxGCoYUA_query;
                        jFVpacmxGCoYUA_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXDBwFLaghtgmK9GJc/HYlhJrGrAji1D311cG2slMD72ttG/37Tfvy2oGj2dl+tjnxAOpu+JY6tdzYXVzCgtbUC/2/u2IvlWcfIUUo02U0Ic8ZHuWhCwJMr6ExuhXfSreOkqCSTzjBaiT1bYfplYFsL8PPgUWbhgvodadbcztcwEBMiqiNHGNplXmahnJlQeRpIQTMvZhXU+rZLu9lKtF9lHLnFy0UWnr3N8HnOsiCXzHRPAtZ4mIRMYVdD+UrerbAZHk1ZhAcH7Gdn14T1m/9R1rCVIZ/aHk2jTHK4CPxMMXnFASe0jceSLdpw/pJnPlFUyrjnrUG1id9F5McYY+znGBBZZYoeQj4jm/iVs1DXzuw3eGgj3dREHpwEbVeA762Bp9slg6lCgRDDkLREj+v74az+CSzbV+TsVO9cKFUNvBDMniLiWDlpThiHyaHz75HKJ4j87PAb6AwAP7FOkfsVPpjtvCWHG/2EWxhHX4dPyVLCfB4+6N1oecNC37ac1ZKrfYhUn3+ZDyb+eKwhk=",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.0.start", "externalVertex" : qUnion([oOQtvKmsCnCdov_query]), "externalVertexEdge" : qUnion([qCoEdge(tEeCWPnwqJUCPF_query, jFVpacmxGCoYUA_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var zArpOMRwJGPCKh_query;
                        zArpOMRwJGPCKh_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ0C0M5R4R5R6R7R8RaRbRcRdS-12.1$6R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var oyyezBtfGYTOmh_query;
                        oyyezBtfGYTOmh_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var jBrMquRIoTYlHB_query;
                        jBrMquRIoTYlHB_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXDBwFLaghtgmK9GJc/HYlhJrGrAji1D311cG2slMD72ttG/37Tfvy2oGj2dl+tjnxAOpu+JY6tdzYXVzCgtbUC/2/u2IvlWcfIUUo02U0Ic8ZHuWhCwJMr6ExuhXfSreOkqCSTzjBaiT1bYfplYFsL8PPgUWbhgvodadbcztcwEBMiqiNHGNplXmahnJlQeRpIQTMvZhXU+rZLu9lKtF9lHLnFy0UWnr3N8HnOsiCXzHRPAtZ4mIRMYVdD+UrerbAZHk1ZhAcH7Gdn14T1m/9R1rCVIZ/aHk2jTHK4CPxMMXnFASe0jceSLdpw/pJnPlFUyrjnrUG1id9F5McYY+znGBBZZYoeQj4jm/iVs1DXzuw3eGgj3dREHpwEbVeA762Bp9slg6lCgRDDkLREj+v74az+CSzbV+TsVO9cKFUNvBDMniLiWDlpThiHyaHz75HKJ4j87PAb6AwAP7FOkfsVPpjtvCWHG/2EWxhHX4dPyVLCfB4+6N1oecNC37ac1ZKrfYhUn3+ZDyb+eKwhk=",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.0.end", "externalVertex" : qUnion([zArpOMRwJGPCKh_query]), "externalVertexEdge" : qUnion([qCoEdge(oyyezBtfGYTOmh_query, jBrMquRIoTYlHB_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var TBmfXKRBosvbAE_query;
                        TBmfXKRBosvbAE_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var gkDnPMELlcrtjJ_query;
                        gkDnPMELlcrtjJ_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXDBwFLaghtgmK9GJc/HYlhJrGrAji1D311cG2slMD72ttG/37Tfvy2oGj2dl+tjnxAOpu+JY6tdzYXVzCgtbUC/2/u2IvlWcfIUUo02U0Ic8ZHuWhCwJMr6ExuhXfSreOkqCSTzjBaiT1bYfplYFsL8PPgUWbhgvodadbcztcwEBMiqiNHGNplXmahnJlQeRpIQTMvZhXU+rZLu9lKtF9lHLnFy0UWnr3N8HnOsiCXzHRPAtZ4mIRMYVdD+UrerbAZHk1ZhAcH7Gdn14T1m/9R1rCVIZ/aHk2jTHK4CPxMMXnFASe0jceSLdpw/pJnPlFUyrjnrUG1id9F5McYY+znGBBZZYoeQj4jm/iVs1DXzuw3eGgj3dREHpwEbVeA762Bp9slg6lCgRDDkLREj+v74az+CSzbV+TsVO9cKFUNvBDMniLiWDlpThiHyaHz75HKJ4j87PAb6AwAP7FOkfsVPpjtvCWHG/2EWxhHX4dPyVLCfB4+6N1oecNC37ac1ZKrfYhUn3+ZDyb+eKwhk=",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.0", "externalSecond" : qUnion([qCoEdge(TBmfXKRBosvbAE_query, gkDnPMELlcrtjJ_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.1.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.0.start", "localSecond" : "tT2fSRrbWcKg.0.1.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var IaEWKtiYOBZMGx_query;
                        IaEWKtiYOBZMGx_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var eMXVouDJSwIdRQ_query;
                        eMXVouDJSwIdRQ_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var EJpUDqqQzVqAII_query;
                        EJpUDqqQzVqAII_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.1.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.1.end", "externalVertex" : qUnion([IaEWKtiYOBZMGx_query]), "externalVertexEdge" : qUnion([qCoEdge(eMXVouDJSwIdRQ_query, EJpUDqqQzVqAII_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var AdSrUMIkHNgDxs_query;
                        AdSrUMIkHNgDxs_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var CTrZVvVCjASWIw_query;
                        CTrZVvVCjASWIw_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.1.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.1", "externalSecond" : qUnion([qCoEdge(AdSrUMIkHNgDxs_query, CTrZVvVCjASWIw_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.2.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.1.end", "localSecond" : "tT2fSRrbWcKg.0.2.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var pULvXYxQdzGsES_query;
                        pULvXYxQdzGsES_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$wY7iiZOTKeyTtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var fLqhiBGpZwJqwn_query;
                        fLqhiBGpZwJqwn_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var dxFBOgemJMAuMa_query;
                        dxFBOgemJMAuMa_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.2.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.2.end", "externalVertex" : qUnion([pULvXYxQdzGsES_query]), "externalVertexEdge" : qUnion([qCoEdge(fLqhiBGpZwJqwn_query, dxFBOgemJMAuMa_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var BXxMSxVlUihASC_query;
                        BXxMSxVlUihASC_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var VwRLHlsXzqudMy_query;
                        VwRLHlsXzqudMy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.2.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.2", "externalSecond" : qUnion([qCoEdge(BXxMSxVlUihASC_query, VwRLHlsXzqudMy_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.3.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.2.end", "localSecond" : "tT2fSRrbWcKg.0.3.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var hiGzsXjdDhfVIn_query;
                        hiGzsXjdDhfVIn_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var FTTteGBcDQmdjv_query;
                        FTTteGBcDQmdjv_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var IhPBgdGUOuBfYM_query;
                        IhPBgdGUOuBfYM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.-13$wY7iiZOTKeyTR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.3.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.3.end", "externalVertex" : qUnion([hiGzsXjdDhfVIn_query]), "externalVertexEdge" : qUnion([qCoEdge(FTTteGBcDQmdjv_query, IhPBgdGUOuBfYM_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var PJipZwiozpLYoi_query;
                        PJipZwiozpLYoi_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var MHPfySFQfiGQte_query;
                        MHPfySFQfiGQte_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.-13$wY7iiZOTKeyTR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.3.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "9", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.3", "externalSecond" : qUnion([qCoEdge(PJipZwiozpLYoi_query, MHPfySFQfiGQte_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.4.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.3.end", "localSecond" : "tT2fSRrbWcKg.0.4.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var kkKHtcFgflgLhY_query;
                        kkKHtcFgflgLhY_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var KgXgYcoiqLsTcV_query;
                        KgXgYcoiqLsTcV_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var wEgUxmmGjQqDAs_query;
                        wEgUxmmGjQqDAs_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV1filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.4.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.4.end", "externalVertex" : qUnion([kkKHtcFgflgLhY_query]), "externalVertexEdge" : qUnion([qCoEdge(KgXgYcoiqLsTcV_query, wEgUxmmGjQqDAs_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var WDrTsUnxuSmyLT_query;
                        WDrTsUnxuSmyLT_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var YfiDmzXpAWfKSr_query;
                        YfiDmzXpAWfKSr_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV1filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.4.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.4", "externalSecond" : qUnion([qCoEdge(WDrTsUnxuSmyLT_query, YfiDmzXpAWfKSr_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.5.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.4.end", "localSecond" : "tT2fSRrbWcKg.0.5.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var tBmBjQEUizvxkP_query;
                        tBmBjQEUizvxkP_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightC0M5R4R5R6R7R8RaRbRcRdSc.1$CuZRpFUqOEyJ6R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var jYfDmIcxNuhPSU_query;
                        jYfDmIcxNuhPSU_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var yCCSDzXPfFKRkm_query;
                        yCCSDzXPfFKRkm_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.5.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.5.end", "externalVertex" : qUnion([tBmBjQEUizvxkP_query]), "externalVertexEdge" : qUnion([qCoEdge(jYfDmIcxNuhPSU_query, yCCSDzXPfFKRkm_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var EXsBoulEsClFTu_query;
                        EXsBoulEsClFTu_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var zhOAxoEFKVePoB_query;
                        zhOAxoEFKVePoB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.5.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.5", "externalSecond" : qUnion([qCoEdge(EXsBoulEsClFTu_query, zhOAxoEFKVePoB_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var kHiamwLOTEVmIM_query;
                        kHiamwLOTEVmIM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ5C0M5R4R5R6R7R8RaRbRcRdS-12.1$6R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var EZfUWfPMCNMnLi_query;
                        EZfUWfPMCNMnLi_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var lIJCIFHHDcBAfl_query;
                        lIJCIFHHDcBAfl_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXGzgKGyZmASbrEQmzsVjW0qsacCOLJKQX18ZaCczPfS20r7dt9+8H0sf7o/KnDYBJx5I3Zf7Sr8cS6vbQ1Taknob79+OOHWKk5+QYbJKUnpXRGzL0oilYc4X0Br9og/la09JONn4vAR1sNqehqllCezvg0+BRSvGK2h0b1tz+ZxDiIyKJEtdo+2UOVsmculBIinhhIwDiJtpna7XH9Vynr83siAf2qisc+5vA855kQR+y0R4U7BUJCLnCvpfytbN5YBE8npMIDw+YRfv3jJ2WgeOtQKpjH5XMjbt/gwQIPHwGSeUbDwk7jyRbbO7bJW78gymVU896g2sTnotpuhjgDOcY4kV1ij5iHjOz3erpmHAA3hgKNjjRRRWDmxUj2eg953RB4uVQ0lSwZCzUEQj8v/99diHh6ebrs/7RTz7rF0KjR3ckMyvUjJoSRWRb+PDH59Bstmi83OAzyBwx75F+kfsVLrntjRWXC92USwgjh73X+liEt7fvtJmV5C2Y5/WHKVyi12YdFsMKf8G00bCAw==",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.6.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.6.start", "externalVertex" : qUnion([kHiamwLOTEVmIM_query]), "externalVertexEdge" : qUnion([qCoEdge(EZfUWfPMCNMnLi_query, lIJCIFHHDcBAfl_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.6.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.5.end", "localSecond" : "tT2fSRrbWcKg.0.6.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var OwhUJTFboUJSDi_query;
                        OwhUJTFboUJSDi_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var OTsDUdLTlmaJDA_query;
                        OTsDUdLTlmaJDA_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXGzgKGyZmASbrEQmzsVjW0qsacCOLJKQX18ZaCczPfS20r7dt9+8H0sf7o/KnDYBJx5I3Zf7Sr8cS6vbQ1Taknob79+OOHWKk5+QYbJKUnpXRGzL0oilYc4X0Br9og/la09JONn4vAR1sNqehqllCezvg0+BRSvGK2h0b1tz+ZxDiIyKJEtdo+2UOVsmculBIinhhIwDiJtpna7XH9Vynr83siAf2qisc+5vA855kQR+y0R4U7BUJCLnCvpfytbN5YBE8npMIDw+YRfv3jJ2WgeOtQKpjH5XMjbt/gwQIPHwGSeUbDwk7jyRbbO7bJW78gymVU896g2sTnotpuhjgDOcY4kV1ij5iHjOz3erpmHAA3hgKNjjRRRWDmxUj2eg953RB4uVQ0lSwZCzUEQj8v/99diHh6ebrs/7RTz7rF0KjR3ckMyvUjJoSRWRb+PDH59Bstmi83OAzyBwx75F+kfsVLrntjRWXC92USwgjh73X+liEt7fvtJmV5C2Y5/WHKVyi12YdFsMKf8G00bCAw==",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.6.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.6", "externalSecond" : qUnion([qCoEdge(OwhUJTFboUJSDi_query, OTsDUdLTlmaJDA_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.7.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.6.start", "localSecond" : "tT2fSRrbWcKg.0.7.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rDJYHYZKBiiRuP_query;
                        rDJYHYZKBiiRuP_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ4C0M5R4R5R6R7R8RaRbRcRdS-12.1$5R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var RRsqgccpBDswzT_query;
                        RRsqgccpBDswzT_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var vDYDoemuSDxOXT_query;
                        vDYDoemuSDxOXT_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ5R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.7.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.7.end", "externalVertex" : qUnion([rDJYHYZKBiiRuP_query]), "externalVertexEdge" : qUnion([qCoEdge(RRsqgccpBDswzT_query, vDYDoemuSDxOXT_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var iTLxTlMLCbbdNQ_query;
                        iTLxTlMLCbbdNQ_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var KYOXmBtTrQEOvs_query;
                        KYOXmBtTrQEOvs_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ5R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.7.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "17", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.7", "externalSecond" : qUnion([qCoEdge(iTLxTlMLCbbdNQ_query, KYOXmBtTrQEOvs_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.8.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.7.end", "localSecond" : "tT2fSRrbWcKg.0.8.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var IRaZZxqwtPAaJv_query;
                        IRaZZxqwtPAaJv_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ3C0M5R4R5R6R7R8RaRbRcRdS-12.1$4R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var rnnxSmVZrLnLgt_query;
                        rnnxSmVZrLnLgt_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var lKyTIhpIJlvTWW_query;
                        lKyTIhpIJlvTWW_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ4R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.8.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "18", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.8.end", "externalVertex" : qUnion([IRaZZxqwtPAaJv_query]), "externalVertexEdge" : qUnion([qCoEdge(rnnxSmVZrLnLgt_query, lKyTIhpIJlvTWW_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var FpGYbbAAuKfcey_query;
                        FpGYbbAAuKfcey_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var ltFDGVqZYmMmXB_query;
                        ltFDGVqZYmMmXB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ4R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.8.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "19", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.8", "externalSecond" : qUnion([qCoEdge(FpGYbbAAuKfcey_query, ltFDGVqZYmMmXB_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.9.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.8.end", "localSecond" : "tT2fSRrbWcKg.0.9.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var zDKXGwkWXYGBPm_query;
                        zDKXGwkWXYGBPm_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ2C0M5R4R5R6R7R8RaRbRcRdS-12.1$3R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var uwjhDFGfjVdIMw_query;
                        uwjhDFGfjVdIMw_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var gLnAPJUaybqcPI_query;
                        gLnAPJUaybqcPI_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ3R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.9.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "20", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.9.end", "externalVertex" : qUnion([zDKXGwkWXYGBPm_query]), "externalVertexEdge" : qUnion([qCoEdge(uwjhDFGfjVdIMw_query, gLnAPJUaybqcPI_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var wHHszvZpDqocok_query;
                        wHHszvZpDqocok_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var EGZhtoKcQHqaib_query;
                        EGZhtoKcQHqaib_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ3R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.9.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "21", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.9", "externalSecond" : qUnion([qCoEdge(wHHszvZpDqocok_query, EGZhtoKcQHqaib_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.10.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.9.end", "localSecond" : "tT2fSRrbWcKg.0.10.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var dhskzRZSPUbgOW_query;
                        dhskzRZSPUbgOW_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ1C0M5R4R5R6R7R8RaRbRcRdS-12.1$2R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var mDsZKcCPEhrILf_query;
                        mDsZKcCPEhrILf_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var AEqMSWVuYJhBIp_query;
                        AEqMSWVuYJhBIp_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ2R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.10.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "22", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.10.end", "externalVertex" : qUnion([dhskzRZSPUbgOW_query]), "externalVertexEdge" : qUnion([qCoEdge(mDsZKcCPEhrILf_query, AEqMSWVuYJhBIp_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var urJhWbvdebcqoW_query;
                        urJhWbvdebcqoW_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var WpUYTCPKihvUOA_query;
                        WpUYTCPKihvUOA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ2R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.10.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "23", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.10", "externalSecond" : qUnion([qCoEdge(urJhWbvdebcqoW_query, WpUYTCPKihvUOA_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.11.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.10.end", "localSecond" : "tT2fSRrbWcKg.0.11.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var cJrxjiphkfBain_query;
                        cJrxjiphkfBain_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ0C0M5R4R5R6R7R8RaRbRcRdS-12.1$1R4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var AHSAueWxoHUDkf_query;
                        AHSAueWxoHUDkf_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var XbkifakExtpDLh_query;
                        XbkifakExtpDLh_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ1R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.11.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "24", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "tT2fSRrbWcKg.0.11.end", "externalVertex" : qUnion([cJrxjiphkfBain_query]), "externalVertexEdge" : qUnion([qCoEdge(AHSAueWxoHUDkf_query, XbkifakExtpDLh_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rGYVcepzcqcTYY_query;
                        rGYVcepzcqcTYY_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var cLFJQktRANXzpB_query;
                        cLFJQktRANXzpB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ1R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.11.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "25", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.11", "externalSecond" : qUnion([qCoEdge(rGYVcepzcqcTYY_query, cLFJQktRANXzpB_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.12.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.11.end", "localSecond" : "tT2fSRrbWcKg.0.12.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "tT2fSRrbWcKg.0.12.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "13", "name" : "", "localFirst" : "tT2fSRrbWcKg.0.0.end", "localSecond" : "tT2fSRrbWcKg.0.12.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var NVwyTwztuxrdaB_query;
                        NVwyTwztuxrdaB_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtYzrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfrW2ePA==",id);
                        var SyvbtxCobmbwid_query;
                        SyvbtxCobmbwid_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ0R4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "tT2fSRrbWcKg.0.12.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "26", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "tT2fSRrbWcKg.0.12", "externalSecond" : qUnion([qCoEdge(NVwyTwztuxrdaB_query, SyvbtxCobmbwid_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var tZXBGRTTszSNHS_query;
                        tZXBGRTTszSNHS_query=qCompressed(1.0,"&1be$eJx9UE1zgjAQ/TPbYx2CgHiMISitgE0Yp56YQKJm2gpCtNBfX9CZXjrtcfe9fR/7sHDh5aKaPvY4skHqVnwU+nARRlenQBiBUWz/RrK+VhxNIWXRMkrwOg/ohiYBTciOz6Fq9EGfxHuLHWLFLhegTkabfrxaCKA/A3eABkvKCzjq1lTNfekDYRRnUZoMQFWr5mYZyYUNkcSIIzTxIAxIcRbbfdpPty8U59anblRaD+7nsc5NSAJ/phlZ5TTJomzHFbRvypTHe4BI8nKC4Np+xU/yulmp1rfGuMxhLvPYjPlMsIKVTPJHZA9M9A9qA/oLLoG/kk60e+J2omMO8YbaISZ05PEZ6JYb0ZiQ+aS4t5tDyGQz2x09FszPa9vNraqmnWkuUrFi/A/e5KPCN9AXjlg=",id);
                        var PiQZoODIpcqccU_query;
                        PiQZoODIpcqccU_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartFR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "xHPwqZ80SZu0.0.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "27", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "xHPwqZ80SZu0.0.0", "externalSecond" : qUnion([qCoEdge(tZXBGRTTszSNHS_query, PiQZoODIpcqccU_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "aSCgEtLtaDmd.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "14", "name" : "", "localFirst" : "aSCgEtLtaDmd.start", "localSecond" : "tT2fSRrbWcKg.0.0.start" });
                    }
                    {
                        var RFVyIKdhVWLqOM_query;
                        RFVyIKdhVWLqOM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartFR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "aSCgEtLtaDmd.endSnap0", { "constraintType" : ConstraintType.TANGENT, "index" : "1", "name" : "", "localFirst" : "aSCgEtLtaDmd", "externalSecond" : qUnion([RFVyIKdhVWLqOM_query]) });
                    }
                    {
                        skConstraint(sketch, "aSCgEtLtaDmd.endSnap1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "15", "name" : "", "localFirst" : "aSCgEtLtaDmd.end", "localSecond" : "xHPwqZ80SZu0.0.0" });
                    }
                    {
                        skConstraint(sketch, "C4vxEKrL6U7i.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "16", "name" : "", "localFirst" : "C4vxEKrL6U7i.start", "localSecond" : "tT2fSRrbWcKg.0.5.end" });
                    }
                    {
                        var FKrULRFpZcBIEE_query;
                        FKrULRFpZcBIEE_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartFR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "C4vxEKrL6U7i.endSnap0", { "constraintType" : ConstraintType.TANGENT, "index" : "2", "name" : "", "localFirst" : "C4vxEKrL6U7i", "externalSecond" : qUnion([FKrULRFpZcBIEE_query]) });
                    }
                    {
                        skConstraint(sketch, "C4vxEKrL6U7i.endSnap1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "17", "name" : "", "localFirst" : "C4vxEKrL6U7i.end", "localSecond" : "xHPwqZ80SZu0.0.0" });
                    }
                    {
                        skConstraint(sketch, "fhxvoX3AddK0.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "18", "name" : "", "localFirst" : "fhxvoX3AddK0.start", "localSecond" : "aSCgEtLtaDmd.end" });
                    }
                    {
                        var XtdigndJwTYJWl_query;
                        XtdigndJwTYJWl_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ6C0M5R4R5R6R7R8RaRbRcRdSc.4$nWpK9kXWoxOOleftR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        skConstraint(sketch, "fhxvoX3AddK0.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "19", "name" : "", "localFirst" : "fhxvoX3AddK0.end", "externalSecond" : qUnion([XtdigndJwTYJWl_query]) });
                    }
                    {
                        var AecUaWEZstZldB_query;
                        AecUaWEZstZldB_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ6C0M5R4R5R6R7R8RaRbRcRdSc.5$nWpK9kXWoxOOrightR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        skConstraint(sketch, "7ZzYZlY4fQzO.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "20", "name" : "", "localFirst" : "7ZzYZlY4fQzO.start", "externalSecond" : qUnion([AecUaWEZstZldB_query]) });
                    }
                    {
                        skConstraint(sketch, "7ZzYZlY4fQzO.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "21", "name" : "", "localFirst" : "7ZzYZlY4fQzO.end", "localSecond" : "C4vxEKrL6U7i.end" });
                    }
                    {
                        var EKQHSWJhqHxxzM_query;
                        EKQHSWJhqHxxzM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ6C0M5R4R5R6R7R8RaRbRcRdSc.5$nWpK9kXWoxOOrightR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var WZHQBEetKasoHj_query;
                        WZHQBEetKasoHj_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var sWJudEyJNZxuFj_query;
                        sWJudEyJNZxuFj_query=qCompressed(1.0,"&26e$eJyNUV1zokAQ/DNzj1ouh4iPKyweGsHMrhe9F4qPNWxFgcCaxPz6WzCXSlVe7m12umd6evvHYgr3F9leNw4nFhSqS8+ZerykWtWVn+qUWhvrOyKujeTkJ8QYLsOI3iU+27LIZ5F34HOoW/WoqvTUUeJNNlOegqy00td+apEC+3xwG5i/ZDyDUnW6bm9NFzxkVIRxZIC6ke0gGRYLC8KCEk7I2IGgtPNotXrNFu7hpSwS8qpaGTdG/bm3MywqgK+Z8H4lLBKhOHAJ3ZPUeXk7ICx4PibgXf5gE+yeY3ZdOcZrBoVs1YssgrY+DwYcJBYecULJxkJizhPxNr6LlwdTDsaU7KhFrd6roVJDHkobp+jgDF1MMcMce70pVA/Nev60f6jf4tj8U6nR9hzuwG+Ggu1vA15mbI7y8QzUuWlVpTEzxsJIMOTME/6I/I/aiLhjG07yaCSQuB8o6WGS+eTLRN/jMwg3WzQixuMRBO7Yl1T/kQ1LdVynrQ4+zjRpzCHw9+f3aD7x7tcnWu4SUjfsTbeXQprFJk+6Tfqg/wJbmcOU",id);
                        skConstraint(sketch, "Xr7wxXZhcJ5S.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "28", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "Xr7wxXZhcJ5S.0.start", "externalVertex" : qUnion([EKQHSWJhqHxxzM_query]), "externalVertexEdge" : qUnion([qCoEdge(WZHQBEetKasoHj_query, sWJudEyJNZxuFj_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var djqoItIcZGiyWD_query;
                        djqoItIcZGiyWD_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ6C0M5R4R5R6R7R8RaRbRcRdSc.4$nWpK9kXWoxOOleftR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var WKmiofxTwBAhAi_query;
                        WKmiofxTwBAhAi_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var HUidcuofLFivNi_query;
                        HUidcuofLFivNi_query=qCompressed(1.0,"&26e$eJyNUV1zokAQ/DNzj1ouh4iPKyweGsHMrhe9F4qPNWxFgcCaxPz6WzCXSlVe7m12umd6evvHYgr3F9leNw4nFhSqS8+ZerykWtWVn+qUWhvrOyKujeTkJ8QYLsOI3iU+27LIZ5F34HOoW/WoqvTUUeJNNlOegqy00td+apEC+3xwG5i/ZDyDUnW6bm9NFzxkVIRxZIC6ke0gGRYLC8KCEk7I2IGgtPNotXrNFu7hpSwS8qpaGTdG/bm3MywqgK+Z8H4lLBKhOHAJ3ZPUeXk7ICx4PibgXf5gE+yeY3ZdOcZrBoVs1YssgrY+DwYcJBYecULJxkJizhPxNr6LlwdTDsaU7KhFrd6roVJDHkobp+jgDF1MMcMce70pVA/Nev60f6jf4tj8U6nR9hzuwG+Ggu1vA15mbI7y8QzUuWlVpTEzxsJIMOTME/6I/I/aiLhjG07yaCSQuB8o6WGS+eTLRN/jMwg3WzQixuMRBO7Yl1T/kQ1LdVynrQ4+zjRpzCHw9+f3aD7x7tcnWu4SUjfsTbeXQprFJk+6Tfqg/wJbmcOU",id);
                        skConstraint(sketch, "Xr7wxXZhcJ5S.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "29", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "Xr7wxXZhcJ5S.0.end", "externalVertex" : qUnion([djqoItIcZGiyWD_query]), "externalVertexEdge" : qUnion([qCoEdge(WKmiofxTwBAhAi_query, HUidcuofLFivNi_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var wLYSZcckbgfFSb_query;
                        wLYSZcckbgfFSb_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var GcbuJPvGilqxXe_query;
                        GcbuJPvGilqxXe_query=qCompressed(1.0,"&26e$eJyNUV1zokAQ/DNzj1ouh4iPKyweGsHMrhe9F4qPNWxFgcCaxPz6WzCXSlVe7m12umd6evvHYgr3F9leNw4nFhSqS8+ZerykWtWVn+qUWhvrOyKujeTkJ8QYLsOI3iU+27LIZ5F34HOoW/WoqvTUUeJNNlOegqy00td+apEC+3xwG5i/ZDyDUnW6bm9NFzxkVIRxZIC6ke0gGRYLC8KCEk7I2IGgtPNotXrNFu7hpSwS8qpaGTdG/bm3MywqgK+Z8H4lLBKhOHAJ3ZPUeXk7ICx4PibgXf5gE+yeY3ZdOcZrBoVs1YssgrY+DwYcJBYecULJxkJizhPxNr6LlwdTDsaU7KhFrd6roVJDHkobp+jgDF1MMcMce70pVA/Nev60f6jf4tj8U6nR9hzuwG+Ggu1vA15mbI7y8QzUuWlVpTEzxsJIMOTME/6I/I/aiLhjG07yaCSQuB8o6WGS+eTLRN/jMwg3WzQixuMRBO7Yl1T/kQ1LdVynrQ4+zjRpzCHw9+f3aD7x7tcnWu4SUjfsTbeXQprFJk+6Tfqg/wJbmcOU",id);
                        skConstraint(sketch, "Xr7wxXZhcJ5S.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "30", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Xr7wxXZhcJ5S.0", "externalSecond" : qUnion([qCoEdge(wLYSZcckbgfFSb_query, GcbuJPvGilqxXe_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var hkYHEfyPaTHsJx_query;
                        hkYHEfyPaTHsJx_query=qCompressed(1.0,"&1be$eJx9UE1zgjAQ/TPbYx2CgHiMISqtgE0Yp56YQKJm2gqGaKG/vqIzvXTa4+57+z72YebDy1mZPgk4ckHqVnyUen8WVtfHSFiBUeL+RvK+URyNIWPxIk7xqojomqYRTcmWT6E2eq+P4r3FHnESnwtQR6ttP1zNBNCfgXtAowXlJRx0a2tzX4ZAGMV5nKVXoG6UuVnGcuZCLDHiCI0CmEekPInNLuvHmxeKC+dTG5U1V/fTUOcmJIE/05wsC5rmcb7lCto3ZavDPUAseTVCcGm/kid5WS9VGzpDXOYxnwVswkImWMkqJvkjcq9M9A/qAvoLroC/kk60O+J3omMeCa6155jQgccnoFtuhbE5C0l5bzeFOZNmsj0ELJqeVq5fOHVDO2vOUrFy+A9eF4PCN9LvjmY=",id);
                        var xBUSabOyvcmGWR_query;
                        xBUSabOyvcmGWR_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$SXCxasfC5xaxR4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "nBVdFlKHpXtO.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "31", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "nBVdFlKHpXtO.0", "externalSecond" : qUnion([qCoEdge(hkYHEfyPaTHsJx_query, xBUSabOyvcmGWR_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    skSetInitialGuess(sketch, initialGuessFZ4ouP8OV8JYafg_2);
                    skSolve(sketch);
                }
            };
        try(features.FZ4ouP8OV8JYafg_2(id));
        features.FNtbSOrrXSkvlZc_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var NPqvsFFcutijMR_query;
                    NPqvsFFcutijMR_query=qCompressed(1.0,"&313$eJyNkV1T4yAUhv8Me9lMoPnyMiVUs/1IPaBue+PQgJVx2lRK1f77Jenq1NHOesMAL897znv4NYjR9V7bwyTmmCBldnK9NKu9dKbZFNLJHE/IV0UctppnSFSzalxdzv1Wb5xxRu/yJCc09G5LpLQ1L1oNbbPubuTx0aGFBxKxjwOPECsumUcezc419vDPngLLRVlNvdBste0ql2pAUKlyzDEOEjRcRM1+llW32e+5fFjdk1djdbXlF+i5TdUZKcRHTNCrezYVpZhzjXZP2tWPxwZKxesABz0cISfIAwe7vKtHqxBiSCCFDC5o7av1VJAis95as3FQ8xSVkxmUU1HgY16IuvUDgiXUoEDzHu635gFGyYmKiZdxH3D8Yzw9jydn8bqD23BvV7PX50UW8sU+hLD9VsBAoJ+T9w5yAiQ854Mkpyvmxk4WawUxTXmCbhkI9uekJT92PxIGnFFR9PDPjGn08sZGdpzcpMY/INFpRhL7jN8EJ+m7ORDyH11+O7guQ4SGOWWftb9HIOfQ",id);
                    var zTOFQmdGjBBTNo_query;
                    zTOFQmdGjBBTNo_query=qCompressed(1.0,"&2db$eJyNkcty4jAQRX9GWUJZwi+WwhaJw8Ok5aSwNylhCVDNgIkQr3x9jElSycwwlV2r7+nWvdJNz0MPO2VOI49jgqTeitVML3bC6modCysoHpG/ley0UTxEWTpJh+ltXpdqbbXVaktdSiJn5PMZksrovZJ9U63qjsfFBTqdh3sCsc8DdxGLb1k9stRbW5nT+/oIGM2SdFwL1UaZ5uZE9ghKJMUc47aP+oVb7SZh+hTe52K+eCYHbVS64V30ck7VLJKID1gW3T2zcZZkOVdo+0vZcnkxkEhetnG7hV10vJscXorQ4cXOccA5RwcMBDqUNKE8cGkHsNOUHvgQQAhdmEEJEhQvkeDRgtmhFfFKXoXmy+O+mnaolAMHvCjgPnpikLHphYzKOltLtgOkVxuj1xbKOk0yzhhwFmUx/pmVyN0f2cAM/cdAX4WC4jUvfufu/OE1rQH8QeCwRnA3buEvY+cmD1AymkDtBkjnwwhg9w8MSPhVJ85/9Wv2mj+ZmuBwnBbL8t7j/9iCZ80TuqhPI/ZdewNGx93A",id);
                    annotation { "Feature Name" : "Extrude 3" }
                    extrude(context, id + "FNtbSOrrXSkvlZc_2", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([NPqvsFFcutijMR_query, zTOFQmdGjBBTNo_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : true, "depth" : { 'value' : try(2 * millimeter), 'expression' : "2 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FNtbSOrrXSkvlZc_2(id));
        features.FlsymDcoQzRMJ9Q_3 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var wTzJOhuLSPpDVD_query;
                    wTzJOhuLSPpDVD_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    var oIlDtlwiUBQDwP_query;
                    oIlDtlwiUBQDwP_query=qCompressed(1.0,"&1e6$eJx1UMtygkAQ/JnJMZSLgHLksSgaQXfXJHiheGzJVlQQlij5+oBU5ZLyONM93T39Yuuwa3ndbXSKVMhFk5xTcWwTKcqLm8jEQhv1P8K6ilM0hZD4Cz+w3mIXb3Hg4sCJqAllLY7ikpwaS3cmvXAC/CKF7IYrOwH8N1ANsLvANIVCNLKsx+UcHIIt5odBD5QVrx+Wfm6r4OcWoggpBniFlgWr1S2159F3kcfoJmoeVr37dXjnIZQDXWPmLGMcMJ9FlEPzxWVWjAH8nGbKFN4Py6qJGtOb3TNZVkNgohGdGGRG5iQhKclITl+RqujQ/1XIJ4xMee0LuUUzIQ4hW/OOPSUicNoDqbz9NcTdSn9qafZMg2iO0fdkh240Epx07MAEz/08/wTmxNmtT1axj1FZ4bus25yTtC+dfuAti4fDXxggm3U=",id);
                    var vHMKnbynwJBvtK_query;
                    vHMKnbynwJBvtK_query=qCompressed(1.0,"&215$eJx9kUtzgjAUhf/M7bKOUbCyhBAtWkETHKUbhkeUjMgzVOmvL8hMNx27TO53zj05eTFU2DW8ajcqQxOIRR1cQ3FuAinyzAxkoKPN5O/EbQvO0BQcai0tW//wTbIltkls7DEN8kqcRRaktT7D4844AJ5JIdteZQRAfg9MAWIuCQshEbXMq+FyDpgS3bUcuxvkBa8eK63YmIAV64ghNJrBIlEie7W6hcbc+0piH91ExZ2i2172z3kYxcDWxMXvPrFdy/UYh/rCZZQMAayYRSMEuPmkxWJfOqRdPeJShap0Rt/onAY0pBHtuSlkh2KtXY6H/O44Mi+ekK9IHSmQ8pP8B1ChKyh5RnShRhpcrIskq3LqKiUbn0SacqlX0VPTXvSKOCCq4FlXq+GY3gDhcKhMg4V5vH7b2hjv1qme7H2UF+QuqybmNOz+iB3I1vV74Q8U4KnC",id);
                    var ChAsalUmYjUNEZ_query;
                    ChAsalUmYjUNEZ_query=qCompressed(1.0,"&212$eJyFkdtygjAQhl8mvSxjKCJeQohKVaAJrYUbJkDEjAcwBA9vX5CZ3nScXu7+3+6/hxdnDD5aLu/rMYU6KETDjpkoW6ZEdXKZYjZc63+V6F5zCt9AQLy559ur1MUh9l3so5hOQSVFKU7s0NgmGnWNGeAnJdS9r3IYwL8BNQB255hmYCcaVckhaQFEsB15gd8JVc3lw9IrHB14hQ0phJoJZolRtaEVfFnvMduWqX4Vkgd1537u13k0KgBd4ggtUuxHXhRTDpo9V/luGMAraK5B7bVbQ0X6lhKZbfJlOepHJgYZE5NMiEUYyUhOCvoK9Z7VIDD/JSZPiPyh9463RXg9J9aIJu0zwxwwikqsVoq5x+IphIzLDS/lyvycCGIgs7upE7jxwKFsuNcUzHyV0UDKb7q/HJI81asa35RsC06y7kF0g8Mo7Qt/AOpdpoE=",id);
                    var tXpDAmcqUmqRwL_query;
                    tXpDAmcqUmqRwL_query=qCompressed(1.0,"&1ca$eJx1UMtygjAU/Zl0WQcQFJc8oqIVaMK0wIYJJEpGKxiCol9fkJluOi7vvefc83izDfDZMnHfGVjVAOUN+cn5oSWSV2eXSGKpO+3/JbrXDKtTECBv5fnWR+bCEPou9J0EL0Al+IGfyamxdEfpHxPAzpLL+8CyCYB/A9YBdFcQ56DkjazEuDSBg6AVeYHfH6qaiaekR20NeNRSsapOZmCZ6lUbmsGXuUnI/pBpNy5YUPfqlyHO8xEFeAsjZ51BP/KiBDPQHJksytGAR3ExUSfvfYxuHd4uqangtFWUwTLSkYFmaI5MRFCOCtRjwb7srlU8tSjdvgbN00eSnhJ9//kIXoGemrGY37o4LYuNgZHuzPou7MBNRqyTjzkXYOnLHAdCxPh4PaVFplU17KRoKUN5Xyz+hmGUDcRfWraUaw==",id);
                    annotation { "Feature Name" : "Boolean 1" }
                    booleanBodies(context, id + "FlsymDcoQzRMJ9Q_3", { "operationType" : BooleanOperationType.UNION, "tools" : qUnion([wTzJOhuLSPpDVD_query, oIlDtlwiUBQDwP_query, vHMKnbynwJBvtK_query, ChAsalUmYjUNEZ_query, tXpDAmcqUmqRwL_query]), "targets" : qUnion([]), "offset" : false, "offsetAll" : false, "entitiesToOffset" : qUnion([]), "offsetDistance" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "reFillet" : false, "keepTools" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FlsymDcoQzRMJ9Q_3(id));
        features.FioAivFVS4NfN2K_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var qlBWNFnRuSyYOz_query;
                    qlBWNFnRuSyYOz_query=qCompressed(1.0,"&21b$eJyFkElzgkAQhf9M56jlEAQ84jAoUcFMk0Uv1LCIUy7oMLj8+4hW5ZKycux+X/frfi/DPrw3hbrOLCQG5LIWu1SWjdCy2ntCC5fMjL9KfD0USF4h4sEoCN1p4rE5Cz0W0gUOoFKylHuxrV2L9mZ9FFDstdTXdmoogP0WaALzRgxTWMtaV+rRdIBy5sZBFN6E6lCou2WQDw0IcpcgIV0L/KVZNXMn+nTeFmJVJsZZqiI63NyP7Tv3RTnghMV0nLAwDuIFFlBvCp2tHwcEOWZd0u3c3tCxsUKu0q9sUvbak7nJ+9ziNne44CnPeI4dYrRsl4D1L2E/IbK73jpexvPzcen0cNk8M8xAIC2Znmrh7fKnEDVPFzZRU+vDltyk1i1T36Ws5dAGWaMWSvvcoekjugH4oU4xUuobN6ftMkuM6sAuWjV5wdM2fHeetBt+ANb6qTo=",id);
                    var ZmlEanUpwcoDoD_query;
                    ZmlEanUpwcoDoD_query=qCompressed(1.0,"&1d3$eJx1UMuOgjAU/ZnOcgwgL5cViqIjYEsmwIYUitLoCJbi6+sHNJnNxOW999zz+pgbYNtX4r4xiaoBxjv6U/B9TyVvTi6VFKob7f8lvrcVUacgxP7CD+BX7qIIBS4KnJTMQCP4np/osYO6o2wMQkF1klzex685BehvIDpA7gKRAtS8k414LW3gYARjPwyGQ9NW4inps7kGfAZVoqoTE3iZ3vSRHX7bq5Tu9rl25aIK20H9PMZ5EjFA1ih2ljkKYj9OSQW6QyXL+mXAZ6ScqJPPIcZtGV3Pma2QrFeU0TLWsYFNbGEbU1zgEg9YsKtvlyaZQsbW70FW9kizY6rvto/wHeipmQjrekuyulwZBOuOOXThQQeNWGIB3hFJhfSw7RSvyDPgBbIgoRAJOVyOWZlrTYtuUvSswsVYGozykeEXpDaXJA==",id);
                    var grmTUyrpKATreI_query;
                    grmTUyrpKATreI_query=qCompressed(1.0,"&1be$eJx9UE1zgjAQ/TPbYx2CgHiMISqtgE0Yp56YQKJm2gqGaKG/vqIzvXTa4+57+z72YebDy1mZPgk4ckHqVnyUen8WVtfHSFiBUeL+RvK+URyNIWPxIk7xqojomqYRTcmWT6E2eq+P4r3FHnESnwtQR6ttP1zNBNCfgXtAowXlJRx0a2tzX4ZAGMV5nKVXoG6UuVnGcuZCLDHiCI0CmEekPInNLuvHmxeKC+dTG5U1V/fTUOcmJIE/05wsC5rmcb7lCto3ZavDPUAseTVCcGm/kid5WS9VGzpDXOYxnwVswkImWMkqJvkjcq9M9A/qAvoLroC/kk60O+J3omMeCa6155jQgccnoFtuhbE5C0l5bzeFOZNmsj0ELJqeVq5fOHVDO2vOUrFy+A9eF4PCN9LvjmY=",id);
                    var jYrihcDmBzabco_query;
                    jYrihcDmBzabco_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 4" }
                    extrude(context, id + "FioAivFVS4NfN2K_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([qlBWNFnRuSyYOz_query, ZmlEanUpwcoDoD_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_SURFACE, "oppositeDirection" : false, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([grmTUyrpKATreI_query]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([jYrihcDmBzabco_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FioAivFVS4NfN2K_1(id));
        features.FfxU24AcySJ6ksl_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var RFgenHePnqJNqu_query;
                    RFgenHePnqJNqu_query=qCompressed(1.0,"&26e$eJyNUV1zokAQ/DNzj1ouh4iPKyweGsHMrhe9F4qPNWxFgcCaxPz6WzCXSlVe7m12umd6evvHYgr3F9leNw4nFhSqS8+ZerykWtWVn+qUWhvrOyKujeTkJ8QYLsOI3iU+27LIZ5F34HOoW/WoqvTUUeJNNlOegqy00td+apEC+3xwG5i/ZDyDUnW6bm9NFzxkVIRxZIC6ke0gGRYLC8KCEk7I2IGgtPNotXrNFu7hpSwS8qpaGTdG/bm3MywqgK+Z8H4lLBKhOHAJ3ZPUeXk7ICx4PibgXf5gE+yeY3ZdOcZrBoVs1YssgrY+DwYcJBYecULJxkJizhPxNr6LlwdTDsaU7KhFrd6roVJDHkobp+jgDF1MMcMce70pVA/Nev60f6jf4tj8U6nR9hzuwG+Ggu1vA15mbI7y8QzUuWlVpTEzxsJIMOTME/6I/I/aiLhjG07yaCSQuB8o6WGS+eTLRN/jMwg3WzQixuMRBO7Yl1T/kQ1LdVynrQ4+zjRpzCHw9+f3aD7x7tcnWu4SUjfsTbeXQprFJk+6Tfqg/wJbmcOU",id);
                    var epAThhFiXDGFsw_query;
                    epAThhFiXDGFsw_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXGzgKGyZmASbrEQmzsVjW0qsacCOLJKQX18ZaCczPfS20r7dt9+8H0sf7o/KnDYBJx5I3Zf7Sr8cS6vbQ1Taknob79+OOHWKk5+QYbJKUnpXRGzL0oilYc4X0Br9og/la09JONn4vAR1sNqehqllCezvg0+BRSvGK2h0b1tz+ZxDiIyKJEtdo+2UOVsmculBIinhhIwDiJtpna7XH9Vynr83siAf2qisc+5vA855kQR+y0R4U7BUJCLnCvpfytbN5YBE8npMIDw+YRfv3jJ2WgeOtQKpjH5XMjbt/gwQIPHwGSeUbDwk7jyRbbO7bJW78gymVU896g2sTnotpuhjgDOcY4kV1ij5iHjOz3erpmHAA3hgKNjjRRRWDmxUj2eg953RB4uVQ0lSwZCzUEQj8v/99diHh6ebrs/7RTz7rF0KjR3ckMyvUjJoSRWRb+PDH59Bstmi83OAzyBwx75F+kfsVLrntjQ2vl7solhAHD3uv9LFJLy/faXNriBtxz6tOUrlFrsw6bYYUv4N0G7B9Q==",id);
                    var DNrsrrOBUdOWSO_query;
                    DNrsrrOBUdOWSO_query=qCompressed(1.0,"&26b$eJyFkUFz2jAQhf/M9giDXDBwFLZMDcEmK9GJc/HYlhJrGrAji1D311cG2slMD72ttG/37Tfvy2oGj2dl+p3PiQdSd8Wx1K/nwurmFBa2oN7O+7cj+lZx8hVSjNdxQh/ykO1ZErIkyPgSGqNf9al46ygJJrsZL0CdrLb9MLUqgP198CmwcM14CbXubGNunwsIkFERp4lrNK0yV8tYrjyIJSWckLEPUT2tks3mUq4W2Uctc3LRRqWtc38fcK6LJPAtE8G3nCUiFhlX0P1QtqpvB8SSV2MCwfkZ2+jwnrJ+4zvWEqQy+kPJyDTHK4CPxMMXnFCy85C480S6Tx/SdebKK5hWHfWoN7A66b2Y4gx9nOMCCyyxQslHxHN+E7dqGvjch+8MBXu6iYLSgY2q8Rz0sTX6ZLF0KHEiGHIWiJD8f301nsElm2v9nIqt6oULobaDGZLFXUoGLSnDEfk0P3zyOcS7PTo/B/gCAg/sU6R/xE6lO24LY6P7xS6KJUTh0/FXspwEj9s3Wh9y0rTspzVnqdxiFybd50PKvwHkssIL",id);
                    var WKHHQcFKQXMwgj_query;
                    WKHHQcFKQXMwgj_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$vszMJdvPHes85R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var IlqKXqOXQWzEoC_query;
                    IlqKXqOXQWzEoC_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$vszMJdvPHes84R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var XvzInpraRpvzeA_query;
                    XvzInpraRpvzeA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$vszMJdvPHes81R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var XgfCRAZHYgltJA_query;
                    XgfCRAZHYgltJA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$vszMJdvPHes80R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var RaxHypItSDHaLf_query;
                    RaxHypItSDHaLf_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.2$vszMJdvPHes811R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var YaKLoVOFUACwXN_query;
                    YaKLoVOFUACwXN_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.2$vszMJdvPHes810R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var rZguyaPrsEXtek_query;
                    rZguyaPrsEXtek_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FDCbqaVfOy3VQEA_0wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$vszMJdvPHes89R4R5R6R7S7$isStartTR8CbA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRbS8$CAP_EDGE",id);
                    var nNwqWWmHPtMyOH_query;
                    nNwqWWmHPtMyOH_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ0R4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    var qHmGHtkjtxKCGN_query;
                    qHmGHtkjtxKCGN_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ1R4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    var zAIiFoddRiDXsA_query;
                    zAIiFoddRiDXsA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ2R4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    var pSZrMeSYVydXCE_query;
                    pSZrMeSYVydXCE_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ3R4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    var OTqnJOviGcyOTD_query;
                    OTqnJOviGcyOTD_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ4R4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    var YMCDwjpvoYtPnz_query;
                    YMCDwjpvoYtPnz_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$CuZRpFUqOEyJ5R4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Chamfer 1" }
                    chamfer(context, id + "FfxU24AcySJ6ksl_1", { "entities" : qUnion([RFgenHePnqJNqu_query, epAThhFiXDGFsw_query, DNrsrrOBUdOWSO_query, WKHHQcFKQXMwgj_query, IlqKXqOXQWzEoC_query, XvzInpraRpvzeA_query, XgfCRAZHYgltJA_query, RaxHypItSDHaLf_query, YaKLoVOFUACwXN_query, rZguyaPrsEXtek_query, nNwqWWmHPtMyOH_query, qHmGHtkjtxKCGN_query, zAIiFoddRiDXsA_query, pSZrMeSYVydXCE_query, OTqnJOviGcyOTD_query, YMCDwjpvoYtPnz_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.4 * millimeter), 'expression' : "0.4 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FfxU24AcySJ6ksl_1(id));
        features.FwvPRVbHjLv7x4a_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFwvPRVbHjLv7x4a_1 = { "RuULxiUE9Q1i.0.0" : [0.01329999999999997, -0.008657583690279058, -1.4012870921493027E-33, 1.0, -0.006342416309721018, 0.023657583690279135], "RuULxiUE9Q1i.0.1" : [0.00829999999999997, 0.015000000000000074, 1.0, 0.0, 0.004999999999999998, -1.0, 3.469446951953616E-16, 1.5707963267948963], "RuULxiUE9Q1i.0.2" : [-3.006404611700609E-17, 0.020000000000000077, -1.0, -1.1957446257442002E-33, -0.0083, 0.0083], "RuULxiUE9Q1i.0.3" : [-0.008300000000000031, 0.015000000000000078, 1.0, 0.0, 0.0049999999999999975, -1.0, 1.5707963267948963, 3.141592653589793], "RuULxiUE9Q1i.0.4" : [-0.013300000000000011, -0.008657583690279086, 1.9145801440416378E-15, -1.0, -0.023657583690279163, 0.00634241630972099], "RuULxiUE9Q1i.0.5" : [-0.008300000000000002, -0.015000000000000067, 1.0, 0.0, 0.004999999999999999, -1.0, -3.1415926535897913, -1.5707963267948966], "RuULxiUE9Q1i.0.6" : [-0.004149999999999998, -0.02, 1.0, 1.1957446257441988E-33, -0.0041500000000000035, 0.012449999999999982], "RuULxiUE9Q1i.0.7" : [0.008299999999999978, -0.015000000000000078, 1.0, 0.0, 0.005000000000000009, -1.0, -1.5707963267948957, 3.469446951953609E-16] };
                    {
                    }
                    var YOzajzycKEkDvm_query;
                    YOzajzycKEkDvm_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                    annotation { "Feature Name" : "Sketch 5" }
                    var sketch = newSketch(context, id + "FwvPRVbHjLv7x4a_1", { "sketchPlane" : qUnion([YOzajzycKEkDvm_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "RuULxiUE9Q1i.0.0", { "construction" : false, "index" : "1" });
                    skArc(sketch, "RuULxiUE9Q1i.0.1", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "RuULxiUE9Q1i.0.2", { "construction" : false, "index" : "2" });
                    skArc(sketch, "RuULxiUE9Q1i.0.3", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "RuULxiUE9Q1i.0.4", { "construction" : false, "index" : "3" });
                    skArc(sketch, "RuULxiUE9Q1i.0.5", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "RuULxiUE9Q1i.0.6", { "construction" : false, "index" : "4" });
                    skArc(sketch, "RuULxiUE9Q1i.0.7", { "construction" : false, "index" : "4" });
                    {
                        var PzOUOevsOexbMi_query;
                        PzOUOevsOexbMi_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var tJBxUfeoqXsNDC_query;
                        tJBxUfeoqXsNDC_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var IzwefKJuUFtiuZ_query;
                        IzwefKJuUFtiuZ_query=qCompressed(1.0,"&2c5$eJyFkE9zqjAUxb9M3rIdgyCw5E+waAW9oa24YRBSyYiGF6JVP31BR2fe66LL5N57zu+cP66BFgcmzzODrlHJJD+yMpBi5+jeYDaiWEMlb/Pdmm8OueJi7+cqd/BM+zlJzg2jeIhiCMdh5LxmPpmTyCeRl1IbCck3fJ/XrYM7YYPmiO0VV+f+ys0ReTyojog/Jh1NxVsl5O3TQh4QJwnjqBuIhsmrZVi6GgpLB1OMn0coqPQimky+1q6VHqsyw19csrjp3P/2Ea9CJaJTkngvGYmSMEkpQ+2WqaK6AYQlLZ4N9L56adq0tQPzVHTclQIDRmCCRU3EW6pyqRKwveJmbKPAX+4ukT3wFtPaqd4yLBpyUvJQMih6dGee9Zn6RgH37YEGQ9BvVdy1wYY1FFAC6xiesI72H83U3i4/xCmOH0tY75wBj7pNbP4meCd8YihY6eIwt+J3a5Lmn5tMu1shTz+eyFS+jt5M/q/N4xxbKIjUmsZSLun2WK+K6/3vAKANHj7m6pKu6lT/XFz+j6OZV7Wf4F21dXve+YVYXGA2sRfZUDSuEDXL9121BpoRGJNvea3cwg==",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.0.start", "externalVertex" : qUnion([PzOUOevsOexbMi_query]), "externalVertexEdge" : qUnion([qCoEdge(tJBxUfeoqXsNDC_query, IzwefKJuUFtiuZ_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var stnxadkrHraZHN_query;
                        stnxadkrHraZHN_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS1filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var DbIfiEeDMmIdPr_query;
                        DbIfiEeDMmIdPr_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var mJTmbirvIIqSpn_query;
                        mJTmbirvIIqSpn_query=qCompressed(1.0,"&2c5$eJyFkE9zqjAUxb9M3rIdgyCw5E+waAW9oa24YRBSyYiGF6JVP31BR2fe66LL5N57zu+cP66BFgcmzzODrlHJJD+yMpBi5+jeYDaiWEMlb/Pdmm8OueJi7+cqd/BM+zlJzg2jeIhiCMdh5LxmPpmTyCeRl1IbCck3fJ/XrYM7YYPmiO0VV+f+ys0ReTyojog/Jh1NxVsl5O3TQh4QJwnjqBuIhsmrZVi6GgpLB1OMn0coqPQimky+1q6VHqsyw19csrjp3P/2Ea9CJaJTkngvGYmSMEkpQ+2WqaK6AYQlLZ4N9L56adq0tQPzVHTclQIDRmCCRU3EW6pyqRKwveJmbKPAX+4ukT3wFtPaqd4yLBpyUvJQMih6dGee9Zn6RgH37YEGQ9BvVdy1wYY1FFAC6xiesI72H83U3i4/xCmOH0tY75wBj7pNbP4meCd8YihY6eIwt+J3a5Lmn5tMu1shTz+eyFS+jt5M/q/N4xxbKIjUmsZSLun2WK+K6/3vAKANHj7m6pKu6lT/XFz+j6OZV7Wf4F21dXve+YVYXGA2sRfZUDSuEDXL9121BpoRGJNvea3cwg==",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.0.end", "externalVertex" : qUnion([stnxadkrHraZHN_query]), "externalVertexEdge" : qUnion([qCoEdge(DbIfiEeDMmIdPr_query, mJTmbirvIIqSpn_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var aFxkNNHBsKCwRH_query;
                        aFxkNNHBsKCwRH_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var eMbAHXansSROrN_query;
                        eMbAHXansSROrN_query=qCompressed(1.0,"&2c5$eJyFkE9zqjAUxb9M3rIdgyCw5E+waAW9oa24YRBSyYiGF6JVP31BR2fe66LL5N57zu+cP66BFgcmzzODrlHJJD+yMpBi5+jeYDaiWEMlb/Pdmm8OueJi7+cqd/BM+zlJzg2jeIhiCMdh5LxmPpmTyCeRl1IbCck3fJ/XrYM7YYPmiO0VV+f+ys0ReTyojog/Jh1NxVsl5O3TQh4QJwnjqBuIhsmrZVi6GgpLB1OMn0coqPQimky+1q6VHqsyw19csrjp3P/2Ea9CJaJTkngvGYmSMEkpQ+2WqaK6AYQlLZ4N9L56adq0tQPzVHTclQIDRmCCRU3EW6pyqRKwveJmbKPAX+4ukT3wFtPaqd4yLBpyUvJQMih6dGee9Zn6RgH37YEGQ9BvVdy1wYY1FFAC6xiesI72H83U3i4/xCmOH0tY75wBj7pNbP4meCd8YihY6eIwt+J3a5Lmn5tMu1shTz+eyFS+jt5M/q/N4xxbKIjUmsZSLun2WK+K6/3vAKANHj7m6pKu6lT/XFz+j6OZV7Wf4F21dXve+YVYXGA2sRfZUDSuEDXL9121BpoRGJNvea3cwg==",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.0", "externalSecond" : qUnion([qCoEdge(aFxkNNHBsKCwRH_query, eMbAHXansSROrN_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.1.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.0.end", "localSecond" : "RuULxiUE9Q1i.0.1.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var TRNcYYXbomgAgQ_query;
                        TRNcYYXbomgAgQ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS1filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var RnZIukfTMgTDYm_query;
                        RnZIukfTMgTDYm_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var yPpkyjZRJbYMwR_query;
                        yPpkyjZRJbYMwR_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS1filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.1.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.1.end", "externalVertex" : qUnion([TRNcYYXbomgAgQ_query]), "externalVertexEdge" : qUnion([qCoEdge(RnZIukfTMgTDYm_query, yPpkyjZRJbYMwR_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var XzTafGxLftgVSz_query;
                        XzTafGxLftgVSz_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var SNqairVqeKGUzA_query;
                        SNqairVqeKGUzA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS1filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.1.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.1", "externalSecond" : qUnion([qCoEdge(XzTafGxLftgVSz_query, SNqairVqeKGUzA_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.2.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.1.end", "localSecond" : "RuULxiUE9Q1i.0.2.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var oQmGTpOXxXJgvU_query;
                        oQmGTpOXxXJgvU_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS0filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var qSffYUhMgFnRHs_query;
                        qSffYUhMgFnRHs_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var ZbGBOdklNHspzc_query;
                        ZbGBOdklNHspzc_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.2.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.2.end", "externalVertex" : qUnion([oQmGTpOXxXJgvU_query]), "externalVertexEdge" : qUnion([qCoEdge(qSffYUhMgFnRHs_query, ZbGBOdklNHspzc_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var kVpVfIVKiqoErS_query;
                        kVpVfIVKiqoErS_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var nTvFsSkJrrVDBc_query;
                        nTvFsSkJrrVDBc_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.2.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.2", "externalSecond" : qUnion([qCoEdge(kVpVfIVKiqoErS_query, nTvFsSkJrrVDBc_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.3.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.2.end", "localSecond" : "RuULxiUE9Q1i.0.3.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var JiLHpbRHLHeSdA_query;
                        JiLHpbRHLHeSdA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS0filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var QEfBmXxYLxYvOJ_query;
                        QEfBmXxYLxYvOJ_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var IsfVTEyKmkDOXC_query;
                        IsfVTEyKmkDOXC_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS0filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.3.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.3.end", "externalVertex" : qUnion([JiLHpbRHLHeSdA_query]), "externalVertexEdge" : qUnion([qCoEdge(QEfBmXxYLxYvOJ_query, IsfVTEyKmkDOXC_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var XpymxboodkRlDc_query;
                        XpymxboodkRlDc_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var QHrNoquUlTyJzg_query;
                        QHrNoquUlTyJzg_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS0filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.3.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "9", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.3", "externalSecond" : qUnion([qCoEdge(XpymxboodkRlDc_query, QHrNoquUlTyJzg_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.4.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.3.end", "localSecond" : "RuULxiUE9Q1i.0.4.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var rlZetNFoulAxNi_query;
                        rlZetNFoulAxNi_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var MCvLXJXCSOHHuv_query;
                        MCvLXJXCSOHHuv_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var ZNPcYnEXnwmMkY_query;
                        ZNPcYnEXnwmMkY_query=qCompressed(1.0,"&2c7$eJyFkM2SojAUhV8ms5wug6CwRIgO2oLeMNPqhookSko0TIh//fQNWlrV3Yte5uee77vn18BB86PQ16lD14gLLU+CD7Xa+3bQmfYothCXNduv5fbIjFSHkBnm46n1/SW9VoLiLkogGkWx/5qFZEbikMTBknpIabmVB1bWPm6CHcqQOBhpru3UgCHyPFAbkXBEGptC1kbp+6WLAiB+GiVx86AqoW/IiA8sFHEfU4xfemhY2Hk8Hp/XA3d5KniGz1KLpGro/9sVb0Ec0QlJgz8ZidMoXVKB6p0weXEXiDjNXxx0XvalXCXpRFzTxrsw4EAP+uDSPpI1NUybFLwgv4M9NAwX+/fY6wTzSekXfzOsKnIx+sgF5K26P8vandpGAbftgQVdsO9VPLLBgzXkwEE0DjY6vFUTb7d4U5ckKcXmqQDYbtiAe81f3P8p8uH4W6DhylbHmZv8c8dLttlm1gOGGA22xLwaFu75Z8xzHLtoGJs1TbRe0N2pXOW3+Z8FwOo8OZviclKLrs/5pPNlHat/S/su3pRb1td9mKv5O0zH3jzrqmqgVCnYoSnXQVMCI/IBimDenA==",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.4.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.4.end", "externalVertex" : qUnion([rlZetNFoulAxNi_query]), "externalVertexEdge" : qUnion([qCoEdge(MCvLXJXCSOHHuv_query, ZNPcYnEXnwmMkY_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var LnOyhpEGVmMaKZ_query;
                        LnOyhpEGVmMaKZ_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var GhuJcmnSbXMsnb_query;
                        GhuJcmnSbXMsnb_query=qCompressed(1.0,"&2c7$eJyFkM2SojAUhV8ms5wug6CwRIgO2oLeMNPqhookSko0TIh//fQNWlrV3Yte5uee77vn18BB86PQ16lD14gLLU+CD7Xa+3bQmfYothCXNduv5fbIjFSHkBnm46n1/SW9VoLiLkogGkWx/5qFZEbikMTBknpIabmVB1bWPm6CHcqQOBhpru3UgCHyPFAbkXBEGptC1kbp+6WLAiB+GiVx86AqoW/IiA8sFHEfU4xfemhY2Hk8Hp/XA3d5KniGz1KLpGro/9sVb0Ec0QlJgz8ZidMoXVKB6p0weXEXiDjNXxx0XvalXCXpRFzTxrsw4EAP+uDSPpI1NUybFLwgv4M9NAwX+/fY6wTzSekXfzOsKnIx+sgF5K26P8vandpGAbftgQVdsO9VPLLBgzXkwEE0DjY6vFUTb7d4U5ckKcXmqQDYbtiAe81f3P8p8uH4W6DhylbHmZv8c8dLttlm1gOGGA22xLwaFu75Z8xzHLtoGJs1TbRe0N2pXOW3+Z8FwOo8OZviclKLrs/5pPNlHat/S/su3pRb1td9mKv5O0zH3jzrqmqgVCnYoSnXQVMCI/IBimDenA==",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.4.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.4", "externalSecond" : qUnion([qCoEdge(LnOyhpEGVmMaKZ_query, GhuJcmnSbXMsnb_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.5.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.4.end", "localSecond" : "RuULxiUE9Q1i.0.5.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var OrAaHAHdIBLRKx_query;
                        OrAaHAHdIBLRKx_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$wY7iiZOTKeyTtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var CzSPOfMrcHFRMp_query;
                        CzSPOfMrcHFRMp_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var ZTVeueJmUQaltM_query;
                        ZTVeueJmUQaltM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.5.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.5.end", "externalVertex" : qUnion([OrAaHAHdIBLRKx_query]), "externalVertexEdge" : qUnion([qCoEdge(CzSPOfMrcHFRMp_query, ZTVeueJmUQaltM_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var eBCWugIDyjDSrM_query;
                        eBCWugIDyjDSrM_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var wJveDAiTVEmbLp_query;
                        wJveDAiTVEmbLp_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.5.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.5", "externalSecond" : qUnion([qCoEdge(eBCWugIDyjDSrM_query, wJveDAiTVEmbLp_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.6.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.5.end", "localSecond" : "RuULxiUE9Q1i.0.6.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var mbnduYVnyIBCzT_query;
                        mbnduYVnyIBCzT_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var asSttUdYHyPAfw_query;
                        asSttUdYHyPAfw_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var GnSSTHCGkahDwk_query;
                        GnSSTHCGkahDwk_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.-13$wY7iiZOTKeyTR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.6.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "RuULxiUE9Q1i.0.6.end", "externalVertex" : qUnion([mbnduYVnyIBCzT_query]), "externalVertexEdge" : qUnion([qCoEdge(asSttUdYHyPAfw_query, GnSSTHCGkahDwk_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var eSYDgKqknEzzCW_query;
                        eSYDgKqknEzzCW_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var mQVwEsnaFflNiD_query;
                        mQVwEsnaFflNiD_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.-13$wY7iiZOTKeyTR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.6.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.6", "externalSecond" : qUnion([qCoEdge(eSYDgKqknEzzCW_query, mQVwEsnaFflNiD_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.7.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.6.end", "localSecond" : "RuULxiUE9Q1i.0.7.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "RuULxiUE9Q1i.0.7.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "RuULxiUE9Q1i.0.0.start", "localSecond" : "RuULxiUE9Q1i.0.7.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ZjqocKwKsfgAye_query;
                        ZjqocKwKsfgAye_query=qCompressed(1.0,"&605$eJx9VMmWojAU/Zn0Uo9hlCVCKIdSNKEsYcMJEIUjCkJU9OsbtKutthoXWZB38+7wQn4NZLA4suIylUkAIlYkJxZZRbbTZaM3VQgUQJSUdBckmyPlSbY3Kac6nAo/K84lZwSKwMajt9FMf/dNNEczE80Ml2ggK5JNsqdpqUt1Y5lQwPY84Zfm1IAC9PeDSACZb6hWEyclz4r7Zh8YGOnOyJ7VhSxnxY1yFA0EMIp0SCDsKsAyjeBAl2v7Ii4XSPd756Rgdl6zHxqLt0YRIBPkGEMfzZyR4xIGyi3jYXwXMIpI2IXgVF6n4+g0H7Ky32vkYhkrWMV9rOEAhzjCjHSgWCPhi6oAYFs5BGRlVLRcG3JFKywbam3b0g3U4IgKkpJwWnALa0Z4d6cBC0eF6sYKNrXDuyD7vSxHFS+OEcNhk48+95sOzdgwbEaEBSxi6TbIbxq+GnYYsGIpnI3H52DQd09x5MMvdV0RLL1hXrqlZqlVyLP8yYfwBe0IYlcG9Wxj3gYJux1BAmdXTRLPdibs4rQjITCOHs6tj4ONLmO5nZXWUKUuQXqrwcD55gzW1szV7jrTesZikurxx80aZD+yUbAQvNa9/8wn2nb1mVW23SpHhF0JpGzdmkGD6AgKeMEFpXrG29GWo/FBdKQDWSdpyrhehO1NlfpYvUQVPEWBxV6L4fbL4EnZcd63l/2xS9cbX/hHWr0Ad4Q1wUXwGU42T5qkh6Y/eCF6NvsDA4HaBnmQVsP5+eD1e8Q7Pv+JDzSgxNgg/s6puYvaUYZ0qtCkeFc+1OTV3ZnxgNhFsSLbU+qFtyT+E6WEJa2dax1Xp2wl6lE0eaFb9a6ul7rSenF9vl3/ZgFWhXquVl4cjmXyPGz5rvCx/f3VSMvLzgyzxRVPx9rCF7N8kGUpo/v61ZDBFOE39Buvhsnq",id);
                        var ZboufxVtNrhrFM_query;
                        ZboufxVtNrhrFM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV1filletArcR4R5R6R7S7$isStartTR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "RuULxiUE9Q1i.0.7.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "RuULxiUE9Q1i.0.7", "externalSecond" : qUnion([qCoEdge(ZjqocKwKsfgAye_query, ZboufxVtNrhrFM_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    skSetInitialGuess(sketch, initialGuessFwvPRVbHjLv7x4a_1);
                    skSolve(sketch);
                }
            };
        try(features.FwvPRVbHjLv7x4a_1(id));
        features.FT9JBx9xkPrf0RJ_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var ezJGrjoCNMjqhQ_query;
                    ezJGrjoCNMjqhQ_query=qCompressed(1.0,"&37e$eJylUl2TmjAU/TPpowwJAvKIEJRWAW9YZ3xiIknXtFU0oKv76xt0P7t92E5fMklOzjn3npsvYxctjlJf5i7DBAnV8u1a3R95p5pdzDse4jn5iJSXvWQjVOZFPssnK7OVu051SrahF5LINmprJKRWJykS3WyvN/z26NKTxxzRlwMbIhpPqKFsVNs1+vIkHwENyzTPDNDspb46p2JMUCpCzDC2PJQ8nApYrqc/Zif/POQVflBa5nsWoEPf1VVIIPaNltG0olmZlismUftTdvXmVkAqWG1ha4CHCI53s7O6o8ECKxtc8MCHEQRRbdwGwvKR2u612nVQMx+l8wLSrIwH+NYwDK/rCwvWUIMAyQbY6dUtjPAbFBMDYyf+PJt8ZAN239A9sPtpgYnGQTmkkzQLZ1VMC5rFNItWJpRGq3u147/aEL/3u/ZoEh1IlMTR+sCX3/OLs1zQsLKfKjEpoVP7OP8qTsVUtqPgmW3CUC3ruO6SV6EAJSC0v9p4EAeHGXEru9nTc6ePQpr8zHDDouqn/umugNhA8J+FA3GekyLYIgi/Do4ESY/3SZL6bzb8P2zwP9iAG/nmjydhRN9jvwH01Ab2",id);
                    var PrPMXObxjonUoQ_query;
                    PrPMXObxjonUoQ_query=qCompressed(1.0,"&3f5$eJy1k19vmzAUxb+M99gKk/Dv0QGTsCVAr1GkPCETO423JRBDaLNPPxO2ttO0Laq0N/se3fM791r+MHPQw1nqy8ph2EZCtfxQqccz71R9jHjHCV7ZvyvFpZHMR0WWZ8tsvjFHeexUp2RLXGKHlnGrkJBa9VLEuj6YigvW4AWY4QnKIJknKVmWEc1pGtE03LAA1Vo9qiP/2hJ8teCj62WgzTiiLxc2RTSaU8PYq7ar9eVHnhAoKZIsNULdSH2NmoiZjRJBDBffuyiOwurE17vsMlk/UFJaT0rLrDH007CGq5FA7BMtwkVJ0yIpNkyi9ovstvsxQCLY9h6jvv22+ij6fCFb3wIPfAiAMw+plnVcdzFUoRyhAYpBaG+zdyEKTkvbKa26oc+dPgsJ19gkL4d5frq8tnoofupzWFeLz8vee57yEqtDo9WxM40eSlY5JGkR4XHnMH27Z3DAHRf56gsCJOwAW+wOO2YI/CJh1yQG7BsdB28a8HaoiOjuzwz774x/yJNbI4Dtv3fM4GYG3r2PYSNs/fdBDOTmBzMQ8MLA/JSYhPRX7Tu0xC0W",id);
                    var mNKPLrBTYCrRHr_query;
                    mNKPLrBTYCrRHr_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 6" }
                    extrude(context, id + "FT9JBx9xkPrf0RJ_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([ezJGrjoCNMjqhQ_query, PrPMXObxjonUoQ_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(2 * millimeter), 'expression' : "2 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([mNKPLrBTYCrRHr_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FT9JBx9xkPrf0RJ_1(id));
        features.FnqJQJdJkche5TU_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFnqJQJdJkche5TU_1 = { "UOlopclwyI8y" : [-0.008300000000000031, -0.015000000000000078, 1.0, 0.0, 0.002, -1.0], "wwTiB6UVfaXl" : [0.00829999999999997, -0.015000000000000074, 1.0, 0.0, 0.002, -1.0], "I4Km9Pe3cGwx" : [-0.008300000000000002, 0.015000000000000067, 1.0, 0.0, 0.002, -1.0], "hn83nRnynUlA" : [0.008299999999999978, 0.015000000000000078, 1.0, 0.0, 0.002, -1.0] };
                    {
                    }
                    var KPDedKLwbzgkmA_query;
                    KPDedKLwbzgkmA_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                    annotation { "Feature Name" : "Sketch 4" }
                    var sketch = newSketch(context, id + "FnqJQJdJkche5TU_1", { "sketchPlane" : qUnion([KPDedKLwbzgkmA_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skCircle(sketch, "UOlopclwyI8y", { "construction" : false, "index" : "1" });
                    skCircle(sketch, "wwTiB6UVfaXl", { "construction" : false, "index" : "2" });
                    skCircle(sketch, "I4Km9Pe3cGwx", { "construction" : false, "index" : "3" });
                    skCircle(sketch, "hn83nRnynUlA", { "construction" : false, "index" : "4" });
                    {
                        var BbZLjaSVrtQzeH_query;
                        BbZLjaSVrtQzeH_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS0filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "UOlopclwyI8y.centerSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "1", "name" : "", "localFirst" : "UOlopclwyI8y.center", "externalSecond" : qUnion([BbZLjaSVrtQzeH_query]) });
                    }
                    {
                        skConstraint(sketch, "9131wtRNu9P7", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "UOlopclwyI8y", "length" : { 'value' : try(4 * millimeter), 'expression' : "4 mm" }.value, "labelRatio" : 1.8597197750186751, "labelAngle" : -0.5973312215983786 * radian });
                    }
                    {
                        var KmlEvDmTCnGCnD_query;
                        KmlEvDmTCnGCnD_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS1filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "wwTiB6UVfaXl.centerSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "2", "name" : "", "localFirst" : "wwTiB6UVfaXl.center", "externalSecond" : qUnion([KmlEvDmTCnGCnD_query]) });
                    }
                    {
                        skConstraint(sketch, "aiWUI5yo8TBw", { "constraintType" : ConstraintType.EQUAL, "index" : "1", "name" : "", "localFirst" : "wwTiB6UVfaXl", "localSecond" : "UOlopclwyI8y" });
                    }
                    {
                        var tIHxgISwfRUnuU_query;
                        tIHxgISwfRUnuU_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "I4Km9Pe3cGwx.centerSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "3", "name" : "", "localFirst" : "I4Km9Pe3cGwx.center", "externalSecond" : qUnion([tIHxgISwfRUnuU_query]) });
                    }
                    {
                        var bWkzkUxaFeyHyE_query;
                        bWkzkUxaFeyHyE_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV1filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "hn83nRnynUlA.centerSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "4", "name" : "", "localFirst" : "hn83nRnynUlA.center", "externalSecond" : qUnion([bWkzkUxaFeyHyE_query]) });
                    }
                    {
                        skConstraint(sketch, "i4StRcYXr0nf", { "constraintType" : ConstraintType.EQUAL, "index" : "2", "name" : "", "localFirst" : "hn83nRnynUlA", "localSecond" : "I4Km9Pe3cGwx" });
                    }
                    {
                        skConstraint(sketch, "glhkoQ6MhtF5", { "constraintType" : ConstraintType.EQUAL, "index" : "3", "name" : "", "localFirst" : "I4Km9Pe3cGwx", "localSecond" : "UOlopclwyI8y" });
                    }
                    skSetInitialGuess(sketch, initialGuessFnqJQJdJkche5TU_1);
                    skSolve(sketch);
                }
            };
        try(features.FnqJQJdJkche5TU_1(id));
        features.FFYqEVw4pERrzj8_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var QDPmpGFqqXgKzj_query;
                    QDPmpGFqqXgKzj_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FnqJQJdJkche5TU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$I4Km9Pe3cGwxR5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD1R5C7S4$FACER7R8R9R12RcR13",id);
                    var XasNMrsuTpSNfZ_query;
                    XasNMrsuTpSNfZ_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FnqJQJdJkche5TU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$hn83nRnynUlAR5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD1R5C7S4$FACER7R8R9R12RcR13",id);
                    var AisZFzChtEbqXz_query;
                    AisZFzChtEbqXz_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FnqJQJdJkche5TU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$wwTiB6UVfaXlR5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD1R5C7S4$FACER7R8R9R12RcR13",id);
                    var fNiDxiOhfzgNhR_query;
                    fNiDxiOhfzgNhR_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FnqJQJdJkche5TU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$UOlopclwyI8yR5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD1R5C7S4$FACER7R8R9R12RcR13",id);
                    var UkASsYFQRliTTw_query;
                    UkASsYFQRliTTw_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 5" }
                    extrude(context, id + "FFYqEVw4pERrzj8_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([QDPmpGFqqXgKzj_query, XasNMrsuTpSNfZ_query, AisZFzChtEbqXz_query, fNiDxiOhfzgNhR_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.THROUGH_ALL, "oppositeDirection" : true, "depth" : { 'value' : try(6.7 * millimeter), 'expression' : "6.7 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([UkASsYFQRliTTw_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FFYqEVw4pERrzj8_1(id));
        features.FRxNbmYwcyYOvo8_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var FKSOPIGnMLOLdu_query;
                    FKSOPIGnMLOLdu_query=qCompressed(1.0,"&20a$eJyFkMtygkAQRX+ms5RyCA9Z8hgUo4g9mCpX1CATnZgIgUHx7wNalU0WLLv79L3d98UzYduK+r62GNGhkA3/zuWx5UqWl4Ar7pK1/n+S3ivByCtsMJpHsbvKAprQOKCxv2cOlLU8ygv/alzLn65NxkFclFT3YcvjQP8KZgAN5pTlcJKNKutncwY+UjeNNnE/KCtRPyyjwtMhKlzCCNEsCG/XBN/zxefqancGz8hN1mJT9e4/wzsPoQLYG039RUbjNEr3TEBzFupweh4QFeygEW3Sv4HtbtXJHXW2RE6Hk9FAEy20cYYcczxgwSZEH1iNABkl9FHCHCWsUcJGw7f6CEPXpwPEbJANU7xWIc78/JmUA2HqLL3O6c5J/THFZUbKinaqbguB+ZC1m2SDwi8vXZ9X",id);
                    var hPBvdtgnyWhZcn_query;
                    hPBvdtgnyWhZcn_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FnqJQJdJkche5TU_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$I4Km9Pe3cGwxR5C7S4$FACER7R8S7$isStartFR9CcA1S11.9$FFYqEVw4pERrzj8_1opExtrudeRcS8$CAP_FACER5R14R7R8R9CcA1S-16.7.9$booleanopBooleanRcS4$COPY",id);
                    var ZBNBLozNeuhLLA_query;
                    ZBNBLozNeuhLLA_query=qCompressed(1.0,"&2ef$eJx9UltzojAU/jNnH3UMAsojYOiCK2gSq+6LgySWrMjNWGt//Qad7kzbcd+SnO92Ts4Pz4LFWbTXmUV3wEUrXwUP2uroGv5gZlNkAJen9LiTL+dUyaqcpCp10cz4XmHXWlA0hISET2Hs/tpO8BzHExz7G+pA1coXWabFybW1sEVTEKWS6tqxvBTwvws1AU+esE6Ty5Oq2vvjGHyCXRYmsS5UtWhvliH3DAi5iyhCfRuC3MziKLrsvPHmNedbdJGtSGrt3nQt3oQ40Clm/s8tjlnINlTA6SBUlt8DhJxmfQT++Tepg2WT4Gt0i0ssYpMRGROH7EhGOBEaN4RyVU+dw3pVvSWJquoHyB6y+yYUYq/+A7BADyh/hNCh+g4cwoPCUTNkZkMHe1kUQrlt9lCUa1IP7QERyx/psQaujzsQHYE8UZW2KiCOn92n50AwWR/fY2fgL6aFmy+3qKrxm2rPXJCsm78733YKNzvUrQAxyJCYLvoc4EOwJyAom2gR8eiQ5cJiWvGjG7hcmPTs5fM+XReaisQXrqE/M9g0+Pli1pi073/GHVkvDV3hObvl+OLYM7L+SHexq6pCpGVVe/eDZjkQxgwTin32F4aY660=",id);
                    var YllzaLpRKiyZzk_query;
                    YllzaLpRKiyZzk_query=qCompressed(1.0,"&2ef$eJx9Ul+TmjAQ/zLbRx2DoPIYMVzBCppgPfviIIkHFQnEeB736S/oXGd6HfuWZH//drPfpg6sLkK1C4ftgQtVvAruK3nCljdYjBiygBfn9LQvXi6pLmQ1S3WK0cL6t5K0tWBoCDENnoII/9jNyJJEMxJ5W+aCVMVLUaXlGY+MsMNSEJUudNuxpimQPxdmA5k9EZMmL85aqvvjBDxKcBLEkSnIWqibZcCnFgQcI4ZQfwR+bmdRGF7308n2Nec7dC2UiGvj3nQt3oQ4sDlJvO87EiVBsmUCzkehs/weIOAs6yPwLr9o7a+bmLThLS516IiO6YS6dE8zyqkwuCFUm3ruHp838i2OtawfIHto1LehFAf9H4ADZkD5I4QJ1XfhGBw1CZthYjdscCjKUmissoei3JB66ACIOt7YjNXHHulAbAzFmelUaZ+6Xnafngv+7Pn0HrkDbzUvcb7eIVmTN60uXNCsmz9e7jqFmx3qVoBadEhtjP4O8CnYE+BXTbgKeXjMcuEkRvGzG1jHpayz8toGk9ZQkfjCtcxn+tuG/LzaNaHq/fekI5ulYRuyTG45vjj2rKw/Nl3spSxFWsl6ej8YlgtBlBDKiJd8AKlt6/w=",id);
                    var BfSLBFCRHbCcSO_query;
                    BfSLBFCRHbCcSO_query=qCompressed(1.0,"&2c0$eJx1UltzojAU/jNnH3UaLiKPCMGCK2qStosvDiSZkq0KQqzaX9+g053ZdnzLyflu5yS/Ji6sjrK9zF1agpCtepcibutdYIUP8xFFFgjVFbtSvR4Lrep9VOgiQHPrZ4ddGkmRDQuSTJMs+L2J8BJnEc7CnPpQt+pV7YttF7hG2KUFyL1W+tKzJgXgfwV1AEdTbNJUqtN1e7scQ0hwwJJFZhp1I9urZSImFiQiQBSh4QjiyuFZmp7KyTh/r8QGnVQrF41xP/QjXoUE0Blm4eMGZyxhOZXQvUnNq1uARFA+tOF5/dh0eefH3pnruukDE5eMiEfGxCcl4UQQSQfIHrpg5qr0HQQfDpADp9xTar1gM3lhd4EIwuOaNPHTYYEvqXvXsjDIEXFDz+wpDkLcA6gHqqO6aHVM/JDf1uFDHP3ZfWT+Q7iabYPqaYPqBp91exSS8H6hwXLTK1ytUP+mxCI2cQL0v/mX4EBCvD+kq1Skb7ySLjOKX/EhcWY7fyltPj2dDRXxb1zLgjjOD/j55DSYtB9/xz3Z/AL6gpfsmuOb48AaDz0zRVnXW1ns62ZyOxiWD0nGMKE4ZJ8avdzi",id);
                    var fqDGfNwsTcJVmR_query;
                    fqDGfNwsTcJVmR_query=qCompressed(1.0,"&2c0$eJx1Ul9zojAQ/zJ7jzoNisBjxNCCJ2oSe4cvDJBMyVUBIdbST9+g05u53viWzf7+7SY/5jZsz7LtVzbLQchWvUkRtPURW/7DasaQBUJ12TFXL+dMq7paZDrDaGX93+F9IxmawJqGj2GMf6YLsiHxgsR+wjyoW/WiquzQYdsI2ywDWWml+4E1z4D8LdgUyOKRmDSl6nTd3i5d8CnBPFzHplE3sr1ahmJuQSgwYgiNZxCU0yKOoks+d5O3UqToolq5boz7aRjxKiSALQn3n1IS85AnTEL3KnVR3gKEghXjCTzvn5ou6bzAeS903QyBqU1n1KEu9WhOCyqoZCM0Gdtg5ir1HUQxHqEpXBJHqf2aL2XP7wIR+Oc9bYLdaU36yL5rmRnkjNq+Y/YUYJ8MAOaA6pjOWh1Qzy9u6/AgWPw+fsTeg79dHnC5S1HdkHfdnoWkxbBQvEkHhasVGt6UWnRCpxj9a/4lOJIQVKdoG4notSilzY3iV3woK3dS0aqvdgdsqKj4xrUsCILkRJ4v04bQ9uOPO5DNL2C/yIZfc3xzHFnu2DFT5HV9kFlVN/PbwbA8CGNOKCM+/wRLht1L",id);
                    annotation { "Feature Name" : "Chamfer 2" }
                    chamfer(context, id + "FRxNbmYwcyYOvo8_1", { "entities" : qUnion([FKSOPIGnMLOLdu_query, hPBvdtgnyWhZcn_query, ZBNBLozNeuhLLA_query, YllzaLpRKiyZzk_query, BfSLBFCRHbCcSO_query, fqDGfNwsTcJVmR_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.4 * millimeter), 'expression' : "0.4 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FRxNbmYwcyYOvo8_1(id));
        features.FMRdx23P4VYYpOc_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFMRdx23P4VYYpOc_1 = { "pKsSHC9q960q.bottom" : [0.0, 0.006, -1.0, 0.0, -0.01329999999999997, 0.01329999999999997], "pKsSHC9q960q.top" : [0.0, -0.006, -1.0, 0.0, -0.01329999999999997, 0.01329999999999997], "pKsSHC9q960q.left" : [0.01329999999999997, 1.075004832205643E-36, -1.4012870921493027E-33, -1.0, -0.006, 0.006], "pKsSHC9q960q.right" : [-0.01329999999999997, 0.0, 0.0, -1.0, -0.006, 0.006], "pKsSHC9q960q.middle" : [0.0, 0.0], "O0xEZbmpYJXx.0" : [-2.6755640219140307E-17, 5.05598425814664E-18, 1.0, 0.0, 0.013500000000000002, -1.0, 1.7663236699283011, 2.9692468395470257], "0ZlsNGc2cjAa.0" : [-0.013300000000000011, 0.008657583690279086, 1.9145801440416378E-15, 1.0, -0.004617781714934223, 0.00634241630972099], "Hms6B48i4beB.0" : [0.0, 0.0, 3.0, 4.0, -0.013300000000000022, 0.0023151673805580845, -0.01330000000000002, 0.002897795883904736, -0.013300000000000022, 0.0034722561904740514, -0.01330000000000002, 0.004039801975344862, 4.4702800766818725E-19, 4.4702800766818725E-19, 4.4702800766818725E-19, 4.4702800766818725E-19, 0.0017704136481442273, 0.0017704136481442273, 0.0017704136481442273, 0.0017704136481442273, 4.4702800766818725E-19, 0.0017704136481442273], "upuOyQ09YgpJ.0" : [-0.01330000000000003, -0.00865758369027906, -1.4012870921493027E-33, -1.0, -0.0046177817149341835, 0.006342416309721018], "CU0K1Hkr2nLJ.0" : [0.0, 0.0, 3.0, 4.0, -0.01330000000000003, -0.004039801975344876, -0.013300000000000027, -0.0034722561904740475, -0.013300000000000034, -0.002897795883904717, -0.013300000000000032, -0.0023151673805580464, 0.0, 0.0, 0.0, 0.0, 0.0017704136481442847, 0.0017704136481442847, 0.0017704136481442847, 0.0017704136481442847, 0.0, 0.0017704136481442847], "9EuPHiy4HQzJ.0" : [-4.5837598454885185E-17, 4.405462954655337E-18, 1.0, 0.0, 0.013500000000000002, -1.0, -2.9692468395470284, -0.1723458140427635], "VFAuYTC6KNUM.0" : [0.013299999999999968, -0.008657583690279058, 1.367557245744021E-16, -1.0, -0.004617781714934267, 0.00634241630972102], "nBWj47bTX383.0" : [0.0, 0.0, 3.0, 4.0, 0.013299999999999958, -0.0023151673805580364, 0.013299999999999956, -0.0028977958839046807, 0.01329999999999997, -0.003472256190473988, 0.01329999999999997, -0.004039801975344791, 1.788112030672749E-18, 1.788112030672749E-18, 1.788112030672749E-18, 1.788112030672749E-18, 0.001770413648144205, 0.001770413648144205, 0.001770413648144205, 0.001770413648144205, 1.788112030672749E-18, 0.001770413648144205], "ttQTYnZZJrcH.0" : [0.0, 0.0, 3.0, 4.0, 0.01329999999999997, 0.00403980197534484, 0.01329999999999997, 0.003472256190474022, 0.01329999999999997, 0.0028977958839047, 0.01329999999999997, 0.0023151673805580407, 0.0, 0.0, 0.0, 0.0, 0.001770413648144249, 0.001770413648144249, 0.001770413648144249, 0.001770413648144249, 0.0, 0.001770413648144249], "ottoEXRwlXVM.0" : [0.01329999999999997, 0.008657583690279058, 1.4012870921493027E-33, 1.0, -0.004617781714934218, 0.006342416309721018], "KwRgcED0omyG.0" : [-3.195981064707073E-17, 2.237058609684329E-18, 1.0, 0.0, 0.013500000000000002, -1.0, 0.17234581404276372, 1.3752689836614882], "ZcYxLTLr9j1E.0" : [-3.195981064707073E-17, 2.237058609684329E-18, 1.0, 0.0, 0.013500000000000002, -1.0, 0.17234581404276372, 1.3752689836614882], "w1LqRMmHYXoV.0" : [0.01329999999999997, 0.008657583690279058, 1.4012870921493027E-33, 1.0, -0.004617781714934218, 0.006342416309721018], "XZEizrLC3P6x" : [0.01329999999999997, 0.0, 0.0, 1.0, -0.006, 0.006] };
                    {
                    }
                    var ATlMLcurimWwMQ_query;
                    ATlMLcurimWwMQ_query=qCompressed(1.0,"&3f0$eJyFUsuyojAU/JnMUsuEly4RguIDNWEcdUMFEjQ194oGVPTrL2g5znhLZ5Gq5JxOn+5OfnQNMDsIdR4bNAZcKHkU3FPZp605rbFJIQJc5uwzlusDK2S2dVnBbDhG3zvheSco1MCE+D0/sEeRi6c4cHHgLGkHZEqu5ZZ95LZeERuUAbEtZHGub3UZwH8OVAfY7eFKzUbmRaZuxTZwCLZDfxJUjWwn1HWkz7sI+NyGFMKmCTzXifdsnk7O2nyG7ah1kkpMdtX0fW3xSsQBHeLQ6Uc4CP1wSQXIf4si2dwE+JwmTQiO+WU84MdpX+TtVi2XGMQkFmmTDolJQjgRtAG1CgnfdBGAr9oJoAunZHnqGCUrieFYlW3PdnCNoxaQOS2YKkLScZKbuw7wCFfWcmMSt7MfISNqZTtcFurABUnqfOxpVDPUz0Zg/UQEEY3otvmvhjthQwBvpWeHaXsybw+WLF1H6K6u2YB6vUARopQSFf9KhusnKwjerSLtiofA/D/EegV5zCz709N+1W7R1eE5+wcaMOqscTEqmPvJX6Mc/VjioRqZPy1ZISC7QmDs/ZUDrIKQmS2P3pzqQRqgYVQTQPEtSZ2gzutZ6aY8ZgvN5nz4Rre1uixXH0s9nV0mb7MAC2WdysVqkwwM+qSdaOiq8FG+2Wkg3rSqrxJn2Ydg22zXvW2qD2KAMSY9/AWAGTBq",id);
                    annotation { "Feature Name" : "Sketch 6" }
                    var sketch = newSketch(context, id + "FMRdx23P4VYYpOc_1", { "sketchPlane" : qUnion([ATlMLcurimWwMQ_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "pKsSHC9q960q.bottom", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "pKsSHC9q960q.top", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "pKsSHC9q960q.left", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "pKsSHC9q960q.right", { "construction" : false, "index" : "4" });
                    skPoint(sketch, "pKsSHC9q960q.middle", { "construction" : true, "index" : "1" });
                    skArc(sketch, "O0xEZbmpYJXx.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "0ZlsNGc2cjAa.0", { "construction" : false, "index" : "5" });
                    skSplineSegment(sketch, "Hms6B48i4beB.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "upuOyQ09YgpJ.0", { "construction" : false, "index" : "6" });
                    skSplineSegment(sketch, "CU0K1Hkr2nLJ.0", { "construction" : false, "index" : "2" });
                    skArc(sketch, "9EuPHiy4HQzJ.0", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "VFAuYTC6KNUM.0", { "construction" : false, "index" : "7" });
                    skSplineSegment(sketch, "nBWj47bTX383.0", { "construction" : false, "index" : "3" });
                    skSplineSegment(sketch, "ttQTYnZZJrcH.0", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "ottoEXRwlXVM.0", { "construction" : false, "index" : "8" });
                    skArc(sketch, "KwRgcED0omyG.0", { "construction" : false, "index" : "3" });
                    skArc(sketch, "ZcYxLTLr9j1E.0", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "w1LqRMmHYXoV.0", { "construction" : false, "index" : "9" });
                    skLineSegment(sketch, "XZEizrLC3P6x", { "construction" : false, "index" : "10" });
                    {
                        skConstraint(sketch, "pKsSHC9q960q.mid1", { "constraintType" : ConstraintType.MIDPOINT, "index" : "1", "name" : "", "localMidpoint" : "pKsSHC9q960q.middle", "localEntity1" : "pKsSHC9q960q.top.start", "localEntity2" : "pKsSHC9q960q.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.mid2", { "constraintType" : ConstraintType.MIDPOINT, "index" : "2", "name" : "", "localMidpoint" : "pKsSHC9q960q.middle", "localEntity1" : "pKsSHC9q960q.top.end", "localEntity2" : "pKsSHC9q960q.bottom.start" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.perpendicular", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "pKsSHC9q960q.top", "localSecond" : "pKsSHC9q960q.left" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "pKsSHC9q960q.bottom", "localSecond" : "pKsSHC9q960q.top" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.parallel.2", { "constraintType" : ConstraintType.PARALLEL, "index" : "2", "name" : "", "localFirst" : "pKsSHC9q960q.left", "localSecond" : "pKsSHC9q960q.right" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "pKsSHC9q960q.top" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.corner0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "pKsSHC9q960q.bottom.start", "localSecond" : "pKsSHC9q960q.left.start" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "pKsSHC9q960q.bottom.end", "localSecond" : "pKsSHC9q960q.right.start" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.corner2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "pKsSHC9q960q.top.start", "localSecond" : "pKsSHC9q960q.left.end" });
                    }
                    {
                        skConstraint(sketch, "pKsSHC9q960q.corner3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "pKsSHC9q960q.top.end", "localSecond" : "pKsSHC9q960q.right.end" });
                    }
                    {
                        var bjVcvLrIUNQcKK_query;
                        bjVcvLrIUNQcKK_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "pKsSHC9q960q.middle.positionSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "pKsSHC9q960q.middle", "externalSecond" : qUnion([bjVcvLrIUNQcKK_query]) });
                    }
                    {
                        var LwtPhHjUWBzKmr_query;
                        LwtPhHjUWBzKmr_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var VcrWGrXtzFTIGf_query;
                        VcrWGrXtzFTIGf_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "8TtciOrHMr2C", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "externalFirst" : qUnion([qCoEdge(LwtPhHjUWBzKmr_query, VcrWGrXtzFTIGf_query)]), "localSecond" : "pKsSHC9q960q.bottom.start" });
                    }
                    {
                        skConstraint(sketch, "97wCaG8IpwtO", { "constraintType" : ConstraintType.DISTANCE, "index" : "1", "name" : "", "localFirst" : "pKsSHC9q960q.bottom", "localSecond" : "pKsSHC9q960q.top", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "halfSpace0" : DimensionHalfSpace.LEFT, "halfSpace1" : DimensionHalfSpace.RIGHT, "labelRatio" : 0.6104139733319878, "labelDistance" : 0.01753872260451317 * meter });
                    }
                    {
                        var XpYcHxZuwJnkFk_query;
                        XpYcHxZuwJnkFk_query=qCompressed(1.0,"&345$eJx1Ul1zojAU/TPZxzomfKiPEaKLH2Bv4m7tCwMklkwVLGCt/fUbwHad2dk3uDn3nHPPvT+mDno8q+q6dnmK0oMqpJKzqjxS4g1NDRMkdZ0cU/1yThpdFn7SJBSvyb8v4npSHFsogmAehHQV+2zDQp+F3o5PUFnpF10kh5piQ+zwBKmi0c217ZomiH3/cBsxf86Mm1zXTVn1xTHygFERRKF5KE+q6iQDOSUokBRzjAcumuV2Fi4Wl3Q63r3nMsYXXanoZNTf2hE7Ion4kgnvZ8xCEYgdV6h+VU2W9wYCybMBRt75GU6z7VvEroshOODCCMZ8hHTNm6RqZjDxsl50gmb+0/EznAy9x+WB5tsYlyf20VRnqSBrbdNN3M7TpgmYkjUBAhbYfQxf3DCBFDKQoPgDtowD1yScIqkq/X7bB+4ZJODE8OCWx9CLaBOtovnOfHZ5alVT0u3OMVhKAA/bBscbcRf9YiDYU6/XDfAgB2ao46nSRWPcTlAQCgacecLHdyT/cZoNHHTZjbR+jsRSXYXZcN50akDwDUssAya2/4DvCNqiSTNYb8AImjn2SMCW3R3MNxjbJmzArmHBo78XGhRN+WUQsNXNZ6MZ9dhNou0wN8Z/s42I2/oNa7mG2kruUGCld4bv9rr/2BKbZle+cF/rQ7tXL0+Oe1UZ5gxNV8Zq3Cf6B9DMASE=",id);
                        var EzfxZtXETyNzOA_query;
                        EzfxZtXETyNzOA_query=qCompressed(1.0,"&269$eJyFkUFzmzAQhf/M9miPRTG2j7IQLnYMzkpuQy4MICVoGhsCOC799RU40/FMD72ttLvvvW/2y3oOjxfd9Pu5IA4o02an3Lxess5UZz/rMursnX87sq+1IF8hxnATRvQh9fmBRz6PWCJWUDXm1Zyzt5YSNrPCGehzZ7p+2FpnwP8+hAvc33CRQ2narmpun0tgyKkM48g2qlo3o2Wo1g6EihJByNSDoHSLaLu95utl8lGqlFxNo+Paur8POKOQArHjkn1LeSRDmQgN7U/dFeUtQKhEMSXALs9YB8f3mPdbz7LmoHRjPrQKmuo0AnhIHHzBGSV7B4mNJ+ND/BBvEluOYEa31KHOwGpHPwsX5+jhApeYYY4FKjEhjvWbWSmXecKD7xwlf7oNsdyCTYrpAsypbsy5w9yihJHkKDiTPvm/fDGdwzVZGPMcy53upT1C2Q1mSJafo2SYJbk/IXf7w6dYQLg/oPWzgC8g8cjvTjrmdSGgjN+ltWdYQeA/nX5Hqxl73L3R8piSqua/uuaitBXNQPzgB5kOi38AK/jAug==",id);
                        var pkxGBLZflQochk_query;
                        pkxGBLZflQochk_query=qCompressed(1.0,"&2fb$eJyFUkuTojAQ/jO9Ry2DinqMEFx8gJPE3XEuFJA4pEaBgTgO8+s3IDtl1R72lnR//T3S+bGcwtNVVs3OZgkkZ5kLKbyquGDkjEwNWSBUHV8S9XqNtSpyN9YxtnbWvx3elJKhMYTUX/kB3kYu2ZPAJYFzZAsoKvWq8vhcd8RTFoPMtdJNO7WMgXxf2ASIuyLGTaZqXVT34hwcSjD3w8A0ilJWnaQvlhb4AiOG0NAGL5ukwXp9S5bz40cmInRTlQxLo/7eRuyIBLAN4c7PiATc50cmoX6TOs3uBnzB0iEC5/pCS+/wHpJmbZusCQhZqY/Hl6FoTNGIIox2FrWMPx7uw224Oppjl0zJGlvYasMabH+YUpvO6JwuaEJTKqhkAzQ2gqOWa+rMmA2/COXk+Y5yUhNtIIYzUJeyUrmmqQnjB5xQRhzuov/zp8Mp3I4zpV5CvpENN2vIdKdG0aLHohaMUneAHgjaIpuBv9tTI2ginoDTA3nY6l+wQama6bjSXm/ZbGMBnvt8+QoWI+dpc8bZIUJFST51dRXSEJt94n3UL7r/dn6ui/vvoIhasnuPCXjYIb2lMTKTMbDfZM+jrv5t90H29HmwJjht2Np+q8+trJPFl5OsuuHl1rjvhP8AXkftMA==",id);
                        skConstraint(sketch, "O0xEZbmpYJXx.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "O0xEZbmpYJXx.0.start", "externalVertex" : qUnion([XpYcHxZuwJnkFk_query]), "externalVertexEdge" : qUnion([qCoEdge(EzfxZtXETyNzOA_query, pkxGBLZflQochk_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var TTCDpwmBjuorkc_query;
                        TTCDpwmBjuorkc_query=qCompressed(1.0,"&502$eJyFU1mTojAQ/jPZRy3DofKIEFw8QBOcUV8ojigpEViIjs6v34A4y9bM1Lw1ne7v6G5+TVSwvtDyvhySEIQpzWIaW2V+1qExEDkogZhVwTlkx0vAWZ6ZAQ90aSl9fvHuBSVQBi62p7ajL3wTrZBjIsfYEQ3kJTuyLEirBlglAaAZZ/xed00CgD4+iAKQOUVCTcIqnpeP5BgYGOme7TriIS9o2VDa8UQCdqxDAmF/CKxEiZzZ7C2cjHfXJPbhGyupWwj2P7XFBigGZI4847ePHM/2doSC6kR5lDwE2DGJ+hAYlz0urM0fF91nQ+E1BDEt2bU7GQxlDAcY6nApYUno89yVu3CnOxE2zhitdEmXarOitg1UPMQjPMYaDnGEY0xJD8qCcFBjqcaIDMELwh7aPqqMSFjrxf0RYOeiZBnHkTBjOx7CBBmeCX/Gj/oqeNuNGNu73pzePbGGhDdsGGptLayLYWT2YAegTpIRsJcrLAiFxQPw8AZ1tvosFlWsIjwoudVKFtvQgGVuz++ONjDW81RPNj7MC3Tj5SWmAljsU1/57aLbs7Mznv8zJD8D5RE8Bo1lrOgQS7CZlgIs3UCtYBkK3ACQV7Ty/Dr/ue/bGSkgey3m2mn7mt9cN6UHLspkrYOM5eAnvKf1HgXWXskvq7H7Mp7tgsPRl55MICDGEfEFD8xz3OH46JXEGTs8JG5Zbsnpmu6jpvlndqzIHySH5HbNt7Iex/NB14gSNFBf8Ip1pdX9bEb5+h0vZ9ral/NikucpDTIxVhUsEZ62E8XK+DvlLNfZ1XohinNwpLnfnRtW/5Oijr+U0pO1/qjfk4cgfJJjVW0RJPrFVjqH3DFzuG0kRY/uZDY8VWl9e0YSnA+0FGYiMFmIE/Yff9pfaoyA2A==",id);
                        var jugoYGsfFHuEQn_query;
                        jugoYGsfFHuEQn_query=qCompressed(1.0,"&269$eJyFkUFzmzAQhf/M9miPRTG2j7IQLnYMzkpuQy4MICVoGhsCOC799RU40/FMD72ttLvvvW/2y3oOjxfd9Pu5IA4o02an3Lxess5UZz/rMursnX87sq+1IF8hxnATRvQh9fmBRz6PWCJWUDXm1Zyzt5YSNrPCGehzZ7p+2FpnwP8+hAvc33CRQ2narmpun0tgyKkM48g2qlo3o2Wo1g6EihJByNSDoHSLaLu95utl8lGqlFxNo+Paur8POKOQArHjkn1LeSRDmQgN7U/dFeUtQKhEMSXALs9YB8f3mPdbz7LmoHRjPrQKmuo0AnhIHHzBGSV7B4mNJ+ND/BBvEluOYEa31KHOwGpHPwsX5+jhApeYYY4FKjEhjvWbWSmXecKD7xwlf7oNsdyCTYrpAsypbsy5w9yihJHkKDiTPvm/fDGdwzVZGPMcy53upT1C2Q1mSJafo2SYJbk/IXf7w6dYQLg/oPWzgC8g8cjvTjrmdSGgjN+ltWdYQeA/nX5Hqxl73L3R8piSqua/uuaitBXNQPzgB5kOi38AK/jAug==",id);
                        var tEMSTYYzMdelNE_query;
                        tEMSTYYzMdelNE_query=qCompressed(1.0,"&2fb$eJyFUkuTojAQ/jO9Ry2DinqMEFx8gJPE3XEuFJA4pEaBgTgO8+s3IDtl1R72lnR//T3S+bGcwtNVVs3OZgkkZ5kLKbyquGDkjEwNWSBUHV8S9XqNtSpyN9YxtnbWvx3elJKhMYTUX/kB3kYu2ZPAJYFzZAsoKvWq8vhcd8RTFoPMtdJNO7WMgXxf2ASIuyLGTaZqXVT34hwcSjD3w8A0ilJWnaQvlhb4AiOG0NAGL5ukwXp9S5bz40cmInRTlQxLo/7eRuyIBLAN4c7PiATc50cmoX6TOs3uBnzB0iEC5/pCS+/wHpJmbZusCQhZqY/Hl6FoTNGIIox2FrWMPx7uw224Oppjl0zJGlvYasMabH+YUpvO6JwuaEJTKqhkAzQ2gqOWa+rMmA2/COXk+Y5yUhNtIIYzUJeyUrmmqQnjB5xQRhzuov/zp8Mp3I4zpV5CvpENN2vIdKdG0aLHohaMUneAHgjaIpuBv9tTI2ginoDTA3nY6l+wQama6bjSXm/ZbGMBnvt8+QoWI+dpc8bZIUJFST51dRXSEJt94n3UL7r/dn6ui/vvoIhasnuPCXjYIb2lMTKTMbDfZM+jrv5t90H29HmwJjht2Np+q8+trJPFl5OsuuHl1rjvhP8AXkftMA==",id);
                        skConstraint(sketch, "O0xEZbmpYJXx.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "O0xEZbmpYJXx.0.end", "externalVertex" : qUnion([TTCDpwmBjuorkc_query]), "externalVertexEdge" : qUnion([qCoEdge(jugoYGsfFHuEQn_query, tEMSTYYzMdelNE_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ekFJSbDiJVMdIM_query;
                        ekFJSbDiJVMdIM_query=qCompressed(1.0,"&269$eJyFkUFzmzAQhf/M9miPRTG2j7IQLnYMzkpuQy4MICVoGhsCOC799RU40/FMD72ttLvvvW/2y3oOjxfd9Pu5IA4o02an3Lxess5UZz/rMursnX87sq+1IF8hxnATRvQh9fmBRz6PWCJWUDXm1Zyzt5YSNrPCGehzZ7p+2FpnwP8+hAvc33CRQ2narmpun0tgyKkM48g2qlo3o2Wo1g6EihJByNSDoHSLaLu95utl8lGqlFxNo+Paur8POKOQArHjkn1LeSRDmQgN7U/dFeUtQKhEMSXALs9YB8f3mPdbz7LmoHRjPrQKmuo0AnhIHHzBGSV7B4mNJ+ND/BBvEluOYEa31KHOwGpHPwsX5+jhApeYYY4FKjEhjvWbWSmXecKD7xwlf7oNsdyCTYrpAsypbsy5w9yihJHkKDiTPvm/fDGdwzVZGPMcy53upT1C2Q1mSJafo2SYJbk/IXf7w6dYQLg/oPWzgC8g8cjvTjrmdSGgjN+ltWdYQeA/nX5Hqxl73L3R8piSqua/uuaitBXNQPzgB5kOi38AK/jAug==",id);
                        var ErYiwYOggQFMTO_query;
                        ErYiwYOggQFMTO_query=qCompressed(1.0,"&2fb$eJyFUkuTojAQ/jO9Ry2DinqMEFx8gJPE3XEuFJA4pEaBgTgO8+s3IDtl1R72lnR//T3S+bGcwtNVVs3OZgkkZ5kLKbyquGDkjEwNWSBUHV8S9XqNtSpyN9YxtnbWvx3elJKhMYTUX/kB3kYu2ZPAJYFzZAsoKvWq8vhcd8RTFoPMtdJNO7WMgXxf2ASIuyLGTaZqXVT34hwcSjD3w8A0ilJWnaQvlhb4AiOG0NAGL5ukwXp9S5bz40cmInRTlQxLo/7eRuyIBLAN4c7PiATc50cmoX6TOs3uBnzB0iEC5/pCS+/wHpJmbZusCQhZqY/Hl6FoTNGIIox2FrWMPx7uw224Oppjl0zJGlvYasMabH+YUpvO6JwuaEJTKqhkAzQ2gqOWa+rMmA2/COXk+Y5yUhNtIIYzUJeyUrmmqQnjB5xQRhzuov/zp8Mp3I4zpV5CvpENN2vIdKdG0aLHohaMUneAHgjaIpuBv9tTI2ginoDTA3nY6l+wQama6bjSXm/ZbGMBnvt8+QoWI+dpc8bZIUJFST51dRXSEJt94n3UL7r/dn6ui/vvoIhasnuPCXjYIb2lMTKTMbDfZM+jrv5t90H29HmwJjht2Np+q8+trJPFl5OsuuHl1rjvhP8AXkftMA==",id);
                        skConstraint(sketch, "O0xEZbmpYJXx.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "O0xEZbmpYJXx.0", "externalSecond" : qUnion([qCoEdge(ekFJSbDiJVMdIM_query, ErYiwYOggQFMTO_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var eTGGxpbgDnaMAf_query;
                        eTGGxpbgDnaMAf_query=qCompressed(1.0,"&5a0$eJyFVF13qjoQ/TO5j7pM+NJHhNCDVrAT2qovLD5CzaoKB6LV8+tvQO1i3XtcfRsyk71nz87wz9RAL0deXxYmS1G644ec515d7m3sjNQZJigXTbJPxccxkaI8uIlMbLIg/89El4ozrKEQ/Cc/sJ9jly5p4NLAWbMJKmvxIQ7JrumADZYgfpBCXtpb0wTR7w+mI+o+UdXNVjSyrK+HY+QAtSM/DFSirHjdUfr5lCA/tzHDeGgib6tnwWz2lU7H69M2j/GXqHlYKfbfrcQOKEdsTiPnV0yDyI/WjKPmk8tse23Az1k2xMg5bqDyXn+H9DIzldYU5bwWp/5kAGuAR4BtvCBAVH9RuAyfw6e1Cjtlgjc2sUkrVtXeAgNMsGAME0ghgxw4G2BNEY5aLMOxmIneKER0da1yMiVtkA8tJPZVLQ4SMiXGDyIKjDqRi3/Gz4YG+lpbQmzCaM4vkbJhKzs2wJNbLW6LceYOcA+gPWQW8hdLUIRKYoEieKU9V+/Fqko0TCa19G4tKzcmyHNX+z/BZOS8zHf29jXGZUXPsj7mXAErP+1lfDP69uz8gyw7HeZ9rKCBbhsPlWnobfOratbNxLPOmSyrRzMmyXBARuihBYVKp4/TrUPG3SEdebZDuxpSKMGg4W89beZuiHYP9GvQU4SBtJPW8Y2pQ0gQe6fLqIfRv/FwBjo6vFfzyefqvTyH4Y4X8r/IoFs/4d1NG3DkbfTyuByHb+PZOik+YnJnQglzPqh8lom7z3sc33eJWsBApiys6xX7PO02WXf5Z3YwRt8kxfZ8KleanefzUV+IYXVQf+FVD23XXPZuVr78gcVs8hJrZTUtyx1PDmqsBlpQeLpNFAzjUeeitMXJe2N6UARkHvfnBkZfL5jGX1sZ6HhoDQcaR+mdHEzSW7New8X5leh2dmEz87PZtZvhbJN9wWvVcIamz2rB4ut/4F8mhqxa",id);
                        var cPRdsnJNpWAcJp_query;
                        cPRdsnJNpWAcJp_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var qdjxdiJNJiERHj_query;
                        qdjxdiJNJiERHj_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "0ZlsNGc2cjAa.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "0ZlsNGc2cjAa.0.start", "externalVertex" : qUnion([eTGGxpbgDnaMAf_query]), "externalVertexEdge" : qUnion([qCoEdge(cPRdsnJNpWAcJp_query, qdjxdiJNJiERHj_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var tKOQvMibiSgBvc_query;
                        tKOQvMibiSgBvc_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var QJTddcZyxHCOoq_query;
                        QJTddcZyxHCOoq_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var akAwJDUaejtAIO_query;
                        akAwJDUaejtAIO_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "0ZlsNGc2cjAa.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "0ZlsNGc2cjAa.0.end", "externalVertex" : qUnion([tKOQvMibiSgBvc_query]), "externalVertexEdge" : qUnion([qCoEdge(QJTddcZyxHCOoq_query, akAwJDUaejtAIO_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var jsMhhEWkphfntC_query;
                        jsMhhEWkphfntC_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var ErEoytTwFnwhEY_query;
                        ErEoytTwFnwhEY_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "0ZlsNGc2cjAa.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "0ZlsNGc2cjAa.0", "externalSecond" : qUnion([qCoEdge(jsMhhEWkphfntC_query, ErEoytTwFnwhEY_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Hms6B48i4beB.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "O0xEZbmpYJXx.0.end", "localSecond" : "Hms6B48i4beB.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "Hms6B48i4beB.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "0ZlsNGc2cjAa.0.start", "localSecond" : "Hms6B48i4beB.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var pvoWhhSmkzvvOC_query;
                        pvoWhhSmkzvvOC_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var YiIVjJAgCaVwTM_query;
                        YiIVjJAgCaVwTM_query=qCompressed(1.0,"&4e3$eJyFUltzqjAQ/jM5jzqGi8ojQvDgBTTBVn1hAkTJiEAhWu2vPwG145m207cl7H633T8jHSxPrLrO+yQCUcbyhCVOVRxNaPXkG1RAwmt6jPj+RAUvcpsKaipz5euf4FoyAlXgY3fseuYstNECeTbyrA0xQFHxPc9pVrfAOqGA5YKLazM1ogB9fhANIHuMpJqU16Kobo9DYGFkBq7vyR9FyaqW0k1GCnATExIIu33gpFrsTSbv0Wi4OadJCN95xfxSsr81FlugBJApCqy/IfICN9gQBuoDE3F6E+AmJO5CYJ22uHRWbz66TvrSawQSVvHzczIYqhj2MDThXMGK1Bf4C3/mjzeybJ1xVpuKqTRmZe+90HEfD/AQGzjCMU4wIx2oSsJeg6VbA9IHLwgHaH3rsmJprZN0B4Afy4rnAsfSjOsFCBNkBTb8HT/u6uB9M+B86wdTdg3kGlLRsmFo3Hth0wxjuwOfAJpHMgDufIElobS4AwFeoaetPpplF6+JoJVw7pLlNgzg2Ovjh2f0rOU0M9NVCIsSXUR1SpgElvs0F+F90fezc3NR3K6jMaQ+Cu1W3ILGKtZMiBXYpqUBx7TQXbAKJS4F5BUtgrB5/zr3Y0YayF/LqXFYvxYX38/YTsg21XhCxir9De9hvcOAs9WK02LovwwnG7rbh8qDCVBi7ZGYCWofkyeOz1lFnrEnIuJX1Zocztk2bod/Z8ea+kmySy/nYq2aSTLtPRvRaAv1Da9cV1Zfj3ZcLD/wfGIsQ7UoR0WRMZrLWHUwR3h8TxRrw5+U88LkZ+eFaN7OU6bhc25Y/0+KPvxWSkc1uoNuR+2D6EGO9W8ylnp3l5WimfGVTPqHOmvOy0rpcceq9gxGM3ml7YH9A5T/eEM=",id);
                        skConstraint(sketch, "Hms6B48i4beB.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "Hms6B48i4beB.0", "externalSecond" : qUnion([qCoEdge(pvoWhhSmkzvvOC_query, YiIVjJAgCaVwTM_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var RDRzsadBAghEKy_query;
                        RDRzsadBAghEKy_query=qCompressed(1.0,"&596$eJyNU1lz2jAQ/jPqIwySD+BR2CI1BJusnATy4vEhBw0GO0aQ0F9f2UDG0zZt39ba4zvW+21ioYejqM8LmycoKcQ+E9m0LncUOwP9hgnK5CHeJfL1GCtZ7t1YxZQsyO+Z8FwJjg0UgHfn+fQ+ctmS+S7znTUfo7KWr3IfF4d2sMVjJPZKqnPTNYkR+/zgJmLuHdNsNvKgyvryOEIOMBp6ga8TZSXqFtLLJgR5GcUc476Nphsz9Wez92QyWp82WYTfZS2CSqO/NRLbQRnicxY63yPmh1645gIdtkKlmwsBL+NpHyPn+ALV9PEtYOeZrbUmKBO1PHWdAWwAHgCmeEGAaH5hsAzug7u1DltlUhwooaQRq2sp0dVtbIENQxjBGBJIIQOhES20f67m4+3qufwIAu3URoHlDLmNnhiEbHVpcFIttJf1h0juqlruFaRamueHDDhzQreH/wuuh8d9ExUi1xiAx9csbtI4dXGno3njQ+QtlqBRtMochfDIOou9FesqeeAqrtX0ylMvZIym7mr3wx8PnId5QTePES4r9qHqYyb0YL1Suoyuu77+ed5ela0I++YsGGBS++9qDKTKCggGPPzS4obO1tsqNnszQvOND3JZFELROv1qMGmaekQg3O7CRFPqsLaI5FolGPhTRJO5OW/cAvMSdGTgL9n1cIze10MpX4JwLs6hLjLya1WLEyP+zJZhB6k7t9H+SweYw3/h3/bUE2j6YpbH5Sh4Gs3Wcf4akRszFHPnlal7Fbu7rIPx2Uv02fkq4UFdr/j2VLykbfO/0cEUnyD55uNUrgyaZfNBV4hltaP+gKv/reJw3rlp+fADFrPxQ2SU1aQsCxHvtV0WWjC4uzoFlvEVc1lSeZo+cdPPfTKPur6BlXSp2MYfqfRM3B/2e4ZAyQ0c7EHnsDqE849HYtL0zGf29lA0x+Bs4l0uak04RZN7fVPR5d5/AgUvq/U=",id);
                        var FmDHitsePMWCYS_query;
                        FmDHitsePMWCYS_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var PsWIONvzrFvDPM_query;
                        PsWIONvzrFvDPM_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "upuOyQ09YgpJ.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "upuOyQ09YgpJ.0.start", "externalVertex" : qUnion([RDRzsadBAghEKy_query]), "externalVertexEdge" : qUnion([qCoEdge(FmDHitsePMWCYS_query, PsWIONvzrFvDPM_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var MUruNajuQYkBjL_query;
                        MUruNajuQYkBjL_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS0filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var YekJDIvDEjHalU_query;
                        YekJDIvDEjHalU_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var DnqcJxYkIKRbHY_query;
                        DnqcJxYkIKRbHY_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "upuOyQ09YgpJ.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "9", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "upuOyQ09YgpJ.0.end", "externalVertex" : qUnion([MUruNajuQYkBjL_query]), "externalVertexEdge" : qUnion([qCoEdge(YekJDIvDEjHalU_query, DnqcJxYkIKRbHY_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var EOaqajRFxsGNNO_query;
                        EOaqajRFxsGNNO_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var VQjsdZawKwdLqT_query;
                        VQjsdZawKwdLqT_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "upuOyQ09YgpJ.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "upuOyQ09YgpJ.0", "externalSecond" : qUnion([qCoEdge(EOaqajRFxsGNNO_query, VQjsdZawKwdLqT_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "CU0K1Hkr2nLJ.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "upuOyQ09YgpJ.0.start", "localSecond" : "CU0K1Hkr2nLJ.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var wZBeBxuAocqMSd_query;
                        wZBeBxuAocqMSd_query=qCompressed(1.0,"&503$eJyNU0mTojAU/jOZo5ZhUTgiBAcXsBPsVi9UgCgpERhAW/vXT0DtYaqd6rmFt33Le/wYq+DlxMrrYkhCEKYsi1lsl/nRgOZAxKAEYl7RY8j3J1rzPLNoTQ1pIX3N+NeCESgDDzsTxzXmgYWWyLWQa26IDvKS73lG06odrBIKWFbz+tp0jSlAnx9EAciaIMEm4VWdl7egBkyMDN/xXJHIC1a2kE48loATG5BA2B8CO1Eidzp9D8fa5pzEAXznJfMKgf6rkdgOigGZId/8GSDXd/wNYaA6sDpKbgScmER9CMzTFhf26peHrtOh0BqCmJX83HUGQxnDAYYGXEhYEvx8b+nNvclGPFtlnFWGZEiNWFFrSKK6fat4iEdYwzoOcYRjzASiCrK3YqYf1m/5xfOEU0mNVXNEhuAVYR+tbw1mJIT24v4I8GNR8qzGkZDmuD7CBJm+1YP/BdeDel8BKdsJDAz1exY2aRhZsNPRxMgIOIslFihC5Q74eIU6i30UiypekZqWtX3nKRaiA9taHz9cfWC+zFIjWQUwL9ClLk8xE4PFSo1lcN/1/fKcrM7/iJAfD+X2uHmNZazcjuiplz1IwftmxPnW82fs6rdGKsA2THSvlaFAp4C8oaUfNPGv07HU+CCHnQ4sR9+xeAjvMWBvlfy01LxXbbqhu30gPfgBSsw9quc1tY5xB+OzVxJ37NYh8cpyTQ7ndBu1zd+jY0X+BNkll3O+lo04ng26QhTajnqCK5aVVtejFeUvH3gx1V8COS/GeZ4ymgm7VLBAeHJ3Civav5jz3OBn+5Uo7s6VZkHXN6z+RUXVnlLpyVp/1O/JKggf4FhV7xMk9mQrnSvuiNldVpJiRFcyHR6qtLk8M6HHHSuFmAiM5+KAg9vP9RtLDIKO",id);
                        var CqiQllCSoYlKjM_query;
                        CqiQllCSoYlKjM_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var reQucxhrCBhwIG_query;
                        reQucxhrCBhwIG_query=qCompressed(1.0,"&4e4$eJyNUlmTojAQ/jPZRy3DofCIEFw8wOngjPpCcURJicAgOjq/fgPqlFvj1uxbJ318R/evoYpejqy6zPo0QlHG8oQldlXsDWz2xB+WUMIP4T7i22NY8yK3wjo0pJn0PeNfSkaxjDxwRo5rTAOLzIlrEddcUR0VFd/yPMwO7WCVhojlNa8vTdcwROTrQRVErBERbFJ+qIvq+qkhE4jhO54rEkXJqhbSSYYSchIDU4y7fWSnSuyOxx/RUFud0iTAH7xiXinQ3xuJ7aAE0Qnxzd8BcX3HX1GGDjtWx+mVgJPQuIuReVxDaS/ePXIZ94XWCCWs4qdHZwDLgHuADTyTQBL8fG/uTb3RSoStMs4OhmRIjVhRa0iiuo1V6MMANNAhghgSYAJRRflbOdF3y7fi7HnCqbQG1RzQPnol4JPltcGMhdBO0h0gvi8rntcQC2mO6xOgxPStDv4vuA7WuwrK2EZgANZvWdykcWzhh47mjw6QM5uDQBEqN8iHBXlY7L1YVPEDrcOqtm88xUJ0ZFvL/aer98yXSWakiwAXJTnX1TFhYrBYqTEPbru+XZ6T18X1QBoR8j1QrsHVa5BBudU887KDQ/SxGnC+9vwJu/itkQqyDZPcamUs0ENE38jcD5r/79NBanyQo4cOkOOfWNyFdxiy10pxnGveqzZehZttIN35oZCaW1JP69DaJw8YX72SuGO3jqhXVUu6O2XruG3+GR0U+Qtkk55PxVI2kmTSexSihO2oJ7hiWdnhsrfi4uUTZmP9JZCLclgUGQtzYZeKZgRGN6dA0f7FnBcGP9mvVHE3rjQJHn0D9S8qqvaUSkfWuoNuR1ZRdAcH9YnHgu/mvJAUI77QcX93yJrjMtNwv2FVu97hVNxoe15/ADiDec4=",id);
                        skConstraint(sketch, "CU0K1Hkr2nLJ.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "CU0K1Hkr2nLJ.0.end", "externalVertex" : qUnion([wZBeBxuAocqMSd_query]), "externalVertexEdge" : qUnion([qCoEdge(CqiQllCSoYlKjM_query, reQucxhrCBhwIG_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var cqCHVOGqHqDVhf_query;
                        cqCHVOGqHqDVhf_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var YRXTBRDvZToZzK_query;
                        YRXTBRDvZToZzK_query=qCompressed(1.0,"&4e4$eJyNUlmTojAQ/jPZRy3DofCIEFw8wOngjPpCcURJicAgOjq/fgPqlFvj1uxbJ318R/evoYpejqy6zPo0QlHG8oQldlXsDWz2xB+WUMIP4T7i22NY8yK3wjo0pJn0PeNfSkaxjDxwRo5rTAOLzIlrEddcUR0VFd/yPMwO7WCVhojlNa8vTdcwROTrQRVErBERbFJ+qIvq+qkhE4jhO54rEkXJqhbSSYYSchIDU4y7fWSnSuyOxx/RUFud0iTAH7xiXinQ3xuJ7aAE0Qnxzd8BcX3HX1GGDjtWx+mVgJPQuIuReVxDaS/ePXIZ94XWCCWs4qdHZwDLgHuADTyTQBL8fG/uTb3RSoStMs4OhmRIjVhRa0iiuo1V6MMANNAhghgSYAJRRflbOdF3y7fi7HnCqbQG1RzQPnol4JPltcGMhdBO0h0gvi8rntcQC2mO6xOgxPStDv4vuA7WuwrK2EZgANZvWdykcWzhh47mjw6QM5uDQBEqN8iHBXlY7L1YVPEDrcOqtm88xUJ0ZFvL/aer98yXSWakiwAXJTnX1TFhYrBYqTEPbru+XZ6T18X1QBoR8j1QrsHVa5BBudU887KDQ/SxGnC+9vwJu/itkQqyDZPcamUs0ENE38jcD5r/79NBanyQo4cOkOOfWNyFdxiy10pxnGveqzZehZttIN35oZCaW1JP69DaJw8YX72SuGO3jqhXVUu6O2XruG3+GR0U+Qtkk55PxVI2kmTSexSihO2oJ7hiWdnhsrfi4uUTZmP9JZCLclgUGQtzYZeKZgRGN6dA0f7FnBcGP9mvVHE3rjQJHn0D9S8qqvaUSkfWuoNuR1ZRdAcH9YnHgu/mvJAUI77QcX93yJrjMtNwv2FVu97hVNxoe15/ADiDec4=",id);
                        skConstraint(sketch, "CU0K1Hkr2nLJ.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "CU0K1Hkr2nLJ.0", "externalSecond" : qUnion([qCoEdge(cqCHVOGqHqDVhf_query, YRXTBRDvZToZzK_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "9EuPHiy4HQzJ.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "CU0K1Hkr2nLJ.0.end", "localSecond" : "9EuPHiy4HQzJ.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var aeuKVJBUuDONwk_query;
                        aeuKVJBUuDONwk_query=qCompressed(1.0,"&503$eJyNU8mSokAQ/Zmao4bFInBEKGxcQLPQFi8ES9kSotCAjvr1U6L2ENFO9NyK3N6Sya+BjOZHVl6mfRqhKGOHhCVWme91bPR4DAsoSatwH6Ufx7BO84MZ1qEuTIXvGe9SMIpF5II9tB19EphkRhyTOIZPNZSX6Ud6CLOqGSzTELFDndaXW9cgROTrg0qImEPC2WzTqs7Le1BFBhDds12HJ/KClQ2knQwEZCc6phh3+8jaSrEzGv2OBqp/2iYB/p2WzC04+udNYjMoQXRMPOMtII5nez5lqNqxOt7eCdgJjbsYGcc1FNbi0yWXUZ9rjVDCyvTUdgawCLgHWMdTAQTOz3Nn7sQd+vzZKEtZpQu6cBPLa3WBVzdvGfqggAoaRBBDAowjyujwXoy13eo9P7sud2pbg2wotI+WBDyyujcYMRfaSboKSvdFmR5qiLk02/EIUGJ4Zgf/F1wHa10JZWzDMQBrjyy+pXFs4lbHLUYVZE9nwFG4yg3yYEFai30W86q0onVY1taDJ1+Ihixztb86Ws+YjzN9uwhwXpBzXR4Txgfzleqz4LHrx+XZhzr/K0J8PqT74+41iCDdj+illx0couX6raj8SrOUc9wYKSFLN8ijVsQcPUT0ncy84Bb/Ph2wwoeLUasDxPgnFk/hHYastZQfZ6q7VEd+uPkIhCc/ZEinMxmXk/5CSVsYX70Cv2Onjqhbliu6O2XruGn+GR0k8QtEWV/9deZLm/nVbQuRwmbUC1y+rKy67M04n19hOtLmgZgXgzzPWHjgdsloSmD4cAok9V/M01xPT9aSSs7GEcZB2zeQe20qsvqSSkdUu0q3I8ooeoKDLD8mCOzFVlpX3BKzOS8ESY8vdNTfVdnt8oxtuN+wkouJ0WDCDzi4/1x/AGmEggY=",id);
                        var ynzWuUrnzbiOVy_query;
                        ynzWuUrnzbiOVy_query=qCompressed(1.0,"&26c$eJyNUV2TojAQ/DNzj1qGQ8THGIKHruBO4qn3QvERl9QqsIC76/76C3h1ZdW93Ntkenq6O/NtMYXnq2pum6kgFuS6TS6pfrkmna5KL+kSam2sfxF5q5Ug3yHCYBmE9Cn2+JaHHg/ZUcyhavSLLpNzSwmbmMUJqLLT3a1nLRLgfx/CBu4tuUih0G1XNfemCww5lUEUGqCqVTNIBvnCgiCnRBAydsAv7CxcrT7ShXt8L/KYfOhGRbVRf+vjDItyEGsu2Y+YhzKQR6GgfVVdVtwNBLnIxgTY9RfW/u4t4reVY7KmkKtGv6vcb6rLEMBBYuEJJ5RsLCTGnoy20VO0PJpyCKZVSy1q9VnNKDXDQ2njFB2coYsJpphhrzeFcl+v56+HffUZReafig5t5ggHfnKU/HAnsNTEHGXjGehL3eiyw9QEC0LJUXAmvRH5H7URccc2nNXJSCBx/6Ckh0nqkQdG3xMzCDZbNCIm4wkk7vjDVQeTNviU8QeL5hJz8L3D5SucT9jz+kyLXUyqmn92zTVXZmkCYs+3Mu6JvwGfu8JD",id);
                        var kFwxGENlhlxIEQ_query;
                        kFwxGENlhlxIEQ_query=qCompressed(1.0,"&2fe$eJyNUk2TojAQ/TO9x7EMKsoxQnDxA5wOrroXio84pFRgIM7o/PoN6E5ZtZe9dbr79XuvOz+mI3i9iPq2MnkCyUkUmcjcujxTYvd1jhiQySY+J/LtEitZFk6sYmqsjH8r4a0SnAwgQG/m+XQZOWzNfIf59p5bUNbyTRbxqekGj3gMolBS3VrUNAb2/eBDYM6MaTW5bFRZ35MTsJHR0At8XSgrUXeUXjY1wMso4YT0THDzYerP55/JdLL/yLOIfMpaBJVmf28tdoMy4AsW2j8j5odeuOcCmqNQaX4X4GU87RGwL7+xcjfvAbvNTe01gUzU8uN5M0gGSPpIKFkZaGh9YbAOlsFsr8POmRQNNajRmtW91NDdXTxCE8c4QQsTTDFDoRlHUGyrhXXcbctrEOhN5QpH9pib8IthyHZ3gJ1qoy9ZbwzyXNWyUJhqa54fMuTMDp0X8l90L8TqDeEkDpoDifWokrZMUoc8IdocH4O3WqNm0S4PEOKGPR32b7Pukg1Xca3ch059EAtcZ3f+8q2+/bo40XwTkbJiV1VfMqEH65PSdfS49ePneYUq7x8ECRqiW8IQXGqzh6QB0cgY+Jatw6jLf8t9oj1cN8aQpjc+N4/NqaW18/h8EHUHni61+o74D5BW7rk=",id);
                        skConstraint(sketch, "9EuPHiy4HQzJ.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "9EuPHiy4HQzJ.0.end", "externalVertex" : qUnion([aeuKVJBUuDONwk_query]), "externalVertexEdge" : qUnion([qCoEdge(ynzWuUrnzbiOVy_query, kFwxGENlhlxIEQ_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var OCAJJbfaZHpUGO_query;
                        OCAJJbfaZHpUGO_query=qCompressed(1.0,"&26c$eJyNUV2TojAQ/DNzj1qGQ8THGIKHruBO4qn3QvERl9QqsIC76/76C3h1ZdW93Ntkenq6O/NtMYXnq2pum6kgFuS6TS6pfrkmna5KL+kSam2sfxF5q5Ug3yHCYBmE9Cn2+JaHHg/ZUcyhavSLLpNzSwmbmMUJqLLT3a1nLRLgfx/CBu4tuUih0G1XNfemCww5lUEUGqCqVTNIBvnCgiCnRBAydsAv7CxcrT7ShXt8L/KYfOhGRbVRf+vjDItyEGsu2Y+YhzKQR6GgfVVdVtwNBLnIxgTY9RfW/u4t4reVY7KmkKtGv6vcb6rLEMBBYuEJJ5RsLCTGnoy20VO0PJpyCKZVSy1q9VnNKDXDQ2njFB2coYsJpphhrzeFcl+v56+HffUZReafig5t5ggHfnKU/HAnsNTEHGXjGehL3eiyw9QEC0LJUXAmvRH5H7URccc2nNXJSCBx/6Ckh0nqkQdG3xMzCDZbNCIm4wkk7vjDVQeTNviU8QeL5hJz8L3D5SucT9jz+kyLXUyqmn92zTVXZmkCYs+3Mu6JvwGfu8JD",id);
                        var nvhsLWLqzrxVUf_query;
                        nvhsLWLqzrxVUf_query=qCompressed(1.0,"&2fe$eJyNUk2TojAQ/TO9x7EMKsoxQnDxA5wOrroXio84pFRgIM7o/PoN6E5ZtZe9dbr79XuvOz+mI3i9iPq2MnkCyUkUmcjcujxTYvd1jhiQySY+J/LtEitZFk6sYmqsjH8r4a0SnAwgQG/m+XQZOWzNfIf59p5bUNbyTRbxqekGj3gMolBS3VrUNAb2/eBDYM6MaTW5bFRZ35MTsJHR0At8XSgrUXeUXjY1wMso4YT0THDzYerP55/JdLL/yLOIfMpaBJVmf28tdoMy4AsW2j8j5odeuOcCmqNQaX4X4GU87RGwL7+xcjfvAbvNTe01gUzU8uN5M0gGSPpIKFkZaGh9YbAOlsFsr8POmRQNNajRmtW91NDdXTxCE8c4QQsTTDFDoRlHUGyrhXXcbctrEOhN5QpH9pib8IthyHZ3gJ1qoy9ZbwzyXNWyUJhqa54fMuTMDp0X8l90L8TqDeEkDpoDifWokrZMUoc8IdocH4O3WqNm0S4PEOKGPR32b7Pukg1Xca3ch059EAtcZ3f+8q2+/bo40XwTkbJiV1VfMqEH65PSdfS49ePneYUq7x8ECRqiW8IQXGqzh6QB0cgY+Jatw6jLf8t9oj1cN8aQpjc+N4/NqaW18/h8EHUHni61+o74D5BW7rk=",id);
                        skConstraint(sketch, "9EuPHiy4HQzJ.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "9EuPHiy4HQzJ.0", "externalSecond" : qUnion([qCoEdge(OCAJJbfaZHpUGO_query, nvhsLWLqzrxVUf_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ZljILONNOURMvA_query;
                        ZljILONNOURMvA_query=qCompressed(1.0,"&596$eJyNU1tzokoQ/jOzj1rOcJNHxCGLRtAeTKIvFJchTolCAF3Nrz8Daoo6Z3N235rpy3dp+sdEQ6sTr64LncUozvkx5alTFQcL2yP5hglKRR0dYvF+ihpRHKdRE1lkQf6bCa4lZ1hBPrhPrmc9h1O6pN6UevaGmaioxLs4RnndDdZYhPixEc217ZpEiH59MBXR6ROVbHaiborq9jhGNlArcH1PJoqSVx2km04IclMLM4yHOnJ2auLNZr/iyXhz3qUh/iUq7pcS/aOV2A1KEZvTwP4ZUi9wgw3jqN7zJtndCLgpS4YY2actlM76w6fXmS61xijllTj3nQGsAB4BtvCCAJH8An/pP/tPGxl2ygSvLWKRVqystYis7mINdDBgDCbEkEAKXCJq6Phazs3922tx8X3p1K4BzTaYjl4oBPTt1mAnUuggHRpIHMpKHBtIpDTXCygwagfTAf4ruAE2hyrKeSYxAJv3LG7TOJniXkf7xgzkLpYgUaTKDAWwpr3FPopllahZE1WNc+cpF2IiZ/p2+PTMkb2a59ZuHeKipJemOqVcDpYrtZbhfdf3P889NkUnQn84Cwqolv7/ahTUFCUQDNj41uKWzt7dN3T2oQTqBxtlIs95Y1XJd4NJ2zQgHOFuFypyLJt2RSSTKkHBXyLazMN55RGot6AnA3/LboAj9LL9Wdab2nSMSyKLlOxe1eFEiL3SZdBD6s+Vwv/dAarxJ/zHngYcOVu1OC3H/st4tomy95A8mCFbPV/ovHrW14boYXz1Enl2XhMzv6re2P6cb5Ou+c/ooPIvEGP7udnmGzVbffp9IZrWjfoNrvy38vp6mCbF6hMWM3MVKkU5KYqcR0dpl4YWFJ7uToGmfMdcFJY4Oy9M9TKPzMO+b6DFfSq68lsqAxUPjeFA4Sh+gIM+6h1Wj3B2WRPVSq5spu/rvD0GexcdMl5JwgmaPMubCm/3/g8zKatt",id);
                        var hkRRufqTkrxUXL_query;
                        hkRRufqTkrxUXL_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var NXbiCCBZwTLFVp_query;
                        NXbiCCBZwTLFVp_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "VFAuYTC6KNUM.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "VFAuYTC6KNUM.0.start", "externalVertex" : qUnion([ZljILONNOURMvA_query]), "externalVertexEdge" : qUnion([qCoEdge(hkRRufqTkrxUXL_query, NXbiCCBZwTLFVp_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var GVAMbBVqNCprdE_query;
                        GVAMbBVqNCprdE_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS1filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var cSmbjyrBZdjSeU_query;
                        cSmbjyrBZdjSeU_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var ftKUASZIJnVkQI_query;
                        ftKUASZIJnVkQI_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "VFAuYTC6KNUM.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "VFAuYTC6KNUM.0.end", "externalVertex" : qUnion([GVAMbBVqNCprdE_query]), "externalVertexEdge" : qUnion([qCoEdge(cSmbjyrBZdjSeU_query, ftKUASZIJnVkQI_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ztHgjeuNxVduWW_query;
                        ztHgjeuNxVduWW_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var etcOUeLhhVywEF_query;
                        etcOUeLhhVywEF_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "VFAuYTC6KNUM.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "17", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "VFAuYTC6KNUM.0", "externalSecond" : qUnion([qCoEdge(ztHgjeuNxVduWW_query, etcOUeLhhVywEF_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "nBWj47bTX383.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "9EuPHiy4HQzJ.0.end", "localSecond" : "nBWj47bTX383.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "nBWj47bTX383.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "localFirst" : "VFAuYTC6KNUM.0.start", "localSecond" : "nBWj47bTX383.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var DHKpQNwHJMoiLg_query;
                        DHKpQNwHJMoiLg_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var UuCUUimuuZoRjk_query;
                        UuCUUimuuZoRjk_query=qCompressed(1.0,"&4e4$eJyNUkmTojAU/jOZo5ZhETgiBBsX0ARt8UKxxDYlAg1oq79+AmoXVe1Uz+0lb/mW9/6MZLA80fI6H5IIRCnNEppYZX7UoTHgf1AACavCY8Q+TmHN8swM61AX5sLPjHctKIEicLE9th19FphogRwTOYZPNJCX7INlYVq1g2USAprVrL42XaMQoO8HkQAyx4iz2bOqzsv7pwoMjHTPdh2eyAtatpB2MhKAneiQQNgfAmsvxc5k8hWNVP+8TwL4xUrqFhz9s5HYDkoAmSLPeAuQ49meTyioDrSO93cCdkLiPgTGaYsLa/XpoutkyLVGIKElO3edwVDEcIChDucCFjg/z124M3fs87BVxmilC7rQiOW1usCr21jGQ6xgFWs4wjFOMOWIMsjei6l22LznF9flTu1rLBsKGYI1wh7a3BuMmAvtJX0FsGNRsqzGMZdmOx7CBBme2YP/BdeDWl8CKd1xDAy1RxY2aRibsNPR/BEF2PMF5ihc5Q54eIU6i30W8ypWkTosa+vBky9EA5a5Od4cbWAsp6m+XwUwL9ClLk8J5YP5SvVF8Nj14/LsrM7vB9KIEJ+BdA/uXmMRS4+aV172YAjW27ei8ivNUi5xa6QELN1Aj1oRcvQQkHe08ILm/+d0DBU+XIw6HViMf2PxFN6jwNpK+Wmhumt14oe7j0B48gOGdL6gaTkbrhTWwfjuFfgdO3VE3LLckMM53cZt8+/oWBK/QZTtzd+mvrRb3tyuEClsR73A5ctKq+vRjPPlDc8n2jIQ82KU5ykNM26XDOYIjx9OYUn9F3OW6+xsrYnk7BxhGnR9w/KgS0VWX1LpiWpf6fdEGURPcCy/8Jjz3V1WgqTHVzIZHqq0OS5jHx53tGzXO5rxG23P6y9nc3lG",id);
                        skConstraint(sketch, "nBWj47bTX383.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "18", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "nBWj47bTX383.0", "externalSecond" : qUnion([qCoEdge(DHKpQNwHJMoiLg_query, UuCUUimuuZoRjk_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var uJLJXoVlqmpyXK_query;
                        uJLJXoVlqmpyXK_query=qCompressed(1.0,"&567$eJyFU1t3ojAQ/jPZRz2GqzwiBotW0Ala8YWDEGuOFyigVX/9BrwcdrfdvgUy890m86unoumR5ZexRldotWOHhCV2nu5NbHXEPyyhhBfRfsXfj1HJ00M/KiNTGkv/3viXjFEsIw+cgeOar2GfTIjbJ64VUAOlOX/nh2hX1MAqjRA7lLy8VF29CJHnB1UQ6Q+IULPhRZnmt59dZAExfcdzxUWasbymdJKehJzExBTjtobsjRK7w+HnqtcNTpskxJ88Z14m2D8qizVQguiI+NZLSFzf8QPKULFlZby5CXASGrcxso5LyOzZh0cuQ014XaGE5fzUTAawDLgD2MRjCSShz/cm3qs3CMSxdsZZYUqmVJkVtfeDChro0AUDVhBDAoy2sCwI1QpLtXSqoTkBnyxuVVYsrLWSto74Psv5oYRYmHFcnwAllt9v4Z8J4raK5suXrAgKw9bPsZjDpqzpABv3WlwV47iPG/3VP6ojZzwBQSgsrpEPM9KY6qNYVPGCllFe2nfJYhoGsvuL/dU1OtZ0tDM3sxCnGTmX+TFhAljM05yE90Hfn51zKNPahvaIFWRQTPXb5NZtGZVpBhL+1ntLitBnoHO+9PwRu/iA9UfUCrJNi9Qd0looBxk/hVU3j2Dlx0G5HRrSsKAWtHJy560RIkTfyMRvYDQ7/qO0gw5v2cjYLt7Ss+f9jQuK/BPaI/sWQ/ZSSY+TrjfvDoNo/R5KDx5kKaczGeWv2kznDY5nryT2yC1X1MvzBd2edsu4bv6ZHZT4SaIvr8FyFyjr6fUPI6pcQ33BK97Lrrjs+3E6vcJ4aExDOc16abpj0UGEqqIxgcE9T1Dxd8p5avKTPaeKu3alUdjMDVSjKUXDX0ppyWLd2i05QqsHOaissSwNwevzTFLM+EKH2rbYVQ/c2kT7NcuF4Bj1XsWehLd1/g1ymp1i",id);
                        var VodaqleUXGeHJB_query;
                        VodaqleUXGeHJB_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var DYCdRtIHAJCfwN_query;
                        DYCdRtIHAJCfwN_query=qCompressed(1.0,"&4e1$eJyFUktzokAQ/jOzRy2Hh8ARYTBoBO1BI14oHmOkRCCArvrrd0BNuZWkcmuG7u/V/Wcko8WRVZfZkEYoyliesMSqioOOjQF/wwJK0jo8ROn7MWzSIjfDJtSFmfD1j3cpGcUicsEe247+GphkThyTOIZPNVRU6Xuah1ndAcs0RCxv0ubSTo1CRD4/qISIOSZczS6tm6K6ParIAKJ7tuvwH0XJqo7STkYCshMdU4z7Q2TtpNiZTP5GI9U/7ZIA/00r5pac/aO12AEliE6JZ7wExPFsz6cM1XvWxLubADuhcR8j47iB0lp+uOQyGXKvEUpYlZ6ekwEsAh4A1vFMAIHr89y5++qOfV52zlJW64IutGZ5772QYQgKqKBBBDEkwGgPi5xQbrFkQ6FDtCLgkfWty4i5tV7SV1B6KKs0byDmZmzHI0CJ4Zk9/DtB3JfRavNS1n6tWco55nvYNR0dYO3ei9tmHJv4ab59owqyZ3PghNziFnmwJE9bfTTzrrSmTVg11l0y34aGLHN9uDrawFhMM323DHBRknNTHRPGgfk+9XlwX/T97Oy8KW7X0foRH4V0K25BgwiSjkHAXVoSsnSD3AWLmOOGiL6RuRe071/nfoyoJwxQ/lZOtf36rTi7Lm8StSdcEMPf0B7GewxZG6k4zlV3pU78cPseCA8eZEinM5lWr8Olkj5xfM4K/IidJqJuVa3p/pRt4m74d3aQxE8SZXP1N5kvbRfX/4xIYQf1DS9fVlZfDmZcLK4wm2iLQCzKUVFkLMx5qDKaERjf8wRJ/Ul5WujpyVpRydk6wjR4zg3kwbMUWf1WSk9U+0q/J8ooepCD/E3GXO/2vBQkPb7QyXBfZ+1xGbvwsGVVdwSjV36j3Xn9A2N6dmk=",id);
                        skConstraint(sketch, "ttQTYnZZJrcH.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "19", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "ttQTYnZZJrcH.0.start", "externalVertex" : qUnion([uJLJXoVlqmpyXK_query]), "externalVertexEdge" : qUnion([qCoEdge(VodaqleUXGeHJB_query, DYCdRtIHAJCfwN_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var jrLCDRyLmBoyVq_query;
                        jrLCDRyLmBoyVq_query=qCompressed(1.0,"&500$eJyFU1tzqjAQ/jM5jzqGi8AjQrB4AU3Qii8Ml1gzolBAq/76ExB7ONN2+rZsdr/L7vJnJIPlmRa3+ZBEIErpKaGJVWRHHRoDnoMCSFgZHiP2dg4rlp3MsAp1YS58ffFuOSVQBC62x7ajzwITLZBjIsfwiQaygr2xU5iWDbBMQkBPFatuddcoBOjzg0gAmWPE1exZWWXFI6kCAyPds12HP2Q5LRpKOxkJwE50SCDsD4G1l2JnMvmIRqp/2ScB/GAFdXPO/l5bbIASQKbIM14C5Hi25xMKygOt4v1DgJ2QuA+Bcd7i3Fq9u+g2GXKvEUhowS7dyWAoYjjAUIdzAQtcn+cu3Jk79nnYOGO01AVdqM3y2jaQ8RArWMUajnCME0xJD4qcUK6xZEMhQ7BG2EObR5URc2u9pK8AdswLdqpwzM3YjocwQYZn9uDvBHFfBuvtS176pWYp15jvYV81dBhqbS2si2Fswk5/nSMKsOcLzAm5xR3w8Ap1tvos5lWsJFVYVFYrmW9DA5a5Od4dbWAsp6m+XwUwy9G1Ks4J5cB8n/oiaBfdnp19qrJ/fsRnID2Cx6CxiCUdYgE205KApRuoFSxCjhsC8ooWXlDnv/b9OKKeMACn13yqHTav2dV1eZGodXCxGP6G9jTeo8DaStl5obprdeKHu7dAePIAQ7pc0bSYDVcK63B89gr8iJ0qIm5RbMjhkm7jpvl3diyJnyTK9u5vU1/aLe//GZHCBuobXr6stLwdzThb3vF8oi0DMctHWZbS8MSHKoM5wuN2nlhSf1LOMp1drDWRnJ0jTIPu3LA86EqR1W+l9ES1r/R7ogyiJzmW5RZBoN9spXPFHTO760qQ9PhGJsNDmdaXZ+zD444W3EwMRjN+wMHjP/sL/5B+/g==",id);
                        var iZaCykfbAYFZvY_query;
                        iZaCykfbAYFZvY_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var YmwXLEuUzhQZqK_query;
                        YmwXLEuUzhQZqK_query=qCompressed(1.0,"&4e1$eJyFUktzokAQ/jOzRy2Hh8ARYTBoBO1BI14oHmOkRCCArvrrd0BNuZWkcmuG7u/V/Wcko8WRVZfZkEYoyliesMSqioOOjQF/wwJK0jo8ROn7MWzSIjfDJtSFmfD1j3cpGcUicsEe247+GphkThyTOIZPNVRU6Xuah1ndAcs0RCxv0ubSTo1CRD4/qISIOSZczS6tm6K6ParIAKJ7tuvwH0XJqo7STkYCshMdU4z7Q2TtpNiZTP5GI9U/7ZIA/00r5pac/aO12AEliE6JZ7wExPFsz6cM1XvWxLubADuhcR8j47iB0lp+uOQyGXKvEUpYlZ6ekwEsAh4A1vFMAIHr89y5++qOfV52zlJW64IutGZ5772QYQgKqKBBBDEkwGgPi5xQbrFkQ6FDtCLgkfWty4i5tV7SV1B6KKs0byDmZmzHI0CJ4Zk9/DtB3JfRavNS1n6tWco55nvYNR0dYO3ei9tmHJv4ab59owqyZ3PghNziFnmwJE9bfTTzrrSmTVg11l0y34aGLHN9uDrawFhMM323DHBRknNTHRPGgfk+9XlwX/T97Oy8KW7X0foRH4V0K25BgwiSjkHAXVoSsnSD3AWLmOOGiL6RuRe071/nfoyoJwxQ/lZOtf36rTi7Lm8StSdcEMPf0B7GewxZG6k4zlV3pU78cPseCA8eZEinM5lWr8Olkj5xfM4K/IidJqJuVa3p/pRt4m74d3aQxE8SZXP1N5kvbRfX/4xIYQf1DS9fVlZfDmZcLK4wm2iLQCzKUVFkLMx5qDKaERjf8wRJ/Ul5WujpyVpRydk6wjR4zg3kwbMUWf1WSk9U+0q/J8ooepCD/E3GXO/2vBQkPb7QyXBfZ+1xGbvwsGVVdwSjV36j3Xn9A2N6dmk=",id);
                        skConstraint(sketch, "ttQTYnZZJrcH.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "20", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "ttQTYnZZJrcH.0.end", "externalVertex" : qUnion([jrLCDRyLmBoyVq_query]), "externalVertexEdge" : qUnion([qCoEdge(iZaCykfbAYFZvY_query, YmwXLEuUzhQZqK_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var WzMPetxhgGyqTd_query;
                        WzMPetxhgGyqTd_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var xwlDWjsiaYOiQT_query;
                        xwlDWjsiaYOiQT_query=qCompressed(1.0,"&4e1$eJyFUktzokAQ/jOzRy2Hh8ARYTBoBO1BI14oHmOkRCCArvrrd0BNuZWkcmuG7u/V/Wcko8WRVZfZkEYoyliesMSqioOOjQF/wwJK0jo8ROn7MWzSIjfDJtSFmfD1j3cpGcUicsEe247+GphkThyTOIZPNVRU6Xuah1ndAcs0RCxv0ubSTo1CRD4/qISIOSZczS6tm6K6ParIAKJ7tuvwH0XJqo7STkYCshMdU4z7Q2TtpNiZTP5GI9U/7ZIA/00r5pac/aO12AEliE6JZ7wExPFsz6cM1XvWxLubADuhcR8j47iB0lp+uOQyGXKvEUpYlZ6ekwEsAh4A1vFMAIHr89y5++qOfV52zlJW64IutGZ5772QYQgKqKBBBDEkwGgPi5xQbrFkQ6FDtCLgkfWty4i5tV7SV1B6KKs0byDmZmzHI0CJ4Zk9/DtB3JfRavNS1n6tWco55nvYNR0dYO3ei9tmHJv4ab59owqyZ3PghNziFnmwJE9bfTTzrrSmTVg11l0y34aGLHN9uDrawFhMM323DHBRknNTHRPGgfk+9XlwX/T97Oy8KW7X0foRH4V0K25BgwiSjkHAXVoSsnSD3AWLmOOGiL6RuRe071/nfoyoJwxQ/lZOtf36rTi7Lm8StSdcEMPf0B7GewxZG6k4zlV3pU78cPseCA8eZEinM5lWr8Olkj5xfM4K/IidJqJuVa3p/pRt4m74d3aQxE8SZXP1N5kvbRfX/4xIYQf1DS9fVlZfDmZcLK4wm2iLQCzKUVFkLMx5qDKaERjf8wRJ/Ul5WujpyVpRydk6wjR4zg3kwbMUWf1WSk9U+0q/J8ooepCD/E3GXO/2vBQkPb7QyXBfZ+1xGbvwsGVVdwSjV36j3Xn9A2N6dmk=",id);
                        skConstraint(sketch, "ttQTYnZZJrcH.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "21", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "ttQTYnZZJrcH.0", "externalSecond" : qUnion([qCoEdge(WzMPetxhgGyqTd_query, xwlDWjsiaYOiQT_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "ottoEXRwlXVM.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "13", "name" : "", "localFirst" : "ttQTYnZZJrcH.0.start", "localSecond" : "ottoEXRwlXVM.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var wXPlvBPRIPCVUX_query;
                        wXPlvBPRIPCVUX_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var mqnuTXmugbEahT_query;
                        mqnuTXmugbEahT_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var IhNVLwmhgHuTPJ_query;
                        IhNVLwmhgHuTPJ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "ottoEXRwlXVM.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "22", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "ottoEXRwlXVM.0.end", "externalVertex" : qUnion([wXPlvBPRIPCVUX_query]), "externalVertexEdge" : qUnion([qCoEdge(mqnuTXmugbEahT_query, IhNVLwmhgHuTPJ_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var nOXOHDpxvVECpq_query;
                        nOXOHDpxvVECpq_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var BkUqIvmYGjXqsi_query;
                        BkUqIvmYGjXqsi_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "ottoEXRwlXVM.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "23", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "ottoEXRwlXVM.0", "externalSecond" : qUnion([qCoEdge(nOXOHDpxvVECpq_query, BkUqIvmYGjXqsi_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "KwRgcED0omyG.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "14", "name" : "", "localFirst" : "ttQTYnZZJrcH.0.end", "localSecond" : "KwRgcED0omyG.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ogLabSMCWclJEh_query;
                        ogLabSMCWclJEh_query=qCompressed(1.0,"&345$eJx1Ul1zokAQ/DN7j7Hc5UN5XGExGAUzi7mYFwrYNVBRIICJ5tffAiZH1dW9wWxPd0/P/FoY6PEs6+vG5AlKjrIQUrh1eaLEnqoaJkjkTXxK8tdz3OZl4cRtTPGG/PsSXivJsYYC8JaeT9eRw7bMd5hv77mFyjp/zYv42FCsiA0eI1m0eXvtuhYxYj8/XEfMWTLlJsubtqyH4hzZwGjoBb56KCtZ95KeWBDkCYo5xhMTuZme+qvVZ7KY7z8yEeHPvJZBpdTfuxF7IoH4Awvt+4j5oRfuuUTNm2zTbDDgCZ5OMLLPL1C5u/eAXVcGGGDCDOZ8hvKGt3HdumDZ6SBqIdd5Pn351tR+fDjSbBfhsmKXtj4LCWlnm26jbp4uTcCUbAgQ0EAfYvjmBgsSSEGA5HdYUw5MlXCChKzzj9s+8MAgAMeKB3c8ij4MtsE6WO7VZ59nLhtK+t0ZCksJ4GnXYNgzbqInBiF7HvT6Ae7ERA11quq8aJVbC3l+yIAzO3Tu8IjlP1bTiYGeXu6rZt9Y7uySqhVnbS8HBN+wRFNgojt41N/VVJreZgtKUM1xQCHs2OhgfsBYV2EDNhUJnv29UK9oy29/gLV+Ph251GY3ia5D3Rj/zbZh1NVvWM1U1Fo8QoGWjPyO9nq47IhO0ytfmW/NsdurncWng6wVc4oWa2U1GhL9A7doAQs=",id);
                        var PfwsFbDibQbTAx_query;
                        PfwsFbDibQbTAx_query=qCompressed(1.0,"&269$eJyFkUFzmzAQhf/M9miPRQHbR1kIBycGZyWnIRcGkBI0jQ0BnMT59RU40/FMD72ttLvvvW/2x8qD+5Nuz1tPEAeU6fJDYV5OeW/qY5D3OXW2zr8deW60ID8hwWgdxfQuC/iOxwGPWSqWULfmxRzz144SNrPCOehjb/rzsLXKgf99CBd4sOaigMp0fd1ePhfAkFMZJbFt1I1uR8tIrRyIFCWCkKkPYeWW8WbzUawW6XulMvJhWp001v1twBmFFIhbLtlNxmMZyVRo6H7rvqwuASIlyikBdnrCJty/Jfy88S1rAUq35l2rsK0PI4CPxMFnnFGydZDYeDLZJXfJOrXlCGZ0Rx3qDKx29Ltw0UMf57jAHAssUYkJcayfZ6Vc5gsfHjhK/ngZYoUFm5TTOZhD05pjj4VFiWLJUXAmgwn5v3459eDh6abp0m4Zzj9Le4WqH9yQLL5HyTBLioBcrQ9/Yg7RdofWzwI+g8Q9vzrpmNeFkDJ+ldaeYQlh8Hj4ipczdn/7Sqt9RuqGf/btSWkrmoP4xXcyGxb/ABfgwKQ=",id);
                        var ydCdKDcWvoVAFR_query;
                        ydCdKDcWvoVAFR_query=qCompressed(1.0,"&2fb$eJyFUtFyojAU/Zm7jzoGBeUxQrBYBZtgt/aFARJLpgoUYiv9+g3IdpzZh31L7j33nnNy8mtpwtNF1O3WYimkJ1Fwwb26PGPkTHQNGcBlk5xT+XZJlCwLN1EJNrbGv52orQRDUwipv/IDvIldsiOBSwLnwGwoa/kmi+TU9ItNloAolFRtN7VMgPxc2AyIuyJaTS4bVda34gIcSnDkh4FulJWoe0qfLw3wOUYMobEFXj7LgvX6K10uDp85j9GXrEVYafaPzmK/iAN7JJHzEJMg8qMDE9C8C5XlNwE+Z9kYgXN5pZW3/whJu7a01xS4qOXn/ctQNKVoQhFGW4MaWl8U7sJNuDroY+9MigYb2OjMauxwMKlF53RBbZrSjHIq2AhNNaHZ7TKdObPgmdCIvNxQTqatjfh4DvJc1bJQNNNm/CAilBEnckfo/wTZ2ITn14eqOTS2N79mOodc9XQU2QMWdWCUuehuvquxOfjbHdWE2uIRIrond6n+BWuUbJhKauUNknUaNnjuy/k7sCfO0+MJ5/sYlRW5qvrChV6s88S7eAh6+HZ+ocrb76CIGqJ/jxl42CGDpCnSkwmw32QXxX39R+4d7fG6N2Y4a9naem9OHa2TJ+ejqPvh5Uar74n/AD+s7Ro=",id);
                        skConstraint(sketch, "KwRgcED0omyG.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "24", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "KwRgcED0omyG.0.end", "externalVertex" : qUnion([ogLabSMCWclJEh_query]), "externalVertexEdge" : qUnion([qCoEdge(PfwsFbDibQbTAx_query, ydCdKDcWvoVAFR_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var gpdklOgJjcYRIb_query;
                        gpdklOgJjcYRIb_query=qCompressed(1.0,"&269$eJyFkUFzmzAQhf/M9miPRQHbR1kIBycGZyWnIRcGkBI0jQ0BnMT59RU40/FMD72ttLvvvW/2x8qD+5Nuz1tPEAeU6fJDYV5OeW/qY5D3OXW2zr8deW60ID8hwWgdxfQuC/iOxwGPWSqWULfmxRzz144SNrPCOehjb/rzsLXKgf99CBd4sOaigMp0fd1ePhfAkFMZJbFt1I1uR8tIrRyIFCWCkKkPYeWW8WbzUawW6XulMvJhWp001v1twBmFFIhbLtlNxmMZyVRo6H7rvqwuASIlyikBdnrCJty/Jfy88S1rAUq35l2rsK0PI4CPxMFnnFGydZDYeDLZJXfJOrXlCGZ0Rx3qDKx29Ltw0UMf57jAHAssUYkJcayfZ6Vc5gsfHjhK/ngZYoUFm5TTOZhD05pjj4VFiWLJUXAmgwn5v3459eDh6abp0m4Zzj9Le4WqH9yQLL5HyTBLioBcrQ9/Yg7RdofWzwI+g8Q9vzrpmNeFkDJ+ldaeYQlh8Hj4ipczdn/7Sqt9RuqGf/btSWkrmoP4xXcyGxb/ABfgwKQ=",id);
                        var nXxaxvIgJvfAYL_query;
                        nXxaxvIgJvfAYL_query=qCompressed(1.0,"&2fb$eJyFUtFyojAU/Zm7jzoGBeUxQrBYBZtgt/aFARJLpgoUYiv9+g3IdpzZh31L7j33nnNy8mtpwtNF1O3WYimkJ1Fwwb26PGPkTHQNGcBlk5xT+XZJlCwLN1EJNrbGv52orQRDUwipv/IDvIldsiOBSwLnwGwoa/kmi+TU9ItNloAolFRtN7VMgPxc2AyIuyJaTS4bVda34gIcSnDkh4FulJWoe0qfLw3wOUYMobEFXj7LgvX6K10uDp85j9GXrEVYafaPzmK/iAN7JJHzEJMg8qMDE9C8C5XlNwE+Z9kYgXN5pZW3/whJu7a01xS4qOXn/ctQNKVoQhFGW4MaWl8U7sJNuDroY+9MigYb2OjMauxwMKlF53RBbZrSjHIq2AhNNaHZ7TKdObPgmdCIvNxQTqatjfh4DvJc1bJQNNNm/CAilBEnckfo/wTZ2ITn14eqOTS2N79mOodc9XQU2QMWdWCUuehuvquxOfjbHdWE2uIRIrond6n+BWuUbJhKauUNknUaNnjuy/k7sCfO0+MJ5/sYlRW5qvrChV6s88S7eAh6+HZ+ocrb76CIGqJ/jxl42CGDpCnSkwmw32QXxX39R+4d7fG6N2Y4a9naem9OHa2TJ+ejqPvh5Uar74n/AD+s7Ro=",id);
                        skConstraint(sketch, "KwRgcED0omyG.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "25", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "KwRgcED0omyG.0", "externalSecond" : qUnion([qCoEdge(gpdklOgJjcYRIb_query, nXxaxvIgJvfAYL_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "ZcYxLTLr9j1E.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "15", "name" : "", "localFirst" : "ttQTYnZZJrcH.0.end", "localSecond" : "ZcYxLTLr9j1E.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "ZcYxLTLr9j1E.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "16", "name" : "", "localFirst" : "KwRgcED0omyG.0.end", "localSecond" : "ZcYxLTLr9j1E.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var qQpcHavucmmOqC_query;
                        qQpcHavucmmOqC_query=qCompressed(1.0,"&269$eJyFkUFzmzAQhf/M9miPRQHbR1kIBycGZyWnIRcGkBI0jQ0BnMT59RU40/FMD72ttLvvvW/2x8qD+5Nuz1tPEAeU6fJDYV5OeW/qY5D3OXW2zr8deW60ID8hwWgdxfQuC/iOxwGPWSqWULfmxRzz144SNrPCOehjb/rzsLXKgf99CBd4sOaigMp0fd1ePhfAkFMZJbFt1I1uR8tIrRyIFCWCkKkPYeWW8WbzUawW6XulMvJhWp001v1twBmFFIhbLtlNxmMZyVRo6H7rvqwuASIlyikBdnrCJty/Jfy88S1rAUq35l2rsK0PI4CPxMFnnFGydZDYeDLZJXfJOrXlCGZ0Rx3qDKx29Ltw0UMf57jAHAssUYkJcayfZ6Vc5gsfHjhK/ngZYoUFm5TTOZhD05pjj4VFiWLJUXAmgwn5v3459eDh6abp0m4Zzj9Le4WqH9yQLL5HyTBLioBcrQ9/Yg7RdofWzwI+g8Q9vzrpmNeFkDJ+ldaeYQlh8Hj4ipczdn/7Sqt9RuqGf/btSWkrmoP4xXcyGxb/ABfgwKQ=",id);
                        var yKIKCXhQlGOQUC_query;
                        yKIKCXhQlGOQUC_query=qCompressed(1.0,"&2fb$eJyFUtFyojAU/Zm7jzoGBeUxQrBYBZtgt/aFARJLpgoUYiv9+g3IdpzZh31L7j33nnNy8mtpwtNF1O3WYimkJ1Fwwb26PGPkTHQNGcBlk5xT+XZJlCwLN1EJNrbGv52orQRDUwipv/IDvIldsiOBSwLnwGwoa/kmi+TU9ItNloAolFRtN7VMgPxc2AyIuyJaTS4bVda34gIcSnDkh4FulJWoe0qfLw3wOUYMobEFXj7LgvX6K10uDp85j9GXrEVYafaPzmK/iAN7JJHzEJMg8qMDE9C8C5XlNwE+Z9kYgXN5pZW3/whJu7a01xS4qOXn/ctQNKVoQhFGW4MaWl8U7sJNuDroY+9MigYb2OjMauxwMKlF53RBbZrSjHIq2AhNNaHZ7TKdObPgmdCIvNxQTqatjfh4DvJc1bJQNNNm/CAilBEnckfo/wTZ2ITn14eqOTS2N79mOodc9XQU2QMWdWCUuehuvquxOfjbHdWE2uIRIrond6n+BWuUbJhKauUNknUaNnjuy/k7sCfO0+MJ5/sYlRW5qvrChV6s88S7eAh6+HZ+ocrb76CIGqJ/jxl42CGDpCnSkwmw32QXxX39R+4d7fG6N2Y4a9naem9OHa2TJ+ejqPvh5Uar74n/AD+s7Ro=",id);
                        skConstraint(sketch, "ZcYxLTLr9j1E.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "26", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "ZcYxLTLr9j1E.0", "externalSecond" : qUnion([qCoEdge(qQpcHavucmmOqC_query, yKIKCXhQlGOQUC_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "w1LqRMmHYXoV.0.start.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "17", "name" : "", "localFirst" : "ttQTYnZZJrcH.0.start", "localSecond" : "w1LqRMmHYXoV.0.start", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "w1LqRMmHYXoV.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "18", "name" : "", "localFirst" : "ottoEXRwlXVM.0.end", "localSecond" : "w1LqRMmHYXoV.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ovWvJzoqobwEgM_query;
                        ovWvJzoqobwEgM_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var dpcQPJGSEaocQe_query;
                        dpcQPJGSEaocQe_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "w1LqRMmHYXoV.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "27", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "w1LqRMmHYXoV.0", "externalSecond" : qUnion([qCoEdge(ovWvJzoqobwEgM_query, dpcQPJGSEaocQe_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "XZEizrLC3P6x.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "19", "name" : "", "localFirst" : "XZEizrLC3P6x.start", "localSecond" : "pKsSHC9q960q.top.start" });
                    }
                    {
                        skConstraint(sketch, "XZEizrLC3P6x.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "20", "name" : "", "localFirst" : "XZEizrLC3P6x.end", "localSecond" : "pKsSHC9q960q.bottom.start" });
                    }
                    skSetInitialGuess(sketch, initialGuessFMRdx23P4VYYpOc_1);
                    skSolve(sketch);
                }
            };
        try(features.FMRdx23P4VYYpOc_1(id));
        features.F55t7oU9gZGl8lP_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var xGqFSHuynsvvVJ_query;
                    xGqFSHuynsvvVJ_query=qCompressed(1.0,"&29c$eJyNUdtuozAQ/RnvYyLG4RIeCXFatkvIjq2q7EsFtttYKwIBt03+fh1SVU0v0kp+GM+cyxz7xyIgv590f8wDDpQoM1RNbR6fKmva3bKyVQI5/TwRx07zORHFpvhVXJWu1DtrrNFDMkto6uUhr4nSvXnWatW3jesEvDqDjifyoiLs7cJ9wpZXzFG2ZrBtf3yVT5ElIivWbtB2uh+dM7WgJFMJcIBpSFY5qgOdbfzbsuwKeQ8vptdFx2OyP6UahRThN0yk1/dsLTJRck2Gv9rK7XmBTHHphLqbgV+n8T4OvX3dWts26J2yIyBFl2lMFaCfuI43lgGGGOEcY6xRokLNJzCbBqQ3j1uLQRrxkNwyFOzuDEulW3qiphExTdebnUXp1szWgiFnqVjC/1jIKZDCO7A/ddOVP+8OnsOA/wqC0KEgWk7gHfPU5BHJ8g06L4T4/D/oI9DvI7ojv5Ae6QhzhIcPFkj9C215qY00Rup9xXkYn8onqyRll7N/McfHyw==",id);
                    var GXGxyfvWXMQWYT_query;
                    GXGxyfvWXMQWYT_query=qCompressed(1.0,"&2b3$eJx9kN1ymzAQhV9mc2kGCQThEoMckxTjrJhMfZXBSBNrOjZYyG3p01fY+W3TzjAgdvd8Omev5gzuT8qMJROEgtRDs9/qp1NjdXfIG9ukpKR/d+qxV+Ia6mpdfaluNu6oDlZbrYY0SGnml5HYglRGf1dyYbq9qzDRXIbGSTxvgL/+iBB4fsOdZKcH25nxGZ8hT+uiWrlG1ytzvrmQcwqFTIkgxItgUaL8SYN1+LDZ9FX7SH5oo6peJHCcUp1BEsQdr7PlI1/VRb0RCoZvyra7i4FCitYLoL8bxDJLjknkH23Xoz8FR4IUXaBzJIZh6ir++cgwwhivMcEttihRiRkJPAZGP+0ssiwWETxwrPnXy1jWOscz6cWg973RB4ut81isao6CZ3VOLlv7/xWtRyDhp/VSj+Hy/tet/+JSMKgwdygGnXFrz32nJuGznEROT+J8Rt4xp6KIoSjX6FwgDV8MIKH/Du+e9hO0kyNp/qAjdd/kDdt+xCJV0ytwM58IHXBaYgiLNOMfe78B+JrNmA==",id);
                    var tpHmKXSjmAzWyy_query;
                    tpHmKXSjmAzWyy_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                    var UzOOqVUIoDtqVy_query;
                    UzOOqVUIoDtqVy_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 7" }
                    extrude(context, id + "F55t7oU9gZGl8lP_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([xGqFSHuynsvvVJ_query, GXGxyfvWXMQWYT_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_SURFACE, "oppositeDirection" : false, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([tpHmKXSjmAzWyy_query]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([UzOOqVUIoDtqVy_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.F55t7oU9gZGl8lP_1(id));
        features.FSTHvtM5xlyyTsZ_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFSTHvtM5xlyyTsZ_1 = { "FxgtaRlhQZNh.bottom" : [0.0, 0.006, 1.0, 0.0, -0.013300000000000017, 0.013300000000000017], "FxgtaRlhQZNh.top" : [0.0, -0.006, 1.0, 0.0, -0.013300000000000017, 0.013300000000000017], "FxgtaRlhQZNh.left" : [-0.013300000000000017, 0.0, 0.0, -1.0, -0.006, 0.006], "FxgtaRlhQZNh.right" : [0.013300000000000017, 0.0, 0.0, -1.0, -0.006, 0.006], "FxgtaRlhQZNh.middle" : [0.0, 0.0] };
                    {
                    }
                    var HZVmvozgHCPHqH_query;
                    HZVmvozgHCPHqH_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                    annotation { "Feature Name" : "Sketch 7" }
                    var sketch = newSketch(context, id + "FSTHvtM5xlyyTsZ_1", { "sketchPlane" : qUnion([HZVmvozgHCPHqH_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "FxgtaRlhQZNh.bottom", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "FxgtaRlhQZNh.top", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "FxgtaRlhQZNh.left", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "FxgtaRlhQZNh.right", { "construction" : false, "index" : "4" });
                    skPoint(sketch, "FxgtaRlhQZNh.middle", { "construction" : true, "index" : "1" });
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.mid1", { "constraintType" : ConstraintType.MIDPOINT, "index" : "1", "name" : "", "localMidpoint" : "FxgtaRlhQZNh.middle", "localEntity1" : "FxgtaRlhQZNh.top.start", "localEntity2" : "FxgtaRlhQZNh.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.mid2", { "constraintType" : ConstraintType.MIDPOINT, "index" : "2", "name" : "", "localMidpoint" : "FxgtaRlhQZNh.middle", "localEntity1" : "FxgtaRlhQZNh.top.end", "localEntity2" : "FxgtaRlhQZNh.bottom.start" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.perpendicular", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "FxgtaRlhQZNh.top", "localSecond" : "FxgtaRlhQZNh.left" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "FxgtaRlhQZNh.bottom", "localSecond" : "FxgtaRlhQZNh.top" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.parallel.2", { "constraintType" : ConstraintType.PARALLEL, "index" : "2", "name" : "", "localFirst" : "FxgtaRlhQZNh.left", "localSecond" : "FxgtaRlhQZNh.right" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "FxgtaRlhQZNh.top" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.corner0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "FxgtaRlhQZNh.bottom.start", "localSecond" : "FxgtaRlhQZNh.left.start" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "FxgtaRlhQZNh.bottom.end", "localSecond" : "FxgtaRlhQZNh.right.start" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.corner2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "FxgtaRlhQZNh.top.start", "localSecond" : "FxgtaRlhQZNh.left.end" });
                    }
                    {
                        skConstraint(sketch, "FxgtaRlhQZNh.corner3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "FxgtaRlhQZNh.top.end", "localSecond" : "FxgtaRlhQZNh.right.end" });
                    }
                    {
                        var rIbIRPxXwgYIoG_query;
                        rIbIRPxXwgYIoG_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "FxgtaRlhQZNh.middle.positionSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "FxgtaRlhQZNh.middle", "externalSecond" : qUnion([rIbIRPxXwgYIoG_query]) });
                    }
                    {
                        var lMZTGsrmHGoCKM_query;
                        lMZTGsrmHGoCKM_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FMRdx23P4VYYpOc_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.6$pKsSHC9q960qbottomC0M5R5R6R7R8R9RbRcRdReS-13.5$rightR5C7S6$VERTEXR7R8S7$isStartFR9CcA1S11.9$F55t7oU9gZGl8lP_1opExtrudeRcSa$CAP_VERTEXR5R16R7R8R9CcA1S-1a.7.9$booleanopBooleanRcS4$COPY",id);
                        skConstraint(sketch, "FxgtaRlhQZNh.cornerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "FxgtaRlhQZNh.bottom.start", "externalSecond" : qUnion([lMZTGsrmHGoCKM_query]) });
                    }
                    skSetInitialGuess(sketch, initialGuessFSTHvtM5xlyyTsZ_1);
                    skSolve(sketch);
                }
            };
        try(features.FSTHvtM5xlyyTsZ_1(id));
        features.FyEAiJQA9RZasyJ_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var MrXhFJTNmesBFw_query;
                    MrXhFJTNmesBFw_query=qCompressed(1.0,"&66b$eJyNlF13ojAQhv9M9hKPCQTlEiG22BbaCW4/bjwIsXBEsZh2dX/9Dmjtl7Z7Y20mM/O+z0z8NeDk5lnV2ysuKSNZsU4W0+LxOdFFtfQTnbj0in2NxNuVkn0SR9fRZXR2j1/VUhe6UGvXdpnXxWpTkqm6eFHZsK4W7Umyu7RtkgcJEYd/pEWEfyYwJS/Wuqq3+/IeCDcOohAD1UrVbecgGzASZC6VlHZsMpTx+Yu+4ptyu43XDxP6p6hVtJIOeWpctYUyIi9E7J1PRBgH8b1UZD1XOs13AoJMpk2hzaNOoMxvHsJ8WmldLYCDDT3og+Ol2M7IOj1SLFZ1sdSQyh4Jrq4hCGPfoK1jG6zG5VsWTCGFDJQ0qNkxia5W0G1oAgUGpstes3Z/0eO0VMtsx8ulbazrsua+pCaJIDgLQvdy4otrEfoi9O7RZFUXj8UyKddtAv8kGQkZigxzKw1Hoz/TQf/+Jc8mdC8r7VDiPT/Aajh+isR2ZGMra9/YAjo7opY3ajH0ySjNDiU5Wd6uLpz53W21iSJUl2vgXk/a5LeAWNy9B0pVx6A2QZgOQZACpPBioPy/WhnM7FikVDOsD4zvw6yHYdb36buU9oyaiHFGYhiLdwRfb+E0i7XUSa2Hb+gcMvTvFn9Dp+vdXJRuPp7QaiU2un7OFGrG9XSvJ/u93Y8uWOrqMLodPJoAnbr2D04M6hBgKN08jbZRNA/mWoyezNh6kt1ZUZZKu3V6srJpYpZhckLbIVhk6HqivWU66BTM6cFIG/myPshgthkzy023cmTP12XDwMuTxUzVmJqQwSWibCkA7b+alhzX1cd5clxQ/BUANns/JMraIeHpYdLmEWa0AfKq6E0vmDjN/jdPzWDI8kg7+oER2y3FXkO78f3j7xM4PQQ4A2763VNugNvftuFNtexbGd8as8jJR8m70LN+oIx5p24dVb1/ii2D7sfOYCf40Tthtz20nI+n/wCthdpZ",id);
                    var IIbhAPITQQFeLc_query;
                    IIbhAPITQQFeLc_query=qCompressed(1.0,"&564$eJyNU8t2okAQ/ZmepR4aaB9LhCbBREiqcRKz8aC0gSOKYpvIfP0UoMYk5sxseNTz3ltVvwaMPO5lUY6YoDqJ0120mqWv+0il+dqJVGTRkf7dE5YbKXokDB6C++Bmgp9yrVKVyp1lWLqtjTpiRmJZpG8ydot8hRYmoiaorJIHEeHnH2ES7txwTEnSncqL8ljeBm6FXuCjI9/Iou7sxQOdeLFFBaXtDnFFePumRuyQlWW4e5nS97SQwUb0ybZiVReKibjjoX075X7ohRMhyW4p1TxpAHixmLcN4h5eVQRZ8vjiJyrfgFYRBwo6IKGGEphnarNMruOGmkVrn2bpVbygBgnAu/F8637q8AfuO9y3J4gnL9LXdB1luzqBAYMOdKEHfXvekGlJ4ibm3B8O32eD3uQtiacU5hCDRICU2PsX2LjjbcDLYQdbmcfGJtDuFbSsQouuz72AsnNJRtZPm7v+8vkpPwQBoksUMLsrOuQ3h5A/X6Br0X67S9LVpkjXCubIxvNDDoLbodOi/9WvRWXbJJlcYBOg8cm9QLeuOfQyBW2iS7zRA2AXlHRBQhjzCzVPwRiV7oSKCuV+yNgnrvO8+uP3NfvxLrOS8ZTmG35QxT6WWBi3ynqYHtftOEZvrfLzGBshKT4Mq/MPQi1qEtCRz+xnmStES2+p+HBrhOZWaIs0y6SyivmPlQ0Ns1qGTmg9EJO4ls3rKMNApmCwM5Ha822VUIPFYayb1rwUw85yl1Ua2Em0WsgCUyMyuEcpaxWAaifSguHqOjhWhsuKx+toF6Nq9iBut3Sd1DMD/WPRjCva4Xt2RvaBGwwUVftCfXbW1EBNF+RyRZh+bNe7SGiMMRpPpwks+vEKzKjyXqupA4uvlT1ffJX7pSwwowLTYVfxoNE0Plv/Ao8ClCQ=",id);
                    var QapuTMFQAjhJBy_query;
                    QapuTMFQAjhJBy_query=qCompressed(1.0,"&575$eJyFVE2zojAQ/DPZoxaBAHJEjN+KL2Fd4UIFAkqtCkL0ob9+g5brW1/pHigg05np7pnkR1cHH8ekPM8MGgGelNkp4f0y39nQUWY6UWxNvg0KVcCziu2ibH1kIsv3PSaYDWfq94h3LhIKNeCS0WA0t6dhDy/wvIfnjk8tkJfZOtuzbWWjpgBlINmLTJybXV0G8N8figDuDbBktckqkZe3xQ5wCLa9kTuXgbxIymvJEe+qYMRtSCFsG6Dfc6IDW6buWVt+YDtUPrMycQtZ/dBIvSbigE6w5wxDPPdGnk8TUP1ORLy5ERhxGrchOFWX2ZifFsOk6ihXP3RiEJN0iEUiEhNOEtqCmkTCN1EVwFfhGNCVU7MqdfSa1UR3TCm7bzu4wVETZBUVrBQesZz4ps4CfcJL098YpGcdpqoeKnmBa1EeeULixh97ETYZmrYR2LSIqEQjyDb+5XBP2EpAP0D5cdFxl52xz9J1qN7ZtVsQNQ8QnppSUka/4sn6SYoK71JV7YqHwPg/xHwFedSsh4vPQ9BRaHB89v6BBow6ayymgvV2/DXKQacaT8qp8dPMJAKyKwRG/S8+QGlEltvZqb+kaJ7O1UnYJIDJNycRUa3XtdJNfcpXms355A1vM7j4wdZH6cfFfesFWJXmZ70KNvFYp0/ciaZeGT6Wb3JaKm+bclSiPN8mbJ8X3duHHBAdzDAZ4OsOeSBSedQ9Gaxs9ZtM7fXAzAivVW2Blr5fuHH4IGyAYlLRoWMdLEM5RLkQ+e5JHjLu06Cxtg7kfbARryA3B1ylxkG0K/zxqv7qgPfUPV0XZv7TWgeDbWe7eNU97R0fDYi8IIi9J2Th42KYndHw4zJ+IkT0W9mv3UCSnyYnX0NAxhD8A8GDn08=",id);
                    var tzJKBCkCnhJMgV_query;
                    tzJKBCkCnhJMgV_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 8" }
                    extrude(context, id + "FyEAiJQA9RZasyJ_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([MrXhFJTNmesBFw_query, IIbhAPITQQFeLc_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.UP_TO_SURFACE, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([QapuTMFQAjhJBy_query]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([tzJKBCkCnhJMgV_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FyEAiJQA9RZasyJ_1(id));
        features.Fuz2tjwXYbkBRaC_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFuz2tjwXYbkBRaC_1 = { "SCXqWx2WoNqS.bottom" : [-2.6020852139652106E-17, 0.0030000000000000152, 1.0, 0.0, -0.0133, 0.013300000000000001], "SCXqWx2WoNqS.top" : [-2.6020852139652106E-17, -0.002999999999999985, 1.0, 0.0, -0.013300000000000006, 0.013300000000000001], "SCXqWx2WoNqS.left" : [-0.013300000000000024, 5.204170427930421E-18, 0.0, -1.0, -0.00300000000000001, 0.00299999999999999], "SCXqWx2WoNqS.right" : [0.013299999999999972, 5.204170427930421E-18, 0.0, -1.0, -0.00300000000000001, 0.00299999999999999], "SCXqWx2WoNqS.middle" : [-2.6755640219140307E-17, 5.05598425814664E-18] };
                    {
                    }
                    var FKkJjHBzfRDwMQ_query;
                    FKkJjHBzfRDwMQ_query=qCompressed(1.0,"&68b$eJyFVF13qjoQ/TM5j7oICSCPFGP9qF8Jxyu8sAIBZR0tCNFCf/0NeHva2qX3gRWS2ZnZs2cmv54MsD4nZTM3WQREUmaXRIzK/OhAV5ubVOtWQ62o3TOoA5FV/BhluzOXWf465JI7cK7/tHhNkTCIwJJOnicL5yUckhVZDMnC9ZkN8jLbZa/8UDm4DcA4SF5lJpv21hMH5O+GYUCGz0Sx22eVzMvr4QC4lDjeZLlQhrxIyi7kRDzpYCIcyCDsm2A0dKMT36TLBm3WxAm1t6xMloWKfmpT7hwJwGbEc8chWXgTz2cJqP4kMt5fCUwEi/sQXKr3+VRcVuOkGmidHgY1qUUH1KYRjamgCetBpJDwgVUH8J45Bmzr1rxKXaPmNTVcS6U9clzS4pgFsopJXkqP2m58zc4GIypKy9+bdGifXnQj1PKC1LI8i4TGrT7OKmw9dGWEbYmoThHFjvmdw4fDXgJGAc7Pq8FyM5j6PN2F+ge7fg/i9gPS01NGy+ifeLa7SUWHH6nqqMNDYP4/xLoH+YxZj1dvp2CgseB8q/0nGnDm7oh8kXx4FPdRLr7UZFa+mL+tTCEg7yAwGn3RASohstzJLqMNw4t0oc/C1gFMfiiJqW7fj5Xu60u+RY4Qswe8reDdDw4+Ttfvy4dagG1pvdXbYB9PDXbDnSK9Y/h5fE2np4u+pVolyvNDwl/z4un6oxrEAHNCn0l3Qw1EqkbeU8bK0X+kie43zJyKWkcrvPH9YhmHn4RNUMwqNnbtk21qpyiXMj/epIfNj25AvG8A9R7s5T3IVYGlVpMgOhb+dFt/VcC7qZ5hSCv/be+C58PgsLpXPfSIDwIyLyjmjwnZ5LwaZw0er9+nN4SocQ37tRpY8UOq8xEGyobh9QrG/72131rrvubMG1/k3KgPTeNVwRfNeygCo3onOT3s18Fif8Pd/Dt9mPd7GIFHdgwOSXpbju8ekACPRqghTjZdOzYNeNVMw59qGNp3Nf4F3PPtAA==",id);
                    annotation { "Feature Name" : "Sketch 8" }
                    var sketch = newSketch(context, id + "Fuz2tjwXYbkBRaC_1", { "sketchPlane" : qUnion([FKkJjHBzfRDwMQ_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "SCXqWx2WoNqS.bottom", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "SCXqWx2WoNqS.top", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "SCXqWx2WoNqS.left", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "SCXqWx2WoNqS.right", { "construction" : false, "index" : "4" });
                    skPoint(sketch, "SCXqWx2WoNqS.middle", { "construction" : true, "index" : "1" });
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.mid1", { "constraintType" : ConstraintType.MIDPOINT, "index" : "1", "name" : "", "localMidpoint" : "SCXqWx2WoNqS.middle", "localEntity1" : "SCXqWx2WoNqS.top.start", "localEntity2" : "SCXqWx2WoNqS.bottom.end" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.mid2", { "constraintType" : ConstraintType.MIDPOINT, "index" : "2", "name" : "", "localMidpoint" : "SCXqWx2WoNqS.middle", "localEntity1" : "SCXqWx2WoNqS.top.end", "localEntity2" : "SCXqWx2WoNqS.bottom.start" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.perpendicular", { "constraintType" : ConstraintType.PERPENDICULAR, "index" : "1", "name" : "", "localFirst" : "SCXqWx2WoNqS.top", "localSecond" : "SCXqWx2WoNqS.left" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.parallel.1", { "constraintType" : ConstraintType.PARALLEL, "index" : "1", "name" : "", "localFirst" : "SCXqWx2WoNqS.bottom", "localSecond" : "SCXqWx2WoNqS.top" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.parallel.2", { "constraintType" : ConstraintType.PARALLEL, "index" : "2", "name" : "", "localFirst" : "SCXqWx2WoNqS.left", "localSecond" : "SCXqWx2WoNqS.right" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.horizontal", { "constraintType" : ConstraintType.HORIZONTAL, "index" : "1", "name" : "", "localFirst" : "SCXqWx2WoNqS.top" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.corner0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "SCXqWx2WoNqS.bottom.start", "localSecond" : "SCXqWx2WoNqS.left.start" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.corner1", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "SCXqWx2WoNqS.bottom.end", "localSecond" : "SCXqWx2WoNqS.right.start" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.corner2", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "SCXqWx2WoNqS.top.start", "localSecond" : "SCXqWx2WoNqS.left.end" });
                    }
                    {
                        skConstraint(sketch, "SCXqWx2WoNqS.corner3", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "SCXqWx2WoNqS.top.end", "localSecond" : "SCXqWx2WoNqS.right.end" });
                    }
                    {
                        var cgCoLAvgZvNLuG_query;
                        cgCoLAvgZvNLuG_query=qCompressed(1.0,"&584$eJyFU9mSojAU/ZnMoxYJmz4ixG5cQBO0hReLJUpqVBRQ0a+fgGPbZZfdTyw5nO1e/vRUMD2y/DJWaQQSlvMTS/p5tjUUUxprFCKQ8CLcRnx9DEue7aywDA04Rt9PvMueUSgDl9hvtmOMlhaeYMfCjunTLshyvua7cFM0xCoNAduVvLzUX/VCgD8fqAKw9YaFm5QXZZbfXnaASbDh2a4jDrI9yxtJO+khYCcGpBC2NdC3zOgQzlfuRZ5PsbGUzjxn7l6oH+qIDVEC6BB75vsSO57t+ZSB4i8r4/RmwE5o3IbgVFzHg+Q0eWdFR6rtEpVoRCcd0iURiUlCGG1BWSDhD6cIwFfHMaALswqLlalWYUVUUxex+4aJaxzVAS9oGealR7pmfEvXBX2S5LqfasTqHkZIXUrZHldlfkwYiet+jMmyZmgUoYHGiCAiE8V48nAnbDHQT5XYGQzOUa/jn9JkCe/uRDDzGJB9f3Zw8WWgCS6p4dGIRJAs6GFNL1Q9d+KO3Ddf3Dbz5KwwkIEaSen/9REf3RVaSG63oAJqsjq8BuaYeHjxxWILwbYoYrvP+a4UCbvAdjxMKDY9C/6uELdVcPZ1zgPXG7KLJ9YvLRs5gqI7OBFgxKwW/MogXooJ2OMJEYIi5Ap4ZIa/bLMAw/CpTCjatBbbq9OVzOlwY6Szuk2x5fQDT7z7YLR7c81gtNeDCZTsOOm4887AD1frJfoMJUpriis9tKIkjz7i4fqpAkW7lyzrNzxSwG8YCPRXkIdo9T45H4KORIPj81/xQIOQmmtcjsrQ2iavUaZyqvAwH2kznT8KhVH/qVSeGfzUn1PFWTlo2KwoZN+qVIjCXmut0uqULWQjSYY/+NaDqx9sfGU1vbo/dgEWuX6uFkEaD1T65J2oeuPwaawtRWrr4h+OsmzDwl22791umv37B0iDo5E=",id);
                        skConstraint(sketch, "SCXqWx2WoNqS.middle.positionSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "1", "name" : "", "localFirst" : "SCXqWx2WoNqS.middle", "externalSecond" : qUnion([cgCoLAvgZvNLuG_query]) });
                    }
                    {
                        var JmFxROBQMyYUAm_query;
                        JmFxROBQMyYUAm_query=qCompressed(1.0,"&7ec$eJyNVUuXsjgU/DOZpX0IhNcSMbaiAiZoCxsOL5VpFQRU9NcP4Pg1bTfOLDgg91K3qpKKf/V5MD9F2XXGUx+EURafo3CYJXsFqcyMJ4zCVXeBQhaEce7t/Xhz8oo4OQy8wlPgjP1Zsa5pRCEHDDJ+H+vK1B1gE+sDrKs2lUGSxZv44O3y+wDqgehQxMW1/qrvAfznB0UAD95xxWob50WS3V9KQCVYscaGXhWSNMqakeOwz4JxqEAK4ZsAhgPVP3rLtXHllnOsuMwlziIjraYfa6kNUAjoBFvqyMW6NbZsGoH8MyqC7Z3AOKTBGwTn/DbTwrM5inKJafzgiUBEIhGZ+CQgIYloD3JVJ3xRZQHsKgeArtTSy9cqX3ol4VWxkj1UVFz3URHEOS28rLCIrAZ3dTIYkjAT7a1ABvJxyvIuk6S4LLJTGJGg9kcx3RqhXjYC6yUiLOEIUoTvHB6AvQgMHZScTMlYSprtrTcu+2D31oOovkBhsWtKMv8jmGyepLDwIZXlmn4IhP9uEbtavmaWI/NydCSGOqdn77+6gUfVDS6mhTfYh91dKjqXeJJNhYUYVx3Qa1qgP2z5ACsj4kSJz8MlRfpaZyduDQCjH04iwsrds9bb8pysOCUMJy94i87NdnY2Ws9vxksvwCoTL+XK2QYaT5+4E45tGH69vsvpseGbWG0VP0l2kXdI0v79odogPJhh8o7/DTfbCnl9v4e+rRV275otCnRNu/h9yT5vQ/eLNQ8uthjHjmFNoqtVBX5bPDN8GD5Y7W+6zKjzyU7ZLmqM6kSgH9i0Hpv4JR2C0J+pCBw+0on8ufpISsPYRev2UILqyKHgJyBh/S5yeuFTI8tW9PO8c4ImFr8icHx7Ei81fb+BclW4d/l1PwiS+Y3MNHnucnXzXRUkvNAG4toDCR/8UvumkGlB/b8VvJxNsvRHf0/PYok893sGISCnxbSMF1iewxh1mWTJWr+Uy08zWzNEazB+iu8hv1LPNQ48WH7PFNfNckbCkuVMtLTt1AhaLAWQTnI6UuWjLDBHPymKZP+0P0T+cfTwTDXdA131e9YMpsSOv09tbVW2s2Y9ieb5QkwW8sZ530k7s+uc4F6R4UCRpER8PkieCMn4ZI7iKxrNb9oTISIxj/C3TevxQsvq6j9vrFuYUKxa/wDdnE+e",id);
                        skConstraint(sketch, "SCXqWx2WoNqS.cornerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "SCXqWx2WoNqS.bottom.start", "externalSecond" : qUnion([JmFxROBQMyYUAm_query]) });
                    }
                    {
                        skConstraint(sketch, "wVUtddr1AB2k", { "constraintType" : ConstraintType.LENGTH, "index" : "1", "name" : "", "localFirst" : "SCXqWx2WoNqS.left", "direction" : DimensionDirection.MINIMUM, "length" : { 'value' : try(6 * millimeter), 'expression' : "6 mm" }.value, "alignment" : DimensionAlignment.ALIGNED, "labelRatio" : 0.8549386159447813, "labelDistance" : 0.0034983248829841378 * meter });
                    }
                    skSetInitialGuess(sketch, initialGuessFuz2tjwXYbkBRaC_1);
                    skSolve(sketch);
                }
            };
        try(features.Fuz2tjwXYbkBRaC_1(id));
        features.FxAsPcWwN4Bmhzo_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var fplUacPgtxGTGD_query;
                    fplUacPgtxGTGD_query=qCompressed(1.0,"&bcc$eJyNVtuWqjgQ/ZnMo71MuMkjIraiAia0Lb64wk2Z1kYBFfz6CajdyFHPrOU1tdm1q1JVyT9dAUwPQVJMBAIR8KOUbt1odaBZFH/3aEYVOEF/WuxiF5AOsE3LHJvvDvsZfGdRFgWpwitIbU9E4gI/SKJj4PeTeMtWBEIvoKJ8uEuB9vOH8EDrvWvskXWUZnFSXOlVrCn20DSYId4FSeV56HcRGPoKJBC+iaB/OKPs39Pccb+6mKpLeIqSwNwRGezLqCoiH5CRZquDpWbYQ9shAUi/gsxbXwQMfeIxIqLO9585+oyNPXHjLIu3uF3GjiFGmFNQFZWAeYW7fvO1/+INSyAHTDx8HxrKeNnTLM3oaYbqMDlxEq2ib7pJrw8KWMQS7mBZ9S6xtALQ76nuns5Cs+BmU01ZtrGHfRwwfRAc0/NE94/WIEg77XsGDPkrsAUpg8JXZgTgU7sHyFzNaRqqQk5zLKgS25m+omolkEggSklGk8z+FS2DPvYTyVmLuCfvx0hYtuOdlmfJwQ+wV26hYi1LhnqSMGQvpIjP87Dg44PVMWcd3aHhaol+8tCCbvkGmY1CghP30xutGtEg6RYtohUeAvHvEOkZ5NdnPrBO+0WnTRaH5gb8ogEl6krLxhntbf3nKJU/5tooGYsfUsQQqF1BEOzX8oAE0I9iJTr2Z4Q3QgONlpARIP5BLnmMwufewnV+jOec4vujF8qlxdlZbBw+nJ7Nl9kA80Q65fPF2tMF0lCPuU6l8Xf5ElCL498kVi5uHG8C+h3vupcfrEgEMNHwu3Ztp8dtdh8tfF45a94zdP3kdjvOce1XCbvoFsDJkaJoYdqjoLBZM66zpsZb0nvz7dmQ2+p0tFHWHyUHG13kU7PsWyn/RRDm6Y9fHnx/7kby1/wzzk1zE4R1t1goBQroESXm4DOBRuYSM0nm5Ou4WXhVezzjcO+8BRXyES3ngv4mLbY9L56e8USXp0uOgflLX7Sx4NWJqk2+ucQiemCrL/Fijer/7uTpaOGZO/h3fJRyntZ28tKw+PAxzqMPTZ7C6I9quyXKlvVuLudfVhK2sb6ED8NvCYjFT6sc3HQ2+4t7rnOC/RxxFj9znJ3p3enkwW6UkoEq72WxvW/UiOTehpAgvbV4CJ7ZLz1ntnNt4W53jj7P6z1nN0IWhEyKP+TV4n3T2VjPJwb3Sg4HsniHpeZIaUiStYM1iAp+MD3rDUm4I97GgHiXaq+WanYqDg1bw0RTbQybk+lHD+RYeiRQHUcimGnY1uZ1Tv+NnUzbXRJ9Z+wRmeu14M8UuZ8mr5u2cYrKD4qKHXdh/oF4xSuILn6lmyWMd+qabsMgqaZEd8xO/N8Dj2ctyHcqIhZsyC5CNht7qYJwh/GGV8cyelZ2L64KxB4cs4mQb4rCTheNsuvnq4zizXq6MNaNKKl3i1JiRELQLLt7O8v7aztrxBfHV6EpkT5VZLygaaFfi7FZE5JYbz+ZY6XAIHLnlh162VVYE1GusfvIcGJhVkFY9i53Tsy/qiEW67MrHZbZ3lMsiw8c39ircsJuUAIfoLymPuyxFvipxAt30/4rvCS+E4c9VH6EDPOQuD5fr6v/AYW0YCk=",id);
                    var tEwlqkZSAfmZTW_query;
                    tEwlqkZSAfmZTW_query=qCompressed(1.0,"&965$eJyFVVlzqkoQ/jNzH00xw/6IOMZ96SFGebFGFuUeDQpoML/+DriEcKOnSgvo9fu6e3r+aapoegyS81BlmCA/SvluFa2PPIvijxbPuIWH5P8a57wPmIGc8WQ8GL8uxGvwkUVZFKSWYhFbGmpshfwgiU6B307inZCojF+MzoVzkyN6/2AKoq1XKlw2UZrFyfka3gZqOd3xSCjifZCUmbt+k6Cub2GG8YuG2scvkv37OV+s/jSB20v8GSXBeM9MdChYlYF8xPrUsTtLOnK6zoIFKP0TZN7mAqDrM08EYvb88J6T93h0YKs4y+IdSAV3wEBAtkjJSgXl/pTL59WGYRmNofvaHVmDZYtO6KhFR/ZCwIiTaB198G1q4dJBBQ10MMC0vQuHRoDaLXt14LNwfJZnU2otJfDAh0DgwuiUfg17/mnSCVLDBNXWRbHalk1/BjFRO8zfiGJ5Z9bT/qTbJY739obvwiABT1S+ORCQloVj0RwBH1doaHeqWPyIpfxECli5AmpgLiBJz9X4mZog/FDvITa3c56GtprzXFhgXpgwHUUpy3iSOT8Ig5/oi40GLfMwIOpSivc0z5KjHwjCYnasyTfdn/S0x41wlfg4McYzo7fg4XpJ7o1oEFL8UeaQkEGyevf66xoP+da2hiyV9hhpfzfRH5l858w7k8+Da0jMPdZL/22NOLPXNBtkvLXzH1vZyimn/WSgvenRvcJAeLtSB7JC7Si2olN7xpRROCL9JRYBiP/bqIBsPM4WbvJTPJct3+8/Qa67Xwt3u1DC6df4aTXQPNE/87m78Xoqq6EH5YLxW3wh1JD5iy7GZRXH24B/xPvm5UUMiYqGFF5p6SFOaij2lCOU6WWB1YjKj4dmCH5O5IkyWyz2Y6+s1RUyVtC+n7KObR5MTTrUyKnqbRoU/UVFYlFsskcmF/5jKafuardf9OZ5lb9T656qZnr8Zq7d162xnTzunvwMkYyyeA+q+RySSY+TTnRWOtOvXg0SaNKlJZVuKP5LQxGzr2AkdKr09+1TrTRzOqdsqObb89lJ3Vql2/k647DdTN3RpoZZC2+8VE3kDtEzvYK2QVhvRC2CiZ4dnjO1ot7UMsHl6bm3vA9mlVFD9SqVEOPXHTkUGLUdwFK55zU0o+DQedXJfxHLcLdPoo9MBDVwq4GfX0zXmopLjFROBmBPuGMfNNGcCjIwpDJsCQEM5SbVLslw1VLIxGbuDicgkINhXE9N/e5Y3Ze/XFb+0a0KBgFz9UvWW+irVfjAyiQ1cGDqQnhDVTjWMoNZxAZeZ1U4ftMpcNUdjSIymMGvjtUyX6X/AV4rsnA=",id);
                    var oYkSKejPmHldLX_query;
                    oYkSKejPmHldLX_query=qCompressed(1.0,"&bae$eJyVVtlyqkoU/Zm+j6aYh0dEjKKC7iZGeLGaSbnRoIAG/frboibIkXPOrbI06T2ttafuf7oimh2i7DQRMcuhMMnJ1k9WB1Ik6WePFERjJ9yvEue0i7CCHHtqj+1Xl/4ZfRZJkUS5Jmiczkwk7KMwypJjFPazdEtPREyuSqeLcZcg4/sfLCCj92pQk3WSF2l2urnXwdCcoW1RQbqLsiryMOxyaBhqLGbZFwn1D2eu+Pdr4fofXSD6kv1KssjeYRXtL6wqRyHCI8PRB0vDcoaOiyOUf0RFsL4CGIY4oI6wvti/l9x7au2xnxZFugXmwh1Y4IDXuIqVCILGN36b50L1e7PFLI9sGL4OLW287BlTw+oZlu5SeGmWrJJPssk1tjIQQQIZFFD14MqtE6H+Wggs0/zyu4p7XIdLFgIIIaJ4RTT3BrvczdW+XAbU1boAUZdpIvuabjw6UlG/t9ieLZXRZ6ONtn5bsunOKIvsEEYQ0Krgd2PqLC+GdejA0g/XRAes8A2iw/ro8303Uj8W72lp21SLJXe1gKqx4Z8d1ul6QnqYKvZcMV0Sr5bcPRLShWNpjLKx9CYntSjftmyM+lbhYzvLFvjjuPGCyvhv4gMnfYeRvbPrbVwhnp0fyHBh5exJZJrbTX7a9oJ0doaJqc6WfLrrpukmIp80tyKaGPB6Sytwfhv2JNWSY3+OBSu2uFFV5zt24Pk6FN5/CqXDRS/yS4fzkX8PDrzy/7L/dZzC3B/8Oz7KpUBqzUbFvIjg8DYukzdDnbEJ00bEUc1uqZYf0yxmwLwR+QUsT6HyTAX3jlOik8PWJklq4Bbacfd0f0/msX3i5zNDWzI//UlRH/PzxAyP00GUK43Ci3eGHZ5yRM2+eBBziG2VBwgv9JLksS6WpPwmi2WU5LggWeE0kgRhJrtrCXrqfsyJF8CXXadN7yPY5C61duyFYkWzcLgYQ+a/B6NVm3ZHkCt9FrU6/FGR/xyzHEy/9p7CYO/AtM8UwfrKKMYF6W1D4JSfXhDD/r2fJeZZxUFS293G6/KYLngtDEd0RNrjV0gXmfxVLrx1YIq4BUB9xgSm6srqiG7qmN5fDp2q/HqxNWDy7Y05gbDk+Kkwd92dHdQGqsMKaDfK8UBX96rE7Bvo5fBeDlGqlmyb/MrOZkrD87c711yUdXbNthPFQk7f1JX3ulE20wrO08Tzv4PDoyLdgdIchgYk1ThMB8lJGMzOZgMSKMo14bV9IPpP9sFfzz92BsdiIpab08nJvUaa++WqILBZzzxr3cCsyndekvDSEcNmmh/kAtpEcfFbD7RQjeZ6SP/J0BJzpqngkfxk3tLfYNSRSC0TtPeGlmMANnQH2GaP+/fYLH+LTe9/Cc0NcIxF3Wf4QjfRdpclnwU1IWqP/X6zPL5dGjcFiOLzGy8u3zhBC07YlD7yzeU1oa/JNo6y6jXRHdNHTrXKQBWB1CETpQJAudBDEt2JMFdYHbbO7rIVZTScTIHmAPz4NnzC77JAa9j2aANCIFCABE8ig/+jyIEfXBSfacUNfBAINdOr7xY5BX5x/AAOAubyFVKdp4b1lXQ7/Q+gb17c",id);
                    var bNMDnNRAStZasb_query;
                    bNMDnNRAStZasb_query=qCompressed(1.0,"&1b5$eJx9UE1zgjAQ/TPbYx2CgHqEEJVWQTeMLScmkKiZtoKAFvvrCzLTS6c97r6PfW8fPBu2F1Xd1jYnJkhdi49MHy6i0cXJF41wydr8jcS3UnEyhgiDRRC6q9RnGxb6LKQJn0FR6YM+iffatajRGQtQp0Y3t17lCWA/A7eA+QvGMzjquimqYTkFisyNgyjsgKJU1f1kID0TAukSTsjIgblPs7PY7aPbeLdlbmp86kpFZXf93Ne5G0ngzyymy5SFcRAnXEH9ppr8OAQIJM9HBK711/pJXjdLVU+NPi5aaKODE5yiwAxzlPyRmB2T/IOaQP6Cc+CvtBX1ntqtaNGiTlfbi/xk4NFsqDSDOcpqkhwd9GfnlWmnRlGytqkuUmHW/ZC/sE2c9sJvydCLnw==",id);
                    annotation { "Feature Name" : "Extrude 9" }
                    extrude(context, id + "FxAsPcWwN4Bmhzo_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([fplUacPgtxGTGD_query, tEwlqkZSAfmZTW_query, oYkSKejPmHldLX_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : true, "depth" : { 'value' : try(2 * millimeter), 'expression' : "2 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([bNMDnNRAStZasb_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FxAsPcWwN4Bmhzo_1(id));
        features.FS1PaCkQsQ5OFvv_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var mzLxqBbFvEMUkZ_query;
                    mzLxqBbFvEMUkZ_query=qCompressed(1.0,"&92c$eJyNVduWojoQ/ZmcR10GAsgjYmxFBUywFV5c4SZMa6OAin79RGyn1T4688CCUJWqXbtu/3UkMNlF+XEsUx+EUZ7uo7CXZ2tN0FtjmbQ0ePOW+Fs8nykUQJgWbO2nyx0r0+yzy0qmwbHwU+IcNxGFIrDI4G1gaqNFF9vY7GJTd6kKsjxdpp9sVWjo7IAyEH2WaXk83+owgP8cKAK4+4Y5yiQtyiy//GwDnWDNGVgmF2SbKK9dDsKOAAahBimETRn0urq/Ze+xdRTfJ1hbtA5pHlkb7n17Dr02FAI6xI7eX2DTGTgujUDxEZVBcgEwCGnQhGBfnMZGuLf7UdFu1XxIRCYKaROV+CQgIYloA4pcE76QCgA+EweAzvWKFbEuVawikq7wsHuajs96VAFpQUuWlw5R9eASnQp6JMwVN5FJV92OBGnRyja4KvNdGJHgzI9mL84W6jTCc4qIQESCNPkew9VgIwI9D2U7u229tw2XxcuFcEXXbEB0fkDpCDEluT8LhsuHUAR4DVUQa30I5L+rKM9Uvn1Wffuw9dot6u0euf/WBozqS1yOStZdh8+1dLSv8DAfyVMl5RqQ1SrQ793wADkRaaal+947RWZsCsPF2QCMfjCJiKA+9xUn1T6bi1oYDl/gVryT661cFE9O1ksuwDxXDtXcSwJDog/YiSjUCL9/X8JpCGFT4aXiZ9kqYp/ZpnP54AUigTEmb7i+wRsi5q3vcGHx1f+3YYrPC2ZMwkoQbfTuuhsrWHwDlsFmWNC+rm5VubX1s7LM1g/hIflaDSJrSoDPg6R8pnJhwGpV2PPXG9eYV7cMOA/Zk6RSyabq0ntbtVf2s+yJr/CIoMw2BLHXgFS8s/vpEfUnJ+MBEJEubm+zgTg+kVe+iACXIXi5gtDXrL0rreecU6e/L8dStToencK74bwh+qBXLUtGVsnEM5MH7PKf7kOs2UAieCVHYBXFj+m4tyCG4FULHbGWGhNNJR4rjsbiJxtS656N2tktB/A5B7uTUP46zF3/o0OY/sAB1efbWSXMMnNLHzviiq7SCjuYHUzUWSen7GyAbyA6w7ZTD80rDj5HHcu2Rtabyz/rDZVGXyvrX7EmKDAN4+B32u4+Ce+whuDgKmnqWc4wOjrPsHbn65OptvTJcKUl09qAEv4NAWmL345QCD5nm6H6MZ9llWXdOCJt9m/m7tec+j9Y+UaKq6mAtOBIDfmjWC1gttETto6jvKa3M+Lr/7qT/pm+w94m737/12ivVIgt7vcDBGQ3HVXpFKsTmKJnDDqq0anU6sPO4xYxvhh8cNeQlJt65CNxYDqYUKw7vwHYxa4S",id);
                    var ltFcQbrHraYSyr_query;
                    ltFcQbrHraYSyr_query=qCompressed(1.0,"&3a7$eJyVUll3ojAU/jOZx/YYBJFHlmBRC5hglXnhsMSSukQhCvrrG3Ta8XRmzsy83dybfNvNN0sDsyOtzs8DkoGCVuxEC7fiW7snO1ABBavTbcZej6lgfOekIjXhs/LrJDrvKYF9EGBv5PnmNHFQiHwH+XZMDMAr9sp26aY2oQTWSAroTjBx7l5ZKUCfB6IC5IyQ1FKyWvDq1hwCGyMz8gJfDvieVldKr7AU4BUmJBA+DoB7vCjirVnG2drCqZ3AhlU02Ev2Q2fwClQAMkGR/ZQgP/KimFBQr6nIy5sAryC5BCL28rBolQX3DyTjQvAt1vAA63hIdMBqItJKuNiw8xuzAdzWrMN80fiqtS0vPIF8j1pRHQuK8067GSadKQy76LAiW1EQBtNgFMvyGgSjtal2yXzcwX2s3rL64P5J+ECB69jZIX1ZBef+ywyZSQ/nuMBUyofgVF+ex8UpfKL10MCarctMXdNGX0DgELi4qPS4HGDHOEwVrUORmyELFEZJ9+J/BJVq7o/HTWYN41NZJPBTkAaaWGfsexBN6DmS/6AUEkFRfiPHWW4vvtGzZ5ONWc6vGIr2NxFYGX5yqWC32E+M9XLB2yDY0NU9FVZW/wR476o5hfgle3qbnvRWTe9cQRk0Ps6nLZsjYwZZT/2TqcgYW63RrsNq1cPjH6a+sD1A/VGXHynjfEPTHd9bt0LuQwV2EMbv2qMfJg==",id);
                    var oIyXCedrVheeHj_query;
                    oIyXCedrVheeHj_query=qCompressed(1.0,"&92c$eJyNVduWojoQ/ZmcR10GAsgjYmxFBUywFV5c4SZMa6OAin79RGyn1T4688CCUJWqXbtu/3UkMNlF+XEsUx+EUZ7uo7CXZ2tN0FtjmbQ0ePOW+Fs8nykUQJgWbO2nyx0r0+yzy0qmwbHwU+IcNxGFIrDI4G1gaqNFF9vY7GJTd6kKsjxdpp9sVWjo7IAyEH2WaXk83+owgP8cKAK4+4Y5yiQtyiy//GwDnWDNGVgmF2SbKK9dDsKOAAahBimETRn0urq/Ze+xdRTfJ1hbtA5pHlkb7n17Dr02FAI6xI7eX2DTGTgujUDxEZVBcgEwCGnQhGBfnMZGuLf7UdFu1XxIRCYKaROV+CQgIYloA4pcE76QCgA+EweAzvWKFbEuVawikq7wsHuajs96VAFpQUuWlw5R9eASnQp6JMwVN5FJV92OBGnRyja4KvNdGJHgzI9mL84W6jTCc4qIQESCNPkew9VgIwI9D2U7u229tw2XxcuFcEXXbEB0fkDpCDEluT8LhsuHUAR4DVUQa30I5L+rKM9Uvn1Wffuw9dot6u0euf/WBozqS1yOStZdh8+1dLSv8DAfyVMl5RqQ1SrQ793wADkRaaal+947RWZsCsPF2QCMfjCJiKA+9xUn1T6bi1oYDl/gVryT661cFE9O1ksuwDxXDtXcSwJDog/YiSjUCL9/X8JpCGFT4aXiZ9kqYp/ZpnP54AUigTEmb7i+wRsi5q3vcGHx1f+3YYrPC2ZMwkoQbfTuuhsrWHwDlsFmWNC+rm5VubX1s7LM1g/hIflaDSJrSoDPg6R8pnJhwGpV2PPXG9eYV7cMOA/Zk6RSyabq0ntbtVf2s+yJr/CIoMw2BLHXgFS8s/vpEfUnJ+MBEJEubm+zgTg+kVe+iACXIXi5gtDXrL0rreecU6e/L8dStToencK74bwh+qBXLUtGVsnEM5MH7PKf7kOs2UAieCVHYBXFj+m4tyCG4FULHbGWGhNNJR4rjsbiJxtS656N2tktB/A5B7uTUP46zF3/o0OYfssBj4vq8+2sEmaZuaWPHXFFV2mFHcwOJuqsk1N2NsA3EJ1h26mH5hUHn6OOZVsj683ln/WGSqOvlfWvWBMUmIZx8Dttd5+Ed/kKwcFV0tSznGF0dJ5h7c7XJ1Nt6ZPhSkumtQEl/BsC0hZvSAnB52wzVD/ms6yyrBtHpM3+zdz9mlP/ByvfSHE1FZAWHKkhfxSrBcw2esLWcZTX9HZGfP1fd9I/03fY2+Td7/8a7ZUKscX9foCA7KajKp1idQJT9IxBRzU6lVp92HncIsYXgw/uGpJyU498JA5MBxOKdec3bgqt5A==",id);
                    var jyVFbwAouYPcYI_query;
                    jyVFbwAouYPcYI_query=qCompressed(1.0,"&3a6$eJyVUltzojAU/jPZx3ZMBJFHLqFiLWBCVfaF4ZKW1GoQoqK/vkG33U53d3b3LTkn57vlfLN1MN+z5vQwojkoWcMPrPQasXEGqgIRKHmbbXL+vM8kF1s3k5kFH9CvnfhUMwqHICT+nR9Ys9TFEQ5cHDgJNYFo+DPfZq+tBRWwTjPAtpLLUz9lZwB/XKgGsHuHlZaKt1I01+IYOARbsR8GqiFq1lwo/dJGwC8tSCG8HQFvf0by5bhK8rVNMieFR96wsFbsu97gBagE9B7HziTFQezHCWWgXTNZVFcBfkkLBUSd1W7ZoaUIdjQXUooN0cmIGGRMDcBbKrNGesR0iiuzCbzOaqNieQw0e1OdRQpFjTvZ7EtGil67FaW9KQL76AhSpTiMwll4l6jjJQjOWkvrk3l/Q4ZEu2b1zv2T8IYBz3XyXbZ4Ck/DxRxb6YAUpCRMyYfg0J4fpuUhmrB2DInuGCpTz3LwFxA4Bh4pGyOpRsQ1dzOk9yjqZ+gSR3HaT/yPoEorgun0mNvj5FCVKfwQpIPF90ndJq3pGV2h9qCSCgGh38hxV5tzYA6c+f2rVT1eMJD+NxEEjT+4bpAJtsv63lyvlqILw09EBD39E9xnT8dDRBb55GV2MDot++RJtYcIkP3jrOOP2JxDPviTp9ic2p3ZraPmaUCmPzx9obuBxq2h9igX4pVlW1Hb14P6Dg04YZS8AextHek=",id);
                    var iKELHkIWtbGSoO_query;
                    iKELHkIWtbGSoO_query=qCompressed(1.0,"&912$eJyNVduWojoQ/ZmcR10GAsgjIraiAiZ4gRdXuAnT2iCgol8/Edtp2z4488CCUJWqXbtu//UEMDuE+XkqEg8EYZ4cw2CQpzuFUztTEXcU+PAW2Ju/ngnkQJAUdOclmwMtk/SjT0uqwCn3U2Kfs5BAHph49DYylMm6r1ma0dcM1SEySPNkk3zQbaGgqwNCQfhRJuX5eqtHgfbnQBDQ+m8aQxknRZnmt59doGJNsUemwQRpFua1y1HQ48AoUCCBsC2CQV/19nQRmWd+MdOUdeeU5KGZMe/7a+i1oQCQsWarw7Vm2CPbISEo3sPSj28ARgHx2xAci8tUD47WMCy6nZoPAYtYwl0sYw/7OMAhaUGeacIXUg7AJrEPyEqtaBGpQkUrLKgSC3ugqNpVj0ggKUhJ89LGsurfopPBAAe55MQi7sv7CSesO2mmVWV+CELsX/lRrPXVQp1GeE0R5jCPkSJ+x3A32ArBwEXpweqai67u0Giz5u7o2i2Irg8obS4iOPeW/njzFAoH76FyfK0Pgfh3FalJ5ctnNbROe7fbIe7hmfsvbUCJutHKSUn7u6BZS0XHShvnE3EuJUwD0loFeoMHHiAjIkmV5DhYEGREBjdeXw3A8AeTCHNys68oro7pileCYPwCt+ReHHfroGh2MV9yAVa5dKpWbuzrAnnCjnmuRvj1+xZOiwvaEisVL023If1Is97tgxWIAKYaftPqG6whItb6NhMWn/3/GCbfXDBTHFQcb6GF42Smv/4CLIJsXJChKu9lsbP30rJMd0/hIfFeDTxtC4DNg7hsUrkxYHYqzfV2maOvqkcG7KfsCUIppXN5475tu1urKXv8Kzw8KNMMI/oakKwdrGFyRsPZRX8ChIWb28dsIIaPZ5XPI8BkCN6uIPQ5a7+VVjPnxB4ey6lQbc9nu3AfOG/xHhhUm5LibTxzjfgJu/in+xBttxAPXskR2IbRczq+W+AD8KqFzpqS6DNFxi4tzvr6JxtC5zsbtbNHDmAzB4cLV/46rRzvvYep+sQBUVf7ZcUtU2NPnjvijq5SCstfngzU28WX9GqAbSCy1Cy7Hpp3HGyO2qZlTsw3h33WGyoJP1fWv2KNkW/o+snrdZ1jHHzDGoCFO8wKp5AHUuU3Ye2vdhdD7qiz8VaJ57UBKfgbAtzlvzn6WGZj+X21TCvTfHCEu7TBHIbc/wBiayeq5hxS/DPRxfdiu4ZppsZ0F4V5zWFvwnb8ffH8M0eno4UX3vDX5ChViK5/LgF8mE+qZK7JM5g08WTLeq+Sq3crjzpY/+TpyV9LkB6qjg2+kWFrmGiq/RuUGqbA",id);
                    var robgwLjqNmryjK_query;
                    robgwLjqNmryjK_query=qCompressed(1.0,"&912$eJyNVduWojoQ/ZmcR10GAsgjIraiAiZ4gRdXuAnT2iCgol8/Edtp2z4488CCUJWqXbtu//UEMDuE+XkqEg8EYZ4cw2CQpzuFUztTEXcU+PAW2Ju/ngnkQJAUdOclmwMtk/SjT0uqwCn3U2Kfs5BAHph49DYylMm6r1ma0dcM1SEySPNkk3zQbaGgqwNCQfhRJuX5eqtHgfbnQBDQ+m8aQxknRZnmt59doGJNsUemwQRpFua1y1HQ48AoUCCBsC2CQV/19nQRmWd+MdOUdeeU5KGZMe/7a+i1oQCQsWarw7Vm2CPbISEo3sPSj28ARgHx2xAci8tUD47WMCy6nZoPAYtYwl0sYw/7OMAhaUGeacIXUg7AJrEPyEqtaBGpQkUrLKgSC3ugqNpVj0ggKUhJ89LGsurfopPBAAe55MQi7sv7CSesO2mmVWV+CELsX/lRrPXVQp1GeE0R5jCPkSJ+x3A32ArBwEXpweqai67u0Giz5u7o2i2Irg8obS4iOPeW/njzFAoH76FyfK0Pgfh3FalJ5ctnNbROe7fbIe7hmfsvbUCJutHKSUn7u6BZS0XHShvnE3EuJUwD0loFeoMHHiAjIkmV5DhYEGREBjdeXw3A8AeTCHNys68oro7pileCYPwCt+ReHHfroGh2MV9yAVa5dKpWbuzrAnnCjnmuRvj1+xZOiwvaEisVL023If1Is97tgxWIAKYaftPqG6whItb6NhMWn/3/GCbfXDBTHFQcb6GF42Smv/4CLIJsXJChKu9lsbP30rJMd0/hIfFeDTxtC4DNg7hsUrkxYHYqzfV2maOvqkcG7KfsCUIppXN5475tu1urKXv8Kzw8KNMMI/oakKwdrGFyRsPZRX8ChIWb28dsIIaPZ5XPI8BkCN6uIPQ5a7+VVjPnxB4ey6lQbc9nu3AfOG/xHhhUm5LibTxzjfgJu/in+xBttxAPXskR2IbRczq+W+AD8KqFzpqS6DNFxi4tzvr6JxtC5zsbtbNHDmAzB4cLV/46rRzvvYep+sgBi4uoq/2y4papsSfPHXFHVymF5S9PBurt4kt6NcA2EFlqll0PzTsONkdt0zIn5pvDPusNlYSfK+tfscbIN3T95PW6zjEOvuUrAAt3mBVOIQ+kym/C2l/tLobcUWfjrRLPawNS8DcEuMt/c/SxzMby+2qZVqb54Ah3aYM5DLn/AcTWTlTNOaT4Z6KL78V2DdNMjekuCvOaw96E7fj74vlnjk5HCy+84a/JUaoQXf9cAvgwn1TJXJNnMGniyZb1XiVX71YedbD+ydOTv5YgPVQdG3wjw9Yw0VT7Ny4LppI=",id);
                    var paMwqhHdPbalbx_query;
                    paMwqhHdPbalbx_query=qCompressed(1.0,"&3a4$eJyVUlmXmjAU/jPp43gMgsgjS1DUAUxwoS8cljhkXIKAiv76Cdqxnml72r7d3Jt82803QwGzIy0vr32SgIyW7EQzu+Q7sys6UAIZq+Jdwt6Occ343orrWIev0q+T4FJQAnvAw87QcfVpZCEfuRZyzZBogJfsje3jbaVDAayQGNB9zepL+8qIAXociAyQNURCS86qmpf35gCYGOmB47liwAta3iidzJCAk+mQQNjpA/t4ler38ypMNgaOzQieWUm9QrAfWoM3oAyQCQrMUYTcwAlCQkG1oXWa3wU4GUk7PUDM1WHZSEvuHkjNC6zgPlbxgKiAVaSOy9rGmpneaTVgN3rlp8uzKxu7/MojyAvU1OUxozhthet+1DrCsM0NS6IVeL439YahKG8pMFrpchvL5x3cw/I9qE/un4QvFNiWmRzixdq79BYzpEddnOIMU6EdglN1fR1nJ39Eq4GGFVMVgdq6ib6AwAGwcVaqYd7HlnaYSkqLItZClsgPovbF/wjK5dQdj8+JMQhPeRbBhyAFnEOVse9eMKGXQHyCvBYIkvQbOdZqd3W1rjmbbPV8fsOQlL+JwNLgwSWD/bKYaJvVkjeet6XrZyosrf8J8NnV+eTjRTJ6n57URo6fXEERND7Opw2bI20GWVf+k6lAGxuN1mz8ct3F4x+mvrC9QLWjio+UcL6l8Z4Xxr0Q+5CB6fnhB4DxHeE=",id);
                    var qrTCcustTioYHC_query;
                    qrTCcustTioYHC_query=qCompressed(1.0,"&3a3$eJyVUll3ojAU/jOZR3tMBJFHllBxAUyoyrxwWNKSugQBFf31DTrt9HRmzsy8JffmflvuN1MFiyOrLvMhTUHOKn5iuVOJndWXFYhAzutkl/KXY9JwsbeTJjHgHP3aCS8lo3AAfOI+up4xi20cYM/GnhVRHYiKv/B9sq0NKIFVmgC2b3hz6abMBOCPC1UAth+x1FLwuhHVvTgCFsFG6PqebIiSVTdKNzcRcHMDUggfhsA5XlHzel5H6cYkiRXDM6+YX0r2Q2fwBpQDOsWhNY6xF7phRBmoN6zJirsAN6fZwwBQa31YtWglvANtRElUMiQaGVEN8Jo2SdU4RLeyO60OnNaog2x19hRzV1xFDEWJ26Y65oxknXAjiDtHBHa5ESRLoR/4M/8xksdbCpzVhtLF8v6GDIhyD+qd+ydhjwHHttJDsnz2L4PlAhtxn2QkJ0xqh+BUX+eT/BSMWT2CRLU0GahjWPgLCBwBh+SVFhVDYuuHGVI7FPktdIWDMO4m/kdQoWTeZHJOzVF0KvIYfghSwfL7uKyjWne0NpNLUDQSAaHfyLHXu6un963FdGsUTzcMpP5NBEGjD64e0sF+VU71zXolWt//RETQ8z/BffZ0PgVkmY5fZyetVZJPnmR7gAA5Ps1a/oT1BeT9P3kK9YnZ6u0mqJ77ZPLD0xe6HtQeNLlHqRBbluxFad4P8jsUYPlB9AaUAByk",id);
                    var vBYNcETRxXYWNx_query;
                    vBYNcETRxXYWNx_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FMRdx23P4VYYpOc_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$pKsSHC9q960qtopR5R6R7R8S7$isStartTR9CcA1S11.9$F55t7oU9gZGl8lP_1opExtrudeRcS8$CAP_EDGER5R6R7R8R9CcA1S-17.7.9$booleanopBooleanRcS4$COPY",id);
                    var mvfYPzdJzwMxGS_query;
                    mvfYPzdJzwMxGS_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FSTHvtM5xlyyTsZ_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$FxgtaRlhQZNhtopR5R6R7R8S7$isStartFR9CcA1S11.9$FyEAiJQA9RZasyJ_1opExtrudeRcS8$CAP_EDGER5R6R7R8R9CcA1S-17.7.9$booleanopBooleanRcS4$COPY",id);
                    var MweKbHQbwiromS_query;
                    MweKbHQbwiromS_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FSTHvtM5xlyyTsZ_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.6$FxgtaRlhQZNhbottomR5R6R7R8S7$isStartFR9CcA1S11.9$FyEAiJQA9RZasyJ_1opExtrudeRcS8$CAP_EDGER5R6R7R8R9CcA1S-17.7.9$booleanopBooleanRcS4$COPY",id);
                    var qUsOXegWtZSokF_query;
                    qUsOXegWtZSokF_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FMRdx23P4VYYpOc_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.6$pKsSHC9q960qbottomR5R6R7R8S7$isStartTR9CcA1S11.9$F55t7oU9gZGl8lP_1opExtrudeRcS8$CAP_EDGER5R6R7R8R9CcA1S-17.7.9$booleanopBooleanRcS4$COPY",id);
                    annotation { "Feature Name" : "Fillet 1" }
                    fillet(context, id + "FS1PaCkQsQ5OFvv_1", { "filletType" : FilletType.EDGE, "entities" : qUnion([mzLxqBbFvEMUkZ_query, ltFcQbrHraYSyr_query, oIyXCedrVheeHj_query, jyVFbwAouYPcYI_query, iKELHkIWtbGSoO_query, robgwLjqNmryjK_query, paMwqhHdPbalbx_query, qrTCcustTioYHC_query, vBYNcETRxXYWNx_query, mvfYPzdJzwMxGS_query, MweKbHQbwiromS_query, qUsOXegWtZSokF_query]), "side1Face" : qUnion([]), "side2Face" : qUnion([]), "centerFaces" : qUnion([]), "tangentPropagation" : true, "blendControlType" : BlendControlType.RADIUS, "crossSection" : FilletCrossSection.CIRCULAR, "radius" : { 'value' : try(1 * millimeter), 'expression' : "1 mm" }.value, "nonCircularRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "width" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "rho" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "magnitude" : { 'value' : try(0.5), 'expression' : "0.5" }.value, "defaultsChanged" : false, "isAsymmetric" : false, "otherRadius" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipAsymmetric" : false, "isPartial" : false, "startPartialType" : EndTypePartialFillet.PERCENTAGE, "startPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "startPartialEntity" : qUnion([]), "partialFirstEdgeTotalParameter" : { 'value' : try(0.01), 'expression' : "0.01" }.value, "partialOppositeParameter" : true, "useTrimmedFirstBound" : false, "secondBound" : false, "endPartialType" : EndTypePartialFillet.PERCENTAGE, "endPartialOffset" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endPartialEntity" : qUnion([]), "useTrimmedSecondBound" : false, "partialSecondEdgeTotalParameter" : { 'value' : try(0.99), 'expression' : "0.99" }.value, "isVariable" : false, "vertexSettings" : [], "pointOnEdgeSettings" : [], "smoothTransition" : false, "allowEdgeOverflow" : true, "keepEdges" : qUnion([]), "smoothCorners" : false, "smoothCornerExceptions" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FS1PaCkQsQ5OFvv_1(id));
        features.FTS7bWD5x5ZttYq_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFTS7bWD5x5ZttYq_1 = { "VIJTSJEEz9VF" : [0.0, 0.0, 1.0, 0.0, 0.01, -1.0], "tpcofTVvb5WK" : [0.0, 0.0, 1.0, 0.0, 0.008, -1.0] };
                    {
                        features.FAR0wQ4Vzrg8s5b = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FAR0wQ4Vzrg8s5b", { "foreignId" : "6a966fba2a63d7f6b7ce5250" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FAR0wQ4Vzrg8s5b(id));
                    }
                    var KIjCUOvpHFuBMg_query;
                    KIjCUOvpHFuBMg_query = qCreatedBy(id + "FAR0wQ4Vzrg8s5b", EntityType.FACE);
                    annotation { "Feature Name" : "Sketch 9" }
                    var sketch = newSketch(context, id + "FTS7bWD5x5ZttYq_1", { "sketchPlane" : qUnion([KIjCUOvpHFuBMg_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skCircle(sketch, "VIJTSJEEz9VF", { "construction" : false, "index" : "1" });
                    skCircle(sketch, "tpcofTVvb5WK", { "construction" : false, "index" : "2" });
                    {
                        var KrPjJHCGecVliG_query;
                        KrPjJHCGecVliG_query=qCompressed(1.0,"%B5$QueryM4Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S6.7$OriginpointOpS9$queryTypeS5$DUMMY",id);
                        skConstraint(sketch, "VIJTSJEEz9VF.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "VIJTSJEEz9VF.center", "externalSecond" : qUnion([KrPjJHCGecVliG_query]) });
                    }
                    {
                        skConstraint(sketch, "Gq3cXvvR0fvq", { "constraintType" : ConstraintType.DIAMETER, "index" : "1", "name" : "", "localFirst" : "VIJTSJEEz9VF", "length" : { 'value' : try(20 * millimeter), 'expression' : "20 mm" }.value, "labelRatio" : 0.7349950494754874, "labelAngle" : 2.358398326540871 * radian });
                    }
                    {
                        skConstraint(sketch, "tpcofTVvb5WK.centerSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "tpcofTVvb5WK.center", "localSecond" : "VIJTSJEEz9VF.center" });
                    }
                    {
                        skConstraint(sketch, "LRog6IPSItQZ", { "constraintType" : ConstraintType.DIAMETER, "index" : "2", "name" : "", "localFirst" : "tpcofTVvb5WK", "length" : { 'value' : try(16 * millimeter), 'expression' : "16 mm" }.value, "labelRatio" : 0.8007089316959025, "labelAngle" : -0.214602206124635 * radian });
                    }
                    skSetInitialGuess(sketch, initialGuessFTS7bWD5x5ZttYq_1);
                    skSolve(sketch);
                }
            };
        try(features.FTS7bWD5x5ZttYq_1(id));
        features.Fe0jDPtOQwMe2qf_1 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var dFmVXuHIeAkMtT_query;
                    dFmVXuHIeAkMtT_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA2A2C0M5Sb$derivedFromC0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FTS7bWD5x5ZttYq_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$VIJTSJEEz9VFR5R6R7R8R9CcA1S-d.7$imprintRcS7$IMPRINTD1A2C0M5R4C0M5R5R6R7R8R9RbRcRdReSc$tpcofTVvb5WKR5R6R7R8R9R12RcR13D-1R5C7S4$FACER7R8R9R12RcR13",id);
                    annotation { "Feature Name" : "Extrude 10" }
                    extrude(context, id + "Fe0jDPtOQwMe2qf_1", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.NEW, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([dFmVXuHIeAkMtT_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(3 * millimeter), 'expression' : "3 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.Fe0jDPtOQwMe2qf_1(id));
        features.F3l9tPrq4V0dG6F_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessF3l9tPrq4V0dG6F_2 = { "MM1Su3aIjnx3.0" : [-0.013300000000000011, 0.008657583690279086, 1.9145801440416378E-15, 1.0, -0.0020575836902790847, 0.00634241630972099], "wkQlXt3GVodU.0" : [-0.008300000000000002, 0.015000000000000067, 1.0, 0.0, 0.004999999999999999, -1.0, 1.5707963267948966, 3.1415926535897913], "UeRc6xlyFzUX.0" : [-0.004149999999999998, 0.02, -1.0, -2.0554246640510393E-34, -0.012449999999999982, 0.0041500000000000035], "PiQb3RTlRdxO.0" : [0.008299999999999978, 0.015000000000000078, 1.0, 0.0, 0.005000000000000009, -1.0, -3.469446951953609E-16, 1.5707963267948957], "zUVdtshPXM2p.0" : [0.01329999999999997, 0.008657583690279058, 1.4012870921493027E-33, 1.0, -0.002057583690279058, 0.006342416309721018], "t3pIjWSCtMY6.0" : [0.013299999999999968, -0.008657583690279058, 1.367557245744021E-16, -1.0, -0.002057583690279058, 0.00634241630972102], "91QqDx39MNLW.0" : [0.00829999999999997, -0.015000000000000074, 1.0, 0.0, 0.004999999999999998, -1.0, -1.5707963267948963, -3.469446951953616E-16], "bXCD3Y0JpYqg.0" : [-3.022508717109392E-17, -0.020000000000000077, 1.0, 2.0554246640510256E-34, -0.0083, 0.0083], "TIaB4ZY0B0V6.0" : [-0.008300000000000031, -0.015000000000000078, 1.0, 0.0, 0.0049999999999999975, -1.0, -3.141592653589793, -1.5707963267948963], "2S4wXY5Wi8HG.0" : [-0.01330000000000003, -0.00865758369027906, -1.4012870921493027E-33, -1.0, -0.0020575836902790596, 0.006342416309721018], "ggNbrDEnf7dV" : [-0.013300000000000024, 4.336808689942018E-19, 1.1827660063478231E-15, 1.0, -0.0066, 0.0066], "HJadKSOq7PSj" : [0.013299999999999968, 0.0, 1.3141844514975813E-16, 1.0, -0.0066, 0.0066] };
                    {
                    }
                    var vPkjzKDxKNKUYF_query;
                    vPkjzKDxKNKUYF_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FTS7bWD5x5ZttYq_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$VIJTSJEEz9VFC0M5R4R5R6R7R8RaRbRcRdSc$tpcofTVvb5WKR4C6S4$FACER6R7S7$isStartFR8CbA1S11.9$Fe0jDPtOQwMe2qf_1opExtrudeRbS8$CAP_FACE",id);
                    annotation { "Feature Name" : "Sketch 10" }
                    var sketch = newSketch(context, id + "F3l9tPrq4V0dG6F_2", { "sketchPlane" : qUnion([vPkjzKDxKNKUYF_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "MM1Su3aIjnx3.0", { "construction" : false, "index" : "1" });
                    skArc(sketch, "wkQlXt3GVodU.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "UeRc6xlyFzUX.0", { "construction" : false, "index" : "2" });
                    skArc(sketch, "PiQb3RTlRdxO.0", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "zUVdtshPXM2p.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "t3pIjWSCtMY6.0", { "construction" : false, "index" : "4" });
                    skArc(sketch, "91QqDx39MNLW.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "bXCD3Y0JpYqg.0", { "construction" : false, "index" : "5" });
                    skArc(sketch, "TIaB4ZY0B0V6.0", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "2S4wXY5Wi8HG.0", { "construction" : false, "index" : "6" });
                    skLineSegment(sketch, "ggNbrDEnf7dV", { "construction" : false, "index" : "7" });
                    skLineSegment(sketch, "HJadKSOq7PSj", { "construction" : false, "index" : "8" });
                    {
                        var udaOyFZosfvnYL_query;
                        udaOyFZosfvnYL_query=qCompressed(1.0,"&5f6$eJyVlNtyokAQhl9m9lKL4cwl4mDwADqDRryhOKls0CEwGszT74jGmEqs1F5R9On/uqH7T08Bs0NWnSYqiUFcZPs0S+2K7kxoCROF29Ksyo9Xm3i2YXh7Sten3MZCEaR5He3ifHOIWE73/YhFJpyI3z3+qcwIlICHnYHjmuOwj6bI7SPXCogBaJVv8n1U1FeICGR7lrPTOasXAXR7ITJA/QHilNu8ZrS6GHVgYWT6judyBy2zqpV00p4InNSEBMKuCuytnLjD4Vvc04PjNg3hW15lXsnVX8/jaAulgIyQbz2FyPUdPyAZqF8ylmwvAE5Kkq4C3gItz1eeP8pOPufeMqxaOgezTQthHRs4sq6iBrD7y927awjWbFSY23kIaYkaVh3SDKe8S/KMpn54TmznKp5nhyUsY+UyCKxi7VISJzjFGV5zAhnsn8uR8bJ8po3nFdmaA2CoXOOgxgOh/lu9D8TOGtgrmR6murfQh0G03oTihxKIiLVBbMyi/i6907jlQt6gy2LiVdWSvByLVdIm/66ORXgTWW+bI11KZpqOhPtGRL0t9YMuVy3q066f0Nk7ngyNWSjRskdpkUV7PlYFTBAeXCeKRfUReU7N/GgviOyuXXEUwjtyLGb3KJL6I0pHNLpatyOqIP4Qx5L0P5N/O07xIn76Oz5qjRyFt6F0YRcCfJiPm3yOjBnMBflRF74x7DVG8zKt1gIeXrv4RipJnDNuWf8bcoLTRpSm8iIISi+5g1RBOarJk2W8GqrwGlPG6O4RpqIwjc6NzWpQ6MX0E1P7QhnfUfLFdFwfYYIs//NSOXtG22ukfsFXHm6LBBarp7IOasPWmoTR8kFkRxY4qQIeuaHc7cjwkZt/MWAdVri0568eOg0f8XRkhUd+/pJEA3lNWFQx+7q752NmTtubgOWoPS0qWCDso+W3LfB3gqmmg2Gw8HtCfD4u1jbarbOKl0lAb8wPbHhJ/QcO28f+",id);
                        var DqFGUKCszvMHCE_query;
                        DqFGUKCszvMHCE_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var jYRzrFPeVDOYhe_query;
                        jYRzrFPeVDOYhe_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "MM1Su3aIjnx3.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "MM1Su3aIjnx3.0.start", "externalVertex" : qUnion([udaOyFZosfvnYL_query]), "externalVertexEdge" : qUnion([qCoEdge(DqFGUKCszvMHCE_query, jYRzrFPeVDOYhe_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var BnXWEiPtwIiaRJ_query;
                        BnXWEiPtwIiaRJ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var WeZvIAGFroMIFR_query;
                        WeZvIAGFroMIFR_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var RkCFNZwuVloBqa_query;
                        RkCFNZwuVloBqa_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "MM1Su3aIjnx3.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "MM1Su3aIjnx3.0.end", "externalVertex" : qUnion([BnXWEiPtwIiaRJ_query]), "externalVertexEdge" : qUnion([qCoEdge(WeZvIAGFroMIFR_query, RkCFNZwuVloBqa_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var EmIBNGgKVqkVEV_query;
                        EmIBNGgKVqkVEV_query=qCompressed(1.0,"&3ea$eJyVkVtzqjAUhf9MzmMdEqDAI0Jo8QK6Q1vtC8MlSo6XeBAR++uLaDvOtJ3Oecrkstf61sqfvo6mB16exjpLUc5LUfPcK+XGJo4y1kGx1euqnVeGCcrFPtmkYnlIKiG3blIlNh6TrzfRaccZVlEI/oMf2KPYpRMauDRw5sxCshRLsU3Wext3wgni20pUp/NUP0H0c8M0RN0H2tIVYl/J8nJoIgeoHflh0F7IHS87Sz/vE+TnNmYY9+6RV2hZMBgc0745r4s8xkdR8nDXuv87R+6EcsSGNHIeYxpEfjRnHO1XvMqKC4Cfs6yno+PcEOI1jIb8FLXcRQW6Y7Rgnu1QMMAEy8kuphby3NnmLbAUZzpc28VTjOWONlV5yDlkbUr2QidRfB7sesXn7oCACtqlCNDh/iIJKWSQA28JNLR92Q2t1exFNmG45osWALB2fYfv24fY+E3vA/GOI+9Vk4eJGT6bg3myWMbkwwklzFnSalQl7ia/8ficxSbygiplYVnO2Kpev2bd8O/uQJRPk0XR1HKm2nk+VG6DEKOT+sa3rXW9P23cTE7fYDywprEqd30p1zzZtrXqaEzh4dooEP0nciFtUXvPTAsWARnG+IYcyG1eUPVvUe6I2TN6d0RH6Yc5qOR/mj/WE3hOH/+OaqPRkg7h8se4hxEcnkaNeKLWFAtF+ylFZA36jdWsJuVCgcE1xRdSlbScScfaQb4DsQUsew==",id);
                        var qbRnYGlGhjxCGs_query;
                        qbRnYGlGhjxCGs_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "MM1Su3aIjnx3.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "MM1Su3aIjnx3.0", "externalSecond" : qUnion([qCoEdge(EmIBNGgKVqkVEV_query, qbRnYGlGhjxCGs_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var UUVKnDpyyyQGJx_query;
                        UUVKnDpyyyQGJx_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$wY7iiZOTKeyTtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV0filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var IvsBWvciEomnJi_query;
                        IvsBWvciEomnJi_query=qCompressed(1.0,"&229$eJxlkFtzokAQhf/M7KOUTSDII5fB4AW1QTfuCwXMRGaDwo6omF+fQapStcnbTF/O+U7/ck2yuXB5X5pxThiX4spZIOujo3tjVQOdMHHOjrk4XLJW1Cc/azMHlvrPTnJveAxPZIXhNIycRerTNY18Gnn72Ca1FAdxyqqzAw/hjPBTK9p7v+VmhH59YoNQf0oVTSnObS2H4oR4SJ0kXEWqUTdcPixD5uokZA7EANozCUqjiGazW+5O9teSpXATkq8a5f6vj/gQYiSe08R7SWmUhMk+5uT8ztuiHABCFhcaaDaZ6Afb3P9ZiN18N34TVcVbRxZoepbiCxyPooUTtL1i8LZJ4L8ePyJ77G3mlVNuU6gb2rXywjgWKmz8m66TtF/s0yP0J0Qdn9AY7oEmPv8vOeIkuF3XuMtf/i6uVmdkKWCBDLlCHIGhAcHLdtGJLbU3IHoFML5JgOJK7Jnb2d37Wr6NcfbQAOv78EgHzVIp8rqueHaqG3d4KHaTLClO6SflBa4w",id);
                        var MqAUjcunRqGjwJ_query;
                        MqAUjcunRqGjwJ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "wkQlXt3GVodU.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "wkQlXt3GVodU.0.start", "externalVertex" : qUnion([UUVKnDpyyyQGJx_query]), "externalVertexEdge" : qUnion([qCoEdge(IvsBWvciEomnJi_query, MqAUjcunRqGjwJ_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "wkQlXt3GVodU.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "1", "name" : "", "localFirst" : "MM1Su3aIjnx3.0.end", "localSecond" : "wkQlXt3GVodU.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var CYdOIOTkbGGkwg_query;
                        CYdOIOTkbGGkwg_query=qCompressed(1.0,"&229$eJxlkFtzokAQhf/M7KOUTSDII5fB4AW1QTfuCwXMRGaDwo6omF+fQapStcnbTF/O+U7/ck2yuXB5X5pxThiX4spZIOujo3tjVQOdMHHOjrk4XLJW1Cc/azMHlvrPTnJveAxPZIXhNIycRerTNY18Gnn72Ca1FAdxyqqzAw/hjPBTK9p7v+VmhH59YoNQf0oVTSnObS2H4oR4SJ0kXEWqUTdcPixD5uokZA7EANozCUqjiGazW+5O9teSpXATkq8a5f6vj/gQYiSe08R7SWmUhMk+5uT8ztuiHABCFhcaaDaZ6Afb3P9ZiN18N34TVcVbRxZoepbiCxyPooUTtL1i8LZJ4L8ePyJ77G3mlVNuU6gb2rXywjgWKmz8m66TtF/s0yP0J0Qdn9AY7oEmPv8vOeIkuF3XuMtf/i6uVmdkKWCBDLlCHIGhAcHLdtGJLbU3IHoFML5JgOJK7Jnb2d37Wr6NcfbQAOv78EgHzVIp8rqueHaqG3d4KHaTLClO6SflBa4w",id);
                        var JHdOvGzLVEgsbH_query;
                        JHdOvGzLVEgsbH_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV0filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "wkQlXt3GVodU.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "wkQlXt3GVodU.0", "externalSecond" : qUnion([qCoEdge(CYdOIOTkbGGkwg_query, JHdOvGzLVEgsbH_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var fTzuCMzVaXbFpP_query;
                        fTzuCMzVaXbFpP_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var tVujQFlxeRmouW_query;
                        tVujQFlxeRmouW_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var cTMaNUYfowjQux_query;
                        cTMaNUYfowjQux_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.-13$wY7iiZOTKeyTR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "UeRc6xlyFzUX.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "UeRc6xlyFzUX.0.start", "externalVertex" : qUnion([fTzuCMzVaXbFpP_query]), "externalVertexEdge" : qUnion([qCoEdge(tVujQFlxeRmouW_query, cTMaNUYfowjQux_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "UeRc6xlyFzUX.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "2", "name" : "", "localFirst" : "wkQlXt3GVodU.0.start", "localSecond" : "UeRc6xlyFzUX.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var zKhggljhkLDUjf_query;
                        zKhggljhkLDUjf_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var izKPRDaALRPFZf_query;
                        izKPRDaALRPFZf_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$VZHpsYs9F7xctopC0M5R4R5R6R7R8RaRbRcRdSc.-13$wY7iiZOTKeyTR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "UeRc6xlyFzUX.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "UeRc6xlyFzUX.0", "externalSecond" : qUnion([qCoEdge(zKhggljhkLDUjf_query, izKPRDaALRPFZf_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var MRShbrLwyNPlMy_query;
                        MRShbrLwyNPlMy_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$82g95YZLiVKV1filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var eHEHvWvwNIAibb_query;
                        eHEHvWvwNIAibb_query=qCompressed(1.0,"&228$eJxlkFtzqjAUhf9MzmMdQ6HIY4Bg8YK6Qc/xvDCBpJIWhUZU7K9vgJnOtH1L9mWtb+0/roU2F6HuSyvOEBdKXgUPVHUkhjfWNWwgLs/smMnDhTWyOvmsYQQvjd+d5F6LGD+iFYTTMCKL1KdrGvk08vaxgyolD/LEyjPBvTBD4tTI5t5tuQzRr09sIupPqaYp5Lmp1FCcIA8oScJVpBtVLVRvGXLXQCEnOMZ49ISCwsyj2eyWuZP9teApvkklVrV2f+8i9kIcxXOaeM8pjZIw2ccCnd9EkxcDQMjjfIRHDpoYB8fa/1/I3XyHX2RZioaoHCzP1nwB8SjYMAHHywdvBwX+v+NH5Iy9zbwkxTbFVU3bRl24gFyHjf/SdZJ2i116wN0JwYBHMId7gAVP3yUfBApu1zXssufXxdVuTZZiyIGD6BExgst20cotdTZYjm0tgM0fClhjJc7MbZ32ba1exjDrJfCv4QfDGNk6RFZVpWCnqnaHh0a30JLClH4CRYmuAw==",id);
                        var MbXEKQAjeLlkkh_query;
                        MbXEKQAjeLlkkh_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV1filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "PiQb3RTlRdxO.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "PiQb3RTlRdxO.0.start", "externalVertex" : qUnion([MRShbrLwyNPlMy_query]), "externalVertexEdge" : qUnion([qCoEdge(eHEHvWvwNIAibb_query, MbXEKQAjeLlkkh_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "PiQb3RTlRdxO.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "3", "name" : "", "localFirst" : "UeRc6xlyFzUX.0.start", "localSecond" : "PiQb3RTlRdxO.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var WoHZSOsEPgcVpH_query;
                        WoHZSOsEPgcVpH_query=qCompressed(1.0,"&228$eJxlkFtzqjAUhf9MzmMdQ6HIY4Bg8YK6Qc/xvDCBpJIWhUZU7K9vgJnOtH1L9mWtb+0/roU2F6HuSyvOEBdKXgUPVHUkhjfWNWwgLs/smMnDhTWyOvmsYQQvjd+d5F6LGD+iFYTTMCKL1KdrGvk08vaxgyolD/LEyjPBvTBD4tTI5t5tuQzRr09sIupPqaYp5Lmp1FCcIA8oScJVpBtVLVRvGXLXQCEnOMZ49ISCwsyj2eyWuZP9teApvkklVrV2f+8i9kIcxXOaeM8pjZIw2ccCnd9EkxcDQMjjfIRHDpoYB8fa/1/I3XyHX2RZioaoHCzP1nwB8SjYMAHHywdvBwX+v+NH5Iy9zbwkxTbFVU3bRl24gFyHjf/SdZJ2i116wN0JwYBHMId7gAVP3yUfBApu1zXssufXxdVuTZZiyIGD6BExgst20cotdTZYjm0tgM0fClhjJc7MbZ32ba1exjDrJfCv4QfDGNk6RFZVpWCnqnaHh0a30JLClH4CRYmuAw==",id);
                        var VkderkxTYrdYnU_query;
                        VkderkxTYrdYnU_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$82g95YZLiVKV1filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "PiQb3RTlRdxO.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "9", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "PiQb3RTlRdxO.0", "externalSecond" : qUnion([qCoEdge(WoHZSOsEPgcVpH_query, VkderkxTYrdYnU_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var RJurhDDwdNXqgn_query;
                        RJurhDDwdNXqgn_query=qCompressed(1.0,"&5d9$eJyVlF13ojAQhv9M9lKP4ZtLxNCCChrQFm44QbBki4YFtNBfvxGttafr7tmrHJKZeZ95DzM/xjJYHrKqmyt+ApIi26dZalVsZ0BzNJf5XZpV9Hi5E053GF5P8XJKfSwUQEprskvoy4E0lO0npCEGnAvfX4KuzHwoAg/bD7ZrzOIJWiB3glwz9HXAKvpC96SoLxAEZPuGNt0pa0wAun74EkCTB8Qpc1o3rDpfasDEyAhsz+UPrMyqXtJOxwKwUwP6EA4VYOXSxnWct2Sshcc8jeEbrTKv5Oq/Tnb0hVLgT1FgPsbIDewg9DNQv2bNJj8D2Km/GcpgHT2WdVjrltpuOHfeYMXUOJhlmAhrWMfEvIjqwJo8795dfWQup4WRr2LIStQ21SHNcMq79J/QIohPib2vwsk7LGIJy2cjsILVc0m8wSnO8JYTDKAM9k/lVH99fmKt5/EgKF+ioMrDoPavah+Agy2wIokdFpq31pyQbF9i4UMHmNKxRdNqpqxUeqNxzYW8PbdJfK+qnv3XYxFt+uR/q2MBXkXU6D2MilDaLt+/NCJofak/6HLVou52kw1bvuO5oy9jkZVjxoqM7LmpMpgj/HDxEwvKPXLKDHq01r7kbl1hGsMbcixktyii8keUgaAN1eFAkEHyIY5F8X+cfzsu8Dp5/Dk7qq1E4qspQ/4sbAE+rGYtXSF9CenoXhuB7oxbvX1dVNsRdi5tfEMVTxVJD/vflH7weGzmclt0XVBHN5R8pNqXhuAiX0ZunrCmYbt7mB0yqLM0dByRurvBVL9Q6jeUfC5tN0DYR2bwuajsfcP6ZaR8wZfvDMsASkMRNKzE8C/zJGbgLVQpjbxgmnXB3UAIzEOES2v1y0Odc1dTEnjk53/nq4DWfkOqxroM6GlfGYt+7LFE+u2hgDXCAXr+9qsHu5GhpA9OuA7Go+S0P8yc7LZZxctswHjGd2h8Tv0N4KvApw==",id);
                        var gGzuYjwoGLIsvi_query;
                        gGzuYjwoGLIsvi_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var RGtcLeXDVUUGXT_query;
                        RGtcLeXDVUUGXT_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "zUVdtshPXM2p.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "zUVdtshPXM2p.0.start", "externalVertex" : qUnion([RJurhDDwdNXqgn_query]), "externalVertexEdge" : qUnion([qCoEdge(gGzuYjwoGLIsvi_query, RGtcLeXDVUUGXT_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "zUVdtshPXM2p.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "4", "name" : "", "localFirst" : "PiQb3RTlRdxO.0.start", "localSecond" : "zUVdtshPXM2p.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var PriswGqHRfnmbK_query;
                        PriswGqHRfnmbK_query=qCompressed(1.0,"&1ef$eJx1UE1zgjAQ/TPbo4xRQTlCCIpW0AQ7xQsTSEYyVUGIVfrrCzrTS8fj7r59X2+uCdurrNu1xdAIhGr4KVOHK9eqPHtccwetR/8vcVtJhsYQ0WAehM576pENCT0S4oTZUNbqoM782DgmHq5NxkGetdJt/+VyIH8DmwDx5oRlUKhGl/VzOQNMiRMHUdgdykrWD8lAuCMIhIMYQoYFfjHJw+Xylrmz5LsQKbqpWkZVp37p4zyIBLAVifEiJWEcxAmT0HxJnRdPA4FguTGGj/2iapLG9qf3XJdVb5hOqEktOqUzymlGcyrYAI0ME7pchX6ByI1BV8gtmSq1j+KVbOOXQAT4uqeVv7tEpF2aLyXtDmnRCba6nnwHkx7ApqAapnmtfTrD2bMOG3zv8/QT2kO8XR2dYpeisiJ3XV+FpFlfqLNJe4ZfqpWeLg==",id);
                        var fItwdsMmkHNDdo_query;
                        fItwdsMmkHNDdo_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$VZHpsYs9F7xcrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "zUVdtshPXM2p.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "zUVdtshPXM2p.0", "externalSecond" : qUnion([qCoEdge(PriswGqHRfnmbK_query, fItwdsMmkHNDdo_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var FBoQaLNIJrTItI_query;
                        FBoQaLNIJrTItI_query=qCompressed(1.0,"&605$eJyVlNtyokAQhl9m9lLL4cwl4pCAijqgidxQHMOsKARGA3n6HdC4phI3tVcUM939f/1D96+xCFbHpGrnkhOCME8OcRIbVbHXoD6ai+wsTipyupxx3RmG1yd/eQp9LORATOpgH5KXY0BJcZgENNDgnPt647Zl4kAeLLD5YNrazJ+gJbInyNa3jgqKiryQQ5DXF4gAJAdKaNtljQOAri+OANDkATHKjNS0qM6HCtAx0lxzYbOLokyqXtKMxxwwYw06EA4lYGRCZFvWWzhWtqcs9uEbqZJFydRfOzv6QjFwpsjVH31ku6a7dRJQ7xIaZWcAM3aioQg23mNZb2vVkJuIcWcUS7rCwAxNR1jBKg70i6gKjMnz/t1WR/pqmmvZ2odFiRpaHeMEx6xL5wktXb9L7H3lOu8wjwUsno3AEpbPJXGEY5zglBEMoAgOT+VU3T0/Fc1iwYKgeImCMguDyk/VPgAHKTA8oTgulcVGsbZB+uJzHzpAF04NmlYzaS2TG41rLmTt2TR0FlX17OxOuRf1yT+rYw5eRWTvfevlWyFdvX9qhFP6Ut/oMtW8bveTqFi947mlrny+KMdFkSfBgZkqgjnCDxc/MSfdIyeFRk7GxhHs1OamPrwhx1xyi8JL36IMOGUoDwecCMIPcczz/+P822mJN+Hj79lJboTAv5oyZNdcCvBxPWvIGqkrSEb32nBVa9yozW5ZpSNsXdr4gsp3FYMe9r8pHffxROdik7etW3s3lDwwmhca4DxbeXZGi/IeY4s0Yq00FXtB3d4wyp8Q1RtENpSm7SLsIN39u6XMAy36TSR9YpfuTgoE+tHDpbF+XaDWuhc3gGymeBn841oAeZJSDMP7Q8ml7M/cmTuKrFfeFV6dlOR5QrUquldXELoPLYgAXo1zZEBqhwYVNS7D3O02bdmvCCwE/aaRwAZhFz1/GQt3P9Kk+MHabtzxKOx2jZ4F+zSpWJkIjGds3/rn1D98HM0/",id);
                        var LWqthDdiQFVXCz_query;
                        LWqthDdiQFVXCz_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var IZsJBKPHJuKYJa_query;
                        IZsJBKPHJuKYJa_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "t3pIjWSCtMY6.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "t3pIjWSCtMY6.0.start", "externalVertex" : qUnion([FBoQaLNIJrTItI_query]), "externalVertexEdge" : qUnion([qCoEdge(LWqthDdiQFVXCz_query, IZsJBKPHJuKYJa_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var yCVKZpdycsFYQh_query;
                        yCVKZpdycsFYQh_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS1filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var pxBaqKdazBukWZ_query;
                        pxBaqKdazBukWZ_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var jKQvPYkoRSwNsF_query;
                        jKQvPYkoRSwNsF_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "t3pIjWSCtMY6.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "t3pIjWSCtMY6.0.end", "externalVertex" : qUnion([yCVKZpdycsFYQh_query]), "externalVertexEdge" : qUnion([qCoEdge(pxBaqKdazBukWZ_query, jKQvPYkoRSwNsF_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var DaGqfiKnxruYai_query;
                        DaGqfiKnxruYai_query=qCompressed(1.0,"&3e9$eJyVkVtzqjAUhf9MzqMOCSDyiBgUL6AJ2uILwyXWHC/hAFL015+IttMzbadznjLJ3nutb6/8GuhgeWbFZa7TBGSs4DXLnEIcLWQrc50olvo4tdtJIQIZL+Njwl/OccXFaRhXsQXn6HMluOSMQhX4xB25njWLhniBvSH27JCaQBT8hZ/iQ2nBVjgG7FTx6nKbGsQAv1+oBvBwhCXdjpeVKO6PfWATbAWu78mCyFnRWrrZAAE3syCFsNsDzk5LvcnkNRn0w3qXRfCVF8zPpfuf28qtUAboFAf2OMJe4AYhZaDcsyrd3QHcjKZdHaw347wMS9MxmlRy7yqi24YEcywbE4P0iWmnd1MTOMPn49UzFXs5PVi7VQRFjpuqOGeMpHJL+oQXQXQbbHOFt+wIIirR7kEQnfTukiQhKckIkwQdqIHTUz41989PovF92QS1RxfsyTZo/KT2BthhwNlo4rzo++v+JIy3LxF68wG2Vjd4Wsx6K4N/8HifhX3geFVC/aJ4pvv6sEnb4Z/dCVLeTYzNNdwcQm27vP6zCDJaqS98ZaiH8nIcpmJ5JfOJuYxUkQ+EOLD4JEPVwRyT0SNPgvTvyLmweO2sqeZtPTSN4AdygrKPKKr+JUoHGV2j20EaSN7MiYr+J/nXekHWyfj3rDYaLW4R7j8sy4gBcl7NGr7C5hJy5bs1AnMyaMxmvyi2Cpk81viEqipS0WxhW8q/yKAq0w==",id);
                        var owVTvFqFfUDRtT_query;
                        owVTvFqFfUDRtT_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$nWpK9kXWoxOOrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "t3pIjWSCtMY6.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "t3pIjWSCtMY6.0", "externalSecond" : qUnion([qCoEdge(DaGqfiKnxruYai_query, owVTvFqFfUDRtT_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var xXacuxPrOMyqVl_query;
                        xXacuxPrOMyqVl_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS1filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var uzwNNpUNuQTBGJ_query;
                        uzwNNpUNuQTBGJ_query=qCompressed(1.0,"&229$eJxlkEuTojAUhf9MZqllEBpZ8gg2tKLeYM+4ooCkm4woGKPi/PoJUDVV071L7uOc79wfnoV2Ny6fa4sWiHEp7pyFsjm5hj/TNWwgJq75qRCft1yJ5hzkKnfx2vjeSZ8tp3iONhAto8RdZQHZkiQgiX+gDmqk+BTnvL66eBDOET8roZ79lpcj8u9DTUSCJdE0lbiqRo7FBfKBuGm0SXSjabkcLCPmGShiLqYYT19QWJllEsePwlsc7hXL8ENIvmm1+6WPOAgxRN9I6r9mJEmj9EA5uh65KqsRIGK0nOKpg47RUZH4Mk/NC8Ufoq65cmUJlm9rvtD1CdiwAMcvR28HhcGv05/Emfm7t9qt9hluWtIpeWMcSh2W/iTbNOsX+/SA+xOCAXMwx3uABS//S044Ch/3LbwXr79Xd7sz8wxDCQz4gDjBJoLbftWJPXF2WMy0Aja/SGDNlTqx1zndcSs/ZhAPGtj+Ojwx8NTWKYqmqXl+blpvfGh2C60JLMlfX8iuoA==",id);
                        var NxqxNjcwlqrPiD_query;
                        NxqxNjcwlqrPiD_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS1filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "91QqDx39MNLW.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "91QqDx39MNLW.0.start", "externalVertex" : qUnion([xXacuxPrOMyqVl_query]), "externalVertexEdge" : qUnion([qCoEdge(uzwNNpUNuQTBGJ_query, NxqxNjcwlqrPiD_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "91QqDx39MNLW.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "5", "name" : "", "localFirst" : "t3pIjWSCtMY6.0.end", "localSecond" : "91QqDx39MNLW.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var lgCNkREBABXaGZ_query;
                        lgCNkREBABXaGZ_query=qCompressed(1.0,"&229$eJxlkEuTojAUhf9MZqllEBpZ8gg2tKLeYM+4ooCkm4woGKPi/PoJUDVV071L7uOc79wfnoV2Ny6fa4sWiHEp7pyFsjm5hj/TNWwgJq75qRCft1yJ5hzkKnfx2vjeSZ8tp3iONhAto8RdZQHZkiQgiX+gDmqk+BTnvL66eBDOET8roZ79lpcj8u9DTUSCJdE0lbiqRo7FBfKBuGm0SXSjabkcLCPmGShiLqYYT19QWJllEsePwlsc7hXL8ENIvmm1+6WPOAgxRN9I6r9mJEmj9EA5uh65KqsRIGK0nOKpg47RUZH4Mk/NC8Ufoq65cmUJlm9rvtD1CdiwAMcvR28HhcGv05/Emfm7t9qt9hluWtIpeWMcSh2W/iTbNOsX+/SA+xOCAXMwx3uABS//S044Ch/3LbwXr79Xd7sz8wxDCQz4gDjBJoLbftWJPXF2WMy0Aja/SGDNlTqx1zndcSs/ZhAPGtj+Ojwx8NTWKYqmqXl+blpvfGh2C60JLMlfX8iuoA==",id);
                        var jDzcJUYywgTMrc_query;
                        jDzcJUYywgTMrc_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS1filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "91QqDx39MNLW.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "91QqDx39MNLW.0", "externalSecond" : qUnion([qCoEdge(lgCNkREBABXaGZ_query, jDzcJUYywgTMrc_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var YdgJkQCxnqbRbL_query;
                        YdgJkQCxnqbRbL_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS0filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var XTtNWNdMwTalwr_query;
                        XTtNWNdMwTalwr_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var TgwGzqgMXDKsGZ_query;
                        TgwGzqgMXDKsGZ_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "bXCD3Y0JpYqg.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "17", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "bXCD3Y0JpYqg.0.start", "externalVertex" : qUnion([YdgJkQCxnqbRbL_query]), "externalVertexEdge" : qUnion([qCoEdge(XTtNWNdMwTalwr_query, TgwGzqgMXDKsGZ_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "bXCD3Y0JpYqg.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "6", "name" : "", "localFirst" : "91QqDx39MNLW.0.start", "localSecond" : "bXCD3Y0JpYqg.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var HfvODXNqLTkoHT_query;
                        HfvODXNqLTkoHT_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var cCDPZnsisdgBdm_query;
                        cCDPZnsisdgBdm_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.3$nWpK9kXWoxOOtopR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "bXCD3Y0JpYqg.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "18", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "bXCD3Y0JpYqg.0", "externalSecond" : qUnion([qCoEdge(HfvODXNqLTkoHT_query, cCDPZnsisdgBdm_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var AKjysiwEkUenji_query;
                        AKjysiwEkUenji_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftC0M5R4R5R6R7R8RaRbRcRdSc.1.9$kIktEJq3T4qS0filletArcR4C6S6$VERTEXR6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbSa$CAP_VERTEX",id);
                        var zkTlmfvbeMPori_query;
                        zkTlmfvbeMPori_query=qCompressed(1.0,"&229$eJxlkEuTojAUhf9MZillEBpZ8gg2tKLeYM+4ooCkm4woGKPi/PoJUjVV071L7uOc79wfvo22Vy4fK5uWiHEpbpxFsj16ZjDVNWwiJi7FsRSf10KJ9hQWqvDwyvzeyR4dp3iG1hAv4tRb5iHZkDQkabCnLmql+BSnorl4+ClcIH5SQj2GLb9A5N+HWoiEC6JpanFRrRyLcxQA8bJ4nepG23H5tIyZb6KYeZhibLygqLaqNEnupT/f32qW47uQfN1p9/MQ8SnEEH0jWfCakzSLsz3l6HLgqqpHgJjRysCGiw7xQZHkPMusM51+iKbhypMV2IGj+SIvIODAHNygGr1dFIW/jn9Sdxps3xqv3uW47Uiv5JVxqHRY+pNssnxYHNIDHk4IJszAGu8BNrz8LznhKLrfNvBevv5e3pzeKnIMFTDgGnGCLQMjuO6WvdgRd4vFTCtg64sE1lyZm/i92x828mMKyVMDO1+HJyY2HJ2ibNuGF6e288eHZrfRisCC/AVf566i",id);
                        var LFHCfVpjNuaocm_query;
                        LFHCfVpjNuaocm_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS0filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "TIaB4ZY0B0V6.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "19", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "TIaB4ZY0B0V6.0.start", "externalVertex" : qUnion([AKjysiwEkUenji_query]), "externalVertexEdge" : qUnion([qCoEdge(zkTlmfvbeMPori_query, LFHCfVpjNuaocm_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "TIaB4ZY0B0V6.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "7", "name" : "", "localFirst" : "bXCD3Y0JpYqg.0.start", "localSecond" : "TIaB4ZY0B0V6.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var PYaEZoxvADuAUE_query;
                        PYaEZoxvADuAUE_query=qCompressed(1.0,"&229$eJxlkEuTojAUhf9MZillEBpZ8gg2tKLeYM+4ooCkm4woGKPi/PoJUjVV071L7uOc79wfvo22Vy4fK5uWiHEpbpxFsj16ZjDVNWwiJi7FsRSf10KJ9hQWqvDwyvzeyR4dp3iG1hAv4tRb5iHZkDQkabCnLmql+BSnorl4+ClcIH5SQj2GLb9A5N+HWoiEC6JpanFRrRyLcxQA8bJ4nepG23H5tIyZb6KYeZhibLygqLaqNEnupT/f32qW47uQfN1p9/MQ8SnEEH0jWfCakzSLsz3l6HLgqqpHgJjRysCGiw7xQZHkPMusM51+iKbhypMV2IGj+SIvIODAHNygGr1dFIW/jn9Sdxps3xqv3uW47Uiv5JVxqHRY+pNssnxYHNIDHk4IJszAGu8BNrz8LznhKLrfNvBevv5e3pzeKnIMFTDgGnGCLQMjuO6WvdgRd4vFTCtg64sE1lyZm/i92x828mMKyVMDO1+HJyY2HJ2ibNuGF6e288eHZrfRisCC/AVf566i",id);
                        var coQBwJcUCCmoBz_query;
                        coQBwJcUCCmoBz_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1.9$kIktEJq3T4qS0filletArcR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "TIaB4ZY0B0V6.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "20", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "TIaB4ZY0B0V6.0", "externalSecond" : qUnion([qCoEdge(PYaEZoxvADuAUE_query, coQBwJcUCCmoBz_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var HjPLslPbQTYtzI_query;
                        HjPLslPbQTYtzI_query=qCompressed(1.0,"&604$eJyVlNuSojAQhl8me6lFOAmXiNEBFTRBR72hOARlRYMYT/v0G9FxnZpxt/aKotPd/9c/pH+0NTA+0Ooy1EkM4oJuU5p2K7axoC0NNRFLaZUf7zH5GsPw8VTuT7XOhTJI8320ifPlIeI523YiHllwKH89CS4lJVABPnZ6jmcNwg4aIa+DPHtOTMCqfJlvo2J/h4gA3fKcX65V7QigxwtRAer0kKBc5XvOqlvQADZGVuD4njhgJa1qSSdty8BJLUggbOqgu1ITz3VPcduYH1dpCE95Rf1SqO+udtSNUkD6KLDfQuQFTjAnFOzXlCerG4CTkqSpgdO8lecLP+jTSyC4VxzrtiHAupaNsIFNHNl3URN0O7PNL8+U7HG/sFaTELISnXl1SClOxZTkHY2C8FpY+ypfvcMKVrF2MwLruHVriROcYoozQaCC7XvZN9ezd3b2/YJmAgBD7Z4HWyIRGv/q94HYyEB3obLDyPCnhjuPsmUofyiBiNhLxAc86mzSJ41HLRQDejwmflXNyPpYLJK6+N/qWIYPkWx1PrKZYqVpX3oeRDbqVt/oCtVif9l0Ejb+hYeuOQ4VVrYZK2i0FbZqYIhw7+4olvVX5Dmz8mN3SlQv8+R+CJ/IsUyfURT9W5SGbDZbzYasg/hDHCvK/zh/Oo7wNH77OTi2zmoUPkxpwiYE+DAZnPMJMscwl9RXUwSm2z6b5/WoyiTs3qf4QqoogjOuWf8bcojTs6yM1Ol8XvrJE6QCyv6evNnmztSlHWflK0ZN4y02MZeLXmEUoz+MrU+I8ROiuJWOFyBMkB38WVPOlrN6Femf2PWXVwUC+7DAZXey89HFfZXXgEmzoZgAw/hvGVADL4UaiiR+y7Wz5sjdKYG6I1leFJRbVfKqpaqJr9xQdQAftpEWyPeERxXv3m/ydbVZo3pDYDWqF40OpggHaPblTgQbydLTnjufBm0pvq4aexVtMlqJNgloD8S6DW+lvwFQhMun",id);
                        var zdRxKJUdjERLko_query;
                        zdRxKJUdjERLko_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var UOOYYyJPnTILAw_query;
                        UOOYYyJPnTILAw_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "2S4wXY5Wi8HG.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "21", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "2S4wXY5Wi8HG.0.start", "externalVertex" : qUnion([HjPLslPbQTYtzI_query]), "externalVertexEdge" : qUnion([qCoEdge(zdRxKJUdjERLko_query, UOOYYyJPnTILAw_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "2S4wXY5Wi8HG.0.end.coi", { "constraintType" : ConstraintType.COINCIDENT, "index" : "8", "name" : "", "localFirst" : "TIaB4ZY0B0V6.0.start", "localSecond" : "2S4wXY5Wi8HG.0.end", "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var OIazBmoTdwMdtI_query;
                        OIazBmoTdwMdtI_query=qCompressed(1.0,"&21e$eJx9kEFzgjAQhf/M9qhjFFCOMQSLVtAER+2FCRAlIwpCrNpfX9CZXjr2uLvfvn373sYmLC+yus8tjvqQqlocY7W/CK2KkyO0wGje/zsJ76XkaAAB8yaejz8ihy6o71CfbLkNRaX26iTyGlukNze5AHnSSt/brbEA+ltwA6gzoTyGTNW6qJ7NERBGcegFfjMoSlk9TnrpuA9eihFHqGuBmxmJP51e4/Fo+5WlEbqqSgZlc/3cvvMQSoHPaEjeI+qHXrjlEuqD1En2NOClPOkiIJdPVrqrc0Dv04ddZjCTWWzIRkywmCWs5QZwWpcz+7BZF7cg0EX5guwgs2tALnf6H8CEJqDsFdGY6tpw8A6aTs+D0Djz3k7ludS4Sl6KtksdJAExg1hNrC4mtIX4EFTNtai0y0YkfqZng+tsjt++3SPLWY6zVYSKkt50dUkli9v88SJqFX4AKEisew==",id);
                        var XGREeItvLGiDEp_query;
                        XGREeItvLGiDEp_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "2S4wXY5Wi8HG.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "22", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "2S4wXY5Wi8HG.0", "externalSecond" : qUnion([qCoEdge(OIazBmoTdwMdtI_query, XGREeItvLGiDEp_query)]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        skConstraint(sketch, "ggNbrDEnf7dV.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "9", "name" : "", "localFirst" : "ggNbrDEnf7dV.start", "localSecond" : "2S4wXY5Wi8HG.0.start" });
                    }
                    {
                        skConstraint(sketch, "ggNbrDEnf7dV.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "10", "name" : "", "localFirst" : "ggNbrDEnf7dV.end", "localSecond" : "MM1Su3aIjnx3.0.start" });
                    }
                    {
                        skConstraint(sketch, "HJadKSOq7PSj.startSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "11", "name" : "", "localFirst" : "HJadKSOq7PSj.start", "localSecond" : "t3pIjWSCtMY6.0.start" });
                    }
                    {
                        skConstraint(sketch, "HJadKSOq7PSj.endSnap0", { "constraintType" : ConstraintType.COINCIDENT, "index" : "12", "name" : "", "localFirst" : "HJadKSOq7PSj.end", "localSecond" : "zUVdtshPXM2p.0.start" });
                    }
                    skSetInitialGuess(sketch, initialGuessF3l9tPrq4V0dG6F_2);
                    skSolve(sketch);
                }
            };
        try(features.F3l9tPrq4V0dG6F_2(id));
        features.FQAeyz3jQ1nYvhE_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var HYZJnrTKNPSgTg_query;
                    HYZJnrTKNPSgTg_query=qCompressed(1.0,"&33b$eJyNkl1zojAUhv9M9lLHgEC9RAg2tnyYoFt7w0SS2lgFDXGV/vqNuutup52xN5kk55znfL0/hg6Y7IVqY4dCC3DZsM1CLvdMy7oKmWY+jK3PlrzdCnoH8jRLH9PR3FxFpaWWovFd3wp6hrYAXCj5S/BI1ZvzD7s4tafgIQPo+qB9gMIRMiGvstG1av/gA4L8HKeJMdRboc6ZMR9aAHMfUgi7Lojs9UBnatef9fjIjQrrIJVIt3QAdqeuziAO6APKg/sCJTnO51SA5k3o8vVSAOa07EIQx5DubYZX1dHuEYe4xCN3ZBCUJlOHdz0gN1slK01K6gEcZwQnediBl2ZJ/3xeo8iClIQTYcgd2AeHt8n6SdujWc2n/zlBy3hBO/weZCpI6R7XbfQ+ffoMIZDdooDlMlmoEFUvHp99RXBuEu7HjD/QdOdldHWrBpf0TtohZlE2SAke4cR/LEKUoSRESTA3K6qVXMqKrRsffkx5nrrZb0eAKKfe4mfoHJ1nree7Al6LmeFxTscIvQ9m0d9QsxvZUM2Ujv5RBiASvVWY6XRyiIW1eylgvUVHrfbczPSkMz8rTgL8cijECTwj0MgP0Efbbzis/Ic=",id);
                    var fzczihFqbzoarv_query;
                    fzczihFqbzoarv_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS8$TOPOLOGYS8$entitiesA1A2C0M5Sb$derivedFromC0M6R0A1M2R1S13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FTS7bWD5x5ZttYq_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$tpcofTVvb5WKR7R8R9RaS7$isStartFRbCeA1S11.9$Fe0jDPtOQwMe2qf_1opExtrudeReS8$CAP_EDGER7R8R9RaRbCeA1S11.7$F3l9tPrq4V0dG6F_2imprintReS7$IMPRINTD1R7C9S4$FACER9RaRbR1cReR1d",id);
                    var kZGINDaAefmnXQ_query;
                    kZGINDaAefmnXQ_query=qCompressed(1.0,"&248$eJxlkM1ymzAUhV9GXbaDiAGzlEG4SmIgVxpn3A0jLDlRGxss5CTO01eYNkmnO+n+fOfc82URobuTtudVxHGIlBnkvjUPJ+lMd8ilkwSvwv874txrPkeiqqvbarnxT31wxhk9kJCEWeBpLVLammetCtvtfSWGYGQB5vgKVcCWrCS3TU5rWua0zDY8RZ01D+YgnwaCLwg5Uc+j2kIi+v7hM0TzJfUaj2ZwnT3/8ZMBJYJVpW90vbYXq0wtQsQU8br4W4wKwZP2Po9eox/ObY4NfjFWV71XP44xXEAK8Rsqsu8NLQUTG67R8Eu77eNkgCm+RWt2Lfg1pW/puoAE5pCC5AkyA3fSugLaTE+KKSp08DOvXXX3stLhcdfgrqevzp6UhotnUjfjMX8pH6sJKq6eUlfb42wdqGVcNKHZ99YcnF9MEFvVwEqR4ylwmH0OGSKIpxQ/uKBAww5w4P27ftvtxPq5je5v3idw7I0DnvsxnH7aw9uxovKvGJIs9eEXJKP/9n4DkeS5fg==",id);
                    var jdxkLAZDCSOGFU_query;
                    jdxkLAZDCSOGFU_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FTS7bWD5x5ZttYq_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$VIJTSJEEz9VFC0M5R4R5R6R7R8RaRbRcRdSc$tpcofTVvb5WKR4C6S4$BODYR6R7R8CbA1S11.9$Fe0jDPtOQwMe2qf_1opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 11" }
                    extrude(context, id + "FQAeyz3jQ1nYvhE_2", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([HYZJnrTKNPSgTg_query, fzczihFqbzoarv_query, kZGINDaAefmnXQ_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(8 * millimeter), 'expression' : "8 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([jdxkLAZDCSOGFU_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FQAeyz3jQ1nYvhE_2(id));
        features.F1SsKAAuBHv8BFj_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var XfeWavFghPcFyQ_query;
                    XfeWavFghPcFyQ_query=qCompressed(1.0,"&2f7$eJx9Ul1zqjAQ/TO5jzoGBOQRISj2ipjEr74wkaQaa0FjrOKvb9CZzu3ttG/Z3bNnz57Nn74Dpmeh6rFD1oALJd8Fj1X1Flhhx+SgBbg8sbe13JyZllUZMc0COLa+V2h9EATaYIKTQZIGf/MIZSiNUBquiA8qJTeyZPtTAO/EDIhSS103XX0G0GdAugBFA2TUbOVJV+qR7IEQo4Amk9QUqoNQ95EJ71sg4QEkELZdEFPirReRc3WetV4dc3iRSkwOZvqxWfFOxAF5QjQc5iilCV0RAU6vQhfbh4CEkwLMkxElI4Ru/jzGTugZRXEQIuzhHvbD4jHNB7Ho7KJMT6aXsbCOLzmsDuiq1ZkLXJj1yAJlNG8azb4uho1p2MI27gZu4wB2sPuVsiVAbO99naljd97hAzfOLVxgjgUp2hCMx5CcbZbsyqvd+cqAIfsEtmABLq/T/VLbg3nFZ78jZ0ase93X8W22/B1pke5luXIWsjcc/IgEm026VhEqXzw+/xk1HDH+RCZHLyM7g4DdBkI8IE9EM6XpP55Ac9ZpIOqbvZvCcvW+RY0pzX8Isru7//nYsry2Z66zrqq9YGV16D8epscHSUoRJiikH9Wh7SQ=",id);
                    annotation { "Feature Name" : "Chamfer 4" }
                    chamfer(context, id + "F1SsKAAuBHv8BFj_2", { "entities" : qUnion([XfeWavFghPcFyQ_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.F1SsKAAuBHv8BFj_2(id));
        features.FXnmVGJFMMv5bfj_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFXnmVGJFMMv5bfj_2 = { "OuadkIAKEskp" : [-0.008300000000000002, 0.015000000000000067], "BUtxR8H1Avyz" : [0.008299999999999978, 0.01500000000000008], "sJv1KbnKynfv" : [0.008299999999999972, -0.015000000000000072], "Yo05ZGJ0tj6D" : [-0.00830000000000003, -0.015000000000000078] };
                    {
                    }
                    var KvqFahsELFqkwF_query;
                    KvqFahsELFqkwF_query=qCompressed(1.0,"&221$eJx9kcFygjAQhl9me6xjABGPCAGpBTVBqycmmFSjFDTEKj59RWd66dTj7n7777+7L8MezE5CNbFNkQFc1uwrl5sT07IqfaaZi2LjbyVtDoIiEyYkCqPEfc98PMWJjxNvRQdQKbmRJStq1/a6cY8yEKWWumm7hgzwb0AtwH6IaQ5bWetKPZIOeAS7aTRJboXqINR9ZMSHBkTcRRShjg2BWQz0VB2tRZeHdpAZZ6nE5HCbfmzXuQtxoGOceqMMJ2mUrqiAei/0evswEHG67iCIY0RPJot25cXstnaJRXrEJn3iEEZysiYt93pb9ryfFUtthouKz5+Cc0HW9qVogut8+RQ0qHVernof0hmF/4Gw2SS58nH52eeLf6HRG+NjOjn2p3RHLM++XTZwPdxytA+yppopHRDHyx8HHEAwc0VzNXczVK6+tzgzqgO+aHXiguTtC9xp1ir8AEIWraA=",id);
                    annotation { "Feature Name" : "Sketch 11" }
                    var sketch = newSketch(context, id + "FXnmVGJFMMv5bfj_2", { "sketchPlane" : qUnion([KvqFahsELFqkwF_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skPoint(sketch, "OuadkIAKEskp", { "construction" : false, "index" : "1" });
                    skPoint(sketch, "BUtxR8H1Avyz", { "construction" : false, "index" : "2" });
                    skPoint(sketch, "sJv1KbnKynfv", { "construction" : false, "index" : "3" });
                    skPoint(sketch, "Yo05ZGJ0tj6D", { "construction" : false, "index" : "4" });
                    {
                        var rURDdAdyWfYUMK_query;
                        rURDdAdyWfYUMK_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F3l9tPrq4V0dG6F_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$wkQlXt3GVodU0R4R5R6R7S7$isStartFR8CbA1S11.9$FQAeyz3jQ1nYvhE_2opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "OuadkIAKEskp.positionSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "1", "name" : "", "localFirst" : "OuadkIAKEskp", "externalSecond" : qUnion([rURDdAdyWfYUMK_query]) });
                    }
                    {
                        var oQUIVdimgukvhi_query;
                        oQUIVdimgukvhi_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F3l9tPrq4V0dG6F_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$PiQb3RTlRdxO0R4R5R6R7S7$isStartFR8CbA1S11.9$FQAeyz3jQ1nYvhE_2opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "BUtxR8H1Avyz.positionSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "2", "name" : "", "localFirst" : "BUtxR8H1Avyz", "externalSecond" : qUnion([oQUIVdimgukvhi_query]) });
                    }
                    {
                        var soWwlLXVBvkhfo_query;
                        soWwlLXVBvkhfo_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F3l9tPrq4V0dG6F_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$91QqDx39MNLW0R4R5R6R7S7$isStartFR8CbA1S11.9$FQAeyz3jQ1nYvhE_2opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "sJv1KbnKynfv.positionSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "3", "name" : "", "localFirst" : "sJv1KbnKynfv", "externalSecond" : qUnion([soWwlLXVBvkhfo_query]) });
                    }
                    {
                        var kbvWMqfuzBcKUG_query;
                        kbvWMqfuzBcKUG_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F3l9tPrq4V0dG6F_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$TIaB4ZY0B0V60R4R5R6R7S7$isStartFR8CbA1S11.9$FQAeyz3jQ1nYvhE_2opExtrudeRbS8$CAP_EDGE",id);
                        skConstraint(sketch, "Yo05ZGJ0tj6D.positionSnap0", { "constraintType" : ConstraintType.CONCENTRIC, "index" : "4", "name" : "", "localFirst" : "Yo05ZGJ0tj6D", "externalSecond" : qUnion([kbvWMqfuzBcKUG_query]) });
                    }
                    skSetInitialGuess(sketch, initialGuessFXnmVGJFMMv5bfj_2);
                    skSolve(sketch);
                }
            };
        try(features.FXnmVGJFMMv5bfj_2(id));
        features.F6UpOSZFyDC2Dku_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var lRAugVVtitnVjE_query;
                    lRAugVVtitnVjE_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$OuadkIAKEskp",id);
                    var SLOrMdBjigJoaV_query;
                    SLOrMdBjigJoaV_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$BUtxR8H1Avyz",id);
                    var vyTyDnQfBSlZnu_query;
                    vyTyDnQfBSlZnu_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$sJv1KbnKynfv",id);
                    var ErenHAYQKXlYcw_query;
                    ErenHAYQKXlYcw_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$Yo05ZGJ0tj6D",id);
                    var slGnCPkzDgBPUC_query;
                    slGnCPkzDgBPUC_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FTS7bWD5x5ZttYq_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$VIJTSJEEz9VFC0M5R4R5R6R7R8RaRbRcRdSc$tpcofTVvb5WKR4C6S4$BODYR6R7R8CbA1S11.9$Fe0jDPtOQwMe2qf_1opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "#featureName" }
                    hole(context, id + "F6UpOSZFyDC2Dku_2", { "isV2" : true, "holeVersion" : HoleVersion.V3, "initEntities" : qUnion([]), "featureName" : "Ø #holeDiameterV3 | ⌴Ø #cBoreDiameterV3 ↧ #cBoreDepthV3", "threadStandard" : ThreadStandard.UNSET, "hasClearance" : false, "locationSignatures" : { 'value' : try([{ "direction" : [0.0, 0.0, -1.0], "origin" : [-0.008300000000000002 * meter, 0.015000000000000067 * meter, 0.01171 * meter] }, { "direction" : [0.0, 0.0, -1.0], "origin" : [0.008299999999999978 * meter, 0.01500000000000008 * meter, 0.01171 * meter] }, { "direction" : [0.0, 0.0, -1.0], "origin" : [0.008299999999999972 * meter, -0.015000000000000072 * meter, 0.01171 * meter] }, { "direction" : [0.0, 0.0, -1.0], "origin" : [-0.00830000000000003 * meter, -0.015000000000000078 * meter, 0.01171 * meter] }]), 'expression' : "[{\"direction\" : [0.0, 0.0, -1.0], \"origin\" : [-0.008300000000000002 meter, 0.015000000000000067 meter, 0.01171 meter]}, {\"direction\" : [0.0, 0.0, -1.0], \"origin\" : [0.008299999999999978 meter, 0.01500000000000008 meter, 0.01171 meter]}, {\"direction\" : [0.0, 0.0, -1.0], \"origin\" : [0.008299999999999972 meter, -0.015000000000000072 meter, 0.01171 meter]}, {\"direction\" : [0.0, 0.0, -1.0], \"origin\" : [-0.00830000000000003 meter, -0.015000000000000078 meter, 0.01171 meter]}]" }.value, "unitsSystem" : UnitsSystem.METRIC, "styleV2" : HoleStyle.C_BORE, "style" : HoleStyle.C_BORE, "locations" : qUnion([lRAugVVtitnVjE_query, SLOrMdBjigJoaV_query, vyTyDnQfBSlZnu_query, ErenHAYQKXlYcw_query]), "scope" : qUnion([slGnCPkzDgBPUC_query]), "ansiHoleTableEx" : lookupTablePath({ "size" : "1/4 (0.25)", "holeType" : "Drilled" }), "ansiHoleTable" : lookupTablePath({ "size" : "1/4 (0.25)", "holeType" : "Drilled" }), "isoHoleTableEx" : lookupTablePath({ "fit" : "Close", "holeType" : "Tapped", "pitch" : "0.35 mm (Coarse)", "size" : "M1.6", "type" : "Straight tap" }), "isoHoleTable" : lookupTablePath({ "fit" : "Close", "size" : "M3", "holeType" : "Clearance" }), "showThreadClassV2" : false, "ansiThreadClassV2" : lookupTablePath({ "class" : "2B" }), "isoThreadClassV2" : lookupTablePath({ "class" : "6H" }), "showTappedDepth" : false, "holeDiameterV3" : { 'value' : try(3.1 * millimeter), 'expression' : "3.1 mm" }.value, "tapDrillDiameterV3" : { 'value' : try(1.25 * millimeter), 'expression' : "1.25 mm" }.value, "holeDiameterV2" : 3.1 * millimeter, "holeDiameterV2Precision" : PrecisionType.DEFAULT, "holeDiameterV2ToleranceType" : ToleranceTypeExtended.NONE, "holeDiameterV2ToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterV2ToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterV2ToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDiameterV2ToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterV2ToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDiameterV2FitToleranceTable" : lookupTablePath({ "fit" : "User defined", "standard" : "ISO", "shaftClass" : "None", "holeClass" : "A9" }), "holeDiameterV2holeClassToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterV2holeClassToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "tapDrillDiameterV2" : { 'value' : try(1.25 * millimeter), 'expression' : "1.25 mm" }.value, "tapDrillDiameterV2Precision" : PrecisionType.DEFAULT, "tapDrillDiameterV2ToleranceType" : ToleranceType.NONE, "tapDrillDiameterV2ToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tapDrillDiameterV2ToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tapDrillDiameterV2ToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "tapDrillDiameterV2ToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tapDrillDiameterV2ToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "startStyle" : HoleStartStyle.PART, "startBoundEntity" : qUnion([]), "endStyleV2" : HoleEndStyleV2.UP_TO_NEXT, "endStyle" : HoleEndStyle.UP_TO_NEXT, "oppositeDirection" : false, "endBoundEntity" : qUnion([]), "offset" : false, "offsetDistance" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeOffsetDirection" : false, "standardTappedOrClearance" : lookupTablePath({ "standard" : "Custom" }), "standardBlindInLast" : lookupTablePath({ "standard" : "Custom" }), "showThreadClass" : false, "ansiThreadClass" : lookupTablePath({ "class" : "2B" }), "isoThreadClass" : lookupTablePath({ "class" : "6H" }), "holeDiameter" : 3.1 * millimeter, "holeDiameterPrecision" : PrecisionType.DEFAULT, "holeDiameterToleranceType" : ToleranceTypeExtended.NONE, "holeDiameterToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDiameterToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDiameterFitToleranceTable" : lookupTablePath({ "fit" : "User defined", "standard" : "ISO", "shaftClass" : "None", "holeClass" : "A9" }), "holeDiameterholeClassToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDiameterholeClassToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cBoreDiameterV3" : { 'value' : try(6.5 * millimeter), 'expression' : "6.5 mm" }.value, "cBoreDepthV3" : { 'value' : try(3 * millimeter), 'expression' : "3 mm" }.value, "cBoreDiameter" : 6.5 * millimeter, "cBoreDiameterPrecision" : PrecisionType.DEFAULT, "cBoreDiameterToleranceType" : ToleranceType.NONE, "cBoreDiameterToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cBoreDiameterToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cBoreDiameterToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cBoreDiameterToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cBoreDiameterToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cBoreDepth" : 3.0 * millimeter, "cBoreDepthPrecision" : PrecisionType.DEFAULT, "cBoreDepthToleranceType" : ToleranceType.NONE, "cBoreDepthToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cBoreDepthToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cBoreDepthToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cBoreDepthToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cBoreDepthToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cSinkDiameterV3" : { 'value' : try(6.72 * millimeter), 'expression' : "6.72 mm" }.value, "cSinkAngleV3" : { 'value' : try(90 * degree), 'expression' : "90 degree" }.value, "cSinkDiameter" : 6.72 * millimeter, "cSinkDiameterPrecision" : PrecisionType.DEFAULT, "cSinkDiameterToleranceType" : ToleranceType.NONE, "cSinkDiameterToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cSinkDiameterToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cSinkDiameterToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cSinkDiameterToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "cSinkDiameterToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "cSinkAngle" : { 'value' : try(90 * degree), 'expression' : "90 degree" }.value, "cSinkAnglePrecision" : PrecisionType.DEFAULT, "cSinkAngleToleranceType" : ToleranceType.NONE, "cSinkAngleToleranceBoundSymmetrical" : { 'value' : try(1 * degree), 'expression' : "1 deg" }.value, "cSinkAngleToleranceBoundDeviationUpper" : { 'value' : try(1 * degree), 'expression' : "1 deg" }.value, "cSinkAngleToleranceBoundDeviationLower" : { 'value' : try(-1 * degree), 'expression' : "-1 deg" }.value, "cSinkAngleToleranceBoundLimitsUpper" : { 'value' : try(1 * degree), 'expression' : "1 deg" }.value, "cSinkAngleToleranceBoundLimitsLower" : { 'value' : try(-1 * degree), 'expression' : "-1 deg" }.value, "tapDrillDiameter" : 1.25 * millimeter, "tapDrillDiameterPrecision" : PrecisionType.DEFAULT, "tapDrillDiameterToleranceType" : ToleranceType.NONE, "tapDrillDiameterToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tapDrillDiameterToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tapDrillDiameterToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "tapDrillDiameterToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tapDrillDiameterToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "majorDiameter" : { 'value' : try(1.6 * millimeter), 'expression' : "1.6 mm" }.value, "isMultiple" : true, "holeDepthMultiple" : "Multiple", "holeDepthMultiplePrecision" : PrecisionType.DEFAULT, "holeDepthMultipleToleranceType" : ToleranceType.NONE, "holeDepthMultipleToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthMultipleToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthMultipleToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDepthMultipleToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthMultipleToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDepthComputedV3" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "holeDepthComputed" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "holeDepthComputedPrecision" : PrecisionType.DEFAULT, "holeDepthComputedToleranceType" : ToleranceType.NONE, "holeDepthComputedToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthComputedToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthComputedToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDepthComputedToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthComputedToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDepthV3" : { 'value' : try(10 * millimeter), 'expression' : "10 mm" }.value, "holeDepth" : { 'value' : try(10 * millimeter), 'expression' : "10 mm" }.value, "holeDepthPrecision" : PrecisionType.DEFAULT, "holeDepthToleranceType" : ToleranceType.NONE, "holeDepthToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "holeDepthToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "holeDepthToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "tipAngleStyle" : TipAngleStyle.DEGREE118, "tipAngleV3" : { 'value' : try(118 * degree), 'expression' : "118 deg" }.value, "tipAngle" : { 'value' : try(118 * degree), 'expression' : "118 deg" }.value, "tipAnglePrecision" : PrecisionType.DEFAULT, "tipAngleToleranceType" : ToleranceType.NONE, "tipAngleToleranceBoundSymmetrical" : { 'value' : try(1 * degree), 'expression' : "1 deg" }.value, "tipAngleToleranceBoundDeviationUpper" : { 'value' : try(1 * degree), 'expression' : "1 deg" }.value, "tipAngleToleranceBoundDeviationLower" : { 'value' : try(-1 * degree), 'expression' : "-1 deg" }.value, "tipAngleToleranceBoundLimitsUpper" : { 'value' : try(1 * degree), 'expression' : "1 deg" }.value, "tipAngleToleranceBoundLimitsLower" : { 'value' : try(-1 * degree), 'expression' : "-1 deg" }.value, "isTappedThrough" : true, "tappedDepthV3" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "tappedDepth" : { 'value' : try(12 * millimeter), 'expression' : "12 mm" }.value, "tappedDepthPrecision" : PrecisionType.DEFAULT, "tappedDepthToleranceType" : ToleranceType.NONE, "tappedDepthToleranceBoundSymmetrical" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tappedDepthToleranceBoundDeviationUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tappedDepthToleranceBoundDeviationLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "tappedDepthToleranceBoundLimitsUpper" : { 'value' : try(0.1 * millimeter), 'expression' : "0.1 mm" }.value, "tappedDepthToleranceBoundLimitsLower" : { 'value' : try(-0.1 * millimeter), 'expression' : "-0.1 mm" }.value, "tappedAngle" : { 'value' : try(1.789911 * degree), 'expression' : "1.789911 deg" }.value, "tapClearance" : { 'value' : try(18.5), 'expression' : "18.5" }.value, "toleranceMatching" : { 'value' : try({ "cBoreDepth" : "cBoreDepthV3", "cBoreDiameter" : "cBoreDiameterV3", "cSinkAngle" : "cSinkAngleV3", "cSinkDiameter" : "cSinkDiameterV3", "holeDepth" : "holeDepthV3", "holeDepthComputed" : "holeDepthComputedV3", "holeDiameter" : "holeDiameterV2", "holeDiameterV2" : "holeDiameterV3", "tapDrillDiameter" : "tapDrillDiameterV2", "tapDrillDiameterV2" : "tapDrillDiameterV3", "tappedDepth" : "tappedDepthV3", "tipAngle" : "tipAngleV3" }), 'expression' : "{\"cBoreDepth\" : \"cBoreDepthV3\", \"cBoreDiameter\" : \"cBoreDiameterV3\", \"cSinkAngle\" : \"cSinkAngleV3\", \"cSinkDiameter\" : \"cSinkDiameterV3\", \"holeDepth\" : \"holeDepthV3\", \"holeDepthComputed\" : \"holeDepthComputedV3\", \"holeDiameter\" : \"holeDiameterV2\", \"holeDiameterV2\" : \"holeDiameterV3\", \"tapDrillDiameter\" : \"tapDrillDiameterV2\", \"tapDrillDiameterV2\" : \"tapDrillDiameterV3\", \"tappedDepth\" : \"tappedDepthV3\", \"tipAngle\" : \"tipAngleV3\"}" }.value, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.F6UpOSZFyDC2Dku_2(id));
        features.F23XFSE8cKHVWlh_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var qCBjScViVgCpvS_query;
                    qCBjScViVgCpvS_query=qCompressed(1.0,"&375$eJx9U9uSojAU/Jnso5YBQX1ECMrMAJqgo/tiBRIVL+CEeMGv3wTd2ZramnlMTp/T3SedX0MLTM9c1KFFUsC4yC+c+aI8OobbCW0CDcDyih7TfHOmMi8Lj0rqwND4v5LUJ06gCWIcjILIeVt5aIIiD0XukgxAKfJNXtBD5dhqsEUo4IXMZa27hhSgzwPpAuSNkFKzzStZisdlH7gYOUkQR6pQnrhoKAM2NEDAHEggbNvANw8DOREf3XmHjWx/ZVxzweOTYv/QFptBDJBXlLjjFYqSIFkSDqo9l9n2ISBgJGtDEIaQnE0a7Iqb2dFysYVt3MN9PMApzjDDXOFasAuu++lhIc3RvGSzH4EzjjP7dqj9+2zxI9Ag3etiab3n/fHoOyDYbKJUeKhY99j8W9D4hbJXEn/0JmSHLbenNus7LtI40gN5RSQV0scDN3sscAD8qcPru7mbwmJ52aKVUZ7QTYozU+L1EziTlZ6gk4GhTgE2iAXi9whhYoPyWnBRObAR9Ch3nifNboM5wglaPHT+JW1x4C+K43z04ofhxUrXu5Xx6WA4kzfcH0PnUt8VlQoXWiQIfw3X09ow9pZfR9vtlsGAb89OMfnt155rePuz9jQuD9qQBbxZGKp+DHXA1jTjET3qiGRpKbhbH/JC/YjnXk2oWgZgHL+hZgn/Vt7wtYxM07WVxuqcSkEzqb9RQsWGy6ppDSKlnSA3+QPO5RQN",id);
                    var rmwgVgCOFAFhna_query;
                    rmwgVgCOFAFhna_query=qCompressed(1.0,"&375$eJx9U02TojAU/DPZo5YBQT0iBGUcQBN0dC9WIFHxAzSEUebXb6LubE1tzRyT1+9190vn19ACs5qLJrRIChgX+TtnvihPjuF2QptAA7C8oqc039ZU5mXhUUkdGBr/V5LmzAk0QYyDURA5r2sPTVHkochdkQEoRb7NC3qsHFsNtggFvJC5bHTXkAL0eSBdgLwRUmp2eSVL8bjsAxcjJwniSBXKMxd3yoANDRAwBxII2zbwzeNATsWlu+iwke2vjWsueHxW7Bdt8T6IATJBiTteoygJkhXhoDpwme0eAgJGsjYEYQhJbdJgX9zMjpaLLWzjHu7jAU5xhhnmCteCXXA9zI5LaY4WJZv/CJxznNm3Y+N/zJc/Ag3SvS5X1lveH4++A4LtNkqFh4pNjy2+BY1fKJuQ+NKbkj223J7arO+4SONID+QVkVRIHw/c7LHAAfBnDm8+zP0MFqv3HVob5RndpKiZEq+fwJmu9QSdDAx1CrBBLBC/RQgTG5TXgovKgXdBj3LnedLsNlggnKDlQ+df0hYH/rI4LUYvfhi+W+lmvzY+HcQ1ZYfAmaDqcFZUKlxomSD8NVxPa8PYW30dbbdbBgO+PT/H5LffeK7hHWrtaVwetSELePMwVP0Y6oBtaMYjetIRydJScLc55oX6Ec+9mlC1DMA4fkX3Jfxb+Z2vZWSarq00VnUqBc2k/kYJFVsuq3trECntBLnJH/PLFDk=",id);
                    var CDbJYAaRMRjScf_query;
                    CDbJYAaRMRjScf_query=qCompressed(1.0,"&375$eJx9U9uSojAU/Jnso5YBQX1ECIoOoAk6ui9WIFHxAhrihfn6TdSdramtmcfk9DndfdL51bfA9MJFHVokBYyL/MqZL8qjY7it0CbQACyv6DHNNxcq87LwqKQODI3/K0l94gSaIMbBIIict5WHJijyUOQuSQ+UIt/kBT1Ujq0GW4QCXshc1rqrTwH6PJA2QN4AKTXbvJKleF52gYuRkwRxpArliYsHZcD6BgiYAwmETRv45qEnJ+LcnrfYwPZXxi0XPD4p9rO2+BjEABmjxB2uUJQEyZJwUO25zLZPAQEjWROCMITkYtJgV9zNlpaLLWzjDu7iHk5xhhnmCteAbXDbTw8LaQ7mJZv9CJxxnNn3Q+1/zBY/Ag3Svi2W1nveHQ6+A4LNJkqFh4p1h82/BQ1HlI1JfO5MyA5bbkdt1ndcpHGkA/KKSCqkj3tu9lxgD/hTh9cf5m4Ki+V1i1ZGeUJ3KS5MiddP4ExWeoJOBoY6BdggFojfI4SJDcpbwUXlwIegZ7n1Oml2G8wRTtDiqfMvaYMDf1Ec54ORH4ZXK13vVsang2p0heO0GNfF+qqoVLjQIkH4a7he1vqxt/w62m42DAZ8e3aKyW+/9lzD21+0p2F50IYs4M3CUPVjqAO2phmP6FFHJEtLwd36kBfqR7z2akLV0gPD+A09lvBv5Q++hpFpuqbSWF1SKWgm9TdKqNhwWT1ag0hpJ8hN/gAbDRRq",id);
                    var IqCWbGwKABEpAV_query;
                    IqCWbGwKABEpAV_query=qCompressed(1.0,"&375$eJx9U9FyojAU/Zm7jzoGBOsjQkDaBTRBq31xAkktVsGGWEu/fhPtdqez0z4m99x7zrk5+TVxYH4SskscWgAXsnoVPJTNwbP8QeJSZAGvWnYoqu2JqaqpA6aYhxLr/0reHQVFNmQkjuLU+70J8AynAU79NR1DI6ttVbN967l6sEMZiFpVqjNdEwb480CHgIMIazVPVasaeb28AZ9gL4+zVBeao5AXyphPLIi5hyhCfRdCez9WM/kyXA545IYb61xJkR01+4uxeBnEgd7h3J9ucJrH+ZoKaJ+FKp+uAmJOyz6CJEH0ZLN4V7/ZAyOXOMQlI3JDxqQgJeFEaFwPDeH8PN+vlB0tG774EbgQpHTf9l34vlj9CLTo8LxaO/fVzTT6DgjbbVrIANePI778FjS9ZfyOZi+jGd0Rxx/pzYaejw2OjqBqqWJShWTsl9cFjiGce6J7t3dzVK9fn/DGao74TckT1+LNE3izjZlgkkGQSQGxqAPZfYoJdaE510K2HroIupYHHyfD7sISkxyvrjr/kvYEhKv6sIxuwyR5dYrH3cb6dLBuBs5DdDtQOzfQVDpceJVj8jVcH9YmWbD+Otrt9ywOobs4ZvQh7ALfCp5PxtO02RtDDgSLJNH9BJmAPbJSpOxgIlIWjRR+t69q/SM+9moj3TKGafYbX5bwb+UXvp5VGrq+1tieCiVZqcw3ypncCtVeWuNUa6fYz/8AWoATfQ==",id);
                    var SkVERicwoOXhTi_query;
                    SkVERicwoOXhTi_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS5$OWNERS6$ownersA1C0M5R1A1M2R0A1C0M5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$sJv1KbnKynfvR2S13$EXTERNAL_DEPENDENCYR5C7S4$BODYR7R8R9CcA1S11.6.-17$F6UpOSZFyDC2Dku_2opHoleRcS5$DUMMYR5C7S4$EDGER7R8R9R17Sb$profileNameSb$beforeShaftRcSc$HOLE_PROFILER5R1dR7R8R9CcA1S-16.-17.13$subtractFromTargetsRcS4$COPY",id);
                    var jlTsytsTOlGqOq_query;
                    jlTsytsTOlGqOq_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS5$OWNERS6$ownersA1C0M5R1A1M2R0A1C0M5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$BUtxR8H1AvyzR2S13$EXTERNAL_DEPENDENCYR5C7S4$BODYR7R8R9CcA1S11.6.-17$F6UpOSZFyDC2Dku_2opHoleRcS5$DUMMYR5C7S4$EDGER7R8R9R17Sb$profileNameSb$beforeShaftRcSc$HOLE_PROFILER5R1dR7R8R9CcA1S-16.-17.13$subtractFromTargetsRcS4$COPY",id);
                    var vOicyvAUkIQjee_query;
                    vOicyvAUkIQjee_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS5$OWNERS6$ownersA1C0M5R1A1M2R0A1C0M5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$OuadkIAKEskpR2S13$EXTERNAL_DEPENDENCYR5C7S4$BODYR7R8R9CcA1S11.6.-17$F6UpOSZFyDC2Dku_2opHoleRcS5$DUMMYR5C7S4$EDGER7R8R9R17Sb$profileNameSb$beforeShaftRcSc$HOLE_PROFILER5R1dR7R8R9CcA1S-16.-17.13$subtractFromTargetsRcS4$COPY",id);
                    var merKRAUDDabrOZ_query;
                    merKRAUDDabrOZ_query=qCompressed(1.0,"%B5$QueryM5Sb$derivedFromC0M6S12$disambiguationDataA1M2S12$disambiguationTypeS5$OWNERS6$ownersA1C0M5R1A1M2R0A1C0M5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FXnmVGJFMMv5bfj_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$Yo05ZGJ0tj6DR2S13$EXTERNAL_DEPENDENCYR5C7S4$BODYR7R8R9CcA1S11.6.-17$F6UpOSZFyDC2Dku_2opHoleRcS5$DUMMYR5C7S4$FACES8$faceNameS5$shaftR7R8R9R17RcS9$HOLE_FACER5R1dR7R8R9CcA1S-16.-17.13$subtractFromTargetsRcS4$COPY",id);
                    annotation { "Feature Name" : "Chamfer 5" }
                    chamfer(context, id + "F23XFSE8cKHVWlh_2", { "entities" : qUnion([qCBjScViVgCpvS_query, rmwgVgCOFAFhna_query, CDbJYAaRMRjScf_query, IqCWbGwKABEpAV_query, SkVERicwoOXhTi_query, jlTsytsTOlGqOq_query, vOicyvAUkIQjee_query, merKRAUDDabrOZ_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.F23XFSE8cKHVWlh_2(id));
        features.Frh5nCDKm98EIw9_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var CWnneNKvJntXqe_query;
                    CWnneNKvJntXqe_query=qCompressed(1.0,"&30d$eJx9UsuWojAQ/ZnMUo8BAV0iBGRUwAQfzIYDJGpsGxDig/76Cdrjoud07yq37q26VZVfEw0sL6xuFzrJAGU1vzLq1OW7NZAIVADlTfqe8f0lFbws7FSkJlwo/2eitmIEqiDAnuv55jyxUYh8G/lWTMagrPmeF+mpMXVZWCMpYIXgou1UkxSg14MMAbJdJL0ceCPK+gmOgIWRGXmBLxNlxepHS49OFOBRExII+zpw1NNYhPV5uB5QV3cS5cZrFlSy+7kb8FGIAjJDkTVNkB95UUwYaN6YyA9PAx4leR+CxQKSi5p6x+KuDjq7WMM6NvAIj3GGc0wxk7weHILb2/K0Faq7LunqR+KK4Vy/n1rnY7X9kaiQ4W0baxs+mrrfEcF+72e1jYqdQdffkqa/UzojwdkIyRFrliE365gW6njEALwhIq1FhMdW/lzgGDhLk7Uf6nEJi/h6QIlSVugu6guV5rsTmGHyqAC7H4AVCUVBGMwDN5bh456cNSZ8OPrkYBUPP5GXx38Neww4ETGyja3dtT9CxOcEvtyLKi930fqaaZuZlEL2RatA4LDB0Q5FsLwtmHLedWL5r8gGhdHT5xdZTxn0DTlmVpYnlhZlNXkGUqYBEs696C+MZ/T+",id);
                    var jtrDhjGlSWYgfx_query;
                    jtrDhjGlSWYgfx_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA2C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FTS7bWD5x5ZttYq_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc$VIJTSJEEz9VFC0M5R4R5R6R7R8RaRbRcRdSc$tpcofTVvb5WKR4C6S4$BODYR6R7R8CbA1S11.9$Fe0jDPtOQwMe2qf_1opExtrudeRbSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 12" }
                    extrude(context, id + "Frh5nCDKm98EIw9_2", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.REMOVE, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([CWnneNKvJntXqe_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.THROUGH_ALL, "oppositeDirection" : true, "depth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([jtrDhjGlSWYgfx_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.Frh5nCDKm98EIw9_2(id));
        features.FPLrsaurOdH9jAG_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var JMbBdfUTBdnNCn_query;
                    JMbBdfUTBdnNCn_query=qCompressed(1.0,"&304$eJx9ktuSojAQhl8me6llwkkuEYKyrqgdPO0NFUhGcRQwxlHn6Re0dqp2tmbu0um///66kx8DC80vUt0nFsuQkKp4kyJU1dEjfm9iM0yQKM78mBXbC9dFVQZccw9PyP+Z5F5Lhg00hWgYxd6vNKAzGgc09jfMRZUqtkXJD2fPbowtxpEsdaHvbdWAI/oRMBPRYEgbml1x1pV6XvaRD9RLomncJKpaqkfLSAwIioSHGcZdG4XGwdUzdTKXPTG0w5RcCyWnddP91I74MBKIjWnij1IaJ1GyYRKdX6XOd0+ASLC8i9FkgtnF4NG+vBm9FhcssMGBPriQQQ4CZKPrYBNdX+eHtTaGy0osvhUuJOT27XAP3xfrb4WEmdf1xloV/dHwKyHabuNMBbR8ccTyS9HoJxdjNj05M7YHy3eazYaeT1sdc1BxZporHYLr588Fuiice/L+buznuNy87WhKqpretLqIBr59Am+Wtg6Pjrj9BUDAANNz/mX4a9iRKEyYk60C62b91npzSvEHna7z6iVZvmXWagy4B5gANgHbgPuAeWOG5Sc3glGodlbpB+Oj26fR1U1Jw8URW9FZ8iD7xNAhTtdp5sqq6iB5WdWD56GpclEUJxQY9ZM/x87wmA==",id);
                    annotation { "Feature Name" : "Chamfer 6" }
                    chamfer(context, id + "FPLrsaurOdH9jAG_2", { "entities" : qUnion([JMbBdfUTBdnNCn_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FPLrsaurOdH9jAG_2(id));
        features.FlH9PP50hmVwo6C_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    const initialGuessFlH9PP50hmVwo6C_2 = { "adaAHa6Iht3D.0" : [-3.0000000000000117E-4, 0.016519615242270667, 0.8660254037844386, 0.4999999999999999, -3.4641016151377806E-4, 3.4641016151377307E-4], "kh2HqlMuupIG.0" : [3.0000000000000084E-4, 0.016519615242270663, 0.8660254037844389, -0.4999999999999998, -3.464101615137802E-4, 3.4641016151377453E-4], "rTzyS5Q0vgLi.0" : [5.999999999999996E-4, 0.015999999999999997, 1.5649110403512034E-16, -1.0, -3.4641016151377643E-4, 3.464101615137695E-4], "JQU8FxeTuYDF.0" : [2.999999999999972E-4, 0.015480384757729337, -0.8660254037844389, -0.4999999999999994, -3.464101615137794E-4, 3.4641016151377616E-4], "DqLSJW9hdmji.0" : [-3.000000000000032E-4, 0.015480384757729337, -0.8660254037844385, 0.5000000000000002, -3.4641016151377627E-4, 3.4641016151377817E-4], "o5xdXlrkFyCP.0" : [-6.000000000000033E-4, 0.016000000000000004, 1.5649110403512034E-16, 1.0, -3.4641016151377643E-4, 3.4641016151377643E-4] };
                    {
                        features.Fb2Qr7M2R1ZcgzO = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "Fb2Qr7M2R1ZcgzO", { "foreignId" : "6a96833b96170f386902aefb" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.Fb2Qr7M2R1ZcgzO(id));
                        features.FD9uG9NTzI89yom = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FD9uG9NTzI89yom", { "foreignId" : "6a96833c96170f386902aefc" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FD9uG9NTzI89yom(id));
                        features.FRFPnW3sicYCMwO = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "FRFPnW3sicYCMwO", { "foreignId" : "6a96833c96170f386902aefd" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.FRFPnW3sicYCMwO(id));
                        features.F2KxIL7nXGN8gKN = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "F2KxIL7nXGN8gKN", { "foreignId" : "6a96833d96170f386902aefe" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.F2KxIL7nXGN8gKN(id));
                        features.F6qyM2aZA4kIrob = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "F6qyM2aZA4kIrob", { "foreignId" : "6a96833e96170f386902aeff" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.F6qyM2aZA4kIrob(id));
                        features.Ft7FcpsgskIf0Ux = function(id)
                            {
                                annotation { 'unused' : true }
                                var features = features;
                                if (true)
                                {
                                    {
                                    }
                                    annotation { "Feature Name" : "In context entity" }
                                    importForeign(context, id + "Ft7FcpsgskIf0Ux", { "foreignId" : "6a96833f96170f386902af00" as ForeignId, "allowFaultyParts" : true, "isInContext" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                                }
                            };
                        try(features.Ft7FcpsgskIf0Ux(id));
                    }
                    var dsYNEHFWgkcipa_query;
                    dsYNEHFWgkcipa_query=qCompressed(1.0,"&83a$eJyNVcm2okgQ/ZnspR6BBHSJiLOAmZQKGw9DInTpAyFV9OsrQatE7Gf1gsMQ0417M4J/+iJYnkh2XUjYAwHJ4jMJhllyUDsLCXUUrnYX2V0o3zHHgyDO3YMX704ujZOvgUtdhVvw7xbrmhLMCcBAk9FEV+bbgWZq+kDTVRv3QJLFu/jL3ecKLAtgF5AvGtNrGdV3gfbnBUOgDUYawxjFOU2y+8cuUJGmWBNDZ7niQ5pk1HJ3A8gxvyQlWYVgEvR5MAkUDoftLhjSZC1EymYzwgTn83uQkbL4Y0lDlVYCk4VpIKvqWUQSklEX9QaCjDwUIILCF4Onlrk5ri2B4UD1ju4qNK7Caqkp284lzoiRIoIDgGeapY63mm5NLBsTkP8k1I/uHU4C7Lc5cM5vi2lwNsck73ZeayAOssKciDgJ+wBv1MLNQ1Us3AKJqszYGSqqVrpiGcQ5pi5j4omsB4YoyGQ7ktCgd5zz4raTpFpBs1NAUEWjYm7LDJXaXKkk4pGAoCL9d6stjlV0YHIyu8aqO7XdcLflnwCZvVdegFp8iFHmrf3ZrtEQL/7xb/GwiuCA9H+c5O+dnpWLsXk5Ot0Odk5NKuv+wMXqTqNz6g4OwSc/FZ4LbZbNpR9yzHw4Ujlx4bBOSgiGcaLE5+EKQz3U+dmWYyl4/o1WiPiP1cKoOCcbQQmC2Uf0snOznb0Nw+XN+AsrYJPJl2LjRP5UxI0OkCBVOJ+f7021eNKW2enxkmRP3K8k7d8f2JkRwUJDI62KYMMTspVhMWOuvDcrfDhDCxQUvGDClW2nhl/R9RuzBNJZjsdq79iTOkcvobTaSvUeofs8HoLXFgFbJxH93ulOhNEpNMc7pPZ0U9SJsBpSiiKVkx+9nTPad/fmd1IKnzEJgCYpguRvoHrayRzHVzhe3qYNUEgU7+rUhIF8uyWwgRBEwGxQvIfA7mNhv5y1D/Rja3ymC7HYX69W7rzQ3xJ8MCx21EX7aOnoUaMBqTaZ0Gu3IASfPSDYk7CpTTOLQMCn4bpqSjxdKj3kuPl1+lCkTovINWh5EMFWnGWYxtwY2eyx+sfEJH9od5+wOmUcgn5tFioB2L8JrzXTqvZk3SgxGGwBq4Zpf5tOkusRcrkq5eDlUzmAcvge+kG8042n/142tvezj1z1TTysbo7rgl8n+hE3B/s3oYWSm/76osP+IbolVYoXXA9W/RqrbPKxOZ9YvwCu1GQY",id);
                    annotation { "Feature Name" : "Sketch 12" }
                    var sketch = newSketch(context, id + "FlH9PP50hmVwo6C_2", { "sketchPlane" : qUnion([dsYNEHFWgkcipa_query]), "disableImprinting" : false, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                    skLineSegment(sketch, "adaAHa6Iht3D.0", { "construction" : false, "index" : "1" });
                    skLineSegment(sketch, "kh2HqlMuupIG.0", { "construction" : false, "index" : "2" });
                    skLineSegment(sketch, "rTzyS5Q0vgLi.0", { "construction" : false, "index" : "3" });
                    skLineSegment(sketch, "JQU8FxeTuYDF.0", { "construction" : false, "index" : "4" });
                    skLineSegment(sketch, "DqLSJW9hdmji.0", { "construction" : false, "index" : "5" });
                    skLineSegment(sketch, "o5xdXlrkFyCP.0", { "construction" : false, "index" : "6" });
                    {
                        var YlvngAPjSqevlO_query;
                        YlvngAPjSqevlO_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$Fb2Qr7M2R1ZcgzOimportOpS9$queryTypeS6$IMPORT",id);
                        var bXPWVmHyIRuHUg_query;
                        bXPWVmHyIRuHUg_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fb2Qr7M2R1ZcgzOimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "adaAHa6Iht3D.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "1", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "adaAHa6Iht3D.0.start", "externalVertex" : qUnion([YlvngAPjSqevlO_query]), "externalVertexEdge" : qUnion([bXPWVmHyIRuHUg_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var RllAUJxdgtsvQF_query;
                        RllAUJxdgtsvQF_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$Fb2Qr7M2R1ZcgzOimportOpS9$queryTypeS6$IMPORT",id);
                        var RsQnAllWrywdrK_query;
                        RsQnAllWrywdrK_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fb2Qr7M2R1ZcgzOimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "adaAHa6Iht3D.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "2", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "adaAHa6Iht3D.0.end", "externalVertex" : qUnion([RllAUJxdgtsvQF_query]), "externalVertexEdge" : qUnion([RsQnAllWrywdrK_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var BMPukXAFoHNYqZ_query;
                        BMPukXAFoHNYqZ_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Fb2Qr7M2R1ZcgzOimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "adaAHa6Iht3D.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "3", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "adaAHa6Iht3D.0", "externalSecond" : qUnion([BMPukXAFoHNYqZ_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var wzlqTbeVUutQof_query;
                        wzlqTbeVUutQof_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FD9uG9NTzI89yomimportOpS9$queryTypeS6$IMPORT",id);
                        var nMVNDmpWLUeCWR_query;
                        nMVNDmpWLUeCWR_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FD9uG9NTzI89yomimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "kh2HqlMuupIG.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "4", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "kh2HqlMuupIG.0.start", "externalVertex" : qUnion([wzlqTbeVUutQof_query]), "externalVertexEdge" : qUnion([nMVNDmpWLUeCWR_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var xgzaCooPFMJkQK_query;
                        xgzaCooPFMJkQK_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FD9uG9NTzI89yomimportOpS9$queryTypeS6$IMPORT",id);
                        var ecWzeEZKHNmsOC_query;
                        ecWzeEZKHNmsOC_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FD9uG9NTzI89yomimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "kh2HqlMuupIG.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "5", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "kh2HqlMuupIG.0.end", "externalVertex" : qUnion([xgzaCooPFMJkQK_query]), "externalVertexEdge" : qUnion([ecWzeEZKHNmsOC_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var nMVZQsQfOFLaJC_query;
                        nMVZQsQfOFLaJC_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FD9uG9NTzI89yomimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "kh2HqlMuupIG.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "6", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "kh2HqlMuupIG.0", "externalSecond" : qUnion([nMVZQsQfOFLaJC_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var VaXpsyRrdxZakT_query;
                        VaXpsyRrdxZakT_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$FRFPnW3sicYCMwOimportOpS9$queryTypeS6$IMPORT",id);
                        var LNGxCGsslEEGoW_query;
                        LNGxCGsslEEGoW_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FRFPnW3sicYCMwOimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "rTzyS5Q0vgLi.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "7", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "rTzyS5Q0vgLi.0.start", "externalVertex" : qUnion([VaXpsyRrdxZakT_query]), "externalVertexEdge" : qUnion([LNGxCGsslEEGoW_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var dQBlWgrvRNXeuI_query;
                        dQBlWgrvRNXeuI_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$FRFPnW3sicYCMwOimportOpS9$queryTypeS6$IMPORT",id);
                        var nAZaThrBHxpOsS_query;
                        nAZaThrBHxpOsS_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FRFPnW3sicYCMwOimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "rTzyS5Q0vgLi.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "8", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "rTzyS5Q0vgLi.0.end", "externalVertex" : qUnion([dQBlWgrvRNXeuI_query]), "externalVertexEdge" : qUnion([nAZaThrBHxpOsS_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var gkzpUXUNMNMTbl_query;
                        gkzpUXUNMNMTbl_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$FRFPnW3sicYCMwOimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "rTzyS5Q0vgLi.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "9", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "rTzyS5Q0vgLi.0", "externalSecond" : qUnion([gkzpUXUNMNMTbl_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var JGmVKyfKjFMucY_query;
                        JGmVKyfKjFMucY_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$F2KxIL7nXGN8gKNimportOpS9$queryTypeS6$IMPORT",id);
                        var iKPiNQMmAMmZhk_query;
                        iKPiNQMmAMmZhk_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F2KxIL7nXGN8gKNimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "JQU8FxeTuYDF.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "10", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "JQU8FxeTuYDF.0.start", "externalVertex" : qUnion([JGmVKyfKjFMucY_query]), "externalVertexEdge" : qUnion([iKPiNQMmAMmZhk_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var RgTHNeJvIjNEDy_query;
                        RgTHNeJvIjNEDy_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$F2KxIL7nXGN8gKNimportOpS9$queryTypeS6$IMPORT",id);
                        var UniFRdGwljIHLN_query;
                        UniFRdGwljIHLN_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F2KxIL7nXGN8gKNimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "JQU8FxeTuYDF.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "11", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "JQU8FxeTuYDF.0.end", "externalVertex" : qUnion([RgTHNeJvIjNEDy_query]), "externalVertexEdge" : qUnion([UniFRdGwljIHLN_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var CSWKytOLaCvrrp_query;
                        CSWKytOLaCvrrp_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F2KxIL7nXGN8gKNimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "JQU8FxeTuYDF.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "12", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "JQU8FxeTuYDF.0", "externalSecond" : qUnion([CSWKytOLaCvrrp_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var OXvZMgIkBHLtXR_query;
                        OXvZMgIkBHLtXR_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$F6qyM2aZA4kIrobimportOpS9$queryTypeS6$IMPORT",id);
                        var iJlYWGzAccacEv_query;
                        iJlYWGzAccacEv_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F6qyM2aZA4kIrobimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "DqLSJW9hdmji.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "13", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "DqLSJW9hdmji.0.start", "externalVertex" : qUnion([OXvZMgIkBHLtXR_query]), "externalVertexEdge" : qUnion([iJlYWGzAccacEv_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var KvEoxPxeeGPXVT_query;
                        KvEoxPxeeGPXVT_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$F6qyM2aZA4kIrobimportOpS9$queryTypeS6$IMPORT",id);
                        var ZPjSDXNjgpTOnX_query;
                        ZPjSDXNjgpTOnX_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F6qyM2aZA4kIrobimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "DqLSJW9hdmji.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "14", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "DqLSJW9hdmji.0.end", "externalVertex" : qUnion([KvEoxPxeeGPXVT_query]), "externalVertexEdge" : qUnion([ZPjSDXNjgpTOnX_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var yVIPgcyjeZswEx_query;
                        yVIPgcyjeZswEx_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$F6qyM2aZA4kIrobimportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "DqLSJW9hdmji.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "15", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "DqLSJW9hdmji.0", "externalSecond" : qUnion([yVIPgcyjeZswEx_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var GSmYEXKupSqtGL_query;
                        GSmYEXKupSqtGL_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD1Sb$operationIdB2$IdA1Sf.8$Ft7FcpsgskIf0UximportOpS9$queryTypeS6$IMPORT",id);
                        var FbcbunedRcsbZk_query;
                        FbcbunedRcsbZk_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Ft7FcpsgskIf0UximportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "o5xdXlrkFyCP.0.start.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "16", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "o5xdXlrkFyCP.0.start", "externalVertex" : qUnion([GSmYEXKupSqtGL_query]), "externalVertexEdge" : qUnion([FbcbunedRcsbZk_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var ddZKrsxWLKBWTQ_query;
                        ddZKrsxWLKBWTQ_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS6$VERTEXSb$historyTypeS8$CREATIONS9$importTagD0Sb$operationIdB2$IdA1Sf.8$Ft7FcpsgskIf0UximportOpS9$queryTypeS6$IMPORT",id);
                        var XYwRtfNxBeAJvj_query;
                        XYwRtfNxBeAJvj_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Ft7FcpsgskIf0UximportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "o5xdXlrkFyCP.0.end.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "17", "name" : "", "projectionType" : SketchProjectionType.USE_END, "localFirst" : "o5xdXlrkFyCP.0.end", "externalVertex" : qUnion([ddZKrsxWLKBWTQ_query]), "externalVertexEdge" : qUnion([XYwRtfNxBeAJvj_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    {
                        var dQoLxYYqrgLcyC_query;
                        dQoLxYYqrgLcyC_query=qCompressed(1.0,"%B5$QueryM5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD2Sb$operationIdB2$IdA1Sf.8$Ft7FcpsgskIf0UximportOpS9$queryTypeS6$IMPORT",id);
                        skConstraint(sketch, "o5xdXlrkFyCP.0.project", { "constraintType" : ConstraintType.PROJECTED, "index" : "18", "name" : "", "projectionType" : SketchProjectionType.USE, "localFirst" : "o5xdXlrkFyCP.0", "externalSecond" : qUnion([dQoLxYYqrgLcyC_query]), "sketchToolType" : SketchToolType.USE });
                    }
                    skSetInitialGuess(sketch, initialGuessFlH9PP50hmVwo6C_2);
                    skSolve(sketch);
                }
            };
        try(features.FlH9PP50hmVwo6C_2(id));
        features.FB39lB6FSJPBygD_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var crbngnsqvxvPeg_query;
                    crbngnsqvxvPeg_query=qCompressed(1.0,"&2b7$eJylkktzgjAUhf9MutQhKKBL5CGxIpikD1dOJBlJFcEIKv31Rew47bSLjt1kknvO+e69M3kYGWBeCVWHBoE64PLAspVcV6yU+c5lJbNhqP9UaF0IMgA0iqNpNF40V7ErZSnFwTZt3dEa2gpwoeRRcF/lWVthV1N9CY8Y8G4P0geeO/aaSCoPZa7qT7yDPZuiaNYIeSFU2xnxkQ4QtyGBsGsCfxsM49jQ0uz5lJvOUj9JJaKCDMH+slUL4oA8etQJlt6MIrogAhw2okzS6wCIk6QLAePMDpiJ0rLnatjAJrbwAA+dpOnU4V0LyKxQclfihFgAhTFGM+p24HVZ3G/PWwqvcII5Fg25A/tgk+rBfhtWVYHGX0xQb1ywh6HxJ4qi7zUx5tpxPZX3Uybzp4F/FrRauP79FHc/JZOXYcqzt3/Mkhtn/rpVG7924l8p2HCs5nP4tuN91z4A5dzTfA==",id);
                    var ZIRmouFYiksikG_query;
                    ZIRmouFYiksikG_query=qCompressed(1.0,"%B5$QueryM5S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA4C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONS9$importTagD41Sb$operationIdB2$IdA1Sf.8$FtoW3hAXXGSeSsLimportOpS9$queryTypeS6$IMPORTC0M5R4R5R6R7R8D37RaRcRdReC0M5R4R5R6R7RaCcA1S11.6$FDCbqaVfOy3VQEA_0wireOpRdSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$vszMJdvPHes80C0M5R4R5R6R7RaR13RdR14R15Sc$SXCxasfC5xaxR4C6S4$BODYR6R7RaCcA1S11.9$FRdr7Yh6RD9qL25_0opExtrudeRdSa$SWEPT_BODY",id);
                    annotation { "Feature Name" : "Extrude 13" }
                    extrude(context, id + "FB39lB6FSJPBygD_2", { "domain" : OperationDomain.MODEL, "bodyType" : ExtendedToolBodyType.SOLID, "operationType" : NewBodyOperationType.ADD, "surfaceOperationType" : NewSurfaceOperationType.NEW, "flatOperationType" : FlatOperationType.REMOVE, "entities" : qUnion([crbngnsqvxvPeg_query]), "surfaceEntities" : qUnion([]), "wallShape" : qUnion([]), "midplane" : false, "thickness1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "flipWall" : false, "thickness2" : { 'value' : try(0 * millimeter), 'expression' : "0 mm" }.value, "thickness" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "endBound" : BoundingType.BLIND, "oppositeDirection" : false, "depth" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "endBoundEntityFace" : qUnion([]), "endBoundEntityBody" : qUnion([]), "endBoundEntityVertex" : qUnion([]), "hasOffset" : false, "offsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "offsetOppositeDirection" : false, "hasExtrudeDirection" : false, "extrudeDirection" : qUnion([]), "startOffset" : false, "startOffsetBound" : StartOffsetType.BLIND, "startOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "startOffsetOppositeDirection" : false, "startOffsetEntity" : qUnion([]), "symmetric" : false, "hasDraft" : false, "draftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "draftPullDirection" : false, "hasSecondDirection" : false, "secondDirectionBound" : BoundingType.BLIND, "secondDirectionOppositeDirection" : true, "secondDirectionDepth" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionBoundEntityFace" : qUnion([]), "secondDirectionBoundEntityBody" : qUnion([]), "secondDirectionBoundEntityVertex" : qUnion([]), "hasSecondDirectionOffset" : false, "secondDirectionOffsetDistance" : { 'value' : try(25 * millimeter), 'expression' : "25 mm" }.value, "secondDirectionOffsetOppositeDirection" : false, "hasSecondDirectionDraft" : false, "secondDirectionDraftAngle" : { 'value' : try(3 * degree), 'expression' : "3 deg" }.value, "secondDirectionDraftPullDirection" : false, "defaultScope" : false, "booleanScope" : qUnion([ZIRmouFYiksikG_query]), "defaultSurfaceScope" : true, "booleanSurfaceScope" : qUnion([]), "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FB39lB6FSJPBygD_2(id));
        features.FqAfEuJCzQo2Gjn_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var vGrBrQmYjbpWSh_query;
                    vGrBrQmYjbpWSh_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FlH9PP50hmVwo6C_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$o5xdXlrkFyCP0R4R5R6R7S7$isStartFR8CbA1S11.9$FB39lB6FSJPBygD_2opExtrudeRbS8$CAP_EDGE",id);
                    var HzuVEPYwoTygcY_query;
                    HzuVEPYwoTygcY_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FlH9PP50hmVwo6C_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$DqLSJW9hdmji0R4R5R6R7S7$isStartFR8CbA1S11.9$FB39lB6FSJPBygD_2opExtrudeRbS8$CAP_EDGE",id);
                    var MihhrANwtsnqBc_query;
                    MihhrANwtsnqBc_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FlH9PP50hmVwo6C_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$JQU8FxeTuYDF0R4R5R6R7S7$isStartFR8CbA1S11.9$FB39lB6FSJPBygD_2opExtrudeRbS8$CAP_EDGE",id);
                    var ktwYjpOfAXzScR_query;
                    ktwYjpOfAXzScR_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FlH9PP50hmVwo6C_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$rTzyS5Q0vgLi0R4R5R6R7S7$isStartFR8CbA1S11.9$FB39lB6FSJPBygD_2opExtrudeRbS8$CAP_EDGE",id);
                    var aBikaeFGybOVuR_query;
                    aBikaeFGybOVuR_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FlH9PP50hmVwo6C_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$kh2HqlMuupIG0R4R5R6R7S7$isStartFR8CbA1S11.9$FB39lB6FSJPBygD_2opExtrudeRbS8$CAP_EDGE",id);
                    var gWrOXLZsAuCoAS_query;
                    gWrOXLZsAuCoAS_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$FlH9PP50hmVwo6C_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$adaAHa6Iht3D0R4R5R6R7S7$isStartFR8CbA1S11.9$FB39lB6FSJPBygD_2opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Chamfer 7" }
                    chamfer(context, id + "FqAfEuJCzQo2Gjn_2", { "entities" : qUnion([vGrBrQmYjbpWSh_query, HzuVEPYwoTygcY_query, MihhrANwtsnqBc_query, ktwYjpOfAXzScR_query, aBikaeFGybOVuR_query, gWrOXLZsAuCoAS_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FqAfEuJCzQo2Gjn_2(id));
        features.FlxV2zh0nLdzBvV_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var mFUPCTrpPHiOoY_query;
                    mFUPCTrpPHiOoY_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F3l9tPrq4V0dG6F_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$bXCD3Y0JpYqg0R4R5R6R7S7$isStartTR8CbA1S11.9$FQAeyz3jQ1nYvhE_2opExtrudeRbS8$CAP_EDGE",id);
                    var EfyFolvMNWAGFW_query;
                    EfyFolvMNWAGFW_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$F3l9tPrq4V0dG6F_2wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.1$bXCD3Y0JpYqg0R4R5R6R7S7$isStartFR8CbA1S11.9$FQAeyz3jQ1nYvhE_2opExtrudeRbS8$CAP_EDGE",id);
                    var MSOktRDbdhFpyJ_query;
                    MSOktRDbdhFpyJ_query=qCompressed(1.0,"&58d$eJylVNuSojAQ/ZnsoxYBQXlECIoroAlemBcrSFQcBYV4/foNqFPruDO1VfNCQXL69OnuQ/9qq2B4YPnFVUkEYpYnRxbbebY1ZFNyNSyVTwJlECcF3UbJ8kB5kqUW5dSArvx6E1x2jEAF+NjpOJ7Rn1logDwLeWZIdJDlyTJJ6aYwNEGsEgpYyhN+KaPaFKCPD9IAyOogoWmVFDzLb4ctYGJkBI7viYtsx/IqpRO3ZeDEBiQQ1jVgKxudD/J9YyzFHc2eyackZ/5OZN+XhVZEMSC/UWB2Z8gLnCAkDBTvjM9XNwFOTOZ1CFwXkoNCnXV6Vso+qFjFGm7iFtZxhOc4xkzgarABTu/DzZQrnXEWj74Fjhiea+fNxb6Opt8CZdI4TUN1krS6na+AYLn0otxC6aIZj78EdXs0/k38fXNA1lg1m6KztmGiEkeaICkIpzkPsG7Obw3UgT002OWqrIcwDY8rNJOzHTrz/BAL8eUIjMGsYoClA7AsjgJ/4Pf9Tiheq3km7D7gBwYruGHAZ42PhDUG7IA0o4mlntU3zsP9DH6oHzu9gPQQuupjW4RC9ilWhsBm0toacH94cpm8X5TBwldkggZBpfNFh4KhhKGGYesvRiyXSeXFq2oM5f/CfTtPHQ731lnRXa8/+TlbNDUtJZR6u3C//Dlb4NB24y2U2tJY+wfb57bXZKneFDaJsmzDaJrt2rcX0XYVkEHfCarN8XCHCvyJhzDRQHZKWV7cxdyupYc04UsNjBEO0PTVHdN0O+70bNc9qtFiPZM/3NEe8TNudaFxvFxFKrF20DRA+Hnt3E3f9q3wmVqr15QFsLXRzidv9sUyZev9ULq9K+qpqrFGrhtW9QtnL+iceXTLxHmxogt+75K6EFAddP0+uv0WzwavKaxMUxfaikPEczrn5XoNaL5kvKhCHU9oJsgM/gAs6all",id);
                    var KMBrvjPQNYzSlc_query;
                    KMBrvjPQNYzSlc_query=qCompressed(1.0,"&58d$eJylVNuSojAQ/ZnsoxYBweERISiOgCZ4YV6sIEHxAgpx1Pn6DahT67gztVX7QkFy+vTp7kP/6qhgdGTFxVVJBGJWpO8stot8Z8im5GpYqp4EyiBOS7qL0uWR8jTPLMqpAV35+Sa47BmBCvCx03U8YzC30BB5FvLMkOggL9JlmtFtaWiCWCUUsIyn/FJFdShAnx+kBZDVRULTKi15XlwPX4CJkRE4vicu8j0r6pRO3JGBExuQQNjUgK1sdT4sDq2JFHc1ey6f0oL5e5H9UBVaE8WAvKLA7M2RFzhBSBgoN4wvVlcBTkwWTQhcF5KjQp11dlaqPqhYxRpu4xes4wgvcIyZwDVgC5w2o+2MK91JHo9/BI4ZXmjn7cX+GM9+BMqkdZqF6jR96XW/A4Ll0osKC2VJO558C+r1afxK/EN7SNZYNduis7ZhogpH2iAtCacFD7BuLq4N1IE9MtjlQ1mPYBa+r9BczvfozItjLMRXIzCG85oBVg7AsjgK/KE/8LuheK3nmbLbgO8YrOCWAR813hM2GLAD0o6mlnpW3zgPD3P4qX7i9APSR+hDn9giFLIvsTIENpPW1pD7o5PL5ENSBQtfkSkaBrXOJx0KhhKGGoYvfzBiuUoqJ8+qMZT/CffjPHU4OlhnRXe9wfT/2aKZaSmh1N+Hh+X/swUO7bTeQqkjTbS/sH1te0OWmm1hkyjPt4xm+b5zfRFtVwEZDpyg3hx3d6jAn3oIEw3kp4wV5U3M9Vq6SxO+1MAE4QDNnt0xy3aTbt923Xc1StZz+dMd/pHGG8d4ReVmL1KJtYNmAcKPa+dm+o5vhY/UWrOhJMDWxnufvNkXy5StzbFye0/UU1djjV03rOsXzk7ognl0x8R5uaIJv3VJTQRUBz1/gK6/xaPBGwqr0jSFtvIY8YIueLVeA1osGS/rUMcTmgkyg99Qb6mR",id);
                    var GfmWmZTXsicaRS_query;
                    GfmWmZTXsicaRS_query=qCompressed(1.0,"&58d$eJylVNuSojAQ/ZnsoxYBweERISgqoAlemBcrSFAcBxTibb5+A+rUOu5MbdW+UJCcPn26+9C/OioYH1hxcVUSgZgV6ZHFdpG/G7IpuRqWqieBMojTkr5H6epAeZpnFuXUgK78fBNcdoxABfjY6TqeMVxYaIQ8C3lmSHSQF+kqzei2NDRBrBIKWMZTfqmiOhSgzw/SAsjqIqFpnZY8L66HL8DEyAgc3xMX+Y4VdUon7sjAiQ1IIGxqwFa2Oh8V+9ZUiruavZBPacH8nci+rwqtiWJABigwewvkBU4QEgbKN8aX66sAJybLJgSuC8lBoc4mOytVH1SsYg238QvWcYSXOMZM4BqwBU5v4+2cK91pHk9+BE4YXmrn7cX+mMx/BMqkdZqH6ix96XW/A4LVyosKC2VJO55+C+r1aTwg/r49Ihusmm3RWdswUYUjbZCWhNOCB1g3l9cG6sAeG+zyoWzGMAuPa7SQ8x068+IQC/HVCIzRomaAlQOwLI4Cf+QP/W4oXut5puw24DsGK7hlwEeN94QNBuyAtKOZpZ7VV87D/QJ+qp86/YD0EfrQp7YIhexLrAyBzaSNNeL++OQyeZ9UwcJXZIZGQa3zSYeCoYShhuHLH4xYrpLKybNqDOV/wv04Tx2O99ZZ0V1vOPt/tmhuWkoo9XfhfvX/bIFDO63XUOpIU+0vbF/b3pClZlvYJMrzLaNZvutcX0TbVUBGQyeoN8fdHSrwZx7CRAP5KWNFeRNzvZbu0oQvNTBFOEDzZ3fMs/dpt2+77lGNks1C/nRH2T/CQZQNLllyFKnE2kHzAOHHtXMzfce3wkdqrdlQEmBrk51PXu2LZcrW26Fye0/UU1djTVw3rOsXzk7oknn0nYnzck0TfuuSmgioDnr+EF1/i0eDNxRWpWkKbeUh4gVd8mq9BrRYMV7WoY4nNBNkBr8Bdhqpwg==",id);
                    annotation { "Feature Name" : "Chamfer 3" }
                    chamfer(context, id + "FlxV2zh0nLdzBvV_2", { "entities" : qUnion([mFUPCTrpPHiOoY_query, EfyFolvMNWAGFW_query, MSOktRDbdhFpyJ_query, KMBrvjPQNYzSlc_query, GfmWmZTXsicaRS_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FlxV2zh0nLdzBvV_2(id));
        features.FUGADpOjrKKXwjh_2 = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    var bghAVMuQWzXvpA_query;
                    bghAVMuQWzXvpA_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.5$wY7iiZOTKeyTrightR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    var rjtWEXZspDhXti_query;
                    rjtWEXZspDhXti_query=qCompressed(1.0,"%B5$QueryM6S12$disambiguationDataA1M2S12$disambiguationTypeS13$ORIGINAL_DEPENDENCYS9$originalsA1C0M5Sa$entityTypeBa$EntityTypeS4$EDGESb$historyTypeS8$CREATIONSb$operationIdB2$IdA1S11.6$Fh4cNJJwbB8Yvhd_1wireOpS9$queryTypeSd$SKETCH_ENTITYSe$sketchEntityIdSc.4$nWpK9kXWoxOOleftR4R5R6R7S7$isStartFR8CbA1S11.9$FDXmzN90CQKlAhU_1opExtrudeRbS8$CAP_EDGE",id);
                    annotation { "Feature Name" : "Chamfer 8" }
                    chamfer(context, id + "FUGADpOjrKKXwjh_2", { "entities" : qUnion([bghAVMuQWzXvpA_query, rjtWEXZspDhXti_query]), "chamferMethod" : ChamferMethod.FACE_OFFSET, "chamferType" : ChamferType.EQUAL_OFFSETS, "width" : { 'value' : try(0.6 * millimeter), 'expression' : "0.6 mm" }.value, "width1" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "oppositeDirection" : false, "width2" : { 'value' : try(5 * millimeter), 'expression' : "5 mm" }.value, "angle" : { 'value' : try(45 * degree), 'expression' : "45 deg" }.value, "directionOverrides" : qUnion([]), "tangentPropagation" : true, "asVersion" : FeatureScriptVersionNumber.V3070_ROUTING_CURVE_TABLE_FIXES_BATCH_2 });
                }
            };
        try(features.FUGADpOjrKKXwjh_2(id));
        return context;
    }, millimeter, {});
