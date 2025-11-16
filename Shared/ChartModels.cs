namespace SaasMVP.Shared;

public class ChartData
{
    public List<string> Labels { get; set; } = new();
    public List<ChartDataset> Datasets { get; set; } = new();
}

public class ChartDataset
{
    public string Label { get; set; } = string.Empty;
    public List<double> Data { get; set; } = new();
    public string? BorderColor { get; set; }
    public string? BackgroundColor { get; set; }
    public bool Fill { get; set; } = false;
    public double? BorderWidth { get; set; } = 2;
    public double? Tension { get; set; } = 0.4;
    public string? PointBackgroundColor { get; set; }
    public string? PointBorderColor { get; set; }
    public double? PointRadius { get; set; } = 0;
}

public class ChartOptions
{
    public bool Responsive { get; set; } = true;
    public bool MaintainAspectRatio { get; set; } = false;
    public ChartPlugins? Plugins { get; set; }
    public ChartScales? Scales { get; set; }
    public ChartInteraction? Interaction { get; set; }
}

public class ChartPlugins
{
    public ChartLegend? Legend { get; set; }
    public ChartTooltip? Tooltip { get; set; }
}

public class ChartLegend
{
    public bool Display { get; set; } = true;
    public string? Position { get; set; } = "top";
}

public class ChartTooltip
{
    public bool Enabled { get; set; } = true;
    public string? Mode { get; set; } = "index";
}

public class ChartScales
{
    public ChartAxis? Y { get; set; }
    public ChartAxis? X { get; set; }
}

public class ChartAxis
{
    public bool Display { get; set; } = true;
    public ChartAxisTicks? Ticks { get; set; }
    public ChartAxisGrid? Grid { get; set; }
}

public class ChartAxisTicks
{
    public bool Display { get; set; } = true;
}

public class ChartAxisGrid
{
    public bool Display { get; set; } = true;
    public string? Color { get; set; }
}

public class ChartInteraction
{
    public string? Mode { get; set; } = "nearest";
    public string? Intersect { get; set; } = "false";
}



