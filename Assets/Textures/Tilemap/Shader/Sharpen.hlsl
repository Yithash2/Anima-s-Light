//UNITY_SHADER_NO_UPGRADE
#ifndef MYHLSLINCLUDE_INCLUDED
#define MYHLSLINCLUDE_INCLUDED

void SharpenTexture_float(
    UnityTexture2D Texture,
    float2 UV,
    float Strength,
    out float4 Out
)
{
    float2 texelSize = Texture.texelSize.xy;

    // Sample surrounding pixels
    float4 center = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV
    );

    float4 top = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV + float2(0, texelSize.y)
    );

    float4 bottom = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV - float2(0, texelSize.y)
    );

    float4 left = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV - float2(texelSize.x, 0)
    );

    float4 right = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV + float2(texelSize.x, 0)
    );

    // Sharpening kernel
    float4 sharpened = center * 5.0
                     - top
                     - bottom
                     - left
                     - right;

    // Blend original and sharpened texture
    Out = lerp(center, sharpened, Strength);
}

void PixelArtSharpen_float(
    UnityTexture2D Texture,
    float2 UV,
    float Strength,
    out float4 Out
)
{
    float2 texel = Texture.texelSize.xy;

    float4 center = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV
    );

    float4 up = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV + float2(0, texel.y)
    );

    float4 down = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV - float2(0, texel.y)
    );

    float4 left = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV - float2(texel.x, 0)
    );

    float4 right = SAMPLE_TEXTURE2D(
        Texture.tex,
        Texture.samplerstate,
        UV + float2(texel.x, 0)
    );

    // Laplacian sharpening
    float4 edge = center * 4.0 - up - down - left - right;

    float4 sharpened = center + edge * Strength;

    // Prevent excessive color overshoot
    Out = saturate(sharpened);
    Out.a = center.a;
}

float4 RGBToHSV(float4 RGB)
{
    float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    float4 p = lerp(float4(RGB.bg, K.w, K.z), float4(RGB.gb, K.x, K.y), step(RGB.b, RGB.g));
    float4 q = lerp(float4(p.xyw, RGB.r), float4(RGB.r, p.yzx), step(p.x, RGB.r));

    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    float3 hsv = float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);

    return float4(hsv, RGB.w);
}

float4 HSVToRGB(float4 HSV)
{
    float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);

    float3 p = abs(frac(HSV.xxx + K.xyz) * 6.0 - K.www);

    return float4(lerp(K.xxx, saturate(p - K.xxx), HSV.y) * HSV.z, HSV.w);
}

void GetNearestColor_float(float4 Color, float3 preferance ,float numberOfColors, UnityTexture2D palette, out float4 Out) {
    Color = RGBToHSV(Color);
    float min_diff = 100.0;
    float4 nearest_color = Color;
    for (int i = 0; i < numberOfColors; i++) {
        float4 curentColorInPalette =  RGBToHSV(SAMPLE_TEXTURE2D(
        palette.tex,
        palette.samplerstate,
        float2(i/numberOfColors.x, 0)
        ));
        
        float curr_dist = distance(curentColorInPalette * preferance, Color);
        if (curr_dist < min_diff) {
            min_diff = curr_dist;
            nearest_color = curentColorInPalette;
        }
    }
    Out = HSVToRGB(nearest_color);
}

#endif