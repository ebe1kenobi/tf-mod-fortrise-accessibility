// Silhouette : la forme d'un sprite remplie d'une couleur unie.
//
// Le jeu dessine le contour noir de ses archers en teintant chaque partie en noir :
// une teinte multiplie les couleurs, elle ne peut donc donner que du noir. Pour un
// contour de COULEUR il faut ignorer les couleurs du sprite et ne garder que sa forme -
// son alpha. C'est tout ce que fait ce shader.
//
// Pixel shader seul (le SpriteBatch de FNA garde sa passe de sommets) ; la couleur
// voulue arrive par la couleur de sommet, celle qu'on passe au dessin. Alpha
// premultiplie, comme le reste du jeu. Compiler en fx_2_0 : voir build.bat.

sampler2D Source : register(s0);

float4 SilhouettePS(float4 color : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float a = tex2D(Source, uv).a * color.a;
    return float4(color.rgb * a, a);
}

technique Silhouette
{
    pass P0 { PixelShader = compile ps_3_0 SilhouettePS(); }
}
