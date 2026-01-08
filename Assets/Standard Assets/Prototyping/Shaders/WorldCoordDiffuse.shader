Shader "Custom/WorldCoord Diffuse" {
Properties {
	_Color ("Main Color", Color) = (1,1,1,1)
	_MainTex ("Base (RGB)", 2D) = "white" {}
	_BaseScale ("Base Tiling", Vector) = (1,1,1,0)
}

SubShader {
	Tags { "RenderType"="Opaque" }
	LOD 150

CGPROGRAM
#pragma surface surf Lambert 

sampler2D _MainTex;

fixed4 _Color;
fixed3 _BaseScale;

struct Input {
	float2 uv_MainTex;
	float3 worldPos;
	float3 worldNormal;

};

void surf (Input IN, inout SurfaceOutput o) {
	fixed4 texXY = tex2D(_MainTex, IN.worldPos.xy * _BaseScale.z);// IN.uv_MainTex);
	fixed4 texXZ = tex2D(_MainTex, IN.worldPos.xz * _BaseScale.y);// IN.uv_MainTex);
	fixed4 texYZ = tex2D(_MainTex, IN.worldPos.yz * _BaseScale.x);// IN.uv_MainTex);
	fixed3 mask = fixed3(
		dot (IN.worldNormal, fixed3(0,0,1)),
		dot (IN.worldNormal, fixed3(0,1,0)),
		dot (IN.worldNormal, fixed3(1,0,0)));
	
	fixed4 tex = 
		texXY * abs(mask.x) +
		texXZ * abs(mask.y) +
		texYZ * abs(mask.z);
	fixed4 c = tex * _Color;
	o.Albedo = c.rgb;
}
ENDCG
}

FallBack "Diffuse"
}

Shader "Custom/TextureSwitch"
{
    Properties
    {
        _MainTexA("Texture A", 2D) = "white" {}
        _MainTexB("Texture B", 2D) = "white" {}
        _NoiseTex("Noise Texture", 2D) = "white" {}
        _Tiling("Tiling", Float) = 40
    }
        SubShader
        {
            Tags { "RenderType" = "Opaque" }
            LOD 200

            CGPROGRAM
            #pragma surface surf Lambert

            sampler2D _MainTexA;
            sampler2D _MainTexB;
            sampler2D _NoiseTex;
            float _Tiling;

            struct Input
            {
                float2 uv_MainTexA;
                float2 uv_MainTexB;
            };

            void surf(Input IN, inout SurfaceOutput o)
            {
                float4 noise = tex2D(_NoiseTex, IN.uv_MainTexA * _Tiling);
                float4 colorA = tex2D(_MainTexA, IN.uv_MainTexA * _Tiling);
                float4 colorB = tex2D(_MainTexB, IN.uv_MainTexB * _Tiling);

                float t = noise.r; // Use the red channel of the noise texture as the threshold value

                // Step function to assign texture A or B based on the threshold value
                float4 finalColor = step(0.5, t) * colorB + step(t, 0.5) * colorA;

                o.Albedo = finalColor.rgb;
                o.Alpha = finalColor.a;
            }
            ENDCG
        }
            FallBack "Diffuse"
}