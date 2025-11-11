using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELibrary.MVC.ViewModels
{
    //public int Id { get; set; }

    //[MaxLength(MaxLengthConfig.ORIGINAL_URL)]
    //public string OriginalUrl { get; set; } = string.Empty;

    //[MaxLength(MaxLengthConfig.SHORT_CODE)]
    //public string ShortCode { get; set; } = string.Empty;
    //public DateTime CreatedAt { get; set; }
    //public DateTime? ExpiredAt { get; set; }
    //public bool IsActive { get; set; }

    // ===== SIMPLIFIED CREATE URL VIEW MODEL =====
    public class CreateUrlViewModel
    {
        [Required(ErrorMessage = "Please enter a URL to shorten")]
        [Display(Name = "Enter your URL")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string OriginalUrl { get; set; }
    }

    // ===== URL RESULT VIEW MODEL =====
    public class UrlResultViewModel
    {
        public int Id { get; set; }
        public string OriginalUrl { get; set; }
        public string ShortCode { get; set; }
        public string ShortUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ClickCount { get; set; }
        public string QrCodePath { get; set; }
    }

    // ===== URL LIST VIEW MODEL =====
    public class UrlListViewModel
    {
        public List<UrlItemViewModel> Urls { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
    }

    public class UrlItemViewModel
    {
        public int Id { get; set; }
        public string OriginalUrl { get; set; }
        public string ShortCode { get; set; }
        public string ShortUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int ClickCount { get; set; }
    }

    // ===== URL DETAILS VIEW MODEL =====
    public class UrlDetailsViewModel
    {
        public int Id { get; set; }
        public string OriginalUrl { get; set; }
        public string ShortCode { get; set; }
        public string ShortUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int ClickCount { get; set; }
        public double AverageClicksPerDay { get; set; }
        public int DaysSinceCreation { get; set; }
    }
}