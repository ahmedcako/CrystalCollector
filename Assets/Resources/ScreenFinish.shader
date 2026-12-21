Shader "Collector/ScreenFinish" {
Properties { _MainTex ("Source",2D)="white" {} }
SubShader { Cull Off ZWrite Off ZTest Always Pass {
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
fixed4 frag(v2f_img i):SV_Target {
float3 c=tex2D(_MainTex,i.uv).rgb;
c=pow(max(c,0),0.88);
c=c/(1+c*.25);
float vignette=saturate(1.1-dot(i.uv-.5,i.uv-.5)*.55);
return float4(c*vignette,1);
}
ENDCG
} } }
