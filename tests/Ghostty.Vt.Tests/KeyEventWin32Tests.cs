using System.Text;
using Ghostty.Vt.Enums;
using Ghostty.Vt.Raw;
using Ghostty.Vt.Types;
using Xunit;

namespace Ghostty.Vt.Tests;

public class KeyEventWin32Tests
{
    [Fact]
    public unsafe void RawWin32Values_ReadBackAsTheyWereWritten()
    {
        GhosttyKeyEventImpl* handle;
        Assert.Equal(GhosttyResult.GHOSTTY_SUCCESS, GhosttyVtNative.ghostty_key_event_new(null, &handle));
        try
        {
            var written = new GhosttyKeyEventWin32
            {
                virtual_key = 0x41,
                scan_code = 0x1E,
                extended = 1,
                has_unicode_char = 1,
                unicode_char = (ushort)'a',
            };
            Assert.Equal(
                GhosttyResult.GHOSTTY_SUCCESS,
                GhosttyVtNative.ghostty_key_event_set_win32(handle, written));

            var read = GhosttyVtNative.ghostty_key_event_get_win32(handle);
            Assert.Equal(written.virtual_key, read.virtual_key);
            Assert.Equal(written.scan_code, read.scan_code);
            Assert.Equal(written.extended, read.extended);
            Assert.Equal(written.has_unicode_char, read.has_unicode_char);
            Assert.Equal(written.unicode_char, read.unicode_char);
        }
        finally
        {
            GhosttyVtNative.ghostty_key_event_free(handle);
        }
    }

    [Fact]
    public void Win32_DefaultsToNoValues()
    {
        using var keyEvent = new KeyEvent();

        Assert.Equal(default, keyEvent.Win32);
    }

    [Fact]
    public void Win32_CarriesEveryFieldRoundedTrip()
    {
        using var keyEvent = new KeyEvent();
        var win32 = new KeyEventWin32
        {
            VirtualKey = 0xBF,
            ScanCode = 0x2B,
            Extended = true,
            HasUnicodeChar = true,
            UnicodeChar = 0x1C,
        };

        keyEvent.Win32 = win32;

        Assert.Equal(win32, keyEvent.Win32);
    }

    [Fact]
    public void Win32_DefaultValueClearsWhatWasSet()
    {
        using var keyEvent = new KeyEvent();
        keyEvent.Win32 = new KeyEventWin32
        {
            VirtualKey = 0x41,
            ScanCode = 0x1E,
            HasUnicodeChar = true,
            UnicodeChar = (ushort)'a',
        };

        keyEvent.Win32 = default;

        Assert.Equal(default, keyEvent.Win32);
    }

    [Fact]
    public void Win32_CodesWindowsCannotReportAreRejected()
    {
        using var keyEvent = new KeyEvent();
        var accepted = new KeyEventWin32 { VirtualKey = 0x41, ScanCode = 0x1E };
        keyEvent.Win32 = accepted;

        Assert.Throws<GhosttyException>(() =>
            keyEvent.Win32 = new KeyEventWin32 { VirtualKey = 0x100, ScanCode = 0x1E });
        Assert.Throws<GhosttyException>(() =>
            keyEvent.Win32 = new KeyEventWin32 { VirtualKey = 0x41, ScanCode = 0x11E });

        Assert.Equal(accepted, keyEvent.Win32);
    }

    [Fact]
    public void Win32Input_WritesThePressRecord()
    {
        // Vector from upstream's win32 encoding tests: a key the encoder has no
        // code for (Key left at Unidentified) gets a record from the values
        // Windows reported, and its text goes in that record.
        using var encoder = new KeyEncoder();
        encoder.Win32Input = true;
        using var keyEvent = new KeyEvent
        {
            Text = "a",
            Win32 = new KeyEventWin32
            {
                VirtualKey = 0x41,
                ScanCode = 0x1E,
                HasUnicodeChar = true,
                UnicodeChar = (ushort)'a',
            },
        };

        Assert.Equal("\x1b[65;30;97;1;0;1_", Encoding.ASCII.GetString(encoder.Encode(keyEvent)));
    }

    [Fact]
    public void Win32Input_SplitsACharacterOutsideTheBmp()
    {
        // Vector from upstream's win32 encoding tests: one record carries one
        // UTF-16 code unit, so a character outside the BMP becomes two, taken
        // from the text because unicode_char holds only the high surrogate.
        using var encoder = new KeyEncoder();
        encoder.Win32Input = true;
        using var keyEvent = new KeyEvent
        {
            Text = "\U0001F600",
            Win32 = new KeyEventWin32
            {
                VirtualKey = 0x41,
                ScanCode = 0x1E,
                HasUnicodeChar = true,
                UnicodeChar = 0xD83D,
            },
        };

        Assert.Equal(
            "\x1b[65;30;55357;1;0;1_\x1b[65;30;56832;1;0;1_",
            Encoding.ASCII.GetString(encoder.Encode(keyEvent)));
    }

    [Fact]
    public void Win32Input_UsesTheLayoutAwareVirtualKey()
    {
        // German layout: Y is where a US keyboard has Z. A terminal that takes
        // the virtual key from the window message changes the record; without
        // it the encoder falls back to its US table.
        using var encoder = new KeyEncoder();
        encoder.Win32Input = true;
        using var withLayout = new KeyEvent
        {
            Key = (int)Ghostty.Vt.Enums.GhosttyKey.Y,
            Action = 1,
            Modifiers = 1 << 1, // GHOSTTY_MODS_CTRL
            Win32 = new KeyEventWin32 { VirtualKey = 0x5A },
        };

        Assert.Equal("\x1b[90;21;26;1;8;1_", Encoding.ASCII.GetString(encoder.Encode(withLayout)));

        using var fallbackEncoder = new KeyEncoder();
        fallbackEncoder.Win32Input = true;
        using var withoutLayout = new KeyEvent
        {
            Key = (int)Ghostty.Vt.Enums.GhosttyKey.Y,
            Action = 1,
            Modifiers = 1 << 1,
        };

        Assert.Equal("\x1b[89;21;25;1;8;1_", Encoding.ASCII.GetString(fallbackEncoder.Encode(withoutLayout)));
    }
}
