using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.Versioning;

namespace Masasamjant.Barcodes
{
    /// <summary>
    /// Represents a Windows-specific implementation of <see cref="BitmapBarcodeRenderer"/>.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public sealed class WindowsBitmapBarcodeRenderer : BitmapBarcodeRenderer
    {
        /// <summary>
        /// Renders specified <see cref="RasterBarcode"/> to <see cref="BarcodeBitmap"/> using specified <see cref="BarcodeProperties"/>.
        /// </summary>
        /// <param name="barcode">The raster barcode to render.</param>
        /// <param name="properties">The properties of the barcode.</param>
        /// <returns>The rendered barcode image.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="barcode"/> or <paramref name="properties"/> is <c>null</c>.</exception>
        public override BarcodeBitmap RenderBarcode(RasterBarcode barcode, BarcodeProperties properties)
        {
            ArgumentNullException.ThrowIfNull(barcode);
            ArgumentNullException.ThrowIfNull(properties);

            int textPadding = properties.IncludeLabel ? (properties.ModuleWidth * 8) : 10;
            int totalHeight = barcode.Height + textPadding;
            var bitmap = new Bitmap(barcode.Width, totalHeight);

            using (var gfx = Graphics.FromImage(bitmap))
            {
                DrawBitmap(gfx, barcode, properties);
            }

            return new BarcodeBitmap(bitmap);
        }

        private static void DrawBitmap(Graphics gfx, RasterBarcode barcode, BarcodeProperties properties)
        {
            var backgroundColor = ColorTranslator.FromHtml(properties.BackgroundColor);
            var barColor = ColorTranslator.FromHtml(properties.BarColor);
            gfx.Clear(backgroundColor);
            DrawModules(gfx, barcode, barColor);
            DrawLabel(gfx, barcode, properties, barColor);
        }

        private static void DrawModules(Graphics gfx, RasterBarcode barcode, Color barColor)
        {
            bool[,] pixels = barcode.Pixels;
    
            using (var barBrush = new SolidBrush(barColor))
            {
                for (int y = 0; y < barcode.Height; y++)
                {
                    for (int x = 0; x < barcode.Width; x++)
                    {
                        if (pixels[x, y])
                            gfx.FillRectangle(barBrush, x, y, 1, 1);
                    }
                }
            }
        }

        private static void DrawLabel(Graphics gfx, RasterBarcode barcode, BarcodeProperties properties, Color barColor)
        {
            if (properties.IncludeLabel && !string.IsNullOrEmpty(barcode.Code))
            {
                gfx.SmoothingMode = SmoothingMode.AntiAlias;
                gfx.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                var fontSize = properties.ModuleWidth * 4f;
                using (var font = new Font("Arial", fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
                using (var textBrush = new SolidBrush(barColor))
                {
                    DrawLabelText(gfx, barcode, properties, font, textBrush, barcode.Code);
                }
            }
        }

        private static void DrawLabelText(Graphics gfx, RasterBarcode barcode, BarcodeProperties properties, Font font, Brush brush, string text)
        {
            float y = properties.Height + 2;

            if (string.Equals(barcode.Format, BarcodeTypes.EAN13, StringComparison.OrdinalIgnoreCase))
            {
                int quietZone = properties.ModuleWidth * 10;
                gfx.DrawString(text[0].ToString(), font, brush, quietZone - (properties.ModuleWidth * 6), y);

                string leftText = text.Substring(1, 6);
                float leftPos = quietZone + (properties.ModuleWidth * 24);
                DrawCenteredText(gfx, leftText, font, brush, leftPos, y);

                string rightText = text.Substring(7, 6);
                float rightPos = quietZone + (properties.ModuleWidth * 70);
                DrawCenteredText(gfx, rightText, font, brush, rightPos, y);
            }
            else if (string.Equals(barcode.Format, BarcodeTypes.EAN8, StringComparison.OrdinalIgnoreCase))
            {
                int quietZone = properties.ModuleWidth * 10;

                string leftText = text.Substring(0, 4);
                float leftPos = quietZone + (properties.ModuleWidth * 17);
                DrawCenteredText(gfx, leftText, font, brush, leftPos, y);

                string rightText = text.Substring(4, 4);
                float rightPos = quietZone + (properties.ModuleWidth * 50);
                DrawCenteredText(gfx, rightText, font, brush, rightPos, y);
            }
            else
            {
                // As default behavior draw centered text.
                DrawCenteredText(gfx, text, font, brush, barcode.Width / 2f, y);
            }
        }

        private static void DrawCenteredText(Graphics gfx, string text, Font font, Brush brush, float centerX, float y)
        {
            var textSize = gfx.MeasureString(text, font);
            gfx.DrawString(text, font, brush, centerX - (textSize.Width / 2f), y);
        }
    }
}
