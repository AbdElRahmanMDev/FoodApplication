namespace Domain.Entities.Common
{
    public enum UserStatus
    {
        Pending = 0,    // Registered but not yet approved
        Approved = 1,   // Admin approved
        Rejected = 2,   // Admin rejected
        Suspended = 3,  // Temporarily blocked
        Deleted = 4     // Removed from system
    }
}
