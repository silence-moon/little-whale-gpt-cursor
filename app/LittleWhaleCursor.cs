// 小鲸鱼 & GPT 光标 · Cursor Skins (v2 双包双语言)
// 单文件 WinForms 应用：内嵌两套 15 枚光标（whale 小鲸鱼·蓝 / gpt 银白女仆·橙）
// 启动自动跟随系统 UI 语言（zh→whale，其他→gpt），应用内可手动锁定；首次应用自动备份，可一键还原。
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
            bool createdNew;
            using (System.Threading.Mutex mutex = new System.Threading.Mutex(true, "Local\\LittleWhaleCursorSingleInstance", out createdNew))
            {
                if (!createdNew) return;

                try { SetProcessDPIAware(); } catch { }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }

    internal class Slot
    {
        public string Id;
        public string Key;
        public string Kind;      // "static" | "ani"
        public int Frames;
        public int Fps;
        public string File;
        public float HotX;       // 设计坐标（384 参考尺寸）
        public float HotY;
        public Image[] Ui = new Image[0];
    }

    internal class PackDef
    {
        public string Id;
        public string WindowTitle, Title, Subtitle;
        public string[] Labels = new string[15];
        public string[] Descs = new string[15];

        // 配色
        public Color BgTop, BgBot, CardTop, CardBot, CardSelTop, CardSelBot, CardHovTop, CardHovBot;
        public Color Accent, AccentDeep, Btn1, Btn2, Btn1H, Btn2H, Btn1P, Btn2P, Hero1, Hero2;
        public Color TextDim, TextSoft, StrokeBase, StrokeHov, StrokeSel, SelGlow, SelGlowFill;
        public Color Glow1, Glow2, Glow3;
        public Color PanelTop, PanelBot, PanelStroke, TrialBg, TrialHoverBg, TrialStroke, TrialStrokeHov;
        public Color ChipBg, ChipHoverBg, ChipText, ChipDim, ChipStroke, ChipStrokeHov;
        public Color NoteCol, FooterCol, HintCol, StatusGood, StatusBad, LegendCol, InputTextCol, GlowPreview;

        // 文案
        public string TabAuto, TabWhale, TabGpt;
        public string PillOn, PillOff;
        public string TrialTitle, TrialHint, TrialInputText, TrialLinkText, TrialNoText, TrialBusyText, TrialNote1, TrialNote2;
        public string PreviewLabel, TagAni, TagCur, BadgeAni, SubStaticFmt, SubAniFmt, InfoHotFmt;
        public string BtnApply, BtnRestore, BtnFolder, HintDefault, Footer;
        public string StatusApplied, StatusCheckFail, StatusApplyFail, StatusRestored, StatusFolderOk, StatusFolderFail;

        public static PackDef Whale()
        {
            PackDef p = new PackDef();
            p.Id = "whale";
            p.WindowTitle = "小鲸鱼光标 · Cursor Skins";
            p.Title = "小鲸鱼光标";
            p.Subtitle = "Coopanion 小鲸鱼 · 15 枚表情光标 · 深蓝治愈系鼠标皮肤";
            p.Labels = new string[] { "正常选择", "帮助选择", "后台运行", "忙碌", "精确选择", "文本选择", "手写输入", "不可用", "垂直调整", "水平调整", "对角调整一", "对角调整二", "移动", "候选选择", "链接选择" };
            p.Descs = new string[] {
                "小鲸鱼贴着经典指针探头微笑，最日常的「正常选择」",
                "惊讶的小鲸鱼顶着晃动的问号徽章——「帮助选择」",
                "小鲸鱼在后台悄悄打字，三个小球轮流跳动——「后台运行」",
                "困困的小鲸鱼被旋转光环包围——「忙碌」",
                "瞄准环 + 十字刻度，小鲸鱼在旁边两眼放光——「精确选择」",
                "带衬线的蓝色 I 形光标，小鲸鱼眨眼探头——「文本选择」",
                "金色笔尖的蓝杆钢笔，小鲸鱼在笔杆旁探头——「手写输入」",
                "红色禁止环配上委屈的小鲸鱼——「不可用」",
                "上下双箭头，小鲸鱼在箭头后张望——「垂直调整大小」",
                "左右双箭头，小鲸鱼趴在箭头上方——「水平调整大小」",
                "左上—右下对角双箭头，小鲸鱼在右上角探头——「对角调整一」",
                "左下—右上对角双箭头，小鲸鱼眨眼——「对角调整二」",
                "四向移动箭头 + 中心金点，小鲸鱼元气满满——「移动」",
                "向上粗箭头，小鲸鱼托腮思考——「候选选择」",
                "竖起食指的蓝手套，小鲸鱼在掌边探头——「链接选择」"
            };
            p.BgTop = Color.FromArgb(9, 13, 33); p.BgBot = Color.FromArgb(15, 23, 56);
            p.CardTop = Color.FromArgb(26, 37, 84); p.CardBot = Color.FromArgb(18, 26, 62);
            p.CardSelTop = Color.FromArgb(36, 52, 112); p.CardSelBot = Color.FromArgb(22, 33, 80);
            p.CardHovTop = Color.FromArgb(31, 44, 96); p.CardHovBot = Color.FromArgb(21, 31, 72);
            p.Accent = Color.FromArgb(110, 140, 255); p.AccentDeep = Color.FromArgb(62, 91, 240);
            p.Btn1 = Color.FromArgb(124, 150, 255); p.Btn2 = Color.FromArgb(62, 91, 240);
            p.Btn1H = Color.FromArgb(150, 172, 255); p.Btn2H = Color.FromArgb(96, 122, 255);
            p.Btn1P = Color.FromArgb(84, 112, 236); p.Btn2P = Color.FromArgb(44, 68, 205);
            p.Hero1 = Color.FromArgb(124, 150, 255); p.Hero2 = Color.FromArgb(54, 82, 232);
            p.TextDim = Color.FromArgb(143, 163, 232); p.TextSoft = Color.FromArgb(196, 209, 250);
            p.StrokeBase = Color.FromArgb(26, 140, 165, 255); p.StrokeHov = Color.FromArgb(70, 130, 155, 255);
            p.StrokeSel = Color.FromArgb(210, 124, 152, 255); p.SelGlow = Color.FromArgb(34, 110, 140, 255); p.SelGlowFill = Color.FromArgb(26, 255, 255, 255);
            p.Glow1 = Color.FromArgb(46, 77, 107, 254); p.Glow2 = Color.FromArgb(30, 64, 175, 255); p.Glow3 = Color.FromArgb(22, 255, 202, 104);
            p.PanelTop = Color.FromArgb(23, 34, 78); p.PanelBot = Color.FromArgb(16, 24, 58); p.PanelStroke = Color.FromArgb(30, 140, 165, 255);
            p.TrialBg = Color.FromArgb(13, 21, 52); p.TrialHoverBg = Color.FromArgb(20, 32, 76);
            p.TrialStroke = Color.FromArgb(64, 72, 112, 220); p.TrialStrokeHov = Color.FromArgb(110, 140, 255);
            p.ChipBg = Color.FromArgb(20, 32, 78); p.ChipHoverBg = Color.FromArgb(30, 50, 120);
            p.ChipText = Color.FromArgb(146, 176, 255); p.ChipDim = Color.FromArgb(130, 162, 232);
            p.ChipStroke = Color.FromArgb(40, 120, 150, 255); p.ChipStrokeHov = Color.FromArgb(130, 140, 170, 255);
            p.NoteCol = Color.FromArgb(122, 140, 200); p.FooterCol = Color.FromArgb(100, 118, 176); p.HintCol = Color.FromArgb(122, 142, 205);
            p.StatusGood = Color.FromArgb(160, 214, 198); p.StatusBad = Color.FromArgb(255, 150, 160);
            p.LegendCol = Color.FromArgb(200, 212, 250); p.InputTextCol = Color.FromArgb(146, 176, 255); p.GlowPreview = Color.FromArgb(40, 86, 112, 255);
            p.TabAuto = "自动"; p.TabWhale = "中文 · 小鲸鱼"; p.TabGpt = "EN · GPT";
            p.PillOn = "已启用 · 小鲸鱼光标"; p.PillOff = "未启用 · 系统默认光标";
            p.TrialTitle = "试一试 · 真实指针演示";
            p.TrialHint = "把鼠标移到下面的区域，指针会直接变成对应的小鲸鱼光标";
            p.TrialInputText = "在这里划过体验「文本选择」…";
            p.TrialLinkText = "链接选择 · 点我";
            p.TrialNoText = "× 不可用";
            p.TrialBusyText = "忙碌中 · 转圈";
            p.TrialNote1 = "其余光标（正常选择、帮助选择、后台运行、精确选择、手写、调整大小、移动等）会在一键应用后随鼠标场景自动出现。";
            p.TrialNote2 = "提示：右侧大图会以 12 FPS 循环播放动态光标；点击任意卡片可单独查看。";
            p.PreviewLabel = "实时预览"; p.TagAni = "ANI 动态"; p.TagCur = "CUR 静态"; p.BadgeAni = "动态";
            p.SubStaticFmt = "{0} · 静态 · 32/48/64/96 px";
            p.SubAniFmt = "{0} · 动态 {1} 帧 @ {2} FPS";
            p.InfoHotFmt = "热点 ({0}, {1}) @32px  ·  4 档尺寸  ·  注册表项 {2}";
            p.BtnApply = "一键应用小鲸鱼光标"; p.BtnRestore = "恢复系统光标"; p.BtnFolder = "打开光标文件夹";
            p.HintDefault = "首次应用会自动备份当前光标\n随时可以一键还原";
            p.Footer = "小鲸鱼表情渲染自 Coopanion 小鲸鱼形象 · 仅修改当前用户（HKCU）光标设置 · 不写系统目录，无需管理员权限";
            p.StatusApplied = "已应用！移动鼠标，小鲸鱼就跟着你了";
            p.StatusCheckFail = "注册表已写入，但状态校验未通过";
            p.StatusApplyFail = "应用失败：";
            p.StatusRestored = "已恢复原光标设置，可随时再次应用";
            p.StatusFolderOk = "已打开光标文件所在文件夹";
            p.StatusFolderFail = "打开失败：";
            return p;
        }

        public static PackDef Gpt()
        {
            PackDef p = new PackDef();
            p.Id = "gpt";
            p.WindowTitle = "GPT Cursor · Cursor Skins";
            p.Title = "GPT Cursor";
            p.Subtitle = "Coopanion GPT maid · 15 expression cursors · warm orange skin";
            p.Labels = new string[] { "Normal Select", "Help Select", "Working in BG", "Busy", "Precision", "Text Select", "Handwriting", "Unavailable", "Vertical Resize", "Horizontal Resize", "Diagonal 1", "Diagonal 2", "Move", "Alternate", "Link Select" };
            p.Descs = new string[] {
                "GPT maid peeks out beside the classic pointer — Normal Select",
                "Surprised GPT maid under a bobbing question badge — Help Select",
                "GPT maid typing away, three dots bouncing in turn — Working in Background",
                "Sleepy GPT maid wrapped in a spinning ring — Busy",
                "Aiming ring + tick marks, GPT maid wide-eyed beside it — Precision Select",
                "Serif orange I-beam with a winking GPT maid — Text Select",
                "Golden-nib pen with an orange barrel — Handwriting",
                "Red forbidden ring with a sad GPT maid — Unavailable",
                "Up-down double arrow, GPT maid peeking behind — Vertical Resize",
                "Left-right double arrow, GPT maid resting on top — Horizontal Resize",
                "Top-left to bottom-right double arrow — Diagonal Resize 1",
                "Bottom-left to top-right double arrow, GPT maid winking — Diagonal Resize 2",
                "Four-way move arrows + cream dot, GPT maid full of energy — Move",
                "Thick up arrow with a thoughtful GPT maid — Alternate Select",
                "Orange glove pointing up with GPT maid by the palm — Link Select"
            };
            p.BgTop = Color.FromArgb(24, 15, 12); p.BgBot = Color.FromArgb(46, 26, 17);
            p.CardTop = Color.FromArgb(62, 38, 27); p.CardBot = Color.FromArgb(40, 24, 16);
            p.CardSelTop = Color.FromArgb(104, 56, 28); p.CardSelBot = Color.FromArgb(64, 34, 17);
            p.CardHovTop = Color.FromArgb(80, 47, 30); p.CardHovBot = Color.FromArgb(50, 29, 18);
            p.Accent = Color.FromArgb(255, 150, 80); p.AccentDeep = Color.FromArgb(226, 96, 32);
            p.Btn1 = Color.FromArgb(255, 162, 94); p.Btn2 = Color.FromArgb(232, 98, 38);
            p.Btn1H = Color.FromArgb(255, 190, 134); p.Btn2H = Color.FromArgb(250, 124, 58);
            p.Btn1P = Color.FromArgb(230, 128, 62); p.Btn2P = Color.FromArgb(188, 72, 22);
            p.Hero1 = Color.FromArgb(255, 176, 108); p.Hero2 = Color.FromArgb(206, 82, 24);
            p.TextDim = Color.FromArgb(228, 180, 150); p.TextSoft = Color.FromArgb(250, 226, 208);
            p.StrokeBase = Color.FromArgb(64, 255, 150, 80); p.StrokeHov = Color.FromArgb(120, 255, 172, 112);
            p.StrokeSel = Color.FromArgb(220, 255, 198, 132); p.SelGlow = Color.FromArgb(60, 255, 150, 80); p.SelGlowFill = Color.FromArgb(26, 255, 240, 220);
            p.Glow1 = Color.FromArgb(56, 242, 112, 45); p.Glow2 = Color.FromArgb(34, 255, 160, 70); p.Glow3 = Color.FromArgb(24, 255, 214, 140);
            p.PanelTop = Color.FromArgb(60, 36, 25); p.PanelBot = Color.FromArgb(38, 22, 15); p.PanelStroke = Color.FromArgb(56, 255, 150, 80);
            p.TrialBg = Color.FromArgb(32, 19, 14); p.TrialHoverBg = Color.FromArgb(70, 40, 22);
            p.TrialStroke = Color.FromArgb(90, 190, 110, 70); p.TrialStrokeHov = Color.FromArgb(255, 150, 80);
            p.ChipBg = Color.FromArgb(62, 38, 26); p.ChipHoverBg = Color.FromArgb(104, 56, 28);
            p.ChipText = Color.FromArgb(255, 186, 128); p.ChipDim = Color.FromArgb(238, 190, 152);
            p.ChipStroke = Color.FromArgb(70, 255, 150, 80); p.ChipStrokeHov = Color.FromArgb(150, 255, 180, 120);
            p.NoteCol = Color.FromArgb(206, 162, 134); p.FooterCol = Color.FromArgb(176, 132, 104); p.HintCol = Color.FromArgb(210, 168, 140);
            p.StatusGood = Color.FromArgb(255, 206, 156); p.StatusBad = Color.FromArgb(255, 150, 160);
            p.LegendCol = Color.FromArgb(250, 228, 212); p.InputTextCol = Color.FromArgb(255, 186, 128); p.GlowPreview = Color.FromArgb(44, 255, 140, 70);
            p.TabAuto = "Auto"; p.TabWhale = "中文 · 小鲸鱼"; p.TabGpt = "EN · GPT";
            p.PillOn = "Active · GPT Cursor"; p.PillOff = "Off · System default cursor";
            p.TrialTitle = "Try it · live pointer demo";
            p.TrialHint = "Hover over the areas below — the pointer turns into the real GPT cursor";
            p.TrialInputText = "Hover here for the Text Select I-beam...";
            p.TrialLinkText = "Link Select · hover";
            p.TrialNoText = "× Unavailable";
            p.TrialBusyText = "Busy · spinning";
            p.TrialNote1 = "Other cursors (Normal, Help, Background, Precision, Pen, Resize, Move...) appear automatically once applied.";
            p.TrialNote2 = "Tip: the large preview loops animated cursors at 12 FPS. Click any card to inspect it.";
            p.PreviewLabel = "Live preview"; p.TagAni = "ANI 12fps"; p.TagCur = "CUR static"; p.BadgeAni = "ANIM";
            p.SubStaticFmt = "{0} · static · 32/48/64/96 px";
            p.SubAniFmt = "{0} · animated {1} frames @ {2} FPS";
            p.InfoHotFmt = "Hotspot ({0}, {1}) @32px  ·  4 sizes  ·  registry {2}";
            p.BtnApply = "Apply GPT cursors"; p.BtnRestore = "Restore cursors"; p.BtnFolder = "Open folder";
            p.HintDefault = "First apply backs up your current cursors automatically\nYou can restore them anytime";
            p.Footer = "GPT character rendered from Coopanion (chatgpt scheme) · current user only (HKCU) · no system files, no admin";
            p.StatusApplied = "Applied! Move the mouse and GPT follows you";
            p.StatusCheckFail = "Registry written, but status check failed";
            p.StatusApplyFail = "Apply failed: ";
            p.StatusRestored = "Original cursors restored — apply again anytime";
            p.StatusFolderOk = "Opened the cursor folder";
            p.StatusFolderFail = "Open failed: ";
            return p;
        }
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
        [DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();
        [DllImport("kernel32.dll")]
        private static extern ushort GetSystemDefaultUILanguage();

        // ---- 实时输入语言 / IME 状态探测 ----
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")]
        private static extern IntPtr GetKeyboardLayout(uint idThread);
        [DllImport("imm32.dll")]
        private static extern IntPtr ImmGetDefaultIMEWnd(IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SendMessageTimeoutPtr(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const uint WM_IME_CONTROL = 0x0283;
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const int IMC_GETCONVERSIONMODE = 0x0001;
        private const int IME_CMODE_NATIVE = 0x0001;   // 中文（母语）输入态；为 0 则是英文/字母数字态
        private const uint SMTO_ABORTIFHUNG = 0x0002;

        private const string CursorsReg = @"Control Panel\Cursors";
        private const string AppReg = @"Software\CursorSkins";
        private const string RunReg = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "LittleWhaleCursor";
        private const uint SPI_SETCURSORS = 0x0057;

        // ---------------- 几何
        private const int CW = 1140, CH = 752;
        private const int GX = 24, GY = 104, CARDW = 148, CARDH = 142, GAPX = 12, GAPY = 12;
        private const int RX = 828, RW = 288;

        private readonly Rectangle[] _cardRects = new Rectangle[15];
        private readonly Rectangle _btnApply = new Rectangle(RX, 540, RW, 52);
        private readonly Rectangle _btnRestore = new Rectangle(RX, 604, 140, 40);
        private readonly Rectangle _btnFolder = new Rectangle(RX + 148, 604, 140, 40);
        private readonly Rectangle _btnMin = new Rectangle(1072, 10, 30, 28);
        private readonly Rectangle _btnClose = new Rectangle(1106, 10, 30, 28);
        // 语言 / 角色包切换标签
        private readonly Rectangle _tabAuto = new Rectangle(498, 14, 58, 30);
        private readonly Rectangle _tabWhale = new Rectangle(560, 14, 122, 30);
        private readonly Rectangle _tabGpt = new Rectangle(686, 14, 92, 30);
        // 试笔区
        private readonly Rectangle _trialInput = new Rectangle(46, 606, 318, 44);
        private readonly Rectangle _trialLink = new Rectangle(378, 612, 140, 34);
        private readonly Rectangle _trialNo = new Rectangle(526, 612, 112, 34);
        private readonly Rectangle _trialBusy = new Rectangle(646, 612, 122, 34);
        private readonly Rectangle _headerDrag = new Rectangle(0, 0, 1070, 44);

        // ---------------- 状态
        private PackDef _whaleDef, _gptDef, _p;
        private string _pack = "whale";          // 当前预览/生效包
        private string _mode = "auto";           // auto | whale | gpt
        private string _inputPack = "whale";     // 实时探测到当前输入语言对应的包（zh→whale，en→gpt）
        private long _lastLangPollMs = -1000;    // 上次输入语言轮询时刻（_clock 毫秒）
        private string _appliedPack = null;      // 注册表里当前应用的包（null = 未应用）
        private List<Slot> _slots;
        private readonly Dictionary<string, Image> _uiCache = new Dictionary<string, Image>();
        private readonly Dictionary<string, Image> _heroes = new Dictionary<string, Image>();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly Timer _timer = new Timer();
        private int _selected = 0;
        private int _hoverCard = -1;
        private int _hoverBtn = -1;       // 0 apply, 1 restore, 2 folder
        private int _pressedBtn = -1;
        private int _hoverTab = -1;       // 0 auto, 1 whale, 2 gpt
        private int _pressedTab = -1;
        private bool _hoverClose, _hoverMin;
        private string _trialHover = null;
        private readonly Dictionary<string, Cursor> _trialCursors = new Dictionary<string, Cursor>();
        private string _status = "";
        private bool _statusGood = true;

        // ---------------- 系统托盘
        private NotifyIcon _tray;
        private ContextMenuStrip _trayMenu;
        private ToolStripMenuItem _miShow, _miAuto, _miWhale, _miGpt, _miApply, _miRestore, _miFolder, _miAutoStart, _miExit;
        private ToolStripMenuItem _miScreenshot, _miScreenshotKey, _miScreenshotNow, _miScreenshotFolder;
        private Icon _icoWhale, _icoGpt, _fallbackIcon;
        private bool _reallyExit;
        private bool _trayHintShown;
        private bool _autoStart = true;
        private bool _startMinimized;
        private bool _allowShow;
        private bool _screenshotEnabled;
        private bool _screenshotHotkeyRegistered;
        private string _screenshotHotkey = "Ctrl+Alt+S";
        private const int ScreenshotHotkeyId = 0x9001;

        private string DataDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CursorSkins"); } }
        private string PackDir(string pack) { return Path.Combine(Path.Combine(DataDir, "pack"), pack); }
        private string BackupPath { get { return Path.Combine(DataDir, "original.txt"); } }
        private string ScreenshotDir { get { return Path.Combine(DataDir, "screenshots"); } }

        public MainForm()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(CW, CH);
            BackColor = Color.FromArgb(9, 13, 33);
            try { _fallbackIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); if (_fallbackIcon != null) this.Icon = _fallbackIcon; } catch { }
            Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel);

            _whaleDef = PackDef.Whale();
            _gptDef = PackDef.Gpt();
            BuildSlots();
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 5; c++)
                    _cardRects[r * 5 + c] = new Rectangle(GX + c * (CARDW + GAPX), GY + r * (CARDH + GAPY), CARDW, CARDH);

            _startMinimized = HasMinimizedArg();
            LoadMode();
            LoadAutoStart();
            LoadScreenshotSettings();
            SyncAutostart();
            _inputPack = DetectSystemPack();   // 启动初值：系统 UI 语言；运行期由 PollInputLanguage 实时更新
            _pack = EffectivePack();
            _p = _pack == "gpt" ? _gptDef : _whaleDef;
            Text = _p.WindowTitle;
            LoadResources();
            EnsurePackExtracted(_pack);
            _appliedPack = IsAppliedPack();
            BuildTray();

            if (_startMinimized)
            {
                _trayHintShown = true;
                Hide();
            }

            // 表单默认光标用皮肤箭头（加载失败则保持系统默认）
            Cursor initArrow = SkinArrowCursor();
            if (initArrow != null) Cursor = initArrow;

            _timer.Interval = 45;
            _timer.Tick += delegate { OnTick(); };
            _timer.Start();
        }

        private void OnTick()
        {
            long now = _clock.ElapsedMilliseconds;
            if (now - _lastLangPollMs >= 120)
            {
                _lastLangPollMs = now;
                PollInputLanguage();
            }
            if (Visible) Invalidate();
        }

        // ================================================================ 语言 / 模式
        private static string DetectSystemPack()
        {
            try
            {
                ushort lang = GetUserDefaultUILanguage();
                ushort primary = (ushort)(lang & 0x3FF);
                if (primary == 0x04) return "whale";   // LANG_CHINESE
                if (primary == 0) { primary = (ushort)(GetSystemDefaultUILanguage() & 0x3FF); if (primary == 0x04) return "whale"; }
                return "gpt";
            }
            catch { return "whale"; }
        }

        private void LoadMode()
        {
            _mode = "auto";
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(AppReg, false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("Mode", "auto");
                        string s = v == null ? "auto" : v.ToString();
                        if (s == "whale" || s == "gpt" || s == "auto") _mode = s;
                    }
                }
            }
            catch { }
        }

        private void SaveMode()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(AppReg))
                {
                    if (k != null) k.SetValue("Mode", _mode, RegistryValueKind.String);
                }
            }
            catch { }
        }

        private static bool HasMinimizedArg()
        {
            foreach (string arg in Environment.GetCommandLineArgs())
            {
                string a = (arg ?? string.Empty).Trim().ToLowerInvariant();
                if (a == "--minimized" || a == "-minimized" || a == "/minimized" ||
                    a == "--background" || a == "-background" || a == "/background")
                    return true;
            }
            return false;
        }

        private void LoadAutoStart()
        {
            _autoStart = true;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(AppReg, false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AutoStart", null);
                        if (v != null)
                        {
                            string s = v.ToString().Trim().ToLowerInvariant();
                            _autoStart = !(s == "0" || s == "false" || s == "no" || s == "off" || s == "disabled");
                        }
                    }
                }
            }
            catch { }
            SaveAutoStartPreference();
        }

        private void SaveAutoStartPreference()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(AppReg))
                {
                    if (k != null) k.SetValue("AutoStart", _autoStart ? 1 : 0, RegistryValueKind.DWord);
                }
            }
            catch { }
        }

        private void SyncAutostart()
        {
            if (_autoStart) RegisterAutostart();
            else UnregisterAutostart();
        }

        private static string AutostartCommand()
        {
            string exe = Application.ExecutablePath;
            if (string.IsNullOrEmpty(exe)) exe = Assembly.GetExecutingAssembly().Location;
            return "\"" + exe + "\" --minimized";
        }

        private void RegisterAutostart()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunReg))
                {
                    if (k != null) k.SetValue(RunValueName, AutostartCommand(), RegistryValueKind.String);
                }
            }
            catch { }
        }

        private void UnregisterAutostart()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunReg, true))
                {
                    if (k != null) k.DeleteValue(RunValueName, false);
                }
            }
            catch { }
        }

        private void SetAutoStart(bool enabled)
        {
            _autoStart = enabled;
            SaveAutoStartPreference();
            SyncAutostart();
            UpdateTrayMenu();
            ShowBalloon("小鲸鱼 & GPT 光标", enabled ? "开机自启已开启：下次登录后将在托盘后台运行。" : "开机自启已关闭：下次登录不会自动启动。");
            if (Visible) Invalidate();
        }

        // ================================================================ 截图快捷键
        private void LoadScreenshotSettings()
        {
            _screenshotEnabled = false;
            _screenshotHotkey = "Ctrl+Alt+S";
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(AppReg, false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("ScreenshotEnabled", null);
                        if (v != null)
                        {
                            string s = v.ToString().Trim().ToLowerInvariant();
                            _screenshotEnabled = !(s == "0" || s == "false" || s == "no" || s == "off" || s == "disabled");
                        }
                        object h = k.GetValue("ScreenshotHotkey", null);
                        if (h != null)
                        {
                            uint mods, vk;
                            if (TryParseHotkey(h.ToString(), out mods, out vk)) _screenshotHotkey = FormatHotkey(mods, vk);
                        }
                    }
                }
            }
            catch { }
            SaveScreenshotSettings();
        }

        private void SaveScreenshotSettings()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(AppReg))
                {
                    if (k != null)
                    {
                        k.SetValue("ScreenshotEnabled", _screenshotEnabled ? 1 : 0, RegistryValueKind.DWord);
                        k.SetValue("ScreenshotHotkey", _screenshotHotkey, RegistryValueKind.String);
                    }
                }
            }
            catch { }
        }

        private static bool TryParseHotkey(string text, out uint modifiers, out uint vk)
        {
            modifiers = 0; vk = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            Keys? mainKey = null;
            foreach (string raw in text.Split('+', '-', '/'))
            {
                string token = raw.Trim().ToLowerInvariant();
                if (token.Length == 0) continue;
                if (token == "ctrl" || token == "control" || token == "ctrlkey") modifiers |= MOD_CONTROL;
                else if (token == "alt" || token == "menu") modifiers |= MOD_ALT;
                else if (token == "shift" || token == "shiftkey") modifiers |= MOD_SHIFT;
                else if (token == "win" || token == "super" || token == "lwin" || token == "rwin") modifiers |= MOD_WIN;
                else
                {
                    if (mainKey != null) return false;
                    Keys key;
                    if (!TryParseKey(token, out key)) return false;
                    if (IsModifierKey(key)) return false;
                    mainKey = key;
                }
            }
            if (mainKey == null) return false;
            vk = (uint)(int)mainKey.Value;
            return true;
        }

        private static bool TryParseKey(string token, out Keys key)
        {
            key = Keys.None;
            token = token.ToLowerInvariant();
            if (token.Length == 1)
            {
                char c = token[0];
                if (c >= 'a' && c <= 'z') { key = (Keys)(Keys.A + (c - 'a')); return true; }
                if (c >= '0' && c <= '9') { key = (Keys)(Keys.D0 + (c - '0')); return true; }
            }
            if (token.StartsWith("numpad"))
            {
                string n = token.Substring(6);
                if (n.Length == 1 && n[0] >= '0' && n[0] <= '9') { key = (Keys)(Keys.NumPad0 + (n[0] - '0')); return true; }
            }
            if (token.StartsWith("f") && token.Length >= 2 && token.Length <= 3)
            {
                int f;
                if (int.TryParse(token.Substring(1), out f) && f >= 1 && f <= 12) { key = (Keys)(Keys.F1 + (f - 1)); return true; }
            }
            try
            {
                object parsed = Enum.Parse(typeof(Keys), token, true);
                if (parsed != null) { key = (Keys)parsed; return key != Keys.None; }
            }
            catch { }
            return false;
        }

        private static bool IsModifierKey(Keys key)
        {
            return key == Keys.Control || key == Keys.ControlKey || key == Keys.Alt || key == Keys.Menu ||
                   key == Keys.Shift || key == Keys.ShiftKey || key == Keys.LWin || key == Keys.RWin;
        }

        private static string FormatHotkey(uint modifiers, uint vk)
        {
            List<string> parts = new List<string>();
            if ((modifiers & MOD_CONTROL) != 0) parts.Add("Ctrl");
            if ((modifiers & MOD_ALT) != 0) parts.Add("Alt");
            if ((modifiers & MOD_SHIFT) != 0) parts.Add("Shift");
            if ((modifiers & MOD_WIN) != 0) parts.Add("Win");
            parts.Add(KeyName((Keys)(int)vk));
            return string.Join("+", parts.ToArray());
        }

        private static string KeyName(Keys key)
        {
            if (key >= Keys.A && key <= Keys.Z) return key.ToString();
            if (key >= Keys.D0 && key <= Keys.D9) return key.ToString().Substring(1);
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9) return "Num" + (key - Keys.NumPad0);
            if (key >= Keys.F1 && key <= Keys.F12) return key.ToString();
            switch (key)
            {
                case Keys.Space: return "Space";
                case Keys.Enter: return "Enter";
                case Keys.Tab: return "Tab";
                case Keys.Escape: return "Esc";
                case Keys.Back: return "Backspace";
                case Keys.Delete: return "Del";
                case Keys.Insert: return "Ins";
                case Keys.Home: return "Home";
                case Keys.End: return "End";
                case Keys.PageUp: return "PgUp";
                case Keys.PageDown: return "PgDn";
                case Keys.Left: return "Left";
                case Keys.Up: return "Up";
                case Keys.Right: return "Right";
                case Keys.Down: return "Down";
                case Keys.PrintScreen: return "PrtSc";
                case Keys.CapsLock: return "CapsLock";
                default: return key.ToString();
            }
        }

        private static bool TryParseHotkeyToKeys(string text, out Keys modifiers, out Keys key)
        {
            modifiers = Keys.None; key = Keys.None;
            uint mods, vk;
            if (!TryParseHotkey(text, out mods, out vk)) return false;
            if ((mods & MOD_CONTROL) != 0) modifiers |= Keys.Control;
            if ((mods & MOD_ALT) != 0) modifiers |= Keys.Alt;
            if ((mods & MOD_SHIFT) != 0) modifiers |= Keys.Shift;
            if ((mods & MOD_WIN) != 0) modifiers |= Keys.LWin;
            key = (Keys)(int)vk;
            return true;
        }

        private void UpdateScreenshotHotkey()
        {
            UnregisterScreenshotHotkey();
            if (!_screenshotEnabled || !IsHandleCreated) return;
            uint mods, vk;
            if (!TryParseHotkey(_screenshotHotkey, out mods, out vk))
            {
                ShowBalloon("小鲸鱼 & GPT 光标", "截图快捷键格式无效，请重新设置。");
                return;
            }
            if (RegisterHotKey(Handle, ScreenshotHotkeyId, mods, vk))
            {
                _screenshotHotkeyRegistered = true;
            }
            else
            {
                ShowBalloon("小鲸鱼 & GPT 光标", "截图快捷键已被其他程序占用，请换一个组合。");
            }
        }

        private void UnregisterScreenshotHotkey()
        {
            if (_screenshotHotkeyRegistered)
            {
                try { UnregisterHotKey(Handle, ScreenshotHotkeyId); } catch { }
                _screenshotHotkeyRegistered = false;
            }
        }

        private void SetScreenshotEnabled(bool enabled)
        {
            _screenshotEnabled = enabled;
            SaveScreenshotSettings();
            UpdateScreenshotHotkey();
            UpdateTrayMenu();
            ShowBalloon("小鲸鱼 & GPT 光标", enabled ? "截图能力已开启：按 " + _screenshotHotkey + " 即可截图。" : "截图能力已关闭。");
            if (Visible) Invalidate();
        }

        private void EditScreenshotHotkey()
        {
            Keys mods, key;
            if (!TryParseHotkeyToKeys(_screenshotHotkey, out mods, out key)) { mods = Keys.None; key = Keys.S; }
            using (HotkeyDialog dlg = new HotkeyDialog(mods, key))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedKey != Keys.None)
                {
                    _screenshotHotkey = HotkeyDialog.FormatKeys(dlg.SelectedModifiers, dlg.SelectedKey);
                    SaveScreenshotSettings();
                    UpdateScreenshotHotkey();
                    UpdateTrayMenu();
                    ShowBalloon("小鲸鱼 & GPT 光标", "截图快捷键已更新为 " + _screenshotHotkey + "。");
                }
            }
        }

        private static Rectangle VirtualScreenBounds()
        {
            Rectangle bounds = Rectangle.Empty;
            foreach (Screen sc in Screen.AllScreens) bounds = Rectangle.Union(bounds, sc.Bounds);
            if (bounds.IsEmpty) bounds = Screen.PrimaryScreen.Bounds;
            return bounds;
        }

        private void CaptureScreenshot()
        {
            bool wasVisible = Visible;
            try
            {
                Directory.CreateDirectory(ScreenshotDir);
                Rectangle bounds = VirtualScreenBounds();
                if (wasVisible) Hide();
                Application.DoEvents();
                System.Threading.Thread.Sleep(120);

                using (Bitmap bmp = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bmp.Size, CopyPixelOperation.SourceCopy);
                    }
                    string fileName = "截图_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + DateTime.Now.Millisecond.ToString("000") + ".png";
                    string path = Path.Combine(ScreenshotDir, fileName);
                    bmp.Save(path, ImageFormat.Png);
                    try { Clipboard.SetImage(bmp); } catch { }

                    _statusGood = true;
                    _status = "截图已保存：" + path;
                    ShowBalloon("小鲸鱼 & GPT 光标", "截图已保存并复制到剪贴板：" + path);
                }
            }
            catch (Exception ex)
            {
                _statusGood = false;
                _status = "截图失败：" + ex.Message;
                try { System.IO.File.WriteAllText(Path.Combine(DataDir, "screenshot-error.txt"), ex.ToString(), new UTF8Encoding(false)); } catch { }
                ShowBalloon("小鲸鱼 & GPT 光标", _status);
            }
            finally
            {
                if (wasVisible && !Visible) Show();
            }
            if (Visible) Invalidate();
        }

        private void OpenScreenshotFolder()
        {
            try
            {
                Directory.CreateDirectory(ScreenshotDir);
                Process.Start("explorer.exe", "\"" + ScreenshotDir + "\"");
            }
            catch (Exception ex)
            {
                _statusGood = false;
                _status = "无法打开截图文件夹：" + ex.Message;
                if (Visible) Invalidate();
            }
        }

        // 查询某窗口当前输入语言桶：1 = 中文输入态，0 = 英文/非中文输入态，-1 = 无法判断（保持上次状态）
        private static int QueryInputBucket(IntPtr fg)
        {
            try
            {
                uint pid; uint tid = GetWindowThreadProcessId(fg, out pid);
                if (tid == 0) return -1;
                IntPtr hkl = GetKeyboardLayout(tid);
                if (hkl == IntPtr.Zero) return -1;
                uint langId = (uint)(hkl.ToInt64() & 0xFFFF);
                uint primary = langId & 0x3FF;
                if (primary != 0x04) return 0;              // 非中文键盘布局（英文 US 等）→ EN
                IntPtr ime = ImmGetDefaultIMEWnd(fg);       // 中文布局：再看 IME 是「中」还是「英」
                if (ime != IntPtr.Zero)
                {
                    IntPtr res;
                    IntPtr ok = SendMessageTimeoutPtr(ime, WM_IME_CONTROL, (IntPtr)IMC_GETCONVERSIONMODE, IntPtr.Zero, SMTO_ABORTIFHUNG, 80, out res);
                    if (ok != IntPtr.Zero)
                    {
                        int mode = res.ToInt32();
                        return ((mode & IME_CMODE_NATIVE) != 0) ? 1 : 0;
                    }
                }
                return -1;
            }
            catch { return -1; }
        }

        // 实时侦测前台窗口的中英文输入态；自动模式下立即把皮肤切到对应角色包（并同步系统光标）
        private void PollInputLanguage()
        {
            try
            {
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero) return;
                uint pid; GetWindowThreadProcessId(fg, out pid);
                int b = QueryInputBucket(fg);
                if (b < 0) return;
                bool own = (pid == (uint)Process.GetCurrentProcess().Id);
                // 本程序窗口没有文本输入焦点，IME 状态常为默认 0；此时只在明确为中文态时采信，避免点一下本窗口就误切英文
                if (own && b != 1) return;
                string cur = b == 1 ? "whale" : "gpt";
                if (cur == _inputPack) return;
                _inputPack = cur;
                if (_mode != "auto") return;               // 手动锁定（中文·小鲸鱼 / EN·GPT）时不自动切
                ApplyAutoPack(cur);
            }
            catch { }
        }

        private void ApplyAutoPack(string target)
        {
            if (target != _pack) SwitchPack(target);
            if (_appliedPack != null)
            {
                string msg;
                if (ApplyCursors(target, out msg))
                {
                    _appliedPack = IsAppliedPack();
                    _statusGood = true;
                    _status = DefOf(target).StatusApplied;
                }
                else
                {
                    _statusGood = false;
                    _status = DefOf(target).StatusApplyFail + msg;
                }
            }
            UpdateTrayVisuals();
            if (Visible) Invalidate();
        }

        private string EffectivePack()
        {
            if (_mode == "whale" || _mode == "gpt") return _mode;
            return _inputPack;
        }

        private PackDef DefOf(string pack) { return pack == "gpt" ? _gptDef : _whaleDef; }

        // ================================================================ 数据
        private void BuildSlots()
        {
            _slots = new List<Slot>();
            AddSlot("01", "Arrow", "static", 1, 0, "01_arrow.cur", 14, 13);
            AddSlot("02", "Help", "ani", 12, 12, "02_help.ani", 12, 12);
            AddSlot("03", "AppStarting", "ani", 12, 12, "03_appstarting.ani", 12, 12);
            AddSlot("04", "Wait", "ani", 12, 12, "04_wait.ani", 192, 194);
            AddSlot("05", "Crosshair", "static", 1, 0, "05_crosshair.cur", 172, 192);
            AddSlot("06", "IBeam", "static", 1, 0, "06_ibeam.cur", 150, 150);
            AddSlot("07", "NWPen", "static", 1, 0, "07_nwpen.cur", 48, 338);
            AddSlot("08", "No", "static", 1, 0, "08_no.cur", 162, 196);
            AddSlot("09", "SizeNS", "static", 1, 0, "09_sizens.cur", 150, 192);
            AddSlot("10", "SizeWE", "static", 1, 0, "10_sizewe.cur", 192, 208);
            AddSlot("11", "SizeNWSE", "static", 1, 0, "11_sizenwse.cur", 190, 192);
            AddSlot("12", "SizeNESW", "static", 1, 0, "12_sizenesw.cur", 192, 194);
            AddSlot("13", "SizeAll", "static", 1, 0, "13_sizeall.cur", 186, 192);
            AddSlot("14", "UpArrow", "static", 1, 0, "14_uparrow.cur", 150, 34);
            AddSlot("15", "Hand", "static", 1, 0, "15_hand.cur", 85, 46);
        }

        private void AddSlot(string id, string key, string kind, int frames, int fps, string file, float hx, float hy)
        {
            Slot s = new Slot();
            s.Id = id; s.Key = key; s.Kind = kind; s.Frames = frames; s.Fps = fps;
            s.File = file; s.HotX = hx; s.HotY = hy;
            _slots.Add(s);
        }

        private Stream Res(string name)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            return asm.GetManifestResourceStream(name);
        }

        private void LoadResources()
        {
            // 托盘 / 窗口图标：两套角色各内嵌一个多尺寸 ico
            foreach (string pk in new string[] { "whale", "gpt" })
            {
                using (Stream st = Res("icon." + pk))
                {
                    if (st == null) continue;
                    try
                    {
                        Icon ic = new Icon(st);
                        if (pk == "gpt") _icoGpt = ic; else _icoWhale = ic;
                    }
                    catch { }
                }
            }
            foreach (string pk in new string[] { "whale", "gpt" })
            {
                using (Stream st = Res("hero." + pk))
                {
                    if (st != null) { using (Image im = Image.FromStream(st)) _heroes[pk] = new Bitmap(im); }
                }
            }
            foreach (Slot s in _slots)
            {
                s.Ui = new Image[s.Frames];
                for (int i = 0; i < s.Frames; i++)
                {
                    string name = string.Format("ui.{0}.{1}.{2:00}", _pack, s.Id, i);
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

        private void LoadPackUi(string pk)
        {
            // 切换包时把该包的 UI 帧加载到 slots
            foreach (Slot s in _slots)
            {
                s.Ui = new Image[s.Frames];
                for (int i = 0; i < s.Frames; i++)
                {
                    string name = string.Format("ui.{0}.{1}.{2:00}", pk, s.Id, i);
                    Image cached;
                    if (_uiCache.TryGetValue(name, out cached)) { s.Ui[i] = cached; continue; }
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
        private void EnsurePackExtracted(string pk)
        {
            try
            {
                string dir = PackDir(pk);
                Directory.CreateDirectory(dir);
                foreach (Slot s in _slots)
                {
                    string path = Path.Combine(dir, s.File);
                    using (Stream st = Res("cur." + pk + "." + s.Id))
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

        private string IsAppliedPack()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(CursorsReg, false))
                {
                    if (k == null) return null;
                    object v = k.GetValue("Arrow", null);
                    if (v == null) return null;
                    string val = v.ToString();
                    foreach (string pk in new string[] { "whale", "gpt" })
                    {
                        string p = Path.Combine(PackDir(pk), _slots[0].File);
                        if (string.Equals(val, p, StringComparison.OrdinalIgnoreCase)) return pk;
                    }
                    return null;
                }
            }
            catch { return null; }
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
        private int ApplySystemCursorsToCurrentSession(string pk)
        {
            int n = 0;
            string dir = PackDir(pk);
            foreach (Slot s in _slots)
            {
                uint id = SystemCursorId(s.Key);
                if (id == 0) continue;
                string path = Path.Combine(dir, s.File);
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

        private bool ApplyCursors(string pk, out string msg)
        {
            msg = "";
            try
            {
                string dir = PackDir(pk);
                EnsurePackExtracted(pk);
                Directory.CreateDirectory(dir);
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
                        string full = Path.Combine(dir, s.File);
                        if (!System.IO.File.Exists(full)) { msg = "缺少光标文件：" + s.File; return false; }
                        k.SetValue(s.Key, full, RegistryValueKind.ExpandString);
                    }
                }
                RefreshCursors();
                int applied = ApplySystemCursorsToCurrentSession(pk);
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
            string key = _pack + ":" + id;
            Cursor c;
            if (_trialCursors.TryGetValue(key, out c)) return c;
            try
            {
                Slot s = _slots[int.Parse(id) - 1];
                string path = Path.Combine(PackDir(_pack), s.File);
                if (!System.IO.File.Exists(path)) { EnsurePackExtracted(_pack); }
                if (System.IO.File.Exists(path))
                {
                    IntPtr h = LoadCursorFromFile(path);
                    if (h != IntPtr.Zero) { c = new Cursor(h); _trialCursors[key] = c; return c; }
                }
            }
            catch { }
            return null;
        }

        // 表单默认箭头：始终用当前包的皮肤箭头，避免回退到系统默认 Aero 箭头
        private Cursor SkinArrowCursor()
        {
            return TrialCursor("01");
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
            _p = DefOf(_pack);

            DrawBackground(g);
            DrawHeader(g);
            DrawGrid(g);
            DrawTrial(g);
            DrawRight(g);
        }

        private void DrawBackground(Graphics g)
        {
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, CW + 1, CH + 1), _p.BgTop, _p.BgBot, 90f))
                g.FillRectangle(b, 0, 0, CW, CH);
            DrawGlow(g, new PointF(980, 40), 520, _p.Glow1);
            DrawGlow(g, new PointF(120, 800), 460, _p.Glow2);
            DrawGlow(g, new PointF(720, 660), 320, _p.Glow3);
            using (Pen p = new Pen(Color.FromArgb(26, _p.Accent), 1.5f))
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
            FillRoundGrad(g, tile, 18, _p.Hero1, _p.Hero2, 45);
            Image hero;
            if (_heroes.TryGetValue(_pack, out hero))
            {
                using (GraphicsPath p = Round(tile, 18))
                {
                    Region old = g.Clip;
                    g.SetClip(p);
                    float th = 66f;
                    float tw = th * hero.Width / hero.Height;
                    g.DrawImage(hero, tile.X + (tile.Width - tw) / 2f, tile.Y + 2f, tw, th);
                    g.Clip = old;
                }
            }
            StrokeRound(g, tile, 18, Color.FromArgb(70, 255, 255, 255), 1.2f);

            DrawTextLeft(g, _p.Title, 102, 31, 26, FontStyle.Bold, Color.FromArgb(244, 246, 255));
            DrawTextLeft(g, _p.Subtitle, 104, 60, 12, FontStyle.Regular, _p.TextDim);

            DrawTabs(g);

            // 状态胶囊
            bool on = _appliedPack != null;
            RectangleF pill = new RectangleF(892, 48, 202, 30);
            FillRound(g, pill, 15, Color.FromArgb(20, 255, 255, 255));
            StrokeRound(g, pill, 15, Color.FromArgb(36, _p.Accent), 1f);
            Color dot = on ? Color.FromArgb(103, 217, 154) : Color.FromArgb(132, 128, 126);
            using (SolidBrush db = new SolidBrush(dot)) g.FillEllipse(db, pill.X + 14, pill.Y + 11, 8, 8);
            if (on)
                using (SolidBrush db = new SolidBrush(Color.FromArgb(70, 103, 217, 154))) g.FillEllipse(db, pill.X + 10, pill.Y + 7, 16, 16);
            string pillText = on ? (AppliedDefPill()) : _p.PillOff;
            DrawTextLeft(g, pillText, pill.X + 30, pill.Y + 15, 11.5f, on ? FontStyle.Bold : FontStyle.Regular, on ? Color.FromArgb(215, 248, 230) : _p.TextDim);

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

        private string AppliedDefPill()
        {
            // 胶囊文字：当前预览包与已应用包一致时用该包文案；不一致时提示已启用另一包
            PackDef ap = DefOf(_appliedPack);
            if (_appliedPack == _pack) return _p.PillOn;
            return ap.Id == "gpt" ? "Active · GPT Cursor" : "已启用 · 小鲸鱼光标";
        }

        private void DrawTabs(Graphics g)
        {
            // 三态分段控件：自动 / 中文·小鲸鱼 / EN·GPT
            RectangleF box = new RectangleF(_tabAuto.X - 4, _tabAuto.Y - 3, _tabGpt.Right - _tabAuto.X + 8, _tabAuto.Height + 6);
            FillRound(g, box, 17, Color.FromArgb(18, 255, 255, 255));
            StrokeRound(g, box, 17, Color.FromArgb(34, _p.Accent), 1f);
            string[] texts = new string[] { _p.TabAuto, _p.TabWhale, _p.TabGpt };
            Rectangle[] rects = new Rectangle[] { _tabAuto, _tabWhale, _tabGpt };
            int active = _mode == "auto" ? 0 : (_mode == "whale" ? 1 : 2);
            for (int i = 0; i < 3; i++)
            {
                bool on = i == active;
                bool hov = i == _hoverTab;
                bool isGpt = i == 2;
                Color fill = on ? (isGpt ? Color.FromArgb(242, 112, 45) : Color.FromArgb(70, 102, 235)) : (hov ? Color.FromArgb(30, 255, 255, 255) : Color.FromArgb(0, 255, 255, 255));
                if (on || hov) FillRound(g, rects[i], 14, fill);
                Color fg = on ? Color.White : (hov ? Color.FromArgb(240, 240, 250) : _p.TextDim);
                DrawTextC(g, texts[i], rects[i].X + rects[i].Width / 2f, rects[i].Y + rects[i].Height / 2f, 11.5f, on ? FontStyle.Bold : FontStyle.Regular, fg, StringAlignment.Center);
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
                    FillRoundGrad(g, new RectangleF(r.X - 2, r.Y - 2, r.Width + 4, r.Height + 4), 19, _p.SelGlowFill, _p.SelGlowFill, 90);
                    using (GraphicsPath p = Round(new RectangleF(r.X - 4, r.Y - 4, r.Width + 8, r.Height + 8), 21))
                    using (Pen pen = new Pen(_p.SelGlow, 4f)) g.DrawPath(pen, p);
                }
                Color ct = sel ? _p.CardSelTop : (hov ? _p.CardHovTop : _p.CardTop);
                Color cb = sel ? _p.CardSelBot : (hov ? _p.CardHovBot : _p.CardBot);
                FillRoundGrad(g, r, 16, ct, cb, 90f);
                StrokeRound(g, r, 16, sel ? _p.StrokeSel : (hov ? _p.StrokeHov : _p.StrokeBase), sel ? 1.8f : 1f);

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

                DrawTextC(g, _p.Labels[i], r.X + CARDW / 2f, r.Y + 104, 13.5f, FontStyle.Bold, sel ? Color.FromArgb(246, 248, 255) : Color.FromArgb(232, 236, 252), StringAlignment.Center);
                DrawTextC(g, s.Key, r.X + CARDW / 2f, r.Y + 123, 10f, FontStyle.Regular, sel ? _p.Accent : Color.FromArgb(150, 144, 150), StringAlignment.Center);

                if (s.Kind == "ani")
                {
                    RectangleF bg = new RectangleF(r.Right - 50, r.Y + 10, 40, 18);
                    FillRound(g, bg, 9, Color.FromArgb(250, 255, 202, 104));
                    DrawTextC(g, _p.BadgeAni, bg.X + 20, bg.Y + 9.5f, 9.5f, FontStyle.Bold, Color.FromArgb(45, 34, 10), StringAlignment.Center);
                }
            }
        }

        private void DrawTrial(Graphics g)
        {
            RectangleF panel = new RectangleF(24, 570, 788, 158);
            FillRoundGrad(g, panel, 18, _p.PanelTop, _p.PanelBot, 90f);
            StrokeRound(g, panel, 18, _p.PanelStroke, 1f);

            DrawTextLeft(g, _p.TrialTitle, 46, 594, 13f, FontStyle.Bold, Color.FromArgb(244, 246, 255));
            DrawTextLeft(g, _p.TrialHint, _pack == "gpt" ? 242 : 212, 594, 11f, FontStyle.Regular, _p.TextDim);

            // 文本选择区
            bool hIn = _trialHover == "06";
            FillRound(g, _trialInput, 12, hIn ? _p.TrialHoverBg : _p.TrialBg);
            StrokeRound(g, _trialInput, 12, hIn ? _p.TrialStrokeHov : _p.TrialStroke, hIn ? 1.6f : 1f);
            using (SolidBrush b = new SolidBrush(_p.LegendCol))
                g.DrawString(_p.TrialInputText, F(12.5f, FontStyle.Regular), b, new PointF(_trialInput.X + 16, _trialInput.Y + _trialInput.Height / 2f), SF(StringAlignment.Near, StringAlignment.Center));
            float blink = (_clock.ElapsedMilliseconds / 530) % 2;
            if (hIn && blink == 0)
                using (Pen pen = new Pen(_p.Accent, 1.6f)) g.DrawLine(pen, _trialInput.X + 228, _trialInput.Y + 11, _trialInput.X + 228, _trialInput.Y + 33);

            // 链接选择
            bool hLink = _trialHover == "15";
            FillRound(g, _trialLink, 10, hLink ? _p.ChipHoverBg : _p.ChipBg);
            DrawTextC(g, _p.TrialLinkText, _trialLink.X + _trialLink.Width / 2f, _trialLink.Y + 17, 12f, FontStyle.Bold, _p.ChipText, StringAlignment.Center);
            using (Pen pen = new Pen(_p.ChipText, 1.2f))
                g.DrawLine(pen, _trialLink.X + 24, _trialLink.Y + 26, _trialLink.Right - 24, _trialLink.Y + 26);

            // 不可用
            bool hNo = _trialHover == "08";
            FillRound(g, _trialNo, 10, hNo ? Color.FromArgb(58, 34, 30) : _p.TrialBg);
            DrawTextC(g, _p.TrialNoText, _trialNo.X + _trialNo.Width / 2f, _trialNo.Y + 17, 12f, FontStyle.Bold, hNo ? Color.FromArgb(255, 150, 165) : Color.FromArgb(146, 132, 132), StringAlignment.Center);

            // 忙碌
            bool hBusy = _trialHover == "04";
            FillRound(g, _trialBusy, 10, hBusy ? _p.ChipHoverBg : _p.ChipBg);
            DrawTextC(g, _p.TrialBusyText, _trialBusy.X + _trialBusy.Width / 2f, _trialBusy.Y + 17, 12f, FontStyle.Bold, hBusy ? _p.Accent : _p.ChipDim, StringAlignment.Center);

            DrawTextLeft(g, _p.TrialNote1, 46, 676, 11f, FontStyle.Regular, _p.NoteCol);
            DrawTextLeft(g, _p.TrialNote2, 46, 698, 11f, FontStyle.Regular, _p.NoteCol);
        }

        private void DrawRight(Graphics g)
        {
            Slot s = _slots[_selected];

            // 大预览卡
            RectangleF pv = new RectangleF(RX, GY, RW, 300);
            FillRoundGrad(g, pv, 20, _p.CardSelTop, _p.CardBot, 90f);
            StrokeRound(g, pv, 20, Color.FromArgb(56, _p.Accent), 1f);
            DrawGlow(g, new PointF(RX + RW / 2f, 236), 120, _p.GlowPreview);

            DrawTextLeft(g, _p.PreviewLabel, RX + 20, GY + 22, 11.5f, FontStyle.Bold, _p.TextDim);
            bool ani = s.Kind == "ani";
            RectangleF tag = new RectangleF(pv.Right - 104, GY + 12, 86, 22);
            FillRound(g, tag, 11, ani ? Color.FromArgb(40, 255, 202, 104) : Color.FromArgb(28, 255, 255, 255));
            DrawTextC(g, ani ? _p.TagAni : _p.TagCur, tag.X + 43, tag.Y + 11.5f, 10f, FontStyle.Bold, ani ? Color.FromArgb(255, 202, 104) : _p.TextSoft, StringAlignment.Center);

            Image big = FrameOf(s);
            if (big != null) g.DrawImage(big, RX + (RW - 188) / 2f, GY + 40, 188, 188);
            DrawTextC(g, _p.Labels[_selected], RX + RW / 2f, GY + 236, 17f, FontStyle.Bold, Color.FromArgb(244, 246, 255), StringAlignment.Center);
            string sub = ani ? string.Format(_p.SubAniFmt, s.Key, s.Frames, s.Fps) : string.Format(_p.SubStaticFmt, s.Key);
            DrawTextC(g, sub, RX + RW / 2f, GY + 260, 10.5f, FontStyle.Regular, _p.TextDim, StringAlignment.Center);
            if (ani)
            {
                int cur = AnimFrame(s);
                float dotW = 5f, gap = 4f, total = s.Frames * dotW + (s.Frames - 1) * gap;
                float x0 = RX + RW / 2f - total / 2f;
                for (int i = 0; i < s.Frames; i++)
                {
                    Color dc = i == cur ? Color.FromArgb(255, 202, 104) : Color.FromArgb(55, 180, 170, 220);
                    using (SolidBrush b = new SolidBrush(dc)) g.FillEllipse(b, x0 + i * (dotW + gap), GY + 280, dotW, dotW);
                }
            }

            // 信息卡
            RectangleF inf = new RectangleF(RX, 416, RW, 110);
            FillRoundGrad(g, inf, 16, _p.PanelTop, _p.PanelBot, 90f);
            StrokeRound(g, inf, 16, _p.PanelStroke, 1f);
            DrawTextWrap(g, _p.Descs[_selected], new RectangleF(RX + 16, inf.Y + 8, RW - 32, 60), 11.2f, FontStyle.Regular, _p.TextSoft, StringAlignment.Near);
            int hx32 = (int)Math.Round(s.HotX * 32 / 384.0);
            int hy32 = (int)Math.Round(s.HotY * 32 / 384.0);
            DrawTextLeft(g, string.Format(_p.InfoHotFmt, hx32, hy32, s.Key), RX + 16, inf.Y + 84, 10.5f, FontStyle.Regular, _p.HintCol);

            // 应用按钮
            bool ha = _hoverBtn == 0, pa = _pressedBtn == 0;
            Color a1 = pa ? _p.Btn1P : (ha ? _p.Btn1H : _p.Btn1);
            Color a2 = pa ? _p.Btn2P : (ha ? _p.Btn2H : _p.Btn2);
            FillRound(g, new RectangleF(_btnApply.X - 3, _btnApply.Y + 3, _btnApply.Width + 6, _btnApply.Height + 4), 18, Color.FromArgb(50, 0, 0, 0));
            FillRoundGrad(g, _btnApply, 16, a1, a2, 0f);
            using (GraphicsPath p = Round(_btnApply, 16))
            using (Pen pen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f)) g.DrawPath(pen, p);
            DrawTextC(g, _p.BtnApply, _btnApply.X + _btnApply.Width / 2f, _btnApply.Y + _btnApply.Height / 2f, 16f, FontStyle.Bold, Color.White, StringAlignment.Center);

            // 次按钮
            DrawSmallBtn(g, _btnRestore, _p.BtnRestore, _hoverBtn == 1, _pressedBtn == 1);
            DrawSmallBtn(g, _btnFolder, _p.BtnFolder, _hoverBtn == 2, _pressedBtn == 2);

            // 状态文字
            if (_status.Length > 0)
                DrawTextWrap(g, _status, new RectangleF(RX, 654, RW, 56), 11.5f, FontStyle.Regular, _statusGood ? _p.StatusGood : _p.StatusBad, StringAlignment.Center);
            else
                DrawTextWrap(g, _p.HintDefault, new RectangleF(RX, 654, RW, 56), 11f, FontStyle.Regular, _p.HintCol, StringAlignment.Center);

            // 页脚
            DrawTextLeft(g, _p.Footer, 24, 738, 10.5f, FontStyle.Regular, _p.FooterCol);
        }

        private void DrawSmallBtn(Graphics g, Rectangle r, string label, bool hov, bool pressed)
        {
            Color c1 = pressed ? _p.CardSelTop : (hov ? _p.CardHovTop : _p.CardBot);
            FillRoundGrad(g, r, 12, c1, _p.CardBot, 90f);
            StrokeRound(g, r, 12, hov ? _p.ChipStrokeHov : _p.ChipStroke, 1f);
            DrawTextC(g, label, r.X + r.Width / 2f, r.Y + r.Height / 2f, 12f, FontStyle.Bold, hov ? Color.FromArgb(246, 248, 255) : _p.TextSoft, StringAlignment.Center);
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

        private int HitTab(Point p)
        {
            if (_tabAuto.Contains(p)) return 0;
            if (_tabWhale.Contains(p)) return 1;
            if (_tabGpt.Contains(p)) return 2;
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

        private void SwitchPack(string newPack)
        {
            if (newPack == _pack) return;
            _pack = newPack;
            _p = DefOf(_pack);
            Text = _p.WindowTitle;
            UpdateTrayVisuals();
            EnsurePackExtracted(_pack);
            LoadPackUi(_pack);
            Cursor sk = SkinArrowCursor();
            if (sk != null) Cursor = sk;
            _trialHover = null;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Point p = e.Location;
            int hc = HitCard(p);
            int hb = HitButton(p);
            int htab = HitTab(p);
            bool hcl = _btnClose.Contains(p), hmn = _btnMin.Contains(p);
            string ht = HitTrial(p);
            bool dirty = hc != _hoverCard || hb != _hoverBtn || hcl != _hoverClose || hmn != _hoverMin || ht != _trialHover || htab != _hoverTab;
            _hoverCard = hc; _hoverBtn = hb; _hoverClose = hcl; _hoverMin = hmn; _trialHover = ht; _hoverTab = htab;
            Cursor wanted = SkinArrowCursor();
            string wantId = ht != null ? ht : "01";   // 非试笔区：用当前包的箭头做窗口内预览
            Cursor tc = TrialCursor(wantId);
            if (tc != null) wanted = tc;
            if (wanted != null && Cursor != wanted) Cursor = wanted;
            if (dirty) Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverCard = -1; _hoverBtn = -1; _hoverClose = false; _hoverMin = false; _trialHover = null; _hoverTab = -1;
            Cursor sk = SkinArrowCursor();
            if (sk != null) Cursor = sk;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Point p = e.Location;
            if (_btnClose.Contains(p)) { Close(); return; }
            if (_btnMin.Contains(p)) { HideToTray(); return; }
            int htab = HitTab(p);
            if (htab >= 0) { _pressedTab = htab; Invalidate(); return; }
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
            int pressedTab = _pressedTab; _pressedTab = -1;
            int htab = HitTab(e.Location);
            if (pressedTab >= 0 && htab == pressedTab)
            {
                string newMode = pressedTab == 0 ? "auto" : (pressedTab == 1 ? "whale" : "gpt");
                SetMode(newMode);
                return;
            }
            int pressed = _pressedBtn; _pressedBtn = -1;
            int hb = HitButton(e.Location);
            if (pressed >= 0 && hb == pressed)
            {
                if (pressed == 0) ApplyCurrentPack();
                else if (pressed == 1) RestoreSystemCursors();
                else if (pressed == 2) OpenPackFolder();
                Invalidate();
            }
        }

        // ================================================================ 模式 / 应用动作（窗口与托盘共用）
        private void SetMode(string newMode)
        {
            if (newMode != "auto" && newMode != "whale" && newMode != "gpt") return;
            _mode = newMode;
            SaveMode();
            string target = EffectivePack();
            string msg;
            if (target != _pack) SwitchPack(target);
            _status = "";
            if (_appliedPack != null)
            {
                // 已启用状态下切换语言包：立即把系统光标换成新包
                if (ApplyCursors(target, out msg))
                {
                    _appliedPack = IsAppliedPack();
                    _statusGood = true;
                    _status = _p.StatusApplied;
                }
                else { _statusGood = false; _status = _p.StatusApplyFail + msg; }
            }
            UpdateTrayVisuals();
            if (Visible) Invalidate();
        }

        private void ApplyCurrentPack()
        {
            string msg;
            if (ApplyCursors(_pack, out msg))
            {
                _appliedPack = IsAppliedPack();
                _statusGood = true;
                _status = _appliedPack == _pack ? _p.StatusApplied : _p.StatusCheckFail;
            }
            else { _statusGood = false; _status = _p.StatusApplyFail + msg; }
            UpdateTrayVisuals();
            if (Visible) Invalidate();
        }

        private void RestoreSystemCursors()
        {
            string msg;
            if (RestoreCursors(out msg))
            {
                _appliedPack = IsAppliedPack();
                _statusGood = true;
                _status = _p.StatusRestored;
            }
            else { _statusGood = false; _status = msg; }
            UpdateTrayVisuals();
            if (Visible) Invalidate();
        }

        private void OpenPackFolder()
        {
            try { Process.Start("explorer.exe", "\"" + PackDir(_pack) + "\""); _statusGood = true; _status = _p.StatusFolderOk; }
            catch (Exception ex) { _statusGood = false; _status = _p.StatusFolderFail + ex.Message; }
            if (Visible) Invalidate();
        }

        // ================================================================ 系统托盘
        private string PackLabel(string pk) { return pk == "gpt" ? "GPT" : "小鲸鱼"; }

        private Icon PackIcon(string pk)
        {
            Icon ic = pk == "gpt" ? _icoGpt : _icoWhale;
            return ic != null ? ic : _fallbackIcon;
        }

        private void BuildTray()
        {
            _trayMenu = new ContextMenuStrip();
            _miShow = new ToolStripMenuItem("显示主窗口");
            try { _miShow.Font = new Font(_trayMenu.Font, FontStyle.Bold); } catch { }
            _miShow.Click += delegate { ShowFromTray(); };

            _miAuto = new ToolStripMenuItem("自动跟随（中→小鲸鱼 / 英→GPT）");
            _miAuto.Click += delegate { SetMode("auto"); };
            _miWhale = new ToolStripMenuItem("锁定：中文·小鲸鱼");
            _miWhale.Click += delegate { SetMode("whale"); };
            _miGpt = new ToolStripMenuItem("锁定：EN·GPT");
            _miGpt.Click += delegate { SetMode("gpt"); };

            _miApply = new ToolStripMenuItem("一键应用当前光标");
            _miApply.Click += delegate { ApplyCurrentPack(); if (!Visible) ShowBalloon("小鲸鱼 & GPT 光标", _status); };
            _miRestore = new ToolStripMenuItem("恢复系统光标");
            _miRestore.Click += delegate { RestoreSystemCursors(); if (!Visible) ShowBalloon("小鲸鱼 & GPT 光标", _status); };
            _miFolder = new ToolStripMenuItem("打开光标文件夹");
            _miFolder.Click += delegate { OpenPackFolder(); };
            _miAutoStart = new ToolStripMenuItem("开机自启（后台常驻）");
            _miAutoStart.Click += delegate { SetAutoStart(!_autoStart); };
            _miScreenshot = new ToolStripMenuItem("启用截图快捷键");
            _miScreenshot.Click += delegate { SetScreenshotEnabled(!_screenshotEnabled); };
            _miScreenshotKey = new ToolStripMenuItem("快捷键：Ctrl+Alt+S");
            _miScreenshotKey.Click += delegate { EditScreenshotHotkey(); };
            _miScreenshotNow = new ToolStripMenuItem("立即截图");
            _miScreenshotNow.Click += delegate { CaptureScreenshot(); };
            _miScreenshotFolder = new ToolStripMenuItem("打开截图文件夹");
            _miScreenshotFolder.Click += delegate { OpenScreenshotFolder(); };
            _miExit = new ToolStripMenuItem("退出");
            _miExit.Click += delegate { ExitApplication(); };

            _trayMenu.Items.Add(_miShow);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_miAuto);
            _trayMenu.Items.Add(_miWhale);
            _trayMenu.Items.Add(_miGpt);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_miApply);
            _trayMenu.Items.Add(_miRestore);
            _trayMenu.Items.Add(_miFolder);
            _trayMenu.Items.Add(_miAutoStart);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_miScreenshot);
            _trayMenu.Items.Add(_miScreenshotKey);
            _trayMenu.Items.Add(_miScreenshotNow);
            _trayMenu.Items.Add(_miScreenshotFolder);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_miExit);
            _trayMenu.Opening += delegate { UpdateTrayMenu(); };

            _tray = new NotifyIcon();
            _tray.ContextMenuStrip = _trayMenu;
            Icon ic = PackIcon(_pack);
            _tray.Icon = ic != null ? ic : SystemIcons.Application;
            _tray.Visible = true;
            _tray.MouseClick += delegate(object s, MouseEventArgs me) { if (me.Button == MouseButtons.Left) ShowFromTray(); };
            _tray.DoubleClick += delegate { ShowFromTray(); };
            _tray.BalloonTipClicked += delegate { ShowFromTray(); };

            UpdateTrayMenu();
            UpdateTrayVisuals();
        }

        private void UpdateTrayMenu()
        {
            try
            {
                if (_miAuto == null) return;
                _miAuto.Checked = _mode == "auto";
                _miWhale.Checked = _mode == "whale";
                _miGpt.Checked = _mode == "gpt";
                if (_miAutoStart != null) _miAutoStart.Checked = _autoStart;
                if (_miScreenshot != null)
                {
                    _miScreenshot.Checked = _screenshotEnabled;
                    _miScreenshotKey.Text = "快捷键：" + _screenshotHotkey;
                    _miScreenshotKey.Enabled = _screenshotEnabled;
                }
                _miApply.Text = "一键应用当前光标（" + PackLabel(_pack) + "）";
            }
            catch { }
        }

        private void UpdateTrayVisuals()
        {
            try
            {
                Icon ic = PackIcon(_pack);
                if (ic != null) this.Icon = ic;
                if (_tray != null)
                {
                    if (ic != null) _tray.Icon = ic;
                    string mode = _mode == "auto" ? "自动跟随" : (_mode == "whale" ? "锁定·小鲸鱼" : "锁定·GPT");
                    string state = _appliedPack == null ? "未启用" : (_appliedPack == _pack ? "已启用" : "系统为" + PackLabel(_appliedPack));
                    string txt = (_pack == "gpt" ? "GPT光标" : "小鲸鱼光标") + " · " + mode + " · " + state;
                    if (txt.Length > 60) txt = txt.Substring(0, 60);
                    _tray.Text = txt;
                }
                if (_miApply != null) _miApply.Text = "一键应用当前光标（" + PackLabel(_pack) + "）";
            }
            catch { }
        }

        private void ShowBalloon(string title, string text)
        {
            try
            {
                if (_tray == null || !_tray.Visible || string.IsNullOrEmpty(text)) return;
                if (text.Length > 250) text = text.Substring(0, 250);
                _tray.ShowBalloonTip(2500, title, text, ToolTipIcon.Info);
            }
            catch { }
        }

        private void HideToTray()
        {
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Hide();
            if (!_trayHintShown && _tray != null)
            {
                _trayHintShown = true;
                ShowBalloon("小鲸鱼 & GPT 光标", "已最小化到系统托盘：切换中英文仍会自动更换光标。单击托盘图标恢复窗口，右键打开菜单。");
            }
        }

        private void ShowFromTray()
        {
            try
            {
                _allowShow = true;
                if (!Visible) Show();
                if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                Activate();
                BringToFront();
            }
            catch { }
        }

        private void ExitApplication()
        {
            _reallyExit = true;
            try { if (_tray != null) _tray.Visible = false; } catch { }
            _timer.Stop();
            Close();
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value && _startMinimized && !_allowShow)
            {
                base.SetVisibleCore(false);
                return;
            }
            base.SetVisibleCore(value);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateScreenshotHotkey();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == ScreenshotHotkeyId)
            {
                CaptureScreenshot();
            }
            base.WndProc(ref m);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState == FormWindowState.Minimized && !_reallyExit)
            {
                WindowState = FormWindowState.Normal;
                HideToTray();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_reallyExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            UnregisterScreenshotHotkey();
            try { if (_tray != null) { _tray.Visible = false; _tray.Dispose(); _tray = null; } } catch { }
            try { if (_trayMenu != null) { _trayMenu.Dispose(); _trayMenu = null; } } catch { }
            base.OnFormClosed(e);
        }
    }

    internal class HotkeyDialog : Form
    {
        public Keys SelectedModifiers;
        public Keys SelectedKey;
        private Label _label;

        public HotkeyDialog(Keys currentModifiers, Keys currentKey)
        {
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "设置截图快捷键";
            ClientSize = new Size(380, 180);
            BackColor = Color.FromArgb(9, 13, 33);
            ForeColor = Color.FromArgb(244, 246, 255);
            Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel);
            KeyPreview = true;

            SelectedModifiers = currentModifiers;
            SelectedKey = currentKey;

            Label title = new Label();
            title.AutoSize = false;
            title.Location = new Point(24, 24);
            title.Size = new Size(332, 24);
            title.Text = "按下想要使用的组合键；Esc 取消";
            title.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(title);

            _label = new Label();
            _label.AutoSize = false;
            _label.Location = new Point(24, 62);
            _label.Size = new Size(332, 34);
            _label.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold, GraphicsUnit.Pixel);
            _label.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(_label);

            Button ok = new Button();
            ok.Text = "确定";
            ok.Location = new Point(92, 122);
            ok.Size = new Size(100, 34);
            ok.DialogResult = DialogResult.OK;
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "取消";
            cancel.Location = new Point(188, 122);
            cancel.Size = new Size(100, 34);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
            RefreshLabel();

            KeyDown += OnKeyDown;
        }

        private static bool IsModifier(Keys key)
        {
            return key == Keys.Control || key == Keys.ControlKey || key == Keys.Alt || key == Keys.Menu ||
                   key == Keys.Shift || key == Keys.ShiftKey || key == Keys.LWin || key == Keys.RWin;
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            if (IsModifier(e.KeyCode))
            {
                SelectedModifiers = e.Modifiers;
                SelectedKey = Keys.None;
                RefreshLabel();
                return;
            }
            SelectedModifiers = e.Modifiers;
            SelectedKey = e.KeyCode;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void RefreshLabel()
        {
            _label.Text = SelectedKey == Keys.None ? FormatModifiers(SelectedModifiers) : FormatKeys(SelectedModifiers, SelectedKey);
        }

        private static string FormatModifiers(Keys mods)
        {
            List<string> parts = new List<string>();
            if ((mods & Keys.Control) != 0) parts.Add("Ctrl");
            if ((mods & Keys.Alt) != 0) parts.Add("Alt");
            if ((mods & Keys.Shift) != 0) parts.Add("Shift");
            if ((mods & Keys.LWin) != 0 || (mods & Keys.RWin) != 0) parts.Add("Win");
            return parts.Count == 0 ? "请按键" : string.Join("+", parts.ToArray()) + "+";
        }

        public static string FormatKeys(Keys mods, Keys key)
        {
            List<string> parts = new List<string>();
            if ((mods & Keys.Control) != 0) parts.Add("Ctrl");
            if ((mods & Keys.Alt) != 0) parts.Add("Alt");
            if ((mods & Keys.Shift) != 0) parts.Add("Shift");
            if ((mods & Keys.LWin) != 0 || (mods & Keys.RWin) != 0) parts.Add("Win");
            parts.Add(KeyName(key));
            return string.Join("+", parts.ToArray());
        }

        private static string KeyName(Keys key)
        {
            if (key >= Keys.A && key <= Keys.Z) return key.ToString();
            if (key >= Keys.D0 && key <= Keys.D9) return key.ToString().Substring(1);
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9) return "Num" + (key - Keys.NumPad0);
            if (key >= Keys.F1 && key <= Keys.F12) return key.ToString();
            switch (key)
            {
                case Keys.Space: return "Space";
                case Keys.Enter: return "Enter";
                case Keys.Tab: return "Tab";
                case Keys.Escape: return "Esc";
                case Keys.Back: return "Backspace";
                case Keys.Delete: return "Del";
                case Keys.Insert: return "Ins";
                case Keys.Home: return "Home";
                case Keys.End: return "End";
                case Keys.PageUp: return "PgUp";
                case Keys.PageDown: return "PgDn";
                case Keys.Left: return "Left";
                case Keys.Up: return "Up";
                case Keys.Right: return "Right";
                case Keys.Down: return "Down";
                case Keys.PrintScreen: return "PrtSc";
                case Keys.CapsLock: return "CapsLock";
                default: return key.ToString();
            }
        }
    }
}