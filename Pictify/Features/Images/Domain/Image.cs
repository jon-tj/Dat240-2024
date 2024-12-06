using Pictify.SharedKernel;

namespace Pictify.Features.Images.Domain;

/// <summary>
/// Represents an image in the Images domain.
/// </summary>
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
        if (string.IsNullOrEmpty(filePath))
        {
            throw new ArgumentNullException(nameof(filePath), "File path cannot be null or empty.");
        }
        _imageParts.Add(new ImagePart(filePath));
    }
}
