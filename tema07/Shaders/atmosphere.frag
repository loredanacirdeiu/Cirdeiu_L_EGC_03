#version 330 core

in vec3 vColor;
in vec2 vUV;
in vec3 vLocalPos;

uniform bool uShowUV;
uniform vec3 uAtmoColor;

out vec4 FragColor;

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    // Efect Fresnel simplu folosind intensitatea luminii/normalei
    // Marginea sferei are un halou albastrui delicat
    float rim = 1.0 - clamp(dot(normalize(vLocalPos), normalize(vec3(0.0, 0.2, 1.0))), 0.0, 1.0);
    float alpha = pow(rim, 3.0) * 0.55;

    FragColor = vec4(uAtmoColor, alpha);
}