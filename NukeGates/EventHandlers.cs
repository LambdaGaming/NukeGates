using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Warhead;
using MEC;

namespace NukeGates;

public class EventHandlers
{
	private Plugin plugin;
	Random rand = new Random();
	public EventHandlers( Plugin plugin ) => this.plugin = plugin;

	public void OpenGates()
	{
		var gateA = Door.Get( "GATE_A" );
		var gateB = Door.Get( "GATE_B" );
		gateA.IsOpen = true;
		gateB.IsOpen = true;
	}

	public void CloseGates()
	{
		var gateA = Door.Get( "GATE_A" );
		var gateB = Door.Get( "GATE_B" );
		int mode = plugin.Config.GateMode;
		int realMode = mode == 0 ? rand.Next( 1, 4 ) : mode;
		switch ( realMode )
		{
			case 1: {
				gateA.IsOpen = true;
				break;
			}
			case 2: {
				gateB.IsOpen = true;
				break;
			}
			case 3: {
				gateA.IsOpen = true;
				gateB.IsOpen = true;
				break;
			}
		}
	}

	public void OnWarheadStart( StartingEventArgs ev )
	{
		Timing.CallDelayed( plugin.Config.CloseTime, () => {
			if ( Warhead.IsInProgress )
				CloseGates();
		} );
		if ( plugin.Config.ReopenTime > 0 )
		{
			Timing.CallDelayed( Warhead.DetonationTimer - plugin.Config.ReopenTime, () => {
				if ( Warhead.IsInProgress )
					OpenGates();
			} );
		}
	}

	public void OnDoorUse( InteractingDoorEventArgs ev )
	{
		if ( ev.Player.IsScp && plugin.Config.CanScpsLeave && Warhead.IsInProgress && ev.Door.IsGate )
		{
			ev.IsAllowed = true;
			return;
		}
		if ( Warhead.IsInProgress && ev.Door.IsGate && plugin.Config.KeycardWhitelist.Length > 0 && ev.Player.CurrentItem != null )
		{
			if ( !plugin.Config.KeycardWhitelist.Contains( ev.Player.CurrentItem.Type ) )
			{
				ev.IsAllowed = false;
			}
		}
	}
}
