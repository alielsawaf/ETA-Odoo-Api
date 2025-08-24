using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Global.Helper
{

    public static class EnumExtensions
    {
        public static T GetEnumValueFromDescription<T>(this string description) where T : Enum
        {
            var type = typeof(T);
            if (!type.IsEnum)
            {
                throw new ArgumentException($"{nameof(T)} is not an enum type");
            }

            foreach (var field in typeof(T).GetFields())
            {
                if (Attribute.GetCustomAttribute(field,
                typeof(Description)) is Description attribute)
                {
                    if (attribute.Name == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }

            throw new ArgumentException("Not found.", nameof(description));
        }
    }

}
