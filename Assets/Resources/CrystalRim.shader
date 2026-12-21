Shader "Collector/CrystalRim" {
Properties { _Color ("Color",Color) = (0.05,0.9,0.8,1) }
SubShader { Tags {"RenderType"="Opaque"} Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
fixed4 _Color;
struct a {float4 vertex:POSITION;float3 normal:NORMAL;};
struct v {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;};
v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.n=UnityObjectToWorldNormal(i.normal);o.w=mul(unity_ObjectToWorld,i.vertex).xyz;return o;}
fixed4 frag(v i):SV_Target {float f=pow(1-saturate(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w))),2);return float4(_Color.rgb*(.65+f*2),1);}
ENDCG
} } }