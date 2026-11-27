shader_type canvas_item;
render_mode unshaded;

// Native STS2 character-select fade-out: threshold runs from 0.2 to 1.0.
uniform float threshold : hint_range(0.0, 1.0) = 0.0;
uniform float threshold_start : hint_range(0.0, 0.9) = 0.2;

uniform float flame_count : hint_range(4.0, 32.0, 1.0) = 12.0;
uniform float flame_height : hint_range(0.0, 0.5) = 0.22;
uniform float flame_distortion : hint_range(0.0, 0.75) = 0.30;
uniform float flame_speed : hint_range(0.0, 20.0) = 8.0;
uniform float edge_softness : hint_range(0.0005, 0.01) = 0.002;

void fragment() {
    float progress = clamp((threshold - threshold_start) / (1.0 - threshold_start), 0.0, 1.0);
    float alpha = 0.0;

    if (progress >= 1.0) {
        alpha = 1.0;
    } else if (progress > 0.0) {
        float height = 1.0 - UV.y;

        // One shared, linear burn front: no tapestry timing or catch-up.
        float front = mix(-edge_softness, 1.0 + edge_softness, progress);
        float phase = progress * flame_speed;

        // Bend the flame tongues with one sine, driven by transition progress.
        float x = UV.x * flame_count;
        x += sin((height - front) * 16.0 - phase) * flame_distortion;

        // Pointed tongues; multiplication replaces pow and noise sampling.
        float tongue = 1.0 - abs(fract(x) * 2.0 - 1.0);
        tongue *= tongue;
        tongue *= tongue;

        // Cheap, fixed height variation between individual tongues.
        float variation = mix(0.45, 1.0, fract(floor(x) * 0.618034 + 0.37));
        float ignition = min(progress * 10.0, 1.0);
        front += tongue * variation * flame_height * ignition;

        // Pure black behind the burn front, with a narrow antialiased edge.
        alpha = 1.0 - smoothstep(-edge_softness, edge_softness, height - front);
    }

    COLOR = vec4(0.0, 0.0, 0.0, alpha);
}
