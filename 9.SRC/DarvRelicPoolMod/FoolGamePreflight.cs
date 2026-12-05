using System.Reflection;

namespace DarvRelicPoolMod;

/// <summary>
/// 愚者可选程序集加载前的游戏 API 预检。
/// 只使用反射和字符串，不静态引用愚者专属类型，因此主程序集仍可在 0.111.1 加载。
/// 预检通过只代表类型与签名存在；未来版本的语义变化仍需实机回归。
/// </summary>
internal static class FoolGamePreflight
{
    private static readonly string[] RequiredTypes =
    [
        "MegaCrit.Sts2.Core.Models.Powers.ImpaledPower",
        "MegaCrit.Sts2.Core.Entities.FoolArrows.ArrowSlot",
        "MegaCrit.Sts2.Core.Commands.MelodyCmd",
        "MegaCrit.Sts2.Core.Models.Cards.Sadness",
        "MegaCrit.Sts2.Core.Models.Cards.Joy",
        "MegaCrit.Sts2.Core.Models.Powers.AimPower",
        "MegaCrit.Sts2.Core.Models.Powers.StrengthPower",
        "MegaCrit.Sts2.Core.Models.Relics.ConductorsBaton",
        "MegaCrit.Sts2.Core.Models.Relics.Fertilizer",
        "MegaCrit.Sts2.Core.Models.Relics.Twine",
        "MegaCrit.Sts2.Core.Models.RelicModel",
        "MegaCrit.Sts2.Core.Models.CardModel",
        "MegaCrit.Sts2.Core.Models.ModelDb",
        "MegaCrit.Sts2.Core.Entities.Players.Player",
        "MegaCrit.Sts2.Core.Entities.Cards.CardPlay",
        "MegaCrit.Sts2.Core.Entities.Creatures.Creature",
        "MegaCrit.Sts2.Core.Entities.Relics.RelicRarity",
        "MegaCrit.Sts2.Core.Runs.RelicGrabBag",
        "MegaCrit.Sts2.Core.HoverTips.IHoverTip",
        "MegaCrit.Sts2.Core.HoverTips.HoverTipFactory",
        "MegaCrit.Sts2.Core.HoverTips.StaticHoverTip",
        "MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar",
        "MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVarSet",
        "MegaCrit.Sts2.Core.Localization.DynamicVars.BlockVar",
        "MegaCrit.Sts2.Core.Localization.DynamicVars.EnergyVar",
        "MegaCrit.Sts2.Core.Localization.DynamicVars.PowerVar`1",
        "MegaCrit.Sts2.Core.Commands.PowerCmd",
        "MegaCrit.Sts2.Core.Commands.CreatureCmd",
        "MegaCrit.Sts2.Core.Commands.PlayerCmd",
        "MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext",
        "MegaCrit.Sts2.Core.GameActions.Multiplayer.ThrowingPlayerChoiceContext",
        "MegaCrit.Sts2.Core.Rooms.CombatRoom",
        "MegaCrit.Sts2.Core.Combat.CombatManager",
        "MegaCrit.Sts2.Core.Combat.CombatSide",
        "MegaCrit.Sts2.Core.Combat.ICombatState",
        "MegaCrit.Sts2.Core.ValueProps.ValueProp",
        "MegaCrit.Sts2.Core.ValueProps.ValuePropExtensions",
        "MegaCrit.Sts2.Core.Logging.Log",
    ];

    private const BindingFlags AllMembers =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static bool Validate(Assembly gameAssembly, out string error)
    {
        var failures = new List<string>();
        var types = new Dictionary<string, Type>(StringComparer.Ordinal);

        foreach (var typeName in RequiredTypes)
        {
            try
            {
                var type = gameAssembly.GetType(typeName, throwOnError: false, ignoreCase: false);
                if (type == null)
                {
                    failures.Add($"missing type {typeName}");
                }
                else
                {
                    types[typeName] = type;
                }
            }
            catch (Exception e)
            {
                failures.Add($"type {typeName} failed: {e.GetType().Name}: {e.Message}");
            }
        }

        CheckMethods(types, failures);
        CheckProperties(types, failures);
        CheckEnumValues(types, failures);

        error = string.Join("; ", failures);
        return failures.Count == 0;
    }

