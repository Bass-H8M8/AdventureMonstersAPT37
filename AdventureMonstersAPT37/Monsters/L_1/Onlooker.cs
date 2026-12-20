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

namespace Dawnsbury.Mods.APT37.AdventureMonstersAPT37.Monsters.L_1;

public class Onlooker
{
    public static CreatureId OnlookerId = ModManager.RegisterEnumMember<CreatureId>("Onlooker");
    public static Creature CreateOnlooker()
    {
        return new Creature(new ModdedIllustration("APT37Assets/Onlooker.png"),
            "Onlooker",
            [Trait.Neutral, Trait.Humanoid],
            -1, 9, 5,
            new Defenses(14, 8, 5, 2),
            20,
            new Abilities(1, 3, 2, -2, 0, 3),
            new Skills(athletics: 4, intimidation: 6))
            .WithTactics(Tactic.Mindless)
            .WithCharacteristics(speaksCommon: false, hasASkeleton: true)
            .WithCreatureId(OnlookerId)
            .WithProficiency(Trait.Weapon, Proficiency.Expert)
            .WithUnarmedStrike(new Item(IllustrationName.Fist, "fist", [Trait.Agile, Trait.Weapon])
                .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning)).WithSoundEffect(SfxName.Fist))
            .AddQEffect(QEffect.DamageWeakness(DamageKind.Piercing, 1))
            .AddQEffect(new QEffect()
            {
                Name = "Slowed",
                Id = QEffectId.Slowed,
                Illustration = IllustrationName.None,
                Description = "A onlooker is permanently slowed 1.",
                ExpiresAt = ExpirationCondition.Never,
                Value = 1,
                Innate = true,
            });
    }
}