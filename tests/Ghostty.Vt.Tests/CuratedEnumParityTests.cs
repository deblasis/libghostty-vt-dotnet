using System.Reflection;
using Ghostty.Vt.Raw;
using Xunit;

namespace Ghostty.Vt.Tests;

/// <summary>
/// The curated enums that mirror a generated one are transcribed by hand, so
/// they drift silently when upstream adds a member or changes a value. These
/// checks compare them against the generated enum rather than a literal count:
/// a count stays correct while a member is missing, and a member whose value
/// changes keeps the count too.
/// </summary>
public class CuratedEnumParityTests
{
    [Fact]
    public void TerminalDataValues_MatchTheGeneratedConstants()
    {
        var generated = GeneratedValues<GhosttyTerminalData>(
            GhosttyTerminalData.GHOSTTY_TERMINAL_DATA_MAX_VALUE);

        var curated = Enum.GetValues<TerminalData>()
            .Select(value => (uint)value)
            .OrderBy(value => value)
            .ToArray();

        Assert.NotEmpty(generated);
        Assert.Equal(generated, curated);
    }

    [Fact]
    public void TerminalOptionValues_MatchTheGeneratedConstants()
    {
        var generated = GeneratedValues<GhosttyTerminalOption>(
            GhosttyTerminalOption.GHOSTTY_TERMINAL_OPT_MAX_VALUE);

        var curated = Enum.GetValues<TerminalOption>()
            .Select(value => (uint)value)
            .OrderBy(value => value)
            .ToArray();

        Assert.NotEmpty(generated);
        Assert.Equal(generated, curated);
    }

    /// <summary>
    /// Encoder options are raw only. <see cref="KeyEncoder"/> exposes
    /// <see cref="KeyEncoder.ConfigureFromTerminal"/> and nothing that takes an
    /// option, so a caller that needs one reaches
    /// <c>Ghostty.Vt.Raw.GhosttyKeyEncoderOption</c>, which is generated and
    /// therefore cannot drift from the header.
    /// </summary>
    /// <remarks>
    /// There is nothing to compare today, so this asserts the premise instead:
    /// adding a curated option enum or an option-taking method has to come with
    /// a parity check like the two above, rather than silently reintroducing a
    /// hand-maintained mirror.
    /// </remarks>
    [Fact]
    public void EncoderOptions_HaveNoCuratedSurface()
    {
        Assert.Null(typeof(Terminal).Assembly.GetType(
            "Ghostty.Vt.Enums.KeyEncoderOption",
            throwOnError: false));

        var optionAware = typeof(KeyEncoder)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Where(method => method.GetParameters()
                .Any(parameter => parameter.ParameterType == typeof(GhosttyKeyEncoderOption)))
            .Select(method => method.Name)
            .ToArray();

        Assert.Empty(optionAware);
    }

    /// <summary>
    /// The generated values with the members a curated enum deliberately omits
    /// removed. A generated enum carries a <c>MAX_VALUE</c> sentinel that no
    /// curated enum publishes.
    /// </summary>
    private static uint[] GeneratedValues<TEnum>(params TEnum[] omitted)
        where TEnum : struct, Enum
    {
        var skip = omitted.Select(value => Convert.ToUInt32(value)).ToHashSet();

        return Enum.GetValues<TEnum>()
            .Select(value => Convert.ToUInt32(value))
            .Where(value => !skip.Contains(value))
            .OrderBy(value => value)
            .ToArray();
    }
}
