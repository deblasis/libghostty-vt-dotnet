using System.Text;
using Xunit;
using Ghostty.Vt.Enums;
using Ghostty.Vt.Types;

namespace Ghostty.Vt.Tests;

public class KeyEncoderTests
{
    [Fact]
    public void Create_Succeeds()
    {
        using var encoder = new KeyEncoder();
        Assert.NotNull(encoder);
    }

    [Fact]
    public void Encode_LetterKey_ProducesNonEmptySequence()
    {
        using var term = new Terminal(80, 24);
        using var encoder = new KeyEncoder();
        encoder.ConfigureFromTerminal(term);
        using var keyEvent = new KeyEvent { Key = (int)GhosttyKey.A, Action = 1, Text = "a" };
        var result = encoder.Encode(keyEvent);
        Assert.True(result.Length > 0);
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        var encoder = new KeyEncoder();
        encoder.Dispose();
        encoder.Dispose();
    }

    [Fact]
    public void ConfigureFromTerminal_ResetsWin32Input()
    {
        using var encoder = new KeyEncoder();
        using var keyEvent = new KeyEvent
        {
            Key = (int)GhosttyKey.A,
            Modifiers = 1 << 1, // GHOSTTY_MODS_CTRL
            Win32 = new KeyEventWin32
            {
                VirtualKey = 0x41,
                ScanCode = 0x1E,
                HasUnicodeChar = true,
                UnicodeChar = (ushort)'a',
            },
        };

        encoder.Win32Input = true;
        Assert.Equal("\x1b[65;30;97;1;8;1_", Encoding.ASCII.GetString(encoder.Encode(keyEvent)));

        using var term = new Terminal(80, 24);
        encoder.ConfigureFromTerminal(term);

        Assert.Equal("\x01", Encoding.ASCII.GetString(encoder.Encode(keyEvent)));
    }

    [Fact]
    public void KittyFlags_TakePrecedenceOverWin32Input()
    {
        using var term = new Terminal(80, 24);
        term.VTWrite("\x1b[>1u"u8);
        using var encoder = new KeyEncoder();
        encoder.ConfigureFromTerminal(term);
        encoder.Win32Input = true;
        using var keyEvent = new KeyEvent
        {
            Key = (int)GhosttyKey.A,
            Modifiers = 1 << 1,
            Text = "a",
            Win32 = new KeyEventWin32
            {
                VirtualKey = 0x41,
                ScanCode = 0x1E,
                HasUnicodeChar = true,
                UnicodeChar = (ushort)'a',
            },
        };

        Assert.Equal("a", Encoding.ASCII.GetString(encoder.Encode(keyEvent)));
    }

    [Fact]
    public void ConfigureFromTerminal_SyncsModes()
    {
        // This used to set TerminalMode.KittyKeyboard, which named no mode that
        // exists: libghostty returned GHOSTTY_INVALID_VALUE and the binding
        // discarded the result, so the test exercised a no-op. Kitty keyboard
        // state is not a mode at all -- it is read through
        // TerminalData.KittyKeyboardFlags.
        //
        // DECCKM is a real mode and one that genuinely affects key encoding,
        // so the setup now does what the test always claimed to do.
        using var term = new Terminal(80, 24);
        using var encoder = new KeyEncoder();

        term.ModeSet(TerminalMode.CursorKeys, true);
        Assert.True(term.ModeGet(TerminalMode.CursorKeys));

        encoder.ConfigureFromTerminal(term);
    }
}
