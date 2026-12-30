// Runs inside YouTube's mobile site. Tells the app the video shape and shows the video alone in full screen.
(() => {
  if (window !== top || !/(^|\.)youtube\.com$/.test(location.hostname)) return;
  const css = `
    html.ytm-on, html.ytm-on body { overflow: hidden !important; background: #000 !important; }
    html.ytm-on .ytm-free { transform: none !important; filter: none !important; will-change: auto !important; container-type: normal !important; perspective: none !important; backdrop-filter: none !important; contain: none !important; clip-path: none !important; }
    html.ytm-on video.ytm-video { position: fixed !important; inset: 0 !important; width: 100vw !important; height: 100vh !important; object-fit: contain !important; transform: none !important; margin: 0 !important; border-radius: 0 !important; }
    html.ytm-fill.ytm-on video.ytm-video, html.ytm-fill :fullscreen video { object-fit: cover !important; }
    html.ytm-fill :fullscreen video { position: fixed !important; inset: 0 !important; width: 100vw !important; height: 100vh !important; }
    html.ytm-clean, html.ytm-clean * { cursor: none !important; }
    html.ytm-clean body * { visibility: hidden !important; }
    html.ytm-clean video.ytm-video, html.ytm-clean .ytp-caption-window-container, html.ytm-clean .ytp-caption-window-container * { visibility: visible !important; }`;
  let on = false, lastMove = 0, sent = '';
  const root = () => document.documentElement;
  const current = () => [...document.querySelectorAll('video')]
    .filter(v => { const r = v.getBoundingClientRect(); return v.videoWidth && r.width && r.bottom > 0 && r.top < innerHeight; })
    .sort((a, b) => a.paused - b.paused)[0];
  const mark = (name, list) => {
    for (const e of document.querySelectorAll('.' + name)) if (!list.includes(e)) e.classList.remove(name);
    for (const e of list) if (!e.classList.contains(name)) e.classList.add(name);
  };
  function tick() {
    if (!document.body) return;
    if (!document.getElementById('ytm-style')) {
      const s = document.createElement('style'); s.id = 'ytm-style'; s.textContent = css; document.head.append(s);
    }
    const v = current();
    if (on && !/^\/(shorts|watch)/.test(location.pathname)) on = false;
    if (v || !on) {
      const up = [];
      for (let e = on && v && v.parentElement; e && e !== root(); e = e.parentElement) up.push(e);
      mark('ytm-video', on && v ? [v] : []); mark('ytm-free', up);
    }
    const ad = !!document.querySelector('.ad-showing');
    root().classList.toggle('ytm-on', on);
    root().classList.toggle('ytm-fill', localStorage.ytmFill === '1');
    root().classList.toggle('ytm-clean', on && !ad && !!document.querySelector('.ytm-video') && Date.now() - lastMove > 2000);
    const m = `${on ? 1 : 0}|${v ? (v.videoWidth / v.videoHeight).toFixed(3) : 0}`;
    if (m !== sent) { sent = m; chrome.webview.postMessage(m); }
  }
  window.__ytmFull = value => {
    on = value === undefined ? !on : value; lastMove = 0; tick();
    for (const ms of [60, 400]) setTimeout(() => dispatchEvent(new Event('resize')), ms);
  };
  // Fill: no black edges, the sides of the picture may be cut.
  window.__ytmFill = () => { localStorage.ytmFill = localStorage.ytmFill === '1' ? '0' : '1'; tick(); };
  // Volume from the app's buttons, kept for every video. A press also ends YouTube's silent start.
  let volume = 1;
  const applyVolume = () => { for (const v of document.querySelectorAll('video')) if (Math.abs(v.volume - volume) > 0.004) v.volume = volume; };
  window.__ytmVolume = (value, pressed) => {
    volume = value / 100;
    if (pressed) { const p = document.querySelector('#movie_player'); if (p && p.unMute) p.unMute(); for (const v of document.querySelectorAll('video')) v.muted = false; }
    applyVolume();
  };
  addEventListener('volumechange', applyVolume, true);
  addEventListener('playing', applyVolume, true);
  for (const t of ['mousemove', 'touchstart', 'touchmove']) addEventListener(t, () => { lastMove = Date.now(); }, true);
  addEventListener('keydown', e => {
    const t = e.composedPath()[0];
    if (t.isContentEditable || /^(INPUT|TEXTAREA)$/.test(t.tagName || '') || e.ctrlKey || e.altKey) return;
    if (e.code === 'KeyF') { e.preventDefault(); e.stopImmediatePropagation(); if (!e.repeat) __ytmFull(); }
    else if (e.code === 'KeyZ') { e.preventDefault(); if (!e.repeat) __ytmFill(); }
    else if (e.key === 'Escape' && on) { e.stopImmediatePropagation(); __ytmFull(false); }
  }, true);
  setInterval(tick, 300);
})();
