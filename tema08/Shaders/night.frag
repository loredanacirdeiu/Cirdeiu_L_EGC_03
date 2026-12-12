#version 330 core

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;
in vec2 vUV;

uniform vec3 uViewPos;

// Luna (directionala, fara atenuare)
uniform vec3 uMoonDir;
uniform vec3 uMoonColor;
uniform float uMoonIntensity;

// Felinare (punctiforme, cu atenuare)
const int MAX_LAMPS = 4;
uniform int uLampCount;
uniform vec3 uLampPos[MAX_LAMPS];
uniform vec3 uLampColor[MAX_LAMPS];
uniform float uLampIntensity[MAX_LAMPS];
uniform vec3 uLampAttenuation; // (kc, kl, kq)

// Lanterna (spot legata de camera)
uniform vec3 uSpotPos;
uniform vec3 uSpotDir;
uniform vec3 uSpotColor;
uniform float uSpotIntensity;
uniform float uInnerCutoff; // cos(unghiInterior)
uniform float uOuterCutoff; // cos(unghiExterior)

// Material si setari
uniform float uKa;
uniform float uKd;
uniform float uKs;
uniform float uShininess;
uniform bool uBlinn;
uniform vec3 uEmission;

out vec4 FragColor;

vec3 shade(vec3 N, vec3 V, vec3 L, vec3 lightColor)
{
    float diff = max(dot(N, L), 0.0);
    float spec = 0.0;

    if (diff > 0.0)
    {
        if (uBlinn)
        {
            vec3 H = normalize(L + V);
            spec = pow(max(dot(N, H), 0.0), 4.0 * uShininess);
        }
        else
        {
            vec3 R = reflect(-L, N);
            spec = pow(max(dot(R, V), 0.0), uShininess);
        }
    }

    return uKd * diff * vBase * lightColor + uKs * spec * lightColor;
}

void main()
{
    vec3 N = normalize(vNormal);
    vec3 V = normalize(uViewPos - vWorldPos);

    // 1. Ambienta slaba de noapte
    vec3 totalLight = uKa * vBase * (0.35 * uMoonColor + vec3(0.15));

    // 2. Luna (lumină directionala: L = normalize(-uMoonDir))
    vec3 moonL = normalize(-uMoonDir);
    totalLight += uMoonIntensity * shade(N, V, moonL, uMoonColor);

    // 3. Felinarele (punctiforme cu atenuare)
    for (int i = 0; i < MAX_LAMPS; i++)
    {
        if (i >= uLampCount) break;

        vec3 toLamp = uLampPos[i] - vWorldPos;
        float d = length(toLamp);
        vec3 L = (d > 1e-5) ? (toLamp / d) : vec3(0.0, 1.0, 0.0);

        float att = 1.0 / (uLampAttenuation.x + uLampAttenuation.y * d + uLampAttenuation.z * d * d);
        totalLight += att * uLampIntensity[i] * shade(N, V, L, uLampColor[i]);
    }

    // 4. Lanterna (spot dinspre camera)
    if (uSpotIntensity > 0.0)
    {
        vec3 toSpot = uSpotPos - vWorldPos;
        float dSpot = length(toSpot);
        vec3 Lspot = (dSpot > 1e-5) ? (toSpot / dSpot) : vec3(0.0, 1.0, 0.0);
        vec3 spotDir = normalize(uSpotDir);

        // -Lspot este directia dinspre lanterna spre fragment
        float theta = dot(-Lspot, spotDir);
        float spotFactor = smoothstep(uOuterCutoff, uInnerCutoff, theta);
        float attSpot = 1.0 / (1.0 + 0.045 * dSpot + 0.0075 * dSpot * dSpot);

        totalLight += spotFactor * attSpot * uSpotIntensity * shade(N, V, Lspot, uSpotColor);
    }

    totalLight += uEmission;
    FragColor = vec4(totalLight, 1.0);
}
