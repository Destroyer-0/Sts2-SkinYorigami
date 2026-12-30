using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace SkinYorigami;

internal sealed class YorigamiAnimationController
{
    private static readonly ConditionalWeakTable<NCreature, YorigamiAnimationController> Skins = new();
    private readonly NCreature node;
    private readonly AnimatedSprite2D sprite;
    private readonly bool shion;
    private bool down;
    private bool pendingSummon;
    private Tween? rush;
    private YorigamiAnimationController? commander;

    public static YorigamiAnimationController? Find(NCreature? node) =>
        node != null && Skins.TryGetValue(node, out var skin) && GodotObject.IsInstanceValid(skin.sprite)
            ? skin : null;

    public static void Attach(NCreature node, bool shion)
    {
        if (Find(node) != null) return;
        var name = shion ? "Shion" : "Joon";
        var scene = GD.Load<PackedScene>($"res://SkinYorigami/scenes/{name}Visuals.tscn");
        if (scene == null) return;
        var sprite = scene.Instantiate<AnimatedSprite2D>();
        node.Visuals.AddChild(sprite);
        var skin = new YorigamiAnimationController(node, sprite, shion);
        Skins.Add(node, skin);
        node.Body.Hide();
        if (node.Entity.IsDead) skin.Trigger("Dead");
    }

    private YorigamiAnimationController(NCreature node, AnimatedSprite2D sprite, bool shion)
    {
        this.node = node;
        this.sprite = sprite;
        this.shion = shion;
        sprite.AnimationFinished += () =>
        {
            if (!down && rush == null) Play("idle");
        };
        sprite.TreeExiting += () =>
        {
            EndRush();
            Skins.Remove(node);
        };
    }

    private void Play(string animation)
    {
        sprite.Stop();
        sprite.Play(animation);
    }

    public void Trigger(string trigger)
    {
        if (trigger == "Dead")
        {
            down = true;
            pendingSummon = false;
            EndRush();
            Play(shion ? "tired" : "die");
            return;
        }
        if (trigger == "Revive") { Revive(); return; }
        if (down) return;
        if (shion && trigger is "Attack" or "attack_poke") { Rush(); return; }
        if (rush != null || sprite.Animation == "event_appeal") return;
        switch (trigger)
        {
            case "Hit": Play("hurt"); break;
            case "Attack": Play("attack"); break;
            case "Cast": Play(shion ? "spell" : "cast"); break;
            case "PowerUp" when !shion: Play("power_up"); break;
            case "summonTrigger" when !shion: Summon(); break;
        }
    }

    public void Revive()
    {
        if (!down) return;
        down = false;
        Play(shion ? "spell" : "idle");
    }

    public void Summon()
    {
        if (rush != null || sprite.Animation == "event_appeal")
        {
            pendingSummon = true;
            return;
        }
        if (shion) down = false;
        if (down) return;
        var animation = shion ? "spell" : "money";
        if (sprite.Animation != animation) Play(animation);
    }

    private void Rush()
    {
        EndRush();
        var owner = NCombatRoom.Instance?.GetCreatureNode(node.Entity.PetOwner?.Creature);
        commander = Find(owner);
        if (commander is { down: false }) commander.Play("event_appeal");
        Play("rush");

        // Convert viewport edges to the pet's local space, including camera and HP scaling.
        var inverse = node.Visuals.GetGlobalTransformWithCanvas().AffineInverse();
        var bounds = sprite.GetViewportRect();
        float left = (inverse * bounds.Position).X - 220f;
        float right = (inverse * bounds.End).X + 220f;
        rush = sprite.CreateTween();
        rush.TweenProperty(sprite, "position:x", right, 0.25)
            .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        rush.TweenProperty(sprite, "position:x", 0f, 0.25).From(left)
            .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        rush.Finished += EndRush;
    }

    private void ReturnToRest()
    {
        Play("idle");
        if (!pendingSummon) return;
        pendingSummon = false;
        Summon();
    }

    private void EndRush()
    {
        if (rush == null) return;
        if (rush.IsValid() && rush.IsRunning()) rush.Kill();
        rush = null;
        sprite.Position = Vector2.Zero;
        if (!down) ReturnToRest();
        if (commander is { down: false } && GodotObject.IsInstanceValid(commander.sprite)
            && commander.sprite.Animation == "event_appeal")
            commander.ReturnToRest();
        commander = null;
    }
}
