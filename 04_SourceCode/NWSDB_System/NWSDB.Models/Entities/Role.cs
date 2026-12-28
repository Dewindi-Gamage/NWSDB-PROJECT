using System.ComponentModel.DataAnnotations;

namespace NWSDB.Models.Entities
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;
    }
}