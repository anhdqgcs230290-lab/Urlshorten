using ELibrary.MVC.Common;
using System.ComponentModel.DataAnnotations;

namespace ELibrary.MVC.ViewModels
{
    public class MediumVM
    {
        public int Id { get; set; }

        //[MaxLength(MaxLengthConfig.TITLE)]
        public string Name { get; set; } = string.Empty;

        //[MaxLength(MaxLengthConfig.DESCRIPTION)]
        public string? Description { get; set; }

        //[MaxLength(MaxLengthConfig.FILE_NAME)]
        public string FileName { get; set; } = string.Empty;

        //[MaxLength(MaxLengthConfig.EXTENSION)]
        public string Extension { get; set; } = string.Empty;
    }
}
