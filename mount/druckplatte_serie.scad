// Serie 11.12.2026: 12 Clips + 3 Ecken (clip45), um 0/0 zentriert (CuraEngine verschiebt um +100/+100)
x0 = -60.7 + 3.4; y0 = -56.7;
for (i = [0:3], j = [0:2]) translate([x0 + i*32, y0 + j*26, 0]) import("stl/clip45_halter.stl");
for (k = [0:2]) translate([x0 + k*44, y0 + 72 + 8 + 3.4, 0]) import("stl/clip45_ecke.stl");
