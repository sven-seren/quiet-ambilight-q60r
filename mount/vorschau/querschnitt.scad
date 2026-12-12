// Prüfansicht: Profile mit Streifen-Dummy (rot) und LEDs (gelb). Nur zur Kontrolle, nicht drucken.
include <../ledhalter.scad>
teil = "keins";
module streifen() { color("red") square([streifen_b, 0.3]); color("yellow") translate([streifen_b/2-2.5, 0.3]) square([5, 1.6]); }
// clip45
translate([0, 0]) { color("silver") profil45(); translate([0, boden]) rotate(45) translate([wand+spiel, wand]) streifen(); }
// flach
translate([40, 0]) { w = max(klebe_b, traeger_b); color("silver") profil_flach(); translate([(w-traeger_b)/2 + wand + spiel, boden]) streifen(); }
