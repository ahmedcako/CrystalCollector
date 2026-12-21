Shader "Collector/BlinnPhong" {
Properties { _Color ("Color", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _Gloss ("Gloss", Range(1,128)) = 32 }
SubShader { Tags { "RenderType"="Opaque" } Pass {
Tags { "LightMode"="ForwardBase" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "Lighting.cginc"
sampler2D _MainTex; float4 _MainTex_ST; fixed4 _Color; float _Gloss;
struct app { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
struct vary { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 world:TEXCOORD1; float2 uv:TEXCOORD2; };
vary vert(app v){vary o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);o.uv=TRANSFORM_TEX(v.uv,_MainTex);return o;}
fixed4 frag(vary i):SV_Target {float3 n=normalize(i.n);float3 l=normalize(_WorldSpaceLightPos0.xyz);float3 v=normalize(_WorldSpaceCameraPos-i.world);float3 h=normalize(l+v);float d=saturate(dot(n,l));float s=pow(saturate(dot(n,h)),_Gloss);float3 basecol=tex2D(_MainTex,i.uv).rgb*_Color.rgb;return float4(basecol*(UNITY_LIGHTMODEL_AMBIENT.rgb+_LightColor0.rgb*d)+_LightColor0.rgb*s,1);}
ENDCG
} } Fallback "Standard" }