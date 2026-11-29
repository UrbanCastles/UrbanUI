// Edge refraction and rim light for LiquidGlass.
// Build: dotnet run --project tools\ShaderBuild -- src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.hlsl
// Profile ps_2_0, entry point main. All lengths are in DIPs.

sampler2D input : register(s0);
float4 geometry : register(c0); // layer width, layer height, glass half width, glass half height
float4 shape : register(c1);    // bezel width, refraction depth, device pixel size, rim intensity
float4 radii : register(c2);    // top left, top right, bottom right, bottom left

float4 main(float2 uv : TEXCOORD) : COLOR
{
    // Offset from the glass center and the radius of the nearest corner.
    float2 p = (uv - 0.5) * geometry.xy;
    float2 side = (p.y < 0) ? radii.xy : radii.wz;
    float r = (p.x < 0) ? side.x : side.y;

    // Rounded rectangle distance: negative inside the glass.
    float2 q = abs(p) - geometry.zw + r;
    float2 outer = max(q, 0);
    float len = length(outer);
    float d = len + min(max(q.x, q.y), 0) - r;

    // Outward normal: radial in the corners, the dominant axis elsewhere.
    float2 axis = (q.x > q.y) ? float2(1, 0) : float2(0, 1);
    float2 n = (min(q.x, q.y) > 0) ? outer / max(len, 0.0001) : axis;
    n *= (p < 0) ? float2(-1, -1) : float2(1, 1);

    // Circular bevel: full bend at the edge, none past the bezel. Sample toward the center.
    float t = saturate(-d / shape.x);
    float f = 1 - sqrt(t * (2 - t));
    float2 uv2 = uv - n * (shape.y * f) / geometry.xy;
    float4 c = tex2D(input, uv2);

    // Sheen on the bezel, lit from the top left with a weaker reflection opposite.
    float s = dot(n, float2(-0.7071, -0.7071));
    float k = 1 - t;
    float lit = saturate(s);
    float back = saturate(-s);
    float h = shape.w * k * k * k * (0.35 * lit * lit + 0.15 * back * back);
    c = c * (1 - h) + h;

    // Anti-aliased shape edge.
    c *= saturate(0.5 - d / shape.z);
    return c;
}
