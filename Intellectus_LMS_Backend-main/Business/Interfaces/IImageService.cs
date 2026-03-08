using Business.Models;
using Domain.DTOs.Forms;

namespace Business.Interfaces;

public interface IImageService
{
    Task<ImageServiceResult> ProcessImageAsync(ImageFormData metadata);
    Task<ImageServiceResult> SaveImageAsync(ImageFormData formData);
    Task<ImageServiceResult> DeleteImageAsync(string imageId);
}