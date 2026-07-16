Shader "Asteroids/SeamlessWrapShader"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ScreenBounds ("Screen Bounds", Vector) = (20, 15, 0, 0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "PreviewType"="Plane" }
        LOD 100

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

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
                float2 gridOffset : TEXCOORD1; // The offset (-1 to 1) for the ghost wrap
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _Color;
            float4 _ScreenBounds;

            v2f vert (appdata v)
            {
                v2f o;
                o.uv = v.uv;

                // 1. Transform local vertex to world space
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);

                // 2. Add the wrap offset in WORLD space
                worldPos.xy += v.gridOffset * _ScreenBounds.xy;

                // 3. Transform world space back to clip space
                o.vertex = mul(UNITY_MATRIX_VP, worldPos);
                
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Simple texture sample! All wrapping logic is handled by the GPU vertex offsets.
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;
                return col;
            }
            ENDCG
        }
    }
}
