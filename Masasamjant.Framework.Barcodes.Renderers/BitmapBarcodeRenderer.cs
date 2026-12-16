namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents abstract barcode renderer that renders <see cref="RasterBarcode"/> to <see cref="BarcodeBitmap"/>.
    /// </summary>
    public abstract class BitmapBarcodeRenderer : IRasterBarcodeRenderer
    {
        /// <summary>
        /// Renders specified <see cref="RasterBarcode"/> to <see cref="BarcodeBitmap"/> using specified <see cref="BarcodeProperties"/>.
        /// </summary>
        /// <param name="barcode">The raster barcode to render.</param>
        /// <param name="properties">The properties of the barcode.</param>
        /// <returns>The rendered barcode image.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="barcode"/> or <paramref name="properties"/> is <c>null</c>.</exception>
        public abstract BarcodeBitmap RenderBarcode(RasterBarcode barcode, BarcodeProperties properties);

        IBarcodeImage IRasterBarcodeRenderer.RenderBarcode(RasterBarcode barcode, BarcodeProperties properties)
        {
            return RenderBarcode(barcode, properties);
        }
    }
}
