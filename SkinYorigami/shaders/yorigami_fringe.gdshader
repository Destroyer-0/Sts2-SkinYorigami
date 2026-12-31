shader_type canvas_item;

uniform bool shion = false;
uniform float period : hint_range(1.0, 10.0) = 5.4;
uniform float amplitude : hint_range(0.0, 3.0) = 1.2;
uniform float phase = 0.0;

// 原画坐标建网，UV 保持原位。第二排为发根，第四排到达发尖。
void vertex() {
	vec2 p = VERTEX;
	float center = shion ? 536.0 : 350.0;
	float depth;
	float edge;
	if (shion) {
		depth = (p.y - 47.0 + 0.22 * (p.x - center)) / 30.0;
		// 鼻梁旁的小眼睛和外侧长发附近收住。
		edge = smoothstep(501.0, 518.0, p.x) * (1.0 - smoothstep(559.0, 574.0, p.x));
		edge *= 1.0 - 0.65 * smoothstep(536.0, 547.0, p.x);
	} else {
		depth = (p.y - 201.0) / mix(33.0, 23.0, smoothstep(316.0, 338.0, p.x));
		edge = smoothstep(300.0, 316.0, p.x) * (1.0 - smoothstep(375.0, 392.0, p.x));
	}
	float weight = pow(clamp(depth, 0.0, 1.0), 1.65) * edge;
	float wind = TAU * TIME / period + phase - (p.x - center) * 0.009;
	VERTEX.x += amplitude * weight * sin(wind);
}
