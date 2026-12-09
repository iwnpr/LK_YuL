using System;
using System.Linq;
using System.Xml.Serialization;

public static class EnumHelper
{
    public static string GetXmlEnumAttribute<TEnum>(this TEnum value) where TEnum : struct, IConvertible
    {
        var enumType = typeof(TEnum);
        if (!enumType.IsEnum) return null;//or string.Empty, or throw exception

        var member = enumType.GetMember(value.ToString()).FirstOrDefault();
        if (member == null) return null;//or string.Empty, or throw exception

        var attribute = member.GetCustomAttributes(false).OfType<XmlEnumAttribute>().FirstOrDefault();
        if (attribute == null) return null;//or string.Empty, or throw exception
        return attribute.Name;
    }

    public static TEnum GetCode<TEnum>(string value) where TEnum : struct, IConvertible
    {
        foreach (object o in System.Enum.GetValues(typeof(TEnum)))
        {
            TEnum enumValue = (TEnum)o;
            if (enumValue.GetXmlEnumAttribute().Equals(value, StringComparison.OrdinalIgnoreCase))
            {
                return (TEnum)o;
            }
        }
        throw new ArgumentException("No XmlEnumAttribute code exists for type " + typeof(TEnum).ToString() + " corresponding to value of " + value);
    }
}
