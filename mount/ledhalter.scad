// LED-Halter für das Ambilight am Samsung QE55Q60R (Wandmontage)
// WS2812B 60 LED/m, IP30 (ohne Silikon). Alle Maße in mm. Vor dem Druck am echten Streifen nachmessen!
//
// Varianten (Parameter "variante"):
//   "clip45"  – kurzer Clip, Streifen 45° schräg: Licht zur Wand UND nach außen (klassisch, empfohlen)
//   "flach"   – kurzer Clip, Streifen parallel zur TV-Rückwand, LEDs zeigen zur Wand (wenig Platz TV↔Wand)
//   "schiene" – durchgehendes 45°-Schienenstück (gleichmäßiger, mehr Filament), Enden 45° gehrt
// Teile (Parameter "teil"): "halter" oder "ecke" (gehrte 90°-Ecke im Profil der gewählten Variante)
//
// Koordinaten: Bauteil läuft entlang Y. x = quer (x = 0 ist die AUSSENKANTE, Richtung TV-Rand),
// z = Höhe (z = 0 ist die Klebefläche am TV, +z zeigt zur Wand).
// Befestigung: doppelseitiges Klebeband (z. B. 3M VHB, 20 mm) auf die Unterseite. Streifen von der Seite einschieben.
// Material: PETG (TV-Rückseite wird warm; PLA wird ab ~55 °C weich). Druck liegend auf der Klebefläche.
// Kommandozeile: openscad -o clip45.stl -D 'variante="clip45"' -D 'teil="halter"' ledhalter.scad

variante = "clip45";   // "clip45" | "flach" | "schiene"
teil     = "halter";   // "halter" | "ecke"

// --- Streifen (nachmessen) ---
streifen_b = 10.0;     // Breite der Platine (gemessen 11.12.2026)
streifen_d = 2.0;      // Dicke inkl. LED + Klebeband mit Folie (gemessen 11.12.2026)
spiel      = 0.4;      // Luft je Seite
lippe      = 0.9;      // Überstand der Haltelippen über die Streifenkante
lippe_d    = 0.8;      // Dicke der Lippen

// --- Halter ---
wand      = 1.6;       // Wandstärke
boden     = 2.0;       // Dicke der Klebefläche
klebe_b   = 22;        // Breite der Klebefläche (passt zu 20-mm-VHB)
clip_l    = 20;        // Länge eines Clips
schiene_l = 100;       // Länge eines Schienenstücks (an der Außenkante gemessen)
ecke_l    = 30;        // Schenkellänge der Ecke (Außenkante)

// --- abgeleitet ---
kanal_b   = streifen_b + 2*spiel;
kanal_d   = streifen_d + spiel;
traeger_b = kanal_b + 2*wand;

// Kanalprofil (2D): x quer, y Höhe; Öffnung nach +y; Lippen auf den Seitenwänden
module kanal_profil() {
    h = wand + kanal_d;
    difference() {
        square([traeger_b, h]);
        translate([wand, wand]) square([kanal_b, kanal_d + 1]);
    }
    translate([0, h]) square([wand + lippe, lippe_d]);
    translate([wand + kanal_b - lippe, h]) square([lippe + wand, lippe_d]);
}

// clip45 / schiene: Kanal um 45° gekippt, Öffnung zeigt nach außen (-x) und zur Wand (+y);
// darunter ein massiver Keil bis zur Klebefläche
module profil45() {
    hull() {
        square([klebe_b, boden]);
        translate([0, boden]) rotate(45) square([traeger_b, 0.01]);
    }
    translate([0, boden]) rotate(45) kanal_profil();
}

// flach: Kanal liegt auf der Klebefläche, Öffnung zeigt zur Wand
module profil_flach() {
    w = max(klebe_b, traeger_b);
    square([w, boden]);
    translate([(w - traeger_b) / 2, boden - wand]) kanal_profil();
}

module profil() { if (variante == "flach") profil_flach(); else profil45(); }

// gerades Stück der Länge l entlang Y (y von 0 bis l)
module gerade(l) { translate([0, l, 0]) rotate([90, 0, 0]) linear_extrude(l) profil(); }

// gehrtes Schienenstück: Außenkante (x = 0) hat volle Länge, nach innen 45° kürzer
module schiene() {
    intersection() {
        translate([0, -20, 0]) gerade(schiene_l + 40);
        translate([0, 0, -1]) linear_extrude(60)
            polygon([[-20, -20], [40, 40], [40, schiene_l - 40], [-20, schiene_l + 20]]);
    }
}

// 90°-Ecke aus zwei an der Diagonale x = y gehrten Schenkeln; Außenecke liegt im Ursprung.
// Der Streifen wird an der Ecke getrennt und mit 3 Litzen überbrückt (WS2812B lässt sich nicht flach knicken).
module schenkel() {
    intersection() {
        translate([0, -10, 0]) gerade(ecke_l + 10);
        translate([0, 0, -1]) linear_extrude(60) polygon([[-20, -20], [ecke_l, ecke_l], [-20, ecke_l]]);   // Bereich y >= x (ecke_l > klebe_b halten)
    }
}
module ecke() {
    schenkel();
    mirror([1, -1, 0]) schenkel();
}

if (teil == "keins") { }   // nur Module laden (für Prüfansichten)
else if (teil == "ecke") ecke();
else if (variante == "schiene") schiene();
else gerade(clip_l);
