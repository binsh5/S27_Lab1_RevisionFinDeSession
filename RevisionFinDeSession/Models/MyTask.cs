using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        [Required(ErrorMessage = "NameRequired")]
        [Length(4, 64, ErrorMessage = "NameLength")]
        public string Name { get; set; }

        [DisplayName("Comments")]
        [Required(ErrorMessage = "CommentsRequired")]
        [Length(10, 1024, ErrorMessage = "CommentsLength")]
        public string Comments { get; set; }

        [DisplayName("CompletionDate")]
        public DateTime? CompletionDate { get; set; }

        [DisplayName("Project")]
        public int ProjectId { get; set; }

        [ValidateNever]
        [DisplayName("Project")]
        public Project Project { get; set; }
    }
}
