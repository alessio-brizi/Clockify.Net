using System;

namespace Clockify.Net.Models.Approvals
{
    public class ApprovalRequest
    {
        public ApprovalPeriod? Period { get; set; }
        public DateTime PeriodStart { get; set; }
    }

    public enum ApprovalPeriod
    {
        WEEKLY,
        MONTHLY
    }
}