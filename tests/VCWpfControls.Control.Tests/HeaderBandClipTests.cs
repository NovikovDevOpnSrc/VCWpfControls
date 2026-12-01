using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using VCWpfControls.Control.Tests.Infrastructure;
using VCWpfControls.Grid;
using Xunit;

namespace VCWpfControls.Control.Tests;

/// <summary>
/// Column headers arranged beyond the viewport (their slots total wider than the grid)
/// must never PAINT beyond the grid: the headers presenter is a SIBLING of the scroll
/// host, so nothing else clipped it — caption fragments leaked past the grid edge when
/// the grid was embedded in a collapsible panel (user report, Split &amp; Collapse page).
/// The presenter now carries ClipToBounds.
/// </summary>
public sealed class HeaderBandClipTests
{
    [StaFact]
    public void HeadersBeyondViewport_NeverPaintPastTheGridEdge()
    {
        var grid = new GridControl
        {
            Width = 260, // far below the total column width
            Height = 220,
            AutoGenerateColumns = true,
            RowHeight = 26,
        };
        grid.ItemsSource = new ObservableCollection<TestModels.Employee>(TestModels.CreateEmployees(6));
        var window = TestWindowHost.Show(grid);
        TestWindowHost.Pump();
        try
        {
            // sanity: the columns really do total wider than the grid (else nothing to clip)
            var totalWidth = grid.Layout.TotalWidth;
            Assert.True(totalWidth > grid.ActualWidth + 40, $"expected overflowing columns, total={totalWidth}, grid={grid.ActualWidth}");

            var width = (int)grid.ActualWidth;
            var height = (int)grid.ActualHeight;
            var visual = new DrawingVisual();
            using (var ctx = visual.RenderOpen())
            {
                ctx.DrawRectangle(new VisualBrush(grid), null, new Rect(0, 0, width, height));
            }

            var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var pixels = new byte[width * height * 4];
            bitmap.CopyPixels(pixels, width * 4, 0);

            // The header band is the top ~40px. In the RIGHTMOST 6px column of the
            // render there must be no glyph pixels — anything painted at the very edge
            // (and beyond, which the render cannot even show) is a leak.
            int edgeInk = 0, bandInk = 0;
            for (var y = 0; y < 44; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var i = (y * width + x) * 4;
                    var lum = (pixels[i] * 11 + pixels[i + 1] * 59 + pixels[i + 2] * 30) / 100;
                    if (lum < 140 && pixels[i + 3] > 100)
                    {
                        bandInk++;
                        if (x >= width - 6)
                        {
                            edgeInk++;
                        }
                    }
                }
            }

            Assert.True(bandInk > 100, $"the header band must paint (control), got {bandInk}");
            Assert.True(edgeInk == 0, $"{edgeInk} glyph pixels touch the right edge — headers leak past the viewport");
        }
        finally
        {
            window.Close();
        }
    }
}
