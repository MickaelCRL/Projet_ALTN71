using System.Text.Json.Serialization;

namespace RepairIT.Shared.Repairs;

[JsonConverter(typeof(JsonStringEnumConverter<RepairStatus>))]
public enum RepairStatus
{
    Pending,
    Diagnostic,
    InProgress,
    Completed,
    Delivered,
    Cancelled,
}
