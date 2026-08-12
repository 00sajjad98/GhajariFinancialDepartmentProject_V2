using GhajariFinancialDepartmentProject.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IImageUploadService
    {
        bool CheckContentImage(IFormFile file);
        Task CreateMainImageAsync(string address, IFormFile file);
        public void CreateThumbnailImage(string sourcePath, string targetPath);
        string GenerateImageNameWithFormat(IFormFile file);
        string PhotoPath(ImageType imageType, ImageFolders imageFolders, string imageName);
        bool DeletePhoto(ImageType imageType, ImageFolders imageFolders, string imageName);
    }
}
