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
/// <remarks>
/// The comparisons are over the set of values, not names. Curated names are
/// deliberately friendlier than the generated ones (<c>AutoWrap</c> against
/// <c>GHOSTTY_MODE_WRAPAROUND</c>), so a rename upstream with the value held
/// constant is invisible here by design. What is guaranteed is that the
/// curated enum carries exactly the generated values and the same underlying
/// type, so an added, removed or retyped member fails.
/// </remarks>
public class CuratedEnumParityTests
{
    private const string GeneratedNamespace = "Ghostty.Vt.Raw";

    [Fact]
    public void TerminalDataValues_MatchTheGeneratedConstants()
    {
        var generated = GeneratedValues<GhosttyTerminalData>("MAX_VALUE");

        var curated = Enum.GetValues<TerminalData>()
            .Select(value => (uint)value)
            .OrderBy(value => value)
            .ToArray();

        Assert.NotEmpty(generated);
        Assert.Equal(typeof(uint), Enum.GetUnderlyingType(typeof(GhosttyTerminalData)));
        Assert.Equal(generated, curated);
    }

    [Fact]
    public void TerminalOptionValues_MatchTheGeneratedConstants()
    {
        var generated = GeneratedValues<GhosttyTerminalOption>("MAX_VALUE");

        var curated = Enum.GetValues<TerminalOption>()
            .Select(value => (uint)value)
            .OrderBy(value => value)
            .ToArray();

        Assert.NotEmpty(generated);
        Assert.Equal(typeof(uint), Enum.GetUnderlyingType(typeof(GhosttyTerminalOption)));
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
    /// There is nothing to compare today, so this asserts the premise instead.
    /// A curated enum is treated as an option mirror when its value set equals
    /// the generated enum's or its name mentions <c>EncoderOption</c>; a public
    /// member is treated as an option surface when it takes, returns or exposes
    /// the generated enum or one of those mirrors, including through arrays,
    /// by-ref parameters, generics and delegates. Adding either has to come
    /// with a parity check like the two above.
    /// <para>
    /// Two shapes are out of reach and are not claimed: an <c>int</c>-typed
    /// setter, which reflection cannot tell apart from an ordinary numeric
    /// parameter, and a partial copy of the enum spelled without the word
    /// <c>EncoderOption</c> (for example <c>EncoderOpts</c>), which no value
    /// comparison can single out from an ordinary small enum.
    /// </para>
    /// </remarks>
    [Fact]
    public void EncoderOptions_HaveNoCuratedSurface()
    {
        var curated = CuratedTypes();
        var generatedValues = Values<GhosttyKeyEncoderOption>();

        // A curated enum is an option mirror if its value set matches the
        // generated enum exactly, or if its name says what it is. The name arm
        // catches a partial copy, which no value comparison can distinguish
        // from an ordinary small enum.
        var mirrors = curated
            .Where(type => type.IsEnum)
            .Where(type => type.Name.Contains("EncoderOption", StringComparison.Ordinal)
                           || Values(type).SequenceEqual(generatedValues))
            .ToArray();
        Assert.Empty(mirrors.Select(type => type.FullName));

        var exposed = curated
            .SelectMany(type => type
                .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(member => MentionsOption(member, mirrors))
                .Select(member => $"{type.FullName}.{member.Name}"))
            .ToArray();
        Assert.Empty(exposed);
    }

    private static Type[] CuratedTypes() =>
        typeof(Terminal).Assembly.GetExportedTypes()
            .Where(type => type.Namespace?.StartsWith(GeneratedNamespace, StringComparison.Ordinal) != true)
            .ToArray();

    private static uint[] Values<TEnum>()
        where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>()
            .Select(value => Convert.ToUInt32(value))
            .OrderBy(value => value)
            .ToArray();

    private static uint[] Values(Type enumType) =>
        Enum.GetValues(enumType)
            .Cast<object>()
            .Select(value => Convert.ToUInt32(value))
            .OrderBy(value => value)
            .ToArray();

    private static bool MentionsOption(MemberInfo member, Type[] mirrors)
    {
        bool IsOption(Type type) => ExposesOption(type, mirrors);

        return member switch
        {
            MethodInfo method =>
                IsOption(method.ReturnType)
                || method.GetParameters().Any(parameter => IsOption(parameter.ParameterType)),
            ConstructorInfo constructor =>
                constructor.GetParameters().Any(parameter => IsOption(parameter.ParameterType)),
            PropertyInfo property => IsOption(property.PropertyType),
            FieldInfo field => IsOption(field.FieldType),
            EventInfo @event => @event.EventHandlerType is { } handler && IsOption(handler),
            _ => false,
        };
    }

    /// <summary>
    /// Whether a type carries the generated option enum or one of its mirrors,
    /// looking through the shapes a member can wrap it in: arrays, by-ref
    /// parameters, <see cref="Nullable{T}"/>, generic arguments (delegates,
    /// <c>Action&lt;T&gt;</c>, collections) and a delegate's own signature.
    /// </summary>
    private static bool ExposesOption(Type type, Type[] mirrors)
    {
        if (type.IsByRef || type.IsPointer)
        {
            return type.GetElementType() is { } element && ExposesOption(element, mirrors);
        }

        if (type.IsArray)
        {
            return type.GetElementType() is { } element && ExposesOption(element, mirrors);
        }

        if (Nullable.GetUnderlyingType(type) is { } underlying)
        {
            return ExposesOption(underlying, mirrors);
        }

        if (type == typeof(GhosttyKeyEncoderOption) || mirrors.Contains(type))
        {
            return true;
        }

        if (type.IsGenericType && type.GetGenericArguments().Any(argument => ExposesOption(argument, mirrors)))
        {
            return true;
        }

        // A hand-written delegate type names its parameters in Invoke, not in
        // its generic arguments.
        if (typeof(Delegate).IsAssignableFrom(type) && type.GetMethod("Invoke") is { } invoke)
        {
            return ExposesOption(invoke.ReturnType, mirrors)
                || invoke.GetParameters().Any(parameter => ExposesOption(parameter.ParameterType, mirrors));
        }

        return false;
    }

    /// <summary>
    /// The generated values with the sentinel members a curated enum
    /// deliberately omits removed. Members are matched by name: a generated
    /// enum carries a <c>MAX_VALUE</c> member that no curated enum publishes,
    /// and skipping by value would also hide a real member that happened to
    /// share that value.
    /// </summary>
    private static uint[] GeneratedValues<TEnum>(string omittedNameSuffix)
        where TEnum : struct, Enum
    {
        var names = Enum.GetNames<TEnum>();
        var values = Enum.GetValues<TEnum>();

        return names
            .Select((name, index) => (name, value: Convert.ToUInt32(values.GetValue(index)!)))
            .Where(entry => !entry.name.EndsWith(omittedNameSuffix, StringComparison.Ordinal))
            .Select(entry => entry.value)
            .OrderBy(value => value)
            .ToArray();
    }
}
