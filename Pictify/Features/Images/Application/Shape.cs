namespace Pictify.Features.Images.Application;

public class Shapes
{
    public List<LeftmostCorners> LeftmostCorners { get; set; } = [];
}

public class LeftmostCorners
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
}