using System.Numerics;
using Content.Shared._RMC14.Particles;
using Robust.Client.Graphics;
using Robust.Shared.Map;

namespace Content.Client._RMC14.Particles;

public struct Particle
{
    public RMCParticleLayer Layer;
    public IRsiStateLike? Sprite;
    public MapId Map;
    public Vector2 Position;
    public Vector2 Velocity;
    public Color Tint;
    public Angle Rotation;
    public float Age;
    public float Lifetime;
    public float Scale;
    public bool Attached;
}
