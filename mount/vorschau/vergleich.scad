// Vergleichsansicht der gerenderten STL-Teile (nur Ansicht)
color("SteelBlue")  translate([0, 0, 0])    import("../stl/clip45_halter.stl");
color("Orange")     translate([45, 0, 0])   import("../stl/flach_halter.stl");
color("SeaGreen")   translate([90, -40, 0]) import("../stl/schiene_halter.stl");
color("SteelBlue")  translate([0, 45, 0])   import("../stl/clip45_ecke.stl");
color("Orange")     translate([45, 45, 0])  import("../stl/flach_ecke.stl");
