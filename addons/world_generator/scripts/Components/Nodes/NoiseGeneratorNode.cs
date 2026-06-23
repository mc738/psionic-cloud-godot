using System.Collections.Generic;
using Godot;
using psioniccloudgodot.GraphTools;
using PsiTool;
using FastNoiseLite = PsiTools.FastNoiseLite;

namespace psioniccloudgodot.addons.world_generator.scripts.Components.Nodes;

[Tool]
[GlobalClass]
public partial class NoiseGeneratorNode : NodeView
{
    private FastNoiseLiteSettings m_Settings = new FastNoiseLiteSettings();
    private FastNoiseLite m_NoiseGenerator = new FastNoiseLite();
    private TextureRect m_Preview;
    
    public override string NodeTypeName => "noise_generator";
    

    protected override void OnRefresh()
    {
        
    }

    protected override void InitializeControls(VBoxContainer layout)
    {
        var scroll = new ScrollContainer();
        
        layout.AddChild(scroll);
        
        scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
        
        scroll.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.SizeFlagsVertical = SizeFlags.ExpandFill;
        
        var container = new VBoxContainer();
        container.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        
        scroll.AddChild(container);
        
        var title = new Label();
        title.Text = "Noise Generator";
        
        container.AddChild(title);
        //layout.AddSpacer(false);

        var nameInput = new LineEdit();
        nameInput.Text = "Noise Generator";
        
        container.AddChild(nameInput);

        
        var seed = new LineEdit();
        
        
        // TODO add error checking.
        seed.TextChanged += s => m_Settings.Seed = int.Parse(s);
        
        container.AddChild(new Label() { Text = "Seed" });
        container.AddChild(seed);
        
        var octaves  = new SpinBox();
        octaves.MinValue = 1;
        octaves.MaxValue = 12;
        octaves.Value = m_Settings.FractalOctaves;
        
        octaves.ValueChanged += v =>
        {
            m_Settings.FractalOctaves = (int)v;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Octaves" });
        container.AddChild(octaves);
        
        
        var frequency = new SpinBox();

        frequency.Step = 0.001;
        
        frequency.Value = m_Settings.Frequency;
        frequency.ValueChanged += v =>
        {
            m_Settings.Frequency = (float)v;
            UpdatePreview();
        };
        container.AddChild(new Label() { Text = "Frequency" });
        container.AddChild(frequency);
        
        var fractalLacunarity = new SpinBox();
        
        fractalLacunarity.Value = m_Settings.FractalLacunarity;
        
        fractalLacunarity.Step = 0.001;
        
        fractalLacunarity.ValueChanged += v =>
        {
            m_Settings.FractalLacunarity = (float)v;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Lacunarity" });
        container.AddChild(fractalLacunarity);
        
        var gain = new SpinBox();
        gain.Value = m_Settings.FractalGain;

        gain.Step = 0.001;
        gain.ValueChanged += v =>
        {
            m_Settings.FractalGain = (float)v;
            UpdatePreview();
        };
        container.AddChild(new Label() { Text = "Gain" });
        container.AddChild(gain);
        
        var pingPongStrength = new SpinBox();
        pingPongStrength.Value = m_Settings.FractalPingPongStrength;
        pingPongStrength.Step = 0.001;
        
        pingPongStrength.ValueChanged += v =>
        {
            m_Settings.FractalPingPongStrength = (float)v;
            UpdatePreview();
        };
        container.AddChild(new Label() { Text = "Ping Pong Strength" });
        container.AddChild(pingPongStrength);
        
        var cellularJitter = new SpinBox();
        cellularJitter.Value = m_Settings.CellularJitter;
        
        cellularJitter.Step = 0.001;
        cellularJitter.ValueChanged += v =>
        {
            m_Settings.CellularJitter = (float)v;
            UpdatePreview();
        };
        container.AddChild(new Label() { Text = "Cellular Jitter" });
        container.AddChild(cellularJitter);
        
        var domainWarpAmp = new SpinBox();
        domainWarpAmp.Value = m_Settings.DomainWarpAmp;
        domainWarpAmp.Step = 0.001;
        domainWarpAmp.ValueChanged += v =>
        {
            m_Settings.DomainWarpAmp = (float)v;
            UpdatePreview();
        };
        container.AddChild(new Label() { Text = "Domain Warp Amp" });
        container.AddChild(domainWarpAmp);
        
        
        var fractalWeightedStrength = new SpinBox();
        fractalWeightedStrength.Value = m_Settings.FractalWeightedStrength;
        fractalWeightedStrength.Step = 0.001;
        fractalWeightedStrength.ValueChanged += v =>
        {
            m_Settings.FractalWeightedStrength = (float)v;
            UpdatePreview();
        };
        container.AddChild(new Label() { Text = "Fractal Weighted Strength" });
        container.AddChild(fractalWeightedStrength);

        var cellularDistanceFunction = new OptionButton();
        
        cellularDistanceFunction.AddItem("Euclidean", 0);
        cellularDistanceFunction.AddItem("Euclidean Squared", 1);
        cellularDistanceFunction.AddItem("Manhattan", 2);
        cellularDistanceFunction.AddItem("Hybrid", 3);
        
        cellularDistanceFunction.Selected = (int)m_Settings.CellularDistanceFunction;
        
        cellularDistanceFunction.ItemSelected += index =>
        {
            m_Settings.CellularDistanceFunction = (FastNoiseLite.CellularDistanceFunction)index;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Cellular Distance Function"});
        container.AddChild(cellularDistanceFunction);
        
        var cellularReturnType = new OptionButton();
        
        cellularReturnType.AddItem("Cell Value", 0);
        cellularReturnType.AddItem("Distance", 1);
        cellularReturnType.AddItem("Distance 2", 2);
        cellularReturnType.AddItem("Distance 2 Add", 3);
        cellularReturnType.AddItem("Distance 2 Sub", 4);
        cellularReturnType.AddItem("Distance 2 Mul",5);
        cellularReturnType.AddItem("Distance 2 Div", 6);
        
        cellularReturnType.Selected = (int)m_Settings.CellularReturnType;
        
        cellularReturnType.ItemSelected += index =>
        {
            m_Settings.CellularReturnType = (FastNoiseLite.CellularReturnType)index;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Cellular Return Type"});
        container.AddChild(cellularReturnType);
        
        
        var noiseType = new OptionButton();
        
        noiseType.AddItem("Open Simplex 2", 0);
        noiseType.AddItem("Open Simplex 2 S", 1);
        noiseType.AddItem("Cellular", 2);
        noiseType.AddItem("Perlin", 3);
        noiseType.AddItem("Value Cubic", 4);
        noiseType.AddItem("Value",5);
        
        noiseType.Selected = (int)m_Settings.NoiseType;
        
        noiseType.ItemSelected += index =>
        {
            m_Settings.NoiseType = (FastNoiseLite.NoiseType)index;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Noise Type"});
        container.AddChild(noiseType);

        var fractalType = new OptionButton();
        
        fractalType.AddItem("None", 0);
        fractalType.AddItem("FBm", 1);
        fractalType.AddItem("Ridged", 2);
        fractalType.AddItem("PingPong", 3);
        fractalType.AddItem("Domain Warp Progressive", 4);
        fractalType.AddItem("Domain Warp Independent",5);
        
        fractalType.Selected = (int)m_Settings.FractalType;
        
        fractalType.ItemSelected += index =>
        {
            m_Settings.FractalType = (FastNoiseLite.FractalType)index;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Fractal Type"});
        container.AddChild(fractalType);

        
        
        var domainWarpType = new OptionButton();
        
        domainWarpType.AddItem("Open Simplex 2", 0);
        domainWarpType.AddItem("Open Simplex 2 Reduced", 1);
        domainWarpType.AddItem("Basic Grid", 2);
        
        domainWarpType.Selected = (int)m_Settings.DomainWarpType;
        
        domainWarpType.ItemSelected += index =>
        {
            m_Settings.DomainWarpType = (FastNoiseLite.DomainWarpType)index;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Domain Warp Type"});
        container.AddChild(domainWarpType);

        
        var rotationType3D = new OptionButton();
        
        rotationType3D.AddItem("None", 0);
        rotationType3D.AddItem("Improve X Y Planes", 1);
        rotationType3D.AddItem("Improve X Z Planes ", 2);
        
        rotationType3D.Selected = (int)m_Settings.RotationType3D;
        
        rotationType3D.ItemSelected += index =>
        {
            m_Settings.RotationType3D = (FastNoiseLite.RotationType3D)index;
            UpdatePreview();
        };
        
        container.AddChild(new Label() { Text = "Rotation Type 3D"});
        container.AddChild(rotationType3D);
        
        var previewContainer = new VBoxContainer();
        previewContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        previewContainer.CustomMinimumSize = new Vector2(200, 200);
        layout.AddChild(previewContainer);
        
        previewContainer.AddChild(new Label() { Text = "Preview" });
        
        
        m_Preview = new TextureRect();
        previewContainer.AddChild(m_Preview);
        UpdatePreview();
        
        //var preview = new TextureRect();
        //preview.Texture = new Texture2D();
        //previewContainer.AddChild(preview);
        //
        //var previewCanvas = new CanvasLayer();
        //previewCanvas.Texture = preview.Texture;
        //previewCanvas.Size = new Vector2(200, 200);
        
    }

    protected override string DisplayName => "Noise Generator";
    protected override IEnumerable<NodeConnectionSlot> GetInputConnectionSlots() =>
    [
        //new NodeConnectionSlot(0, "Input 1", new TestDataType1()),
        //new NodeConnectionSlot(1, "Input 2", new TestDataType2())
    ];

    protected override IEnumerable<NodeConnectionSlot> GetOutputConnectionSlots() =>
    [
        //new NodeConnectionSlot(0, "Output 1", new TestDataType1()),
        //new NodeConnectionSlot(1, "Output 2", new TestDataType2())
    ];

    private void UpdatePreview()
    {
        m_NoiseGenerator.SetCellularDistanceFunction(m_Settings.CellularDistanceFunction);
        m_NoiseGenerator.SetCellularReturnType(m_Settings.CellularReturnType);
        m_NoiseGenerator.SetFractalType(m_Settings.FractalType);
        m_NoiseGenerator.SetFractalLacunarity(m_Settings.FractalLacunarity);
        m_NoiseGenerator.SetFractalGain(m_Settings.FractalGain);
        m_NoiseGenerator.SetFractalPingPongStrength(m_Settings.FractalPingPongStrength);
        m_NoiseGenerator.SetCellularJitter(m_Settings.CellularJitter);
        m_NoiseGenerator.SetDomainWarpAmp(m_Settings.DomainWarpAmp);
        m_NoiseGenerator.SetFractalWeightedStrength(m_Settings.FractalWeightedStrength);
        m_NoiseGenerator.SetNoiseType(m_Settings.NoiseType);
        m_NoiseGenerator.SetDomainWarpType(m_Settings.DomainWarpType);
        m_NoiseGenerator.SetRotationType3D(m_Settings.RotationType3D);
        m_NoiseGenerator.SetFrequency(m_Settings.Frequency);
        m_NoiseGenerator.SetFractalOctaves(m_Settings.FractalOctaves);
        
        
        var img = Image.CreateEmpty(128, 128, false, Image.Format.Rgba8);

        for (int x = 0; x < 128; x++)
        {
            for (int y = 0; y < 128; y++)
            {
                float v = m_NoiseGenerator.GetNoise(x, y);

                // Normalize from [-1,1] → [0,1]
                float n = (v + 1f) * 0.5f;

                // Clamp just in case
                n = Mathf.Clamp(n, 0f, 1f);


                img.SetPixel(x, y, new Color(n, n, n, 1f));
            }
        }
        
        var texture = ImageTexture.CreateFromImage(img);
        m_Preview.Texture = texture;
    }
    
}