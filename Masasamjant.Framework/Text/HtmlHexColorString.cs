namespace Masasamjant.Text
{
    /// <summary>
    /// Represents HTML color hex string like #RRGGBB or #RRGGBBAA.
    /// </summary>
    public sealed class HtmlHexColorString : IHtmlColorString, IEquatable<HtmlHexColorString>
    {
        /// <summary>
        /// Initializes new instance of the <see cref="HtmlHexColorString"/> class.
        /// </summary>
        /// <param name="value">The HTML hex color string value.</param>
        /// <param name="named">If set to <c>true</c>, only consider named HTML colors; <c>false</c>, otherwise.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="value"/> is <c>null</c>, empty or only whitespace.</exception>
        /// <exception cref="ArgumentException">If <paramref name="value"/> is not a valid HTML hex color string.</exception>
        public HtmlHexColorString(string value, bool named = false)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(value), "The value is null, empty or only whitespace.");

            if (!HtmlColorStrings.IsHexColor(value, named))    
                throw new ArgumentException("The value is not a valid HTML hex color string.", nameof(value));

            Value = value.ToUpperInvariant();
        }

        /// <summary>
        /// Gets the HTML color string value in uppercase.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Check if specified value is valid HTML hex color string.
        /// </summary>
        /// <param name="value">The value to check.</param>
        /// <param name="named">If set to <c>true</c>, only consider named HTML colors; <c>false</c>, otherwise.</param>
        /// <returns><c>true</c> if the value is a valid HTML hex color string; otherwise, <c>false</c>.</returns>
        public static bool IsHtmlHexColorString(string? value, bool named = false)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 4)
                return false;

            return HtmlColorStrings.IsHexColor(value, named);
        }

        /// <summary>
        /// Check if other <see cref="HtmlHexColorString"/> is equal to this instance meaning they have same value.
        /// </summary>
        /// <remarks>Comparison is case-insensitive.</remarks>
        /// <param name="other">The other <see cref="HtmlHexColorString"/> to compare.</param>
        /// <returns><c>true</c> if the other <see cref="HtmlHexColorString"/> is equal to this instance; otherwise, <c>false</c>.</returns>
        public bool Equals(HtmlHexColorString? other)
        {
            if (other is null)
                return false;

            return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Check if object instance is <see cref="HtmlHexColorString"/> and equal to this instance meaning they have same value.
        /// </summary>
        /// <param name="obj">The object to compare.</param>
        /// <returns><c>true</c> if the object is a <see cref="HtmlHexColorString"/> and equal to this instance; otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            return Equals(obj as HtmlHexColorString);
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
        /// Gets the string presentation of the <see cref="HtmlHexColorString"/> instance.
        /// </summary>
        /// <returns>A <see cref="Value"/>.</returns>
        public override string ToString()
        {
            return Value;
        }

        /// <summary>
        /// Gets the <see cref="HtmlNamedColorString"/> matching this hex color string.
        /// </summary>
        /// <returns>A <see cref="HtmlNamedColorString"/> that match this hex.</returns>
        /// <exception cref="NotSupportedException">If there is not named match.</exception>
        public HtmlNamedColorString ToNamedColor()
        {
            var name = HtmlColorStrings.GetNameFromHex(Value);
            
            if (name is null)
                throw new NotSupportedException($"The hex color '{Value}' does not have a corresponding named color.");
            
            return new HtmlNamedColorString(name);
        }

        /// <summary>
        /// Compare two <see cref="HtmlNamedColorString"/> instance for equality.
        /// </summary>
        /// <param name="left">The left <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <param name="right">The right <see cref="HtmlNamedColorString"/> to compare.</param>
        /// <returns><c>true</c> if the two <see cref="HtmlNamedColorString"/> instances are equal; otherwise, <c>false</c>.</returns>
        public static bool operator ==(HtmlHexColorString? left, HtmlHexColorString? right)
        {
            if (left is null)
                return right is null;
            
            return left.Equals(right);
        }

        /// <summary>
        /// Compare two <see cref="HtmlHexColorString"/> instance for inequality.
        /// </summary>
        /// <param name="left">The left <see cref="HtmlHexColorString"/> to compare.</param>
        /// <param name="right">The right <see cref="HtmlHexColorString"/> to compare.</param>
        /// <returns><c>true</c> if the two <see cref="HtmlHexColorString"/> instances are not equal; otherwise, <c>false</c>.</returns>
        public static bool operator !=(HtmlHexColorString? left, HtmlHexColorString? right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Convert <see cref="HtmlHexColorString"/> to <see cref="string"/>.
        /// </summary>
        /// <param name="color">The <see cref="HtmlHexColorString"/> to convert.</param>
        public static implicit operator string?(HtmlHexColorString? color)
        {
            if (color is null)
                return null;

            return color.Value;
        }
    }
}
