using System.Text.Json.Serialization;

namespace RepairIT.Shared.Repairs;

[JsonConverter(typeof(JsonStringEnumConverter<RepairType>))]
public enum RepairType
{
    Diagnostic,
    WindowsReinstallation,
    FullCleaning,
    ScreenReplacement,
    SsdReplacement,
    RamReplacement,
    BatteryReplacement,
    VirusRemoval,
    DataRecovery,
}
