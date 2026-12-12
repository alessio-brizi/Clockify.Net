using Clockify.Net.Models;
using Clockify.Net.Models.Projects;
using RestSharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Clockify.Net
{
    public partial class ClockifyClient
    {
        /// <summary>
        /// Retrieve custom fields for a project on workspace. See Clockify docs for query params explanation.
        /// </summary>
        public async Task<Response<List<CustomFieldDto>>> GetCustomFieldsForProject(string workspaceId,
            string projectId)
        {
            var request = new RestRequest($"workspaces/{workspaceId}/projects/{projectId}/custom-fields");
            return Response<List<CustomFieldDto>>.FromRestResponse(await _client.ExecuteGetAsync<List<CustomFieldDto>>(request).ConfigureAwait(false));
        }
    }
}
