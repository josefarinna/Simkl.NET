using Microsoft.CodeAnalysis;
using SimklNET.SourceGeneration.Common;

namespace SimklNET.SourceGeneration.Enums
{
    public sealed class EnumSourceEmitter(SourceProductionContext context) : SourceEmitter<EnumGenerationSpecification>(context)
    {
        private const string UnspecifiedValue = "Unspecified";
        private const string NoneValue = "None";
        private const string ValueSwitchExpression = "=> value switch";

        private static readonly IReadOnlyList<string> Usings = [
            "System.Text.Json",
            "System.Text.Json.Serialization"
        ];

        private readonly SourceWriter _sourceWriter = new();

        private bool _hasUnspecifiedMember;
        private bool _hasNoneMember;
        private string _invalidValueMember = string.Empty;

        private string _enumName = string.Empty;
        private string _enumExtensionsName = string.Empty;
        private string _enumNamespace = string.Empty;
        private bool _hasFlagsAttribute;
        private string _queryName = string.Empty;
        private bool _hasPathSupport;
        private bool _hasQuerySupport;
        private bool _supportNumberDeserialization;

        private List<EnumMemberGenerationSpecification> _enumMembers = [];

        // The members of a flags enum, which are flags: not the member with the value 0 (e.g. "Unspecified").
        private List<EnumMemberGenerationSpecification> _flagMembers = [];

        /// <summary>The value for an unknown value: the member "Unspecified" or "None", if the enum has one, otherwise 0.</summary>
        private string InvalidValueExpression => _invalidValueMember.Length > 0 ? $"{_enumName}.{_invalidValueMember}" : "default";

        public override void Emit(EnumGenerationSpecification generationSpecification)
        {
            Setup(generationSpecification);

            WriteHeaderAndUsings();
            WriteNamespaceStart();

            WriteEnumExtensionsClass();
            _sourceWriter.WriteEmptyLine();
            WriteJsonConverterClass();

            WriteNamespaceEnd();

            AddSource(_enumName + Constants.GeneratedFilenameSuffix, _sourceWriter.ToSourceText());
        }

        private void Setup(EnumGenerationSpecification enumGenerationSpecification)
        {
            _enumName = enumGenerationSpecification.Name;
            _enumExtensionsName = _enumName + "Extensions";
            _enumNamespace = enumGenerationSpecification.Namespace;
            _hasFlagsAttribute = enumGenerationSpecification.HasFlagsAttribute;
            _queryName = enumGenerationSpecification.QueryName;
            _hasPathSupport = enumGenerationSpecification.HasPathSupport;
            _hasQuerySupport = enumGenerationSpecification.HasQuerySupport;
            _supportNumberDeserialization = enumGenerationSpecification.SupportNumberDeserialization;
            _enumMembers = [.. enumGenerationSpecification.Members];

            _flagMembers = _hasFlagsAttribute ? [.. _enumMembers.Where(m => m.NumericValue != "0")] : [];
            _hasUnspecifiedMember = _enumMembers.Any(m => m.Name == UnspecifiedValue);
            _hasNoneMember = _enumMembers.Any(m => m.Name == NoneValue);
            _invalidValueMember = string.Empty;

            if (_hasUnspecifiedMember)
            {
                _invalidValueMember = UnspecifiedValue;
            }
            else if (_hasNoneMember)
            {
                _invalidValueMember = NoneValue;
            }
        }

        private void WriteHeaderAndUsings()
        {
            _sourceWriter.WriteLine(Constants.Header);

            foreach (string @using in Usings)
            {
                _sourceWriter.WriteLine($"using {@using};");
            }

            _sourceWriter.WriteEmptyLine();
        }

        private void WriteNamespaceStart()
        {
            _sourceWriter.WriteLine($"namespace {_enumNamespace}");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
        }

