using Clockify.Net.Models.Reports;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Clockify.Net.Models.Projects
{
    public class CustomFieldDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Placeholder { get; set; }
        public string[] AllowedValues { get; set; }
        public string WorkspaceDefaultValue { get; set; }
        public bool OnlyAdminCanEdit { get; set; }
        public bool Required { get; set; }
        public CustomFieldStatus Status { get; set; }
        public GroupType EntityType { get; set; }
        [JsonProperty("projectDefaultValues")]
        public CustomFieldValue[] Values { get; set; }
    }

    public class CustomFieldValue
    {
        public string ProjectId { get; set; }
        public string Value { get; set; }
        public CustomFieldStatus Status { get; set; }

    }

    public enum CustomFieldStatus
    {
        [EnumMember(Value = "INVISIBLE")]
        Invisible
    }
}