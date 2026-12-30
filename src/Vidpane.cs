using System; using System.Drawing; using System.Globalization; using System.IO; using System.Runtime.InteropServices; using System.Threading; using System.Windows.Forms;
using Microsoft.Web.WebView2.Core; using Microsoft.Web.WebView2.WinForms;
[assembly: System.Reflection.AssemblyTitle("Vidpane")]
[assembly: System.Reflection.AssemblyProduct("Vidpane")]
[assembly: System.Reflection.AssemblyCompany("AF4AI")]
[assembly: System.Reflection.AssemblyCopyright("Copyright (c) 2026 AF4AI - MIT License")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

// Vidpane by AF4AI (https://af4ai.com): the YouTube mobile site in a phone-shaped window (402 x 874 at first), resizable, always on top. Not affiliated with YouTube.
class Phone : Form {
  const int SHORT = 402, LONG = 874, BAR = 30;
  [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] static extern bool ReleaseCapture();
  [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);
  static string dir = AppDomain.CurrentDomain.BaseDirectory, data;
  static EventWaitHandle wake; static Mutex running;

  WebView2 web = new WebView2(); Panel bar = new Panel(), splash = new Panel(); Label clock = new Label();
  // textScale: the Windows "text size" setting, which also enlarges web pages
  float dpi; double scale, textScale = 1; bool turned, pageFull, siteFull; double ratio;
  Point corner; // bottom-right corner, kept when the phone turns
  bool placing;

  [STAThread] static void Main(string[] a) {
    // a "data" folder next to the program is used if it exists; an installed copy keeps its data in the user profile
    data = Path.Combine(dir, "data");
    if (!Directory.Exists(data)) data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Vidpane");
    bool first; wake = new EventWaitHandle(false, EventResetMode.AutoReset, "Vidpane" + data.ToLowerInvariant().Replace("\\", "/"), out first);
    if (!first) { wake.Set(); return; }
    running = new Mutex(false, "VidpaneRunning"); // the installer looks for this name
    SetProcessDPIAware(); Application.EnableVisualStyles(); Application.Run(new Phone());
  }

  Phone() {
    Text = "Vidpane"; FormBorderStyle = FormBorderStyle.None; TopMost = true; BackColor = Color.Black; StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None;
    try { Icon = new Icon(Path.Combine(dir, "icon.ico")); } catch {}
    using (var g = Graphics.FromHwnd(IntPtr.Zero)) dpi = g.DpiX / 96f;
    try { textScale = Convert.ToInt32(Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Accessibility", "TextScaleFactor", 100) ?? 100) / 100.0; } catch {}
    var area = Screen.PrimaryScreen.WorkingArea;
    scale = Math.Min(1.0, (area.Height / dpi - 16) / LONG);
    corner = new Point(area.Right - 8, area.Bottom - 8); PhoneSize(); MinimumSize = new Size(Px(260), Px(150));
    try { var z = File.ReadAllText(Path.Combine(data, "size.txt")).Split(char.Parse(",")); tall = new Size(int.Parse(z[0]), int.Parse(z[1])); wide = new Size(int.Parse(z[2]), int.Parse(z[3])); } catch {}
    SizeChanged += delegate { if (!placing && Visible && WindowState == FormWindowState.Normal) { Arrange(); dirty = true; } };
    try { var p = File.ReadAllText(Path.Combine(data, "place.txt")).Split(','); var c = new Point(int.Parse(p[0]), int.Parse(p[1]));
      foreach (var s in Screen.AllScreens) if (s.Bounds.Contains(c.X - 40, c.Y - 40)) corner = c; } catch {}

    bar.BackColor = Color.FromArgb(15, 15, 15); bar.Height = Px(BAR);
    clock.ForeColor = Color.White; clock.Font = new Font("Segoe UI Semibold", 9.5f); clock.AutoSize = false; clock.TextAlign = ContentAlignment.MiddleLeft; clock.Dock = DockStyle.Left; clock.Width = Px(90); clock.Padding = new Padding(Px(14), 0, 0, 0);
    bar.Controls.Add(clock); bar.MouseDown += Drag; clock.MouseDown += Drag;
    AddButton("\uE8BB", "\u0625\u063a\u0644\u0627\u0642", delegate { Close(); });
    AddButton("\uE921", "\u062a\u0635\u063a\u064a\u0631", delegate { WindowState = FormWindowState.Minimized; });
    AddButton("\uE7AD", "\u062a\u062f\u0648\u064a\u0631", delegate { turned = !turned; Place(); });
    AddButton("\uE710", "\u0631\u0641\u0639 \u0627\u0644\u0635\u0648\u062a", delegate { SetVolume(volume + 10, false); });
    AddButton("\uE738", "\u062e\u0641\u0636 \u0627\u0644\u0635\u0648\u062a", delegate { SetVolume(volume - 10, false); });
    muteButton = AddButton("\uE767", "\u0643\u062a\u0645 \u0627\u0644\u0635\u0648\u062a", delegate { SetVolume(volume, !muted); });
    AddButton("\uE799", "\u062a\u0639\u0628\u0626\u0629 \u0627\u0644\u0646\u0627\u0641\u0630\u0629 (Z)", delegate { if (web.CoreWebView2 != null) web.CoreWebView2.ExecuteScriptAsync("window.__ytmFill && __ytmFill()"); });
    AddButton("\uE740", "\u0645\u0644\u0621 \u0627\u0644\u0634\u0627\u0634\u0629 (F)", delegate { ToggleFull(); });
    Controls.Add(bar); Controls.Add(web); Controls.Add(splash); splash.BringToFront(); bar.BringToFront();
    splash.BackColor = Color.FromArgb(14, 12, 10); splash.Paint += Splash; splash.Resize += delegate { splash.Invalidate(); };
    try { volume = Math.Max(0, Math.Min(100, int.Parse(File.ReadAllText(Path.Combine(data, "volume.txt"))))); } catch {}
    web.DefaultBackgroundColor = Color.Black;

    var t = new System.Windows.Forms.Timer { Interval = 150 }; t.Tick += delegate { Tick(); }; t.Start();
    LocationChanged += delegate { if (!placing && WindowState == FormWindowState.Normal && Visible) corner = new Point(Right, Bottom); };
    FormClosing += delegate { try { File.WriteAllText(Path.Combine(data, "place.txt"), corner.X + "," + corner.Y); } catch {} };
    Load += delegate { int round = 2; DwmSetWindowAttribute(Handle, 33, ref round, 4); Place(); Start(); };
  }

  // Shown until the first page has loaded.
  void Splash(object s, PaintEventArgs e) {
    int size = Px(96), x = (splash.Width - size) / 2, y = splash.Height / 2 - size;
    try { using (var b = new Bitmap(typeof(Phone).Assembly.GetManifestResourceStream("icon.png"))) { e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; e.Graphics.DrawImage(b, x, y, size, size); } } catch {}
    using (var big = new Font("Segoe UI Semibold", 17)) using (var small = new Font("Segoe UI", 10)) {
      TextRenderer.DrawText(e.Graphics, "Vidpane", big, new Rectangle(0, y + size + Px(10), splash.Width, Px(36)), Color.FromArgb(245, 240, 232), TextFormatFlags.HorizontalCenter);
      TextRenderer.DrawText(e.Graphics, "by AF4AI", small, new Rectangle(0, y + size + Px(46), splash.Width, Px(24)), Color.FromArgb(197, 165, 108), TextFormatFlags.HorizontalCenter);
    }
  }

  int Px(double v) { return (int)Math.Round(v * dpi); }
  ToolTip tip = new ToolTip();
  Label AddButton(string glyph, string name, EventHandler click) {
    var b = new Label { Text = glyph, Font = new Font("Segoe MDL2 Assets", 8.5f), ForeColor = Color.Gainsboro, AutoSize = false, Width = Px(30), Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
    b.Click += click; b.MouseEnter += delegate { b.BackColor = Color.FromArgb(55, 55, 55); }; b.MouseLeave += delegate { b.BackColor = Color.Transparent; };
    tip.SetToolTip(b, name); bar.Controls.Add(b); b.BringToFront(); return b;
  }
  // Volume of this app only; the PC volume is not touched.
  int volume = 100; bool muted; Label muteButton; DateTime showVolume;
  void SetVolume(int v, bool m) {
    volume = Math.Max(0, Math.Min(100, v)); muted = m; showVolume = DateTime.Now.AddSeconds(1.5);
    SendVolume(true); Tick();
    try { File.WriteAllText(Path.Combine(data, "volume.txt"), volume.ToString()); } catch {}
  }
  void SendVolume(bool pressed) {
    muteButton.Text = muted || volume == 0 ? "\uE74F" : "\uE767";
    if (web.CoreWebView2 == null) return;
    web.CoreWebView2.IsMuted = muted;
    web.CoreWebView2.ExecuteScriptAsync("window.__ytmVolume && __ytmVolume(" + volume + "," + (pressed && !muted ? "true" : "false") + ")");
  }
  // Double click on the bar: back to the iPhone size.
  void Drag(object s, MouseEventArgs e) { if (e.Clicks == 2) { PhoneSize(); Place(); OnResizeEnd(EventArgs.Empty); return; } if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); } }

  bool Full { get { return pageFull || siteFull; } }
  bool Wide { get { return Full && ratio > 0 ? ratio > 1.2 : turned; } }

  // Window size: iPhone 16 Pro at first, then whatever the user drags it to (one size upright, one sideways).
  Size tall, wide; bool dirty; int Edge { get { return Px(4); } }
  void PhoneSize() { tall = new Size(Px(SHORT * scale), Px(LONG * scale)); wide = new Size(tall.Height, tall.Width); }
  void Place() {
    if (WindowState == FormWindowState.Minimized) return;
    var a = Screen.FromPoint(new Point(corner.X - 20, corner.Y - 20)).WorkingArea;
    var size = Wide ? wide : tall; int w = Math.Min(size.Width, a.Width), h = Math.Min(size.Height, a.Height);
    int x = Math.Max(a.Left, Math.Min(corner.X, a.Right) - w), y = Math.Max(a.Top, Math.Min(corner.Y, a.Bottom) - h);
    PhoneScreen(w, h);
    placing = true; SetBounds(x, y, w, h); placing = false;
    bar.Visible = !Full; Arrange();
  }
  void Arrange() { // a thin black edge stays free for resizing
    int w = Width - 2 * Edge, top = Full ? 0 : bar.Height;
    web.SetBounds(Edge, Edge + top, w, Math.Max(1, Height - 2 * Edge - top));
    splash.Bounds = web.Bounds; bar.SetBounds(Edge, Edge, w, bar.Height); clock.Visible = w >= Px(8 * 30 + 50);
  }
  protected override void OnResizeEnd(EventArgs e) {
    base.OnResizeEnd(e); if (WindowState != FormWindowState.Normal) return;
    corner = new Point(Right, Bottom);
    if (Wide) wide = Size; else tall = Size;
    dirty = false; PhoneScreen(Width, Height);
    try { File.WriteAllText(Path.Combine(data, "size.txt"), tall.Width + "," + tall.Height + "," + wide.Width + "," + wide.Height); } catch {}
  }
  protected override void WndProc(ref Message m) {
    base.WndProc(ref m);
    if (m.Msg == 0x84) { // which edge or corner is under the mouse
      var p = PointToClient(new Point((short)((long)m.LParam & 0xFFFF), (short)(((long)m.LParam >> 16) & 0xFFFF))); int c = Px(14);
      bool l = p.X < Edge, r = p.X >= Width - Edge, t = p.Y < Edge, b = p.Y >= Height - Edge;
      if (!l && !r && !t && !b) return;
      bool nl = p.X < c, nr = p.X >= Width - c, nt = p.Y < c, nb = p.Y >= Height - c;
      m.Result = (IntPtr)(nt && nl ? 13 : nt && nr ? 14 : nb && nl ? 16 : nb && nr ? 17 : l ? 10 : r ? 11 : t ? 12 : 15);
    }
  }

  // The page's screen is the phone itself, not the PC monitor. Otherwise YouTube takes the
  // small window for picture-in-picture and pauses the video. The short side is always 402 points.
  async void PhoneScreen(int winW, int winH) {
    if (web.CoreWebView2 == null) return;
    double pw = winW - 2 * Edge, ph = winH - 2 * Edge, zoom = Math.Min(pw, ph) / SHORT;
    int w = (int)Math.Round(pw / zoom), h = (int)Math.Round(ph / zoom), view = (int)Math.Round((ph - (Full ? 0 : bar.Height)) / zoom);
    string o = "{\"width\":" + w + ",\"height\":" + view + ",\"deviceScaleFactor\":" + zoom.ToString(CultureInfo.InvariantCulture)
      + ",\"scale\":" + (zoom / dpi / textScale).ToString(CultureInfo.InvariantCulture) + ",\"mobile\":true,\"screenWidth\":" + w + ",\"screenHeight\":" + h
      + ",\"screenOrientation\":{\"type\":\"" + (w > h ? "landscapePrimary" : "portraitPrimary") + "\",\"angle\":" + (w > h ? 90 : 0) + "}}";
    try { await web.CoreWebView2.CallDevToolsProtocolMethodAsync("Emulation.setDeviceMetricsOverride", o); } catch {}
  }
  void Tick() {
    if (wake.WaitOne(0)) { if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal; Activate(); }
    clock.Text = DateTime.Now < showVolume ? (muted ? "0%" : volume + "%") : DateTime.Now.ToString("h:mm", CultureInfo.InvariantCulture);
    if (dirty) { dirty = false; PhoneScreen(Width, Height); }
    if (Full) { // the bar slides in only while the mouse is at the top edge
      var p = PointToClient(Cursor.Position); bool inside = p.X >= 0 && p.X < Width && p.Y >= 0;
      bool show = inside && p.Y < (bar.Visible ? bar.Height + 10 : Px(12)) || (bar.Visible && MouseButtons != MouseButtons.None);
      if (show != bar.Visible) { bar.Visible = show; bar.BringToFront(); }
    }
  }

  async void ToggleFull() {
    if (web.CoreWebView2 == null) return;
    if (siteFull) await web.CoreWebView2.ExecuteScriptAsync("document.exitFullscreen()");
    else await web.CoreWebView2.ExecuteScriptAsync("window.__ytmFull && __ytmFull()");
  }

  async void Start() {
    try {
      Directory.CreateDirectory(data);
      var o = new CoreWebView2EnvironmentOptions("--disable-features=CalculateNativeWinOcclusion --disable-backgrounding-occluded-windows --autoplay-policy=no-user-gesture-required");
      await web.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null, data, o));
      var c = web.CoreWebView2;
      c.Settings.IsZoomControlEnabled = false; c.Settings.IsStatusBarEnabled = false;
      string major = c.Environment.BrowserVersionString.Split('.')[0];
      string ua = "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/" + major + ".0.0.0 Mobile Safari/537.36";
      c.Settings.UserAgent = ua;
      await c.CallDevToolsProtocolMethodAsync("Emulation.setUserAgentOverride", "{\"userAgent\":\"" + ua + "\",\"platform\":\"Linux armv81\",\"userAgentMetadata\":{\"brands\":[{\"brand\":\"Chromium\",\"version\":\"" + major + "\"}],\"platform\":\"Android\",\"platformVersion\":\"10\",\"architecture\":\"\",\"model\":\"K\",\"mobile\":true}}");
      await c.CallDevToolsProtocolMethodAsync("Emulation.setTouchEmulationEnabled", "{\"enabled\":true,\"maxTouchPoints\":5}");
      await c.CallDevToolsProtocolMethodAsync("Emulation.setEmitTouchEventsForMouse", "{\"enabled\":true,\"configuration\":\"mobile\"}");
      await c.CallDevToolsProtocolMethodAsync("Emulation.setScrollbarsHidden", "{\"hidden\":true}");
      PhoneScreen(Width, Height);
      await c.AddScriptToExecuteOnDocumentCreatedAsync(File.ReadAllText(Path.Combine(dir, "page.js")));
      c.WebMessageReceived += delegate(object s, CoreWebView2WebMessageReceivedEventArgs e) {
        if (!new Uri(e.Source).Host.EndsWith("youtube.com")) return;
        var p = e.TryGetWebMessageAsString().Split('|'); bool was = Wide, wasFull = Full;
        pageFull = p[0] == "1"; double r; if (double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out r) && r > 0) ratio = r;
        if (was != Wide || wasFull != Full) Place();
      };
      c.ContainsFullScreenElementChanged += delegate { siteFull = c.ContainsFullScreenElement; Place(); };
      c.NavigationStarting += delegate { if (pageFull) { pageFull = false; Place(); } };
      c.NavigationCompleted += async delegate {
        splash.Visible = false; SendVolume(false);
        await c.CallDevToolsProtocolMethodAsync("Emulation.setEmitTouchEventsForMouse", "{\"enabled\":false}");
        await c.CallDevToolsProtocolMethodAsync("Emulation.setEmitTouchEventsForMouse", "{\"enabled\":true,\"configuration\":\"mobile\"}");
      };
      c.NewWindowRequested += delegate(object s, CoreWebView2NewWindowRequestedEventArgs e) {
        e.Handled = true; Uri u; if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out u)) return;
        if (u.Host.EndsWith("youtube.com") || u.Host == "accounts.google.com") c.Navigate(e.Uri);
        else if (u.Scheme == "https" || u.Scheme == "http") System.Diagnostics.Process.Start(e.Uri);
      };
      c.Navigate("https://m.youtube.com/");
    } catch (WebView2RuntimeNotFoundException) {
      // "This PC lacks Microsoft WebView2, needed to show videos. Open the Microsoft download page?"
      if (MessageBox.Show(this, "\u0627\u0644\u062c\u0647\u0627\u0632 \u064a\u0646\u0642\u0635\u0647 \u0645\u0643\u0648\u0651\u0646 Microsoft WebView2 \u0627\u0644\u0644\u0627\u0632\u0645 \u0644\u0639\u0631\u0636 \u0627\u0644\u0641\u064a\u062f\u064a\u0648\u0647\u0627\u062a.\n\u0647\u0644 \u062a\u0641\u062a\u062d \u0635\u0641\u062d\u0629 \u062a\u0646\u0632\u064a\u0644\u0647 \u0645\u0646 \u0645\u0627\u064a\u0643\u0631\u0648\u0633\u0648\u0641\u062a\u061f", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign) == DialogResult.Yes)
        System.Diagnostics.Process.Start("https://developer.microsoft.com/microsoft-edge/webview2/#download-section");
      Close();
    } catch (Exception x) { MessageBox.Show(x.Message, Text); }
  }
}
