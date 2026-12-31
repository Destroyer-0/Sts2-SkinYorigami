shader_type canvas_item;

uniform bool blink = true;
uniform float ribbon_sway : hint_range(0.0, 1.5) = 1.0;

varying vec4 tint;
varying vec2 lids;
varying vec3 ribbon;

// 闭眼较快，稍作停留再睁开。
float close_eye(float t) {
	return smoothstep(0.0, 0.075, t) * (1.0 - smoothstep(0.115, 0.235, t));
}

void vertex() {
	tint = COLOR;
	float wind = TAU * TIME / 3.6;
	ribbon = ribbon_sway * sin(vec3(wind - 0.85, wind - 0.28, wind - 1.1));
	float a = mod(TIME, 12.0);
	float b = mod(TIME, 15.0);
	lids = blink ? vec2(
			close_eye(a - 1.4) + close_eye(a - 5.8) + close_eye(a - 6.13) + close_eye(a - 9.5),
			close_eye(b - 2.9) + close_eye(b - 7.1) + close_eye(b - 12.6)) : vec2(0.0);
}

// 在每只眼睛自身的坐标系中绘制上下眼睑与睫毛，保留虹膜大小。
vec2 eye_space(vec2 p, vec2 axis) {
	return vec2(dot(p, axis), dot(p, vec2(-axis.y, axis.x)));
}

float falloff(vec2 p, vec2 center, vec2 radius) {
	vec2 d = (p - center) / radius;
	return 1.0 - smoothstep(0.1, 1.0, dot(d, d));
}

// 以结心为轴轻摆，靠近相邻的头发和帽檐时逐渐收住。
vec2 hat_offset(vec2 p) {
	vec2 arm = p - vec2(315.0, 175.0);
	float left = falloff(p, vec2(301.0, 169.0), vec2(18.0, 17.0));
	vec2 offset = vec2(arm.y, -arm.x) * 0.067 * left * ribbon.x;
	arm = p - vec2(416.0, 204.0);
	float upper = falloff(p, vec2(405.0, 188.0), vec2(15.0, 16.0));
	float outer = falloff(p, vec2(435.0, 214.0), vec2(21.0, 14.0));
	offset += vec2(arm.y, -arm.x) * (0.063 * upper * ribbon.y + 0.061 * outer * ribbon.z);
	// 绕到卷发后面的长缎带稍晚跟上，避开上方火焰和下方发卷。
	float arch = falloff(p, vec2(451.0, 183.0), vec2(32.0, 11.0));
	float tail = falloff(p, vec2(510.0, 227.0), vec2(17.0, 19.0));
	offset += vec2(0.16, 0.78) * arch * ribbon.y + vec2(1.05, -0.28) * tail * ribbon.z;
	return offset;
}

vec3 eyelid(vec3 color, vec2 p, float amount, float radius, vec3 upper, vec3 lower, float wing) {
	float x = p.x / radius;
	vec3 curve = vec3(1.0, x, x * x);
	float top = dot(upper, curve);
	float bottom = dot(lower, curve);
	float cover = 1.0 - smoothstep(radius - 1.0, radius + 0.75, abs(p.x));
	cover *= smoothstep(top - 1.2, top + 0.9, p.y) * (1.0 - smoothstep(bottom, bottom + 1.0, p.y));
	float seam = 4.4 - min(4.5, radius * 0.42) * x * x - 1.1 * wing * x;
	float lid = mix(top, seam, amount);
	float gap = mix(bottom, seam, amount);
	float skin = 1.0 - smoothstep(lid - 0.5, lid + 0.5, p.y) * (1.0 - smoothstep(gap - 0.5, gap + 0.5, p.y));
	vec3 tone = mix(vec3(0.92, 0.70, 0.64), vec3(0.995, 0.92, 0.83), smoothstep(top, top + 7.0, p.y));
	color = mix(color, tone, cover * skin * smoothstep(0.0, 0.24, amount));
	float width = (1.45 + 0.56 * x * wing) * (1.0 - 0.6 * x * x);
	float lash = 1.0 - smoothstep(width - 0.6, width + 0.6, abs(p.y - lid));
	return mix(color, vec3(0.048, 0.022, 0.038), lash * cover * smoothstep(0.0, 0.2, amount));
}

void fragment() {
	vec2 p = UV * vec2(640.0, 360.0);
	vec2 motion = vec2(0.0);
	if (p.x > 282.0 && p.x < 528.0 && p.y > 150.0 && p.y < 247.0) {
		motion += hat_offset(p);
	}
	vec4 art = texture(TEXTURE, UV + motion * TEXTURE_PIXEL_SIZE);
	if (lids.x > 0.0 && distance(p, vec2(358.0, 232.0)) < 43.0) {
		vec2 left = eye_space(p - vec2(337.0, 230.0), vec2(0.905, 0.426));
		vec2 right = eye_space(p - vec2(377.5, 236.0), vec2(0.982, -0.189));
		// 眼角贴着鬓发，沿发际收窄眼睑。
		left.x = (left.x + 0.7 - 0.21 * left.y) / max(0.6, 1.0 - 0.021 * left.y);
		art.rgb = eyelid(art.rgb, left, lids.x, 10.0, vec3(-11.4, 1.2, 5.3), vec3(11.4, 0.0, -6.5), -1.0);
		art.rgb = eyelid(art.rgb, right, lids.x, 15.1, vec3(-12.7, 2.8, 2.1), vec3(10.7, -6.6, -8.5), 1.0);
	}
	if (lids.y > 0.0 && distance(p, vec2(542.0, 80.0)) < 34.0) {
		vec2 eyes = eye_space(p - vec2(530.0, 86.0), vec2(0.802, -0.597));
		art.rgb = eyelid(art.rgb, eyes + vec2(3.4, 0.0), lids.y, 9.8, vec3(-4.3, 0.0, 2.0), vec3(11.5, 3.0, -5.2), -1.0);
		vec2 far_eye = eyes - vec2(26.8, 1.5);
		far_eye.x += 0.12 * far_eye.y;
		art.rgb = eyelid(art.rgb, far_eye, lids.y, 3.7, vec3(-6.0, 1.0, 2.0), vec3(10.5, 0.0, -2.0), 1.0);
	}
	COLOR = art * tint;
}
