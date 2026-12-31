shader_type canvas_item;
render_mode blend_add, unshaded;

uniform float shine : hint_range(0.0, 1.5) = 1.0;
varying vec2 pos;
varying float sweep;

void vertex() {
	pos = VERTEX;
	sweep = 362.0 + (mod(TIME, 5.4) - 1.85) * 68.0;
}

// 沿用原画，反光从抬起的手扫过项链，再到伸出的手。
vec3 glint(vec2 center, vec2 radius, float tilt, vec3 color) {
	vec2 p = pos - center;
	vec2 facet = vec2(p.x - tilt * p.y, p.y) / radius;
	float mask = 1.0 - smoothstep(0.55, 1.0, dot(facet, facet));
	float stripe = 1.0 - smoothstep(0.0, 3.0, abs(pos.x + p.y * 0.52 - sweep));
	vec2 peak = vec2(-min(1.4, radius.x * 0.25), -0.32 * radius.y);
	vec2 d = abs(p - peak);
	float star = max(0.0, 1.0 - min(d.x * 1.4 + d.y * 0.16, d.y * 1.5 + d.x * 0.22));
	star *= 1.0 - smoothstep(0.0, 5.5, abs(center.x + peak.x + 0.52 * peak.y - sweep));
	return mask * (color * stripe + vec3(1.0, 0.98, 0.88) * star);
}

void fragment() {
	vec3 blue = vec3(0.35, 0.57, 0.75);
	vec3 teal = vec3(0.42, 0.65, 0.56);
	vec3 pink = vec3(0.82, 0.36, 0.49);
	vec3 light;
	if (pos.x < 310.0) {
		light = glint(vec2(280.5, 243.0), vec2(5.3, 4.1), -0.45, teal)
			+ glint(vec2(288.3, 249.6), vec2(3.6, 2.4), -0.48, pink)
			+ glint(vec2(292.1, 254.4), vec2(3.4, 1.9), -0.28, blue)
			+ glint(vec2(294.0, 259.1), vec2(3.4, 1.8), -0.52, teal);
	} else if (pos.x > 430.0) {
		light = glint(vec2(456.1, 317.8), vec2(7.1, 5.4), 0.04, teal)
			+ glint(vec2(466.5, 323.6), vec2(2.1, 4.0), -0.21, pink)
			+ glint(vec2(471.6, 326.3), vec2(2.3, 3.0), -0.18, blue);
	} else {
		light = glint(vec2(334.0, 293.0), vec2(4.2, 5.7), -0.91, blue)
			+ glint(vec2(344.7, 302.5), vec2(5.1, 8.0), -0.45, teal)
			+ glint(vec2(361.6, 310.7), vec2(6.4, 10.8), 0.0, teal)
			+ glint(vec2(386.0, 303.3), vec2(5.5, 8.0), 0.49, teal)
			+ glint(vec2(398.4, 292.7), vec2(4.5, 5.8), 0.86, blue);
	}
	COLOR = vec4(light * COLOR.rgb * shine, COLOR.a);
}
