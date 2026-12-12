Shader "Custom/FrameCopy"
{
	Properties
	{
		_MainTex ("Main Texture", 2D) = "white" {}
		_TargetTex("Target Texture", 2D) = "white" {}
	}
	SubShader
	{
		// No culling or depth
		Cull Off ZWrite Off ZTest Always

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				float4 vertex : SV_POSITION;
			};

			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}
			
			sampler2D _MainTex;
			sampler2D _TargetTex;

			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 col = tex2D(_MainTex, i.uv);
				fixed4 col2 = tex2D(_TargetTex, i.uv);
			float alpha = 1 - dot(col.rgb, float3(1, 1, 1));
			alpha = clamp(alpha, 0, 1);
			col.a = alpha;
			//return col * 1.3 + col2 * max(col.a, .5);
			//return col * 1.5 + col2 * max(col.a, .5);
			return col * (1 - col.a) + col2 * col.a;
			

			}
			ENDCG
		}
	}
}
