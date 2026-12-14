# FireFlamework

A RimWorld framework for custom fires.

- **1.7**: a patch for the custom fire in [Vanilla Expanded Framework](https://steamcommunity.com/workshop/filedetails/?id=2023507013) (VEF, required). Source: `Sources/FireFlamework-1.7`.
- **1.6**: its own custom fire, without VEF. Source: `Sources/CustomFire`.

The rest of this page is about 1.7.

## What it adds

VEF supplies the fire, its damage and spread, and colonist firefighting. FireFlamework makes the rest of the game treat every VEF custom fire like normal fire:

- Things in a custom fire count as burning, and two fires never burn in the same cell or on the same pawn.
- Pawns path around custom fires, flee from large ones and do not stand in them to shoot.
- Waiting and drafted colonists beat out fires next to them. Siege builders and dryads fight them too.
- Large fires make rain more likely. Waterskip and bomb explosions put fires out.
- A pawn that dies on fire leaves the fire at its corpse.

VEF settings still apply:

| `CustomFireDef` field | Effect here |
| --- | --- |
| `useDefaultWorkGiver` false | Nobody beats the fire out on their own |
| `causesPanic` false | Burning pawns keep doing raids, rituals and other group jobs |
| `canExtinguishInWater` false | Waterskip does not put the fire out |
| `rainExtinguishDamage` 0 | The fire does not make rain more likely |
| `replacesFire` true | The fire can start on a normal fire and replaces it |

## Making a fire

```xml
<VEF.Things.CustomFireDef ParentName="FF_FireBase">
  <defName>MyFire</defName>
  <label>my fire</label>
  <modExtensions>
    <li Class="FireFlamework.FireDefExtension">
      <SmokeFleckDef>MySmoke</SmokeFleckDef>
      <MicroSparksFleckDef>MySparks</MicroSparksFleckDef>
      <FireGlowFleckDef>MyGlow</FireGlowFleckDef>
      <FireIconPath>UI/Icons/ColonistBar/MyFire</FireIconPath>
      <FireAdjective>My fire</FireAdjective>
    </li>
  </modExtensions>
</VEF.Things.CustomFireDef>
```

`FF_FireBase` looks like normal fire. All fields of `FireDefExtension` are optional:

| Field | Default | Meaning |
| --- | --- | --- |
| `SmokeFleckDef` | vanilla smoke | Smoke fleck |
| `MicroSparksFleckDef` | vanilla sparks | Small spark fleck |
| `FireGlowFleckDef` | vanilla glow | Glow fleck |
| `FireIconPath` | vanilla icon | Colonist bar icon for burning pawns |
| `FireAdjective` | fire label | Name in the icon tooltip ("{0} burning") |
| `TreatAsVanillaFire` | true | Set to false to switch off everything under "What it adds" for this fire |

## Excluding a fire from another mod

Patch the extension onto its def, for example the astrofire from Vanilla Gravship Expanded:

```xml
<Operation Class="PatchOperationAddModExtension">
  <xpath>Defs/VEF.Things.CustomFireDef[defName="VGE_Astrofire"]</xpath>
  <value>
    <li Class="FireFlamework.FireDefExtension">
      <TreatAsVanillaFire>false</TreatAsVanillaFire>
    </li>
  </value>
</Operation>
```

## Moving a 1.6 fire to 1.7

- Change `ThingDef` to `VEF.Things.CustomFireDef`. `ParentName="FF_FireBase"` stays.
- Remove `CanBePutOutNormally` and `extinguishDamageDef` from the extension. Use the VEF fields `affectedByExtinguishDamage`, `useDefaultWorkGiver` and `extinguishDamageDef` on the def instead.

## License

MIT
