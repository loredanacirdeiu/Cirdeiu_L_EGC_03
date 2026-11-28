// Varianta C: planeta
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class PlanetScene : Scene
{
    private const string NewPlanetAction = "planetă: lume nouă";
    private const string ToggleCloudsAction = "planetă: nori pornit/oprit";

    private Material _planet = null!;
    private Tween _seedTween = null!;
    private Tween _cloudTween = null!;
    private readonly Random _random = new(42);
    private bool _cloudsVisible = true;
    private int _planetNumber = 1;

    public override string Name => "tema: planeta";

    public override IEnumerable<string> ActionNames => new[] { NewPlanetAction, ToggleCloudsAction };

    public override string Status => $"planeta #{_planetNumber} | nori: {(_cloudsVisible ? "da" : "nu")}";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 0.4f, 4.2f);
        CameraTarget = Vector3.Zero;

        input.Bind(NewPlanetAction, Keys.N);
        input.Bind(ToggleCloudsAction, Keys.Space);

        Mesh sphere = AddMesh(Shapes.ShadedSphere(1.25f, 72, 48));

        Vector3 initialSeed = new(1.2f, 3.4f, 5.6f);

        _planet = AddMaterial("planeta", "procedural.vert", "planet.frag")
            .Param("uSeaLevel", 0.30f, 0.70f, 0.48f)
            .Param("uScale", 1.0f, 6.0f, 2.4f)
            .Param("uIceLatitude", 0.40f, 1.00f, 0.75f)
            .Param("uCloudSpeed", 0.0f, 0.50f, 0.06f);

        _planet.Uniforms.Set("uSeed", initialSeed);
        _planet.Uniforms.Set("uCloudOpacity", 1.0f);

        _seedTween = new Tween(initialSeed, initialSeed, 1.2f, Easing.EaseInOut);
        _cloudTween = new Tween(new Vector3(1.0f), new Vector3(1.0f), 0.6f, Easing.EaseInOut);

        SceneObject planetObj = AddObject("planeta", sphere, _planet);
        planetObj.Spin = new Vector3(0.0f, 8.0f, 0.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        // N genereaza o planeta noua prin interpolarea semintei zgomotului 3D (vec3)
        if (input.WasPressed(NewPlanetAction))
        {
            _planetNumber++;
            Vector3 nextSeed = new(
                _random.NextSingle() * 20.0f,
                _random.NextSingle() * 20.0f,
                _random.NextSingle() * 20.0f
            );
            _seedTween.GoTo(nextSeed, 1.2f);
            ConsolePanel.PrintMessage($"planeta #{_planetNumber}: generare continentes...");
        }

        // Space ascunde / arata norii lin
        if (input.WasPressed(ToggleCloudsAction))
        {
            _cloudsVisible = !_cloudsVisible;
            _cloudTween.GoTo(new Vector3(_cloudsVisible ? 1.0f : 0.0f), 0.6f);
            ConsolePanel.PrintMessage(_cloudsVisible ? "nori: activati" : "nori: ascunsi");
        }

        _seedTween.Update(dt);
        _cloudTween.Update(dt);

        _planet.Uniforms.Set("uSeed", _seedTween.Value);
        _planet.Uniforms.Set("uCloudOpacity", _cloudTween.Value.X);
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe()) yield return line;
        yield return $"Planeta curentă : #{_planetNumber}";
        yield return $"Stratul de nori : {(_cloudsVisible ? "vizibil" : "ascuns")}";
    }
}