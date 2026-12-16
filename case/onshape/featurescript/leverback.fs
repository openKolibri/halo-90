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
        features.F4y3BrXpJFgyeDR = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "Import 1" }
                    importForeign(context, id + "F4y3BrXpJFgyeDR", { "dependsOnBlob" : true, "blobData" : ec8d010edf46758dc6f43e245::mbeca75daa55ed5476758cd72::BLOB_DATA as CADImportData, "flatten" : false, "specifyUnits" : false, "specifyMaterialData" : false, "yAxisIsUp" : false, "importAppearances" : true, "importMaterialDensity" : false, "allowFaultyParts" : true, "createComposite" : false, "compositeName" : "leverback1", "fixSingleCompositeEmptyName" : false, "maxAssembliesToCreate" : 100.0, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.F4y3BrXpJFgyeDR(id));
        return context;
    }, millimeter, {});
