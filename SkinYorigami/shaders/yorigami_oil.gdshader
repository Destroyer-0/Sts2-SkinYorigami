shader_type canvas_item;

// 油滴按各自的重心整体浮动、旋转，保持原画的轮廓和反光。
uniform vec2 pivot;
uniform vec2 drift;
uniform float tilt_degrees = 6.0;
uniform float period : hint_range(1.0, 10.0) = 3.6;
uniform float phase = 0.0;

void vertex() {
	float t = TAU * TIME / period + phase;
	float angle = radians(tilt_degrees) * sin(t + 0.65);
	float c = cos(angle);
	float s = sin(angle);
	VERTEX = pivot + mat2(vec2(c, s), vec2(-s, c)) * (VERTEX - pivot);
	VERTEX += drift * vec2(cos(t), sin(t));
}
