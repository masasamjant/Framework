using System.Text;

namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents EAN-8 barcode generator.
    /// </summary>
    public sealed class Ean8BarcodeGenerator : EanBarcodeGenerator
    {
        private static readonly string[] aValues = { "0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011" };
        private static readonly string[] cValues = { "1110010", "1100110", "1101100", "1000010", "1011100", "1001110", "1010000", "1000100", "1001000", "1110100" };

        /// <summary>
        /// Initializes new instance of the <see cref="Ean8BarcodeGenerator"/> class.
        /// </summary>
        public Ean8BarcodeGenerator()
            : base(BarcodeTypes.EAN8)
        { }

        /// <summary>
        /// Gets the minimum data length.
        /// </summary>
        protected override int MinimumDataLength => 7;

        /// <summary>
        /// Gets the maximum data length.
        /// </summary>
        protected override int MaximumDataLength => 8;

        /// <summary>
        /// Generates a EAN-8 barcode in raster format.
        /// </summary>
        /// <param name="data">The data to encode in the barcode.</param>
        /// <param name="properties">The barcode properties.</param>
        /// <returns>A <see cref="RasterBarcode"/> representing the generated barcode.</returns>
        protected override RasterBarcode GenerateRasterBarcodeImplementation(string data, BarcodeProperties properties)
        {
            string code = GetCode(data);
            string binaryPattern = GetBinaryPattern(code);
            int quietZone = properties.ModuleWidth * 10;
            int width = (binaryPattern.Length * properties.ModuleWidth) + (quietZone * 2);
            int height = properties.Height + 20;
            var pixels = new bool[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[x, y] = false;

                    if (y >= 10 && y < height - 10)
                    {
                        int relativeX = x - quietZone;

                        if (relativeX >= 0 && relativeX < binaryPattern.Length * properties.ModuleWidth)
                        {
                            int patternIndex = relativeX / properties.ModuleWidth;

                            if (binaryPattern[patternIndex] == '1')
                            {
                                bool guardBar = (patternIndex < 3) || (patternIndex >= 31 && patternIndex < 36) || (patternIndex >= 64);
                                if (guardBar || y < properties.Height)
                                    pixels[x, y] = true;
                            }
                        }
                    }
                }
            }

            return new RasterBarcode(width, height, pixels, code, BarcodeType);
        }

        /// <summary>
        /// Generates a EAN-8 barcode in SVG format.
        /// </summary>
        /// <param name="data">The data to encode in the barcode.</param>
        /// <param name="properties">The barcode properties.</param>
        /// <returns>A string containing the SVG representation of the barcode.</returns>
        protected override string GenerateSvgBarcodeImplementation(string data, BarcodeProperties properties)
        {
            string code = GetCode(data);
            string binaryPattern = GetBinaryPattern(code);
            int quietZone = properties.ModuleWidth * 10;
            int barcodeWidth = binaryPattern.Length * properties.ModuleWidth;
            int totalWidth = barcodeWidth + (quietZone * 2);
            int totalHeight = properties.Height + (properties.IncludeLabel ? 30 : 0);
            var builder = new StringBuilder();
            AppendSvgStartElement(builder, totalWidth, totalHeight);
            AppendRectElement(builder, null, null, null, null, properties.BackgroundColor);
            AppendGraphicsStartElement(builder, properties.BarColor, null, null);

            for (int index = 0; index < binaryPattern.Length; index++)
            {
                if (binaryPattern[index] == '1')
                {
                    int x = quietZone + (index * properties.ModuleWidth);
                    bool guardBar = (index < 3) || (index >= 31 && index < 36) || (index >= 64);
                    int barHeight = guardBar ? properties.Height + 10 : properties.Height;
                    AppendRectElement(builder, x, 10, properties.ModuleWidth, barHeight, null);
                }
            }

            AppendGraphicsEndElement(builder);

            if (properties.IncludeLabel)
            {
                int fontSize = properties.ModuleWidth * 4;
                int x;
                int y = properties.Height + 25;

                AppendGraphicsStartElement(builder, properties.BarColor, "Arial, sans-serif", fontSize);

                x = quietZone + (properties.ModuleWidth * 17);
                AppendTextElement(builder, x, y, "middle", code.Substring(0, 4));

                x = quietZone + (properties.ModuleWidth * 50);
                AppendTextElement(builder, x, y, "middle", code.Substring(4, 4));

                AppendGraphicsEndElement(builder);

            }

            AppendSvgEndElement(builder);

            return builder.ToString();
        }

        /// <summary>
        /// Calculates check mark for specified barcode data.
        /// </summary>
        /// <param name="data">The barcode data string.</param>
        /// <returns>A check mark.</returns>
        protected override string CalculateCheckDigit(string data)
        {
            int sum = 0;

            for (int index = 0; index < MinimumDataLength; index++)
            {
                int digit = data[index] - '0';
                sum += (index % 2 == 0) ? digit * 3 : digit;
            }

            int rem = sum % 10;

            return ((rem == 0) ? 0 : 10 - rem).ToString();
        }

        private static string GetBinaryPattern(string code)
        {
            var builder = new StringBuilder();
            builder.Append("101");

            for (int index = 0; index <= 3; index++)
            {
                int digit = code[index] - '0';
                builder.Append(aValues[digit]);
            }

            builder.Append("01010");

            for (int index = 4; index <= 7; index++)
            {
                int digit = code[index] - '0';
                builder.Append(cValues[digit]);
            }

            builder.Append("101");

            return builder.ToString();
        }
    }
}
