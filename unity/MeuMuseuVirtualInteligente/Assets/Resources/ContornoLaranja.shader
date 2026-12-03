Shader "Museu/ContornoLaranja"
{
    Properties
    {
        _Cor ("Cor", Color) = (1, 0.5, 0, 1)
        _Espessura ("Espessura (m)", Float) = 0.015
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+10" }
        Pass
        {
            Cull Front
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            fixed4 _Cor;
            float _Espessura;

            struct entrada
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct saida
            {
                float4 pos : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            saida vert (entrada v)
            {
                saida o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(saida, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);   // aparece nos dois olhos

                float3 mundo = mul(unity_ObjectToWorld, v.vertex).xyz;
                mundo += UnityObjectToWorldNormal(v.normal) * _Espessura;
                o.pos = UnityWorldToClipPos(mundo);
                return o;
            }

            fixed4 frag (saida i) : SV_Target { return _Cor; }
            ENDCG
        }
    }
}
