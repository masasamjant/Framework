namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents abstract barcode generator that implements <see cref="IRasterBarcodeGenerator"/> and <see cref="ISvgBarcodeGenerator"/> interfaces.
    /// </summary>
    public abstract class BarcodeGenerator : IRasterBarcodeGenerator, ISvgBarcodeGenerator, IBarcodeGenerator
    {
        /// <summary>
        /// Initializes new instance of the <see cref="BarcodeGenerator"/> class.
        /// </summary>
        /// <param name="barcodeType">The type of the barcode.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="barcodeType"/> is <c>null</c>, empty, or consists only of white-space characters.</exception>
        protected BarcodeGenerator(string barcodeType)
        {
            if (string.IsNullOrWhiteSpace(barcodeType))
                throw new ArgumentNullException(nameof(barcodeType), "The barcode type is null, empty or only whitespace.");

            BarcodeType = barcodeType;
        }

        /// <summary>
        /// Gets the barcode type.
        /// </summary>
        public string BarcodeType { get; }

        /// <summary>
        /// Generates a barcode in raster format.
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
        public abstract RasterBarcode GenerateRasterBarcode(string data, BarcodeProperties properties);

        /// <summary>
        /// Generates a barcode in SVG format.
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
        public abstract string GenerateSvgBarcode(string data, BarcodeProperties properties);
    }
}
