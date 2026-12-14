namespace QuietAmbilight
{
    internal static class LanSettingsPage
    {
        // Wohnzimmer (12.12.2026): dasselbe Icon wie die Einstellungs-App am TV (settings-ui/quiet-ambilight.png).
        const string Icon = "data:image/png;base64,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";

        public const string Html = @"<!doctype html>
<html lang='de'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'>
<title>Quiet Ambilight</title><link rel='icon' type='image/png' href='" + Icon + @"'><link rel='apple-touch-icon' href='" + Icon + @"'><style>
:root{color-scheme:dark;--bg:#071019;--panel:#112130;--text:#f5f8fb;--muted:#9db0c2;--accent:#62d9ff;--ok:#50e3a4}*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--text);font:16px system-ui,sans-serif}main{max-width:980px;margin:auto;padding:28px}h1{margin:0 0 6px}p{color:var(--muted)}section{background:var(--panel);border:1px solid #2c4358;border-radius:18px;padding:22px;margin:18px 0}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(210px,1fr));gap:15px}label{display:flex;flex-direction:column;gap:6px;color:#c9d7e3}input,select,button{font:inherit;color:var(--text);background:#09131d;border:2px solid #314a60;border-radius:10px;padding:11px}input[type=checkbox]{width:24px;height:24px}.toggle{flex-direction:row;align-items:center;justify-content:space-between}button{cursor:pointer;font-weight:700}.primary{background:var(--accent);color:#031019;border-color:var(--accent)}.tests{display:flex;flex-wrap:wrap;gap:10px;margin-top:16px}#message{position:sticky;bottom:12px;background:#0c1a27;border:1px solid #38546c;border-radius:12px;padding:14px;color:var(--ok)}</style></head>
<body><main><h1>Quiet Ambilight</h1><p>Temporäre Web-Einrichtung. Die Seite wird nach zehn Minuten automatisch abgeschaltet.</p>
<section><h2>WLED und Streifen</h2><div class='grid'>
<label class='toggle'>Ambilight aktiv<input id='outputEnabled' type='checkbox'></label><label>WLED-IP<input id='wledIp'></label><label>UDP-Port<input id='wledPort' type='number'></label>
<label>LEDs oben<input id='ledTop' type='number'></label><label>LEDs rechts<input id='ledRight' type='number'></label><label>LEDs unten<input id='ledBottom' type='number'></label><label>LEDs links<input id='ledLeft' type='number'></label><label>Einrückung oben/unten ‰ Breite<input id='ledInsetX' type='number'></label><label>Einrückung links/rechts ‰ Höhe<input id='ledInsetY' type='number'></label>
<label>Erste LED<select id='startCorner'><option value='0'>Oben links</option><option value='1'>Oben rechts</option><option value='2'>Unten rechts</option><option value='3'>Unten links</option></select></label><label class='toggle'>Im Uhrzeigersinn<input id='clockwise' type='checkbox'></label></div>
<div class='tests'><button id='wledCheck'>WLED-Verbindung prüfen</button><button data-color='red'>Rot</button><button data-color='green'>Grün</button><button data-color='blue'>Blau</button><button data-color='white'>Weiß</button><button data-color='off'>Aus</button><button data-color='sides'>LED-Seiten prüfen</button></div><p id='wledCheckResult' role='status'></p></section>
<section><h2>Bild und Reaktion</h2><label class='toggle'>Filmränder automatisch verfolgen<input id='followMovieEdges' type='checkbox'></label><p>Bei schwarzen Balken folgt der Streifen dem sichtbaren Bild, etwa bei 21:9 oder 4:3.</p><label class='toggle'>Flächenabtastung (PPI)<input id='ppiAreaSampling' type='checkbox'></label><p>Mehrere nahe Messblöcke glätten einzelne Farbspitzen und Übergänge.</p><p id='captureStatus' role='status'></p><div class='grid'><label>Ziel-FPS<input id='targetFps' type='number'></label><label>Abtastschritt<input id='sampleStride' type='number'></label><label>Helligkeit %<input id='brightness' type='number'></label><label>Rot %<input id='redGain' type='number'></label><label>Grün %<input id='greenGain' type='number'></label><label>Blau %<input id='blueGain' type='number'></label><label>Glättung %<input id='smoothing' type='number'></label><label>PPI-Messpunkte<input id='ppiZones' type='number'></label><label>Randtiefe %<input id='bandPercent' type='number'></label><label class='toggle'>HDR/PQ<input id='hdr' type='checkbox'></label><label>HDR-Referenz nits<input id='hdrReferenceNits' type='number'></label></div></section>
<section><h2>Home Assistant · MQTT</h2><div class='grid'><label class='toggle'>MQTT aktiv<input id='mqttEnabled' type='checkbox'></label><label>Broker / Host<input id='mqttHost'></label><label>Port<input id='mqttPort' type='number'></label><label>Benutzer<input id='mqttUsername'></label><label>Passwort<input id='mqttPassword' type='password' placeholder='leer = unverändert'></label><label class='toggle'>Passwort löschen<input id='clearMqttPassword' type='checkbox'></label><label>Client-ID<input id='mqttClientId'></label><label>Basistopic<input id='mqttBaseTopic'></label><label>Discovery-Präfix<input id='mqttDiscoveryPrefix'></label><label class='toggle'>TLS<input id='mqttTls' type='checkbox'></label></div></section>
<div class='tests'><button id='save' disabled class='primary'>Speichern und Dienst neu laden</button><button id='stop'>Web-Einrichtung beenden</button></div><div id='message'>Einstellungen werden geladen …</div></main>
<script>
(function () {
  'use strict';
  const byId = id => document.getElementById(id);
  const numbers = {
    wledPort:[1,65535], ledTop:[0,490], ledRight:[0,490], ledBottom:[0,490], ledLeft:[0,490], ledInsetX:[0,200], ledInsetY:[0,200],
    startCorner:[0,3], targetFps:[0,120], sampleStride:[1,12], brightness:[1,100], redGain:[50,100], greenGain:[50,100], blueGain:[50,100],
    smoothing:[0,99], ppiZones:[4,73], bandPercent:[1,25], hdrReferenceNits:[100,4000], mqttPort:[1,65535]
  };
  const switches = ['outputEnabled','clockwise','hdr','followMovieEdges','ppiAreaSampling','mqttEnabled','mqttTls'];
  const strings = ['wledIp','mqttHost','mqttUsername','mqttClientId','mqttBaseTopic','mqttDiscoveryPrefix'];
  const message = value => { byId('message').textContent = value; };
  let current, statusTimer;

  async function request(path, data) {
    const response = await fetch(path, {
      method: data === undefined ? 'GET' : 'POST',
      headers: {'Content-Type':'application/json'},
      body: data === undefined ? undefined : JSON.stringify(data)
    });
    if (response.status === 403) {
      clearInterval(statusTimer);
      byId('save').disabled = true;
      throw new Error('Zugriff abgelehnt. Adresse mit IP aufrufen (http://TV-IP:8799/) oder Web-Einrichtung am TV neu starten.');
    }
    if (!response.ok) throw new Error('HTTP ' + response.status);
    return response.json();
  }

  function render(config) {
    current = config;
    Object.keys(numbers).concat(strings).forEach(id => { byId(id).value = config[id]; });
    switches.forEach(id => { byId(id).checked = !!config[id]; });
    byId('mqttPassword').value = '';
    byId('clearMqttPassword').checked = false;
  }

  async function status() {
    try {
      const s = await request('/api/status');
      const topBottom = s.movieInsetPercent || 0, leftRight = s.movieSideInsetPercent || 0;
      const source = {ppi:'PPI',video:'Video',waiting:'Warte auf Bild',disabled:'Aus'}[s.backend] || s.backend;
      byId('captureStatus').textContent = source + ' · ' + s.fps + ' FPS' +
        (topBottom || leftRight ? ' · Filmränder oben/unten ' + topBottom + ' %, links/rechts ' + leftRight + ' %' : '') +
        (s.ppi && s.ppi.areaSampling ? ' · Flächenabtastung aktiv' : '');
    } catch (error) {
      byId('captureStatus').textContent = error.message;
    }
  }

  async function save() {
    const button = byId('save');
    if (!current || button.disabled) return;
    try {
      const values = {};
      for (const [id, range] of Object.entries(numbers)) {
        const field = byId(id), raw = field.value, value = Number(raw);
        if (!raw || !Number.isInteger(value) || value < range[0] || value > range[1]) {
          field.focus();
          throw new Error('Wert für ' + field.closest('label').textContent.trim() +
            ': ' + range[0] + ' bis ' + range[1] + ' eingeben.');
        }
        values[id] = value;
      }
      if (values.ledTop + values.ledRight + values.ledBottom + values.ledLeft > 490)
        throw new Error('Die Summe der LEDs darf höchstens 490 betragen.');
      switches.forEach(id => { values[id] = byId(id).checked; });
      strings.forEach(id => { values[id] = byId(id).value.trim(); });
      const changes = Object.fromEntries(Object.entries(values).filter(([id, value]) => value !== current[id]));
      const password = byId('mqttPassword').value.trim();
      if (password) changes.mqttPassword = password;
      if (byId('clearMqttPassword').checked) changes.clearMqttPassword = true;
      if (!Object.keys(changes).length) { message('Keine Änderungen.'); return; }
      button.disabled = true;
      message('Speichere …');
      render(await request('/api/config', changes));
      message('Gespeichert. Der Dienst lädt die Einstellungen neu.');
      status();
    } catch (error) {
      message(error.message);
    } finally {
      button.disabled = false;
    }
  }

  byId('save').onclick = save;
  byId('wledCheck').onclick = async function () {
    const button = byId('wledCheck'), result = byId('wledCheckResult');
    button.disabled = true;
    result.textContent = 'Prüfe die Verbindung vom Fernseher zu WLED …';
    try {
      const status = await request('/api/wled/check');
      const states = {
        thisTv:'WLED empfängt Live-Daten von diesem Fernseher.',
        otherSender:'WLED empfängt Live-Daten von einem anderen Gerät.',
        inactive:'WLED antwortet. Es empfängt gerade keine Live-Daten.',
        unidentified:'WLED empfängt Live-Daten. Die Quelle ist unbekannt.',
        unconfigured:'Bitte zuerst WLED-IP und LED-Anzahl speichern.',
        unreachable:'WLED antwortet von diesem Fernseher aus nicht.',
        unexpected:'Das Ziel liefert keine lesbare WLED-Antwort.'
      };
      result.textContent = states[status.state] || 'WLED-Status unbekannt.';
      if (status.controllerLeds > 0 && status.controllerLeds !== status.configuredLeds)
        result.textContent += ' LEDs: Quiet Ambilight ' + status.configuredLeds + ', WLED ' + status.controllerLeds + '.';
    } catch (error) {
      result.textContent = error.message;
    } finally { button.disabled = false; }
  };
  byId('stop').onclick = async function () {
    try {
      await request('/api/lan/stop', {});
      clearInterval(statusTimer);
      byId('save').disabled = true;
      byId('stop').disabled = true;
      message('Web-Einrichtung beendet.');
    } catch (error) { message(error.message); }
  };

  document.querySelectorAll('[data-color]').forEach(button => {
    button.onclick = async function () {
      try {
        const color = button.getAttribute('data-color');
        await request('/api/test', {color});
        message(color === 'sides' ? 'Oben rot · rechts grün · unten blau · links gelb (5 s)' : 'WLED-Test gesendet.');
      } catch (error) { message(error.message); }
    };
  });

  request('/api/config').then(config => {
    render(config);
    byId('save').disabled = false;
    message('Konfiguration geladen.');
    status();
    statusTimer = setInterval(status, 1800);
  }).catch(error => message(error.message));
}());
</script></body></html>";
    }
}
