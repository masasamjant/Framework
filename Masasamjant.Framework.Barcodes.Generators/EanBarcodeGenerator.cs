using System.Text;

namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents abstract EAN barcode generator.
    /// </summary>
    public abstract class EanBarcodeGenerator : BarcodeGenerator
    {
        /// <summary>
        /// Initializes new instance of the <see cref="EanBarcodeGenerator"/> class.
        /// </summary>
        /// <param name="barcodeType">The type of the EAN barcode.</param>
        /// <exception cref="ArgumentException">If <paramref name="barcodeType"/> is not a valid EAN barcode type.</exception>
        protected EanBarcodeGenerator(string barcodeType)
            : base(barcodeType)
        {
            if (!barcodeType.Equals(BarcodeTypes.EAN8, StringComparison.OrdinalIgnoreCase) && 
                !barcodeType.Equals(BarcodeTypes.EAN13, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Invalid barcode type '{barcodeType}' for EAN barcode generator.", nameof(barcodeType));
        }

        /// <summary>
        /// Gets the minimum data length.
        /// </summary>
        protected abstract int MinimumDataLength { get; }

        /// <summary>
        /// Gets the maximum data length.
        /// </summary>
        protected abstract int MaximumDataLength { get; }

        /// <summary>
        /// Generates a EAN barcode in raster format.
        /// </summary>
        /// <param name="data">The data to encode in the barcode.</param>
        /// <param name="properties">The barcode properties.</param>
        /// <returns>A <see cref="RasterBarcode"/> representing the generated barcode.</returns>
        /// <exception cref="ArgumentNullException">
        /// If <paramref name="data"/> is <c>null</c>, empty or only whitespace.
        /// -or-
        /// If <paramref name="properties"/> is <c>null</c>.
        /// </exception>
        /// <exception cref="ArgumentException">If <paramref name="data"/> is not valid barcode data.</exception>
        public override sealed RasterBarcode GenerateRasterBarcode(string data, BarcodeProperties properties)
        {
            ValidateBarcodeData(data);
            return GenerateRasterBarcodeImplementation(data, properties);
        }

        /// <summary>
        /// Generates a EAN barcode in SVG format.
        /// </summary>
        /// <param name="data">The data to encode in the barcode.</param>
        /// <param name="properties">The barcode properties.</param>
        /// <returns>A string containing the SVG representation of the barcode.</returns>
        /// <exception cref="ArgumentNullException">
        /// If <paramref name="data"/> is <c>null</c>, empty or only whitespace.
        /// -or-
        /// If <paramref name="properties"/> is <c>null</c>.
        /// </exception>
        /// <exception cref="ArgumentException">If <paramref name="data"/> is not valid barcode data.</exception>
        public override sealed string GenerateSvgBarcode(string data, BarcodeProperties properties)
        {
            ValidateBarcodeData(data);
            return GenerateSvgBarcodeImplementation(data, properties);
        }

        /// <summary>
        /// Derived classes must override to generate a EAN barcode in raster format.
        /// </summary>
        /// <param name="data">The data to encode in the barcode.</param>
        /// <param name="properties">The barcode properties.</param>
        /// <returns>A <see cref="RasterBarcode"/> representing the generated barcode.</returns>
        protected abstract RasterBarcode GenerateRasterBarcodeImplementation(string data, BarcodeProperties properties);

        /// <summary>
        /// Derived classes must override to generate a EAN barcode in SVG format.
        /// </summary>
        /// <param name="data">The data to encode in the barcode.</param>
        /// <param name="properties">The barcode properties.</param>
        /// <returns>A string containing the SVG representation of the barcode.</returns>
        protected abstract string GenerateSvgBarcodeImplementation(string data, BarcodeProperties properties);

        /// <summary>
        /// Gets code with check mark.
        /// </summary>
        /// <param name="data">The data with or without check mark.</param>
        /// <returns>A <paramref name="data"/> with check mark.</returns>
        protected string GetCode(string data)
            => data.Length == MinimumDataLength ? data + CalculateCheckDigit(data) : data;

        /// <summary>
        /// Derived classes must override to calculate check mark for specified barcode data.
        /// </summary>
        /// <param name="data">The barcode data string.</param>
        /// <returns>A check mark.</returns>
        protected abstract string CalculateCheckDigit(string data);

        /// <summary>
        /// Validates specified barcode data.
        /// </summary>
        /// <param name="data">The barcode data string.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="data"/> is <c>null</c>, empty or only whitespace.</exception>
        /// <exception cref="ArgumentException">If <paramref name="data"/> is not valid barcode data.</exception>
        private void ValidateBarcodeData(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                throw new ArgumentNullException(nameof(data), "The data is null, empty or only whitespace.");

            if (data.Length < MinimumDataLength || data.Length > MaximumDataLength)
                throw new ArgumentException($"The data length is not valid for {BarcodeType} barcode. The data must be between {MinimumDataLength} and {MaximumDataLength} digits long.", nameof(data));

            if (!long.TryParse(data, out var result) || result < 0)
                throw new ArgumentException($"The data contains non-numeric characters. {BarcodeType} barcode data must be numeric.", nameof(data));
        }

        /// <summary>
        /// Appends opening <c>svg</c> element to specified string builder.
        /// </summary>
        /// <param name="builder">The string builder.</param>
        /// <param name="totalHeight">The total height.</param>
        /// <param name="totalWidth">The total width.</param>
        protected static void AppendSvgStartElement(StringBuilder builder, int totalHeight, int totalWidth)
        {
            ValidateIsPositive(totalWidth, nameof(totalWidth));
            ValidateIsPositive(totalHeight, nameof(totalHeight));
            builder.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{totalWidth}\" height=\"{totalHeight}\" viewBox=\"0 0 {totalWidth} {totalHeight}\">");
        }
        /// <summary>
        /// Appends closing <c>svg</c> element to specified string builder.
        /// </summary>
        /// <param name="builder">The string builder.</param>
        protected static void AppendSvgEndElement(StringBuilder builder)
            => builder.AppendLine("</svg>");

        /// <summary>
        /// Appends opening <g> element to the specified string builder.
        /// </summary>
        /// <param name="builder">The string builder.</param>
        /// <param name="fill">The fill value or <c>null</c> to omit the attribute.</param>
        /// <param name="fontFamily">The font family value or <c>null</c> to omit the attribute.</param>
        /// <param name="fontSize">The font size to write as the font-size attribute when non-negative, or <c>null</c> to omit the attribute.</param>
        protected static void AppendGraphicsStartElement(StringBuilder builder, string? fill, string? fontFamily, int? fontSize)
        {
            ValidateIsPositive(fontSize, nameof(fontSize));

            builder.Append("<g");
            
            if (fill != null)
                builder.Append($" fill=\"{fill}\"");
            
            if (fontFamily != null)
                builder.Append($" font-family=\"{fontFamily}\"");

            if (fontSize != null)
                builder.Append($" font-size=\"{fontSize}\"");

            builder.Append('>');
            builder.Append(Environment.NewLine);
        }

        /// <summary>
        /// Appends closing <c>g</c> element to specified string builder.
        /// </summary>
        /// <param name="builder">The string builder.</param>
        protected static void AppendGraphicsEndElement(StringBuilder builder)
            => builder.AppendLine("</g>");

        /// <summary>
        /// Appends <c>rect</c>-element to specified string builder.
        /// </summary>
        /// <param name="builder">The string builder.</param>
        /// <param name="x">X axis value or <c>null</c> to omit the attribute.</param>
        /// <param name="y">Y axis value or <c>null</c> to omit the attribute.</param>
        /// <param name="width">The width or <c>null</c> to use 100%.</param>
        /// <param name="height">The height or <c>null</c> to use 100%.</param>
        /// <param name="fill">The fill value or <c>null</c> to omit the attribute.</param>
        protected static void AppendRectElement(StringBuilder builder, int? x, int? y, int? width, int? height, string? fill)
        {
            ValidateIsPositive(width, nameof(width));
            ValidateIsPositive(height, nameof(height));

            builder.Append("<rect");

            if (width != null)
                builder.Append($" width=\"{width}\"");
            else
                builder.Append(" width=\"100%\"");

            if (height != null)
                builder.Append($" height=\"{height}\"");
            else
                builder.Append(" height=\"100%\"");

            if (x != null)
                builder.Append($" x=\"{x}\"");

            if (y != null)
                builder.Append($" y=\"{y}\"");

            if (fill != null)
                builder.Append($" fill=\"{fill}\"");

            builder.Append(" />");
            builder.Append(Environment.NewLine);
        }

        /// <summary>
        /// Appends <c>text</c>-element to specified string builder.
        /// </summary>
        /// <param name="builder">The string builder.</param>
        /// <param name="x">X axis value.</param>
        /// <param name="y">Y axis value.</param>
        /// <param name="anchor">The anchor value.</param>
        /// <param name="text">The text.</param>
        protected static void AppendTextElement(StringBuilder builder, int x, int y, string anchor, string text)
        {
            builder.AppendLine($"<text x=\"{x}\" y=\"{y}\" text-anchor=\"{anchor}\">{text}</text>");
        }

        private static void ValidateIsPositive(int? value, string paramName)
        {
            if (value.HasValue && value.Value < 0)
                throw new ArgumentOutOfRangeException(paramName, value, "The value must be positive.");
        }
    }
}
