using Pictify.SharedKernel;

namespace Pictify.Features.Images.Domain;

public class Image: BaseEntity<Guid>
{
    public Image(string label, string imageFolder)
    {
        Label = label;
        ImageFolder = imageFolder;
    }
    
    public string Label { get; set; }
    public string ImageFolder { get; set; }
    private List<ImagePart> _imageParts { get; set; } = [];

    public IEnumerable<ImagePart> ImageParts => _imageParts.AsReadOnly();
    
    public void AddImagePart(string? filePath)
    {
        _imageParts.Add(new ImagePart(filePath));
    }
}


public class ImagePart : BaseEntity<Guid>
{
    public ImagePart(string filePath)
    {
        FilePath = filePath;
    }
    public string FilePath { get; set; }
}