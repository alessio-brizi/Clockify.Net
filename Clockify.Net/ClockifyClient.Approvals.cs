using Clockify.Net.Models;
using Clockify.Net.Models.Approvals;
using Clockify.Net.Models.TimeEntries;
using RestSharp;
using System;
using System.Threading.Tasks;

namespace Clockify.Net
{
    public partial class ClockifyClient
    {
        /// <summary>
        /// Retrieve custom fields for a project on workspace. See Clockify docs for query params explanation.
        /// </summary>
        public async Task<Response<ApprovalDtoImpl>> SubmitApprovalForOthers(string workspaceId,
            string userId, ApprovalRequest approvalRequest)
        {
            if (string.IsNullOrEmpty(workspaceId))
            {
                throw new ArgumentNullException(nameof(workspaceId));
            }

            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentNullException(nameof(userId));
            }
            if (approvalRequest == null)
            {
                throw new ArgumentNullException(nameof(approvalRequest));
            }

            if (approvalRequest.Period == null)
            {
                throw new ArgumentNullException(nameof(approvalRequest.Period));
            }

            if (approvalRequest.PeriodStart == null)
            {
                throw new ArgumentNullException(nameof(approvalRequest.PeriodStart));
            }

            var request = new RestRequest($"workspaces/{workspaceId}/approval-requests/users/{userId}", Method.Post);
            request.AddJsonBody(approvalRequest);
            return Response<ApprovalDtoImpl>.FromRestResponse(await _client.ExecutePostAsync<ApprovalDtoImpl>(request)
                .ConfigureAwait(false));
        }
    }
}
