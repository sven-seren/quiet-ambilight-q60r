#!/usr/bin/env python3
"""WLED-Attrappe: empfaengt WLED-DRGB-Pakete (UDP 21324) und zeigt die LED-Farben im Terminal.

Test ohne LED-Hardware: in der Ambilight-config.json "wledIp" auf diesen Rechner setzen.
Aufruf: ./wled-attrappe.py [oben rechts unten links]   (Standard 68 37 68 37 = 210 LEDs)
Zeigt pro Sekunde: Pakete/s, Timeout-Byte, Mittelwert je Abschnitt und alle LEDs als Farbbloecke
(Reihenfolge wie empfangen, Abschnitte in der Reihenfolge der Argumente). Strg+C beendet.
DRGB-Format: Byte 0 = 2 (DRGB), Byte 1 = Timeout in s, danach je LED R, G, B.
"""
import socket
import sys
import time

seiten = [int(a) for a in sys.argv[1:5]] if len(sys.argv) >= 5 else [68, 37, 68, 37]
namen = ["oben", "rechts", "unten", "links"]

s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
s.bind(("0.0.0.0", 21324))
s.settimeout(1.0)
print(f"WLED-Attrappe wartet auf UDP 21324, Abschnitte {seiten} … (Strg+C beendet)", flush=True)


def block(r, g, b):
    return f"\x1b[48;2;{r};{g};{b}m \x1b[0m"


pakete, letzte, quelle, t0 = 0, None, None, time.time()
while True:
    try:
        daten, quelle = s.recvfrom(4096)
        if len(daten) >= 2 and daten[0] == 2:
            pakete += 1
            letzte = daten
    except socket.timeout:
        pass
    if time.time() - t0 < 1.0:
        continue
    dt = time.time() - t0
    t0 = time.time()
    if letzte is None:
        print(time.strftime("%H:%M:%S"), "keine Pakete", flush=True)
        continue
    leds = [tuple(letzte[i:i + 3]) for i in range(2, len(letzte) - 2, 3)]
    teile, pos = [], 0
    for name, n in zip(namen, seiten):
        abschnitt = leds[pos:pos + n]
        pos += n
        if abschnitt:
            m = [sum(c[k] for c in abschnitt) // len(abschnitt) for k in range(3)]
            teile.append(f"{name} #{m[0]:02x}{m[1]:02x}{m[2]:02x}")
    print(f"{time.strftime('%H:%M:%S')} von {quelle[0]} {pakete / dt:5.1f} Pakete/s, {len(leds)} LEDs, "
          f"timeout={letzte[1]} | " + "  ".join(teile), flush=True)
    print("".join(block(*c) for c in leds), flush=True)
    pakete = 0
