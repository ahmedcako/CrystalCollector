Shader "Collector/Flow" {
Properties { _MainTex ("Texture",2D)="white" {} _Color ("Tint",Color)=(0.1,0.7,0.9,1) }
SubShader { Tags {"RenderType"="Opaque"} Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;float4 _MainTex_ST;float4 _Color;
struct a {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
struct v {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=TRANSFORM_TEX(i.uv,_MainTex)+float2(_Time.y*.15,0);return o;}
fixed4 frag(v i):SV_Target{return tex2D(_MainTex,i.uv)*_Color;}
ENDCG
} } }