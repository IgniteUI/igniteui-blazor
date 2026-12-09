using System.Data;
using System.Reflection;
using IgniteUI.Blazor.Controls;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Lite.TestBed.Components.Common
{
    public static class ReflectionUtils
    {
        // Exluded props as per the component config
        public static List<string> excludedProps = new List<string>() { };
        //properties that depend on other properties to be set, as per the component config
        public static List<string> dependantProps = new List<string>() { };
        //methods that depend on other properties to be set, as per the component config
        public static List<string> dependantMethods = new List<string>() { };
        // Exluded events as per the component config
        public static List<string> excludedEvents = new List<string>() { };
        // Props whose initial value is allowed to differ from the client component's, as per the component config
        public static List<string> excludedDefaultProps = new List<string>() { };

        // gets the full list of valid properties for type
        public static List<PropertyInfo> GetValidProps(Type type)
        {
            List<string> basePropNames = (typeof(IgbComponentBase)).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(x => x.Name).ToList();
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            // exclude readonly, broken component specific props, dependant props, props from the base renderer, templates and events
            .Where(x => x.CanWrite && !excludedProps.Contains(x.Name) && !dependantProps.Contains(x.Name) && !basePropNames.Contains(x.Name) && !x.Name.EndsWith("Script") &&
            !IsEventCallback(x) && !IsRenderFragment(x)).ToList();
            return props;
        }

        public static List<MethodInfo> GetValidMethods(Type componentType)
        {
            var baseRendererMethodNames = new HashSet<string>();
            if (componentType.IsAssignableTo(typeof(IgbComponentBase)))
            {
                baseRendererMethodNames = [.. typeof(IgbComponentBase)
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Where(m => !m.IsSpecialName)
                    .Select(m => m.Name)];
            }

            MethodInfo[] methodInfos = componentType.GetMethods(BindingFlags.Public | BindingFlags.Instance).Where(m => !m.IsSpecialName).ToArray();
            var validMethods = methodInfos
            // only async in this env.
            .Where(x => x.Name.EndsWith("Async"))
            // exclude methods coming from IgbComponentBase.
            .Where(x => !baseRendererMethodNames.Contains(x.Name))
            // this is not user settable but exist in all classes.
            .Where(x => x.Name != "SetParametersAsync")
            // exclude methods that are just wrappers to get existing props values. They don't actually match with existing client methods. They follow the naming Get{PropName}Async.
            .Where(x => !(x.Name.StartsWith("Get") && x.Name.EndsWith("Async")))
            //exclude methods that depend on some condition, based on component specific configuration.
            .Where(x => !ReflectionUtils.dependantMethods.Contains(x.Name));
            return validMethods.ToList();
        }

        public static string GetActualPropertyName(PropertyInfo propertyInfo)
        {
            var customNameAttr = propertyInfo.GetCustomAttributes(true).FirstOrDefault(x => x.GetType().Name == "WCWidgetMemberNameAttribute");
            // extract actual name from attribute
            var actualName = customNameAttr != null ? (((WCWidgetMemberNameAttribute)customNameAttr).Name) : propertyInfo.Name;
            var clientPropName = ReflectionUtils.Camelize(actualName);
            return clientPropName;
        }

        public static Type? GetComponentByType(string type)
        {
            var asm = Assembly.Load("IgniteUI.Blazor.Lite");
            var classes = asm.GetTypes().Where(p =>
                 p.Namespace == "IgniteUI.Blazor.Controls" &&
                  p.Name.StartsWith("Igb") &&
                  p.IsSubclassOf(typeof(IgbComponentBase))
            ).ToList();

            // The names come from TestUtil.GetComponentsForTesting and already carry the
            // Igb prefix, matching the componentsConfig.json keys.
            var match = classes.Find(x =>
            {
                var name = x.IsGenericType ? x.Name[..x.Name.IndexOf('`')] : x.Name;
                return name == type;
            });
            if (match is not null && match.IsGenericTypeDefinition)
            {
                var typeArgs = match.GetGenericArguments();
                var valueType = type switch
                {
                    "IgbCalendar" or "IgbDatePicker" or "IgbDateRangePicker" or "IgbDateTimeInput" => typeof(DateTime),
                    "IgbSlider" or "IgbRating" => typeof(double),
                    // Nullable: the thumbs are unset until given a value.
                    "IgbRangeSlider" => typeof(double?),
                    "IgbColorPicker" or "IgbRadioGroup" or "IgbRadio" or "IgbSelect" or "IgbButtonGroup" or "IgbToggleButton" => typeof(string),
                    _ => typeof(object)
                };
                var concreteArgs = typeArgs.Select(_ => valueType).ToArray();
                match = match.MakeGenericType(concreteArgs);
            }
            return match;
        }

        public static List<string> IgnoredProps()
        {
            List<string> all = new List<string>();
            List<string> baseRenderedControlPropNames = (typeof(IgbComponentBase)).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(x => x.Name).ToList();
            List<string> baseRendererElementPropNames = (typeof(BaseJsonSerializable)).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(x => x.Name).ToList();
            all = all.Concat(baseRenderedControlPropNames).ToList();
            all = all.Concat(baseRendererElementPropNames).ToList();
            all = all.Concat(excludedProps).ToList();
            all.Add("Name");
            return all;
        }

        public static bool IsRenderFragment(PropertyInfo info)
        {
            return info.PropertyType.IsGenericType &&
            (info.PropertyType.GetGenericTypeDefinition() == typeof(RenderFragment<object>) ||
            info.PropertyType.GetGenericTypeDefinition() == typeof(RenderFragment<>) ||
            info.PropertyType.GetGenericTypeDefinition() == typeof(RenderFragment)
            );
        }

        public static bool IsEventCallback(PropertyInfo info)
        {
            return info.PropertyType.IsGenericType &&
            (info.PropertyType.GetGenericTypeDefinition() == typeof(EventCallback<object>) ||
            info.PropertyType.GetGenericTypeDefinition() == typeof(EventCallback<>) ||
            info.PropertyType.GetGenericTypeDefinition() == typeof(EventCallback)
            );
        }

        public static List<string> Get2WayBindingEvents(Type componentType)
        {
            // Two-way binding events follow the Blazor @bind convention: an EventCallback<T>
            // named "{Prop}Changed" paired with a settable [Parameter] property "{Prop}" of type T.
            var props = componentType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var result = props.Where(IsEventCallback)
                .Where(cb => cb.Name.EndsWith("Changed")
                    && props.Any(p => p.Name == cb.Name[..^"Changed".Length]
                        && p.PropertyType == cb.PropertyType.GenericTypeArguments.FirstOrDefault()))
                .Select(cb => cb.Name)
                .ToList();

            return result;
        }

        public static Type? GetOriginEventDetailType(Type eventArgsType, Type componentType)
        {
            // Some concrete event-argument types inherit Detail from a generic base class
            // (for example, IgbNumberEventArgs from IgbNumberEventArgs<double>), while others
            // hide a base Detail property. Look at each declaration level to avoid ambiguity.
            PropertyInfo? detailProp = null;
            for (var type = eventArgsType; type != null && detailProp == null; type = type.BaseType)
            {
                detailProp = type.GetProperty("Detail", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            }

            if (detailProp == null)
            {
                return null;
            }

            var detailType = Nullable.GetUnderlyingType(detailProp.PropertyType) ?? detailProp.PropertyType;
            if (detailType == typeof(string) || detailType.IsPrimitive || detailType == typeof(DateTime))
            {
                return detailType;
            }

            // TODO: Calendar detail type is Object, but it actually casts to DateTime, so we need to handle that case specifically.
            if (detailType == typeof(object) && componentType.IsGenericType &&
                componentType.GetGenericTypeDefinition() == typeof(IgbCalendar<>))
            {
                return typeof(DateTime);
            }

            return null;
        }

        // extract tag name from descriptions metadata
        public static string GetComponentSelector(object component, string name)
        {
            var componentName = name.Replace("Igb", "");
            //kebab cased
            return "igc-" + System.Text.RegularExpressions.Regex.Replace(componentName, "(?<!^)([A-Z])", "-$1").ToLowerInvariant();
        }

        public static object CreateRenderFragmentForType(Type propertyType, object value)
        {
            // Ensure that the type is not null
            if (propertyType == null)
            {
                throw new ArgumentNullException(nameof(propertyType));
            }

            // Get the method that creates RenderFragment<T> using reflection
            var methodInfo = typeof(ReflectionUtils)
                .GetMethod(nameof(CreateTypedRenderFragment), BindingFlags.NonPublic | BindingFlags.Static)
                ?.MakeGenericMethod(propertyType);

            if (methodInfo == null)
            {
                throw new InvalidOperationException($"Cannot find method for creating RenderFragment for type '{propertyType.Name}'.");
            }

            // Invoke the generic method to create RenderFragment<T>
            var renderFragment = methodInfo.Invoke(null, new object[] { value });
            return renderFragment ?? throw new InvalidOperationException($"Cannot create RenderFragment for type '{propertyType.Name}'.");
        }

        private static RenderFragment<T> CreateTypedRenderFragment<T>(T value)
        {
            return context =>
            {
                return builder =>
                {
                    builder.OpenElement(0, "div");
                    builder.AddContent(1, $"Rendering value of type {typeof(T).Name}: {value}");
                    builder.CloseElement();
                };
            };
        }

        public static string Camelize(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value.Substring(0, 1).ToLowerInvariant() + value.Substring(1);
        }

        public static string Capitalize(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return char.ToUpperInvariant(value[0]) + value.Substring(1);
        }

        public static object? GetSimpleType(Type type)
        {
            object? value = null;
            if (type == typeof(string))
            {
                value = "parameter";
            }
            else if (type == typeof(bool))
            {
                value = true;
            }
            else if (type == typeof(double))
            {
                value = 1.0;
            }
            else if (type == typeof(int))
            {
                value = 1;
            }
            else if (type == typeof(DateTime))
            {
                value = (DateTime.Parse("11/11/2011")).ToUniversalTime();
            }
            else if (type == typeof(Dictionary<string, string>))
            {
                value = new Dictionary<string, string>();
            }
            return value;
        }

        public static object? GetObjectOfType(Type type, bool isData = false, int depth = 0)
        {
            // A null enum or number leaves the value to the client, which then reports one it derives itself
            // (e.g. a week start from the locale, a slider bound from Min), so sample a value instead.
            if (Nullable.GetUnderlyingType(type) is { } underlying && (underlying.IsEnum || underlying == typeof(double) || underlying == typeof(int)))
            {
                type = underlying;
            }

            object? value = GetSimpleType(type);

            if (CustomTypes.PredefinedTypes.ContainsKey(type.Name))
            {
                // this is a special complex type with predefined value
                return CustomTypes.PredefinedTypes[type.Name];
            }

            if (type.IsArray)
            {
                if (depth != 0)
                {
                    return null;
                }

                var elementType = type.GetElementType();
                if (elementType == null)
                {
                    return null;
                }

                var arrayElem = GetObjectOfType(elementType, false, 1);
                if (arrayElem != null)
                {
                    value = Array.CreateInstance(elementType, 1);
                    ((Array)value).SetValue(arrayElem, 0);
                }
                else
                {
                    value = Array.CreateInstance(elementType, 0);
                }
            }

            if (isData)
            {
                // data source
                value = new NwindData();
            }

            if (value == null)
            {
                value = Activator.CreateInstance(type);
                if (value == null)
                {
                    return null;
                }

                if (!type.GetProperties().Any() && !type.IsEnum)
                {
                    return null;
                }

                var props = GetValidProps(type);
                foreach (var p in props)
                {
                    var propValue = GetObjectOfType(p.PropertyType);
                    p.SetValue(value, propValue);
                }
            }

            return value;

        }
    }
}

