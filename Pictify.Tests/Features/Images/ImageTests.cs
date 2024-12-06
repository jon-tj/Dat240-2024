using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Text.Json;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;

namespace Pictify.Tests.Features.Images;

public class ImageTests
{
    private readonly Mock<ImageUserUpload> _imageUserUploadMock = new();
    
    [Fact]
    public async Task Handle_WhenImageUploadIsNull_ShouldReturnFailureResult()
    {

        // Arrange
        var handler = new ImageUpload.Handler(_imageUserUploadMock.Object);
        var request = new ImageUpload.Request(null!, "guessword", "[]");

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailed);
        Assert.Contains(result.Errors, e=> e.Message == "Image is required.");
    }

    [Fact]
    public async Task Handle_WhenImageUploadIsEmpty_ShouldReturnFailureResult()
    {
        // Arrange
        var formFileMock = new Mock<IFormFile>();
        formFileMock.Setup(f => f.Length).Returns(0);

        var handler = new ImageUpload.Handler(_imageUserUploadMock.Object);
        var request = new ImageUpload.Request(formFileMock.Object, "guessword", "[]");

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailed);
        Assert.Contains(result.Errors, e => e.Message == "Image is required.");
    }

    [Fact]
    public async Task Handle_WhenImageGuesswordIsEmpty_ShouldReturnFailureResult()
    {
        // Arrange
         // Arrange
        var image = new Image<Rgba32>(100, 100); // Create a blank 100x100 image
        using var stream = new MemoryStream();
        await image.SaveAsPngAsync(stream); // Save the image as PNG to the stream
        stream.Seek(0, SeekOrigin.Begin); // Reset stream position to the beginning

        var formFileMock = new Mock<IFormFile>();
        formFileMock.Setup(f => f.Length).Returns(stream.Length);
        formFileMock.Setup(f => f.OpenReadStream()).Returns(stream);

        var handler = new ImageUpload.Handler(_imageUserUploadMock.Object);
        _imageUserUploadMock
            .Setup(u => u.SaveImagePartsAsync(It.IsAny<List<Image<Rgba32>>>(), It.IsAny<string>()))
            .ReturnsAsync(new ImageDto { Id = Guid.NewGuid() });

        var request = new ImageUpload.Request(formFileMock.Object, "", "[]");

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailed);
        Assert.Contains(result.Errors, e => e.Message == "Image guessword is required.");
    }

    [Fact]
    public async Task Handle_WhenNoShapesProvided_ShouldSliceImageAutomatically()
    {
        // Arrange
        var image = new Image<Rgba32>(100, 100); // Create a blank 100x100 image
        using var stream = new MemoryStream();
        await image.SaveAsPngAsync(stream); // Save the image as PNG to the stream
        stream.Seek(0, SeekOrigin.Begin); // Reset stream position to the beginning

        var formFileMock = new Mock<IFormFile>();
        formFileMock.Setup(f => f.Length).Returns(stream.Length);
        formFileMock.Setup(f => f.OpenReadStream()).Returns(stream);

        var handler = new ImageUpload.Handler(_imageUserUploadMock.Object);
        _imageUserUploadMock
            .Setup(u => u.SaveImagePartsAsync(It.IsAny<List<Image<Rgba32>>>(), It.IsAny<string>()))
            .ReturnsAsync(new ImageDto { Id = Guid.NewGuid() });

        var request = new ImageUpload.Request(formFileMock.Object, "guessword", "[]");

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        _imageUserUploadMock.Verify(u => u.SaveImagePartsAsync(It.IsAny<List<Image<Rgba32>>>(), "guessword"), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenShapesProvided_ShouldSliceImageBasedOnShapes()
    {
        // Arrange
        var image = new Image<Rgba32>(200, 200); // Create a blank 200x200 image
        using var stream = new MemoryStream();
        await image.SaveAsPngAsync(stream); // Save the image as PNG to the stream
        stream.Seek(0, SeekOrigin.Begin); // Reset stream position to the beginning

        var formFileMock = new Mock<IFormFile>();
        formFileMock.Setup(f => f.Length).Returns(stream.Length);
        formFileMock.Setup(f => f.OpenReadStream()).Returns(stream);

        // Example input of what is sent from the client for manual image cutting
        var shapes = new List<object>
        {
            new { shape = new List<object> {
                new { Y = 0, X = 0, Width = 2 },
                new { Y = 0, X = 10, Width = 5 },
                new { Y = 1, X = 0, Width = 15 },
                new { Y = 2, X = 0, Width = 20 }
            }},
            new { shape = new List<object> {
                new { Y = 0, x = 15, Width = 10 },
                new { Y = 0, x = 15, Width = 15 },
                new { Y = 1, x = 15, Width = 20 },
            }}
        };

        var shapesJson = JsonSerializer.Serialize(shapes);

        var handler = new ImageUpload.Handler(_imageUserUploadMock.Object);
        _imageUserUploadMock
            .Setup(u => u.SaveImagePartsAsync(It.IsAny<List<Image<Rgba32>>>(), It.IsAny<string>()))
            .ReturnsAsync(new ImageDto { Id = Guid.NewGuid() });

        var request = new ImageUpload.Request(formFileMock.Object, "guessword", shapesJson);

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        _imageUserUploadMock.Verify(
            u => u.SaveImagePartsAsync(It.Is<List<Image<Rgba32>>>(images => images.Count == 3), "guessword"),
            Times.Once);
    }
}