Shader "Custom/ChromaticAberration"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_RedShift ("Red Shift", Float) = .00
		_BlueShift("Blue Shift", Float) = .01
		_GreenShift("Green Shift", Float) = .02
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
			float _RedShift;
			float _GreenShift;
			float _BlueShift;

			float4 _MainTex_TexelSize;
			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 colR = tex2D(_MainTex, i.uv + float2(_RedShift, _RedShift));
				fixed4 colG  = tex2D(_MainTex, i.uv + float2(_GreenShift, _GreenShift));
				fixed4 colB  = tex2D(_MainTex, i.uv + float2(_BlueShift, _BlueShift));
		
				fixed4 finalCol = fixed4(colR.r, colG.g, colB.b, colR.a);
				return finalCol;
			}
			ENDCG
		}
	}
}
