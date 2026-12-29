// What everything in space shares: how the world bends, the glow where the track vanishes, and the haze on everything
// far away. Sky.shader draws the glow, the world sinks into the same glow with its distance, so far things take on the
// color of the sky behind them.
// The color of the glow and where the haze begins and ends are the fog of the scene: Window > Rendering > Lighting >
// Environment, with Mode on Linear.
#ifndef ANIMO_SPACE_INCLUDED
#define ANIMO_SPACE_INCLUDED

// At the end of the fog, this much of a thing is haze.
static const float k_MostHaze = 0.7;

// Space without any glow, almost black.
static const float3 k_Darkness = float3(0.0011, 0.0013, 0.0021);

// How far a point sinks as the world bends down in front of the camera: with the square of its distance along the
// track. Every pass of a shader has to bend the same, or shadows and depth do not line up with what is visible. The
// curvature is a property of the materials, as some things stay straight.
float GetBend(float3 positionWS, float curvature)
{
    float depth = positionWS.z - _WorldSpaceCameraPos.z;
    return depth * depth * curvature;
}

// From 0 to 1. The world bends down, so the track vanishes a bit below the horizon.
float GetGlow(float3 direction)
{
    float glow = exp2(40.0 * (dot(direction, float3(0.0, -0.2028, 0.9792)) - 1.0));
    float core = glow * glow;
    return glow * (0.65 + 0.35 * core * core);
}

// The haze in front of a point, for color * (1 - haze.a) + haze.rgb. Beside the track (from 9 to 26 units away from it)
// it lies as deep as something 110 units further away, so the rocks there do not look like obstacles.
half4 GetHaze(float3 fromCamera, float besideTrack)
{
    float distance = length(fromCamera);
    float depth    = distance + 110.0 * smoothstep(9.0, 26.0, besideTrack);
    float amount   = k_MostHaze * (1.0 - saturate(depth * unity_FogParams.z + unity_FogParams.w));
    float3 color   = unity_FogColor.rgb * GetGlow(fromCamera / distance) + k_Darkness;
    return half4(color * amount, amount);
}

#endif