    private static void CheckMethods(Dictionary<string, Type> types, List<string> failures)
    {
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Commands.MelodyCmd", "MelodiesThisTurn",
            isStatic: true, genericArity: 0, ["Player"], trailingOptionalTypeName: null, "Int32");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Commands.PlayerCmd", "GainEnergy",
            isStatic: true, genericArity: 0, ["Decimal", "Player"], trailingOptionalTypeName: null, "Task");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Commands.CreatureCmd", "GainBlock",
            isStatic: true, genericArity: 0, ["Creature", "BlockVar", "CardPlay"], trailingOptionalTypeName: "Boolean", "Task`1");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Commands.CreatureCmd", "GainBlock",
            isStatic: true, genericArity: 0, ["Creature", "Decimal", "ValueProp", "CardPlay"], trailingOptionalTypeName: "Boolean", "Task`1");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Commands.PowerCmd", "Apply",
            isStatic: true, genericArity: 1, ["PlayerChoiceContext", "Creature", "Decimal", "Creature", "CardModel"], trailingOptionalTypeName: "Boolean", null);
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Models.ModelDb", "Relic",
            isStatic: true, genericArity: 1, [], trailingOptionalTypeName: null, null);
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.HoverTips.HoverTipFactory", "Static",
            isStatic: true, genericArity: 0, ["StaticHoverTip", "DynamicVar[]"], trailingOptionalTypeName: null, "IHoverTip");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.HoverTips.HoverTipFactory", "ForEnergy",
            isStatic: true, genericArity: 0, ["RelicModel"], trailingOptionalTypeName: null, "IHoverTip");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.HoverTips.HoverTipFactory", "FromCard",
            isStatic: true, genericArity: 1, [], trailingOptionalTypeName: "Boolean", "IHoverTip");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.HoverTips.HoverTipFactory", "FromPower",
            isStatic: true, genericArity: 1, [], trailingOptionalTypeName: "Nullable`1", "IHoverTip");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.ValueProps.ValuePropExtensions", "IsPoweredAttack",
            isStatic: true, genericArity: 0, ["ValueProp"], trailingOptionalTypeName: null, "Boolean");
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Runs.RelicGrabBag", "Remove",
            isStatic: false, genericArity: 0, ["RelicModel"], trailingOptionalTypeName: null, null);
        RequireMethod(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "Flash",
            isStatic: false, genericArity: 0, [], trailingOptionalTypeName: null, null);
    }

    private static void CheckProperties(Dictionary<string, Type> types, List<string> failures)
    {
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Entities.Players.Player", "Relics", isStatic: false, "IReadOnlyList`1");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Entities.Players.Player", "Creature", isStatic: false, "Creature");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Entities.Players.Player", "RelicGrabBag", isStatic: false, "RelicGrabBag");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Combat.CombatManager", "Instance", isStatic: true, "CombatManager");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Combat.CombatManager", "IsInProgress", isStatic: false, "Boolean");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "Rarity", isStatic: false, "RelicRarity");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "ArrowHoverTip", isStatic: false, "IHoverTip");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "DynamicVars", isStatic: false, "DynamicVarSet");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "IconBaseName", isStatic: false, "String");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "PackedIconPath", isStatic: false, "String");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "PackedIconOutlinePath", isStatic: false, "String");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "BigIconPath", isStatic: false, "String");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Models.RelicModel", "ExtraHoverTips", isStatic: false, null);
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar", "BaseValue", isStatic: false, "Decimal");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Localization.DynamicVars.BlockVar", "Props", isStatic: false, "ValueProp");
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVarSet", "Strength", isStatic: false, null);
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVarSet", "Block", isStatic: false, null);
        RequireProperty(types, failures, "MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVarSet", "Energy", isStatic: false, null);

        if (types.TryGetValue("MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVarSet", out var dynamicVarSet)
            && !dynamicVarSet.GetProperties(AllMembers).Any(property =>
            {
                var indexParameters = property.GetIndexParameters();
                return indexParameters.Length == 1 && indexParameters[0].ParameterType == typeof(string);
            }))
        {
            failures.Add("missing string indexer MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVarSet");
        }
    }

    private static void CheckEnumValues(Dictionary<string, Type> types, List<string> failures)
    {
        if (!types.TryGetValue("MegaCrit.Sts2.Core.HoverTips.StaticHoverTip", out var staticHoverTip))
        {
            return;
        }

        var names = Enum.GetNames(staticHoverTip);
        foreach (var required in new[] { "Block", "WahMelody", "ChoMelody", "KiMelody" })
        {
            if (!names.Contains(required, StringComparer.Ordinal))
            {
                failures.Add($"missing enum value {staticHoverTip.FullName}.{required}");
            }
        }
    }

    private static void RequireMethod(
        Dictionary<string, Type> types,
        List<string> failures,
        string typeName,
        string methodName,
        bool isStatic,
        int genericArity,
        string[] parameterTypeNames,
        string? trailingOptionalTypeName,
        string? returnTypeName)
    {
        if (!types.TryGetValue(typeName, out var type))
        {
            return;
        }

        var expectedParameterCount = parameterTypeNames.Length + (trailingOptionalTypeName != null ? 1 : 0);
        var matches = type.GetMethods(AllMembers).Where(method =>
        {
            if (method.Name != methodName
                || method.IsStatic != isStatic
                || method.GetGenericArguments().Length != genericArity
                || method.GetParameters().Length != expectedParameterCount)
            {
                return false;
            }

            var parameters = method.GetParameters();
            for (var i = 0; i < parameterTypeNames.Length; i++)
            {
                if (!TypeNameMatches(parameters[i].ParameterType, parameterTypeNames[i]))
                {
                    return false;
                }
            }

            if (trailingOptionalTypeName != null)
            {
                var last = parameters[^1];
                if (!last.IsOptional || !TypeNameMatches(last.ParameterType, trailingOptionalTypeName))
                {
                    return false;
                }
            }

            return returnTypeName == null || TypeNameMatches(method.ReturnType, returnTypeName);
        }).ToArray();

        if (matches.Length == 0)
        {
            failures.Add($"missing method {typeName}.{methodName}({string.Join(", ", parameterTypeNames)})");
        }
    }

    private static void RequireProperty(
        Dictionary<string, Type> types,
        List<string> failures,
        string typeName,
        string propertyName,
        bool isStatic,
        string? propertyTypeName)
    {
        if (!types.TryGetValue(typeName, out var type))
        {
            return;
        }

        var property = type.GetProperties(AllMembers)
            .FirstOrDefault(candidate => candidate.Name == propertyName && IsStatic(candidate) == isStatic);
        if (property == null)
        {
            failures.Add($"missing property {typeName}.{propertyName}");
            return;
        }

        if (propertyTypeName != null && !TypeNameMatches(property.PropertyType, propertyTypeName))
        {
            failures.Add($"property {typeName}.{propertyName} has type {property.PropertyType.Name}, expected {propertyTypeName}");
        }
    }

    private static bool IsStatic(PropertyInfo property)
    {
        return property.GetMethod?.IsStatic ?? property.SetMethod?.IsStatic ?? false;
    }

    private static bool TypeNameMatches(Type type, string expected)
    {
        return string.Equals(type.Name, expected, StringComparison.Ordinal)
            || string.Equals(type.FullName, expected, StringComparison.Ordinal);
    }
}