        private void WriteNamespaceEnd()
        {
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteEnumExtensionsClass()
        {
            _sourceWriter.WriteLine($"/// <summary>Extension methods for <see cref=\"{_enumName}\" />.</summary>");
            _sourceWriter.WriteLine($"public static partial class {_enumExtensionsName}");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            WriteExtensionsClassContent();

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteExtensionsClassContent()
        {
            WriteToJsonMethod();

            _sourceWriter.WriteEmptyLine();
            WriteJsonToEnumMethod();

            _sourceWriter.WriteEmptyLine();
            WriteDisplayNameMethod();

            if (_hasFlagsAttribute)
            {
                _sourceWriter.WriteEmptyLine();
                WriteHasFlagSetMethod();

                _sourceWriter.WriteEmptyLine();
                WriteJoinFlagValuesMethod();

                _sourceWriter.WriteEmptyLine();
                WriteParseFlagValuesMethod();
            }

            if (_hasPathSupport || _hasQuerySupport)
            {
                _sourceWriter.WriteEmptyLine();
                WriteToURIValueMethod();
            }

            if (_hasPathSupport)
            {
                _sourceWriter.WriteEmptyLine();
                WriteAsPathParameterMethod();
            }

            if (_hasQuerySupport && !string.IsNullOrWhiteSpace(_queryName))
            {
                _sourceWriter.WriteEmptyLine();
                WriteAsQueryMethod();
            }
        }

        private void WriteToURIValueMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Returns the URI value for <see cref=\"{_enumName}\" />.</summary>");
            _sourceWriter.WriteLine($"public static string ToURI(this {_enumName} value)");
            _sourceWriter.Indent();
            _sourceWriter.WriteLine(ValueSwitchExpression);
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
            {
                string enumMemberName = enumMember.Name;

                if ((enumMemberName == UnspecifiedValue || enumMemberName == NoneValue) && !enumMember.HasSimklEnumMemberAttribute)
                {
                    WriteToURISwitchInvalidCase(enumMemberName);
                }
                else
                {
                    WriteToURISwitchCase(enumMemberName, enumMember.UriValue);
                }
            }

            // A combination of flags has the values of its flags.
            _sourceWriter.WriteLine(_hasFlagsAttribute ? "_ => JoinFlagValues(value, json: false) ?? string.Empty," : "_ => string.Empty,");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine("};");
            _sourceWriter.DecrementIndent();
        }

        private void WriteToURISwitchInvalidCase(string enumMemberName)
            => _sourceWriter.WriteLine($"{_enumName}.{enumMemberName} => string.Empty,");

        private void WriteToURISwitchCase(string enumMemberName, string uriValue)
            => _sourceWriter.WriteLine($"{_enumName}.{enumMemberName} => \"{uriValue}\",");

        private void WriteToJsonMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Returns the Json value for <see cref=\"{_enumName}\" />.</summary>");
            _sourceWriter.WriteLine($"public static string? ToJson(this {_enumName} value)");
            _sourceWriter.Indent();
            _sourceWriter.WriteLine(ValueSwitchExpression);
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
            {
                string enumMemberName = enumMember.Name;

                if ((enumMemberName == UnspecifiedValue || enumMemberName == NoneValue) && !enumMember.HasSimklEnumMemberAttribute)
                {
                    WriteToJsonSwitchInvalidCase(enumMemberName);
                }
                else
                {
                    WriteToJsonSwitchCase(enumMemberName, enumMember.JsonValue);
                }
            }

