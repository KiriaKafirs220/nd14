using Robust.Shared.GameStates;

namespace Content.Shared._RMC14.MotionDetector;

[RegisterComponent, NetworkedComponent]
[Access(typeof(MotionDetectorSystem))]
public sealed partial class DetectorPropagationComponent : Component
{
}