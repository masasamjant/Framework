namespace Masasamjant.Text
{
    /// <summary>
    /// Represents HTML named color string like "red", "blue", "green", etc.
    /// </summary>
    public sealed class HtmlNamedColorString : IHtmlColorString, IEquatable<HtmlNamedColorString>
    {
        /// <summary>
        /// Initializes new instance of the <see cref="HtmlNamedColorString"/> class.
        /// </summary>
        /// <param name="value">The HTML named color string value.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="value"/> is <c>null</c>, empty or only whitespace.</exception>
        /// <exception cref="ArgumentException">If <paramref name="value"/> is not a valid HTML named color string.</exception>
        public HtmlNamedColorString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(value), "The value is null, empty or only whitespace.");

            if (!HtmlColorStrings.IsNamedColor(value))
                throw new ArgumentException("The value is not a valid HTML named color string.", nameof(value));

            Value = value.ToLowerInvariant();
        }

        /// <summary>
        /// Gets the HTML color string value in lowercase.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Check if specified value is valid HTML named color string.
        /// </summary>
        /// <param name="value">The value to check.</param>
        /// <returns><c>true</c> if the value is a valid HTML named color string; otherwise, <c>false</c>.</returns>
        public static bool IsHtmlNamedColorString(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            
            return HtmlColorStrings.IsNamedColor(value);
        }

        /// <summary>
        /// Check if other <see cref="HtmlNamedColorString"/> is equal to this instance meaning they have same value.
        /// </summary>
        /// <remarks>Comparison is case-insensitive.</remarks>
        /// <param name="other">The other <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <returns><c>true</c> if the other <see cref="HtmlNamedColorString"/> is equal to this instance; otherwise, <c>false</c>.</returns>
        public bool Equals(HtmlNamedColorString? other)
        {
            if (other is null)
                return false;

            return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Check if object instance is <see cref="HtmlNamedColorString"/> and equal to this instance meaning they have same value.
        /// </summary>
        /// <param name="obj">The object to compare.</param>
        /// <returns><c>true</c> if the object is a <see cref="HtmlNamedColorString"/> and equal to this instance; otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            return Equals(obj as HtmlNamedColorString);
        }

        /// <summary>
        /// Gets hash code for this instance.
        /// </summary>
        /// <returns>A hash code.</returns>
        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        /// <summary>
        /// Gets the string presentation of the <see cref="HtmlNamedColorString"/> instance.
        /// </summary>
        /// <returns>A <see cref="Value"/>.</returns>
        public override string ToString()
        {
            return Value;
        }

        /// <summary>
        /// Gets the <see cref="HtmlHexColorString"/> matching this named color string.
        /// </summary>
        /// <returns>A <see cref="HtmlHexColorString"/> that match this named color.</returns>
        /// <exception cref="NotSupportedException">If there is not hex match.</exception>
        public HtmlHexColorString ToHexColor()
        {
            var hex = HtmlColorStrings.GetHexFromName(Value);
            
            if (hex is null)
                throw new NotSupportedException($"The named color '{Value}' does not have a corresponding hex value.");

            return new HtmlHexColorString(hex);
        }

        /// <summary>
        /// Compare two <see cref="HtmlNamedColorString"/> instance for equality.
        /// </summary>
        /// <param name="left">The left <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <param name="right">The right <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <returns><c>true</c> if the two <see cref="HtmlNamedColorString"/> instances are equal; otherwise, <c>false</c>.</returns>
        public static bool operator ==(HtmlNamedColorString? left, HtmlNamedColorString? right)
        {
            if (left is null)
                return right is null;

            return left.Equals(right);
        }

        /// <summary>
        /// Compare two <see cref="HtmlNamedColorString"/> instance for inequality.
        /// </summary>
        /// <param name="left">The left <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <param name="right">The right <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <returns><c>true</c> if the two <see cref="HtmlNamedColorString"/> instances are not equal; otherwise, <c>false</c>.</returns>
        public static bool operator !=(HtmlNamedColorString? left, HtmlNamedColorString? right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Convert <see cref="HtmlNamedColorString"/> to <see cref="string"/>.
        /// </summary>
        /// <param name="color">The <see cref="HtmlNamedColorString"/> to convert.</param>
        public static implicit operator string?(HtmlNamedColorString? color)
        {
            if (color is  null)
                return null;

            return color.Value;
        }
    }
}
