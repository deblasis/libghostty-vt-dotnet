namespace Ghostty.Vt.Types;

/// <summary>
/// The key data a Windows keyboard reported, used when the encoder is in
/// win32 input mode (<see cref="KeyEncoder.Win32Input"/>).
/// </summary>
/// <remarks>
/// Every value is optional. Zero, and <see langword="false"/> for the flags,
/// means the encoder works the value out, so a default value is the same as
/// not setting one. The values are the layout-aware ones a Windows terminal
/// reads from the <c>WM_KEYDOWN</c>, <c>WM_KEYUP</c>, <c>WM_SYSKEYDOWN</c> and
/// <c>WM_SYSKEYUP</c> messages, and they replace the encoder's fallback tables
/// for the current keyboard layout.
/// </remarks>
public readonly struct KeyEventWin32
{
    /// <summary>
    /// The virtual key code: the <c>wParam</c> of the key message. Zero lets
    /// the encoder work it out.
    /// </summary>
    public ushort VirtualKey { get; init; }

    /// <summary>
    /// The scan code: lParam bits 16 to 23, without the <c>0xE0</c> prefix of
    /// an extended key. Zero lets the encoder work it out.
    /// </summary>
    public ushort ScanCode { get; init; }

    /// <summary>
    /// Whether the key is extended: lParam bit 24. Only meaningful when
    /// <see cref="ScanCode"/> is set.
    /// </summary>
    public bool Extended { get; init; }

    /// <summary>
    /// Whether <see cref="UnicodeChar"/> was reported. A key that types
    /// nothing still reports a zero character, so this flag tells that apart
    /// from a character the encoder should work out itself.
    /// </summary>
    public bool HasUnicodeChar { get; init; }

    /// <summary>
    /// The character, as one UTF-16 code unit. For a character outside the
    /// Basic Multilingual Plane, set the key event's text to the character and
    /// put either unit here: a press then writes one record per unit.
    /// </summary>
    public ushort UnicodeChar { get; init; }
}
