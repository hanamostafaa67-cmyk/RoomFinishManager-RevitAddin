using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using RoomFinishManager.Models;

namespace RoomFinishManager.Views;

public class DonutChart : FrameworkElement
{
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(DonutChart),
            new FrameworkPropertyMetadata(null, OnItemsSourceChanged));

    private INotifyCollectionChanged? _currentCollection;

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        List<RoomTypeSummaryItem> items = ItemsSource?
            .OfType<RoomTypeSummaryItem>()
            .Where(item => item.Count > 0)
            .ToList() ?? [];

        double size = Math.Min(ActualWidth, ActualHeight);
        Point center = new(ActualWidth / 2, ActualHeight / 2);
        double radius = Math.Max(0, size / 2 - 2);
        double innerRadius = radius * 0.58;

        if (radius <= 0)
        {
            return;
        }

        if (items.Count == 0)
        {
            var emptyPen = new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), Math.Max(8, radius - innerRadius));
            drawingContext.DrawEllipse(null, emptyPen, center, (radius + innerRadius) / 2, (radius + innerRadius) / 2);
            DrawCenterText(drawingContext, center, "0");
            return;
        }

        double total = items.Sum(item => item.Count);
        double startAngle = -90;

        foreach (RoomTypeSummaryItem item in items)
        {
            double sweepAngle = item.Count / total * 360.0;
            Brush brush = CreateBrush(item.Color);
            DrawSlice(drawingContext, center, radius, innerRadius, startAngle, sweepAngle, brush);
            startAngle += sweepAngle;
        }

        DrawCenterText(drawingContext, center, total.ToString("0", CultureInfo.InvariantCulture));
    }

    private static void OnItemsSourceChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        var chart = (DonutChart)dependencyObject;

        if (chart._currentCollection is not null)
        {
            chart._currentCollection.CollectionChanged -= chart.Items_CollectionChanged;
        }

        chart._currentCollection = e.NewValue as INotifyCollectionChanged;

        if (chart._currentCollection is not null)
        {
            chart._currentCollection.CollectionChanged += chart.Items_CollectionChanged;
        }

        chart.InvalidateVisual();
    }

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        InvalidateVisual();
    }

    private static void DrawSlice(
        DrawingContext drawingContext,
        Point center,
        double outerRadius,
        double innerRadius,
        double startAngle,
        double sweepAngle,
        Brush brush)
    {
        if (sweepAngle >= 359.9)
        {
            drawingContext.DrawEllipse(brush, null, center, outerRadius, outerRadius);
            drawingContext.DrawEllipse(Brushes.White, null, center, innerRadius, innerRadius);
            return;
        }

        Point outerStart = PointOnCircle(center, outerRadius, startAngle);
        Point outerEnd = PointOnCircle(center, outerRadius, startAngle + sweepAngle);
        Point innerStart = PointOnCircle(center, innerRadius, startAngle);
        Point innerEnd = PointOnCircle(center, innerRadius, startAngle + sweepAngle);
        bool isLargeArc = sweepAngle > 180;

        var geometry = new StreamGeometry();
        using (StreamGeometryContext context = geometry.Open())
        {
            context.BeginFigure(outerStart, true, true);
            context.ArcTo(outerEnd, new Size(outerRadius, outerRadius), 0, isLargeArc, SweepDirection.Clockwise, true, false);
            context.LineTo(innerEnd, true, false);
            context.ArcTo(innerStart, new Size(innerRadius, innerRadius), 0, isLargeArc, SweepDirection.Counterclockwise, true, false);
        }

        geometry.Freeze();
        drawingContext.DrawGeometry(brush, null, geometry);
    }

    private static Point PointOnCircle(Point center, double radius, double angleDegrees)
    {
        double radians = angleDegrees * Math.PI / 180.0;
        return new Point(
            center.X + radius * Math.Cos(radians),
            center.Y + radius * Math.Sin(radians));
    }

    private static Brush CreateBrush(string colorText)
    {
        try
        {
            var color = (Color)ColorConverter.ConvertFromString(colorText);
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
        catch
        {
            return Brushes.SlateGray;
        }
    }

    private void DrawCenterText(DrawingContext drawingContext, Point center, string text)
    {
        var formattedText = new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface("Segoe UI"),
            12,
            Brushes.Gray,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);

        drawingContext.DrawText(
            formattedText,
            new Point(center.X - formattedText.Width / 2, center.Y - formattedText.Height / 2));
    }
}
