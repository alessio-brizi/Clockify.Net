using Clockify.Net.Models.Users;
using System;

namespace Clockify.Net.Models.TimeEntries
{
    public class ApprovalDtoImpl
    {
        public string Id { get; set; }
        public string WorkspaceId { get; set; }
        public ApprovalCreator Creator { get; set; }
        public ApprovalDateRange DateRange { get; set; }
        public ApprovalOwner Owner { get; set; }
        public ApprovalStatus Status { get; set; }
    }

    public class ApprovalCreator
    {
        public string UserEmail { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    public class ApprovalDateRange
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public class ApprovalOwner
    {
        public Week StartOfWeek { get; set; }
        public string TimeZone { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    public class ApprovalStatus
    {
        public string Note { get; set; }
        public ApprovalState State { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedByUserName { get; set; }
    }

    public enum ApprovalState
    {
        PENDING,
        APPROVED,
        REJECTED,
        ALL
    }
}