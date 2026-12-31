shader_type canvas_item;

// 各层缎带的局部原点都在结心，后层的阴影沿用同一旋转。
uniform bool upper_loop = false;
uniform float swing_degrees : hint_range(0.0, 8.0) = 4.3;
uniform float phase = 0.0;
uniform float period : hint_range(1.0, 10.0) = 3.6;

void vertex() {
	float angle = radians(swing_degrees) * sin(TAU * TIME / period + phase);
	float c = cos(angle);
	float s = sin(angle);
	vec2 turned = mat2(vec2(c, s), vec2(-s, c)) * VERTEX;
	if (upper_loop) {
		// 上半边被贴图顶边截断。固定顶边高度和接缝，只让中间的褶皱上下摆动。
		float y = VERTEX.y + 34.0;
		float weight = (1.0 - smoothstep(9.0, 19.0, y)) * (1.0 - smoothstep(27.0, 38.0, VERTEX.x));
		weight *= smoothstep(-60.0, -44.0, VERTEX.x);
		turned = mix(VERTEX, turned, weight * vec2(1.0, smoothstep(0.0, 9.0, y)));
	}
	VERTEX = turned;
}
