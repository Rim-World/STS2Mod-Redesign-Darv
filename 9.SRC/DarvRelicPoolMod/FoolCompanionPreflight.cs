using System.Reflection;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DarvRelicPoolMod;

/// <summary>
/// 愚者可选程序集加载后的预检：类型可加载、集成接口、遗物注册特性和覆写签名。
/// 只有全部通过，主程序集才会把可选程序集交给 RitsuLib 自动注册。
/// </summary>
internal static class FoolCompanionPreflight
{
    private const string IntegrationTypeName = "DarvRelicPoolMod.Fool.FoolIntegration";

    private static readonly string[] CommonMethodOverrides = ["AfterObtained"];
    private static readonly string[] CommonPropertyOverrides =
    [
        "IconBaseName",
        "PackedIconPath",
        "PackedIconOutlinePath",
        "BigIconPath",
        "Rarity",
        "ExtraHoverTips",
    ];

    private static readonly RelicExpectation[] RelicExpectations =
    [
        new(
            "DarvRelicPoolMod.Relics.AncientConductorsBaton",
            ["AfterCardPlayed", "BeforeSideTurnStart", "AfterCombatEnd", "ModifyDamageMultiplicative"],
            []),
        new(
            "DarvRelicPoolMod.Relics.AncientFertilizer",
            ["AfterCardGeneratedForCombat", "BeforeCombatStart", "AfterCombatEnd"],
            ["CanonicalVars"]),
        new(
            "DarvRelicPoolMod.Relics.AncientTwine",
            ["AfterArrowDislodged"],
            ["CanonicalVars"]),
    ];

    private const BindingFlags DeclaredMembers =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    public static bool Validate(Assembly companion, out string error)
    {
        var failures = new List<string>();
        Type[] types;
        try
        {
            types = companion.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            var loaderErrors = string.Join(
                " | ",
                e.LoaderExceptions.Where(static exception => exception != null).Select(static exception => exception!.Message));
            error = $"optional assembly type load failed: {loaderErrors}";
            return false;
        }
        catch (Exception e)
        {
            error = $"optional assembly type scan failed: {e.GetType().Name}: {e.Message}";
            return false;
        }

        var typesByName = types
            .Where(static type => type.FullName != null)
            .ToDictionary(static type => type.FullName!, StringComparer.Ordinal);

        if (!typesByName.TryGetValue(IntegrationTypeName, out var integrationType))
        {
            failures.Add($"missing integration type {IntegrationTypeName}");
        }
        else
        {
            if (!typeof(IFoolIntegration).IsAssignableFrom(integrationType))
            {
                failures.Add($"{IntegrationTypeName} does not implement {nameof(IFoolIntegration)}");
            }

            if (integrationType.IsAbstract
                || integrationType.GetConstructor(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    binder: null,
                    types: Type.EmptyTypes,
                    modifiers: null) == null)
            {
                failures.Add($"{IntegrationTypeName} has no usable parameterless constructor");
            }
        }

        foreach (var expectation in RelicExpectations)
        {
            if (!typesByName.TryGetValue(expectation.TypeName, out var relicType))
            {
                failures.Add($"missing relic type {expectation.TypeName}");
                continue;
            }

            if (relicType.IsAbstract || !typeof(RelicModel).IsAssignableFrom(relicType))
            {
                failures.Add($"{expectation.TypeName} is not a concrete RelicModel");
                continue;
            }

            if (relicType.GetConstructor(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    binder: null,
                    types: Type.EmptyTypes,
                    modifiers: null) == null)
            {
                failures.Add($"{expectation.TypeName} has no parameterless constructor");
            }

            var registerAttribute = relicType.GetCustomAttribute<RegisterRelicAttribute>(inherit: false);
            if (registerAttribute == null)
            {
                failures.Add($"{expectation.TypeName} has no RegisterRelicAttribute");
            }
            else if (registerAttribute.PoolType != typeof(DarvModRelicPool))
            {
                failures.Add(
                    $"{expectation.TypeName} registers into {registerAttribute.PoolType.FullName}, expected {typeof(DarvModRelicPool).FullName}");
            }

            RequireOverrides(
                relicType,
                [.. CommonMethodOverrides, .. expectation.MethodOverrides],
                [.. CommonPropertyOverrides, .. expectation.PropertyOverrides],
                failures);
        }

        error = string.Join("; ", failures);
        return failures.Count == 0;
    }

    private static void RequireOverrides(
        Type relicType,
        IReadOnlyList<string> methodNames,
        IReadOnlyList<string> propertyNames,
        List<string> failures)
    {
        var methods = relicType.GetMethods(DeclaredMembers);
        foreach (var methodName in methodNames)
        {
            var matches = methods.Where(method => method.Name == methodName).ToArray();
            if (matches.Length == 0)
            {
                failures.Add($"missing override {relicType.Name}.{methodName}");
                continue;
            }

            if (!matches.Any(method => method.GetBaseDefinition() != method))
            {
                failures.Add($"{relicType.Name}.{methodName} no longer overrides a base method");
            }
        }

        var properties = relicType.GetProperties(DeclaredMembers);
        foreach (var propertyName in propertyNames)
        {
            var property = properties.FirstOrDefault(candidate => candidate.Name == propertyName);
            if (property == null)
            {
                failures.Add($"missing override {relicType.Name}.{propertyName}");
                continue;
            }

            var getter = property.GetGetMethod(nonPublic: true);
            if (getter == null || getter.GetBaseDefinition() == getter)
            {
                failures.Add($"{relicType.Name}.{propertyName} no longer overrides a base property");
            }
        }
    }

    private sealed record RelicExpectation(
        string TypeName,
        string[] MethodOverrides,
        string[] PropertyOverrides);
}
