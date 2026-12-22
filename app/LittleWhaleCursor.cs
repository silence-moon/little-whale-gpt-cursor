// 小鲸鱼光标 · Little Whale Cursor
// 单文件 WinForms 应用：内嵌 15 枚小鲸鱼光标（11 静态 CUR + 4 动态 ANI）与表情帧
// 双击即可预览动画与真实指针；一键应用到当前 Windows 用户，自动备份、可还原。
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace LittleWhaleCursor
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal class Slot
    {
        public string Id;
        public string Key;
        public string Label;
        public string Kind;      // "static" | "ani"
        public int Frames;
        public int Fps;
        public string File;
        public string Desc;
        public float HotX;       // 设计坐标（384 参考尺寸）
        public float HotY;
        public Image[] Ui = new Image[0];
    }

    internal class MainForm : Form
    {
        // ---------------- GDI / Win32
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, string lParam, uint flags, uint timeout, out IntPtr result);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadCursorFromFile(string path);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CopyIcon(IntPtr hIcon);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetSystemCursor(IntPtr hcur, uint id);
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowText(IntPtr hWnd, string text);

        private const string CursorsReg = @"Control Panel\Cursors";
        private const uint SPI_SETCURSORS = 0x0057;
        private const uint SPIF_UPDATEINIFILE = 0x01;
        private const uint SPIF_SENDCHANGE = 0x02;

        // ---------------- 配色
        private static readonly Color BgTop = Color.FromArgb(9, 13, 33);
        private static readonly Color BgBot = Color.FromArgb(15, 23, 56);
        private static readonly Color CardTop = Color.FromArgb(26, 37, 84);
        private static readonly Color CardBot = Color.FromArgb(18, 26, 62);
        private static readonly Color Accent = Color.FromArgb(110, 140, 255);
        private static readonly Color AccentDeep = Color.FromArgb(62, 91, 240);
        private static readonly Color TextMain = Color.FromArgb(240, 244, 255);
        private static readonly Color TextDim = Color.FromArgb(143, 163, 232);
        private static readonly Color TextSoft = Color.FromArgb(196, 209, 250);
        private static readonly Color Gold = Color.FromArgb(255, 202, 104);
        private static readonly Color Green = Color.FromArgb(103, 217, 154);

        // ---------------- 几何
        private const int CW = 1140, CH = 752;
        private const int GX = 24, GY = 104, CARDW = 148, CARDH = 142, GAPX = 12, GAPY = 12;
        private const int RX = 828, RW = 288;

        // 按钮矩形
        private readonly Rectangle[] _cardRects = new Rectangle[15];
        private readonly Rectangle _btnApply = new Rectangle(RX, 540, RW, 52);
        private readonly Rectangle _btnRestore = new Rectangle(RX, 604, 140, 40);
        private readonly Rectangle _btnFolder = new Rectangle(RX + 148, 604, 140, 40);
        private readonly Rectangle _btnMin = new Rectangle(1072, 10, 30, 28);
        private readonly Rectangle _btnClose = new Rectangle(1106, 10, 30, 28);
        // 试笔区
        private readonly Rectangle _trialInput = new Rectangle(46, 606, 318, 44);
        private readonly Rectangle _trialLink = new Rectangle(378, 612, 132, 34);
        private readonly Rectangle _trialNo = new Rectangle(522, 612, 108, 34);
        private readonly Rectangle _trialBusy = new Rectangle(642, 612, 118, 34);
        private readonly Rectangle _headerDrag = new Rectangle(0, 0, 1070, 44);

        // ---------------- 状态
        private List<Slot> _slots;
        private readonly Dictionary<string, Image> _uiCache = new Dictionary<string, Image>();
        private Image _hero;
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly Timer _timer = new Timer();
        private int _selected = 0;
        private int _hoverCard = -1;
        private int _hoverBtn = -1;       // 0 apply, 1 restore, 2 folder
        private int _pressedBtn = -1;
        private bool _hoverClose, _hoverMin;
        private string _trialHover = null;
        private readonly Dictionary<string, Cursor> _trialCursors = new Dictionary<string, Cursor>();
        private bool _applied = false;
        private string _status = "";
        private bool _statusGood = true;

        private string DataDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LittleWhaleCursor"); } }
        private string PackDir { get { return Path.Combine(DataDir, "pack"); } }
        private string BackupPath { get { return Path.Combine(DataDir, "original.txt"); } }

        public MainForm()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(CW, CH);
            Text = "小鲸鱼光标 · Little Whale Cursor";
            BackColor = BgTop;
            try { this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel);

            BuildSlots();
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 5; c++)
                    _cardRects[r * 5 + c] = new Rectangle(GX + c * (CARDW + GAPX), GY + r * (CARDH + GAPY), CARDW, CARDH);

            LoadResources();
            EnsurePackExtracted();
            _applied = IsApplied();

            _timer.Interval = 45;
            _timer.Tick += delegate { Invalidate(); };
            _timer.Start();
        }

        // ================================================================ 数据
        private void BuildSlots()
        {
            _slots = new List<Slot>();
            AddSlot("01", "Arrow", "正常选择", "static", 1, 0, "01_arrow.cur", "小鲸鱼贴着经典指针探头微笑，最日常的「正常选择」", 14, 13);
            AddSlot("02", "Help", "帮助选择", "ani", 12, 12, "02_help.ani", "惊讶的小鲸鱼顶着晃动的问号徽章——「帮助选择」", 12, 12);
            AddSlot("03", "AppStarting", "后台运行", "ani", 12, 12, "03_appstarting.ani", "小鲸鱼在后台悄悄打字，三个小球轮流跳动——「后台运行」", 12, 12);
            AddSlot("04", "Wait", "忙碌", "ani", 12, 12, "04_wait.ani", "困困的小鲸鱼被旋转光环包围——「忙碌」", 192, 194);
            AddSlot("05", "Crosshair", "精确选择", "static", 1, 0, "05_crosshair.cur", "瞄准环 + 十字刻度，小鲸鱼在旁边两眼放光——「精确选择」", 172, 192);
            AddSlot("06", "IBeam", "文本选择", "static", 1, 0, "06_ibeam.cur", "带衬线的蓝色 I 形光标，小鲸鱼眨眼探头——「文本选择」", 150, 150);
            AddSlot("07", "NWPen", "手写输入", "static", 1, 0, "07_nwpen.cur", "金色笔尖的蓝杆钢笔，小鲸鱼在笔杆旁探头——「手写输入」", 48, 338);
            AddSlot("08", "No", "不可用", "static", 1, 0, "08_no.cur", "红色禁止环配上委屈的小鲸鱼——「不可用」", 162, 196);
            AddSlot("09", "SizeNS", "垂直调整", "static", 1, 0, "09_sizens.cur", "上下双箭头，小鲸鱼在箭头后张望——「垂直调整大小」", 150, 192);
            AddSlot("10", "SizeWE", "水平调整", "static", 1, 0, "10_sizewe.cur", "左右双箭头，小鲸鱼趴在箭头上方——「水平调整大小」", 192, 208);
            AddSlot("11", "SizeNWSE", "对角调整一", "static", 1, 0, "11_sizenwse.cur", "左上—右下对角双箭头，小鲸鱼在右上角探头——「对角调整一」", 190, 192);
            AddSlot("12", "SizeNESW", "对角调整二", "static", 1, 0, "12_sizenesw.cur", "左下—右上对角双箭头，小鲸鱼眨眼——「对角调整二」", 192, 194);
            AddSlot("13", "SizeAll", "移动", "static", 1, 0, "13_sizeall.cur", "四向移动箭头 + 中心金点，小鲸鱼元气满满——「移动」", 186, 192);
            AddSlot("14", "UpArrow", "候选选择", "static", 1, 0, "14_uparrow.cur", "向上粗箭头，小鲸鱼托腮思考——「候选选择」", 150, 34);
            AddSlot("15", "Hand", "链接选择", "static", 1, 0, "15_hand.cur", "竖起食指的蓝手套，小鲸鱼在掌边探头——「链接选择」", 85, 46);
        }

        private void AddSlot(string id, string key, string label, string kind, int frames, int fps, string file, string desc, float hx, float hy)
        {
            Slot s = new Slot();
            s.Id = id; s.Key = key; s.Label = label; s.Kind = kind; s.Frames = frames; s.Fps = fps;
            s.File = file; s.Desc = desc; s.HotX = hx; s.HotY = hy;
            _slots.Add(s);
        }

        private Stream Res(string name)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            return asm.GetManifestResourceStream(name);
        }

        private void LoadResources()
        {
            using (Stream st = Res("hero"))
            {
                if (st != null) { using (Image im = Image.FromStream(st)) _hero = new Bitmap(im); }
            }
            foreach (Slot s in _slots)
            {
                s.Ui = new Image[s.Frames];
                for (int i = 0; i < s.Frames; i++)
                {
                    string name = string.Format("ui.{0}.{1:00}", s.Id, i);
                    using (Stream st = Res(name))
                    {
                        if (st == null) continue;
                        using (Image im = Image.FromStream(st))
                        {
                            s.Ui[i] = new Bitmap(im);
                            _uiCache[name] = s.Ui[i];
                        }
                    }
                }
            }
        }

        // ================================================================ 资源落盘 / 光标文件
        private void EnsurePackExtracted()
        {
            try
            {
                Directory.CreateDirectory(PackDir);
                foreach (Slot s in _slots)
                {
                    string path = Path.Combine(PackDir, s.File);
                    using (Stream st = Res("cur." + s.Id))
                    {
                        if (st == null) continue;
                        byte[] data = new byte[st.Length];
                        int off = 0;
                        while (off < data.Length)
                        {
                            int n = st.Read(data, off, data.Length - off);
                            if (n <= 0) break;
                            off += n;
                        }
                        bool same = false;
                        if (System.IO.File.Exists(path))
                        {
                            FileInfo fi = new FileInfo(path);
                            same = fi.Length == data.Length;
                        }
                        if (!same) System.IO.File.WriteAllBytes(path, data);
                    }
                }
            }
            catch { }
        }

        private bool IsApplied()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(CursorsReg, false))
                {
                    if (k == null) return false;
                    object v = k.GetValue("Arrow", null);
                    if (v == null) return false;
                    string p = Path.Combine(PackDir, _slots[0].File);
                    return string.Equals(v.ToString(), p, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch { return false; }
        }

        private static uint SystemCursorId(string key)
        {
            switch (key)
            {
                case "Arrow": return 32512;        // OCR_NORMAL
                case "IBeam": return 32513;        // OCR_IBEAM
                case "Wait": return 32514;         // OCR_WAIT
                case "Crosshair": return 32515;    // OCR_CROSS
                case "UpArrow": return 32516;      // OCR_UP
                case "NWPen": return 32631;        // OCR_NWPEN
                case "SizeNWSE": return 32642;     // OCR_SIZENWSE
                case "SizeNESW": return 32643;     // OCR_SIZENESW
                case "SizeWE": return 32644;       // OCR_SIZEWE
                case "SizeNS": return 32645;       // OCR_SIZENS
                case "SizeAll": return 32646;      // OCR_SIZEALL
                case "No": return 32648;           // OCR_NO
                case "Hand": return 32649;         // OCR_HAND
                case "AppStarting": return 32650;  // OCR_APPSTARTING
                case "Help": return 32651;         // OCR_HELP
            }
            return 0;
        }

        // 通过 SetSystemCursor 立即替换当前会话的系统光标（SPI_SETCURSORS 单独调用在部分系统上不生效）
        private int ApplySystemCursorsToCurrentSession()
        {
            int n = 0;
            foreach (Slot s in _slots)
            {
                uint id = SystemCursorId(s.Key);
                if (id == 0) continue;
                string path = Path.Combine(PackDir, s.File);
                if (!System.IO.File.Exists(path)) continue;
                try
                {
                    IntPtr h = LoadCursorFromFile(path);
                    if (h == IntPtr.Zero) continue;
                    IntPtr hc = CopyIcon(h);
                    if (hc == IntPtr.Zero) continue;
                    if (SetSystemCursor(hc, id)) n++;
                }
                catch { }
            }
            return n;
        }

        private bool RefreshCursors()
        {
            // 注意：SPI_SETCURSORS 的 fWinIni 必须为 0（带 SPIF_* 时在部分系统上返回 FALSE）
            bool ok = false;
            try { ok = SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, 0); } catch { }
            try
            {
                IntPtr res;
                SendMessageTimeout(new IntPtr(0xffff), 0x001A, IntPtr.Zero, "Control Panel\\Cursors", 2, 1000, out res);
            }
            catch { }
            return ok;
        }

        private bool ApplyCursors(out string msg)
        {
            msg = "";
            try
            {
                EnsurePackExtracted();
                Directory.CreateDirectory(PackDir);
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(CursorsReg, true))
                {
                    if (k == null) { msg = "无法打开当前用户光标注册表项"; return false; }
                    if (!System.IO.File.Exists(BackupPath))
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (Slot s in _slots)
                        {
                            object v = k.GetValue(s.Key, null);
                            string kind = "ExpandString";
                            string val = "";
                            bool existed = v != null;
                            if (existed)
                            {
                                try { kind = k.GetValueKind(s.Key).ToString(); } catch { }
                                val = v.ToString();
                            }
                            sb.Append(s.Key).Append('\t').Append(existed ? "1" : "0").Append('\t').Append(kind).Append('\t').Append(val).Append("\n");
                        }
                        System.IO.File.WriteAllText(BackupPath, sb.ToString(), new UTF8Encoding(false));
                    }
                    foreach (Slot s in _slots)
                    {
                        string full = Path.Combine(PackDir, s.File);
                        if (!System.IO.File.Exists(full)) { msg = "缺少光标文件：" + s.File; return false; }
                        k.SetValue(s.Key, full, RegistryValueKind.ExpandString);
                    }
                }
                RefreshCursors();
                int applied = ApplySystemCursorsToCurrentSession();
                if (applied == 0) { msg = "系统拒绝了光标替换（SetSystemCursor 失败）"; return false; }
                return true;
            }
            catch (Exception ex) { msg = ex.Message; return false; }
        }

        private bool RestoreCursors(out string msg)
        {
            msg = "";
            try
            {
                if (!System.IO.File.Exists(BackupPath)) { msg = "没有找到原光标备份（首次应用时会自动备份）"; return false; }
                string[] lines = System.IO.File.ReadAllLines(BackupPath, Encoding.UTF8);
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(CursorsReg, true))
                {
                    if (k == null) { msg = "无法打开当前用户光标注册表项"; return false; }
                    foreach (string ln in lines)
                    {
                        if (string.IsNullOrEmpty(ln)) continue;
                        string[] p = ln.Split(new char[] { '\t' }, 4);
                        if (p.Length < 4) continue;
                        string key = p[0]; bool existed = p[1] == "1"; string kind = p[2]; string val = p[3];
                        if (!existed)
                        {
                            try { k.DeleteValue(key, false); } catch { }
                        }
                        else
                        {
                            RegistryValueKind vk = RegistryValueKind.ExpandString;
                            try { vk = (RegistryValueKind)Enum.Parse(typeof(RegistryValueKind), kind); } catch { }
                            if (vk == RegistryValueKind.Unknown || vk == RegistryValueKind.None || vk == RegistryValueKind.Binary) vk = RegistryValueKind.ExpandString;
                            try { k.SetValue(key, val, vk); } catch { k.SetValue(key, val, RegistryValueKind.String); }
                        }
                    }
                }
                System.IO.File.Delete(BackupPath);
                // SPI_SETCURSORS 会按注册表中还原后的方案重新加载系统光标（已实测可恢复标准箭头）
                if (!RefreshCursors())
                {
                    try { SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, 0); } catch { }
                }
                return true;
            }
            catch (Exception ex) { msg = ex.Message; return false; }
        }

        private Cursor TrialCursor(string id)
        {
            Cursor c;
            if (_trialCursors.TryGetValue(id, out c)) return c;
            try
            {
                Slot s = _slots[int.Parse(id) - 1];
                string path = Path.Combine(PackDir, s.File);
                if (System.IO.File.Exists(path))
                {
                    IntPtr h = LoadCursorFromFile(path);
                    if (h != IntPtr.Zero) { c = new Cursor(h); _trialCursors[id] = c; return c; }
                }
            }
            catch { }
            return null;
        }

        // ================================================================ 绘制工具
        private static GraphicsPath Round(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            if (rad <= 0.5f) { p.AddRectangle(r); return p; }
            float d = rad * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static void FillRound(Graphics g, RectangleF r, float rad, Color c)
        {
            using (GraphicsPath p = Round(r, rad))
            using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
        }

        private static void FillRoundGrad(Graphics g, RectangleF r, float rad, Color c1, Color c2, float angle)
        {
            using (GraphicsPath p = Round(r, rad))
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), c1, c2, angle))
                g.FillPath(b, p);
        }

        private static void StrokeRound(Graphics g, RectangleF r, float rad, Color c, float w)
        {
            using (GraphicsPath p = Round(r, rad))
            using (Pen pen = new Pen(c, w)) { pen.Alignment = PenAlignment.Center; g.DrawPath(pen, p); }
        }

        private readonly Dictionary<string, Font> _fonts = new Dictionary<string, Font>();
        private Font F(float px, FontStyle style)
        {
            string key = px.ToString("0.0") + "/" + (int)style;
            Font f;
            if (_fonts.TryGetValue(key, out f)) return f;
            f = new Font("Microsoft YaHei UI", px, style, GraphicsUnit.Pixel);
            _fonts[key] = f;
            return f;
        }

        private static StringFormat SF(StringAlignment h, StringAlignment v)
        {
            StringFormat sf = new StringFormat(StringFormat.GenericTypographic);
            sf.Alignment = h; sf.LineAlignment = v;
            sf.FormatFlags |= StringFormatFlags.NoWrap;
            return sf;
        }

        private void DrawTextC(Graphics g, string s, float x, float y, float px, FontStyle style, Color c, StringAlignment h)
        {
            using (StringFormat sf = SF(h, StringAlignment.Center))
            using (SolidBrush b = new SolidBrush(c))
                g.DrawString(s, F(px, style), b, new PointF(x, y), sf);
        }

        private void DrawTextLeft(Graphics g, string s, float x, float y, float px, FontStyle style, Color c)
        {
            using (StringFormat sf = SF(StringAlignment.Near, StringAlignment.Center))
            using (SolidBrush b = new SolidBrush(c))
                g.DrawString(s, F(px, style), b, new PointF(x, y), sf);
        }

        private void DrawTextWrap(Graphics g, string s, RectangleF r, float px, FontStyle style, Color c, StringAlignment h)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = h; sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisWord;
                using (SolidBrush b = new SolidBrush(c))
                    g.DrawString(s, F(px, style), b, r, sf);
            }
        }

        private int AnimFrame(Slot s)
        {
            if (s.Kind != "ani" || s.Frames <= 1) return 0;
            long ms = _clock.ElapsedMilliseconds;
            return (int)((ms * s.Fps / 1000) % s.Frames);
        }

        private Image FrameOf(Slot s)
        {
            if (s.Ui == null || s.Ui.Length == 0) return null;
            int idx = AnimFrame(s);
            if (idx < 0 || idx >= s.Ui.Length) idx = 0;
            return s.Ui[idx];
        }

        // ================================================================ 绘制
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.CompositingQuality = CompositingQuality.HighQuality;

            DrawBackground(g);
            DrawHeader(g);
            DrawGrid(g);
            DrawTrial(g);
            DrawRight(g);
        }

        private void DrawBackground(Graphics g)
        {
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, CW + 1, CH + 1), BgTop, BgBot, 90f))
                g.FillRectangle(b, 0, 0, CW, CH);
            // 柔和光晕
            DrawGlow(g, new PointF(980, 40), 520, Color.FromArgb(46, 77, 107, 254));
            DrawGlow(g, new PointF(120, 800), 460, Color.FromArgb(30, 64, 175, 255));
            DrawGlow(g, new PointF(720, 660), 320, Color.FromArgb(22, 255, 202, 104));
            // 气泡装饰
            using (Pen p = new Pen(Color.FromArgb(26, 160, 190, 255), 1.5f))
            {
                g.DrawEllipse(p, 760, 26, 18, 18);
                g.DrawEllipse(p, 792, 8, 9, 9);
                g.DrawEllipse(p, 20, 600, 12, 12);
                g.DrawEllipse(p, 602, 588, 8, 8);
            }
        }

        private void DrawGlow(Graphics g, PointF c, float rad, Color col)
        {
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(c.X - rad, c.Y - rad, rad * 2, rad * 2);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = col;
                    b.SurroundColors = new Color[] { Color.FromArgb(0, col.R, col.G, col.B) };
                    g.FillPath(b, p);
                }
            }
        }

        private void DrawHeader(Graphics g)
        {
            // 头像磁贴
            RectangleF tile = new RectangleF(24, 14, 64, 64);
            FillRoundGrad(g, tile, 18, Color.FromArgb(124, 150, 255), Color.FromArgb(54, 82, 232), 45);
            using (GraphicsPath p = Round(tile, 18))
            {
                Region old = g.Clip;
                g.SetClip(p);
                if (_hero != null)
                {
                    float th = 66f;
                    float tw = th * _hero.Width / _hero.Height;
                    g.DrawImage(_hero, tile.X + (tile.Width - tw) / 2f, tile.Y + 2f, tw, th);
                }
                g.Clip = old;
            }
            StrokeRound(g, tile, 18, Color.FromArgb(70, 255, 255, 255), 1.2f);

            DrawTextLeft(g, "小鲸鱼光标", 102, 31, 26, FontStyle.Bold, TextMain);
            DrawTextLeft(g, "Coopanion 小鲸鱼 · 15 枚表情光标 · 深蓝治愈系鼠标皮肤", 104, 60, 12, FontStyle.Regular, TextDim);

            // 状态胶囊
            RectangleF pill = new RectangleF(892, 48, 202, 30);
            FillRound(g, pill, 15, Color.FromArgb(20, 255, 255, 255));
            StrokeRound(g, pill, 15, Color.FromArgb(36, 150, 175, 255), 1f);
            Color dot = _applied ? Green : Color.FromArgb(120, 138, 180);
            using (SolidBrush db = new SolidBrush(dot)) g.FillEllipse(db, pill.X + 14, pill.Y + 11, 8, 8);
            if (_applied)
                using (SolidBrush db = new SolidBrush(Color.FromArgb(70, 103, 217, 154))) g.FillEllipse(db, pill.X + 10, pill.Y + 7, 16, 16);
            DrawTextLeft(g, _applied ? "已启用 · 小鲸鱼光标" : "未启用 · 系统默认光标", pill.X + 30, pill.Y + 15, 11.5f, _applied ? FontStyle.Bold : FontStyle.Regular, _applied ? Color.FromArgb(215, 248, 230) : TextDim);

            // 窗口按钮
            if (_hoverMin) FillRound(g, _btnMin, 10, Color.FromArgb(30, 255, 255, 255));
            if (_hoverClose) FillRound(g, _btnClose, 10, Color.FromArgb(229, 72, 77));
            using (Pen pen = new Pen(Color.FromArgb(210, 222, 255), 1.6f))
            {
                float mx = _btnMin.X + _btnMin.Width / 2f, my = _btnMin.Y + _btnMin.Height / 2f;
                g.DrawLine(pen, mx - 5, my, mx + 5, my);
                float cx = _btnClose.X + _btnClose.Width / 2f, cy = _btnClose.Y + _btnClose.Height / 2f;
                g.DrawLine(pen, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
                g.DrawLine(pen, cx - 4.5f, cy + 4.5f, cx + 4.5f, cy - 4.5f);
            }
        }

        private void DrawGrid(Graphics g)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot s = _slots[i];
                RectangleF r = _cardRects[i];
                bool sel = i == _selected;
                bool hov = i == _hoverCard;
                if (sel)
                {
                    FillRoundGrad(g, new RectangleF(r.X - 2, r.Y - 2, r.Width + 4, r.Height + 4), 19, Color.FromArgb(26, 255, 255, 255), Color.FromArgb(26, 255, 255, 255), 90);
                    using (GraphicsPath p = Round(new RectangleF(r.X - 4, r.Y - 4, r.Width + 8, r.Height + 8), 21))
                    using (Pen pen = new Pen(Color.FromArgb(34, 110, 140, 255), 4f)) g.DrawPath(pen, p);
                }
                Color ct = sel ? Color.FromArgb(36, 52, 112) : (hov ? Color.FromArgb(31, 44, 96) : CardTop);
                Color cb = sel ? Color.FromArgb(22, 33, 80) : (hov ? Color.FromArgb(21, 31, 72) : CardBot);
                FillRoundGrad(g, r, 16, ct, cb, 90f);
                StrokeRound(g, r, 16, sel ? Color.FromArgb(210, 124, 152, 255) : (hov ? Color.FromArgb(70, 130, 155, 255) : Color.FromArgb(26, 140, 165, 255)), sel ? 1.8f : 1f);

                Image img = FrameOf(s);
                if (img != null) g.DrawImage(img, r.X + (CARDW - 84) / 2f, r.Y + 8, 84, 84);

                // 选中态：在缩略图上标注热点
                if (sel)
                {
                    float px = r.X + (CARDW - 84) / 2f + s.HotX / 384f * 84f;
                    float py = r.Y + 8 + s.HotY / 384f * 84f;
                    using (Pen pen = new Pen(Color.FromArgb(255, 202, 104), 1.6f))
                    {
                        g.DrawEllipse(pen, px - 4.5f, py - 4.5f, 9, 9);
                        g.DrawLine(pen, px - 8, py, px - 5.5f, py);
                        g.DrawLine(pen, px + 5.5f, py, px + 8, py);
                        g.DrawLine(pen, px, py - 8, px, py - 5.5f);
                        g.DrawLine(pen, px, py + 5.5f, px, py + 8);
                    }
                }

                DrawTextC(g, s.Label, r.X + CARDW / 2f, r.Y + 104, 13.5f, FontStyle.Bold, sel ? TextMain : Color.FromArgb(224, 232, 255), StringAlignment.Center);
                DrawTextC(g, s.Key, r.X + CARDW / 2f, r.Y + 123, 10f, FontStyle.Regular, sel ? Color.FromArgb(160, 184, 255) : Color.FromArgb(122, 142, 205), StringAlignment.Center);

                if (s.Kind == "ani")
                {
                    RectangleF bg = new RectangleF(r.Right - 50, r.Y + 10, 40, 18);
                    FillRound(g, bg, 9, Color.FromArgb(250, 255, 202, 104));
                    DrawTextC(g, "动态", bg.X + 20, bg.Y + 9.5f, 9.5f, FontStyle.Bold, Color.FromArgb(45, 34, 10), StringAlignment.Center);
                }
            }
        }

        private void DrawTrial(Graphics g)
        {
            RectangleF panel = new RectangleF(24, 570, 788, 158);
            FillRoundGrad(g, panel, 18, Color.FromArgb(23, 34, 78), Color.FromArgb(16, 24, 58), 90f);
            StrokeRound(g, panel, 18, Color.FromArgb(30, 140, 165, 255), 1f);

            DrawTextLeft(g, "试一试 · 真实指针演示", 46, 594, 13f, FontStyle.Bold, TextMain);
            DrawTextLeft(g, "把鼠标移到下面的区域，指针会直接变成对应的小鲸鱼光标", 212, 594, 11f, FontStyle.Regular, TextDim);

            // 文本选择区
            bool hIn = _trialHover == "06";
            FillRound(g, _trialInput, 12, hIn ? Color.FromArgb(20, 32, 76) : Color.FromArgb(13, 21, 52));
            StrokeRound(g, _trialInput, 12, hIn ? Accent : Color.FromArgb(64, 72, 112, 220), hIn ? 1.6f : 1f);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(200, 212, 250)))
                g.DrawString("在这里划过体验「文本选择」…", F(12.5f, FontStyle.Regular), b, new PointF(_trialInput.X + 16, _trialInput.Y + _trialInput.Height / 2f), SF(StringAlignment.Near, StringAlignment.Center));
            // 模拟文本插入符
            float blink = (_clock.ElapsedMilliseconds / 530) % 2;
            if (hIn && blink == 0)
                using (Pen pen = new Pen(Accent, 1.6f)) g.DrawLine(pen, _trialInput.X + 228, _trialInput.Y + 11, _trialInput.X + 228, _trialInput.Y + 33);

            // 链接选择
            bool hLink = _trialHover == "15";
            FillRound(g, _trialLink, 10, hLink ? Color.FromArgb(30, 50, 120) : Color.FromArgb(20, 32, 78));
            DrawTextC(g, "链接选择 · 点我", _trialLink.X + _trialLink.Width / 2f, _trialLink.Y + 17, 12f, FontStyle.Bold, Color.FromArgb(146, 176, 255), StringAlignment.Center);
            using (Pen pen = new Pen(Color.FromArgb(146, 176, 255), 1.2f))
                g.DrawLine(pen, _trialLink.X + 26, _trialLink.Y + 26, _trialLink.Right - 26, _trialLink.Y + 26);

            // 不可用
            bool hNo = _trialHover == "08";
            FillRound(g, _trialNo, 10, hNo ? Color.FromArgb(50, 38, 58) : Color.FromArgb(28, 32, 54));
            DrawTextC(g, "× 不可用", _trialNo.X + _trialNo.Width / 2f, _trialNo.Y + 17, 12f, FontStyle.Bold, hNo ? Color.FromArgb(255, 150, 165) : Color.FromArgb(122, 134, 168), StringAlignment.Center);

            // 忙碌
            bool hBusy = _trialHover == "04";
            FillRound(g, _trialBusy, 10, hBusy ? Color.FromArgb(30, 50, 120) : Color.FromArgb(20, 32, 78));
            DrawTextC(g, "忙碌中 · 转圈", _trialBusy.X + _trialBusy.Width / 2f, _trialBusy.Y + 17, 12f, FontStyle.Bold, hBusy ? Color.FromArgb(160, 224, 255) : Color.FromArgb(130, 162, 232), StringAlignment.Center);

            DrawTextLeft(g, "其余光标（正常选择、帮助选择、后台运行、精确选择、手写、调整大小、移动等）会在一键应用后随鼠标场景自动出现。", 46, 676, 11f, FontStyle.Regular, Color.FromArgb(122, 140, 200));
            DrawTextLeft(g, "提示：右侧大图会以 12 FPS 循环播放动态光标；点击任意卡片可单独查看。", 46, 698, 11f, FontStyle.Regular, Color.FromArgb(122, 140, 200));
        }

        private void DrawRight(Graphics g)
        {
            Slot s = _slots[_selected];

            // 大预览卡
            RectangleF pv = new RectangleF(RX, GY, RW, 300);
            FillRoundGrad(g, pv, 20, Color.FromArgb(28, 41, 94), Color.FromArgb(17, 25, 60), 90f);
            StrokeRound(g, pv, 20, Color.FromArgb(44, 140, 165, 255), 1f);
            DrawGlow(g, new PointF(RX + RW / 2f, 236), 120, Color.FromArgb(40, 86, 112, 255));

            DrawTextLeft(g, "实时预览", RX + 20, GY + 22, 11.5f, FontStyle.Bold, TextDim);
            bool ani = s.Kind == "ani";
            RectangleF tag = new RectangleF(pv.Right - 104, GY + 12, 86, 22);
            FillRound(g, tag, 11, ani ? Color.FromArgb(40, 255, 202, 104) : Color.FromArgb(28, 255, 255, 255));
            DrawTextC(g, ani ? "ANI 动态" : "CUR 静态", tag.X + 43, tag.Y + 11.5f, 10f, FontStyle.Bold, ani ? Gold : Color.FromArgb(170, 190, 250), StringAlignment.Center);

            Image big = FrameOf(s);
            if (big != null) g.DrawImage(big, RX + (RW - 188) / 2f, GY + 40, 188, 188);
            DrawTextC(g, s.Label, RX + RW / 2f, GY + 236, 17f, FontStyle.Bold, TextMain, StringAlignment.Center);
            string sub = ani ? string.Format("{0} · 动态 {1} 帧 @ {2} FPS", s.Key, s.Frames, s.Fps) : string.Format("{0} · 静态 · 32/48/64/96 px", s.Key);
            DrawTextC(g, sub, RX + RW / 2f, GY + 260, 10.5f, FontStyle.Regular, TextDim, StringAlignment.Center);
            // 进度点（动态帧）
            if (ani)
            {
                int cur = AnimFrame(s);
                float dotW = 5f, gap = 4f, total = s.Frames * dotW + (s.Frames - 1) * gap;
                float x0 = RX + RW / 2f - total / 2f;
                for (int i = 0; i < s.Frames; i++)
                {
                    Color dc = i == cur ? Gold : Color.FromArgb(55, 160, 190, 255);
                    using (SolidBrush b = new SolidBrush(dc)) g.FillEllipse(b, x0 + i * (dotW + gap), GY + 280, dotW, dotW);
                }
            }

            // 信息卡
            RectangleF inf = new RectangleF(RX, 416, RW, 110);
            FillRoundGrad(g, inf, 16, Color.FromArgb(23, 34, 78), Color.FromArgb(17, 25, 60), 90f);
            StrokeRound(g, inf, 16, Color.FromArgb(28, 140, 165, 255), 1f);
            DrawTextWrap(g, s.Desc, new RectangleF(RX + 16, inf.Y + 8, RW - 32, 60), 11.2f, FontStyle.Regular, TextSoft, StringAlignment.Near);
            int hx32 = (int)Math.Round(s.HotX * 32 / 384.0);
            int hy32 = (int)Math.Round(s.HotY * 32 / 384.0);
            DrawTextLeft(g, string.Format("热点 ({0}, {1}) @32px  ·  4 档尺寸  ·  注册表项 {2}", hx32, hy32, s.Key), RX + 16, inf.Y + 84, 10.5f, FontStyle.Regular, Color.FromArgb(122, 142, 205));

            // 应用按钮
            bool ha = _hoverBtn == 0, pa = _pressedBtn == 0;
            Color a1 = pa ? Color.FromArgb(84, 112, 236) : (ha ? Color.FromArgb(150, 172, 255) : Color.FromArgb(124, 150, 255));
            Color a2 = pa ? Color.FromArgb(44, 68, 205) : (ha ? Color.FromArgb(96, 122, 255) : Color.FromArgb(62, 91, 240));
            FillRound(g, new RectangleF(_btnApply.X - 3, _btnApply.Y + 3, _btnApply.Width + 6, _btnApply.Height + 4), 18, Color.FromArgb(50, 40, 70, 230));
            FillRoundGrad(g, _btnApply, 16, a1, a2, 0f);
            using (GraphicsPath p = Round(_btnApply, 16))
            using (Pen pen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f)) g.DrawPath(pen, p);
            DrawTextC(g, "一键应用小鲸鱼光标", _btnApply.X + _btnApply.Width / 2f, _btnApply.Y + _btnApply.Height / 2f, 16f, FontStyle.Bold, Color.White, StringAlignment.Center);

            // 次按钮
            DrawSmallBtn(g, _btnRestore, "恢复系统光标", _hoverBtn == 1, _pressedBtn == 1);
            DrawSmallBtn(g, _btnFolder, "打开光标文件夹", _hoverBtn == 2, _pressedBtn == 2);

            // 状态文字
            if (_status.Length > 0)
                DrawTextWrap(g, _status, new RectangleF(RX, 654, RW, 56), 11.5f, FontStyle.Regular, _statusGood ? Color.FromArgb(160, 214, 198) : Color.FromArgb(255, 150, 160), StringAlignment.Center);
            else
                DrawTextWrap(g, "首次应用会自动备份当前光标\n随时可以一键还原", new RectangleF(RX, 654, RW, 56), 11f, FontStyle.Regular, Color.FromArgb(122, 142, 205), StringAlignment.Center);

            // 页脚
            DrawTextLeft(g, "小鲸鱼表情渲染自 Coopanion 小鲸鱼形象 · 仅修改当前用户（HKCU）光标设置 · 不写系统目录，无需管理员权限", 24, 738, 10.5f, FontStyle.Regular, Color.FromArgb(100, 118, 176));
        }

        private void DrawSmallBtn(Graphics g, Rectangle r, string label, bool hov, bool pressed)
        {
            Color c1 = pressed ? Color.FromArgb(32, 46, 108) : (hov ? Color.FromArgb(38, 54, 126) : Color.FromArgb(26, 38, 88));
            FillRoundGrad(g, r, 12, c1, Color.FromArgb(20, 30, 72), 90f);
            StrokeRound(g, r, 12, hov ? Color.FromArgb(120, 140, 170, 255) : Color.FromArgb(44, 140, 165, 255), 1f);
            DrawTextC(g, label, r.X + r.Width / 2f, r.Y + r.Height / 2f, 12f, FontStyle.Bold, hov ? Color.FromArgb(230, 238, 255) : Color.FromArgb(196, 209, 250), StringAlignment.Center);
        }

        // ================================================================ 交互
        private int HitCard(Point p)
        {
            for (int i = 0; i < _cardRects.Length; i++) if (_cardRects[i].Contains(p)) return i;
            return -1;
        }

        private int HitButton(Point p)
        {
            if (_btnApply.Contains(p)) return 0;
            if (_btnRestore.Contains(p)) return 1;
            if (_btnFolder.Contains(p)) return 2;
            return -1;
        }

        private string HitTrial(Point p)
        {
            if (_trialInput.Contains(p)) return "06";
            if (_trialLink.Contains(p)) return "15";
            if (_trialNo.Contains(p)) return "08";
            if (_trialBusy.Contains(p)) return "04";
            return null;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Point p = e.Location;
            int hc = HitCard(p);
            int hb = HitButton(p);
            bool hcl = _btnClose.Contains(p), hmn = _btnMin.Contains(p);
            string ht = HitTrial(p);
            bool dirty = hc != _hoverCard || hb != _hoverBtn || hcl != _hoverClose || hmn != _hoverMin || ht != _trialHover;
            _hoverCard = hc; _hoverBtn = hb; _hoverClose = hcl; _hoverMin = hmn; _trialHover = ht;
            Cursor wanted = Cursors.Default;
            if (ht != null)
            {
                Cursor tc = TrialCursor(ht);
                if (tc != null) wanted = tc;
            }
            if (Cursor != wanted) Cursor = wanted;
            if (dirty) Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverCard = -1; _hoverBtn = -1; _hoverClose = false; _hoverMin = false; _trialHover = null;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Point p = e.Location;
            if (_btnClose.Contains(p)) { Close(); return; }
            if (_btnMin.Contains(p)) { WindowState = FormWindowState.Minimized; return; }
            if (_headerDrag.Contains(p)) { ReleaseCapture(); SendMessage(Handle, 0xA1, new IntPtr(2), IntPtr.Zero); return; }
            int hb = HitButton(p);
            if (hb >= 0) { _pressedBtn = hb; Invalidate(); return; }
            int hc = HitCard(p);
            if (hc >= 0)
            {
                if (hc != _selected) { _selected = hc; _status = ""; }
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            int pressed = _pressedBtn; _pressedBtn = -1;
            int hb = HitButton(e.Location);
            if (pressed >= 0 && hb == pressed)
            {
                string msg;
                if (pressed == 0)
                {
                    if (ApplyCursors(out msg))
                    {
                        _applied = IsApplied();
                        _statusGood = true;
                        _status = _applied ? "已应用！移动鼠标，小鲸鱼就跟着你了" : "注册表已写入，但状态校验未通过";
                    }
                    else { _statusGood = false; _status = "应用失败：" + msg; }
                }
                else if (pressed == 1)
                {
                    if (RestoreCursors(out msg))
                    {
                        _applied = IsApplied();
                        _statusGood = true;
                        _status = "已恢复原光标设置，可随时再次应用";
                    }
                    else { _statusGood = false; _status = msg; }
                }
                else if (pressed == 2)
                {
                    try { Process.Start("explorer.exe", "\"" + PackDir + "\""); _statusGood = true; _status = "已打开光标文件所在文件夹"; }
                    catch (Exception ex) { _statusGood = false; _status = "打开失败：" + ex.Message; }
                }
                Invalidate();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            base.OnFormClosed(e);
        }
    }
}