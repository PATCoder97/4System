using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Winform4System.DataAccess.Entities
{
    [Table("hr_EmployeeDetails")]
    public sealed class EmployeeDetails
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EmployeeProfileId { get; set; }

        [Column(TypeName = "date")]
        public DateTime? BirthDate { get; set; }

        [StringLength(1)]
        public string Gender { get; set; }

        [StringLength(50)]
        public string CitizenId { get; set; }

        [StringLength(100)]
        public string Nationality { get; set; }

        [StringLength(300)]
        public string HomeAddress { get; set; }

        [StringLength(30)]
        public string PersonalPhone { get; set; }

        [StringLength(30)]
        public string FamilyPhone { get; set; }

        [StringLength(30)]
        public string EducationLevelCode { get; set; }

        [StringLength(200)]
        public string SchoolName { get; set; }

        [Column(TypeName = "date")]
        public DateTime? JobEffectiveDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? PlannedResignDate { get; set; }

        [StringLength(100)]
        public string ComputerName { get; set; }

        [StringLength(45)]
        public string IpAddress { get; set; }
    }
}
