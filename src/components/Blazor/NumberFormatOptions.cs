namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// The options used to format numbers, mirroring the browser <c>Intl.NumberFormatOptions</c>.
    /// Currently used for the thumb and tick label values of <see cref="IgbSlider{TValue}"/> and <see cref="IgbRangeSlider{TValue}"/>.
    /// </summary>
    public partial class IgbNumberFormatOptions : BaseJsonSerializable
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "NumberFormatOptions"; } }

        private string? _compactDisplay;

        /// <summary>
        /// The form of the compact notation, either <c>short</c> or <c>long</c>. Applies only when
        /// <see cref="Notation"/> is <c>compact</c>.
        /// </summary>
        public string? CompactDisplay
        {
            get { return this._compactDisplay; }
            set
            {
                if (this._compactDisplay != value || !IsPropDirty("CompactDisplay"))
                {
                    MarkPropDirty("CompactDisplay");
                }
                this._compactDisplay = value;

            }
        }
        private string? _currency;

        /// <summary>
        /// The currency used in currency formatting, given as an ISO 4217 currency code.
        /// </summary>
        public string? Currency
        {
            get { return this._currency; }
            set
            {
                if (this._currency != value || !IsPropDirty("Currency"))
                {
                    MarkPropDirty("Currency");
                }
                this._currency = value;

            }
        }
        private string? _currencyDisplay;

        /// <summary>
        /// How the currency is shown, one of <c>symbol</c>, <c>narrowSymbol</c>, <c>code</c> or
        /// <c>name</c>.
        /// </summary>
        public string? CurrencyDisplay
        {
            get { return this._currencyDisplay; }
            set
            {
                if (this._currencyDisplay != value || !IsPropDirty("CurrencyDisplay"))
                {
                    MarkPropDirty("CurrencyDisplay");
                }
                this._currencyDisplay = value;

            }
        }
        private string? _currencySign;

        /// <summary>
        /// How negative currency amounts are rendered, either <c>standard</c> or <c>accounting</c>.
        /// </summary>
        public string? CurrencySign
        {
            get { return this._currencySign; }
            set
            {
                if (this._currencySign != value || !IsPropDirty("CurrencySign"))
                {
                    MarkPropDirty("CurrencySign");
                }
                this._currencySign = value;

            }
        }
        private string? _localeMatcher;

        /// <summary>
        /// The locale matching algorithm, either <c>lookup</c> or <c>best fit</c>.
        /// </summary>
        public string? LocaleMatcher
        {
            get { return this._localeMatcher; }
            set
            {
                if (this._localeMatcher != value || !IsPropDirty("LocaleMatcher"))
                {
                    MarkPropDirty("LocaleMatcher");
                }
                this._localeMatcher = value;

            }
        }
        private string? _notation;

        /// <summary>
        /// The formatting notation, one of <c>standard</c>, <c>scientific</c>, <c>engineering</c> or
        /// <c>compact</c>.
        /// </summary>
        public string? Notation
        {
            get { return this._notation; }
            set
            {
                if (this._notation != value || !IsPropDirty("Notation"))
                {
                    MarkPropDirty("Notation");
                }
                this._notation = value;

            }
        }
        private string? _numberingSystem;

        /// <summary>
        /// The numbering system used to render the digits.
        /// </summary>
        public string? NumberingSystem
        {
            get { return this._numberingSystem; }
            set
            {
                if (this._numberingSystem != value || !IsPropDirty("NumberingSystem"))
                {
                    MarkPropDirty("NumberingSystem");
                }
                this._numberingSystem = value;

            }
        }
        private string? _signDisplay;

        /// <summary>
        /// When the sign is shown, one of <c>auto</c>, <c>never</c>, <c>always</c> or
        /// <c>exceptZero</c>.
        /// </summary>
        public string? SignDisplay
        {
            get { return this._signDisplay; }
            set
            {
                if (this._signDisplay != value || !IsPropDirty("SignDisplay"))
                {
                    MarkPropDirty("SignDisplay");
                }
                this._signDisplay = value;

            }
        }
        private string? _style;

        /// <summary>
        /// The formatting style, one of <c>decimal</c>, <c>currency</c>, <c>percent</c> or
        /// <c>unit</c>.
        /// </summary>
        public string? Style
        {
            get { return this._style; }
            set
            {
                if (this._style != value || !IsPropDirty("Style"))
                {
                    MarkPropDirty("Style");
                }
                this._style = value;

            }
        }
        private string? _unit;

        /// <summary>
        /// The unit used when <see cref="Style"/> is <c>unit</c>.
        /// </summary>
        public string? Unit
        {
            get { return this._unit; }
            set
            {
                if (this._unit != value || !IsPropDirty("Unit"))
                {
                    MarkPropDirty("Unit");
                }
                this._unit = value;

            }
        }
        private string? _unitDisplay;

        /// <summary>
        /// How the unit is shown, one of <c>short</c>, <c>narrow</c> or <c>long</c>.
        /// </summary>
        public string? UnitDisplay
        {
            get { return this._unitDisplay; }
            set
            {
                if (this._unitDisplay != value || !IsPropDirty("UnitDisplay"))
                {
                    MarkPropDirty("UnitDisplay");
                }
                this._unitDisplay = value;

            }
        }
        private NumberFormatGrouping _useGrouping = NumberFormatGrouping.Auto;

        /// <summary>
        /// When grouping separators, such as thousands separators, are used.
        /// </summary>
        public NumberFormatGrouping UseGrouping
        {
            get { return this._useGrouping; }
            set
            {
                if (this._useGrouping != value || !IsPropDirty("UseGrouping"))
                {
                    MarkPropDirty("UseGrouping");
                }
                this._useGrouping = value;

            }
        }
        private int? _minimumIntegerDigits;

        /// <summary>
        /// The minimum number of integer digits to use.
        /// </summary>
        public int? MinimumIntegerDigits
        {
            get { return this._minimumIntegerDigits; }
            set
            {
                if (this._minimumIntegerDigits != value || !IsPropDirty("MinimumIntegerDigits"))
                {
                    MarkPropDirty("MinimumIntegerDigits");
                }
                this._minimumIntegerDigits = value;

            }
        }
        private int? _minimumFractionDigits;

        /// <summary>
        /// The minimum number of fraction digits to use.
        /// </summary>
        public int? MinimumFractionDigits
        {
            get { return this._minimumFractionDigits; }
            set
            {
                if (this._minimumFractionDigits != value || !IsPropDirty("MinimumFractionDigits"))
                {
                    MarkPropDirty("MinimumFractionDigits");
                }
                this._minimumFractionDigits = value;

            }
        }
        private int? _maximumFractionDigits;

        /// <summary>
        /// The maximum number of fraction digits to use.
        /// </summary>
        public int? MaximumFractionDigits
        {
            get { return this._maximumFractionDigits; }
            set
            {
                if (this._maximumFractionDigits != value || !IsPropDirty("MaximumFractionDigits"))
                {
                    MarkPropDirty("MaximumFractionDigits");
                }
                this._maximumFractionDigits = value;

            }
        }
        private int? _minimumSignificantDigits;

        /// <summary>
        /// The minimum number of significant digits to use.
        /// </summary>
        public int? MinimumSignificantDigits
        {
            get { return this._minimumSignificantDigits; }
            set
            {
                if (this._minimumSignificantDigits != value || !IsPropDirty("MinimumSignificantDigits"))
                {
                    MarkPropDirty("MinimumSignificantDigits");
                }
                this._minimumSignificantDigits = value;

            }
        }
        private int? _maximumSignificantDigits;

        /// <summary>
        /// The maximum number of significant digits to use.
        /// </summary>
        public int? MaximumSignificantDigits
        {
            get { return this._maximumSignificantDigits; }
            set
            {
                if (this._maximumSignificantDigits != value || !IsPropDirty("MaximumSignificantDigits"))
                {
                    MarkPropDirty("MaximumSignificantDigits");
                }
                this._maximumSignificantDigits = value;

            }
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("CompactDisplay"))
            { ser.AddStringProp("compactDisplay", this._compactDisplay); }
            if (IsPropDirty("Currency"))
            { ser.AddStringProp("currency", this._currency); }
            if (IsPropDirty("CurrencyDisplay"))
            { ser.AddStringProp("currencyDisplay", this._currencyDisplay); }
            if (IsPropDirty("CurrencySign"))
            { ser.AddStringProp("currencySign", this._currencySign); }
            if (IsPropDirty("LocaleMatcher"))
            { ser.AddStringProp("localeMatcher", this._localeMatcher); }
            if (IsPropDirty("Notation"))
            { ser.AddStringProp("notation", this._notation); }
            if (IsPropDirty("NumberingSystem"))
            { ser.AddStringProp("numberingSystem", this._numberingSystem); }
            if (IsPropDirty("SignDisplay"))
            { ser.AddStringProp("signDisplay", this._signDisplay); }
            if (IsPropDirty("Style"))
            { ser.AddStringProp("style", this._style); }
            if (IsPropDirty("Unit"))
            { ser.AddStringProp("unit", this._unit); }
            if (IsPropDirty("UnitDisplay"))
            { ser.AddStringProp("unitDisplay", this._unitDisplay); }
            if (IsPropDirty("UseGrouping"))
            {
                // Intl takes false to disable grouping; the string "false" falls back to "auto".
                if (this._useGrouping == NumberFormatGrouping.Never)
                { ser.AddBooleanProp("useGrouping", false); }
                else
                { ser.AddEnumProp("useGrouping", this._useGrouping); }
            }
            if (IsPropDirty("MinimumIntegerDigits"))
            { ser.AddNumberProp("minimumIntegerDigits", this._minimumIntegerDigits); }
            if (IsPropDirty("MinimumFractionDigits"))
            { ser.AddNumberProp("minimumFractionDigits", this._minimumFractionDigits); }
            if (IsPropDirty("MaximumFractionDigits"))
            { ser.AddNumberProp("maximumFractionDigits", this._maximumFractionDigits); }
            if (IsPropDirty("MinimumSignificantDigits"))
            { ser.AddNumberProp("minimumSignificantDigits", this._minimumSignificantDigits); }
            if (IsPropDirty("MaximumSignificantDigits"))
            { ser.AddNumberProp("maximumSignificantDigits", this._maximumSignificantDigits); }

        }

        /// <inheritdoc />
        internal override void ToEventJson(IgbComponentBase control, Dictionary<string, object?> args)
        {
            base.ToEventJson(control, args);

            if (IsPropDirty("CompactDisplay"))
            { args["compactDisplay"] = this._compactDisplay; }
            if (IsPropDirty("Currency"))
            { args["currency"] = this._currency; }
            if (IsPropDirty("CurrencyDisplay"))
            { args["currencyDisplay"] = this._currencyDisplay; }
            if (IsPropDirty("CurrencySign"))
            { args["currencySign"] = this._currencySign; }
            if (IsPropDirty("LocaleMatcher"))
            { args["localeMatcher"] = this._localeMatcher; }
            if (IsPropDirty("Notation"))
            { args["notation"] = this._notation; }
            if (IsPropDirty("NumberingSystem"))
            { args["numberingSystem"] = this._numberingSystem; }
            if (IsPropDirty("SignDisplay"))
            { args["signDisplay"] = this._signDisplay; }
            if (IsPropDirty("Style"))
            { args["style"] = this._style; }
            if (IsPropDirty("Unit"))
            { args["unit"] = this._unit; }
            if (IsPropDirty("UnitDisplay"))
            { args["unitDisplay"] = this._unitDisplay; }
            if (IsPropDirty("UseGrouping"))
            { args["useGrouping"] = this._useGrouping == NumberFormatGrouping.Never ? (object?)false : EnumToString(this._useGrouping); }
            if (IsPropDirty("MinimumIntegerDigits"))
            { args["minimumIntegerDigits"] = this._minimumIntegerDigits?.ToString(); }
            if (IsPropDirty("MinimumFractionDigits"))
            { args["minimumFractionDigits"] = this._minimumFractionDigits?.ToString(); }
            if (IsPropDirty("MaximumFractionDigits"))
            { args["maximumFractionDigits"] = this._maximumFractionDigits?.ToString(); }
            if (IsPropDirty("MinimumSignificantDigits"))
            { args["minimumSignificantDigits"] = this._minimumSignificantDigits?.ToString(); }
            if (IsPropDirty("MaximumSignificantDigits"))
            { args["maximumSignificantDigits"] = this._maximumSignificantDigits?.ToString(); }

        }

        /// <inheritdoc />
        internal override void FromEventJson(IgbComponentBase control, Dictionary<string, object?>? args)
        {
            base.FromEventJson(control, args);
            this.SuppressParentNotify = true;

            if (args != null && args.TryGetValue("compactDisplay", out var compactDisplayObj))
            { this.CompactDisplay = ReturnToString(compactDisplayObj); }
            if (args != null && args.TryGetValue("currency", out var currencyObj))
            { this.Currency = ReturnToString(currencyObj); }
            if (args != null && args.TryGetValue("currencyDisplay", out var currencyDisplayObj))
            { this.CurrencyDisplay = ReturnToString(currencyDisplayObj); }
            if (args != null && args.TryGetValue("currencySign", out var currencySignObj))
            { this.CurrencySign = ReturnToString(currencySignObj); }
            if (args != null && args.TryGetValue("localeMatcher", out var localeMatcherObj))
            { this.LocaleMatcher = ReturnToString(localeMatcherObj); }
            if (args != null && args.TryGetValue("notation", out var notationObj))
            { this.Notation = ReturnToString(notationObj); }
            if (args != null && args.TryGetValue("numberingSystem", out var numberingSystemObj))
            { this.NumberingSystem = ReturnToString(numberingSystemObj); }
            if (args != null && args.TryGetValue("signDisplay", out var signDisplayObj))
            { this.SignDisplay = ReturnToString(signDisplayObj); }
            if (args != null && args.TryGetValue("style", out var styleObj))
            { this.Style = ReturnToString(styleObj); }
            if (args != null && args.TryGetValue("unit", out var unitObj))
            { this.Unit = ReturnToString(unitObj); }
            if (args != null && args.TryGetValue("unitDisplay", out var unitDisplayObj))
            { this.UnitDisplay = ReturnToString(unitDisplayObj); }
            if (args != null && args.TryGetValue("useGrouping", out var useGroupingObj))
            {
                this.UseGrouping = ConvertReturnValue(useGroupingObj) switch
                {
                    true => NumberFormatGrouping.Always,
                    false => NumberFormatGrouping.Never,
                    _ => StringToEnum<NumberFormatGrouping>(useGroupingObj),
                };
            }
            if (args != null && args.TryGetValue("minimumIntegerDigits", out var minimumIntegerDigitsObj))
            { this.MinimumIntegerDigits = ConvertReturnValue(minimumIntegerDigitsObj) is null ? null : ReturnToInt(minimumIntegerDigitsObj); }
            if (args != null && args.TryGetValue("minimumFractionDigits", out var minimumFractionDigitsObj))
            { this.MinimumFractionDigits = ConvertReturnValue(minimumFractionDigitsObj) is null ? null : ReturnToInt(minimumFractionDigitsObj); }
            if (args != null && args.TryGetValue("maximumFractionDigits", out var maximumFractionDigitsObj))
            { this.MaximumFractionDigits = ConvertReturnValue(maximumFractionDigitsObj) is null ? null : ReturnToInt(maximumFractionDigitsObj); }
            if (args != null && args.TryGetValue("minimumSignificantDigits", out var minimumSignificantDigitsObj))
            { this.MinimumSignificantDigits = ConvertReturnValue(minimumSignificantDigitsObj) is null ? null : ReturnToInt(minimumSignificantDigitsObj); }
            if (args != null && args.TryGetValue("maximumSignificantDigits", out var maximumSignificantDigitsObj))
            { this.MaximumSignificantDigits = ConvertReturnValue(maximumSignificantDigitsObj) is null ? null : ReturnToInt(maximumSignificantDigitsObj); }

            this.SuppressParentNotify = false;
        }

    }
}
