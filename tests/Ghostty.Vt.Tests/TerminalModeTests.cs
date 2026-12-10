using System.Reflection;
using Ghostty.Vt.Raw;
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

    // The curated enum and the generated raw layer carry the same set of packed
    // mode values. Comparing those sets is the guard: a count alone catches
    // neither drift that matters. A mode upstream adds lands in the raw layer
    // without changing the curated count, and a changed ANSI flag changes a
    // packed value without changing the count either. Names are not compared:
    // the curated names are deliberately friendlier than the macro names.
    [Fact]
    public void Members_MatchTheGeneratedModeConstants()
    {
        var fields = typeof(GhosttyVtNative)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.Name.StartsWith("GHOSTTY_MODE_", StringComparison.Ordinal))
            .ToArray();

        Assert.NotEmpty(fields);
        // Fail closed on shape: a mode the generator emits as anything but a
        // ushort would otherwise drop out of the comparison silently.
        Assert.All(fields, field => Assert.Equal(typeof(ushort), field.FieldType));

        var generated = fields
            .Select(field => (ushort)field.GetValue(null)!)
            .OrderBy(value => value)
            .ToArray();

        var curated = Enum.GetValues<TerminalMode>()
            .Select(mode => (ushort)mode)
            .OrderBy(value => value)
            .ToArray();

        Assert.Equal(generated, curated);
    }
}
