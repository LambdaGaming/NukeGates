using Exiled.API.Enums;
using Exiled.API.Features;
using events = Exiled.Events.Handlers;

namespace NukeGates;

public class Plugin : Plugin<Config>
{
	private EventHandlers EventHandlers;
	public override Version Version { get; } = new Version( 2, 0, 0 );
	public override Version RequiredExiledVersion { get; } = new Version( 9, 14, 0 );
	public override string Author { get; } = "OPGman";
	public override PluginPriority Priority { get; } = PluginPriority.Medium;

	public override void OnEnabled()
	{
		base.OnEnabled();
		EventHandlers = new EventHandlers( this );
		events.Warhead.Starting += EventHandlers.OnWarheadStart;
		events.Player.InteractingDoor += EventHandlers.OnDoorUse;
	}

	public override void OnDisabled()
	{
		base.OnDisabled();
		events.Warhead.Starting -= EventHandlers.OnWarheadStart;
		events.Player.InteractingDoor -= EventHandlers.OnDoorUse;
		EventHandlers = null;
	}
}
