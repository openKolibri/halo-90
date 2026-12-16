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
        features.FTRE9uw68B8V5Fz = function(id)
            {
                annotation { 'unused' : true }
                var features = features;
                if (true)
                {
                    {
                    }
                    annotation { "Feature Name" : "Import 1" }
                    importForeign(context, id + "FTRE9uw68B8V5Fz", { "dependsOnBlob" : true, "blobData" : ed5da166f0661be183647528c::md95eb5da165528b3e306f877::BLOB_DATA as CADImportData, "flatten" : true, "specifyUnits" : false, "specifyMaterialData" : false, "yAxisIsUp" : false, "importAppearances" : true, "importMaterialDensity" : false, "allowFaultyParts" : true, "createComposite" : false, "compositeName" : "halo-90-accel", "fixSingleCompositeEmptyName" : false, "maxAssembliesToCreate" : 100.0, "asVersion" : FeatureScriptVersionNumber.V2931_HOLE_TAGGING_FIXES });
                }
            };
        try(features.FTRE9uw68B8V5Fz(id));
        return context;
    }, millimeter, {});
