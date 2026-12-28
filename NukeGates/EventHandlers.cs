using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.WarheadEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Enums;
using LabApi.Features.Wrappers;
using MEC;
using static NukeGates.NukeGates;

namespace NukeGates;

public class EventHandlers : CustomEventsHandler
{
	public void OpenGates()
	{
		var gateA = Door.Get( DoorName.EzGateA );
		var gateB = Door.Get( DoorName.EzGateB );
		var checkpointB = Door.Get( "EZ_GATE_B_CHECKPOINT" ); // Doesn't have an enum value yet
		gateA?.IsOpened = true;
		gateB?.IsOpened = true;
		checkpointB?.IsOpened = true;
	}

	public void CloseGates()
	{
		var gateA = Door.Get( DoorName.EzGateA );
		var gateB = Door.Get( DoorName.EzGateB );
		var checkpointB = Door.Get( "EZ_GATE_B_CHECKPOINT" );
		int mode = Instance.Config.GateMode;
		if ( mode == 0 )
			mode = UnityEngine.Random.Range( 1, 5 );
		switch ( mode )
		{
			case 1:
				gateA?.IsOpened = false;
				break;
			case 2:
				gateB?.IsOpened = false;
				checkpointB?.IsOpened = false;
				break;
			case 3:
				gateA?.IsOpened = false;
				gateB?.IsOpened = false;
				checkpointB?.IsOpened = false;
				break;
			default:
				// 25% chance to not do anything
				break;
		}
	}

	public override void OnWarheadStarted( WarheadStartedEventArgs ev )
	{
		Timing.CallDelayed( Instance.Config.CloseTime, () => {
			if ( Warhead.IsDetonationInProgress )
				CloseGates();
		} );
		if ( Instance.Config.ReopenTime > 0 )
		{
			Timing.CallDelayed( Warhead.DetonationTime - Instance.Config.ReopenTime, () => {
				if ( Warhead.IsDetonationInProgress )
					OpenGates();
			} );
		}
	}

	public override void OnWarheadStopped( WarheadStoppedEventArgs ev )
	{
		if ( Instance.Config.OpenAfterCancel )
		{
			var gateA = Door.Get( DoorName.EzGateA );
			var gateB = Door.Get( DoorName.EzGateB );
			gateA?.IsOpened = true;
			gateB?.IsOpened = true;
		}
	}

	public override void OnPlayerInteractingDoor( PlayerInteractingDoorEventArgs ev )
	{
		bool isGate = ev.Door.DoorName == DoorName.EzGateA || ev.Door.DoorName == DoorName.EzGateB || ev.Door.NameTag == "EZ_GATE_B_CHECKPOINT";
		if ( ev.Player.IsSCP && Instance.Config.CanScpsLeave && Warhead.IsDetonationInProgress && isGate )
		{
			ev.IsAllowed = true;
			return;
		}
		if ( Warhead.IsDetonationInProgress && isGate && Instance.Config.KeycardWhitelist.Length > 0 && ev.Player.CurrentItem != null )
		{
			if ( !Instance.Config.KeycardWhitelist.Contains( ev.Player.CurrentItem.Type ) )
				ev.IsAllowed = false;
		}
	}
}
