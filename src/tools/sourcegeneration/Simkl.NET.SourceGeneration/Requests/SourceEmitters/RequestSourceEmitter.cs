using Microsoft.CodeAnalysis;
using System.Text;
using SimklNET.SourceGeneration.Common;

namespace SimklNET.SourceGeneration.Requests
{
    public sealed class RequestSourceEmitter(SourceProductionContext context) : SourceEmitter<RequestGenerationSpecification>(context)
    {
        private const string RequestUriName = "requestUri";
        private const string ToSimklDateTimeMethodName = "ToSimklLongDateTimeString";
        private const string ToSimklCacheEfficientDateTimeMethodName = "ToSimklCacheEfficientLongDateTimeString";

        // Integers are formatted without the culture of the thread, which can use another minus sign (e.g. U+2212 in sv-SE).
        private const string ToInvariantString = ".ToString(System.Globalization.CultureInfo.InvariantCulture)";

        private static readonly HashSet<string> s_integerTypeNames = ["byte", "sbyte", "short", "ushort", "int", "uint", "long", "ulong"];

        private readonly SourceWriter _sourceWriter = new();

        private string _requestName = string.Empty;
        private string _requestNamespace = string.Empty;
        private string _httpMethodValue = string.Empty;
        private string _uriPath = string.Empty;
        private string _oauthRequirementValue = string.Empty;
        private bool _supportsPagination;
        private bool _hasOAuthRequirementDefined;
        private bool _hasOptionalParameters;
        private bool _hasOptionalQueries;

        private string _resolvedUriPath = string.Empty;
        private readonly List<PlaceHolder> _uriPlaceHolders = [];
        private bool _hasOptionalPlaceholders;

        private List<RequestParameterGenerationSpecification> _requestParameters = [];
        private List<RequestQueryGenerationSpecification> _requestQueries = [];
        private RequestPayloadGenerationSpecification? _requestPayload;

        public override void Emit(RequestGenerationSpecification generationSpecification)
        {
            Setup(generationSpecification);

            _sourceWriter.WriteLine(Constants.Header);

            WriteNamespaceStart();
            WriteRequestClass();
            WriteNamespaceEnd();

            AddSource(_requestName + Constants.GeneratedFilenameSuffix, _sourceWriter.ToSourceText());
        }

        private void Setup(RequestGenerationSpecification requestGenerationSpecification)
        {
            _requestName = requestGenerationSpecification.Name;
            _requestNamespace = requestGenerationSpecification.Namespace;
            _httpMethodValue = requestGenerationSpecification.HttpMethodValue;
            _uriPath = requestGenerationSpecification.UriPath;
            _oauthRequirementValue = requestGenerationSpecification.OAuthRequirementValue;
            _supportsPagination = requestGenerationSpecification.SupportsPagination;
            _hasOAuthRequirementDefined = requestGenerationSpecification.HasOAuthRequirementDefined;
            _requestParameters = [.. requestGenerationSpecification.RequestParameters];
            _requestQueries = [.. requestGenerationSpecification.RequestQueries];
            _requestPayload = requestGenerationSpecification.RequestPayload;

            if (_supportsPagination)
            {
                _requestQueries.Add(new RequestQueryGenerationSpecification
                {
                    Name = "Page",
                    QueryName = "page",
                    SpecialType = SpecialType.System_UInt32,
                    SimklEnumTypeName = string.Empty,
                    SimklEnumDefaultValue = string.Empty,
                    IsRequired = false,
                    IsSimklEnum = false,
                    UseCacheEfficientDateTime = false
                });

                _requestQueries.Add(new RequestQueryGenerationSpecification
                {
                    Name = "Limit",
                    QueryName = "limit",
                    SpecialType = SpecialType.System_UInt32,
                    SimklEnumTypeName = string.Empty,
                    SimklEnumDefaultValue = string.Empty,
                    IsRequired = false,
                    IsSimklEnum = false,
                    UseCacheEfficientDateTime = false
                });
            }

            _hasOptionalParameters = _requestParameters.Count > 0;
            _hasOptionalQueries = _requestQueries.Count > 0;

            ParseRequestUri();
        }

        private void WriteNamespaceStart()
        {
            _sourceWriter.WriteLine($"namespace {_requestNamespace}");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
        }

