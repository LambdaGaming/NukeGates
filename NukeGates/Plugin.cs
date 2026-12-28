using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace NukeGates;

internal class NukeGates : Plugin<Config>
{
	public override string Name => "Nuke Gates";
	public override string Description => "Random chance of closing only Gate A, only Gate B, both gates, or neither gate after the nuke is activated.";
	public override string Author { get; } = "OPGman";
    public override Version Version => new( 3, 0, 0 );
    public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static NukeGates Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
