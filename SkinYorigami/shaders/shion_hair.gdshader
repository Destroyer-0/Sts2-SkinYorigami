shader_type canvas_item;

// 下端接回原画，只有向左上方延伸的发梢随风摆动。
uniform float sway : hint_range(0.0, 1.5) = 1.0;

void vertex() {
	vec2 p = VERTEX;
	float free_end = 1.0 - smoothstep(132.0, 274.0, p.y);
	float tip = free_end * (1.0 - smoothstep(108.0, 194.0, p.x));
	float phase = TAU * TIME / 3.6 - 2.2 * free_end - 0.75 * tip;
	float wave = sin(phase) + 0.18 * sin(2.0 * phase + 0.6);
	VERTEX.x += sway * (4.5 * free_end + 3.5 * tip) * wave;
	VERTEX.y += sway * (0.8 * free_end + 4.6 * tip) * cos(phase);
}