        private void WriteNamespaceEnd()
        {
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteRequestClass()
        {
            _sourceWriter.WriteLine($"internal sealed partial class {_requestName} : RequestBase");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            WriteRequestClassContent();

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteRequestClassContent()
        {
            WriteUriPlaceHolderProperties();
            WriteOptionalProperties();

            WriteRequestConstructor();
            _sourceWriter.WriteEmptyLine();

            WriteBuildUriMethod();

            if (_requestParameters.Count > 1)
            {
                _sourceWriter.WriteEmptyLine();
                WriteGetParametersMethod();
            }

            if (_requestQueries.Count > 1)
            {
                _sourceWriter.WriteEmptyLine();
                WriteGetQueriesMethod();
            }

            if (NeedsValidateMethod())
            {
                _sourceWriter.WriteEmptyLine();
                WriteValidateMethod();
            }
        }

        private void WriteUriPlaceHolderProperties()
        {
            foreach (PlaceHolder placeHolder in _uriPlaceHolders)
            {
                string modifier = placeHolder.IsRequired ? "internal required" : "internal";
                string setOrInit = placeHolder.IsRequired ? "init" : "set";

                _sourceWriter.WriteLine($"{modifier} {placeHolder.ValueType} {placeHolder.Name} {{ get; {setOrInit}; }}");
                _sourceWriter.WriteEmptyLine();
            }
        }

        /// <summary>Writes the pagination and OAuth requirement properties, each followed by an empty line.</summary>
        private void WriteOptionalProperties()
        {
            List<Action> propertyWriters = [];

            if (_supportsPagination)
                propertyWriters.Add(WritePaginationProperties);

            if (_hasOAuthRequirementDefined)
                propertyWriters.Add(WirteOAuthRequirementProperty);

            foreach (Action writeProperty in propertyWriters)
            {
                writeProperty();
                _sourceWriter.WriteEmptyLine();
            }
        }

        private bool NeedsValidateMethod()
            => _uriPlaceHolders.Any(x => GetPlaceHolderValidation(x) != null)
            || _requestParameters.Any(x => x.IsRequired && NeedsMemberValidation(x.IsSimklEnum, x.SpecialType))
            || _requestParameters.Any(x => !x.IsRequired && x.SpecialType == SpecialType.System_String)
            || _requestQueries.Any(x => x.IsRequired && NeedsMemberValidation(x.IsSimklEnum, x.SpecialType))
            || (_requestPayload != null && (_requestPayload.IsRequired || _requestPayload.HasValidateMethod));

        private void WritePaginationProperties()
        {
            _sourceWriter.WriteLine("internal uint? Page { get; set; }");
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("internal uint? Limit { get; set; }");
        }

        private void WirteOAuthRequirementProperty()
            => _sourceWriter.WriteLine($"internal override SimklOAuthRequirement OAuthRequirement => SimklOAuthRequirement.{_oauthRequirementValue};");

        private void WriteRequestConstructor()
            => _sourceWriter.WriteLine($"internal {_requestName}() : base(HttpMethod.{_httpMethodValue}, (Uri?)null) {{ }}");

        private void WriteGetParametersMethod()
        {
            _sourceWriter.WriteLine("private List<string> GetParameters()");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            _sourceWriter.WriteLine("List<string> parameters = [];");

            foreach (RequestParameterGenerationSpecification requestParameter in _requestParameters)
            {
                _sourceWriter.WriteEmptyLine();
                WriteGetParametersEntry(requestParameter);
            }

            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("return parameters;");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteGetParametersEntry(RequestParameterGenerationSpecification requestParameter, bool writeDirectlyInBuildMethod = false)
        {
            UriValueEntry? entry = GetParameterEntry(requestParameter);

            if (entry.HasValue)
                WriteUriValueEntry(entry.Value, "parameters", "/", writeDirectlyInBuildMethod);
        }

        private static UriValueEntry? GetParameterEntry(RequestParameterGenerationSpecification requestParameter)
        {
            string name = requestParameter.Name;
            bool isRequired = requestParameter.IsRequired;

            if (requestParameter.IsSimklEnum)
            {
                return isRequired
                    ? new UriValueEntry(null, $"{name}.AsPathParameter()")
                    : new UriValueEntry($"{name}.HasValue && {name}.Value != {requestParameter.SimklEnumTypeName}.{requestParameter.SimklEnumDefaultValue}", $"{name}.Value.AsPathParameter()");
            }

            return requestParameter.SpecialType switch
            {
                // Escaped, so the value can't add path segments, a query or a fragment.
                SpecialType.System_String => isRequired
                    ? new UriValueEntry(null, $"{name}.ToPathSegment()")
                    : new UriValueEntry($"!string.IsNullOrWhiteSpace({name})", $"{name}!.ToPathSegment()"),
                SpecialType.System_DateTime => new UriValueEntry(isRequired ? null : $"{name}.HasValue",
                    WriteDateTimeValue(name, requestParameter.UseCacheEfficientDateTime, isRequired)),
                _ when IsIntegerSpecialType(requestParameter.SpecialType) => isRequired
                    ? new UriValueEntry(null, $"{name}{ToInvariantString}", string.Empty)
                    : new UriValueEntry($"{name}.HasValue && {name}.Value > 0", $"{name}.Value{ToInvariantString}", string.Empty),
                SpecialType.System_Boolean => isRequired
                    ? new UriValueEntry(null, $"{name}.ToLowerCase()", string.Empty)
                    : new UriValueEntry($"{name}.HasValue", $"{name}.Value.ToLowerCase()", string.Empty),
                _ => null
            };
        }

        private void WriteGetQueriesMethod()
        {
            _sourceWriter.WriteLine("private List<string> GetQueries()");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine("List<string> queries = [];");

            foreach (RequestQueryGenerationSpecification requestQuery in _requestQueries)
            {
                _sourceWriter.WriteEmptyLine();
                WriteGetQueriesEntry(requestQuery);
            }

            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine("return queries;");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteGetQueriesEntry(RequestQueryGenerationSpecification requestQuery, bool writeDirectlyInBuildMethod = false)
        {
            UriValueEntry? entry = GetQueryEntry(requestQuery);

            if (entry.HasValue)
                WriteUriValueEntry(entry.Value, "queries", "?", writeDirectlyInBuildMethod);
        }

        private static UriValueEntry? GetQueryEntry(RequestQueryGenerationSpecification requestQuery)
        {
            if (requestQuery.IsSimklEnum)
                return GetSimklEnumQueryEntry(requestQuery);

            // Types without special type provide the complete query by their ToString() method, which can be null or empty.
            if (requestQuery.SpecialType == SpecialType.None)
            {
                string name = requestQuery.Name;
                string hasQuery = $"!string.IsNullOrEmpty({name}.ToString())";
                return new UriValueEntry(requestQuery.IsRequired ? hasQuery : $"{name} != null && {hasQuery}", $"{name}.ToString()!");
            }

            return GetSpecialTypeQueryEntry(requestQuery);
        }

        private static UriValueEntry GetSimklEnumQueryEntry(RequestQueryGenerationSpecification requestQuery)
        {
            string name = requestQuery.Name;
            bool isRequired = requestQuery.IsRequired;
            string? condition = isRequired ? null : $"{name}.HasValue && {name}.Value != {requestQuery.SimklEnumTypeName}.{requestQuery.SimklEnumDefaultValue}";
            string value = isRequired ? name : $"{name}.Value";

            // Without a query name, the enum provides the complete query, including its name.
            return string.IsNullOrEmpty(requestQuery.QueryName)
                ? new UriValueEntry(condition, $"{value}.AsQuery()")
                : new UriValueEntry(condition, $"{value}.ToURI()", $"{requestQuery.QueryName}=");
        }

        private static UriValueEntry? GetSpecialTypeQueryEntry(RequestQueryGenerationSpecification requestQuery)
        {
            string name = requestQuery.Name;
            bool isRequired = requestQuery.IsRequired;
            string queryPrefix = $"{requestQuery.QueryName}=";

            return requestQuery.SpecialType switch
            {
                SpecialType.System_String => isRequired
                    ? new UriValueEntry(null, $"Uri.EscapeDataString({name})", queryPrefix)
                    : new UriValueEntry($"!string.IsNullOrWhiteSpace({name})", $"Uri.EscapeDataString({name}!)", queryPrefix),
                SpecialType.System_DateTime => new UriValueEntry(isRequired ? null : $"{name}.HasValue",
                    WriteDateTimeValue(name, requestQuery.UseCacheEfficientDateTime, isRequired), queryPrefix),
                // Optional integers are left out when they are 0: Simkl reads 0 as not set (its default) in every query of this kind
                // (IDs, page, limit, year, season, ratings, ...), so the request is the same.
                _ when IsIntegerSpecialType(requestQuery.SpecialType) => isRequired
                    ? new UriValueEntry(null, $"{name}{ToInvariantString}", queryPrefix)
                    : new UriValueEntry($"{name}.HasValue && {name}.Value > 0", $"{name}.Value{ToInvariantString}", queryPrefix),
                SpecialType.System_Boolean => isRequired
                    ? new UriValueEntry(null, $"{name}.ToLowerCase()", queryPrefix)
                    : new UriValueEntry($"{name}.HasValue", $"{name}.Value.ToLowerCase()", queryPrefix),
                _ => null
            };
        }

        /// <summary>
        /// Writes code which adds the value of an entry either to the given list or, if <paramref name="writeDirectlyInBuildMethod" /> is set,
        /// directly to the request URI, prefixed by the given separator.
        /// The value is only added, if the condition of the entry is met.
        /// </summary>
        private void WriteUriValueEntry(UriValueEntry entry, string listName, string separator, bool writeDirectlyInBuildMethod)
        {
            string line;

            if (entry.InterpolationPrefix == null)
            {
                line = writeDirectlyInBuildMethod
                    ? $"{RequestUriName} = {RequestUriName} + \"{separator}\" + {entry.Expression};"
                    : $"{listName}.Add({entry.Expression});";
            }
            else
            {
                line = writeDirectlyInBuildMethod
                    ? $"{RequestUriName} = {RequestUriName} + $\"{separator}{entry.InterpolationPrefix}{{{entry.Expression}}}\";"
                    : $"{listName}.Add($\"{entry.InterpolationPrefix}{{{entry.Expression}}}\");";
            }

            if (entry.Condition == null)
            {
                _sourceWriter.WriteLine(line);
                return;
            }

            _sourceWriter.WriteLine($"if ({entry.Condition})");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine(line);
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        /// <summary>
        /// A value, which is added to the request URI.
        /// </summary>
        /// <param name="Condition">The condition, which must be met to add the value, or <see langword="null" /> to always add the value.</param>
        /// <param name="Expression">The expression of the value.</param>
        /// <param name="InterpolationPrefix">
        /// If not <see langword="null" />, the expression is written into an interpolated string, after this prefix.
        /// Otherwise the expression is used as-is.
        /// </param>
        private readonly record struct UriValueEntry(string? Condition, string Expression, string? InterpolationPrefix = null);

        private static string WriteDateTimeValue(string name, bool cacheEfficient, bool isRequired)
        {
            if (isRequired)
            {
                if (cacheEfficient)
                    return $"{name}.{ToSimklCacheEfficientDateTimeMethodName}()";

                return $"{name}.{ToSimklDateTimeMethodName}()";
            }

            if (cacheEfficient)
                return $"{name}.Value.{ToSimklCacheEfficientDateTimeMethodName}()";

            return $"{name}.Value.{ToSimklDateTimeMethodName}()";
        }

        private void WriteBuildUriMethod()
        {
            _sourceWriter.WriteLine("internal override void BuildUri()");

            if (!_hasOptionalPlaceholders && _uriPlaceHolders.Count == 0 && !_hasOptionalParameters && !_hasOptionalQueries && _requestPayload == null)
            {
                _sourceWriter.Indent();
                _sourceWriter.WriteLine($"=> RequestUri = new Uri(\"{_resolvedUriPath}\", UriKind.Relative);");
                _sourceWriter.DecrementIndent();
                return;
            }

            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            WriteRequestUriAssignment();
            WritePayloadContentAssignment();

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteRequestUriAssignment()
        {
            if (!_hasOptionalPlaceholders && !_hasOptionalParameters && !_hasOptionalQueries)
            {
                _sourceWriter.WriteLine($"string {RequestUriName} = $\"{_resolvedUriPath}\";");
                _sourceWriter.WriteLine($"RequestUri = new Uri({RequestUriName}, UriKind.Relative);");
                return;
            }

            // Omitted optional placeholders leave empty segments in the resolved path (several slashes in a row, or a slash at its
            // end), which are removed. The values can't add slashes: strings are escaped.
            _sourceWriter.WriteLine(_hasOptionalPlaceholders
                ? $"string {RequestUriName} = string.Join(\"/\", $\"{_resolvedUriPath}\".Split(new[] {{ '/' }}, StringSplitOptions.RemoveEmptyEntries));"
                : $"string {RequestUriName} = $\"{_resolvedUriPath}\";");

            if (_hasOptionalParameters)
            {
                _sourceWriter.WriteEmptyLine();

                if (_requestParameters.Count == 1)
                    WriteGetParametersEntry(_requestParameters[0], writeDirectlyInBuildMethod: true);
                else
                    WriteRequestUriAppendFromList("parameters", "GetParameters", "/");
            }

            if (_hasOptionalQueries)
            {
                _sourceWriter.WriteEmptyLine();

                if (_requestQueries.Count == 1)
                    WriteGetQueriesEntry(_requestQueries[0], writeDirectlyInBuildMethod: true);
                else
                    WriteRequestUriAppendFromList("queries", "GetQueries", "&", "?");
            }

            if (_hasOptionalParameters || _hasOptionalQueries)
                _sourceWriter.WriteEmptyLine();

            _sourceWriter.WriteLine($"RequestUri = new Uri({RequestUriName}, UriKind.Relative);");
        }

        /// <summary>Writes code which appends all values returned by the given method to the request URI, if any.</summary>
        private void WriteRequestUriAppendFromList(string listName, string getMethodName, string separator, string? prefix = null)
        {
            prefix ??= separator;

            _sourceWriter.WriteLine($"List<string> {listName} = {getMethodName}();");
            _sourceWriter.WriteEmptyLine();
            _sourceWriter.WriteLine($"if ({listName}.Count > 0)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"{RequestUriName} = {RequestUriName} + \"{prefix}\" + string.Join(\"{separator}\", {listName});");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WritePayloadContentAssignment()
        {
            if (_requestPayload == null)
                return;

            // The declared type selects the serializer context, which needs no reflection (Native AOT and trimming).
            string contentAssignment = $"Content = JsonPayloadContent.Create<{_requestPayload.TypeName}>({_requestPayload.Name});";

            _sourceWriter.WriteEmptyLine();

            if (_requestPayload.IsRequired)
            {
                _sourceWriter.WriteLine(contentAssignment);
                return;
            }

            _sourceWriter.WriteLine($"if ({_requestPayload.Name} != null)");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine(contentAssignment);
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private void WriteValidateMethod()
        {
            _sourceWriter.WriteLine("internal override void Validate()");
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();

            List<Action> validations = [];

            foreach (PlaceHolder placeholder in _uriPlaceHolders)
            {
                Action? placeholderValidation = GetPlaceHolderValidation(placeholder);

                if (placeholderValidation != null)
                    validations.Add(placeholderValidation);
            }

            foreach (RequestParameterGenerationSpecification requestParameter in _requestParameters.Where(x => x.IsRequired && NeedsMemberValidation(x.IsSimklEnum, x.SpecialType)))
            {
                validations.Add(() => WriteMemberValidation(requestParameter.Name, requestParameter.IsSimklEnum, requestParameter.SimklEnumTypeName,
                    requestParameter.SimklEnumDefaultValue, requestParameter.SpecialType, isPathSegment: true));
            }

            foreach (RequestParameterGenerationSpecification requestParameter in _requestParameters.Where(x => !x.IsRequired && x.SpecialType == SpecialType.System_String))
                validations.Add(() => WriteDotSegmentValidation(requestParameter.Name));

            foreach (RequestQueryGenerationSpecification requestQuery in _requestQueries.Where(x => x.IsRequired && NeedsMemberValidation(x.IsSimklEnum, x.SpecialType)))
            {
                validations.Add(() => WriteMemberValidation(requestQuery.Name, requestQuery.IsSimklEnum, requestQuery.SimklEnumTypeName,
                    requestQuery.SimklEnumDefaultValue, requestQuery.SpecialType));
            }

            Action? payloadValidation = GetPayloadValidation();

            if (payloadValidation != null)
                validations.Add(payloadValidation);

            for (int i = 0; i < validations.Count; i++)
            {
                if (i > 0)
                    _sourceWriter.WriteEmptyLine();

                validations[i]();
            }

            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        /// <summary>
        /// Gets the writer for the validation of the given placeholder, depending on its value type,
        /// or <see langword="null" /> if the placeholder needs no validation.
        /// </summary>
        private Action? GetPlaceHolderValidation(PlaceHolder placeholder)
        {
            string name = placeholder.Name;
            string valueType = placeholder.ValueType;

            if (valueType.Contains("string"))
                return placeholder.NeedsVerification ? () => WriteStringPlaceHolderValidation(name) : () => WriteDotSegmentValidation(name);

            if (IsIntegerTypeName(valueType))
                return placeholder.NeedsVerification ? () => WriteIntegerPlaceHolderValidation(name, placeholder.IsRequired) : null;

            if (!IsSimklEnum(valueType))
                return null;

            string cleanValueType = valueType.TrimEnd('?');

            if (placeholder.IsRequired && !valueType.Contains("?"))
            {
                return () =>
                {
                    _sourceWriter.WriteLine($"if ({name} == {cleanValueType}.Unspecified)");
                    WriteValidationThrow(name, $"{name} must not be Unspecified");
                };
            }

            if (placeholder.NeedsVerification)
            {
                return () =>
                {
                    _sourceWriter.WriteLine($"if (!{name}.HasValue || {name}.Value == {cleanValueType}.Unspecified)");
                    WriteValidationThrow(name, $"{name} must not be null or Unspecified");
                };
            }

            return null;
        }

        private void WriteStringPlaceHolderValidation(string name)
        {
            _sourceWriter.WriteLine($"if (string.IsNullOrWhiteSpace({name}))");
            WriteValidationThrow(name, $"{name} must not be null or empty");

            _sourceWriter.WriteEmptyLine();

            _sourceWriter.WriteLine($"if ({name}.ContainsWhiteSpace())");
            WriteValidationThrow(name, $"{name} must not contain any whitespace");

            _sourceWriter.WriteEmptyLine();
            WriteDotSegmentValidation(name);
        }

        /// <summary>
        /// Writes the validation of a value of the URI path, which must not be a dot segment ("." or ".."): escaped or not,
        /// it would remove segments of the path.
        /// </summary>
        private void WriteDotSegmentValidation(string name)
        {
            _sourceWriter.WriteLine($"if ({name}.IsDotSegment())");
            WriteValidationThrow(name, $"{name} must not be a dot segment");
        }

        private void WriteIntegerPlaceHolderValidation(string name, bool isRequired)
        {
            _sourceWriter.WriteLine(isRequired ? $"if ({name} == 0)" : $"if ({name}.HasValue && {name}.Value == 0)");
            WriteValidationThrow(name, $"{name} must not be zero");
        }

        private Action? GetPayloadValidation()
        {
            if (_requestPayload == null)
                return null;

            RequestPayloadGenerationSpecification requestPayload = _requestPayload;

            if (requestPayload.IsRequired)
            {
                return () =>
                {
                    WriteMemberValidation(requestPayload.Name, requestPayload.IsSimklEnum, requestPayload.SimklEnumTypeName,
                        requestPayload.SimklEnumDefaultValue, requestPayload.SpecialType);

                    if (requestPayload.HasValidateMethod)
                    {
                        _sourceWriter.WriteEmptyLine();
                        _sourceWriter.WriteLine($"{requestPayload.Name}.Validate();");
                    }
                };
            }

            if (!requestPayload.HasValidateMethod)
                return null;

            return () =>
            {
                _sourceWriter.WriteLine($"if ({requestPayload.Name} != null)");
                _sourceWriter.WriteLine('{');
                _sourceWriter.Indent();
                _sourceWriter.WriteLine($"{requestPayload.Name}.Validate();");
                _sourceWriter.DecrementIndent();
                _sourceWriter.WriteLine('}');
            };
        }

        /// <summary>Writes the validation of a generated member (parameter, query or payload), depending on its type.</summary>
        private void WriteMemberValidation(string name, bool isSimklEnum, string simklEnumTypeName, string simklEnumDefaultValue,
            SpecialType specialType, bool isPathSegment = false)
        {
            if (isSimklEnum)
            {
                _sourceWriter.WriteLine($"if ({name} == {simklEnumTypeName}.{simklEnumDefaultValue})");
                WriteValidationThrow(name, $"{name} must not be {simklEnumDefaultValue}");
            }
            else if (specialType == SpecialType.System_String)
            {
                _sourceWriter.WriteLine($"if (string.IsNullOrWhiteSpace({name}))");
                WriteValidationThrow(name, $"{name} must not be null or empty");

                if (isPathSegment)
                {
                    _sourceWriter.WriteEmptyLine();
                    WriteDotSegmentValidation(name);
                }
            }
            else if (IsIntegerSpecialType(specialType))
            {
                _sourceWriter.WriteLine($"if ({name} == 0)");
                WriteValidationThrow(name, $"{name} must not be zero");
            }
            else
            {
                _sourceWriter.WriteLine($"if ({name} == null)");
                WriteValidationThrow(name, $"{name} must not be null");
            }
        }

        /// <summary>
        /// Whether a required parameter or query needs a validation: Simkl enums must not be their default value, strings not empty,
        /// integers not zero and other types not null. Other special types (<see langword="bool" />, <see cref="DateTime" />, ...)
        /// are value types, which always have a valid value.
        /// </summary>
        private static bool NeedsMemberValidation(bool isSimklEnum, SpecialType specialType)
            => isSimklEnum || specialType is SpecialType.System_String or SpecialType.None || IsIntegerSpecialType(specialType);

        private static bool IsIntegerSpecialType(SpecialType specialType)
            => specialType is SpecialType.System_Int16 or SpecialType.System_Int32 or SpecialType.System_Int64
                or SpecialType.System_UInt16 or SpecialType.System_UInt32 or SpecialType.System_UInt64;

        private void WriteValidationThrow(string memberName, string message)
        {
            _sourceWriter.WriteLine('{');
            _sourceWriter.Indent();
            _sourceWriter.WriteLine($"throw new SimklRequestValidationException(nameof({memberName}), \"{message}\");");
            _sourceWriter.DecrementIndent();
            _sourceWriter.WriteLine('}');
        }

        private static bool IsIntegerTypeName(string valueType) => s_integerTypeNames.Contains(valueType.TrimEnd('?'));

        private static bool IsSimklEnum(string valueType)
        {
            string cleanType = valueType.TrimEnd('?');
            return cleanType.StartsWith("Simkl", StringComparison.Ordinal)
                && !cleanType.Equals("SimklId", StringComparison.Ordinal);
        }

        private void ParseRequestUri()
        {
            var uriPathParser = new UriPathParser(_uriPath);

            _resolvedUriPath = uriPathParser.Parse();
            _uriPlaceHolders.AddRange(uriPathParser.PlaceHolders);
            _hasOptionalPlaceholders = _hasOptionalPlaceholders || uriPathParser.HasOptionalPlaceHolders;
        }

        /// <summary>
        /// Resolves an URI path template like "users/{id}/lists/{list_id?:uint}" into an interpolatable path
        /// and collects its placeholders.
        /// <para>
        /// Placeholder names are converted to PascalCase. A placeholder without type is a string.
        /// '?' marks a placeholder as optional and "!!" marks it as needing verification.
        /// A trailing '/' is removed.
        /// </para>
        /// </summary>
        private sealed class UriPathParser(string uriPath)
        {
            private readonly StringBuilder _output = new(uriPath.Length);
            private UriParserState _state = UriParserState.Default;
            private bool _nextPlaceHolderNameLetterNeedsToBeUppercase;
            private int _placeHolderNameStartPosition = -1;
            private int _placeHolderTypeStartPosition = -1;
            private string _placeHolderName = string.Empty;
            private bool _hasQuestionMark;
            private int _exclamationMarkCount;

            internal List<PlaceHolder> PlaceHolders { get; } = [];

            internal bool HasOptionalPlaceHolders { get; private set; }

            internal string Parse()
            {
                for (int i = 0; i < uriPath.Length; i++)
                {
                    char currentCharacter = uriPath[i];

                    switch (_state)
                    {
                        case UriParserState.ParsingPlaceHolderName:
                            ProcessPlaceHolderNameCharacter(currentCharacter, i);
                            break;
                        case UriParserState.ParsingPlaceHolderType:
                            ProcessPlaceHolderTypeCharacter(currentCharacter, i);
                            break;
                        default:
                            ProcessDefaultCharacter(currentCharacter, i);
                            break;
                    }
                }

                return _output.ToString();
            }

            private void ProcessDefaultCharacter(char currentCharacter, int index)
            {
                if (currentCharacter == '{')
                {
                    _output.Append(currentCharacter);
                    _state = UriParserState.ParsingPlaceHolderName;
                    _placeHolderNameStartPosition = _output.Length;
                    _nextPlaceHolderNameLetterNeedsToBeUppercase = true;
                }
                else if (index != uriPath.Length - 1 || currentCharacter != '/')
                {
                    _output.Append(currentCharacter);
                }
            }

            private void ProcessPlaceHolderNameCharacter(char currentCharacter, int index)
            {
                switch (currentCharacter)
                {
                    case ':':
                        _state = UriParserState.ParsingPlaceHolderType;
                        _placeHolderTypeStartPosition = index + 1;
                        _placeHolderName = TakePlaceHolderName();
                        break;
                    case '_':
                        // Ignore this character, so '_' gets removed from the name.
                        _nextPlaceHolderNameLetterNeedsToBeUppercase = true;
                        break;
                    case '}':
                        // No parameter type defined, use "string" as default.
                        _state = UriParserState.Default;
                        AddPlaceHolder(TakePlaceHolderName(), "string", isOptional: false, needsVerification: false);
                        _output.Append(currentCharacter);
                        break;
                    case '?':
                        _hasQuestionMark = true;
                        break;
                    case '!':
                        _exclamationMarkCount++;
                        break;
                    default:
                        _output.Append(_nextPlaceHolderNameLetterNeedsToBeUppercase ? char.ToUpperInvariant(currentCharacter) : currentCharacter);
                        _nextPlaceHolderNameLetterNeedsToBeUppercase = false;
                        break;
                }
            }

            private void ProcessPlaceHolderTypeCharacter(char currentCharacter, int index)
            {
                // The type itself is not written to the output.
                if (currentCharacter != '}')
                    return;

                string placeHolderType = uriPath.Substring(_placeHolderTypeStartPosition, index - _placeHolderTypeStartPosition);
                _placeHolderTypeStartPosition = -1;

                bool needsVerification = placeHolderType.EndsWith("!!", StringComparison.Ordinal);

                if (needsVerification)
                    placeHolderType = placeHolderType.Substring(0, placeHolderType.Length - 2);

                AddPlaceHolder(_placeHolderName, placeHolderType.TrimEnd('?'), isOptional: placeHolderType.EndsWith("?", StringComparison.Ordinal),
                    needsVerification);

                _output.Append(currentCharacter);
                _state = UriParserState.Default;
                _placeHolderName = string.Empty;
            }

            /// <summary>
            /// Adds a placeholder and writes the conversion of its value. The markers '?' and "!!" can follow its name or its type;
            /// they are reset for the next placeholder.
            /// </summary>
            private void AddPlaceHolder(string name, string valueType, bool isOptional, bool needsVerification)
            {
                isOptional = isOptional || _hasQuestionMark;
                needsVerification = needsVerification || _exclamationMarkCount == 2;
                _hasQuestionMark = false;
                _exclamationMarkCount = 0;
                HasOptionalPlaceHolders = HasOptionalPlaceHolders || isOptional;

                AppendValueConversion(valueType, isOptional);

                PlaceHolders.Add(new PlaceHolder
                {
                    Name = name,
                    // An optional value is nullable, so that the property can be left unset.
                    ValueType = isOptional ? valueType + "?" : valueType,
                    IsRequired = !isOptional,
                    NeedsVerification = needsVerification
                });
            }

            /// <summary>
            /// Writes the conversion of a value into the path: strings are escaped, so they can't add path segments, a query or
            /// a fragment, and other values are formatted independently of the culture of the thread.
            /// </summary>
            private void AppendValueConversion(string valueType, bool isOptional)
            {
                string access = isOptional ? "?." : ".";

                if (IsSimklEnum(valueType))
                    _output.Append(access).Append("AsPathParameter()");
                else if (valueType == "string")
                    _output.Append(access).Append("ToPathSegment()");
                else if (IsIntegerTypeName(valueType))
                    _output.Append(isOptional ? "?" : string.Empty).Append(ToInvariantString);
                else if (valueType == "DateTime")
                    _output.Append(access).Append(ToSimklDateTimeMethodName).Append("()");
                else if (valueType == "bool")
                    _output.Append(access).Append("ToLowerCase()");
            }

            private string TakePlaceHolderName()
            {
                string placeHolderName = _output.ToString(_placeHolderNameStartPosition, _output.Length - _placeHolderNameStartPosition);
                _placeHolderNameStartPosition = -1;
                return placeHolderName;
            }
        }

        private readonly record struct PlaceHolder
        {
            internal required string Name { get; init; }

            internal required string ValueType { get; init; }

            internal required bool IsRequired { get; init; }

            internal required bool NeedsVerification { get; init; }
        }

        private enum UriParserState
        {
            Default,
            ParsingPlaceHolderName,
            ParsingPlaceHolderType
        }
    }
}
