namespace Pictify.Features.Images.Application.Services;

public interface IImageCsvProcessor
{
    Task ProcessCsvAsync(string labelMapping, string imageMapping);
}