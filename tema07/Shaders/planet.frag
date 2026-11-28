#version 330 core

// Varianta C: Planeta procedurala (fbm 3D, relief, calote polare, nori animati, orase noaptea)

in vec3 vColor;
in vec2 vUV;
in vec3 vLocalPos;   // pozitia locala pe sfera (daca procedural.vert are alt nume, adapteaza aici)

uniform bool uShowUV;
uniform float uTime;

// Uniforme specifice planetei:
uniform float uSeaLevel;      // nivelul marii (ex: 0.48)
uniform float uScale;         // scara continentelor (ex: 2.5)
uniform float uIceLatitude;   // latitudinea de la care incep calotele de gheata (ex: 0.72)
uniform float uCloudOpacity;  // opacitatea norilor (0.0 - 1.0, animata cu Tween pe Space)
uniform float uCloudSpeed;    // viteza de deplasare a norilor
uniform vec3 uSeed;           // "samanta" zgomotului 3D (animata cu Tween pe tasta R/N)

out vec4 FragColor;

// Hash 3D -> valoare pseudo-aleatoare in [0, 1)
float hash3(vec3 p)
{
    p = fract(p * 0.3183099 + vec3(0.1, 0.2, 0.3));
    p *= 17.0;
    return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}

// Zgomot 3D: 8 colturi interpolate pe X, apoi pe Y, apoi pe Z
float valueNoise3D(vec3 p)
{
    vec3 i = floor(p);
    vec3 f = fract(p);
    vec3 u = f * f * (3.0 - 2.0 * f);

    // Cele 8 colturi ale cubului unitate
    float c000 = hash3(i + vec3(0.0, 0.0, 0.0));
    float c100 = hash3(i + vec3(1.0, 0.0, 0.0));
    float c010 = hash3(i + vec3(0.0, 1.0, 0.0));
    float c110 = hash3(i + vec3(1.0, 1.0, 0.0));

    float c001 = hash3(i + vec3(0.0, 0.0, 1.0));
    float c101 = hash3(i + vec3(1.0, 0.0, 1.0));
    float c011 = hash3(i + vec3(0.0, 1.0, 1.0));
    float c111 = hash3(i + vec3(1.0, 1.0, 1.0));

    // Interpolare pe X
    float x00 = mix(c000, c100, u.x);
    float x10 = mix(c010, c110, u.x);
    float x01 = mix(c001, c101, u.x);
    float x11 = mix(c011, c111, u.x);

    // Interpolare pe Y
    float y0 = mix(x00, x10, u.y);
    float y1 = mix(x01, x11, u.y);

    // Interpolare pe Z
    return mix(y0, y1, u.z);
}

// 5 octave de zgomot 3D (Fractal Brownian Motion)
float fbm3D(vec3 p)
{
    float sum = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 5; i++)
    {
        sum += amp * valueNoise3D(p);
        p *= 2.02;
        amp *= 0.5;
    }
    return sum;
}

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    vec3 pos = normalize(vLocalPos);

    // 1. Inaltimea terenului din fbm 3D + samanta
    float h = fbm3D(pos * uScale + uSeed);

    // 2. Culorile biomurilor (ocean -> plaja -> campie -> padure -> munte -> zapada)
    vec3 deepOcean    = vec3(0.03, 0.14, 0.36);
    vec3 shallowOcean = vec3(0.08, 0.42, 0.65);
    vec3 beach        = vec3(0.84, 0.78, 0.55);
    vec3 plains       = vec3(0.24, 0.55, 0.22);
    vec3 forest       = vec3(0.11, 0.34, 0.14);
    vec3 mountain     = vec3(0.45, 0.42, 0.40);
    vec3 snow         = vec3(0.95, 0.97, 1.00);

    // Culoarea apei (mai deschisa langa tarm)
    float shallowFactor = smoothstep(uSeaLevel - 0.12, uSeaLevel, h);
    vec3 oceanColor = mix(deepOcean, shallowOcean, shallowFactor);

    // Culoarea uscatului cu tranzitii netede (smoothstep)
    float landH = max(0.0, h - uSeaLevel);
    vec3 landColor = beach;
    landColor = mix(landColor, plains,   smoothstep(0.015, 0.04, landH));
    landColor = mix(landColor, forest,   smoothstep(0.06,  0.13, landH));
    landColor = mix(landColor, mountain, smoothstep(0.15,  0.23, landH));
    landColor = mix(landColor, snow,     smoothstep(0.24,  0.31, landH));

    // Trecere neteda intre ocean si tarm
    float isLand = smoothstep(uSeaLevel - 0.005, uSeaLevel + 0.005, h);
    vec3 surfaceColor = mix(oceanColor, landColor, isLand);

    // 3. Calote de gheata la poli, cu margine neregulata data de zgomot
    float polarNoise = (fbm3D(pos * 4.5 + uSeed * 1.7) - 0.5) * 0.18;
    float iceMask = smoothstep(uIceLatitude - 0.03, uIceLatitude + 0.03, abs(pos.y) + polarNoise);
    surfaceColor = mix(surfaceColor, snow, iceMask);

    // 4. Bonus: orase luminate pe partea intunecata (unde vColor este mic, pe uscat, in afara ghetii)
    float lightLevel = dot(vColor, vec3(0.333));
    float nightMask = 1.0 - smoothstep(0.15, 0.42, lightLevel);
    float cityNoise = valueNoise3D(pos * 28.0 + uSeed);
    float cityLights = smoothstep(0.84, 0.92, cityNoise) * isLand * (1.0 - iceMask) * nightMask;

    // 5. Al doilea zgomot 3D pentru nori, animat in timp
    vec3 cloudPos = pos * (uScale * 1.35) + vec3(uTime * uCloudSpeed, uTime * uCloudSpeed * 0.3, -uTime * uCloudSpeed * 0.5) + uSeed * 0.5;
    float cNoise = fbm3D(cloudPos);
    float cloudMask = smoothstep(0.50, 0.72, cNoise) * uCloudOpacity;

    // Combinam suprafata iluminata + norii + luminile oraselor noaptea
    vec3 finalSurface = mix(surfaceColor, vec3(0.98, 0.99, 1.0), cloudMask);
    vec3 litColor = finalSurface * vColor + vec3(1.0, 0.82, 0.45) * cityLights * 1.4;

    FragColor = vec4(litColor, 1.0);
}