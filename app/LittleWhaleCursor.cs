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
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);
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
        private ToolStripMenuItem _miScreenshot, _miScreenshotKey, _miScreenshotNow, _miScreenshotFull, _miScreenshotFolder;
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
        private ScreenshotOverlayForm _annotOverlay;
        private bool _overlayWasVisible;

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

            _timer.Interval = HiddenTickMs;
            _timer.Tick += delegate { OnTick(); };
            _timer.Start();
        }

        // 刷新节拍：窗口可见时对齐预览动画 12fps（83.3ms/帧，取 84ms 使每个节拍正好前进一帧）；
        // 收起到托盘时只做低频输入态轮询，不再空转重绘。
        private const int VisibleTickMs = 84;
        private const int HiddenTickMs = 150;

        private void OnTick()
        {
            long now = _clock.ElapsedMilliseconds;
            int want = Visible ? VisibleTickMs : HiddenTickMs;
            if (_timer.Interval != want) _timer.Interval = want;
            if (now - _lastLangPollMs >= 100)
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
            ShowBalloon("小鲸鱼 & GPT 光标", enabled ? "截图能力已开启：按 " + _screenshotHotkey + " 框选区域并标注，双击或 Enter 可全屏。" : "截图能力已关闭。");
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

        // 选区 + 轻量标注：先冻结全屏画面，再在覆盖层里框选、标注、复制/保存
        private void BeginAnnotatedScreenshot()
        {
            if (_annotOverlay != null && !_annotOverlay.IsDisposed)
            {
                try { _annotOverlay.Activate(); } catch { }
                return;
            }
            bool wasVisible = Visible;
            Rectangle bounds = VirtualScreenBounds();
            Bitmap screen = null;
            try
            {
                if (wasVisible) Hide();
                Application.DoEvents();
                System.Threading.Thread.Sleep(120);
                screen = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(screen))
                {
                    g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, screen.Size, CopyPixelOperation.SourceCopy);
                }

                ScreenshotOverlayForm overlay = new ScreenshotOverlayForm(screen, bounds, ScreenshotDir, _p.Accent, _p.AccentDeep, OnAnnotOverlayDone);
                screen = null; // 所有权移交给覆盖层，由其关闭时释放
                _overlayWasVisible = wasVisible;
                _annotOverlay = overlay;
                overlay.FormClosed += delegate
                {
                    if (ReferenceEquals(_annotOverlay, overlay)) _annotOverlay = null;
                    if (!_reallyExit && _overlayWasVisible && !IsDisposed && !Visible)
                    {
                        _allowShow = true;
                        try { Show(); } catch { }
                    }
                };
                overlay.Show();
                try { overlay.Activate(); } catch { }
            }
            catch (Exception ex)
            {
                if (screen != null) { try { screen.Dispose(); } catch { } }
                if (wasVisible && !Visible) { try { Show(); } catch { } }
                _statusGood = false;
                _status = "截图失败：" + ex.Message;
                try { System.IO.File.WriteAllText(Path.Combine(DataDir, "screenshot-error.txt"), ex.ToString(), new UTF8Encoding(false)); } catch { }
                ShowBalloon("小鲸鱼 & GPT 光标", _status);
                if (Visible) Invalidate();
            }
        }

        private void OnAnnotOverlayDone(ScreenshotResult res)
        {
            if (res == null || res.Canceled) return;
            if (res.Saved)
            {
                _statusGood = true;
                _status = "截图已保存：" + res.Path;
                ShowBalloon("小鲸鱼 & GPT 光标", res.Message + "：" + res.Path);
            }
            else if (res.Copied)
            {
                _statusGood = true;
                _status = "截图已复制到剪贴板（带标注）";
                ShowBalloon("小鲸鱼 & GPT 光标", "截图已复制到剪贴板，可直接 Ctrl+V 粘贴。");
            }
            else if (res.Pinned)
            {
                _statusGood = true;
                _status = "截图已钉在桌面（可拖动移动 / 滚轮缩放 / 双击关闭）";
                ShowBalloon("小鲸鱼 & GPT 光标", "截图已钉在桌面：拖动移动、滚轮缩放、右键菜单、双击关闭。");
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
        // 句柄纪律：LoadCursorFromFile 得到的 h 只用于复制，用完必须 DestroyIcon；
        // CopyIcon 得到的 hc 交给 SetSystemCursor，成功时由系统销毁，失败时由这里回收。
        // （旧实现两者都不释放，每次切换泄漏 144 GDI + 51 USER，约 69 次切换耗尽 10000 上限）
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
                IntPtr h = IntPtr.Zero, hc = IntPtr.Zero;
                try
                {
                    h = LoadCursorFromFile(path);
                    if (h == IntPtr.Zero) continue;
                    hc = CopyIcon(h);
                    if (hc == IntPtr.Zero) continue;
                    if (SetSystemCursor(hc, id)) { n++; hc = IntPtr.Zero; }   // 所有权已交给系统
                }
                catch { }
                finally
                {
                    if (hc != IntPtr.Zero) { try { DestroyIcon(hc); } catch { } }
                    if (h != IntPtr.Zero) { try { DestroyIcon(h); } catch { } }
                }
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

            // 静止层整帧缓存：界面交互状态（包/模式/已应用/选中/悬停/按下/状态文字）没变时整窗只画一次并缓存，
            // 每帧只贴缓存 + 重画真正在动的区域（12fps 动画缩略图 / 选中动画大预览）。
            string sig = FrameSignature();
            if (_frameCache == null || _frameSig != sig)
            {
                try
                {
                    if (_frameCache == null) _frameCache = new Bitmap(CW, CH, PixelFormat.Format32bppPArgb);
                    using (Graphics fg = Graphics.FromImage(_frameCache))
                    {
                        fg.SmoothingMode = SmoothingMode.AntiAlias;
                        fg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        fg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        fg.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                        fg.CompositingQuality = CompositingQuality.HighQuality;
                        PaintStaticLayer(fg);
                    }
                    _frameSig = sig;
                }
                catch { _frameCache = null; _frameSig = null; }
            }

            if (_frameCache == null) { PaintStaticLayer(g); return; }

            g.DrawImageUnscaled(_frameCache, 0, 0);
            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i].Kind != "ani") continue;
                GraphicsState st = g.Save();
                g.SetClip(Rectangle.Inflate(_cardRects[i], 8, 8));
                DrawCard(g, i);
                g.Restore(st);
            }
            if (_slots[_selected].Kind == "ani")
            {
                GraphicsState st = g.Save();
                g.SetClip(new Rectangle(RX, GY, RW, 300));
                DrawPreviewCard(g);
                g.Restore(st);
            }
        }

        private void PaintStaticLayer(Graphics g)
        {
            Bitmap bg = BackgroundLayer();
            if (bg != null) g.DrawImageUnscaled(bg, 0, 0);
            else DrawBackground(g);
            DrawHeader(g);
            DrawGrid(g);
            DrawTrial(g);
            DrawRight(g);
        }

        // 影响静止层内容的所有状态签名；任何一项变了就重建整帧缓存
        private string FrameSignature()
        {
            int blinkBit = (_trialHover == "06" && ((_clock.ElapsedMilliseconds / 530) % 2 == 0)) ? 1 : 0;
            return string.Concat(_pack, "|", _mode, "|", _appliedPack ?? "-", "|", _selected, "|", _hoverCard, "|", _hoverBtn, "|", _pressedBtn, "|", _hoverTab,
                "|", _hoverClose ? "1" : "0", _hoverMin ? "1" : "0", "|", _trialHover ?? "-", "|", _statusGood ? "1" : "0", "|", _status, "|", blinkBit);
        }

        private Bitmap _frameCache;
        private string _frameSig;

        // 背景层（渐变 + 三处大光晕 + 装饰圆点）只与角色包有关、与交互无关，
        // 预渲染成一张位图缓存，每帧只做一次 1:1 拷贝，避免每帧重复跑大面积 GDI+ 渐变/光晕填充。
        private Bitmap _bgLayer;
        private string _bgLayerPack;

        private Bitmap BackgroundLayer()
        {
            if (_bgLayer != null && _bgLayerPack == _pack) return _bgLayer;
            try
            {
                if (_bgLayer != null) { _bgLayer.Dispose(); _bgLayer = null; }
                _p = DefOf(_pack);
                Bitmap bmp = new Bitmap(CW, CH, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    DrawBackground(g);
                }
                _bgLayer = bmp;
                _bgLayerPack = _pack;
            }
            catch { _bgLayer = null; }
            return _bgLayer;
        }

        // 收起到托盘后不再绘制：释放整帧缓存与背景缓存（各一张 1140×752 位图），
        // 回到托盘常驻态只保留必需的内存；下次显示时按当前状态自动重建。
        private void ReleasePaintCaches()
        {
            try { if (_frameCache != null) { _frameCache.Dispose(); _frameCache = null; _frameSig = null; } } catch { }
            try { if (_bgLayer != null) { _bgLayer.Dispose(); _bgLayer = null; _bgLayerPack = null; } } catch { }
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
            for (int i = 0; i < _slots.Count; i++) DrawCard(g, i);
        }

        // 单张卡片（含底板、缩略图、热点、文案、动态角标）；动画卡片每帧只重画自己这块矩形
        private void DrawCard(Graphics g, int i)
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

        private void DrawPreviewCard(Graphics g)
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
        }

        private void DrawRight(Graphics g)
        {
            DrawPreviewCard(g);
            Slot s = _slots[_selected];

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
            _miScreenshotNow = new ToolStripMenuItem("立即截图（选区 + 标注）");
            _miScreenshotNow.Click += delegate { BeginAnnotatedScreenshot(); };
            _miScreenshotFull = new ToolStripMenuItem("全屏截图（直接保存）");
            _miScreenshotFull.Click += delegate { CaptureScreenshot(); };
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
            _trayMenu.Items.Add(_miScreenshotFull);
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
            ReleasePaintCaches();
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
                BeginAnnotatedScreenshot();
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
            try { if (_frameCache != null) { _frameCache.Dispose(); _frameCache = null; } } catch { }
            try { if (_bgLayer != null) { _bgLayer.Dispose(); _bgLayer = null; } } catch { }
            UnregisterScreenshotHotkey();
            try { if (_annotOverlay != null && !_annotOverlay.IsDisposed) _annotOverlay.Close(); } catch { }
            _annotOverlay = null;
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

    // ================================================================ 截图选区与轻量标注覆盖层
    // 设计原则：冻结屏幕 → 拖拽选区（或双击/Enter 全屏）→ 就地轻量标注 → 复制/保存。
    // 不引入 OCR、长截图、录屏、上传、贴图等重能力，全部使用 GDI+ 自绘，无外部依赖。
    internal enum AnnotKind { Arrow = 0, Rect = 1, Ellipse = 2, Line = 3, Pen = 4, Text = 5, Number = 6, Mosaic = 7, Eraser = 8 }

    internal class AnnotShape
    {
        public AnnotKind Kind;
        public Color Color;
        public float Width;          // 线宽（px）；文字工具为字号（px）
        public PointF Start;
        public PointF End;
        public List<PointF> Points;  // 仅画笔使用
        public string Text;          // 仅文字使用
        public int Number;           // 仅序号使用

        public RectangleF GetRect()
        {
            float x = Math.Min(Start.X, End.X);
            float y = Math.Min(Start.Y, End.Y);
            float w = Math.Abs(End.X - Start.X);
            float h = Math.Abs(End.Y - Start.Y);
            return new RectangleF(x, y, w, h);
        }

        public AnnotShape Clone()
        {
            AnnotShape c = new AnnotShape();
            c.Kind = Kind; c.Color = Color; c.Width = Width;
            c.Start = Start; c.End = End; c.Text = Text; c.Number = Number;
            if (Points != null) c.Points = new List<PointF>(Points);
            return c;
        }
    }

    internal class ScreenshotResult
    {
        public bool Canceled;
        public bool Copied;
        public bool Saved;
        public bool Pinned;
        public string Path = "";
        public string Message = "";
    }

    internal class ScreenshotOverlayForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private const int BarH = 44;
        private const int ToolCount = 9;
        private const int ColorCount = 6;
        private const int WidthCount = 3;
        private const int BarPad = 8, BarTool = 34, BarGap = 2, BarColorW = 24, BarWidthW = 30, BarActionW = 50, BarCancelW = 32;

        private const int HitNone = 0;
        private const int HitToolBase = 1;     // 1..9  工具
        private const int HitColorBase = 20;   // 20..25 颜色
        private const int HitWidthBase = 40;   // 40..42 线宽/字号
        private const int HitUndo = 60, HitRedo = 61, HitCopy = 62, HitSave = 63, HitCancel = 64, HitPin = 65;

        private static readonly Color[] Palette = new Color[] {
            Color.FromArgb(255, 77, 79), Color.FromArgb(255, 217, 61), Color.FromArgb(77, 159, 255),
            Color.FromArgb(50, 213, 131), Color.White, Color.FromArgb(24, 27, 33)
        };
        private static readonly float[] StrokeWidths = new float[] { 2f, 4f, 7f };
        private static readonly float[] TextSizes = new float[] { 16f, 22f, 30f };

        private readonly Bitmap _screen;
        private readonly Rectangle _bounds;
        private readonly string _screenshotDir;
        private readonly Color _accent;
        private readonly Color _accentDeep;
        private readonly Action<ScreenshotResult> _onDone;

        private Rectangle _sel;
        private bool _hasSel;
        private bool _draggingSel;
        private Point _selStart;

        private AnnotKind _tool = AnnotKind.Arrow;
        private int _colorIdx = 0;
        private int _widthLevel = 1;
        private List<AnnotShape> _shapes = new List<AnnotShape>();
        private readonly List<List<AnnotShape>> _undoStack = new List<List<AnnotShape>>();
        private readonly List<List<AnnotShape>> _redoStack = new List<List<AnnotShape>>();
        private AnnotShape _draft;
        private bool _drawing;
        private bool _erasing;
        private bool _erasePushed;

        private Point _lastMouse;
        private bool _hasMouse;

        private int _barHover = HitNone;
        private int _barPressed = HitNone;

        private Rectangle _barRect;
        private readonly Rectangle[] _toolRects = new Rectangle[ToolCount];
        private readonly Rectangle[] _colorRects = new Rectangle[ColorCount];
        private readonly Rectangle[] _widthRects = new Rectangle[WidthCount];
        private Rectangle _btnUndo, _btnRedo, _btnCopy, _btnSave, _btnPin, _btnCancel;

        private Rectangle _hintRect, _hintFullRect;
        private const string HintText = "拖拽框选截图区域    ·    双击或 Enter 全屏    ·    Esc 取消";

        private TextBox _textBox;
        private AnnotShape _editNumber;   // 非空：正在为该序号输入附带文字
        private Point _textAnchor;
        private Color _textColor;
        private float _textSizePx;
        private int _editBoxH;

        private string _toast;
        private Timer _toastTimer;
        private bool _closingDone;

        public ScreenshotOverlayForm(Bitmap screen, Rectangle bounds, string screenshotDir, Color accent, Color accentDeep, Action<ScreenshotResult> onDone)
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque, true);
            _screen = screen;
            _bounds = bounds;
            _screenshotDir = screenshotDir;
            _accent = accent;
            _accentDeep = accentDeep;
            _onDone = onDone;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;
            DoubleBuffered = true;
            BackColor = Color.Black;
            Bounds = bounds;
            Cursor = Cursors.Cross;

            _toastTimer = new Timer();
            _toastTimer.Interval = 1600;
            _toastTimer.Tick += delegate { _toastTimer.Stop(); _toast = null; Invalidate(); };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LayoutHint();
            try { SetForegroundWindow(Handle); Activate(); Focus(); } catch { }
            Invalidate();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { if (_toastTimer != null) { _toastTimer.Stop(); _toastTimer.Dispose(); _toastTimer = null; } } catch { }
            try { if (_textBox != null) { _textBox.Dispose(); _textBox = null; } } catch { }
            try { if (_screen != null) _screen.Dispose(); } catch { }
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- 布局
        private void LayoutHint()
        {
            using (Font f = new Font("Microsoft YaHei UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                Size sz = TextRenderer.MeasureText(HintText, f);
                int h = 36;
                int btnW = 48;
                int totalW = 14 + sz.Width + 10 + btnW + 8;
                Rectangle pb = Screen.PrimaryScreen.Bounds;
                int cx = pb.X - _bounds.X + pb.Width / 2;
                int cy = pb.Y - _bounds.Y + 18;
                int x = cx - totalW / 2;
                if (x < 8) x = 8;
                if (x + totalW > ClientSize.Width - 8) x = Math.Max(8, ClientSize.Width - totalW - 8);
                _hintRect = new Rectangle(x, cy, totalW, h);
                _hintFullRect = new Rectangle(x + totalW - 8 - btnW, cy + 4, btnW, h - 8);
            }
        }

        private static int BarContentWidth()
        {
            int w = BarTool * ToolCount + BarGap * (ToolCount - 1);
            w += 7 + 1 + 7;
            w += BarColorW * ColorCount;
            w += 7 + 1 + 8;
            w += BarWidthW * WidthCount;
            w += 7 + 1 + 8;
            w += BarTool + BarGap + BarTool;
            w += 8;
            w += BarActionW + 4 + BarActionW + 4 + BarActionW + 4 + BarCancelW;
            return w + BarPad * 2;
        }

        private void LayoutToolbar()
        {
            int totalW = BarContentWidth();
            int W = ClientSize.Width, H = ClientSize.Height;
            int bx = _sel.X + (_sel.Width - totalW) / 2;
            if (bx < 8) bx = 8;
            if (bx + totalW > W - 8) bx = Math.Max(8, W - 8 - totalW);
            int by = _sel.Bottom + 12;
            if (by + BarH > H - 8)
            {
                int above = _sel.Y - 12 - BarH;
                if (above >= 8) by = above;
                else
                {
                    by = _sel.Bottom - BarH - 16;
                    if (by + BarH > H - 8) by = H - BarH - 12;
                    if (by < 8) by = 8;
                }
            }
            _barRect = new Rectangle(bx, by, totalW, BarH);
            int cy = by + (BarH - BarTool) / 2;
            int cx = bx + BarPad;
            for (int i = 0; i < ToolCount; i++) { _toolRects[i] = new Rectangle(cx, cy, BarTool, BarTool); cx += BarTool + BarGap; }
            cx += 7 + 1 + 7;
            for (int i = 0; i < ColorCount; i++) { _colorRects[i] = new Rectangle(cx, by + (BarH - 30) / 2, BarColorW, 30); cx += BarColorW; }
            cx += 7 + 1 + 8;
            for (int i = 0; i < WidthCount; i++) { _widthRects[i] = new Rectangle(cx, cy, BarWidthW, BarTool); cx += BarWidthW; }
            cx += 7 + 1 + 8;
            _btnUndo = new Rectangle(cx, cy, BarTool, BarTool); cx += BarTool + BarGap;
            _btnRedo = new Rectangle(cx, cy, BarTool, BarTool); cx += BarTool + BarGap;
            cx += 8;
            _btnCopy = new Rectangle(cx, cy, BarActionW, BarTool); cx += BarActionW + 4;
            _btnSave = new Rectangle(cx, cy, BarActionW, BarTool); cx += BarActionW + 4;
            _btnPin = new Rectangle(cx, cy, BarActionW, BarTool); cx += BarActionW + 4;
            _btnCancel = new Rectangle(cx, cy, BarCancelW, BarTool);
        }

        // ---------------------------------------------------------------- 绘制：覆盖层
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // 完全自绘，避免背景擦除造成闪烁
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int W = ClientSize.Width, H = ClientSize.Height;
            if (_screen != null) g.DrawImageUnscaled(_screen, 0, 0);

            using (SolidBrush veil = new SolidBrush(Color.FromArgb(112, 0, 0, 0)))
                g.FillRectangle(veil, 0, 0, W, H);

            if (!_hasSel && !_draggingSel && _hasMouse)
            {
                using (Pen guide = new Pen(Color.FromArgb(120, _accent.R, _accent.G, _accent.B), 1f))
                {
                    g.DrawLine(guide, _lastMouse.X, 0, _lastMouse.X, H);
                    g.DrawLine(guide, 0, _lastMouse.Y, W, _lastMouse.Y);
                }
            }

            if (_sel.Width > 0 && _sel.Height > 0)
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(_screen, _sel, _sel, GraphicsUnit.Pixel);
                g.InterpolationMode = InterpolationMode.Default;

                // 标注绘制在选区内（裁剪）
                GraphicsState st = g.Save();
                g.SetClip(_sel, CombineMode.Intersect);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                foreach (AnnotShape s in _shapes) DrawShape(g, s);
                if (_draft != null) DrawShape(g, _draft);
                g.Restore(st);

                using (Pen border = new Pen(_accent, 1.6f))
                    g.DrawRectangle(border, _sel.X, _sel.Y, _sel.Width, _sel.Height);
                if (_hasSel) DrawCornerHandles(g, _sel);

                if (_draggingSel)
                {
                    DrawSizeBadge(g, _sel.Width + " × " + _sel.Height, _hasMouse ? _lastMouse : new Point(_sel.Right, _sel.Bottom), W, H);
                }
            }

            if (!_hasSel) PaintSelectHint(g);
            else PaintToolbar(g);
            PaintToast(g, W, H);
        }

        private void DrawCornerHandles(Graphics g, Rectangle sel)
        {
            int s = 7;
            Rectangle[] pts = new Rectangle[] {
                new Rectangle(sel.X - s / 2, sel.Y - s / 2, s, s),
                new Rectangle(sel.Right - s / 2, sel.Y - s / 2, s, s),
                new Rectangle(sel.X - s / 2, sel.Bottom - s / 2, s, s),
                new Rectangle(sel.Right - s / 2, sel.Bottom - s / 2, s, s)
            };
            using (SolidBrush b = new SolidBrush(Color.White))
            using (Pen p = new Pen(_accent, 1.4f))
            {
                foreach (Rectangle pr in pts)
                {
                    g.FillRectangle(b, pr);
                    g.DrawRectangle(p, pr.X, pr.Y, pr.Width - 1, pr.Height - 1);
                }
            }
        }

        private void DrawSizeBadge(Graphics g, string text, Point anchor, int W, int H)
        {
            using (Font f = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                Size sz = TextRenderer.MeasureText(text, f);
                int w = sz.Width + 16, h = 24;
                int x = anchor.X + 16, y = anchor.Y + 18;
                if (x + w > W - 6) x = anchor.X - 16 - w;
                if (y + h > H - 6) y = anchor.Y - 18 - h;
                if (x < 4) x = 4;
                if (y < 4) y = 4;
                FillRounded(g, new RectangleF(x, y, w, h), 6, Color.FromArgb(225, 16, 18, 24), Color.FromArgb(70, 255, 255, 255));
                TextRenderer.DrawText(g, text, f, new Rectangle(x, y, w, h), Color.FromArgb(240, 242, 248), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void PaintSelectHint(Graphics g)
        {
            if (_hintRect.Width <= 0) LayoutHint();
            bool hoverFull = _hasMouse && _hintFullRect.Contains(_lastMouse);
            FillRounded(g, _hintRect, 12, Color.FromArgb(236, 18, 20, 28), Color.FromArgb(70, 255, 255, 255));
            using (Font f = new Font("Microsoft YaHei UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                Size sz = TextRenderer.MeasureText(HintText, f);
                Rectangle textRect = new Rectangle(_hintRect.X + 14, _hintRect.Y, sz.Width + 4, _hintRect.Height);
                TextRenderer.DrawText(g, HintText, f, textRect, Color.FromArgb(235, 238, 245), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                Color fb = hoverFull ? _accentDeep : Color.FromArgb(54, 58, 74);
                FillRounded(g, _hintFullRect, 8, fb, Color.FromArgb(90, 255, 255, 255));
                TextRenderer.DrawText(g, "全屏", f, _hintFullRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // ---------------------------------------------------------------- 绘制：工具栏
        private void PaintToolbar(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            FillRounded(g, new RectangleF(_barRect.X + 1, _barRect.Y + 3, _barRect.Width, _barRect.Height), 12, Color.FromArgb(70, 0, 0, 0), Color.FromArgb(0, 0, 0, 0));
            FillRounded(g, _barRect, 12, Color.FromArgb(250, 22, 24, 32), Color.FromArgb(64, 255, 255, 255));

            using (Pen sep = new Pen(Color.FromArgb(56, 255, 255, 255), 1f))
            {
                int sep1 = _toolRects[ToolCount - 1].Right + BarGap + 7;
                int sep2 = _colorRects[ColorCount - 1].Right + 7;
                int sep3 = _widthRects[WidthCount - 1].Right + 7;
                g.DrawLine(sep, sep1, _barRect.Y + 11, sep1, _barRect.Bottom - 11);
                g.DrawLine(sep, sep2, _barRect.Y + 11, sep2, _barRect.Bottom - 11);
                g.DrawLine(sep, sep3, _barRect.Y + 11, sep3, _barRect.Bottom - 11);
            }

            using (Font f = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                // 工具按钮
                for (int i = 0; i < ToolCount; i++)
                {
                    Rectangle r = _toolRects[i];
                    bool selected = (int)_tool == i;
                    int hit = HitToolBase + i;
                    bool hover = _barHover == hit;
                    bool pressed = _barPressed == hit;
                    if (selected)
                        FillRounded(g, r, 8, Color.FromArgb(58, _accent.R, _accent.G, _accent.B), _accent);
                    else if (hover || pressed)
                        FillRounded(g, r, 8, Color.FromArgb(pressed ? 46 : 28, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                    Color iconCol = (selected || hover) ? Color.White : Color.FromArgb(196, 202, 218);
                    DrawToolIcon(g, i, r, iconCol);
                }

                // 颜色
                for (int i = 0; i < ColorCount; i++)
                {
                    Rectangle cr = _colorRects[i];
                    float ccx = cr.X + cr.Width / 2f, ccy = cr.Y + cr.Height / 2f;
                    float rad = 9f;
                    if (i == _colorIdx)
                    {
                        using (Pen ring = new Pen(Color.White, 2f))
                            g.DrawEllipse(ring, ccx - rad - 2.6f, ccy - rad - 2.6f, (rad + 2.6f) * 2, (rad + 2.6f) * 2);
                    }
                    else if (_barHover == HitColorBase + i)
                    {
                        using (Pen ring = new Pen(Color.FromArgb(150, 255, 255, 255), 1.5f))
                            g.DrawEllipse(ring, ccx - rad - 1.8f, ccy - rad - 1.8f, (rad + 1.8f) * 2, (rad + 1.8f) * 2);
                    }
                    using (SolidBrush b = new SolidBrush(Palette[i]))
                        g.FillEllipse(b, ccx - rad, ccy - rad, rad * 2, rad * 2);
                    if (Luminance(Palette[i]) < 45)
                    {
                        using (Pen edge = new Pen(Color.FromArgb(150, 255, 255, 255), 1f))
                            g.DrawEllipse(edge, ccx - rad, ccy - rad, rad * 2, rad * 2);
                    }
                }

                // 线宽 / 字号
                for (int i = 0; i < WidthCount; i++)
                {
                    Rectangle wr = _widthRects[i];
                    bool selected = i == _widthLevel;
                    bool hover = _barHover == HitWidthBase + i;
                    if (selected)
                        FillRounded(g, wr, 8, Color.FromArgb(58, _accent.R, _accent.G, _accent.B), _accent);
                    else if (hover)
                        FillRounded(g, wr, 8, Color.FromArgb(28, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                    Color lc = selected ? Color.White : Color.FromArgb(196, 202, 218);
                    using (Pen lp = new Pen(lc, StrokeWidths[i]))
                    {
                        lp.StartCap = LineCap.Round; lp.EndCap = LineCap.Round;
                        float half = 7f + i * 3f;
                        g.DrawLine(lp, wr.X + wr.Width / 2f - half, wr.Y + wr.Height / 2f, wr.X + wr.Width / 2f + half, wr.Y + wr.Height / 2f);
                    }
                }

                // 撤销 / 重做
                bool canUndo = _undoStack.Count > 0;
                bool canRedo = _redoStack.Count > 0;
                if (canUndo && (_barHover == HitUndo || _barPressed == HitUndo))
                    FillRounded(g, _btnUndo, 8, Color.FromArgb(_barPressed == HitUndo ? 46 : 28, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                if (canRedo && (_barHover == HitRedo || _barPressed == HitRedo))
                    FillRounded(g, _btnRedo, 8, Color.FromArgb(_barPressed == HitRedo ? 46 : 28, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                DrawUndoRedoIcon(g, _btnUndo, canUndo ? (_barHover == HitUndo ? Color.White : Color.FromArgb(204, 210, 224)) : Color.FromArgb(86, 92, 106), false);
                DrawUndoRedoIcon(g, _btnRedo, canRedo ? (_barHover == HitRedo ? Color.White : Color.FromArgb(204, 210, 224)) : Color.FromArgb(86, 92, 106), true);

                // 复制（主按钮）
                bool copyHover = _barHover == HitCopy, copyPressed = _barPressed == HitCopy;
                Color copyFill = copyPressed ? _accentDeep : (copyHover ? Blend(_accentDeep, _accent, 0.45f) : _accentDeep);
                FillRounded(g, _btnCopy, 8, copyFill, Color.FromArgb(70, 255, 255, 255));
                TextRenderer.DrawText(g, "复制", f, _btnCopy, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // 保存
                bool saveHover = _barHover == HitSave, savePressed = _barPressed == HitSave;
                if (saveHover || savePressed)
                    FillRounded(g, _btnSave, 8, Color.FromArgb(savePressed ? 54 : 30, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                using (GraphicsPath sp = RoundRect(_btnSave, 8))
                using (Pen sb = new Pen(Color.FromArgb(64, 255, 255, 255), 1f))
                    g.DrawPath(sb, sp);
                TextRenderer.DrawText(g, "保存", f, _btnSave, Color.FromArgb(238, 241, 248), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // 贴图（钉在桌面）
                bool pinHover = _barHover == HitPin, pinPressed = _barPressed == HitPin;
                if (pinHover || pinPressed)
                    FillRounded(g, _btnPin, 8, Color.FromArgb(pinPressed ? 54 : 30, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                using (GraphicsPath pp = RoundRect(_btnPin, 8))
                using (Pen pb = new Pen(Color.FromArgb(64, 255, 255, 255), 1f))
                    g.DrawPath(pb, pp);
                TextRenderer.DrawText(g, "贴图", f, _btnPin, Color.FromArgb(238, 241, 248), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // 取消
                bool cancelHover = _barHover == HitCancel, cancelPressed = _barPressed == HitCancel;
                if (cancelHover || cancelPressed)
                    FillRounded(g, _btnCancel, 8, Color.FromArgb(cancelPressed ? 46 : 28, 255, 255, 255), Color.FromArgb(0, 0, 0, 0));
                DrawXIcon(g, _btnCancel, cancelHover ? Color.White : Color.FromArgb(196, 202, 218));
            }

            PaintBarTip(g);
        }

        private void PaintBarTip(Graphics g)
        {
            string tip = HoverTip(_barHover);
            if (tip == null) return;
            int W = ClientSize.Width, H = ClientSize.Height;
            int ax = _barRect.X + _barRect.Width / 2;
            if (_barHover >= HitToolBase && _barHover < HitToolBase + ToolCount)
            {
                Rectangle r = _toolRects[_barHover - HitToolBase];
                ax = r.X + r.Width / 2;
            }
            else if (_barHover >= HitColorBase && _barHover < HitColorBase + ColorCount)
            {
                Rectangle r = _colorRects[_barHover - HitColorBase];
                ax = r.X + r.Width / 2;
            }
            else if (_barHover >= HitWidthBase && _barHover < HitWidthBase + WidthCount)
            {
                Rectangle r = _widthRects[_barHover - HitWidthBase];
                ax = r.X + r.Width / 2;
            }
            else if (_barHover == HitUndo) ax = _btnUndo.X + _btnUndo.Width / 2;
            else if (_barHover == HitRedo) ax = _btnRedo.X + _btnRedo.Width / 2;
            else if (_barHover == HitCopy) ax = _btnCopy.X + _btnCopy.Width / 2;
            else if (_barHover == HitSave) ax = _btnSave.X + _btnSave.Width / 2;
            else if (_barHover == HitPin) ax = _btnPin.X + _btnPin.Width / 2;
            else if (_barHover == HitCancel) ax = _btnCancel.X + _btnCancel.Width / 2;

            using (Font f = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                Size sz = TextRenderer.MeasureText(tip, f);
                int w = sz.Width + 20, h = 28;
                int x = ax - w / 2;
                if (x < 6) x = 6;
                if (x + w > W - 6) x = W - 6 - w;
                int y = _barRect.Y - h - 8;
                if (y < 6) y = _barRect.Bottom + 8;
                if (y + h > H - 6) y = H - 6 - h;
                FillRounded(g, new RectangleF(x, y, w, h), 7, Color.FromArgb(242, 14, 16, 22), Color.FromArgb(70, 255, 255, 255));
                TextRenderer.DrawText(g, tip, f, new Rectangle(x, y, w, h), Color.FromArgb(238, 240, 248), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private static string HoverTip(int hit)
        {
            switch (hit)
            {
                case HitToolBase + 0: return "箭头 · 拖拽指向目标（快捷键 1）";
                case HitToolBase + 1: return "矩形 · 拖拽框出重点（快捷键 2）";
                case HitToolBase + 2: return "椭圆 · 拖拽圈出重点（快捷键 3）";
                case HitToolBase + 3: return "直线 · 拖拽画直线（快捷键 4）";
                case HitToolBase + 4: return "画笔 · 按住拖动手绘（快捷键 5）";
                case HitToolBase + 5: return "文字 · 点击后输入，Enter 确认（快捷键 6）";
                case HitToolBase + 6: return "序号 · 点击自动编号（快捷键 7）";
                case HitToolBase + 7: return "马赛克 · 拖框遮挡敏感信息（快捷键 8）";
                case HitToolBase + 8: return "橡皮 · 点击或划过标注进行删除（快捷键 9）";
                case HitColorBase + 0: return "颜色 · 红";
                case HitColorBase + 1: return "颜色 · 黄";
                case HitColorBase + 2: return "颜色 · 蓝";
                case HitColorBase + 3: return "颜色 · 绿";
                case HitColorBase + 4: return "颜色 · 白";
                case HitColorBase + 5: return "颜色 · 黑";
                case HitWidthBase + 0: return "细 · 线宽 2px / 字号 16px";
                case HitWidthBase + 1: return "中 · 线宽 4px / 字号 22px";
                case HitWidthBase + 2: return "粗 · 线宽 7px / 字号 30px";
                case HitUndo: return "撤销（Ctrl+Z）";
                case HitRedo: return "重做（Ctrl+Y）";
                case HitCopy: return "复制到剪贴板并完成（Ctrl+C / Enter）";
                case HitSave: return "保存 PNG 并复制到剪贴板（Ctrl+S）";
                case HitPin: return "钉在桌面（贴图）· 留在屏幕上，可拖动 / 滚轮缩放 / 双击关闭（P）";
                case HitCancel: return "取消截图（Esc）";
            }
            return null;
        }

        // ---------------------------------------------------------------- 矢量图标
        private static void DrawToolIcon(Graphics g, int idx, Rectangle r, Color col)
        {
            float x0 = r.X + (r.Width - 20) / 2f;
            float y0 = r.Y + (r.Height - 20) / 2f;
            using (Pen p = new Pen(col, 1.7f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                using (SolidBrush b = new SolidBrush(col))
                {
                    switch (idx)
                    {
                        case 0: // 箭头
                            p.CustomEndCap = new AdjustableArrowCap(3.4f, 4.2f, true);
                            g.DrawLine(p, x0 + 4f, y0 + 16f, x0 + 14.5f, y0 + 5.5f);
                            break;
                        case 1: // 矩形
                            g.DrawRectangle(p, x0 + 3f, y0 + 5f, 14f, 10f);
                            break;
                        case 2: // 椭圆
                            g.DrawEllipse(p, x0 + 2.5f, y0 + 4.5f, 15f, 11f);
                            break;
                        case 3: // 直线
                            g.DrawLine(p, x0 + 4f, y0 + 16f, x0 + 16f, y0 + 4f);
                            break;
                        case 4: // 画笔
                            using (GraphicsPath gp = new GraphicsPath())
                            {
                                gp.AddBezier(x0 + 3f, y0 + 14.5f, x0 + 6f, y0 + 3.5f, x0 + 14f, y0 + 19f, x0 + 17f, y0 + 7.5f);
                                g.DrawPath(p, gp);
                            }
                            break;
                        case 5: // 文字 T
                            g.DrawLine(p, x0 + 4.5f, y0 + 5f, x0 + 15.5f, y0 + 5f);
                            g.DrawLine(p, x0 + 10f, y0 + 5f, x0 + 10f, y0 + 16.5f);
                            break;
                        case 6: // 序号 ①
                            g.DrawEllipse(p, x0 + 2.5f, y0 + 2.5f, 15f, 15f);
                            using (Pen p2 = new Pen(col, 1.5f))
                            {
                                p2.StartCap = LineCap.Round; p2.EndCap = LineCap.Round; p2.LineJoin = LineJoin.Round;
                                g.DrawLine(p2, x0 + 8.3f, y0 + 7.8f, x0 + 10.6f, y0 + 6f);
                                g.DrawLine(p2, x0 + 10.6f, y0 + 6f, x0 + 10.6f, y0 + 14.2f);
                                g.DrawLine(p2, x0 + 8.4f, y0 + 14.2f, x0 + 12.8f, y0 + 14.2f);
                            }
                            break;
                        case 7: // 马赛克
                            {
                                float s = 4.2f, gap = 1.6f;
                                using (Pen thin = new Pen(Color.FromArgb(120, col), 1.1f))
                                {
                                    for (int ry = 0; ry < 3; ry++)
                                    {
                                        for (int cx = 0; cx < 3; cx++)
                                        {
                                            float sx = x0 + 2.5f + cx * (s + gap);
                                            float sy = y0 + 2.5f + ry * (s + gap);
                                            if (((ry + cx) & 1) == 0) g.FillRectangle(b, sx, sy, s, s);
                                            else g.DrawRectangle(thin, sx, sy, s, s);
                                        }
                                    }
                                }
                            }
                            break;
                        case 8: // 橡皮
                            {
                                GraphicsState st = g.Save();
                                g.TranslateTransform(x0 + 10f, y0 + 8.5f);
                                g.RotateTransform(-38f);
                                g.DrawRectangle(p, -7f, -3.2f, 14f, 6.4f);
                                g.DrawLine(p, 1.2f, -3.2f, 1.2f, 3.2f);
                                g.Restore(st);
                                g.DrawLine(p, x0 + 3.2f, y0 + 17f, x0 + 16.8f, y0 + 17f);
                            }
                            break;
                    }
                }
            }
        }

        private static void DrawUndoRedoIcon(Graphics g, Rectangle r, Color col, bool redo)
        {
            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            GraphicsState st = g.Save();
            if (redo)
            {
                g.TranslateTransform(cx * 2f, 0f);
                g.ScaleTransform(-1f, 1f);
            }
            float radius = 6.2f;
            float ox = cx, oy = cy + 1.2f;
            using (Pen p = new Pen(col, 1.8f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawArc(p, ox - radius, oy - radius, radius * 2f, radius * 2f, 215f, 300f);
            }
            double ang = 215.0 * Math.PI / 180.0;
            float px = ox + (float)(radius * Math.Cos(ang));
            float py = oy + (float)(radius * Math.Sin(ang));
            float tx = (float)Math.Sin(ang);
            float ty = (float)(-Math.Cos(ang));
            float tipX = px + tx * 4.6f;
            float tipY = py + ty * 4.6f;
            float nx = -ty, ny = tx;
            PointF[] tri = new PointF[] {
                new PointF(tipX, tipY),
                new PointF(px + nx * 3.1f, py + ny * 3.1f),
                new PointF(px - nx * 3.1f, py - ny * 3.1f)
            };
            using (SolidBrush b = new SolidBrush(col)) g.FillPolygon(b, tri);
            g.Restore(st);
        }

        private static void DrawXIcon(Graphics g, Rectangle r, Color col)
        {
            float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f;
            using (Pen p = new Pen(col, 1.8f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
                g.DrawLine(p, cx + 4.5f, cy - 4.5f, cx - 4.5f, cy + 4.5f);
            }
        }

        // ---------------------------------------------------------------- 绘制：标注图形
        private void DrawShape(Graphics g, AnnotShape s)
        {
            switch (s.Kind)
            {
                case AnnotKind.Arrow:
                    using (Pen p = new Pen(s.Color, s.Width))
                    {
                        p.StartCap = LineCap.Round;
                        p.LineJoin = LineJoin.Round;
                        p.CustomEndCap = new AdjustableArrowCap(Math.Max(3.2f, s.Width * 0.95f + 1.2f), Math.Max(4.2f, s.Width * 1.25f + 1.8f), true);
                        g.DrawLine(p, s.Start, s.End);
                    }
                    break;
                case AnnotKind.Line:
                    using (Pen p = new Pen(s.Color, s.Width))
                    {
                        p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                        g.DrawLine(p, s.Start, s.End);
                    }
                    break;
                case AnnotKind.Rect:
                    {
                        RectangleF r = s.GetRect();
                        using (Pen p = new Pen(s.Color, s.Width))
                        {
                            p.LineJoin = LineJoin.Miter;
                            g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);
                        }
                    }
                    break;
                case AnnotKind.Ellipse:
                    {
                        RectangleF r = s.GetRect();
                        using (Pen p = new Pen(s.Color, s.Width))
                            g.DrawEllipse(p, r.X, r.Y, r.Width, r.Height);
                    }
                    break;
                case AnnotKind.Pen:
                    if (s.Points != null && s.Points.Count >= 2)
                    {
                        using (Pen p = new Pen(s.Color, s.Width))
                        {
                            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                            g.DrawLines(p, s.Points.ToArray());
                        }
                    }
                    break;
                case AnnotKind.Text:
                    DrawShapeText(g, s);
                    break;
                case AnnotKind.Number:
                    DrawNumberShape(g, s);
                    break;
                case AnnotKind.Mosaic:
                    DrawMosaic(g, s);
                    break;
            }
        }

        private static void DrawShapeText(Graphics g, AnnotShape s)
        {
            if (string.IsNullOrEmpty(s.Text)) return;
            using (Font f = new Font("Microsoft YaHei UI", s.Width, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                bool dark = Luminance(s.Color) < 110;
                Color shadow = dark ? Color.FromArgb(170, 255, 255, 255) : Color.FromArgb(190, 0, 0, 0);
                using (SolidBrush sb = new SolidBrush(shadow))
                    g.DrawString(s.Text, f, sb, s.Start.X + 1.2f, s.Start.Y + 1.4f, StringFormat.GenericTypographic);
                using (SolidBrush b = new SolidBrush(s.Color))
                    g.DrawString(s.Text, f, b, s.Start.X, s.Start.Y, StringFormat.GenericTypographic);
            }
        }

        // 紧排测量（不用默认的排版留白），避免多位数被折行/偏移
        private static SizeF MeasureTight(Graphics g, string text, Font font)
        {
            if (string.IsNullOrEmpty(text)) return SizeF.Empty;
            return g.MeasureString(text, font, new PointF(0f, 0f), StringFormat.GenericTypographic);
        }

        private static float NumberBaseRadius(float strokeWidth)
        {
            return 9f + strokeWidth * 1.5f;
        }

        private static float NumberFontSize(float strokeWidth)
        {
            return NumberBaseRadius(strokeWidth) * 1.22f;
        }

        private static float NumberLabelFontSize(AnnotShape s)
        {
            return NumberFontSize(s.Width) * 1.05f;
        }

        // 多位数（10、100…）自动加宽徽章，保证数字完整居中显示
        private static float NumberRadius(AnnotShape s)
        {
            float baseR = NumberBaseRadius(s.Width);
            int digits = s.Number.ToString().Length;
            if (digits <= 1) return baseR;
            return baseR + (digits - 1) * baseR * 0.42f;
        }

        private static void DrawNumberShape(Graphics g, AnnotShape s)
        {
            float radius = NumberRadius(s);
            float cx = s.Start.X, cy = s.Start.Y;
            using (SolidBrush b = new SolidBrush(s.Color))
                g.FillEllipse(b, cx - radius, cy - radius, radius * 2f, radius * 2f);
            using (Pen edge = new Pen(Color.FromArgb(70, 0, 0, 0), 1f))
                g.DrawEllipse(edge, cx - radius, cy - radius, radius * 2f, radius * 2f);
            Color tc = Luminance(s.Color) > 150 ? Color.FromArgb(20, 22, 28) : Color.White;
            float fontSize = NumberFontSize(s.Width);
            string num = s.Number.ToString();
            using (Font f = new Font("Microsoft YaHei UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                SizeF ns = MeasureTight(g, num, f);
                using (SolidBrush tb = new SolidBrush(tc))
                    g.DrawString(num, f, tb, cx - ns.Width / 2f, cy - ns.Height / 2f, StringFormat.GenericTypographic);
            }
            // QQ 风格：编号右侧可附带一段说明文字
            if (!string.IsNullOrEmpty(s.Text))
            {
                float lf = NumberLabelFontSize(s);
                using (Font tf = new Font("Microsoft YaHei UI", lf, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    SizeF ts = MeasureTight(g, s.Text, tf);
                    float tx = cx + radius + 4.5f;
                    float ty = cy - ts.Height / 2f;
                    bool dark = Luminance(s.Color) < 110;
                    Color shadow = dark ? Color.FromArgb(170, 255, 255, 255) : Color.FromArgb(185, 0, 0, 0);
                    using (SolidBrush sb = new SolidBrush(shadow))
                        g.DrawString(s.Text, tf, sb, tx + 1.2f, ty + 1.4f, StringFormat.GenericTypographic);
                    using (SolidBrush b2 = new SolidBrush(s.Color))
                        g.DrawString(s.Text, tf, b2, tx, ty, StringFormat.GenericTypographic);
                }
            }
        }

        private void DrawMosaic(Graphics g, AnnotShape s)
        {
            Bitmap src = _screen;
            RectangleF r = s.GetRect();
            int x0 = (int)Math.Round(r.X), y0 = (int)Math.Round(r.Y);
            int x1 = (int)Math.Round(r.Right), y1 = (int)Math.Round(r.Bottom);
            x0 = Math.Max(0, x0); y0 = Math.Max(0, y0);
            x1 = Math.Min(src.Width, x1); y1 = Math.Min(src.Height, y1);
            int w = x1 - x0, h = y1 - y0;
            if (w <= 0 || h <= 0) return;
            int block = 12;
            int cols = Math.Max(1, (int)Math.Ceiling(w / (double)block));
            int rows = Math.Max(1, (int)Math.Ceiling(h / (double)block));
            bool fast = (w * h) > 250000;

            using (Bitmap small = new Bitmap(cols, rows, PixelFormat.Format24bppRgb))
            {
                for (int ry = 0; ry < rows; ry++)
                {
                    int sy0 = y0 + ry * block, sy1 = Math.Min(y1, sy0 + block);
                    for (int cx = 0; cx < cols; cx++)
                    {
                        int sx0 = x0 + cx * block, sx1 = Math.Min(x1, sx0 + block);
                        Color avg;
                        if (fast)
                        {
                            avg = src.GetPixel((sx0 + sx1) / 2, (sy0 + sy1) / 2);
                        }
                        else
                        {
                            int rs = 0, gs = 0, bs = 0, n = 0;
                            for (int yy = sy0; yy < sy1; yy += 4)
                            {
                                for (int xx = sx0; xx < sx1; xx += 4)
                                {
                                    Color c = src.GetPixel(xx, yy);
                                    rs += c.R; gs += c.G; bs += c.B; n++;
                                }
                            }
                            avg = n == 0 ? Color.Gray : Color.FromArgb(rs / n, gs / n, bs / n);
                        }
                        small.SetPixel(cx, ry, avg);
                    }
                }
                GraphicsState st = g.Save();
                g.SetClip(r, CombineMode.Intersect);
                InterpolationMode oldIm = g.InterpolationMode;
                PixelOffsetMode oldPx = g.PixelOffsetMode;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(small, new Rectangle(x0, y0, cols * block, rows * block));
                g.InterpolationMode = oldIm;
                g.PixelOffsetMode = oldPx;
                g.Restore(st);
            }
        }

        // ---------------------------------------------------------------- 通用工具
        private static int Luminance(Color c)
        {
            return (c.R * 299 + c.G * 587 + c.B * 114) / 1000;
        }

        private static Color Blend(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static void FillRounded(Graphics g, RectangleF r, float radius, Color fill, Color border)
        {
            using (GraphicsPath path = RoundRect(r, radius))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, path);
                if (border.A > 0)
                {
                    using (Pen p = new Pen(border, 1f)) g.DrawPath(p, path);
                }
            }
        }

        private static float Distance(PointF a, PointF b)
        {
            float dx = a.X - b.X, dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static float DistToSegment(PointF p, PointF a, PointF b)
        {
            float dx = b.X - a.X, dy = b.Y - a.Y;
            float len2 = dx * dx + dy * dy;
            if (len2 <= 0.0001f) return Distance(p, a);
            float t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / len2;
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            PointF proj = new PointF(a.X + t * dx, a.Y + t * dy);
            return Distance(p, proj);
        }

        private static float PathLength(List<PointF> pts)
        {
            float total = 0f;
            for (int i = 1; i < pts.Count; i++) total += Distance(pts[i - 1], pts[i]);
            return total;
        }

        // ---------------------------------------------------------------- 状态与交互
        private Point ClampPoint(Point p)
        {
            int x = p.X, y = p.Y;
            if (x < 0) x = 0;
            if (x >= ClientSize.Width) x = ClientSize.Width - 1;
            if (y < 0) y = 0;
            if (y >= ClientSize.Height) y = ClientSize.Height - 1;
            return new Point(x, y);
        }

        private Rectangle DragRect(Point a, Point b)
        {
            int x = Math.Min(a.X, b.X), y = Math.Min(a.Y, b.Y);
            int w = Math.Abs(a.X - b.X), h = Math.Abs(a.Y - b.Y);
            Rectangle r = new Rectangle(x, y, w, h);
            r.Intersect(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height));
            return r;
        }

        private int HitBar(Point pt)
        {
            if (!_hasSel || !_barRect.Contains(pt)) return HitNone;
            for (int i = 0; i < ToolCount; i++) if (_toolRects[i].Contains(pt)) return HitToolBase + i;
            for (int i = 0; i < ColorCount; i++) if (_colorRects[i].Contains(pt)) return HitColorBase + i;
            for (int i = 0; i < WidthCount; i++) if (_widthRects[i].Contains(pt)) return HitWidthBase + i;
            if (_btnUndo.Contains(pt) && _undoStack.Count > 0) return HitUndo;
            if (_btnRedo.Contains(pt) && _redoStack.Count > 0) return HitRedo;
            if (_btnCopy.Contains(pt)) return HitCopy;
            if (_btnSave.Contains(pt)) return HitSave;
            if (_btnPin.Contains(pt)) return HitPin;
            if (_btnCancel.Contains(pt)) return HitCancel;
            return HitNone;
        }

        private void ExecuteBar(int hit)
        {
            if (hit >= HitToolBase && hit < HitToolBase + ToolCount) { _tool = (AnnotKind)(hit - HitToolBase); return; }
            if (hit >= HitColorBase && hit < HitColorBase + ColorCount) { _colorIdx = hit - HitColorBase; return; }
            if (hit >= HitWidthBase && hit < HitWidthBase + WidthCount) { _widthLevel = hit - HitWidthBase; return; }
            if (hit == HitUndo) { Undo(); return; }
            if (hit == HitRedo) { Redo(); return; }
            if (hit == HitCopy) { FinishCopy(); return; }
            if (hit == HitSave) { FinishSave(); return; }
            if (hit == HitPin) { FinishPin(); return; }
            if (hit == HitCancel) { FinishCancel(); return; }
        }

        private void SelectTool(int idx)
        {
            if (idx < 0 || idx >= ToolCount) return;
            _tool = (AnnotKind)idx;
            Invalidate();
        }

        private void SelectFullScreen()
        {
            _sel = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            _hasSel = true;
            _draggingSel = false;
            LayoutToolbar();
            _barHover = HitNone;
            _barPressed = HitNone;
            Cursor = Cursors.Cross;
            Invalidate();
        }

        private List<AnnotShape> CloneShapes()
        {
            List<AnnotShape> list = new List<AnnotShape>(_shapes.Count);
            foreach (AnnotShape s in _shapes) list.Add(s.Clone());
            return list;
        }

        private void PushUndo()
        {
            _undoStack.Add(CloneShapes());
            if (_undoStack.Count > 80) _undoStack.RemoveAt(0);
            _redoStack.Clear();
        }

        private void Undo()
        {
            if (_undoStack.Count == 0) return;
            _redoStack.Add(CloneShapes());
            _shapes = _undoStack[_undoStack.Count - 1];
            _undoStack.RemoveAt(_undoStack.Count - 1);
            Invalidate();
        }

        private void Redo()
        {
            if (_redoStack.Count == 0) return;
            _undoStack.Add(CloneShapes());
            _shapes = _redoStack[_redoStack.Count - 1];
            _redoStack.RemoveAt(_redoStack.Count - 1);
            Invalidate();
        }

        private void CancelDraft()
        {
            _draft = null;
            _drawing = false;
            Invalidate();
        }

        private void FinishDraft()
        {
            AnnotShape d = _draft;
            _draft = null;
            _drawing = false;
            if (d != null)
            {
                bool ok = false;
                float dx = Math.Abs(d.End.X - d.Start.X);
                float dy = Math.Abs(d.End.Y - d.Start.Y);
                switch (d.Kind)
                {
                    case AnnotKind.Pen:
                        ok = d.Points != null && d.Points.Count >= 2 && PathLength(d.Points) >= 8f;
                        break;
                    case AnnotKind.Arrow:
                    case AnnotKind.Line:
                        ok = dx * dx + dy * dy >= 36f;
                        break;
                    case AnnotKind.Rect:
                    case AnnotKind.Ellipse:
                    case AnnotKind.Mosaic:
                        ok = dx >= 4f && dy >= 4f;
                        break;
                }
                if (ok)
                {
                    PushUndo();
                    _shapes.Add(d);
                }
            }
            Invalidate();
        }

        private void UpdateDraft(PointF p)
        {
            if (_draft == null) return;
            if (_draft.Kind == AnnotKind.Pen)
            {
                PointF last = _draft.Points[_draft.Points.Count - 1];
                float dx = p.X - last.X, dy = p.Y - last.Y;
                if (dx * dx + dy * dy >= 4f) _draft.Points.Add(p);
                _draft.End = p;
            }
            else
            {
                _draft.End = p;
            }
        }

        private void AddNumber(PointF p)
        {
            if (_textBox != null) return;
            PushUndo();
            int next = 1;
            foreach (AnnotShape s in _shapes)
                if (s.Kind == AnnotKind.Number && s.Number >= next) next = s.Number + 1;
            AnnotShape n = new AnnotShape();
            n.Kind = AnnotKind.Number;
            n.Color = Palette[_colorIdx];
            n.Width = StrokeWidths[_widthLevel];
            n.Start = p; n.End = p;
            n.Number = next;
            _shapes.Add(n);
            Invalidate();
            // 参考 QQ 截图：点下编号后，直接在编号右侧继续输入说明文字（留空直接回车/点别处即只保留编号）
            float radius = NumberRadius(n);
            float lf = NumberLabelFontSize(n);
            Font tf = new Font("Microsoft YaHei UI", lf, FontStyle.Bold, GraphicsUnit.Pixel);
            int boxH = tf.Height + 4;
            tf.Dispose();
            Point loc = new Point((int)Math.Round(p.X + radius + 4f), (int)Math.Round(p.Y - boxH / 2f));
            StartTextEditor(loc, n, lf, Palette[_colorIdx]);
        }

        private void EraseAt(PointF p)
        {
            for (int i = _shapes.Count - 1; i >= 0; i--)
            {
                if (ShapeHit(_shapes[i], p, 8f))
                {
                    if (!_erasePushed)
                    {
                        PushUndo();
                        _erasePushed = true;
                    }
                    _shapes.RemoveAt(i);
                    Invalidate();
                    return;
                }
            }
        }

        private static bool ShapeHit(AnnotShape s, PointF p, float radius)
        {
            switch (s.Kind)
            {
                case AnnotKind.Line:
                case AnnotKind.Arrow:
                    return DistToSegment(p, s.Start, s.End) <= radius + s.Width;
                case AnnotKind.Rect:
                case AnnotKind.Ellipse:
                case AnnotKind.Mosaic:
                    {
                        RectangleF r = s.GetRect();
                        RectangleF ex = RectangleF.Inflate(r, radius + s.Width * 0.5f, radius + s.Width * 0.5f);
                        return ex.Contains(p);
                    }
                case AnnotKind.Text:
                    {
                        if (string.IsNullOrEmpty(s.Text)) return false;
                        using (Font f = new Font("Microsoft YaHei UI", s.Width, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            Size sz = TextRenderer.MeasureText(s.Text, f);
                            RectangleF r = new RectangleF(s.Start.X - 4f, s.Start.Y - 2f, sz.Width + 8f, sz.Height + 4f);
                            return r.Contains(p);
                        }
                    }
                case AnnotKind.Number:
                    {
                        float rad = NumberRadius(s);
                        if (Distance(p, s.Start) <= rad + radius) return true;
                        if (!string.IsNullOrEmpty(s.Text))
                        {
                            using (Font f = new Font("Microsoft YaHei UI", NumberLabelFontSize(s), FontStyle.Bold, GraphicsUnit.Pixel))
                            {
                                Size sz = TextRenderer.MeasureText(s.Text, f);
                                RectangleF lr = new RectangleF(s.Start.X + rad + 2f, s.Start.Y - sz.Height / 2f - 2f, sz.Width + 8f, sz.Height + 4f);
                                if (lr.Contains(p)) return true;
                            }
                        }
                        return false;
                    }
                case AnnotKind.Pen:
                    if (s.Points == null || s.Points.Count == 0) return false;
                    if (s.Points.Count == 1) return Distance(p, s.Points[0]) <= radius + s.Width;
                    for (int i = 1; i < s.Points.Count; i++)
                        if (DistToSegment(p, s.Points[i - 1], s.Points[i]) <= radius + s.Width) return true;
                    return false;
            }
            return false;
        }

        // ---------------------------------------------------------------- 文字输入（无边框贴图输入）
        private void BeginTextInput(Point pt)
        {
            if (_textBox != null) return;
            StartTextEditor(pt, null, TextSizes[_widthLevel], Palette[_colorIdx]);
        }

        private void StartTextEditor(Point loc, AnnotShape number, float fontPx, Color color)
        {
            if (_textBox != null) return;
            _editNumber = number;
            _textColor = color;
            _textSizePx = fontPx;

            Font tf = new Font("Microsoft YaHei UI", fontPx, FontStyle.Bold, GraphicsUnit.Pixel);
            int boxH = tf.Height + 4;
            int boxW = 220;
            int x = loc.X, y = loc.Y;
            if (x > ClientSize.Width - 64) x = Math.Max(4, ClientSize.Width - 64);
            if (x + boxW > ClientSize.Width - 4) boxW = Math.Max(56, ClientSize.Width - 4 - x);
            if (y + boxH > ClientSize.Height - 4) y = Math.Max(4, ClientSize.Height - boxH - 4);
            if (y < 0) y = 0;

            _textAnchor = new Point(x, y);
            _editBoxH = boxH;

            // 不要黑色输入框：无边框，底色取自截图对应区域，输入时就像直接在画面上打字
            Color bg = SampleBackgroundColor(new Rectangle(x, y, Math.Min(boxW, 160), boxH));
            Color fg = Luminance(color) < 70 ? Color.FromArgb(235, 237, 244) : color;

            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.Font = tf;
            tb.AutoSize = false;
            tb.Multiline = false;
            tb.Width = boxW;
            tb.Height = boxH;
            tb.Location = new Point(x, y);
            tb.BackColor = bg;
            tb.ForeColor = fg;
            tb.KeyDown += OnTextBoxKeyDown;
            tb.LostFocus += OnTextBoxLostFocus;
            tb.TextChanged += OnTextBoxTextChanged;
            _textBox = tb;
            Controls.Add(tb);
            tb.Focus();
        }

        // 从冻结截图中取该区域的主色作为输入框底色（分桶取众数，避开图片里的文字/线条干扰）
        private Color SampleBackgroundColor(Rectangle area)
        {
            if (_screen == null) return Color.White;
            Rectangle safe = Rectangle.Intersect(area, new Rectangle(0, 0, _screen.Width, _screen.Height));
            if (safe.Width <= 0 || safe.Height <= 0) return Color.White;
            Dictionary<int, int[]> stats = new Dictionary<int, int[]>();
            int stepX = Math.Max(1, safe.Width / 16);
            int stepY = Math.Max(1, safe.Height / 4);
            for (int yy = safe.Y + stepY / 2; yy < safe.Bottom; yy += stepY)
            {
                for (int xx = safe.X + stepX / 2; xx < safe.Right; xx += stepX)
                {
                    Color c = _screen.GetPixel(xx, yy);
                    int key = ((c.R >> 4) << 8) | ((c.G >> 4) << 4) | (c.B >> 4);
                    int[] v;
                    if (!stats.TryGetValue(key, out v)) { v = new int[4]; stats[key] = v; }
                    v[0]++; v[1] += c.R; v[2] += c.G; v[3] += c.B;
                }
            }
            int[] best = null;
            foreach (KeyValuePair<int, int[]> kv in stats)
                if (best == null || kv.Value[0] > best[0]) best = kv.Value;
            if (best == null) return Color.White;
            return Color.FromArgb(best[1] / best[0], best[2] / best[0], best[3] / best[0]);
        }

        private void OnTextBoxTextChanged(object sender, EventArgs e)
        {
            TextBox tb = _textBox;
            if (tb == null) return;
            string sample = tb.Text.Length == 0 ? "中" : tb.Text;
            int tw = TextRenderer.MeasureText(sample, tb.Font).Width + 18;
            int maxW = Math.Max(56, ClientSize.Width - tb.Left - 4);
            int w = Math.Max(56, Math.Min(maxW, tw));
            if (w != tb.Width) tb.Width = w;
        }

        private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                CommitText();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                CancelText();
            }
        }

        private void OnTextBoxLostFocus(object sender, EventArgs e)
        {
            if (_textBox != null) CommitText();
        }

        private void CloseTextEditor()
        {
            TextBox tb = _textBox;
            if (tb == null) return;
            _textBox = null;
            tb.KeyDown -= OnTextBoxKeyDown;
            tb.LostFocus -= OnTextBoxLostFocus;
            tb.TextChanged -= OnTextBoxTextChanged;
            Font f = tb.Font;
            Controls.Remove(tb);
            tb.Dispose();
            try { if (f != null) f.Dispose(); } catch { }
        }

        private void CommitText()
        {
            if (_textBox == null) return;
            string txt = _textBox.Text;
            CloseTextEditor();
            AnnotShape num = _editNumber;
            _editNumber = null;
            if (num != null)
            {
                // 编号附带的说明文字：留空则只保留编号徽章
                num.Text = txt == null ? "" : txt.Trim();
            }
            else if (!string.IsNullOrEmpty(txt) && txt.Trim().Length > 0)
            {
                PushUndo();
                AnnotShape s = new AnnotShape();
                s.Kind = AnnotKind.Text;
                s.Color = _textColor;
                s.Width = _textSizePx;
                float offY = Math.Max(0f, (_editBoxH - _textSizePx * 1.32f) * 0.5f);
                s.Start = new PointF(_textAnchor.X + 1f, _textAnchor.Y + offY);
                s.End = s.Start;
                s.Text = txt;
                _shapes.Add(s);
            }
            if (!IsDisposed)
            {
                try { Activate(); Focus(); } catch { }
                Invalidate();
            }
        }

        private void CancelText()
        {
            if (_textBox == null) return;
            CloseTextEditor();
            AnnotShape num = _editNumber;
            _editNumber = null;
            if (num != null)
            {
                // 取消正在输入说明的编号：把这个刚加的编号也一并撤回，避免编号跳号
                _shapes.Remove(num);
                if (_undoStack.Count > 0)
                {
                    _shapes = _undoStack[_undoStack.Count - 1];
                    _undoStack.RemoveAt(_undoStack.Count - 1);
                }
            }
            if (!IsDisposed)
            {
                try { Activate(); Focus(); } catch { }
                Invalidate();
            }
        }

        // ---------------------------------------------------------------- 输入事件
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _lastMouse = e.Location;
            _hasMouse = true;

            if (e.Button == MouseButtons.Right)
            {
                if (_drawing) { CancelDraft(); return; }
                if (!_hasSel) { FinishCancel(); return; }
                if (_textBox == null) { /* 编辑状态右键不意外退出，避免误触丢失标注 */ }
                return;
            }
            if (e.Button != MouseButtons.Left) return;

            // 点击到输入框以外的位置：先提交当前输入（编号附带文字留空则只保留编号）
            if (_textBox != null) CommitText();

            if (!_hasSel)
            {
                if (_hintFullRect.Contains(e.Location)) { SelectFullScreen(); return; }
                _draggingSel = true;
                _selStart = ClampPoint(e.Location);
                _sel = new Rectangle(_selStart.X, _selStart.Y, 0, 0);
                Invalidate();
                return;
            }

            int hit = HitBar(e.Location);
            if (hit != HitNone)
            {
                _barPressed = hit;
                Invalidate();
                return;
            }
            if (!_sel.Contains(e.Location)) return;

            PointF p = e.Location;
            if (_tool == AnnotKind.Eraser)
            {
                _erasing = true;
                _erasePushed = false;
                EraseAt(p);
                return;
            }
            if (_tool == AnnotKind.Text)
            {
                BeginTextInput(e.Location);
                return;
            }
            if (_tool == AnnotKind.Number)
            {
                AddNumber(p);
                return;
            }

            AnnotShape d = new AnnotShape();
            d.Kind = _tool;
            d.Color = Palette[_colorIdx];
            d.Width = StrokeWidths[_widthLevel];
            d.Start = p;
            d.End = p;
            if (_tool == AnnotKind.Pen)
            {
                d.Points = new List<PointF>();
                d.Points.Add(p);
            }
            _draft = d;
            _drawing = true;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _lastMouse = e.Location;
            _hasMouse = true;

            if (!_hasSel)
            {
                Cursor = _hintFullRect.Contains(e.Location) ? Cursors.Hand : Cursors.Cross;
                if (_draggingSel) _sel = DragRect(_selStart, ClampPoint(e.Location));
                Invalidate();
                return;
            }
            if (_drawing && _draft != null)
            {
                UpdateDraft(e.Location);
                Invalidate();
                return;
            }
            if (_erasing)
            {
                EraseAt(e.Location);
                return;
            }
            int hit = HitBar(e.Location);
            if (hit != _barHover)
            {
                _barHover = hit;
                Invalidate();
            }
            Cursor = hit != HitNone ? Cursors.Hand : Cursors.Cross;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;

            if (_draggingSel)
            {
                _draggingSel = false;
                Rectangle r = DragRect(_selStart, ClampPoint(e.Location));
                if (r.Width >= 6 && r.Height >= 6)
                {
                    _sel = r;
                    _hasSel = true;
                    LayoutToolbar();
                    _barHover = HitNone;
                    _barPressed = HitNone;
                }
                else
                {
                    _sel = Rectangle.Empty;
                }
                Invalidate();
                return;
            }
            if (_barPressed != HitNone)
            {
                int hit = _barPressed;
                _barPressed = HitNone;
                if (HitBar(e.Location) == hit) ExecuteBar(hit);
                Invalidate();
                return;
            }
            if (_drawing) { FinishDraft(); return; }
            if (_erasing)
            {
                _erasing = false;
                _erasePushed = false;
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left && !_hasSel)
            {
                _draggingSel = false;
                SelectFullScreen();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_textBox != null) return;   // 文本框聚焦时由其自身处理 Enter / Esc
            Keys k = e.KeyCode;
            if (k == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (_drawing) { CancelDraft(); return; }
                if (_erasing) { _erasing = false; _erasePushed = false; return; }
                FinishCancel();
                return;
            }
            if (e.Control)
            {
                if (k == Keys.Z)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    if (e.Shift) Redo(); else Undo();
                }
                else if (k == Keys.Y)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    Redo();
                }
                else if (k == Keys.C)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    if (_hasSel) FinishCopy();
                }
                else if (k == Keys.S)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    if (_hasSel) FinishSave();
                }
                return;
            }
            if (e.Alt) return;
            if (k == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (!_hasSel) SelectFullScreen();
                else FinishCopy();
                return;
            }
            if (_hasSel)
            {
                if (k >= Keys.D1 && k <= Keys.D9) { SelectTool((int)(k - Keys.D1)); e.Handled = true; return; }
                if (k >= Keys.NumPad1 && k <= Keys.NumPad9) { SelectTool((int)(k - Keys.NumPad1)); e.Handled = true; return; }
                if (k == Keys.P) { e.Handled = true; e.SuppressKeyPress = true; FinishPin(); return; }
            }
        }

        // ---------------------------------------------------------------- 导出：复制 / 保存 / 取消
        private Bitmap RenderOutput()
        {
            int w = _sel.Width, h = _sel.Height;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.TranslateTransform(-_sel.X, -_sel.Y);
                g.DrawImage(_screen, new Rectangle(_sel.X, _sel.Y, w, h), new Rectangle(_sel.X, _sel.Y, w, h), GraphicsUnit.Pixel);
                foreach (AnnotShape s in _shapes) DrawShape(g, s);
            }
            return bmp;
        }

        private static bool TrySetClipboard(Bitmap bmp)
        {
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    Clipboard.SetImage(bmp);
                    return true;
                }
                catch
                {
                    try { System.Threading.Thread.Sleep(40); } catch { }
                }
            }
            return false;
        }

        private void FinishCopy()
        {
            if (_textBox != null) CommitText();
            if (!_hasSel) return;
            Bitmap bmp = null;
            try
            {
                bmp = RenderOutput();
                if (!TrySetClipboard(bmp))
                {
                    ShowToast("剪贴板正被其他程序占用，请稍后再试");
                    return;
                }
                ScreenshotResult res = new ScreenshotResult();
                res.Copied = true;
                res.Message = "截图已复制到剪贴板";
                Finish(res);
            }
            catch (Exception ex)
            {
                ShowToast("复制失败：" + ex.Message);
            }
            finally
            {
                if (bmp != null) bmp.Dispose();
            }
        }

        private void FinishSave()
        {
            if (_textBox != null) CommitText();
            if (!_hasSel) return;
            Bitmap bmp = null;
            try
            {
                Directory.CreateDirectory(_screenshotDir);
                bmp = RenderOutput();
                string fileName = "截图_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + DateTime.Now.Millisecond.ToString("000") + ".png";
                string path = Path.Combine(_screenshotDir, fileName);
                bmp.Save(path, ImageFormat.Png);
                bool copied = TrySetClipboard(bmp);
                ScreenshotResult res = new ScreenshotResult();
                res.Saved = true;
                res.Copied = copied;
                res.Path = path;
                res.Message = copied ? "截图已保存并复制到剪贴板" : "截图已保存";
                Finish(res);
            }
            catch (Exception ex)
            {
                ShowToast("保存失败：" + ex.Message);
            }
            finally
            {
                if (bmp != null) bmp.Dispose();
            }
        }

        // 钉在桌面（贴图）：把选区 + 标注渲染成独立置顶浮窗，留在屏幕上，可拖动 / 滚轮缩放 / 双击关闭
        private void FinishPin()
        {
            if (_textBox != null) CommitText();
            if (!_hasSel) return;
            Bitmap bmp = null;
            PinForm pin = null;
            try
            {
                bmp = RenderOutput();
                Point loc = new Point(_bounds.X + _sel.X, _bounds.Y + _sel.Y);
                pin = new PinForm(bmp, loc, _screenshotDir);
                bmp = null; // 位图所有权交给贴图窗口
                pin.Show();
                ScreenshotResult res = new ScreenshotResult();
                res.Pinned = true;
                res.Message = "截图已钉在桌面";
                Finish(res);
                try { pin.Activate(); } catch { }
            }
            catch (Exception ex)
            {
                ShowToast("贴图失败：" + ex.Message);
            }
            finally
            {
                if (bmp != null) bmp.Dispose();
            }
        }

        private void FinishCancel()
        {
            if (_closingDone) return;
            ScreenshotResult res = new ScreenshotResult();
            res.Canceled = true;
            Finish(res);
        }

        private void Finish(ScreenshotResult res)
        {
            if (_closingDone) return;
            _closingDone = true;
            Action<ScreenshotResult> cb = _onDone;
            try { Close(); } catch { }
            if (cb != null)
            {
                try { cb(res); } catch { }
            }
        }

        private void PaintToast(Graphics g, int W, int H)
        {
            if (string.IsNullOrEmpty(_toast)) return;
            using (Font f = new Font("Microsoft YaHei UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                Size sz = TextRenderer.MeasureText(_toast, f);
                int w = sz.Width + 28, h = 34;
                Rectangle pb = Screen.PrimaryScreen.Bounds;
                int cx = pb.X - _bounds.X + pb.Width / 2;
                int x = cx - w / 2;
                if (x < 8) x = 8;
                if (x + w > W - 8) x = W - 8 - w;
                int y = pb.Bottom - _bounds.Y - 74;
                if (y < 8) y = 8;
                FillRounded(g, new RectangleF(x, y, w, h), 10, Color.FromArgb(238, 18, 20, 28), Color.FromArgb(80, 255, 255, 255));
                TextRenderer.DrawText(g, _toast, f, new Rectangle(x, y, w, h), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void ShowToast(string msg)
        {
            _toast = msg;
            _toastTimer.Stop();
            _toastTimer.Start();
            Invalidate();
        }
    }

    // 桌面贴图（钉在桌面）：无边框置顶浮窗，显示截图 + 标注
    // 交互：左键拖动移动 · 滚轮缩放（20%~600%）· 右键菜单（复制 / 保存 PNG / 缩放 / 关闭）· 双击或 Esc 关闭
    internal class PinForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private readonly Bitmap _bmp;
        private readonly string _screenshotDir;
        private float _scale = 1f;
        private bool _dragging;
        private Point _dragStartScreen;
        private Point _dragStartLoc;
        private bool _hover;
        private readonly ContextMenuStrip _menu;
        private string _toast;
        private Timer _toastTimer;

        public PinForm(Bitmap bmp, Point screenLocation, string screenshotDir)
        {
            _bmp = bmp;
            _screenshotDir = screenshotDir;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque, true);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;
            BackColor = Color.Black;
            Text = "贴图";

            _menu = new ContextMenuStrip();
            _menu.Items.Add("复制图像 (Ctrl+C)", null, delegate { CopyImage(); });
            _menu.Items.Add("保存为 PNG", null, delegate { SavePng(); });
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("放大", null, delegate { ZoomAtCenter(_scale * 1.1f); });
            _menu.Items.Add("缩小", null, delegate { ZoomAtCenter(_scale / 1.1f); });
            _menu.Items.Add("实际大小 (100%)", null, delegate { ZoomAtCenter(1f); });
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("关闭贴图 (Esc / 双击)", null, delegate { Close(); });
            ContextMenuStrip = _menu;

            _toastTimer = new Timer();
            _toastTimer.Interval = 1300;
            _toastTimer.Tick += delegate { _toastTimer.Stop(); _toast = null; Invalidate(); };

            // 初始 1:1 放在原选区位置；若超出屏幕工作区则等比缩小适配
            Rectangle wa = Screen.FromPoint(screenLocation).WorkingArea;
            float fit = 1f;
            if (bmp.Width > wa.Width * 0.92f) fit = Math.Min(fit, wa.Width * 0.92f / bmp.Width);
            if (bmp.Height > wa.Height * 0.92f) fit = Math.Min(fit, wa.Height * 0.92f / bmp.Height);
            _scale = fit;
            int w = Math.Max(24, (int)Math.Round(bmp.Width * _scale));
            int h = Math.Max(24, (int)Math.Round(bmp.Height * _scale));
            int x = screenLocation.X, y = screenLocation.Y;
            if (x + w > wa.Right - 8) x = wa.Right - 8 - w;
            if (y + h > wa.Bottom - 8) y = wa.Bottom - 8 - h;
            if (x < wa.Left + 8) x = wa.Left + 8;
            if (y < wa.Top + 8) y = wa.Top + 8;
            Bounds = new Rectangle(x, y, w, h);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try { SetForegroundWindow(Handle); Activate(); Focus(); } catch { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { if (_toastTimer != null) { _toastTimer.Stop(); _toastTimer.Dispose(); _toastTimer = null; } } catch { }
            try { if (_menu != null) _menu.Dispose(); } catch { }
            try { if (_bmp != null) _bmp.Dispose(); } catch { }
            base.OnFormClosed(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // 完全自绘，避免闪烁
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int W = ClientSize.Width, H = ClientSize.Height;
            if (_bmp != null)
            {
                if (W == _bmp.Width && H == _bmp.Height)
                {
                    g.DrawImageUnscaled(_bmp, 0, 0);
                }
                else
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(_bmp, new Rectangle(0, 0, W, H));
                }
            }
            if (_hover)
            {
                using (Pen p = new Pen(Color.FromArgb(255, 110, 140, 255), 2f))
                    g.DrawRectangle(p, 1, 1, W - 3, H - 3);
            }
            else
            {
                using (Pen p = new Pen(Color.FromArgb(70, 0, 0, 0), 1f))
                    g.DrawRectangle(p, 0, 0, W - 1, H - 1);
            }
            PaintToast(g, W, H);
        }

        private void PaintToast(Graphics g, int W, int H)
        {
            if (string.IsNullOrEmpty(_toast)) return;
            using (Font f = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                Size sz = TextRenderer.MeasureText(_toast, f);
                int w = sz.Width + 24, h = 30;
                int x = (W - w) / 2, y = H - h - 12;
                if (x < 4) x = 4;
                if (y < 4) y = 4;
                using (GraphicsPath path = RoundRectLocal(new RectangleF(x, y, w, h), 8f))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(238, 14, 16, 22)))
                using (Pen p = new Pen(Color.FromArgb(70, 255, 255, 255), 1f))
                {
                    g.FillPath(b, path);
                    g.DrawPath(p, path);
                }
                TextRenderer.DrawText(g, _toast, f, new Rectangle(x, y, w, h), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private static GraphicsPath RoundRectLocal(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void ShowToast(string msg)
        {
            _toast = msg;
            _toastTimer.Stop();
            _toastTimer.Start();
            Invalidate();
        }

        // ---------------------------------------------------------------- 移动 / 缩放 / 关闭
        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragStartScreen = Cursor.Position;
                _dragStartLoc = Location;
                Capture = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                Point p = Cursor.Position;
                Location = new Point(_dragStartLoc.X + p.X - _dragStartScreen.X, _dragStartLoc.Y + p.Y - _dragStartScreen.Y);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                _dragging = false;
                Capture = false;
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left) Close();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            float factor = e.Delta > 0 ? 1.1f : (1f / 1.1f);
            ZoomAt(Cursor.Position, _scale * factor);
        }

        private void ZoomAtCenter(float newScale)
        {
            ZoomAt(new Point(Left + Width / 2, Top + Height / 2), newScale);
        }

        // 以屏幕锚点（通常为鼠标位置）为中心缩放，锚点下的画面内容保持不动
        private void ZoomAt(Point screenAnchor, float newScale)
        {
            if (_bmp == null) return;
            if (newScale < 0.2f) newScale = 0.2f;
            if (newScale > 6f) newScale = 6f;
            if (Math.Abs(newScale - _scale) < 0.001f) return;
            float imgX = (screenAnchor.X - Left) / _scale;
            float imgY = (screenAnchor.Y - Top) / _scale;
            int nw = Math.Max(24, (int)Math.Round(_bmp.Width * newScale));
            int nh = Math.Max(24, (int)Math.Round(_bmp.Height * newScale));
            _scale = newScale;
            int nx = (int)Math.Round(screenAnchor.X - imgX * newScale);
            int ny = (int)Math.Round(screenAnchor.Y - imgY * newScale);
            Bounds = new Rectangle(nx, ny, nw, nh);
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
            else if (e.Control && e.KeyCode == Keys.C)
            {
                e.Handled = true;
                CopyImage();
            }
        }

        // ---------------------------------------------------------------- 复制 / 保存
        private void CopyImage()
        {
            if (_bmp == null) return;
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    Clipboard.SetImage(_bmp);
                    ShowToast("已复制到剪贴板");
                    return;
                }
                catch
                {
                    try { System.Threading.Thread.Sleep(40); } catch { }
                }
            }
            ShowToast("剪贴板被占用，请稍后再试");
        }

        private void SavePng()
        {
            if (_bmp == null) return;
            try
            {
                string dir = string.IsNullOrEmpty(_screenshotDir)
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CursorSkins", "screenshots")
                    : _screenshotDir;
                Directory.CreateDirectory(dir);
                string fileName = "贴图_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + DateTime.Now.Millisecond.ToString("000") + ".png";
                string path = Path.Combine(dir, fileName);
                _bmp.Save(path, ImageFormat.Png);
                ShowToast("已保存：" + fileName);
            }
            catch (Exception ex)
            {
                ShowToast("保存失败：" + ex.Message);
            }
        }
    }
}