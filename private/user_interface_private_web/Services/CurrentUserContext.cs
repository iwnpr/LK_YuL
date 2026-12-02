using legal_persons_lib.Entities;

namespace user_interface_private_web.Services
{
    public class CurrentUserContext
    {
        public int? UserId { get; private set; }
        public string? UserLogin { get; private set; }
        public long? OrganizationId { get; private set; }
        public string? OrganizationName { get; private set; }
        public bool IsAuthenticated => UserId.HasValue;

        public void SetUser(DBUser user)
        {
            UserId = user.Id;
            UserLogin = user.Login;
            OrganizationId = user.Organization.LegalPersonId;
            OrganizationName = user.Organization?.ShortName;
        }
    }
}
