using System.ComponentModel;
using Exiled.API.Interfaces;

namespace NukeGates;

public sealed class Config : IConfig
{
	[Description( "Indicates whether the plugin is enabled or not" )]
	public bool IsEnabled { get; set; } = true;

	[Description( "Whether or not debug messages should be shown in the console." )]
	public bool Debug { get; set; } = false;

	[Description( "Time in seconds before the gates close after the nuke button is pressed." )]
	public float CloseTime { get; set; } = 30.0f;

	[Description( "Time in seconds before the nuke detonates that the gates should re-open. Set to 0 to disable." )]
	public float ReopenTime { get; set; } = 0;

	[Description( "List of keycard itemtypes that can open the gates once they close. Leave blank to disable." )]
	public ItemType[] KeycardWhitelist { get; set; } = { ItemType.KeycardO5 };

	[Description( "Whether or not SCPs should be able to open closed gates." )]
    public bool CanScpsLeave { get; set; } = false;

    [Description("Set what gates should be closed. 0 for random, 1 for only Gate A, 2 for only Gate B, 3 for both gates.")]
    public int GateMode { get; set; } = 3;
}
