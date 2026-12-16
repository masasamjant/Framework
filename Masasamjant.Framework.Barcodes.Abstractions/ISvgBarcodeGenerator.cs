namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents <see cref="IBarcodeGenerator"/> that support generating barcode in SVG format.
    /// </summary>
    public interface ISvgBarcodeGenerator : IBarcodeGenerator
    {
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
        string GenerateSvgBarcode(string data, BarcodeProperties properties);
    }
}
