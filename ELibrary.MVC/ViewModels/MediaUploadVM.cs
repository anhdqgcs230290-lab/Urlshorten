using ELibrary.MVC.Common;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ELibrary.MVC.ViewModels
{
    [Bind("MediaFile, Description")]
    public class MediaUploadVM
    {
        public IFormFile MediaFile { get; set; } = null!;

        [MaxLength(MaxLengthConfig.DESCRIPTION)]
        public string? Description { get; set; }
    }
}
