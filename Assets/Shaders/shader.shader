Shader "Test/Shader"
{
    Properties {
        _Color("Test Color", color) = (1,1,1,1)
        _MainTexture("Main Texture", 2D) = "white" {}
    }

    SubShader {
        Tags {
            "RenderType"="Opaque"
        }
        LOD 100

        Pass {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTexture;
            float4 _MainTexture_ST;

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                // return col;
                // fixed4 textureColor = tex2d(_MainTexture, i.uv);
                fixed4 col = fixed4(i.uv, 0, 1);
                // return textureColor
                return col;
            }

            ENDCG
        }
    }
}