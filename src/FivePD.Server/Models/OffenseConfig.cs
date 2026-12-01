namespace FivePD.Server.Models;

/// <summary>
/// Describes a server-configurable criminal charge or traffic citation.
/// </summary>
public class OffenseConfig
{
    /// <summary>Gets or sets the stable numeric identifier used by MDT dropdowns.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the statute or short code.</summary>
    public string Code { get; set; }

    /// <summary>Gets or sets the display name.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the offense category.</summary>
    public string Category { get; set; }

    /// <summary>Gets or sets the default fine amount.</summary>
    public int Fine { get; set; }

    /// <summary>Gets or sets the scheduled-fine surcharge percentage (citations only).</summary>
    public int SurchargePercent { get; set; } = 15;

    /// <summary>Gets or sets the scheduled-violation court cost (citations only).</summary>
    public int CourtCost { get; set; } = 55;

    /// <summary>Gets or sets the suggested jail term in minutes.</summary>
    public int JailTimeMinutes { get; set; }

    /// <summary>Gets or sets whether this offense is available for selection.</summary>
    public bool Enabled { get; set; } = true;
}
