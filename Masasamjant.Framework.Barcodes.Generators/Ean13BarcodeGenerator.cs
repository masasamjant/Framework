using System.Text;

namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents EAN-13 barcode generator.
    /// </summary>
    public sealed class Ean13BarcodeGenerator : EanBarcodeGenerator
    {
        private static readonly string[] aValues = { "0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011" };
        private static readonly string[] bValues = { "0100111", "0110011", "0011011", "0100001", "0011101", "0111001", "0000101", "0010001", "0001001", "0010111" };
        private static readonly string[] cValues = { "1110010", "1100110", "1101100", "1000010", "1011100", "1001110", "1010000", "1000100", "1001000", "1110100" };
        private static readonly string[] patterns = { "AAAAAA", "AABABB", "AABBAB", "AABBBA", "ABAABB", "ABBAAB", "ABBBAA", "ABABAB", "ABABBA", "ABBABA" };

        /// <summary>
        /// Initializes new instance of the <see cref="Ean13BarcodeGenerator"/> class.
        /// </summary>
        public Ean13BarcodeGenerator()
            : base(BarcodeTypes.EAN13)
        { }

        /// <summary>
        /// Gets the minimum data length.
        /// </summary>
        protected override int MinimumDataLength => 12;

        /// <summary>
        /// Gets the maximum data length.
        /// </summary>
        protected override int MaximumDataLength => 13;

        /// <summary>
        /// Generates a EAN-13 barcode in raster format.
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

            bool[,] pixels = new bool[width, height];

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
                                bool guardBar = (patternIndex < 3) || (patternIndex >= 45 && patternIndex < 50) || (patternIndex >= 92);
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
        /// Generates a EAN-13 barcode in SVG format.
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
                    bool guardBar = (index < 3) || (index >= 45 && index < 50) || (index >= 92);
                    int barHeight = guardBar ? properties.Height + 10 : properties.Height;
                    AppendRectElement(builder, x, 10, properties.ModuleWidth, barHeight, null);
                }
            }

            AppendGraphicsEndElement(builder);

            if (properties.IncludeLabel)
            {
                int fontSize = properties.ModuleWidth * 4;
                AppendGraphicsStartElement(builder, properties.BarColor, "Arial, sans-serif", fontSize);
                
                AppendTextElement(builder, quietZone - (properties.ModuleWidth * 6), properties.Height + 20, "start", code[0].ToString());

                int left = quietZone + (properties.ModuleWidth * 24);
                AppendTextElement(builder, left, properties.Height + 25, "middle", code.Substring(1, 6));

                int right = quietZone + (properties.ModuleWidth * 70);
                AppendTextElement(builder, right, properties.Height + 25, "middle", code.Substring(7, 6));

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
                sum += (index % 2 == 0) ? digit : digit * 3;
            }

            int rem = sum % 10;
            return ((rem == 0) ? 0 : 10 - rem).ToString();
        }

        private static string GetBinaryPattern(string code)
        {
            int firstDigit = code[0] - '0';
            string structure = patterns[firstDigit];

            var builder = new StringBuilder();
            builder.Append("101");

            for (int index = 1; index <= 6; index++)
            {
                int digit = code[index] - '0';
                char table = structure[index - 1];
                builder.Append(table == 'A' ? aValues[digit] : bValues[digit]);
            }

            builder.Append("01010");

            for (int index = 7; index <= 12; index++)
            {
                int digit = code[index] - '0';
                builder.Append(cValues[digit]);
            }

            builder.Append("101");

            return builder.ToString();
        }
    }
}
