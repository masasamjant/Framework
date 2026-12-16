namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents <see cref="IBarcodeGenerator"/> that support generating barcode in raster format.
    /// </summary>
    public interface IRasterBarcodeGenerator : IBarcodeGenerator
    {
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
        RasterBarcode GenerateRasterBarcode(string data, BarcodeProperties properties);
    }
}