            _sourceWriter.WriteLine(_hasFlagsAttribute ? "_ => JoinFlagValues(value, json: true)," : "_ => null,");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine("};");
            _sourceWriter.DecrementIndent();
        }

        private void WriteToJsonSwitchInvalidCase(string enumMemberName)
            => _sourceWriter.WriteLine($"{_enumName}.{enumMemberName} => null,");

        private void WriteToJsonSwitchCase(string enumMemberName, string jsonValue)
            => _sourceWriter.WriteLine($"{_enumName}.{enumMemberName} => \"{jsonValue}\",");

        private void WriteJsonToEnumMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Returns a <see cref=\"{_enumName}\" /> for the given value, if possible.</summary>");
            _sourceWriter.WriteLine($"public static {_enumName} To{_enumName}(this string? value)");
            _sourceWriter.Indent();
            _sourceWriter.WriteLine(ValueSwitchExpression);
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
            {
                WriteFromJsonSwitchCase(enumMember.Name, enumMember.JsonValue);
            }

            _sourceWriter.WriteLine(_hasFlagsAttribute ? "_ => ParseFlagValues(value)," : $"_ => {InvalidValueExpression},");

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine("};");
            _sourceWriter.DecrementIndent();
        }

        private void WriteFromJsonSwitchCase(string enumMemberName, string jsonValue)
            => _sourceWriter.WriteLine($"\"{jsonValue}\" => {_enumName}.{enumMemberName},");

        private void WriteDisplayNameMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Returns the display name for <see cref=\"{_enumName}\" />.</summary>");
            _sourceWriter.WriteLine($"public static string DisplayName(this {_enumName} value)");

            if (_hasFlagsAttribute)
            {
                WriteDisplayNameMethodForEnumWithFlags();
            }
            else
            {
                _sourceWriter.Indent();
                _sourceWriter.WriteLine(ValueSwitchExpression);
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();

                foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
                {
                    WriteDisplayNameSwitchCase(enumMember.Name, enumMember.DisplayName);
                }

                _sourceWriter.WriteLine("_ => value.ToString(),");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine("};");
                _sourceWriter.DecrementIndent();
            }
        }

        private void WriteDisplayNameSwitchCase(string enumMemberName, string displayName)
            => _sourceWriter.WriteLine($"{_enumName}.{enumMemberName} => \"{displayName}\",");

        private void WriteDisplayNameMethodForEnumWithFlags()
        {
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("var values = new List<string>();");

            foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
            {
                _sourceWriter.WriteEmptyLine();

                string enumMemberName = enumMember.Name;

                if (enumMemberName is UnspecifiedValue or NoneValue)
                {
                    WriteFlagDisplayNameValuesAdd(enumMemberName, enumMember.DisplayName);
                }
                else
                {
                    WriteFlagDisplayNameValuesAddWithFlagCheck(enumMemberName, enumMember.DisplayName);
                }
            }

            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("return string.Join(\", \", values);");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteFlagDisplayNameValuesAdd(string enumMemberName, string displayName)
        {
            _sourceWriter.WriteLine($"if (value == {_enumName}.{enumMemberName})");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"values.Add(\"{displayName}\");");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteFlagDisplayNameValuesAddWithFlagCheck(string enumMemberName, string displayName)
        {
            _sourceWriter.WriteLine($"if (value.HasFlagSet({_enumName}.{enumMemberName}))");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"values.Add(\"{displayName}\");");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteHasFlagSetMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Determines whether one or more bit fields are set in <see cref=\"{_enumName}\" />.</summary>");
            _sourceWriter.WriteLine($"public static bool HasFlagSet(this {_enumName} value, {_enumName} flag)");
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("=> flag == 0 ? true : (value & flag) == flag;");
            _sourceWriter.DecrementIndent();
        }

        /// <summary>
        /// Writes the method, which joins the JSON or URI values of the flags of a value, or returns <see langword="null" />, if the value
        /// has other bits than the flags of the enum.
        /// </summary>
        private void WriteJoinFlagValuesMethod()
        {
            _sourceWriter.WriteLine($"private static string? JoinFlagValues({_enumName} value, bool json)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("var values = new List<string>();");
            _sourceWriter.WriteLine($"{_enumName} knownFlags = default;");

            foreach (EnumMemberGenerationSpecification enumMember in _flagMembers)
            {
                _sourceWriter.WriteEmptyLine();
                _sourceWriter.WriteLine($"if (value.HasFlagSet({_enumName}.{enumMember.Name}))");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine($"values.Add(json ? \"{enumMember.JsonValue}\" : \"{enumMember.UriValue}\");");
                _sourceWriter.WriteLine($"knownFlags |= {_enumName}.{enumMember.Name};");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
            }

            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("return values.Count > 0 && knownFlags == value ? string.Join(\",\", values) : null;");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        /// <summary>Writes the method, which reads a combination of flags from their comma-separated JSON values.</summary>
        private void WriteParseFlagValuesMethod()
        {
            _sourceWriter.WriteLine($"private static {_enumName} ParseFlagValues(string? value)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("if (value == null || value.IndexOf(',') < 0)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"return {InvalidValueExpression};");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine($"{_enumName} result = default;");
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("foreach (string part in value.Split(','))");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"{_enumName}? flag = part switch");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            foreach (EnumMemberGenerationSpecification enumMember in _flagMembers)
            {
                _sourceWriter.WriteLine($"\"{enumMember.JsonValue}\" => {_enumName}.{enumMember.Name},");
            }

            _sourceWriter.WriteLine("_ => null,");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine("};");
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("if (!flag.HasValue)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"return {InvalidValueExpression};");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("result |= flag.Value;");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("return result;");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteAsPathParameterMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Converts a <see cref=\"{_enumName}\" /> to a valid URI path parameter.</summary>");
            _sourceWriter.WriteLine($"public static string AsPathParameter(this {_enumName} value)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            if (_hasUnspecifiedMember || _hasNoneMember)
            {
                _sourceWriter.WriteLine($"if (value == {_enumName}.{_invalidValueMember})");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine("return string.Empty;");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
                _sourceWriter.WriteEmptyLine();
            }

            if (_hasFlagsAttribute)
            {
                _sourceWriter.WriteLine("var values = new List<string>();");

                foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
                {
                    if (enumMember.Name == _invalidValueMember)
                    {
                        continue;
                    }

                    _sourceWriter.WriteEmptyLine();
                    WriteAsPathParameterOrQueryValueAdd(enumMember);
                }

                _sourceWriter.WriteEmptyLine();
                _sourceWriter.WriteLine(@"return string.Join("","", values);");
            }
            else
            {
                _sourceWriter.WriteLine("return value.ToURI();");
            }

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteAsQueryMethod()
        {
            _sourceWriter.WriteLine($"/// <summary>Converts a <see cref=\"{_enumName}\" /> to a valid URI query.</summary>");
            _sourceWriter.WriteLine($"public static string AsQuery(this {_enumName} value)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            if (_hasUnspecifiedMember || _hasNoneMember)
            {
                _sourceWriter.WriteLine($"if (value == {_enumName}.{_invalidValueMember})");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine("return string.Empty;");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
                _sourceWriter.WriteEmptyLine();
            }

            if (_hasFlagsAttribute)
            {
                _sourceWriter.WriteLine("var values = new List<string>();");

                foreach (EnumMemberGenerationSpecification enumMember in _enumMembers)
                {
                    if (enumMember.Name == _invalidValueMember)
                    {
                        continue;
                    }

                    _sourceWriter.WriteEmptyLine();
                    WriteAsPathParameterOrQueryValueAdd(enumMember);
                }

                // Without a known flag, there is no value, so the query is left out.
                _sourceWriter.WriteEmptyLine();
                _sourceWriter.WriteLine("if (values.Count == 0)");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine("return string.Empty;");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
                _sourceWriter.WriteEmptyLine();
                WriteAsQueryReturn(@"string.Join("","", values);");
            }
            else
            {
                WriteAsQueryReturn("value.ToURI();");
            }

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteAsPathParameterOrQueryValueAdd(EnumMemberGenerationSpecification enumMember)
        {
            _sourceWriter.WriteLine($"if (value.HasFlagSet({_enumName}.{enumMember.Name}))");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"values.Add(\"{enumMember.UriValue}\");");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteAsQueryReturn(string joinValues)
            => _sourceWriter.WriteLine($"return \"{_queryName}=\" + {joinValues}");

        private void WriteJsonConverterClass()
        {
            _sourceWriter.WriteLine($"/// <summary>JSON converter for <see cref=\"{_enumName}\" />.</summary>");
            _sourceWriter.WriteLine($"public sealed class {_enumName}JsonConverter : JsonConverter<{_enumName}>");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("/// <inheritdoc />");
            _sourceWriter.WriteLine($"public override bool CanConvert(Type typeToConvert) => typeof({_enumName}) == typeToConvert;");
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("/// <inheritdoc />");
            _sourceWriter.WriteLine($"public override {_enumName} Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            if (_supportNumberDeserialization)
            {
                _sourceWriter.WriteLine("if (reader.TokenType == JsonTokenType.String)");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine("string? enumValue = reader.GetString();");
                _sourceWriter.WriteLine($"return string.IsNullOrEmpty(enumValue) ? default : enumValue.To{_enumName}();");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
                _sourceWriter.WriteEmptyLine();
                // The numbers of the members, without reflection (Enum.IsDefined), and for any underlying type.
                _sourceWriter.WriteLine("if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out long number))");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine("return number switch");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();

                // A value of several members (an alias) is read as the first of them.
                foreach (EnumMemberGenerationSpecification enumMember in _enumMembers.Where(m => m.NumericValue != null).GroupBy(m => m.NumericValue).Select(group => group.First()))
                {
                    _sourceWriter.WriteLine($"{enumMember.NumericValue} => {_enumName}.{enumMember.Name},");
                }

                _sourceWriter.WriteLine("_ => default,");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine("};");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
                _sourceWriter.WriteEmptyLine();
                _sourceWriter.WriteLine("// Another value (e.g. an object or an array) is skipped, so that the reader continues after it.");
                _sourceWriter.WriteLine("reader.Skip();");
                _sourceWriter.WriteLine("return default;");
            }
            else
            {
                _sourceWriter.WriteLine("string? enumValue = reader.GetString();");
                _sourceWriter.WriteLine($"return string.IsNullOrEmpty(enumValue) ? default : enumValue.To{_enumName}();");
            }

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("/// <inheritdoc />");
            _sourceWriter.WriteLine($"public override void Write(Utf8JsonWriter writer, {_enumName} value, JsonSerializerOptions options)");
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("=> writer.WriteStringValue(value.ToJson());");
            _sourceWriter.DecrementIndent();
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }
    }
}
