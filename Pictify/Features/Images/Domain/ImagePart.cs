using Pictify.SharedKernel;

namespace Pictify.Features.Images.Domain;

public class ImagePart : BaseEntity<Guid>
{
    public ImagePart(string filePath)
    {
        FilePath = filePath;
    }
    public string FilePath { get; set; }
    public Guid ImageId { get; set; }
}
