using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightPlazaScene : Scene
{
    private const int LampCount = 4;
    private const string ActionToggleLamp = "tema_comuta_felinar";
    private const string ActionToggleBlinn = "tema_blinn_phong";
    private const string ActionMoonDown = "tema_luna_scade";
    private const string ActionMoonUp = "tema_luna_creste";
    private const string ActionSpotDown = "tema_lanterna_scade";
    private const string ActionSpotUp = "tema_lanterna_creste";

    private Material _plazaMat = null!;
    private Material _bulbMat = null!;

    // 4 felinare dispuse in jurul pietei, ca in imaginea A: noaptea
    private readonly Vector3[] _lampPositions =
    {
        new(-3.2f, 2.8f, -3.2f),
        new(-3.8f, 2.5f,  1.2f),
        new( 3.2f, 2.8f, -3.2f),
        new( 3.8f, 2.5f,  1.2f),
    };

    private readonly float[] _lampIntensities = { 1.0f, 1.0f, 1.0f, 1.0f };
    private readonly float[] _lampTargets = { 1.0f, 1.0f, 1.0f, 1.0f };
    private int _nextLampToggleIndex;
    private float _elapsed;

    private float _moonIntensity = 0.45f;
    private float _spotIntensity = 2.6f;
    private bool _blinn = true;

    public override string Name => "Tema 08A – Piațeta noaptea";

    public override string Status =>
        $"Luna: {_moonIntensity:0.00} | Lanternă: {_spotIntensity:0.00} | {(_blinn ? "Blinn-Phong" : "Phong")}";

    public override IEnumerable<string> ActionNames => new[]
    {
        ActionToggleLamp,
        ActionToggleBlinn,
        ActionMoonDown,
        ActionMoonUp,
        ActionSpotDown,
        ActionSpotUp,
    };

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 5.2f, 12.5f);
        CameraTarget = new Vector3(0.0f, 1.4f, -2.5f);

        input.Bind(ActionToggleLamp, Keys.F);
        input.Bind(ActionToggleBlinn, Keys.B);
        input.Bind(ActionMoonDown, Keys.Left);
        input.Bind(ActionMoonUp, Keys.Right);
        input.Bind(ActionSpotDown, Keys.Down);
        input.Bind(ActionSpotUp, Keys.Up);

        _plazaMat = AddMaterial("noapte", "night.vert", "night.frag");
        _plazaMat.Uniforms.Set("uKa", 0.25f);
        _plazaMat.Uniforms.Set("uKd", 0.85f);
        _plazaMat.Uniforms.Set("uKs", 0.55f);
        _plazaMat.Uniforms.Set("uShininess", 32.0f);
        _plazaMat.Uniforms.Set("uEmission", Vector3.Zero);

        _bulbMat = AddMaterial("bec", "night.vert", "night.frag");
        _bulbMat.Uniforms.Set("uKa", 0.0f);
        _bulbMat.Uniforms.Set("uKd", 0.0f);
        _bulbMat.Uniforms.Set("uKs", 0.0f);
        _bulbMat.Uniforms.Set("uShininess", 8.0f);
        _bulbMat.Uniforms.Set("uEmission", new Vector3(1.0f, 0.86f, 0.45f));

        Mesh groundMesh = AddMesh(Shapes.HeightField(28.0f, 32, (x, z) => 0.015f * MathF.Sin(0.35f * x) * MathF.Cos(0.35f * z)));
        Mesh cubeMesh = AddMesh(Shapes.Cube());
        Mesh bulbMesh = AddMesh(Shapes.Sphere(0.18f, 16, 12));
        Mesh trunkMesh = AddMesh(Shapes.Cylinder(0.14f, 1.0f, 14));
        Mesh crownMesh = AddMesh(Shapes.Sphere(0.95f, 24, 16));
        Mesh torusMesh = AddMesh(Shapes.Torus(0.95f, 0.28f, 28, 16));

        // Podeaua pietei
        var ground = AddObject("Piațetă", groundMesh, _plazaMat);
        ground.Tint = new Color4(0.26f, 0.28f, 0.32f, 1.0f);

        // 4 cladiri in fundal (scalate neuniform)
        var b1 = AddObject("Clădire stânga", cubeMesh, _plazaMat);
        b1.Transform.Position = new Vector3(-6.8f, 1.8f, -6.5f);
        b1.Transform.Scale = new Vector3(3.2f, 3.6f, 2.8f);
        b1.Tint = new Color4(0.72f, 0.62f, 0.48f, 1.0f);

        var b2 = AddObject("Clădire centru-stânga", cubeMesh, _plazaMat);
        b2.Transform.Position = new Vector3(-2.4f, 2.5f, -7.2f);
        b2.Transform.Scale = new Vector3(3.1f, 5.0f, 2.8f);
        b2.Tint = new Color4(0.78f, 0.52f, 0.40f, 1.0f);

        var b3 = AddObject("Clădire centru-dreapta", cubeMesh, _plazaMat);
        b3.Transform.Position = new Vector3(2.2f, 1.6f, -7.0f);
        b3.Transform.Scale = new Vector3(3.0f, 3.2f, 2.6f);
        b3.Tint = new Color4(0.76f, 0.78f, 0.82f, 1.0f);

        var b4 = AddObject("Clădire dreapta", cubeMesh, _plazaMat);
        b4.Transform.Position = new Vector3(6.8f, 2.0f, -6.2f);
        b4.Transform.Scale = new Vector3(3.6f, 4.0f, 3.0f);
        b4.Tint = new Color4(0.76f, 0.64f, 0.42f, 1.0f);

        // Soclu + tor auriu in centru
        var pedestal = AddObject("Soclu", cubeMesh, _plazaMat);
        pedestal.Transform.Position = new Vector3(0.0f, 0.55f, -3.5f);
        pedestal.Transform.Scale = new Vector3(1.5f, 1.1f, 1.5f);
        pedestal.Tint = new Color4(0.68f, 0.70f, 0.74f, 1.0f);

        var torus = AddObject("Tor central", torusMesh, _plazaMat);
        torus.Transform.Position = new Vector3(0.0f, 2.05f, -3.5f);
        torus.Transform.Scale = new Vector3(1.15f, 0.9f, 1.0f);
        torus.Tint = new Color4(0.92f, 0.72f, 0.25f, 1.0f);

        // Copaci (trunchi + coroana sferica, scalati usor diferit)
        AddTree("Copac stânga-spate", new Vector3(-6.2f, 0.0f, -1.8f), 1.05f, 1.15f, trunkMesh, crownMesh);
        AddTree("Copac stânga-față", new Vector3(-4.4f, 0.0f, 2.2f), 1.10f, 1.25f, trunkMesh, crownMesh);
        AddTree("Copac dreapta", new Vector3(5.8f, 0.0f, -0.5f), 1.05f, 1.20f, trunkMesh, crownMesh);

        // 4 felinare: stalp + bec luminos
        for (int i = 0; i < LampCount; i++)
        {
            Vector3 pos = _lampPositions[i];

            var pole = AddObject($"Stâlp {i + 1}", trunkMesh, _plazaMat);
            pole.Transform.Position = new Vector3(pos.X, pos.Y * 0.5f, pos.Z);
            pole.Transform.Scale = new Vector3(0.65f, pos.Y, 0.65f);
            pole.Tint = new Color4(0.18f, 0.20f, 0.24f, 1.0f);

            var bulb = AddObject($"Bec {i + 1}", bulbMesh, _bulbMat);
            bulb.Transform.Position = pos;
            bulb.Tint = new Color4(1.0f, 0.88f, 0.52f, 1.0f);
        }
    }

    private void AddTree(string baseName, Vector3 basePos, float trunkHeight, float crownScale, Mesh trunkMesh, Mesh crownMesh)
    {
        var trunk = AddObject($"{baseName} – trunchi", trunkMesh, _plazaMat);
        trunk.Transform.Position = new Vector3(basePos.X, trunkHeight * 0.5f, basePos.Z);
        trunk.Transform.Scale = new Vector3(1.0f, trunkHeight, 1.0f);
        trunk.Tint = new Color4(0.32f, 0.20f, 0.12f, 1.0f);

        var crown = AddObject($"{baseName} – coroană", crownMesh, _plazaMat);
        crown.Transform.Position = new Vector3(basePos.X, trunkHeight + 0.65f * crownScale, basePos.Z);
        crown.Transform.Scale = new Vector3(crownScale * 0.92f, crownScale * 1.15f, crownScale * 0.92f);
        crown.Tint = new Color4(0.16f, 0.45f, 0.20f, 1.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);
        _elapsed += dt;

        if (input.WasPressed(ActionToggleBlinn))
        {
            _blinn = !_blinn;
        }

        if (input.WasPressed(ActionToggleLamp))
        {
            int idx = _nextLampToggleIndex % LampCount;
            _lampTargets[idx] = _lampTargets[idx] > 0.5f ? 0.0f : 1.0f;
            _nextLampToggleIndex++;
        }

        if (input.IsDown(ActionMoonDown)) _moonIntensity = MathF.Max(0.0f, _moonIntensity - 0.5f * dt);
        if (input.IsDown(ActionMoonUp)) _moonIntensity = MathF.Min(2.0f, _moonIntensity + 0.5f * dt);
        if (input.IsDown(ActionSpotDown)) _spotIntensity = MathF.Max(0.0f, _spotIntensity - 1.5f * dt);
        if (input.IsDown(ActionSpotUp)) _spotIntensity = MathF.Min(6.0f, _spotIntensity + 1.5f * dt);

        float speed = 3.0f * dt;
        float sumIntensities = 0.0f;
        for (int i = 0; i < LampCount; i++)
        {
            _lampIntensities[i] = MathHelper.Lerp(_lampIntensities[i], _lampTargets[i], MathF.Min(1.0f, speed));
            sumIntensities += _lampIntensities[i];
        }

        float[] flickers =
        {
            1.0f + 0.05f * MathF.Sin(7.3f * _elapsed),
            1.0f + 0.05f * MathF.Sin(5.1f * _elapsed + 1.4f),
            1.0f + 0.06f * MathF.Sin(8.7f * _elapsed + 2.9f),
            1.0f + 0.04f * MathF.Sin(6.2f * _elapsed + 4.1f),
        };

        for (int i = 0; i < LampCount; i++)
        {
            _plazaMat.Uniforms.Set($"uLampIntensity[{i}]", _lampIntensities[i] * flickers[i]);
        }

        float avgBulb = sumIntensities / LampCount;
        _bulbMat.Uniforms.Set("uEmission", new Vector3(1.0f, 0.86f, 0.45f) * (0.15f + 1.2f * avgBulb));
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        frame.Set("uMoonDir", new Vector3(-0.45f, -0.85f, -0.25f));
        frame.Set("uMoonColor", new Vector3(0.45f, 0.62f, 1.0f));
        frame.Set("uMoonIntensity", _moonIntensity);

        frame.Set("uLampCount", LampCount);
        frame.Set("uLampAttenuation", new Vector3(1.0f, 0.09f, 0.032f));
        for (int i = 0; i < LampCount; i++)
        {
            frame.Set($"uLampPos[{i}]", _lampPositions[i]);
            frame.Set($"uLampColor[{i}]", new Vector3(1.0f, 0.78f, 0.42f));
            frame.Set($"uLampIntensity[{i}]", _lampIntensities[i]);
        }

        Vector3 spotPos = Camera.Position;
        Vector3 spotDir = Camera.Target - Camera.Position;
        if (spotDir.LengthSquared < 1e-6f) spotDir = -Vector3.UnitZ;
        spotDir.Normalize();

        frame.Set("uSpotPos", spotPos);
        frame.Set("uSpotDir", spotDir);
        frame.Set("uSpotColor", new Vector3(0.95f, 0.98f, 1.0f));
        frame.Set("uSpotIntensity", _spotIntensity);
        frame.Set("uInnerCutoff", MathF.Cos(MathHelper.DegreesToRadians(15.0f)));
        frame.Set("uOuterCutoff", MathF.Cos(MathHelper.DegreesToRadians(24.0f)));

        frame.Set("uBlinn", _blinn);
    }

    public override IEnumerable<string> Describe()
    {
        yield return $"Scenă          : {Name}";
        yield return $"Obiecte        : {Objects.Count}   materiale: {Materials.Count}";
        yield return $"Lună           : intensitate {_moonIntensity:0.00} (direcțională, fără atenuare)";
        yield return $"Felinare ({LampCount})   : intensități {_lampIntensities[0]:0.00}, {_lampIntensities[1]:0.00}, {_lampIntensities[2]:0.00}, {_lampIntensities[3]:0.00}";
        yield return $"Lanternă       : intensitate {_spotIntensity:0.00}, mod {(_blinn ? "Blinn-Phong" : "Phong")}";
    }
}
