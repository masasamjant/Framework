namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents renderer of <see cref="RasterBarcode"/>.
    /// </summary>
    public interface IRasterBarcodeRenderer
    {
        /// <summary>
        /// Renders specified <see cref="RasterBarcode"/> to <see cref="IBarcodeImage"/> using specified <see cref="BarcodeProperties"/>.
        /// </summary>
        /// <param name="barcode">The raster barcode to render.</param>
        /// <param name="properties">The properties of the barcode.</param>
        /// <returns>The rendered barcode image.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="barcode"/> or <paramref name="properties"/> is <c>null</c>.</exception>
        IBarcodeImage RenderBarcode(RasterBarcode barcode, BarcodeProperties properties);
    }
}
