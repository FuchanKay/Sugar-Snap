#if OPENGL
	#define SV_POSITION POSITION
	#define VS_SHADERMODEL vs_3_0
	#define PS_SHADERMODEL ps_3_0
#else
	#define VS_SHADERMODEL vs_4_0_level_9_1
	#define PS_SHADERMODEL ps_4_0_level_9_1
#endif

#define MAX_TOGGLEABLES 50

Texture2D ExploredTexture;

float2 PlayerPosition;
float2 ScreenSize;
float Radius;
float FadeWidth;

int ToggleableCount;
float2 ToggleablePositions[MAX_TOGGLEABLES];
float ToggleableRadius;

// Samples each pixel at a position (U, V)
sampler2D ExploredSampler = sampler_state
{
    Texture = <ExploredTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};

struct VertexShaderOutput
{
	float4 Position : SV_POSITION;
	float4 Color : COLOR0;
	float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
	float2 pixelPosition = input.TextureCoordinates * ScreenSize;

	float currentReveal = 1.0 - saturate((distance(pixelPosition, PlayerPosition) - Radius) / FadeWidth);
	float explored = tex2D(ExploredSampler, input.TextureCoordinates).r;

	float reveal = max(explored, currentReveal);

	[unroll]
	for (int i = 0; i < MAX_TOGGLEABLES; i++) {
		if (i < ToggleableCount) {
			float toggleReveal = 1.0 - saturate((distance(pixelPosition, ToggleablePositions[i]) - ToggleableRadius) / FadeWidth);
			reveal = max(reveal, toggleReveal);
		}
	}

	return float4(0, 0, 0, 1.0 - reveal);
}

technique SpriteDrawing
{
	pass P0
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
};