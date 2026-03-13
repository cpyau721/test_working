using System.ComponentModel;
using System.Reflection;

namespace IMAS.API.Shared.Extensions
{
    public static class EnumStringExtensions
    {
        /// <summary>
        /// Gets the Description attribute value of an enum value, or the enum name if no Description is found.
        /// </summary>
        /// <param name="value">The enum value</param>
        /// <returns>Description attribute text or enum name</returns>
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        /// <summary>
        /// Gets the enum value from a description string
        /// </summary>
        /// <typeparam name="T">Enum type</typeparam>
        /// <param name="description">Description text</param>
        /// <returns>Enum value</returns>
        public static T GetEnumFromDescription<T>(this string description) where T : Enum
        {
            foreach (var field in typeof(T).GetFields())
            {
                if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute))
                    is DescriptionAttribute attribute)
                {
                    if (attribute.Description == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }
            throw new ArgumentException($"No enum value with description '{description}' found in {typeof(T).Name}");
        }

        /// <summary>
        /// Tries to get the enum value from a description string
        /// </summary>
        /// <typeparam name="T">Enum type</typeparam>
        /// <param name="description">Description text</param>
        /// <param name="result">Output enum value</param>
        /// <returns>True if found, false otherwise</returns>
        public static bool TryGetEnumFromDescription<T>(this string description, out T result) where T : Enum
        {
            result = default;

            foreach (var field in typeof(T).GetFields())
            {
                if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute))
                    is DescriptionAttribute attribute)
                {
                    if (attribute.Description == description)
                    {
                        result = (T)field.GetValue(null);
                        return true;
                    }
                }
                else
                {
                    if (field.Name == description)
                    {
                        result = (T)field.GetValue(null);
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Gets all enum values with their descriptions as a dictionary
        /// </summary>
        /// <typeparam name="T">Enum type</typeparam>
        /// <returns>Dictionary of enum values and descriptions</returns>
        public static Dictionary<T, string> GetEnumDescriptions<T>() where T : Enum
        {
            var dict = new Dictionary<T, string>();
            foreach (T value in Enum.GetValues(typeof(T)))
            {
                dict.Add(value, value.GetDescription());
            }
            return dict;
        }
    }

}
