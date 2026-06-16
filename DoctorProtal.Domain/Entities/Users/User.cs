using DocPortal.Domain.Entities.Common;

namespace DoctorPortal.Domain.Entities.Users
{
    public class User:BaseEntity
    {
        public string FullName {  get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
    }
}
