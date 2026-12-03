using System.Text.Json.Serialization;

namespace Portfolio.Models;

public class AchievementModel
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Company { get; set; } = "";
    public string Role { get; set; } = "";
    public string Timeframe { get; set; } = "";
    public string? ImpactMetric { get; set; }
    public string? ImpactLabel { get; set; }
    public List<string> Domains { get; set; } = new();
    public List<string> Principles { get; set; } = new();
    public List<string> Technologies { get; set; } = new();
    public string Challenge { get; set; } = "";
    public string Action { get; set; } = "";
    public string Result { get; set; } = "";
    public bool Pin { get; set; } = false;

    [JsonIgnore]
    public string CompanyKey => Company.Contains("DraftKings", StringComparison.OrdinalIgnoreCase)
        ? "draftkings"
        : Company.Contains("Vanderbilt", StringComparison.OrdinalIgnoreCase)
            ? "vumc"
            : Company.Contains("Howmet", StringComparison.OrdinalIgnoreCase)
                ? "howmet"
                : Company.Contains("BASF", StringComparison.OrdinalIgnoreCase)
                    ? "basf"
                    : Company.Contains("Databricks", StringComparison.OrdinalIgnoreCase)
                        ? "databricks"
                        : "default";

    [JsonIgnore]
    public string ShortCompany => CompanyKey switch
    {
        "draftkings" => "DraftKings",
        "vumc" => "VUMC",
        "howmet" => "Howmet",
        "basf" => "BASF",
        "databricks" => "Databricks",
        _ => Company
    };
}
