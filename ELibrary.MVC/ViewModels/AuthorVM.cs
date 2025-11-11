using ELibrary.MVC.Common;
using ELibrary.MVC.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ELibrary.MVC.ViewModels
{
    [Bind("Id,FullName,Gender,Email,Phone,Address")]
    public class AuthorVM
    {
        public int Id { get; set; }

        [MaxLength(MaxLengthConfig.FULL_NAME)]
        public string FullName { get; set; } = string.Empty;

        public int Gender { get; set; }

        [MaxLength(MaxLengthConfig.EMAIL)]
        public string? Email { get; set; }

        [MaxLength(MaxLengthConfig.PHONE)]
        public string? Phone { get; set; }

        [MaxLength(MaxLengthConfig.ADDRESS)]
        public string? Address { get; set; }

    }
}
