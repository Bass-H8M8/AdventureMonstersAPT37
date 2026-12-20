using Dawnsbury.Audio;
using Dawnsbury.Core;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Intelligence;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Modding;
using Microsoft.Xna.Framework;

namespace Dawnsbury.Mods.APT37.AdventureMonstersAPT37.Monsters.L0;

public class Observer
{
    public static CreatureId ObserverId = ModManager.RegisterEnumMember<CreatureId>("Observer");
    public static Creature CreateObserver()
    {
        return new Creature(new ModdedIllustration("APT37Assets/Observer.png"),
            "Observer",
            [Trait.Neutral, Trait.Humanoid, Trait.Aberration],
            0, 10, 5,
            new Defenses(15, 8, 6, 3),
            20,
            new Abilities(2, 3, 2, -2, 0, 3),
            new Skills(athletics: 5, intimidation: 7))
            .WithTactics(Tactic.Mindless)
            .WithCharacteristics(speaksCommon: false, hasASkeleton: true)
            .WithCreatureId(ObserverId)
            .WithProficiency(Trait.Weapon, Proficiency.Expert)
            .WithUnarmedStrike(new Item(IllustrationName.Fist, "claw", [Trait.Agile, Trait.Weapon])
                .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Slashing)).WithSoundEffect(SfxName.SwordStrike))
            .AddQEffect(QEffect.DamageWeakness(DamageKind.Piercing, 2))
            .AddQEffect(QEffect.Demoralize(Delegates.SmartCombineDelegates, async (CombatAction action, Creature attacker, Creature defender, CheckResult result) =>
            {
                if (action.ActionId != ActionId.Demoralize || result < CheckResult.Success)
                    return;

                await CommonSpellEffects.DealAttackRollDamage(action, attacker, defender, result, "1d8", DamageKind.Mental);
            }));

    }
}