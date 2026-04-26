using System;
using System.IO;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwAddinReference
{
    public static class BoxResizerService
    {
        // The sample part must expose these dimension names.
        // See samples/README.md for how to create the part.
        private const string LengthDim = "D1@Sketch1";
        private const string WidthDim  = "D2@Sketch1";
        private const string HeightDim = "D3@Boss-Extrude1";

        public static string Run(ISldWorks swApp, double length, double width, double height, bool packAndGo)
        {
            if (swApp == null)
                throw new InvalidOperationException("SolidWorks is not connected.");

            string templatePath = Config.TemplatePath;
            if (string.IsNullOrWhiteSpace(templatePath) || !File.Exists(templatePath))
                throw new InvalidOperationException($"Template not found: {templatePath}");

            int errors = 0, warnings = 0;
            var doc = (ModelDoc2)swApp.OpenDoc6(
                templatePath,
                (int)swDocumentTypes_e.swDocPART,
                (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                "",
                ref errors,
                ref warnings);

            if (doc == null)
                throw new InvalidOperationException($"Failed to open template. Errors: {errors}, Warnings: {warnings}");

            var lengthDim = GetDim(doc, LengthDim);
            var widthDim  = GetDim(doc, WidthDim);
            var heightDim = GetDim(doc, HeightDim);

            double origLength = ReadDim(lengthDim);
            double origWidth  = ReadDim(widthDim);
            double origHeight = ReadDim(heightDim);

            // SolidWorks stores linear dimensions in metres internally
            WriteDim(lengthDim, length / 1000.0);
            WriteDim(widthDim,  width  / 1000.0);
            WriteDim(heightDim, height / 1000.0);

            doc.ForceRebuild3(false);

            if (!packAndGo)
                return "Dimensions updated.";

            string outputDir = Config.OutputPath;
            Directory.CreateDirectory(outputDir);

            doc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings);

            var pag = doc.Extension.GetPackAndGo();
            pag.IncludeSuppressed = false;
            pag.IncludeDrawings = false;
            pag.FlattenToSingleFolder = true;
            pag.SetSaveToName(true, outputDir);
            pag.AddSuffix = $"_{(int)length}x{(int)width}x{(int)height}";

            doc.Extension.SavePackAndGo(pag);

            // Restore template so the source part stays at its original dimensions
            WriteDim(lengthDim, origLength);
            WriteDim(widthDim,  origWidth);
            WriteDim(heightDim, origHeight);
            doc.ForceRebuild3(false);
            doc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings);

            swApp.CloseDoc(doc.GetTitle());

            return $"Pack and Go saved to {outputDir}.";
        }

        private static Dimension GetDim(ModelDoc2 doc, string name)
        {
            var dim = (Dimension)doc.Parameter(name);
            if (dim == null)
                throw new InvalidOperationException(
                    $"Dimension '{name}' not found. Confirm the part has D1, D2 in Sketch1 and D3 in Boss-Extrude1.");
            return dim;
        }

        private static double ReadDim(Dimension dim)
        {
            return ((double[])dim.GetSystemValue3(
                (int)swInConfigurationOpts_e.swThisConfiguration, null))[0];
        }

        private static void WriteDim(Dimension dim, double value)
        {
            int rc = dim.SetSystemValue3(value,
                (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, null);
            if (rc != (int)swSetValueReturnStatus_e.swSetValue_Successful)
                throw new InvalidOperationException($"Failed to set dimension. Return code: {rc}");
        }
    }
}
