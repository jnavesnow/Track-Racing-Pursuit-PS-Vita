Shader "Hidden/Amplify Motion/SkinnedVectorsMobile"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            SetTexture [_MainTex]
            {
                Combine texture
            }
        }
    }
    Fallback "Mobile/Diffuse"
}