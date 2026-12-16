using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GK_Projekt3.Algorithms
{
    public static class CustomImageCreator
    {
        public static WriteableBitmap CreateTestImage()
        {
            const int gradientWidth = 320;
            const int labelWidth = 90;
            const int width = labelWidth + gradientWidth;
            const int height = 360;
            const int steps = 32;
            const int bandsPerColor = 4;
            int bandHeight = height / (3 * bandsPerColor);
            (double r, double g, double b)[] bases = [(1.0, 0.0, 0.0), (0.0, 1.0, 0.0), (0.0, 0.0, 1.0)];
            (double r, double g, double b) whiteRgb = (1.0, 1.0, 1.0);
            string[] labels = ["RGB", "HSV", "Lab", "OKLab"];
            uint[] pixels = new uint[width * height];

            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = 0xFFFFFFFF;

            for (int y = 0; y < height; y++)
            {
                int bandIndex = Math.Min((3 * bandsPerColor) - 1, y / bandHeight);
                int colorIndex = bandIndex / bandsPerColor;
                int spaceIndex = bandIndex % bandsPerColor; // 0=RGB,1=HSV,2=Lab,3=OKLab
                var baseRgb = bases[colorIndex];

                (double c1, double c2, double c3) from = spaceIndex switch
                {
                    0 => baseRgb,
                    1 => RgbToHsv(baseRgb),
                    2 => RgbToLab(baseRgb),
                    _ => RgbToOkLab(baseRgb)
                };
                (double c1, double c2, double c3) to = spaceIndex switch
                {
                    0 => whiteRgb,
                    1 => RgbToHsv(whiteRgb),
                    2 => RgbToLab(whiteRgb),
                    _ => RgbToOkLab(whiteRgb)
                };

                if (spaceIndex == 1)
                    to.c1 = from.c1; // Keep hue constant; white is represented with the same hue and S=0.

                int rowOffset = y * width;
                for (int x = 0; x < gradientWidth; x++)
                {
                    int step = Math.Min(steps - 1, (x * steps) / gradientWidth);
                    double t = step / (double)(steps - 1);

                    double c1 = from.c1 + (to.c1 - from.c1) * t;
                    double c2 = from.c2 + (to.c2 - from.c2) * t;
                    double c3 = from.c3 + (to.c3 - from.c3) * t;

                    (double r, double g, double b) rgb = spaceIndex switch
                    {
                        0 => (c1, c2, c3),
                        1 => HsvToRgb(c1, c2, c3),
                        2 => LabToRgb(c1, c2, c3),
                        _ => OkLabToRgb(c1, c2, c3)
                    };

                    pixels[rowOffset + labelWidth + x] = 0xFF000000 | ((uint)ToByte(rgb.r) << 16) | ((uint)ToByte(rgb.g) << 8) | ToByte(rgb.b);
                }
            }

            WriteableBitmap bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);

            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext dc = visual.RenderOpen())
            {
                dc.DrawImage(bitmap, new Rect(0, 0, width, height));
                Typeface typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
                double dpi = 96;
                for (int i = 0; i < 3 * bandsPerColor; i++)
                {
                    FormattedText text = new FormattedText(
                        labels[i % bandsPerColor],
                        CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,
                        typeface,
                        16,
                        Brushes.Black,
                        dpi);

                    double y = i * bandHeight + (bandHeight - text.Height) / 2;
                    dc.DrawText(text, new System.Windows.Point(8, y));
                }
            }

            RenderTargetBitmap rendered = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rendered.Render(visual);
            return new WriteableBitmap(rendered);
        }

        private static (double h, double s, double v) RgbToHsv((double r, double g, double b) rgb)
        {
            double max = Math.Max(rgb.r, Math.Max(rgb.g, rgb.b));
            double min = Math.Min(rgb.r, Math.Min(rgb.g, rgb.b));
            double delta = max - min;

            double h = 0;
            if (delta > 1e-9)
            {
                if (max == rgb.r)
                    h = 60 * (((rgb.g - rgb.b) / delta) % 6);
                else if (max == rgb.g)
                    h = 60 * (((rgb.b - rgb.r) / delta) + 2);
                else
                    h = 60 * (((rgb.r - rgb.g) / delta) + 4);
            }
            if (h < 0) h += 360;

            double s = max <= 0 ? 0 : delta / max;
            return (h, s, max);
        }

        private static (double r, double g, double b) HsvToRgb(double h, double s, double v)
        {
            h = ((h % 360) + 360) % 360;
            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60.0 % 2) - 1));
            double m = v - c;

            double r1, g1, b1;
            if (h < 60) { r1 = c; g1 = x; b1 = 0; }
            else if (h < 120) { r1 = x; g1 = c; b1 = 0; }
            else if (h < 180) { r1 = 0; g1 = c; b1 = x; }
            else if (h < 240) { r1 = 0; g1 = x; b1 = c; }
            else if (h < 300) { r1 = x; g1 = 0; b1 = c; }
            else { r1 = c; g1 = 0; b1 = x; }

            return (r1 + m, g1 + m, b1 + m);
        }

        private static (double l, double a, double b) RgbToLab((double r, double g, double b) rgb)
        {
            double rr = SrgbToLinear(rgb.r);
            double gg = SrgbToLinear(rgb.g);
            double bb = SrgbToLinear(rgb.b);

            double x = (rr * 0.4124 + gg * 0.3576 + bb * 0.1805) / 0.95047;
            double y = (rr * 0.2126 + gg * 0.7152 + bb * 0.0722) / 1.00000;
            double z = (rr * 0.0193 + gg * 0.1192 + bb * 0.9505) / 1.08883;

            x = LabF(x);
            y = LabF(y);
            z = LabF(z);

            return (116 * y - 16, 500 * (x - y), 200 * (y - z));
        }

        private static (double r, double g, double b) LabToRgb(double l, double a, double b)
        {
            double y = (l + 16.0) / 116.0;
            double x = a / 500.0 + y;
            double z = y - b / 200.0;

            double x3 = x * x * x;
            double y3 = y * y * y;
            double z3 = z * z * z;

            double xr = x3 > 0.008856 ? x3 : (x - 16.0 / 116.0) / 7.787;
            double yr = y3 > 0.008856 ? y3 : (y - 16.0 / 116.0) / 7.787;
            double zr = z3 > 0.008856 ? z3 : (z - 16.0 / 116.0) / 7.787;

            xr *= 0.95047;
            yr *= 1.00000;
            zr *= 1.08883;

            double rr = xr * 3.2406 + yr * -1.5372 + zr * -0.4986;
            double gg = xr * -0.9689 + yr * 1.8758 + zr * 0.0415;
            double bb = xr * 0.0557 + yr * -0.2040 + zr * 1.0570;

            return (LinearToSrgb(rr), LinearToSrgb(gg), LinearToSrgb(bb));
        }

        private static double LabF(double t)
        {
            return t > 0.008856 ? Math.Cbrt(t) : (7.787 * t + 16.0 / 116.0);
        }

        private static (double l, double a, double b) RgbToOkLab((double r, double g, double b) rgb)
        {
            double rr = SrgbToLinear(rgb.r);
            double gg = SrgbToLinear(rgb.g);
            double bb = SrgbToLinear(rgb.b);

            double l = 0.4122214708 * rr + 0.5363325363 * gg + 0.0514459929 * bb;
            double m = 0.2119034982 * rr + 0.6806995451 * gg + 0.1073969566 * bb;
            double s = 0.0883024619 * rr + 0.2817188376 * gg + 0.6299787005 * bb;

            double l_ = Math.Cbrt(l);
            double m_ = Math.Cbrt(m);
            double s_ = Math.Cbrt(s);

            return (
                0.2104542553 * l_ + 0.7936177850 * m_ - 0.0040720468 * s_,
                1.9779984951 * l_ - 2.4285922050 * m_ + 0.4505937099 * s_,
                0.0259040371 * l_ + 0.7827717662 * m_ - 0.8086757660 * s_
            );
        }

        private static (double r, double g, double b) OkLabToRgb(double l, double a, double b)
        {
            double l_ = l + 0.3963377774 * a + 0.2158037573 * b;
            double m_ = l - 0.1055613458 * a - 0.0638541728 * b;
            double s_ = l - 0.0894841775 * a - 1.2914855480 * b;

            double l3 = l_ * l_ * l_;
            double m3 = m_ * m_ * m_;
            double s3 = s_ * s_ * s_;

            double rr = +4.0767416621 * l3 - 3.3077115913 * m3 + 0.2309699292 * s3;
            double gg = -1.2684380046 * l3 + 2.6097574011 * m3 - 0.3413193965 * s3;
            double bb = -0.0041960863 * l3 - 0.7034186147 * m3 + 1.7076147010 * s3;

            return (LinearToSrgb(rr), LinearToSrgb(gg), LinearToSrgb(bb));
        }

        private static double SrgbToLinear(double c)
        {
            c = Math.Clamp(c, 0.0, 1.0);
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        private static double LinearToSrgb(double c)
        {
            c = Math.Clamp(c, 0.0, 1.0);
            return c <= 0.0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1.0 / 2.4) - 0.055;
        }

        private static byte ToByte(double c)
        {
            return (byte)Math.Round(Math.Clamp(c, 0.0, 1.0) * 255.0);
        }
    }
}
