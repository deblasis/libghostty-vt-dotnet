using System.Runtime.InteropServices;
using System.Text;
using Ghostty.Vt.Native;
using Ghostty.Vt.Raw;
using Ghostty.Vt.Types;

namespace Ghostty.Vt;

public sealed class KeyEvent : IDisposable
{
    private nint _handle;
    private unsafe byte* _textPtr;

    public unsafe KeyEvent()
    {
        nint handle;
        var result = NativeMethods.ghostty_key_event_new(nint.Zero, &handle);
        GhosttyException.ThrowIfFailure(result);
        _handle = handle;
    }

    private int _key;
    /// <summary>Physical key code (GhosttyKey enum value).</summary>
    public int Key
    {
        get => _key;
        set
        {
            GhosttyException.ThrowIfFailure(NativeMethods.ghostty_key_event_set_key(_handle, value));
            _key = value;
        }
    }

    private int _action = 1; // press
    /// <summary>Action type: 0=release, 1=press, 2=repeat.</summary>
    public int Action
    {
        get => _action;
        set
        {
            GhosttyException.ThrowIfFailure(NativeMethods.ghostty_key_event_set_action(_handle, value));
            _action = value;
        }
    }

    private ushort _modifiers;
    /// <summary>Modifier bitmask (GHOSTTY_MODS_* values).</summary>
    public ushort Modifiers
    {
        get => _modifiers;
        set
        {
            GhosttyException.ThrowIfFailure(NativeMethods.ghostty_key_event_set_mods(_handle, value));
            _modifiers = value;
        }
    }

    /// <summary>
    /// The key data a Windows keyboard reported. Only the encoder's
    /// <see cref="KeyEncoder.Win32Input"/> mode reads these values.
    /// </summary>
    /// <remarks>
    /// Setting a default value clears what was set. A value whose
    /// <see cref="KeyEventWin32.VirtualKey"/> or
    /// <see cref="KeyEventWin32.ScanCode"/> is above <c>0xFF</c> cannot have
    /// come from Windows: the setter throws and the event is left unchanged.
    /// </remarks>
    public KeyEventWin32 Win32
    {
        get
        {
            ObjectDisposedException.ThrowIf(_handle == nint.Zero, this);
            var win32 = NativeMethods.ghostty_key_event_get_win32(_handle);
            return new KeyEventWin32
            {
                VirtualKey = win32.virtual_key,
                ScanCode = win32.scan_code,
                Extended = win32.extended != 0,
                HasUnicodeChar = win32.has_unicode_char != 0,
                UnicodeChar = win32.unicode_char,
            };
        }
        set
        {
            ObjectDisposedException.ThrowIf(_handle == nint.Zero, this);
            var win32 = new GhosttyKeyEventWin32
            {
                virtual_key = value.VirtualKey,
                scan_code = value.ScanCode,
                extended = value.Extended ? (byte)1 : (byte)0,
                has_unicode_char = value.HasUnicodeChar ? (byte)1 : (byte)0,
                unicode_char = value.UnicodeChar,
            };
            GhosttyException.ThrowIfFailure(NativeMethods.ghostty_key_event_set_win32(_handle, win32));
        }
    }

    /// <summary>
    /// The UTF-8 text the key produced, before any modifier transformations.
    /// </summary>
    /// <remarks>
    /// The native event keeps the pointer instead of copying the bytes, so the
    /// setter holds an unmanaged copy until the next set or
    /// <see cref="Dispose"/>.
    /// </remarks>
    public unsafe string? Text
    {
        get => _text;
        set
        {
            var bytes = value is null ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(value);
            byte* copy = null;
            if (bytes.Length > 0)
            {
                copy = (byte*)NativeMemory.Alloc((nuint)bytes.Length);
                bytes.AsSpan().CopyTo(new Span<byte>(copy, bytes.Length));
            }

            try
            {
                var result = NativeMethods.ghostty_key_event_set_utf8(_handle, copy, (nuint)bytes.Length);
                GhosttyException.ThrowIfFailure(result);
            }
            catch
            {
                NativeMemory.Free(copy);
                throw;
            }

            NativeMemory.Free(_textPtr);
            _textPtr = copy;
            _text = value;
        }
    }
    private string? _text;

    // Legacy property for backwards compatibility
    public uint KeyCode { get => (uint)Key; set => Key = (int)value; }

    internal nint NativeHandle => _handle;

    public unsafe void Dispose()
    {
        var handle = Interlocked.Exchange(ref _handle, nint.Zero);
        if (handle != nint.Zero)
            NativeMethods.ghostty_key_event_free(handle);

        NativeMemory.Free(_textPtr);
        _textPtr = null;
        _text = null;
    }
}
