using System.ComponentModel;
using InventorySystem.Items;

namespace NukeGates;

public class Config
{
	[Description( "Time in seconds before the gates close after the nuke button is pressed." )]
	public float CloseTime { get; set; } = 30.0f;

	[Description( "Time in seconds before the nuke detonates that the gates should re-open. Set to 0 to disable." )]
	public float ReopenTime { get; set; } = 0;

	[Description( "List of keycard itemtypes that can open the gates once they close. Leave blank to disable." )]
	public ItemType[] KeycardWhitelist { get; set; } = [ItemType.KeycardO5];

	[Description( "Whether or not SCPs should be able to open closed gates." )]
    public bool CanScpsLeave { get; set; } = false;

    [Description("Set what gates should be closed. 0 for random, 1 for only Gate A, 2 for only Gate B, 3 for both gates.")]
    public int GateMode { get; set; } = 0;

	[Description( "Whether or not the gates should open if the nuke is cancelled." )]
	public bool OpenAfterCancel { get; set; } = false;
}
