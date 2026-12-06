using System.ComponentModel.DataAnnotations;

namespace DiscussionBoard.Models
{
    public class CreateForumModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(10000)]
        public string Description {get; set;} = string.Empty;
    }
}
