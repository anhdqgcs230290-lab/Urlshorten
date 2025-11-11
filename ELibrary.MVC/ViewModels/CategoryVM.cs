using ELibrary.MVC.Common;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ELibrary.MVC.ViewModels
{
    [Bind("Id,Name,Description,Position")]
    public class CategoryVM
    {
        public int Id { get; set; }

        [MaxLength(MaxLengthConfig.TITLE)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(MaxLengthConfig.DESCRIPTION)]
        public string? Description { get; set; }

        public int Position { get; set; }
    }
}
