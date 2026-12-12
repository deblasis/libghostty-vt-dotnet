using Ghostty.Vt.Internals;
using Ghostty.Vt.Native;
using Ghostty.Vt.Raw;

namespace Ghostty.Vt;

public sealed class KeyEncoder : IDisposable
{
    private readonly KeyEncoderSafeHandle _handle;

    public unsafe KeyEncoder()
    {
        nint handle;
        var result = NativeMethods.ghostty_key_encoder_new(nint.Zero, &handle);
        GhosttyException.ThrowIfFailure(result);
        _handle = new KeyEncoderSafeHandle(handle);
    }

    public void ConfigureFromTerminal(Terminal terminal)
    {
        ObjectDisposedException.ThrowIf(_handle.IsInvalid, this);
        var result = NativeMethods.ghostty_key_encoder_set_from_terminal(
            _handle.DangerousGetHandle(), terminal.NativeHandle);
        GhosttyException.ThrowIfFailure(result);
    }

    /// <summary>
    /// Encode every key event as a win32 input mode record
    /// (<c>CSI Vk ; Sc ; Uc ; Kd ; Cs ; Rc _</c>), the form a Windows console
    /// host reads.
    /// </summary>
    /// <remarks>
    /// Only a setter: the native option has no getter, and
    /// <see cref="ConfigureFromTerminal"/> resets it to <see langword="false"/>,
    /// so set this afterwards. Terminal state cannot decide it: a Windows
    /// console keeps DEC mode 9001 set for its lifetime, and some programs set
    /// it by mistake. A Windows front end reads the console's
    /// ENABLE_VIRTUAL_TERMINAL_INPUT flag, and may combine it with
    /// <see cref="TerminalData.ModifyOtherKeysState2"/>. Nonzero Kitty keyboard
    /// flags take precedence, as in Windows Terminal. The values in
    /// <see cref="KeyEvent.Win32"/> make the record match the keyboard layout
    /// exactly.
    /// </remarks>
    public unsafe bool Win32Input
    {
        set
        {
            ObjectDisposedException.ThrowIf(_handle.IsInvalid, this);
            byte enabled = value ? (byte)1 : (byte)0;
            var result = NativeMethods.ghostty_key_encoder_set(
                _handle.DangerousGetHandle(),
                (int)GhosttyKeyEncoderOption.GHOSTTY_KEY_ENCODER_OPT_WIN32_INPUT,
                &enabled);
            GhosttyException.ThrowIfFailure(result);
        }
    }

    /// <summary>
    /// Encodes the given key event with this encoder and returns the encoded
    /// bytes.
    /// </summary>
    /// <remarks>
    /// The result is a heap copy: the native encoder writes into a stack
    /// buffer that dies with this call, so returning a span over it would
    /// hand the caller dangling memory (same defect class as the MouseEncoder
    /// fix; the consumer golden test only passed by stack-layout luck).
    /// </remarks>
    public unsafe byte[] Encode(KeyEvent keyEvent)
    {
        ObjectDisposedException.ThrowIf(_handle.IsInvalid, this);
        Span<byte> buf = stackalloc byte[256];
        nuint len;
        int result;
        fixed (byte* ptr = buf)
        {
            result = NativeMethods.ghostty_key_encoder_encode(
                _handle.DangerousGetHandle(), keyEvent.NativeHandle, ptr, 256, &len);
        }

        GhosttyException.ThrowIfFailure(result);
        return buf.Slice(0, checked((int)len)).ToArray();
    }

    public void Dispose() => _handle.Dispose();

    private sealed class KeyEncoderSafeHandle : GhosttySafeHandle
    {
        public KeyEncoderSafeHandle(nint handle) { SetHandle(handle); }
        protected override void Free(nint h) => NativeMethods.ghostty_key_encoder_free(h);
        public new nint DangerousGetHandle() => handle;
    }
}
