namespace Ghostty.Vt.Enums;

public enum TerminalData
{
    Invalid = 0,
    Cols = 1,
    Rows = 2,
    CursorX = 3,
    CursorY = 4,
    CursorPendingWrap = 5,
    ActiveScreen = 6,
    CursorVisible = 7,
    KittyKeyboardFlags = 8,
    Scrollbar = 9,
    CursorStyle = 10,
    MouseTracking = 11,
    Title = 12,
    Pwd = 13,
    TotalRows = 14,
    ScrollbackRows = 15,
    WidthPx = 16,
    HeightPx = 17,
    ColorForeground = 18,
    ColorBackground = 19,
    ColorCursor = 20,
    ColorPalette = 21,
    ColorForegroundDefault = 22,
    ColorBackgroundDefault = 23,
    ColorCursorDefault = 24,
    ColorPaletteDefault = 25,
    KittyImageStorageLimit = 26,
    KittyImageMediumFile = 27,
    KittyImageMediumTempFile = 28,
    KittyImageMediumSharedMem = 29,
    KittyGraphics = 30,
    Selection = 31,
    ViewportActive = 32,
    VtProcessingError = 33,
    ScrollbackMaxBytes = 34,
    ScrollbackMaxLines = 35,
    ContinuationMaxBytes = 36,
    /// <summary>
    /// Reads one terminal mode. Takes a <c>GhosttyTerminalModeConfigNative*</c>
    /// whose <c>Mode</c> field the caller initialises; <c>Value</c> is filled on
    /// success. Replaces the removed <c>ghostty_terminal_mode_get</c>.
    /// </summary>
    Mode = 37,
    VtGround = 38,
    CursorAtPrompt = 39,
    ClipboardWriteMaxBytes = 40,
    MouseShape = 41,
    MemoryUsage = 42,
    /// <summary>
    /// Whether the program wants mouse events while shift is held, as set by
    /// XTSHIFTESCAPE. When false, shift bypasses mouse tracking so the terminal
    /// can use it to select text. Reports no value until the program sets it.
    /// </summary>
    /// <remarks>
    /// When the value is absent, <see cref="Terminal.GetMulti"/> leaves that
    /// output untouched and stops, so later keys in the same batch are not
    /// written either. Do not read a slot the native call did not fill.
    /// </remarks>
    MouseShiftCapture = 43,
    /// <summary>
    /// Whether the program turned on xterm's modifyOtherKeys state 2, which
    /// expects keys the legacy encoding cannot tell apart, such as Ctrl+Enter,
    /// as <c>CSI 27 ; mods ; code ~</c>.
    /// </summary>
    /// <remarks>
    /// One input to your own decision, not the decision by itself. Combine it
    /// with whether the console has <c>ENABLE_VIRTUAL_TERMINAL_INPUT</c> set
    /// before setting <see cref="KeyEncoder.Win32Input"/>;
    /// <see cref="KeyEncoder.ConfigureFromTerminal"/> copies this state into the
    /// encoder but never enables that option.
    /// </remarks>
    ModifyOtherKeysState2 = 44,
}
