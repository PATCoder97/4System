using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Winform4System.DataAccess.Entities
{
    [Table("hr_EducationLevel")]
    public sealed class EducationLevel
    {
        [Key, StringLength(30)]
        public string EducationLevelCode { get; set; }

        [Required, StringLength(100)]
        public string DisplayName { get; set; }

        [Required, StringLength(100)]
        public string LegacyLabel { get; set; }

        public int SortOrder { get; set; }
    }
}
