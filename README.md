# Quiet Ambilight for Samsung Q60R (Tizen 5.0)

Ambilight for a 2019 Samsung QLED TV: a Tizen .NET service grabs the picture edges on the TV and streams
the colors to a WLED controller over UDP (DRGB). No HDMI grabber, works with the built-in tuner and TV apps.

This is a fork of [charlyschulte/quiet-ambilight](https://github.com/charlyschulte/quiet-ambilight)
(MIT), which targets 2024 models on Tizen 9. It was adapted and tested on a **GQ55Q60R (Tizen 5.0)**.
Other models are untested.

## What this fork changes

- **Tizen 5.0 build** (`tizen50`) with replacements for APIs missing in the old .NET runtime.
- **Legacy capture library:** 2019 TVs do not ship `libvideo-capture`; the service uses
  `/usr/lib/libsec-video-capture.so.0.1.0` with a UHD-sized buffer.
- **Standby detection:** in standby the capture library returns noise. The service polls the TV's own
  `http://127.0.0.1:8001/api/v2/` every 2 s and stops sending while `PowerState` is not `on`, so WLED
  falls back to its own state (e.g. a warm white preset).
- **No green bottom edge:** for some source resolutions the library leaves the lower chroma rows empty
  (U = V = 0, which shows up as bright green). Such samples are ignored.
- **HDR conversion off by default:** the Q60R capture delivers SDR; treating it as HDR (PQ) pushed bright colours
  towards white.
- **Channel switching:** when the picture turns black or no frames arrive, the last colors are held for up to
  2.5 s and then blend smoothly into the new channel (longer black = a real dark scene, LEDs go dark).
  Colors are only held when the picture before was clearly bright; in dark scenes the mean luma hovers around the
  black threshold and the LEDs would otherwise toggle between old and current colors.
  Frames with a mostly empty chroma plane are skipped and the last colors stay (safety net; with the default
  capture size below they no longer showed up).
- **Capture size 720x540 by default** (upstream: 960x540). Measured on the Q60R: a 960x540 request takes ~83 ms per
  frame (12 fps), and every 10 s the library returns ~1 s of 960x540 frames with an empty chroma plane. With 720x540
  it takes ~60 ms (16 fps) and none appeared in a 60 s check. Smaller sizes (down to 320x180) were not faster.
- **Optional UDP diagnostics** without rebuilding: set `diagTarget` to `IP:port` in the config (empty = off).
- **Raw frame dump** for debugging colours: `GET /api/dump` on the loopback settings API (127.0.0.1:8798, e.g. via
  `sdb forward tcp:18798 tcp:8798` plus the `X-Quiet-Ambilight-Key` header) returns the capture struct and the
  Y and C planes of the next frame as Base64 JSON. Not reachable from the LAN.
- **Known limitation:** in Ambient Mode the capture library delivers a valid luma plane but an unusable chroma
  plane (U/V around 170 across the whole picture, lower half empty), so the LEDs show a constant purple there.
  Live TV, apps and streaming are not affected.
- **Browser setup without a one-time code** (see `ambilight/README.md`).
- **Mounting clips** for a 10 mm WS2812B strip behind the TV (`mount/`, OpenSCAD + STL).

## Hardware used

- WS2812B, 5 V, 60 LEDs/m, 220 LEDs (71 / 39 / 71 / 39), corners soldered
- ESP32 controller running WLED 16, data pin with level shifter, 5 V supply, WLED current limit 8 A
- In WLED: enable *Force max brightness* for realtime data and set the brightness in the TV app instead,
  so the warm white preset keeps its own brightness.
- In WLED: leave gamma correction on for realtime data (*Sync Interfaces* → *Disable realtime gamma correction*
  unchecked). The service sends gamma-encoded video colours; without WLED's gamma dark and mid tones look
  washed out, and reds and oranges turn pink or violet.
- Gamma value: on this setup a WLED gamma of **1.6** (colour and brightness) looks best. With 2.2, mid tones such
  as skin turned too red (tried 2.2 → 1.8 → 1.6); with gamma off, reds turned violet. Values below 1.6 were not tried.
- Colour balance: the TV app has *Red %*, *Green %* and *Blue %* (50–100, applied live). Here **red 90 %**, green and
  blue 100 % removed the remaining red cast. These values depend on the strip and the wall behind the TV, so
  adjust them by eye.

## Build and install

You need the .NET 10 SDK, Tizen Studio with the Samsung TV extensions and your own Samsung certificate.
**Sign with a partner-level distributor certificate**; with a public certificate the service does not
start on boot.

```sh
dotnet run --project ambilight/tests/QuietAmbilight.Tests.csproj   # unit tests
python3 ambilight/build-settings-wgt.py                             # creates the local settings key
dotnet build ambilight/QuietAmbilight.csproj -c Release
tizen package -t tpk -s <your-profile> -- ambilight/bin/Release/tizen50/org.quiethome.ambilight-0.2.20.tpk
tizen install -n org.quiethome.ambilight-0.2.20.tpk -- ambilight/bin/Release/tizen50 -t <your-tv>
# settings app: copy ambilight/settings-ui to a folder, then
tizen package -t wgt -s <your-profile> -- <folder>
```

Before replacing the service, switch off "Ambilight aktiv" in the settings app: replacing it in the middle
of a capture call can hang the TV's scaler until the TV is unplugged.

Then open the app "Quiet Ambilight" on the TV, enter the WLED IP and the LEDs per side, and use
*LED-Seiten prüfen* to check start corner and direction. The TV app and code comments are partly German.

`tools/wled-attrappe.py` is a small WLED stand-in that prints the received colors, useful for testing
without LEDs.

## License

MIT, see `LICENSE`. Parts are adapted from
[RitwickVerma/TizenAmbilight](https://github.com/RitwickVerma/TizenAmbilight) (MIT,
`licenses/TizenAmbilight-MIT.txt`); the UHD buffer idea for the legacy library comes from TizenHalo (MIT).
Not affiliated with Samsung. Use at your own risk.
