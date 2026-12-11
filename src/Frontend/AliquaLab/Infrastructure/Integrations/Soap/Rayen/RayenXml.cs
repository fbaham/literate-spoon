using System.Collections;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;

namespace AliquaLab.Infrastructure.Integrations.Soap.Rayen;

/// <summary>
/// Convierte los DTOs de Rayen a XML y viceversa, como los proxies legacy: el nombre del elemento es el de la propiedad,
/// los elementos de una lista se llaman como su clase y los nulos viajan con <c>xsi:nil</c>.
/// </summary>
internal static class RayenXml
{
    private static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly XNamespace Arrays = "http://schemas.microsoft.com/2003/10/Serialization/Arrays";

    /// <param name="omit">Propiedad que el contrato del destino no tiene, o null.</param>
    public static XElement Write(string name, object value, XNamespace data, string? omit)
    {
        var element = new XElement(name);
        WriteMembers(element, value, data, omit);
        return element;
    }

    /// <summary>Lanza <see cref="FormatException"/> u <see cref="OverflowException"/> si un valor no es válido.</summary>
    public static T Read<T>(XElement element, XNamespace data)
        where T : class, new() => (T)Read(typeof(T), element, data);

    private static void WriteMembers(XElement parent, object value, XNamespace data, string? omit)
    {
        foreach (var property in Properties(value.GetType()))
        {
            var member = property.GetValue(value);

            // Un bool opcional sin valor no se envía (los "Specified" del proxy).
            if (property.Name == omit || (member is null && property.PropertyType == typeof(bool?)))
            {
                continue;
            }

            var child = new XElement(data + property.Name);
            switch (member)
            {
                case null:
                    child.Add(new XAttribute(Xsi + "nil", true));
                    break;
                case string text:
                    child.Value = text;
                    break;
                case int number:
                    child.Value = XmlConvert.ToString(number);
                    break;
                case bool flag:
                    child.Value = XmlConvert.ToString(flag);
                    break;
                case IEnumerable<string> texts:
                    child.Add(texts.Select(t => new XElement(Arrays + "string", t)));
                    break;
                case IEnumerable items:
                    foreach (var item in items)
                    {
                        var entry = new XElement(data + item.GetType().Name);
                        WriteMembers(entry, item, data, omit);
                        child.Add(entry);
                    }

                    break;
                default:
                    WriteMembers(child, member, data, omit);
                    break;
            }

            parent.Add(child);
        }
    }

    private static object Read(Type type, XElement element, XNamespace data)
    {
        var instance = Activator.CreateInstance(type)!;

        foreach (var property in Properties(type))
        {
            var child = element.Element(data + property.Name);
            if (child is not null && (bool?)child.Attribute(Xsi + "nil") == true)
            {
                child = null;
            }

            var target = property.PropertyType;
            if (target.IsGenericType && target.GetGenericTypeDefinition() == typeof(IReadOnlyList<>))
            {
                property.SetValue(instance, ReadList(target.GetGenericArguments()[0], child, data));
            }
            else if (child is not null)
            {
                object value =
                    target == typeof(string) ? child.Value
                    : target == typeof(int) ? XmlConvert.ToInt32(child.Value)
                    : target == typeof(bool?) ? XmlConvert.ToBoolean(child.Value)
                    : Read(target, child, data);
                property.SetValue(instance, value);
            }
        }

        return instance;
    }

    private static Array ReadList(Type itemType, XElement? list, XNamespace data)
    {
        var name = itemType == typeof(int) ? Arrays + "int" : data + itemType.Name;
        var elements = list?.Elements(name).ToList() ?? [];
        var result = Array.CreateInstance(itemType, elements.Count);

        for (var i = 0; i < elements.Count; i++)
        {
            object item = itemType == typeof(int)
                ? XmlConvert.ToInt32(elements[i].Value)
                : Read(itemType, elements[i], data);
            result.SetValue(item, i);
        }

        return result;
    }

    private static PropertyInfo[] Properties(Type type) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
}
