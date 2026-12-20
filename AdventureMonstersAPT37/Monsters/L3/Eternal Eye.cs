using Dawnsbury.Audio;
using Dawnsbury.Core;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.Intelligence;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Core.Roller;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Modding;
using Microsoft.Xna.Framework;

namespace Dawnsbury.Mods.APT37.AdventureMonstersAPT37.Monsters.L3;

public class Eternal_Eye
{
    public static CreatureId Eternal_EyeId = ModManager.RegisterEnumMember<CreatureId>("Eternal_Eye");
    public static Creature CreateEternal_Eye()
    {
        return new Creature(new ModdedIllustration("APT37Assets/Eternal_Eye.png"),
            "Eternal_Eye",
            [Trait.Neutral, Trait.Aberration],
            3, 14, 5,
            new Defenses(16, 9, 11, 5),
            53,
            new Abilities(5, 3, 2, -2, 0, 3),
            new Skills(athletics: 9, intimidation: 13))
            .WithTactics(Tactic.Standard)
            .WithCharacteristics(speaksCommon: false, hasASkeleton: true)
            .WithCreatureId(Eternal_EyeId)
            .WithProficiency(Trait.Weapon, Proficiency.Trained)
            .WithUnarmedStrike(new Item(IllustrationName.GraspingClawsGreen, "claw", [Trait.Agile, Trait.Weapon])
                .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Slashing)).WithSoundEffect(SfxName.SwordStrike))
            .AddQEffect(QEffect.DamageWeakness(DamageKind.Piercing, 5))
            .AddQEffect(QEffect.BreathWeapon("stares with many eyes", (Target)Target.Cone(10), Defense.Will, 18, DamageKind.Mental, DiceFormula.FromText("4d6", "Soul Piercing Stare"), SfxName.ScratchFlesh));
    }
}