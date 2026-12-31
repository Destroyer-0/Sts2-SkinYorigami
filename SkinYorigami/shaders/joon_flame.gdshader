shader_type canvas_item;

uniform float sway : hint_range(0.0, 1.5) = 1.0;
uniform float glow : hint_range(0.0, 1.5) = 1.0;

varying vec4 tint;
varying float phase;

void vertex() {
	tint = COLOR;
	phase = TAU * TIME / 3.6;
}

float warmth(vec4 art) {
	return smoothstep(0.05, 0.36, art.r - 0.65 * art.b) * art.a;
}

// 沿火舌的走向分配位移，向边缘平滑收住。
float tongue(vec2 p, vec2 start, vec2 end, float radius) {
	vec2 axis = end - start;
	vec2 d = p - start - axis * clamp(dot(p - start, axis) / dot(axis, axis), 0.0, 1.0);
	return 1.0 - smoothstep(radius, radius + 10.0, length(d));
}

void fragment() {
	vec2 p = UV * vec2(640.0, 360.0);
	float height = clamp((360.0 - p.y) / 90.0, 0.0, 1.0);
	float weight = max(tongue(p, vec2(157.0, 347.0), vec2(195.0, 309.0), 16.0),
			tongue(p, vec2(192.0, 299.0), vec2(225.0, 269.0), 6.0));
	weight = max(weight, tongue(p, vec2(213.0, 304.0), vec2(246.0, 325.0), 14.0));
	weight = max(weight, 0.65 * tongue(p, vec2(232.0, 296.0), vec2(239.0, 292.0), 5.0));
	float upper = smoothstep(208.0, 217.0, p.x) * (1.0 - smoothstep(233.0, 245.0, p.x));
	weight *= mix(upper, 1.0, smoothstep(289.0, 299.0, p.y));
	weight *= 1.0 - smoothstep(249.0, 258.0, p.x);
	weight *= 1.0 - smoothstep(568.0, 582.0, p.x + p.y);
	float wave = phase * 2.0 - height * 5.0 - (p.x - 195.0) * 0.055;
	vec2 shift = vec2(3.8 * sin(wave) + 1.2 * sin(phase * 5.0 - height * 7.0),
			3.6 * cos(wave) + 1.0 * sin(phase * 3.0 + p.x * 0.09));
	shift *= sway * weight * smoothstep(0.0, 1.0, height) * smoothstep(264.0, 270.0, p.y);
	// 与头发交叠处只带动火芯，悬空的火尖和底部火焰可以自由摆动。
	vec2 dx = vec2(2.0 * TEXTURE_PIXEL_SIZE.x, 0.0);
	vec2 dy = vec2(0.0, 2.0 * TEXTURE_PIXEL_SIZE.y);
	float inner = warmth(texture(TEXTURE, UV)) * 0.25 * (
			warmth(texture(TEXTURE, UV - dx)) + warmth(texture(TEXTURE, UV + dx))
			+ warmth(texture(TEXTURE, UV - dy)) + warmth(texture(TEXTURE, UV + dy)));
	float base = smoothstep(318.0, 332.0, p.y) * (1.0 - smoothstep(195.0, 217.0, p.x));
	float free_end = max(1.0 - smoothstep(271.0, 278.0, p.y), base);
	shift *= mix(0.46 * inner, 1.0, free_end);
	vec4 art = texture(TEXTURE, UV - shift * TEXTURE_PIXEL_SIZE);
	float flame = smoothstep(0.64, 0.9, art.r) * smoothstep(0.035, 0.16, art.r - art.b) * art.a;
	float pulse = 0.5 + 0.5 * sin(phase * 4.0 - 9.0 * height - p.x * 0.06);
	art.rgb += glow * flame * weight * vec3(0.035, 0.14, 0.09) * pulse;
	COLOR = art * tint;
}
