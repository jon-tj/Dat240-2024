using Pictify.SharedKernel;

namespace Pictify.Features.Images.Domain;

/// <summary>
/// Represents an image part of an image in the Images domain.
/// </summary>
public class ImagePart : BaseEntity<Guid>
{
    public ImagePart(string filePath)
    {
        FilePath = filePath;
    }
    public string FilePath { get; set; }
    public Guid ImageId { get; set; }
}
