using Pictify.Features.Images.Domain;

namespace Pictify.Features.Images.Application;

public record ImageDto{
    public string Label { get; set; } = "";
    public Guid Id { get; set; }

    public ImageDto(Image image){
        Label = image.Label;
        Id = image.Id;
    }
    public ImageDto(){}
}