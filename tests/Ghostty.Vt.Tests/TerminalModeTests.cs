using Xunit;

namespace Ghostty.Vt.Tests;

public class TerminalModeTests
{
    [Fact]
    public void ModeGet_AutoWrap_DefaultTrue()
    {
        using var term = new Terminal(80, 24);
        Assert.True(term.ModeGet(TerminalMode.AutoWrap));
    }

    [Fact]
    public void ModeGet_BracketedPaste_DefaultFalse()
    {
        using var term = new Terminal(80, 24);
        Assert.False(term.ModeGet(TerminalMode.BracketedPaste));
    }

    [Fact]
    public void ModeSet_ToggleBracketedPaste()
    {
        using var term = new Terminal(80, 24);
        term.ModeSet(TerminalMode.BracketedPaste, true);
        Assert.True(term.ModeGet(TerminalMode.BracketedPaste));

        term.ModeSet(TerminalMode.BracketedPaste, false);
        Assert.False(term.ModeGet(TerminalMode.BracketedPaste));
    }

    // The binding used to discard ghostty_terminal_get/set's result code, so a
    // mode it did not recognise read back as `false` and a set silently did
    // nothing. That is how TerminalMode.KittyKeyboard -- a value naming no mode
    // that has ever existed -- survived in the enum. Both accessors now raise,
    // and these two are what stop that check being deleted without noticing:
    // remove either ThrowIfFailure and exactly one of these goes red.
    [Fact]
    public void ModeGet_UnrecognisedMode_Throws()
    {
        using var term = new Terminal(80, 24);
        Assert.Throws<GhosttyException>(() => term.ModeGet((TerminalMode)9999));
    }

    [Fact]
    public void ModeSet_UnrecognisedMode_Throws()
    {
        using var term = new Terminal(80, 24);
        Assert.Throws<GhosttyException>(() => term.ModeSet((TerminalMode)9999, true));
    }

    // DEC private mode 9001 entered the upstream mode table at 57f843b3, so
    // the native side accepts it from that commit on. This is the tripwire for
    // a mixed build: a native library from before that commit answers
    // GHOSTTY_INVALID_VALUE, and both accessors raise here instead of letting
    // the enum name a mode the shipped library does not know.
    [Fact]
    public void ModeSet_ToggleWin32Input()
    {
        using var term = new Terminal(80, 24);
        Assert.False(term.ModeGet(TerminalMode.Win32Input));

        term.ModeSet(TerminalMode.Win32Input, true);
        Assert.True(term.ModeGet(TerminalMode.Win32Input));

        term.ModeSet(TerminalMode.Win32Input, false);
        Assert.False(term.ModeGet(TerminalMode.Win32Input));
    }

    // Transcribed from the GHOSTTY_MODE_* macros in include/ghostty/vt/modes.h
    // at the pin. The count is the guard: upstream adding a mode to that
    // header regenerates GHOSTTY_MODE_* without touching this curated enum,
    // and a member that is missing here can only be reached by a cast.
    [Fact]
    public void Members_MatchTheUpstreamModeMacros()
    {
        Assert.Equal(44, Enum.GetValues<TerminalMode>().Length);
        Assert.Equal(9001, (int)TerminalMode.Win32Input);
    }
}
