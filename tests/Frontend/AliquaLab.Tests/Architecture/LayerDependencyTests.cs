using System.Reflection;
using System.Reflection.Emit;

namespace AliquaLab.Tests.Architecture;

/// <summary>
/// Reglas de dependencia entre las capas (carpetas/namespaces) de AliquaLab. Revisa por reflexión las firmas, los
/// atributos y el IL de cada método (incluidas las clases generadas por el compilador). El namespace raíz
/// <c>AliquaLab</c> (Program) es la raíz de composición y queda fuera de las reglas. Las constantes no se detectan
/// porque el compilador las copia en el lugar de uso.
/// </summary>
[TestFixture]
public class LayerDependencyTests
{
    private const BindingFlags AllDeclared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly Assembly AppAssembly = typeof(AliquaLab.Application.DependencyInjection).Assembly;

    private static readonly Dictionary<short, OpCode> OpCodesByValue = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (OpCode)f.GetValue(null)!)
        .ToDictionary(o => o.Value);

    [Test]
    public void DomainShouldNotDependOnOtherLayersNorOnUiOrSql()
    {
        AssertNoDependencies(
            "AliquaLab.Domain",
            "AliquaLab.Application",
            "AliquaLab.Infrastructure",
            "AliquaLab.Presentation",
            "System.Windows.Forms",
            "Microsoft.Data.SqlClient",
            "System.Data.SqlClient",
            "Dapper");
    }

    [Test]
    public void ApplicationShouldNotDependOnInfrastructurePresentationUiOrSql()
    {
        AssertNoDependencies(
            "AliquaLab.Application",
            "AliquaLab.Infrastructure",
            "AliquaLab.Presentation",
            "System.Windows.Forms",
            "Dapper",
            "Microsoft.Data.SqlClient",
            "System.Data.SqlClient");
    }

    [Test]
    public void PresentationShouldNotDependOnInfrastructureOrSql()
    {
        AssertNoDependencies(
            "AliquaLab.Presentation",
            "AliquaLab.Infrastructure",
            "AliquaLab.Application.Common.Interfaces.IDbConnectionFactory",
            "System.Data",
            "Dapper",
            "Microsoft.Data.SqlClient");
    }

    /// <summary>Control del propio detector: Infrastructure sí usa Dapper y SqlClient dentro de sus métodos.</summary>
    [Test]
    public void ScannerShouldDetectDependenciesUsedInsideMethodBodies()
    {
        var dependencies = TypesIn("AliquaLab.Infrastructure")
            .SelectMany(ReferencedTypes)
            .Select(t => t.FullName ?? t.Name)
            .ToHashSet();

        Assert.Multiple(() =>
        {
            Assert.That(dependencies, Has.Some.StartsWith("Dapper."));
            Assert.That(dependencies, Has.Some.StartsWith("Microsoft.Data.SqlClient."));
        });
    }

    private static void AssertNoDependencies(string layer, params string[] forbidden)
    {
        var types = TypesIn(layer);
        Assert.That(types, Is.Not.Empty, $"No se encontraron tipos en {layer}.");

        var violations = types
            .SelectMany(type => ReferencedTypes(type)
                .Select(dependency => dependency.FullName ?? $"{dependency.Namespace}.{dependency.Name}")
                .Where(name => forbidden.Any(prefix => IsWithin(name, prefix)))
                .Select(name => $"{type.FullName} -> {name}"))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.That(violations, Is.Empty, $"{layer} rompe las reglas de dependencia:\n{string.Join('\n', violations)}");
    }

    private static List<Type> TypesIn(string layer)
    {
        return AppAssembly.GetTypes()
            .Where(t => t.Namespace is not null && IsWithin(t.Namespace, layer))
            .ToList();
    }

    private static bool IsWithin(string name, string prefix)
    {
        return name == prefix
            || name.StartsWith(prefix + ".", StringComparison.Ordinal)
            || name.StartsWith(prefix + "+", StringComparison.Ordinal);
    }

    /// <summary>Tipos que <paramref name="type"/> menciona, con genéricos, arreglos y referencias desarmados.</summary>
    private static IEnumerable<Type> ReferencedTypes(Type type)
    {
        return DirectReferences(type).SelectMany(Expand).Distinct();
    }

    private static IEnumerable<Type> Expand(Type type)
    {
        if (type.HasElementType)
        {
            return Expand(type.GetElementType()!);
        }

        if (type.IsGenericType && !type.IsGenericTypeDefinition)
        {
            return type.GetGenericArguments().SelectMany(Expand).Prepend(type.GetGenericTypeDefinition());
        }

        return type.IsGenericParameter ? [] : [type];
    }

    private static IEnumerable<Type> DirectReferences(Type type)
    {
        var references = new List<Type>();

        if (type.BaseType is not null)
        {
            references.Add(type.BaseType);
        }

        references.AddRange(type.GetInterfaces());
        references.AddRange(type.CustomAttributes.Select(a => a.AttributeType));
        references.AddRange(type.GetFields(AllDeclared).Select(f => f.FieldType));
        references.AddRange(type.GetProperties(AllDeclared).Select(p => p.PropertyType));

        var methods = type.GetMethods(AllDeclared).Cast<MethodBase>().Concat(type.GetConstructors(AllDeclared));

        foreach (var method in methods)
        {
            references.AddRange(method.CustomAttributes.Select(a => a.AttributeType));
            references.AddRange(method.GetParameters().Select(p => p.ParameterType));

            if (method is MethodInfo info)
            {
                references.Add(info.ReturnType);
            }

            var body = method.GetMethodBody();

            if (body is null)
            {
                continue;
            }

            references.AddRange(body.LocalVariables.Select(v => v.LocalType));
            references.AddRange(body.ExceptionHandlingClauses
                .Where(c => c.Flags == ExceptionHandlingClauseOptions.Clause && c.CatchType is not null)
                .Select(c => c.CatchType!));
            references.AddRange(ReferencesInIl(method, body.GetILAsByteArray()!));
        }

        return references;
    }

    private static IEnumerable<Type> ReferencesInIl(MethodBase method, byte[] il)
    {
        var typeArguments = method.DeclaringType!.IsGenericType ? method.DeclaringType.GetGenericArguments() : null;
        var methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : null;
        var position = 0;

        while (position < il.Length)
        {
            short value = il[position++];

            if (value == 0xFE)
            {
                value = unchecked((short)(0xFE00 | il[position++]));
            }

            var opCode = OpCodesByValue[value];

            if (opCode.OperandType is OperandType.InlineMethod or OperandType.InlineField
                or OperandType.InlineType or OperandType.InlineTok)
            {
                var member = method.Module.ResolveMember(BitConverter.ToInt32(il, position), typeArguments, methodArguments)!;

                if (member is Type referencedType)
                {
                    yield return referencedType;
                }
                else
                {
                    if (member.DeclaringType is not null)
                    {
                        yield return member.DeclaringType;
                    }

                    if (member is MethodInfo { IsGenericMethod: true } generic)
                    {
                        foreach (var argument in generic.GetGenericArguments())
                        {
                            yield return argument;
                        }
                    }
                }
            }

            position += opCode.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + (4 * BitConverter.ToInt32(il, position)),
                _ => 4,
            };
        }
    }
}
