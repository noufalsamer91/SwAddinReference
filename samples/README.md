# Sample part: `Box.SLDPRT`

The add-in expects a part with three named dimensions. Here's how to create one in about a minute.

## Steps

1. **File → New → Part** in SOLIDWORKS.
2. Select the **Top Plane** and start a sketch.
3. Draw a rectangle from the origin.
4. Add two **Smart Dimensions**:
   - The horizontal edge — by default this becomes `D1@Sketch1`. Set any starting value (e.g. 100 mm).
   - The vertical edge — by default this becomes `D2@Sketch1`. Set any starting value (e.g. 50 mm).
5. **Exit the sketch**.
6. **Boss Extrude** the sketch. The depth dimension becomes `D1@Boss-Extrude1` by default — but the add-in looks for `D3@Boss-Extrude1`. **Rename** it: in the FeatureManager tree, expand **Boss-Extrude1**, click the depth dimension, and rename it to `D3` in the property panel.
7. **File → Save As → Box.SLDPRT** anywhere on disk.

## Verify the dimension names

Switch on **View → Hide/Show → Dimension Names** (or use **Tools → Equations**). You should see exactly:

- `D1@Sketch1`
- `D2@Sketch1`
- `D3@Boss-Extrude1`

These exact names are what `BoxResizerService.cs` looks up. If the add-in errors with "Dimension 'D3@Boss-Extrude1' not found", check this list.

## Point the add-in at the file

Edit `SwAddinReference\bin\Debug\SwAddinReference.dll.config`:

```xml
<add key="TemplatePath" value="C:\path\to\Box.SLDPRT"/>
```

Or drop `Box.SLDPRT` into a folder named `samples\` next to the built DLL — the add-in falls back to that path automatically.
