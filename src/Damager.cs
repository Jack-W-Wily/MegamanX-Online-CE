using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Damager {
	public Player owner;
	public float damage;
	public float hitCooldownSeconds {
		set => hitCooldown = MathF.Ceiling(value * 60f);
		get => hitCooldown / 60f;
	}
	public float hitCooldown;
	public int flinch; // Number of frames to flinch

	public string hitSound = "";
	public float knockback;

	public const float envKillDamage = 2000;
	public const float switchKillDamage = 1000;
	public const float ohkoDamage = 500;
	public const float forceKillDamage = 999;
	public const float headshotModifier = 2;

	public static readonly Dictionary<int, float> projectileFlinchCooldowns = new Dictionary<int, float>() {
		/*
				{ (int)ProjIds.ElectricSpark, 60 },
				{ (int)ProjIds.TriadThunder, 135 },
				{ (int)ProjIds.TriadThunderBall, 135 },
				{ (int)ProjIds.TriadThunderBeam, 135 },
				{ (int)ProjIds.PlasmaGunBeamProj, 60 },
				{ (int)ProjIds.VoltTornado, 60 },
				{ (int)ProjIds.TornadoCharged, 60 },
				//{ (int)ProjIds.KKnuckle, 60 },
				{ (int)ProjIds.PZeroPunch2, 60 },
				{ (int)ProjIds.PZeroSenpuukyaku, 60 },
				{ (int)ProjIds.PZeroAirKick, 60 },
				{ (int)ProjIds.MechPunch, 60 },
				{ (int)ProjIds.MechKangarooPunch, 60 },
				{ (int)ProjIds.MechGoliathPunch, 60 },
				{ (int)ProjIds.MechDevilBearPunch, 60 },
				{ (int)ProjIds.MechStomp, 60 },
				{ (int)ProjIds.MechChain, 60 },
				{ (int)ProjIds.TornadoFangCharged, 60 },
				{ (int)ProjIds.Headbutt, 60 },
				{ (int)ProjIds.RocketPunch, 60 },
				{ (int)ProjIds.InfinityGig, 60 },
				{ (int)ProjIds.SpoiledBrat, 60 },
				{ (int)ProjIds.SpinningBladeCharged, 60 },
				{ (int)ProjIds.Shingetsurin, 60 },
				{ (int)ProjIds.MagnetMineCharged, 60 },
				{ (int)ProjIds.Sigma2ViralBeam, 60 },
				{ (int)ProjIds.Sigma2HopperDrill, 54 },
				{ (int)ProjIds.WSpongeChainSpin, 60 },
				{ (int)ProjIds.MorphMCSpin, 60 },
				{ (int)ProjIds.BCrabClaw, 60 },
				{ (int)ProjIds.SpeedBurnerCharged, 30 },
				{ (int)ProjIds.VelGMelee, 60 },
				{ (int)ProjIds.OverdriveOMelee, 60 },
				{ (int)ProjIds.WheelGSpinWheel, 60 },
				{ (int)ProjIds.Sigma3KaiserStomp, 60 },
				{ (int)ProjIds.Sigma3KaiserBeam, 60 },
				{ (int)ProjIds.UPPunch, 60 },
				{ (int)ProjIds.CopyShot, 60 },
				{ (int)ProjIds.NeonTClawAir, 60 },
				{ (int)ProjIds.NeonTClawDash, 60 },
				{ (int)ProjIds.VoltCTriadThunder, 60 },
				{ (int)ProjIds.Rekkoha, 60 },
				{ (int)ProjIds.HexaInvolute, 60 },
				{ (int)ProjIds.ZSaber3, 60 },/*/
		{ (int)ProjIds.HexaInvolute, 60 },
	};

	public Damager(Player owner, float damage, int flinch, float hitCooldown, float knockback = 0, string hitSound = "hit") {
		this.owner = owner;
		this.damage = damage;
		this.flinch = flinch;
		this.hitCooldownSeconds = hitCooldown;
		this.knockback = knockback;
		this.hitSound = hitSound;
	}

	// Normally, sendRpc would default to false, but literally over 20 places need it to true
	// and one place needs it false so in this case, we invert the convention
	public bool applyDamage(
		IDamagable victim, bool weakness, Weapon weapon, Actor actor,
		int projId, float? overrideDamage = null, int? overrideFlinch = null, bool sendRpc = true
	) {
		
		if (weapon == null) return false;
		if (weapon is ItemTracer) return false;
		if (projId == (int)ProjIds.GravityWellCharged) return false;

		var newDamage = (overrideDamage != null ? (float)overrideDamage : damage);
		var newFlinch = (overrideFlinch != null ? (int)overrideFlinch : flinch);

		if (victim is Character chr) {
			if (chr.isStatusImmune()) {
				newFlinch = 0;
				weakness = false;
			}
			/*
			if (chr is Axl && newFlinch > 0) {
				if (newFlinch < Global.halfFlinch) {
					newFlinch = Global.halfFlinch;
				} else if (newFlinch < Global.defFlinch) {
					newFlinch = Global.defFlinch;
				} else {
					newFlinch = Global.superFlinch;
				}
			}
			// Tough Guy.
			else */if (chr.isToughGuyHyperMode()) {
				if (newFlinch >= Global.superFlinch) {
					newFlinch = Global.halfFlinch;
				} else if (newFlinch > Global.miniFlinch) {
					newFlinch = Global.miniFlinch;
				} else if (newFlinch <= Global.miniFlinch) {
					newFlinch = 0;
				}
			}
		}

		return applyDamage(
			owner, newDamage, hitCooldown, newFlinch, victim.actor(),
			weakness, weapon.index, weapon.killFeedIndex, actor, projId, sendRpc
		);
	}

	public static bool applyDamage(
		Player owner, float damage, float hitCooldown, int flinch,
		Actor victim, bool weakness, int weaponIndex, int weaponKillFeedIndex,
		Actor? damagingActor, int projId, bool sendRpc = true, string hitSound = "hit"
	) {
		if (owner == null) {
			throw new Exception("Null damage player source. Use stage or self if not from another player.");
		}
		var attacker = owner.character;
		if (victim is Character chr && chr.invulnTime > 0) {
			return false;
		}
		if (projId == (int)ProjIds.TriadThunderQuake &&
			victim.ownedByLocalPlayer && isVictimImmuneToQuake(victim)
		) {
			return false;
		}
		if (damagingActor is GenericMeleeProj tgmp &&
			tgmp.ownerActor is Character { isDarkHoldState: true }
		) {
			return false;
		}
		string key = projId.ToString() + "_" + owner.id.ToString();

		// Key adjustment overrides for more fine tuned balance cases
		if (projId == (int)ProjIds.Hyouretsuzan2) {
			key = ((int)ProjIds.Hyouretsuzan).ToString() + "_" + owner.id.ToString();
		}
		if (projId == (int)ProjIds.BlastLauncherGrenadeSplash) {
			key += "_" + damagingActor?.netId?.ToString();
		}

		if (victim is not IDamagable damagable) {
			return false;
		}
		Character? preCharacter = victim as Character;
		CharState? charState = preCharacter?.charState;

		if (!damagable.projectileCooldown.ContainsKey(key)) {
			damagable.projectileCooldown[key] = 0;
		}
		if (damagable.projectileCooldown[key] != 0) {
			return false;
		}
		damagable.projectileCooldown[key] = hitCooldown;

		// Run the RPC on all clients first, before it can modify the parameters, so clients can act accordingly
		if (sendRpc && victim.netId != null && Global.serverClient?.isLagging() == false) {
			byte[] damageBytes = BitConverter.GetBytes(damage);
			byte[] hitCooldownBytes = BitConverter.GetBytes(hitCooldown);
			byte[] victimNetIdBytes = BitConverter.GetBytes((ushort)victim.netId);
			byte[] actorNetIdBytes = BitConverter.GetBytes(damagingActor?.netId ?? 0);
			var projIdBytes = BitConverter.GetBytes(projId);
			byte linkedMeleeId = byte.MaxValue;

			if (damagingActor is GenericMeleeProj gmp &&
				(gmp.netId == null || gmp.netId == 0) &&
				gmp.meleeId != -1
			) {
				linkedMeleeId = (byte)gmp.meleeId;
				if (gmp.ownerActor?.netId != null) {
					actorNetIdBytes = BitConverter.GetBytes(gmp.ownerActor?.netId ?? 0);
				} else {
					actorNetIdBytes = BitConverter.GetBytes(gmp.owner.character?.netId ?? 0);
				}
			}
			var byteParams = new List<byte> {
				(byte)owner.id,
				damageBytes[0],
				damageBytes[1],
				damageBytes[2],
				damageBytes[3],
				hitCooldownBytes[0],
				hitCooldownBytes[1],
				hitCooldownBytes[2],
				hitCooldownBytes[3],
				(byte)flinch,
				victimNetIdBytes[0],
				victimNetIdBytes[1],
				weakness ? (byte)1 : (byte)0,
				(byte)weaponIndex,
				(byte)weaponKillFeedIndex,
				actorNetIdBytes[0],
				actorNetIdBytes[1],
				projIdBytes[0],
				projIdBytes[1],
				linkedMeleeId,
			};
			RPC.applyDamage.sendRpc(byteParams.ToArray());
		}
		
		if (attacker != null && attacker.isATrans) {
			attacker.disguiseCoverBlown = true;
		}
		if (damagingActor is Projectile tempProj &&
			tempProj.ownerActor is Character atChar &&
			atChar.isATrans
		) {
			atChar.disguiseCoverBlown = true;
		}

		if (damagable.isInvincible(owner, projId) && damage > 0) {
			victim.playSound("m10ding");
			if (Helpers.randomRange(0, 50) == 10) {
				victim.addDamageText("Bloqueo! Por 48 horas!", 1);
			}
			return true;
		}

		// Would only get reached due to lag.
		// Otherwise, the owner that initiates the applyDamage call
		// would have already considered it and avoided entering the method
		// This allows dodge abilities to "favor the defender"
		if (!damagable.canBeDamaged(owner.alliance, owner.id, projId)) {
			return true;
		}

		if (damagable != null && damagable is not CrackedWall && owner.ownedByLocalPlayer && !isDot(projId)) {
			if (owner.isMainPlayer) {
				owner.delaySubtank();
			}
			if (damagingActor is Projectile proj && proj.ownerActor is Character chara) {
				chara.enterCombat();
			} else {
				owner.character?.enterCombat();
			}
		}

		if (damagable is CrackedWall cw) {
			float? overrideDamage = CrackedWall.canDamageCrackedWall(projId, cw);
			if (overrideDamage != null && overrideDamage == 0 && damage > 0) {
				cw.playSound("m10ding");
				return true;
			}
			damage = overrideDamage ?? damage;
		}

		if (damagable != null) {
			DamagerMessage? damagerMessage = null;

			if (damagingActor is Projectile proj) {
				damagerMessage = proj.onDamage(damagable, owner);
				if (damagerMessage?.flinch != null) flinch = damagerMessage.flinch.Value;
				if (damagerMessage?.damage != null) damage = damagerMessage.damage.Value;
				hitSound = proj.hitSound;
			}

			switch (projId) {
				case (int)ProjIds.CrystalHunter:
					preCharacter?.crystalize();
					break;
				case (int)ProjIds.CSnailCrystalHunter:
					preCharacter?.crystalize();
					break;
				case (int)ProjIds.AcidBurst:
					damagerMessage = onAcidDamage(damagable, owner, 2);
					break;
				case (int)ProjIds.AcidBurstSmall:
					damagerMessage = onAcidDamage(damagable, owner, 1);
					break;
				case (int)ProjIds.AcidBurstCharged:
					damagerMessage = onAcidDamage(damagable, owner, 3);
					break;
				case (int)ProjIds.TSeahorseAcid3:
				case (int)ProjIds.TSeahorseAcid1:
					damagerMessage = onAcidDamage(damagable, owner, 2);
					break;
				case (int)ProjIds.TSeahorseAcid2:
					damagerMessage = onAcidDamage(damagable, owner, 2);
					break;
				/*
				case (int)ProjIds.TSeahorsePuddle:
					damagerMessage = onAcidDamage(damagable, owner, 1);
					break;
				case (int)ProjIds.TSeahorseEmerge:
					damagerMessage = onAcidDamage(damagable, owner, 2);
					break;
				*/
				case (int)ProjIds.ParasiticBomb:
					damagerMessage = onParasiticBombDamage(damagable, owner);
					break;
				case (int)ProjIds.BanzaiBeetleProj:
					damagerMessage = onBanzaiLatch(damagable, owner);
					break;
				case (int)ProjIds.SpreadShot:
				case (int)ProjIds.ElectricShock:
				case (int)ProjIds.PlasmaGunProj:
				case (int)ProjIds.MK2StunShot:
				case (int)ProjIds.HighmaxStunShot:
				case (int)VAVA2ProjIds.ThunderBolt:
				case (int)ProjIds.MorphMPowder:
				case (int)ProjIds.LightningWebCharged:
				case (int)ProjIds.LightningWebChargedProj:
				case (int)ProjIds.LightningWeb:
				case (int)ProjIds.LightningWebProj:
					preCharacter?.paralize();
					break;
			}
			if (damagerMessage?.flinch != null) flinch = damagerMessage.flinch.Value;
			if (damagerMessage?.damage != null) damage = damagerMessage.damage.Value;

			if (projId == (int)ProjIds.CrystalHunter && weakness) {
				damage = 2;
				weakness = false;
				flinch = 0;
				victim.playSound("weakness");
			}
			if (projId == (int)ProjIds.CSnailMelee && preCharacter != null && preCharacter.isCrystalized) {
				damage += 1;
			}
		}

		// Character section
		bool spiked = false;
		if (victim is Character character) {
			MegamanX? mmx = character as MegamanX;

			bool isStompWeapon = projId == (int)ProjIds.MechStomp;
			if (projId == (int)ProjIds.FlameMStomp || projId == (int)ProjIds.TBreaker ||
				projId == (int)ProjIds.SparkMStomp || projId == (int)ProjIds.WheelGStomp ||
				projId == (int)ProjIds.GBeetleStomp || projId == (int)ProjIds.TunnelRStomp ||
				projId == (int)ProjIds.Sigma3KaiserStomp || projId == (int)ProjIds.BBuffaloStomp
			) {
				isStompWeapon = true;
			}
			// Ride armor stomp
			if (isStompWeapon) {
				character.flattenedTime = 30;
			}

			if (character.charState is SwordBlock || character.charState is SigmaBlock) {
				weakness = false;
			}

			if (character.isAlwaysHeadshot() && (projId == (int)ProjIds.RevolverBarrel || projId == (int)ProjIds.AncientGun)) {
				damage *= 1.5f;
			}
			if (character.ownedByLocalPlayer && character.isFlinchImmune()) {
				flinch = 0;
			}
		//	if (owner.character is Zero { isViral: true }) {
		///		character.addVirusTime(owner, damage);
			//}

			if (owner.character is Iris { OverDrive: true }) {
				character.addVirusTime(owner, 0.2f);
			}


			if (owner.character is XKai xkai && xkai.OverDrive && xkai.player.XKaiUnlockVirus) {
				character.addVirusTime(owner, 2f);
			}

			

			if ((owner.character as PunchyZero)?.isViral == true) {
				character.addVirusTime(owner, damage);
			}


			if (owner.character is ZeroMID zarzo && zarzo.health > 0) {
				if (zarzo.OverDrive) {
					if (zarzo.charState is not ZeroDoubleBuster and not
					ZeroSlash1State and not ZeroSlash2State
					)
						zarzo.charState.attackCtrl = true;
						zarzo.dashedInAir = 0;
				}
				if (zarzo.charState.canSpecialCancel) {
					zarzo.charState.spcCancel = true;
				}
			
				if (owner.superAmmo != owner.superMaxAmmo) {
					zarzo.addAmmo(1);
				}
			}
			if (owner.character is BusterZero { isViral: true }) {
				character.addVirusTime(owner, damage);
			}
			if (victim is BusterZero { isViral: true }) {
				if (damagingActor is Projectile proj && proj.ownerActor is Character damagerChara) {
					damagerChara.addVirusTime(owner, damage / 2f);
				}
			}
			

			// MK2 Grab Fix
			if (owner.character is Vile vile && !character.isGrabImmune()) {
				if (vile.sprite.name.Contains("dash_grab") && projId == (int)ProjIds.VileMK2GrabStart){
					character.changeState(new VileMK2Grabbed(vile), true);
					vile.changeState(new VileMK2GrabState(character));
				}
			}

			
			if (owner.character is Zain esZain && esZain.health > 0) {
				esZain.dashedInAir = 0;
			
				esZain.charState.spcCancel = true;
				
			}



				if (owner.character is ZeroEND zeroE && zeroE.health > 0) {
				if (zeroE.OverDrive) {
					if (zeroE.charState is not ZeroDoubleBuster and not
					ZeroSlash1State and not ZeroSlash2State
					)
						zeroE.charState.attackCtrl = true;
						zeroE.dashedInAir = 0;
				}
				if (zeroE.charState.canSpecialCancel) {
					zeroE.charState.spcCancel = true;
				}
		
			}

			if (owner.character is Vile vava1 && vava1.health > 0) {
				if (vava1.OverDrive) {
					owner.character.addHealth(0.25f);
				}
				if (vava1.charState.canSpecialCancel) {
					vava1.charState.spcCancel = true;
				}
				if (owner.superAmmo != owner.superMaxAmmo && vava1.charState is not VavaBurensen2) {
					if (owner.character.charState.canGainMeter){
					owner.superAmmo += 1;
					}
				}
				
			}
			
			
			
			if (owner.character is Sigma1 sig1 && sig1.health > 0) {

				if (sig1.charState.canSpecialCancel) {
					sig1.charState.spcCancel = true;
				}
				if (owner.superAmmo != owner.superMaxAmmo && sig1.charState is not HellGaze) {
						if (owner.character.charState.canGainMeter){
					owner.superAmmo += 1;
					}
				}
			}

			if (owner.character != null) {

				if (owner.character.charState.canSpecialCancel) {
					owner.character.charState.spcCancel = true;
					owner.character.aiAttackCooldown = 0;
				}
				if (owner.superAmmo != owner.superMaxAmmo && owner.character is not Vile and not Sigma1 and not VAVA1 ) {
						if (owner.character.charState.canGainMeter){
					owner.superAmmo +=  damage / 2f;
					}
				}
			}

			if (character.DamageScaling > 1.5f) {
                damage *= 0.5f;
            }

			if (!character.sprite.name.Contains("block")) {		
					if (projId == (int)ProjIds.Shippuuga) {
						character.changeState(
							new KnockedDown(
								character.pos.x < damagingActor?.pos.x ? -1 : 1
							), true
						);
					}
			}

			if (owner.character is BossStag bossStag && bossStag.bonusHealth < 1 && projId > 0) {
				
					character.addIgFreezeProgress(3);
					
			}

			switch (projId) {
				//burn [to the ground] section
				case (int)ProjIds.FireWave:
					character.addBurnTime(owner, new FireWave(), 0.5f);
					break;
				case (int)ProjIds.FireWaveCharged:
					character.addBurnTime(owner, new FireWave(), 2f);
					break;
				case (int)ProjIds.SpeedBurnerCharged:
					if (character != owner.character)
						character.addBurnTime(owner, SpeedBurner.netWeapon, 1);
					break;
				case (int)ProjIds.SpeedBurner:
					character.addBurnTime(owner, SpeedBurner.netWeapon, 1);
					break;
				case (int)ProjIds.FlameRoundWallProj:
				case (int)ProjIds.FlameRoundProj:
					character.addBurnTime(owner, FireGrenade.netWeapon, 1); ;
					break;
				case (int)ProjIds.FlameRoundFlameProj:
					character.addBurnTime(owner, FireGrenade.netWeapon, 0.5f);
					break;
				case (int)ProjIds.Ryuenjin:
					character.addBurnTime(owner, RyuenjinWeapon.staticWeapon, 2);
					break;
				case (int)ProjIds.Ryuenjin2:
					character.addBurnTime(owner, RyuenjinWeapon.staticWeapon, 2);
					character.changeState(new PushedOver(character.pos.x < damagingActor?.pos.x ? -1 : 1), true);
					break;
				case (int)ProjIds.FlameBurner:
					character.addBurnTime(owner, new FlameBurner(0), 0.5f);
					break;
				case (int)ProjIds.FlameBurnerHyper:
					character.addBurnTime(owner, new FlameBurner(0), 1);
					break;
				case (int)ProjIds.CircleBlazeExplosion:
					character.addBurnTime(owner, new FlameBurner(0), 2);
					break;
				case (int)ProjIds.QuakeBlazer:
					character.vel.y += Physics.JumpSpeed;
					character.addBurnTime(owner, DanchienWeapon.staticWeapon, 0.5f);
					break;
				case (int)ProjIds.QuakeBlazerFlame:
					character.addBurnTime(owner, DanchienWeapon.staticWeapon, 0.5f);
					break;
				case (int)ProjIds.FlameMFireball:
					character.addBurnTime(owner, new FlameMFireballWeapon(), 1);
					break;
				case (int)ProjIds.FlameMOilFire:
					character.addBurnTime(owner, new FlameMOilFireWeapon(), 8);
					break;
				case (int)ProjIds.VelGFire:
					character.addBurnTime(owner, new VelGFireWeapon(), 0.5f);
					break;
				case (int)ProjIds.SigmaWolfHeadFlameProj:
					character.addBurnTime(owner, new WolfSigmaHeadWeapon(), 3);
					break;
				case (int)ProjIds.WildHorseKick:
					character.addBurnTime(owner, WildHorseKick.netWeapon, 0.5f);
					break;
				case (int)ProjIds.FStagFireball:
					character.addBurnTime(owner, FlameStag.getWeapon(), 1f);
					break;
				case (int)ProjIds.FStagDash:
					character.addBurnTime(owner, FlameStag.staticUppercutWeapon, 2f);
					break;
				case (int)ProjIds.DrDopplerDash:
					character.addBurnTime(owner, new Weapon(WeaponIds.DrDopplerGeneric, 156), 1f);
					break;
				case (int)ProjIds.Sigma3Fire:
					character.addBurnTime(owner, new Sigma3FireWeapon(), 1f);
					break;
				//Freeze effects	
					case (int)ProjIds.IceGattlingWC:
					character.addIgFreezeProgress(1);
					break;
					case (int)ProjIds.DistanceNeedler:
					character.addIgFreezeProgress(3);
					break;

				case (int)ProjIds.IceGattling:
					character.addIgFreezeProgress(1);
					break;
				case (int)ProjIds.IceGattlingHeadshot:
					character.addIgFreezeProgress(2);
					break;
				case (int)ProjIds.IceGattlingHyper:
					character.addIgFreezeProgress(2);
					break;
				case (int)ProjIds.Hyouretsuzan:
					character.addIgFreezeProgress(3);
					break;
				case (int)ProjIds.Hyouretsuzan2:
					character.addIgFreezeProgress(4);
					flinch = 0;
					break;
				case (int)ProjIds.IceGattlingAltWC:
					character.addIgFreezeProgress(4);
					flinch = 0;
					break;
				case (int)ProjIds.DynamoIceDagger:
					character.addIgFreezeProgress(1);
					flinch = 0;
					break;
				case (int)ProjIds.HolyWaterPart:
					character.addIgFreezeProgress(1);
					flinch = 0;
					break;
				case (int)VAVA2ProjIds.FreezeCrackerV:
					character.addIgFreezeProgress(4);
					flinch = 0;
					break;
				case (int)VAVA2ProjIds.FreezeCrackerVPiece:
					character.addIgFreezeProgress(2);
					flinch = 0;
					break;
				case (int)ProjIds.VelGIce:
					character.addIgFreezeProgress(2, 2 * 60);
					break;
				case (int)ProjIds.BBuffaloBeam:
					character.addIgFreezeProgress(4);
					break;
				case (int)ProjIds.ShotgunIceCharged:
					character.addIgFreezeProgress(4, 5 * 60);
					break;
				case (int)ProjIds.FrostTower:
					character.addIgFreezeProgress(4, 5 * 60);
					break;
				case (int)ProjIds.FrostTowerCharged:
					character.addIgFreezeProgress(4, 5 * 60);
					break;
				case (int)ProjIds.ChillPIceBlow:
					character.addIgFreezeProgress(4);
					break;
				case (int)ProjIds.HyorogaProj:
					character.addIgFreezeProgress(1.5f);
					break;
				case (int)ProjIds.HyorogaSwing:
					character.addIgFreezeProgress(4);
					break;
				case (int)ProjIds.SeaDragonRage:
					character.addIgFreezeProgress(1);
					break;
				//Other effects
				case (int)ProjIds.SplashLaser:
					if (damagingActor != null) {
						character.splashLaserKnockback(damagingActor.deltaPos);
					}
					break;
				case (int)ProjIds.MechFrogStompShockwave:
				case (int)ProjIds.FlameMStompShockwave:
				case (int)ProjIds.TBreakerProj:
					//if (character.grounded && character.ownedByLocalPlayer) {
						character.changeState(
							new KnockedDown(
								character.pos.x < damagingActor?.pos.x ? -1 : 1
							), true
						);
				//	}
					break;
				case (int)ProjIds.MechFrogGroundPound:
					if (!character.grounded) {
						character.vel.y += 300;
						spiked = true;
					}
					break;
				case (int)ProjIds.DynamoDropSlash:
					if (!character.grounded) {
						character.vel.y += 300;
						spiked = true;
					}
					break;
				case (int)ProjIds.FlameMOil:
					character.addOilTime(owner, 8);
					character.playSound("flamemOil");
					break;
				case (int)ProjIds.DarkHold:
					character.addDarkHoldTime(DarkHoldState.totalStunTime, owner);
					break;
				case (int)ProjIds.MagnaCTail:
					character.addVirusTime(owner, 4f);
					break;
				case (int)ProjIds.SigmaViralSlash:
					character.addVirusTime(owner, 4f);
					break;
				case (int)ProjIds.SigmaSkull:
					character.addVirusTime(owner, 2f);
					break;
				case (int)ProjIds.MechPunch:
				case (int)ProjIds.MechDevilBearPunch:
					switch (Helpers.randomRange(0, 1)) {
						case 0:
							victim.playSound("ridepunch");
							break;
						case 1:
							victim.playSound("ridepunch2");
							break;
					}
					break;
				case (int)ProjIds.MechKangarooPunch:
				case (int)ProjIds.MechGoliathPunch:
					victim.playSound("ridepunchX3");
					break;
			}
			switch (weaponIndex) {
				case (int)WeaponIds.BoomerangCutter:
				case (int)WeaponIds.BoomerangKBoomerang:
					if (mmx != null) {
						mmx.stingActiveTime = 0;
					}
					break;
			}

			float flinchCooldown = 0;
			if (projectileFlinchCooldowns.ContainsKey(projId)) {
				flinchCooldown = projectileFlinchCooldowns[projId];
			}
			if (mmx != null) {
				if (XWeaknesses.checkMaverickWeakness(mmx.player, (ProjIds)projId)) {
					weakness = true;
					if (flinch <= 0 && flinchCooldown <= 0) {
						flinchCooldown = 60;
					}
					flinch = Global.defFlinch;
					if (damage == 0) {
						damage = 1;
					}
				}
				if (XWeaknesses.checkWeakness(mmx.player, (ProjIds)projId)) {
					weakness = true;
				}
			}

			if (character != null) {
                if (XWeaknesses.checkWeakness(character.player, (ProjIds)projId)) {
					weakness = true;
				}
            }


			if (character.bossArmor > 0) {
				flinch = 0;
				character.bossArmor -= 1;
			}


			// WCUT boss Weakness Section
			if (character is BossStag && ( projId == (int)ProjIds.BubbleSplash
			|| projId == (int)ProjIds.BubbleSplashCharged)) {
			character.bossArmor = 0;
			character.playSound("weakness");
			character.BurstCooldown = 10;
			character.charState.invulnerable = false;
			flinch = 40;
			}

			if (character is BossMammoth && ( projId == (int)ProjIds.StormETornado
			|| projId == (int)ProjIds.Tornado || projId == (int)ProjIds.TornadoCharged)) {
			character.bossArmor = 0;
			character.playSound("weakness");
			character.BurstCooldown = 10;
			character.charState.invulnerable = false;
			flinch = 40;
			}


			if (character is FinalVava && ( projId == (int)ProjIds.RollingShield
			|| projId == (int)ProjIds.RollingShieldCharged || projId == (int)ProjIds.Torpedo)) {
			character.bossArmor = 0;
			character.playSound("weakness");
			character.BurstCooldown = 10;
			character.charState.invulnerable = false;
			flinch = 40;
			}

			if (!character.isFlinchImmune() &&
				!character.isInvulnerable(false, true) &&
				!isDot(projId) && (
				owner.character is Zero zero && zero.isBlack ||
				owner.character is PunchyZero pzero && pzero.isBlack
			)) {
				if (flinch <= 0) {
					flinch = Global.halfFlinch;
				} else if (flinch < Global.halfFlinch) {
					flinch = Global.halfFlinch;
				} else if (flinch < Global.defFlinch) {
					flinch = Global.defFlinch;
				} else {
					flinch = Global.superFlinch;
				}
				if (flinchCooldown == 0) {
					flinchCooldown = 60;
				}
				character.playSound("weakness");
				//damage = MathF.Ceiling(damage * 1.5f);
			}
			// Disallow flinch stack for non-BZ.
			else if (flinch > 0 && Global.customSettings?.comboFlinch == false) {
				int fkey = owner.id;
				float fmod = 8;
				if (!character.globalFlinchCooldown.ContainsKey(fkey)) {
					character.globalFlinchCooldown[fkey] = 0;
				}
				if (character.globalFlinchCooldown[fkey] > 0) {
					flinch = 0;
				}
				character.globalFlinchCooldown[fkey] = MathF.Ceiling(flinch + fmod);
			}

			if (flinchCooldown > 0 && flinch > 0) {
				string flinchKey = $"{getFlinchKeyFromProjId(projId)}_{owner.id}";
				if (!character.flinchCooldown.ContainsKey(flinchKey)) {
					character.flinchCooldown[flinchKey] = 0;
				}
				if (character.flinchCooldown[flinchKey] > 0) {
					flinch = 0;
				} else {
					character.flinchCooldown[flinchKey] = flinchCooldown;
				}
			}


			// For WCUT Block to work
			if ((character.sprite.name.Contains("block") || character.sprite.name.Contains("guard")) && damage > 0 && !isArmorPiercing(projId)) {
				if (owner.character != null && damagingActor is Projectile proj1 && (proj1.ShouldClang || proj1.clashTier > 0)) {
						owner.character.changeState(new ZeroClang(-owner.character.xDir));
				}
				
				if (!hitFromBehind(character, damagingActor, owner, projId)) {
					damage--;
					flinch = 0;
					if (damage < 3) {
						damage = 0;
						character.playSound("m10ding");
					}
				}
			}

			
			bool countered = false;


			if (character.isAttacking() && projId == (int)ProjIds.MaverickContactDamage) {
				damage = 0;
				flinch = 0;
			}

			if (character.isAttacking() && 
			(projId == (int)ProjIds.LightningWeb
			|| projId == (int)ProjIds.LightningWebCharged
			|| projId == (int)ProjIds.LightningWebChargedProj
			)) {
				damage = 0;
				flinch = 0;
				character?.paralize();
			}

			// Counter system (WCUT)
			if (character != null && (character.isAttacking() || Options.main.CPUAlwaysCounterOnTraining && Global.level.isTraining())  &&
				!character.isFlinchImmune() &&
				flinch >= 0 &&
				projId != (int)ProjIds.LightningWeb &&
				projId != (int)ProjIds.LightningWebCharged &&
				projId != (int)ProjIds.LightningWebChargedProj &&
				projId != (int)ProjIds.MaverickContactDamage &&
				projId != (int)ProjIds.HexaInvolute &&
				projId != (int)ProjIds.AwakenedAura &&
				projId != (int)ProjIds.Burn &&
				projId != (int)ProjIds.FireWave &&
				projId != (int)ProjIds.VelGFire &&
				projId != (int)ProjIds.HexaInvolute2 &&
				projId != (int)ProjIds.HexaInvolute &&
				projId != (int)ProjIds.HexaInvoluteProjWC &&
				projId != (int)ProjIds.AcidBurstPoison &&
				projId != (int)ProjIds.Burn
			) {
				if (
				projId != (int)ProjIds.MechFrogStompShockwave &&
				projId != (int)ProjIds.Shippuuga &&
				projId != (int)ProjIds.ForceGrabState &&
				projId != (int)ProjIds.BoomerangKDeadLift &&
				projId != (int)ProjIds.BurensenEND &&
				projId != (int)ProjIds.DynamoBlockSlash
				) {
					if (flinch < Global.halfFlinch) {
						flinch = Global.halfFlinch;
					} else if (flinch < Global.defFlinch) {
						flinch = Global.defFlinch;
					} else {
						flinch = Global.superFlinch;
					}
				}
				countered = true;
			}


			// For Grabs to work (WCUT)

			if (attacker != null && character != null){

			if (attacker != null && character is RockmanX or XAnother) {
				attacker.wasFigthing = (int)CharIds.RockmanX;
			}

			if (projId == (int)ProjIds.ForceAutoFlinch) {
			flinch = Global.defFlinch;
			}
			if (projId == (int)ProjIds.ForceGrabState) {
				
					if (attacker.charState is ZainGrabStab) {
						
						attacker.changeState(new ZainGrabStabEnd());
					}
					if (attacker.charState is ZainParryStartState) {
						attacker.changeState(new ZainGrabSlash());
					}
					if (attacker.charState is ZainParryStartState) {
						attacker.changeState(new ZainGrabSlash());
					}
					if (attacker.charState is ZainUPParryStartState) {
						attacker.changeState(new ZainGrab());
					}
					if (attacker.charState is ZainDashParryState) {
						attacker.changeState(new ZainGrab());
					}

					if (attacker.charState is IrisGrabStart && attacker is Iris iris) {
						attacker.changeState(new IrisGrabEX());
						iris.GrabVictim = character;
					}
					if (attacker.charState is SigmaGrabStart) {
						attacker.changeState(new SigmaGrabEX());
					}
					if (attacker.charState is SigmaDashGrab) {
						attacker.changeState(new SigmaVampireGrab());
					}
					if (attacker.charState is ZeroGrabStart) {
						attacker.changeState(new ZeroGrabEX());
					}	
					if (attacker.charState is OvosFritosZero) {
						attacker.changeState(new ZeroGrabEXAir());
					}	


				
				character?.changeState(new ForceGrabbed(attacker));

			}


			
				if (projId == (int)ProjIds.VileMK2Grab2) {
					if (attacker != null){
					attacker.changeState(new VAVA2GrabState(character));
					character?.changeState(new ForceGrabbed(attacker));
					}
				}

				if (projId == (int)ProjIds.newUpGrab ) {
					if (owner.character is not Vile){
					owner.character.changeState(new XUPGrabState(character));
					character.changeState(new UPGrabbed(owner.character));
					} else {
						if (character.charState is not GrabDrag){
						owner.character.changeState(new XUPGrabState(character));
						character.changeState(new GrabDrag(owner.character));
						}
					}
					
				}

				if (projId == (int)ProjIds.DropSlide ) {
				
						if (character.charState is not DraggedDown){			
						character.changeState(new DraggedDown());
						}
					
				}
				

				if (owner?.character is PunchyZero zx1 && zx1 != null) {
				if (projId == (int)ProjIds.GenericWCUTGrabProjID) {
					owner.character.changeState(new ZeroGrabEX());
					character?.changeState(new ForceGrabbed(zx1));
					
				}
				}


				if (owner?.character is Dragoon drgn && drgn != null) {
				if (projId == (int)ProjIds.GenericWCUTGrabProjID) {
					drgn.changeState(new DragoonGrab());
					character?.changeState(new ForceGrabbed(drgn));
				}
				

				if (drgn.charState is DragoonRising) {
					drgn.charState.attackCtrl = true;
				}
			}


			if (projId == (int)ProjIds.DragoonSpark) {
					if (character != null){
						character.changeState(new PushedOver2(character.xDir), true);
					}
				}

			if (projId == (int)ProjIds.GenericWCUTGrabProjID) {
				if (owner.character is RockmanX rx && rx != null) {
					character.changeState(new ForceGrabbed(rx));
					owner.character.changeState(new RMXGrabState(character));
				}

				if (owner?.character is XAnother rxa && rxa != null) {
					character.changeState(new ForceGrabbed(rxa));
					owner.character.changeState(new RMXGrabState(character));
				}

				if (attacker is VAVA1 or FinalVava && character != null) {
					character.changeState(new Vava1Grabbed(attacker));
					attacker.changeState(new Vava1GrabState(character));
				}
				if (owner?.character is Kurumitos) {
					character.changeState(new ForceGrabbed(owner.character));
					owner.character?.changeState(new KurumaGrabState(character));
				}
			}

			if (projId == (int)ProjIds.GizmoGrab) {
				
					character.changeState(new ForceGrabbed(attacker));
					attacker.changeState(new VavaGizmoGrabState(character));
				
			}

			// Boss Instakill Inmmunities
			if ((projId == (int)ProjIds.AssassinBullet
			||	projId == (int)ProjIds.AssassinBulletEX
			||	projId == (int)ProjIds.Hadouken
			||	projId == (int)ProjIds.Shoryuken
			||	projId == (int)ProjIds.GigaCrush
			||	projId == (int)ProjIds.Gemnu
			||	projId == (int)ProjIds.RaySplasher
			||	projId == (int)ProjIds.TorpedoCharged
			||	projId == (int)ProjIds.PopcornDemon
			||	projId == (int)ProjIds.VileMissile
			||	projId == (int)ProjIds.RaySplasherChargedProj
			||	projId == (int)ProjIds.AcidBurstPoison
			||	projId == (int)ProjIds.Burn
			
			
			
			) && character?.isWCUTBoss == true
			) {
					damage = 0;
					flinch = 0;
					character.playSound("m10ding");
			
			}

			if ( projId == (int)ProjIds.RedBuster) {
				character.changeState(new PushedOver2(owner.character.xDir), true);
				character.shakeCamera();
			}


			if ((projId == (int)VAVA2ProjIds.NoiseCrushVCharged || projId == (int)ProjIds.HeavyPush)) {
				character.changeState(new PushedOver2(owner.character.xDir), true);
			}

			if (projId == (int)ProjIds.RagingDemon) {
				if (owner != null && owner.character != null && character != null) {
				owner.character.changeState(new RagingDemonSuccess(character), true);
				character.changeState(new Vava1Grabbed(owner.character), true);
				}
			}

			if (projId == (int)ProjIds.DragoonGrabConfirm) {
				if (owner != null && owner.character != null && character != null) {
					
				character.changeState(new DragoonGrabbed(owner.character, owner.character.xDir), true);
				}
			}
			
			
			if (owner != null && owner.health > 0) {


				// GBD stuff

				if (projId == (int)ProjIds.GBDKick || projId == (int)ProjIds.SiceSlide) {

					owner.character.isDashing = true;
					
					owner.character.changeState(new JumpKick(), true);
				}
				// ZeroFinal
				if (owner != null &&  owner.character != null && owner.character.charState is ZeroFinalStart && projId == (int)ProjIds.VileAirRaidStart) {
					owner.character.changeState(new ZeroFinalEnd(character), true);
				}




				// Hexa stuff
				//	if (character.charState is HexaInvoluteState) {
				//			character.addHealth(damage);	
				//			victim.addDamageText("ABSORBED!", 1);		
				//	}

				if (projId == (int)ProjIds.HexaInvoluteProjWC && owner.health > 0) {
					owner.character.addHealth(0.1f);
				}

				if (projId == (int)ProjIds.LifeSteal && owner.health > 0) {
					owner.character.addHealth(0.1f);
				}


				// Vile stomp 
				if (character.sprite.name.Contains("knocked_down")
				 && projId == (int)ProjIds.VileStomp
				 && !character.isStatusImmune()) {
					owner.character.changeState(new VileStompState(character), true);
					character.changeState(new VileStomped(owner.character), true);
				}
				if (projId == (int)ProjIds.VileStomp2
				&& !character.isStatusImmune()) {
					character.changeState(new VileStomped(owner.character), true);
				}
				// Vile Air Raid 
				if (owner.isVile &&
				(
					projId == (int)ProjIds.VileAirRaidStart
				|| projId == (int)ProjIds.VileAirRaidPlusKnock
				)) {
					owner.character.changeState(new VileAirRaid(character), true);

					if ( projId == (int)ProjIds.VileAirRaidPlusKnock) {
							
							character.changeState(new LaunchedStateWeak(), true);
							
                    }
				}


				if (
				(
					projId == (int)ProjIds.VileAirRaidStart
				|| projId == (int)ProjIds.VileAirRaidPlusKnock
				)) {
					owner.character.changeState(new VileAirRaid(character), true);

					if ( projId == (int)ProjIds.VileAirRaidPlusKnock) {
							
							character.changeState(new LaunchedStateWeak(), true);
							
                    }
				}


				// ShunGokusatsu (Need to make a new Proj ID etc etc for this later)
				if (owner.isDragoon &&
				(
					projId == (int)ProjIds.VileAirRaidStart
				|| projId == (int)ProjIds.VileAirRaidPlusKnock
				)) {
					owner.character.changeState(new VileAirRaid(character), true);
				}


				// Axl Air Raid 
				if (owner.ownedByLocalPlayer && owner.character is AxlWC &&
					((ProjIds)projId) is ProjIds.VileAirRaidStart or ProjIds.VileAirRaidPlusKnock
				) {
					owner.character.changeState(new AxlAirRaid(character), true);
				}
				// Vile Blockable Grab
				if (!character.sprite.name.Contains("block") && !character.sprite.name.Contains("guard")
				
				
				 &&
				 projId == (int)ProjIds.VileGrab
				 && !character.isStatusImmune()) {
					character.changeState(new VileMK2Grabbed(owner.character), true);
				}
				if (owner.character.charState is VileAirRaid) {
					damage = 1;
				}
			}



			if (owner?.character is Vile) {
				switch (projId) {
					case (int)ProjIds.GenericWCUTGrabProjID:
						if (owner.character.charState is not Vava1GrabState) {
							owner.character.changeState(new Vava1GrabState(character));
						}
						character.changeState(new Vava1Grabbed(owner.character), true);
						break;
					case (int)ProjIds.RagingDemon:
						if (character is not MysteriousMaverick) {
							owner.character.changeState(new RagingDemonSuccess(character));
							character.changeState(new Vava1Grabbed(owner.character), true);
						} else {
							owner.character.changeState(new ZeroClang(character.xDir), true);
						}
						break;
					case (int)ProjIds.BurensenStart:
						Global.level.delayedActions.Add(new DelayedAction(() => {
					owner.character.changeState(new VavaBurensen2(character));
						}, 0.2f));
						character.BurstCooldown = 10;
						character.changeState(new PushedOver2(owner.character.xDir), true);
						break;
					case (int)ProjIds.BurensenStomp:
						character.changeState(new VileStomped(owner.character), true);
						break;
					case (int)ProjIds.Ryuenjin:
						character.shakeCamera(sendRpc: true);
						character.changeState(new DropDown(character.pos.x < character.pos.x ? -1 : 1), true);
						break;
				}
			}

			if (projId == (int)ProjIds.BurensenEND && !character.isBlocking()) {
				character.shakeCamera(sendRpc: true);
				if (attacker != null) {
					character.xDir = -attacker.xDir;
				}
				character.changeState(new LaunchedFowardState(), true);
				
			}

			// For Boss Grabs
			if (projId == (int)ProjIds.ForceGrabState) {
				if (owner?.character is BossStag) {
					owner.character.changeState(new BFStagUppercutState(character));
				}
				if (owner?.character is BossMammoth) {
					owner.character.changeState(new BFlameMGrabFinisher());
				}
				character?.changeState(new ForceGrabbed(owner.character));
			}

			if (projId == (int)ProjIds.ForceGrabState && !character.isBlocking()) {
				if (owner?.character is MysteriousMaverick) {
					owner.character.addHealth(6);
				}
				character?.changeState(new ForceGrabbed(owner.character));
			}
			
			if ((projId == (int)ProjIds.BlockableLaunch
			|| projId == (int)ProjIds.TornadoCharged
			|| projId == (int)ProjIds.RisingSpecter
			) && !character.isBlocking()) {

				character.changeState(new LaunchedState());
			}

			if (projId == (int)ProjIds.TriggerOldFLinch) {

				character?.grounded = false;;
			}


			if (character != null && attacker != null &&  projId == (int)ProjIds.BlockableWeakLaunch && !character.isBlocking()) {

				character.changeState(new LaunchedStateWeak());
			}

			if (character != null && attacker != null &&  projId == (int)ProjIds.BlockableMediumLaunch && !character.isBlocking()) {

				character.changeState(new LaunchedStateMedium());
			}
			}

			
			if (character != null && character.sprite.name.Contains("mk2") && damage > 0 && !isArmorPiercing(projId)) {
				if (hitFromBehind(character, damagingActor, owner, projId)) {
					damage--;

					if (damage < 1) {
						damage = 0;
						character.playSound("m10ding");
					}
				}
			}
			// Damage above 0.
			if (damage > 0) {
				// Bool if the character is frozen
				bool isShotgunIceAndFrozen = (
					character.sprite.name.Contains("frozen") == true && weaponKillFeedIndex == 8
				);
				int hurtDir = -character.xDir; //Hurt Direction
				if (damagingActor != null && hitFromBehind(character, damagingActor, owner, projId)) {
					hurtDir *= -1;
				}
				if (projId == (int)ProjIds.GravityWellCharged) {
					hurtDir = 0;
				}
				
				if (character.bossArmor > 0) {
					flinch = 0;
				}
				// Counter effect.
				
				if (flinch > Global.miniFlinch && countered && character.counterCooldown == 0) {
					character.counterCooldown = 60;
					character.addDamageText("COUNTER!", (int)FontType.Red);
					character.shakeCamera();
					character.playSound("weakness");
					character.setHurt(hurtDir, flinch, spiked);
					character.counterHurt = true;
				}

				// Flinch above 0 and is not weakness
				if (flinch > 0 && !weakness) {
					character.playSound(hitSound);
					character.setHurt(hurtDir, flinch, spiked);
				}
				// Weakness is true and character is not frozen in Shotgun Ice.
				else if (weakness && !isShotgunIceAndFrozen && mmx?.weaknessCooldown <= 0) {
					victim.playSound("weakness");
					if (!character.isFlinchImmune()) {
						// Put a cooldown of 0.75s minimum.
						if (flinchCooldown * 60 < 45) {
							mmx.weaknessCooldown = 45;
						}
						// Set weakness cooldown to the same time as flinch cooldown.
						else {
							mmx.weaknessCooldown = MathF.Ceiling(flinchCooldown * 60);
						}
						if (flinch < Global.halfFlinch) {
							flinch = Global.halfFlinch;
						} else if (flinch < Global.defFlinch) {
							flinch = Global.defFlinch;
						}
						if (character.ownedByLocalPlayer) {
							character.setHurt(hurtDir, flinch, spiked);
						}
					}
				} else {
				
					victim.playSound(hitSound);
					
					
				}
			}
		}
		// Ride armor section
		else if (victim is RideArmor rideArmor) {
			// Beast Killer damage amp
			if (projId == (int)ProjIds.BeastKiller || projId == (int)ProjIds.AncientGun) {
				damage *= 2;
			}
			// Ride armor flinch push system.
			float tempPush = 0;
			if (flinch > 0 && rideArmor.ownedByLocalPlayer) {
				tempPush = 4f * (flinch / 26f);
			}
			// Apply push only if the new push is stronger than the current one.
			if (tempPush > Math.Abs(rideArmor.xFlinchPushVel)) {
				float pushDirection = -victim.xDir;
				if (owner.character != null) {
					if (victim.pos.x > owner.character.pos.x) pushDirection = 1;
					if (victim.pos.x < owner.character.pos.x) pushDirection = -1;
				}
				rideArmor.xFlinchPushVel = pushDirection * tempPush;
			}
			if (damage > 1 || flinch > 0) {
				victim.playSound(hitSound);
				rideArmor.playHurtAnim();
			} else {
				victim.playSound(hitSound);
			}
		}
		// Maverick section
		else if (victim is Maverick maverick) {

			if ((projId == (int)ProjIds.Shippuuga || projId == (int)ProjIds.MechFrogStompShockwave)) {
				maverick.changeState(new MKnockedDown(attacker.xDir), true);
			}
			if (damage > 1 || flinch > 0) {
				victim.playSound(hitSound);
			} 
			// Enable WCUT Grab Compatibility on Mavericks
			

			if (projId == (int)ProjIds.GBDKick || projId == (int)ProjIds.SiceSlide) {

					owner.character.isDashing = true;
					
					owner.character.changeState(new JumpKick(), true);
				}

			if ((maverick.sprite.name.Contains("knocked_down") || maverick.state is MKnockedDown)
				 && projId == (int)ProjIds.VileStomp
				 && !maverick.isStatusImmune()) {
					owner.character.changeState(new VileStompState(maverick), true);
					maverick.changeState(new MVileStomped(owner.character), true);
				}
				if (projId == (int)ProjIds.VileStomp2
				&& !maverick.isStatusImmune()) {
					maverick.changeState(new MVileStomped(owner.character), true);
				}



			if ((projId == (int)ProjIds.BlockableLaunch
			|| projId == (int)ProjIds.TornadoCharged
			|| projId == (int)ProjIds.RisingSpecter
			) && !maverick.sprite.name.Contains("block") && !maverick.sprite.name.Contains("guard")) {

				maverick.changeState(new MLaunchedState());
			}


			if (projId == (int)ProjIds.BurensenEND && !maverick.sprite.name.Contains("guard")) {
				maverick.shakeCamera(sendRpc: true);
				if (attacker != null) {
					maverick.xDir = -attacker.xDir;
				}
				maverick.changeState(new MLaunchedFowardState(), true);
				
			}
			

			if (projId == (int)ProjIds.GenericWCUTGrabProjID) {
				if (owner.character is RockmanX rx && rx != null) {
					maverick.changeState(new MForceGrabbed(rx));
					owner.character.changeState(new RMXGrabState(maverick));
				}

				if (owner?.character is XAnother rxa && rxa != null) {
						maverick.changeState(new MForceGrabbed(rxa));
					owner.character.changeState(new RMXGrabState(maverick));
				}

				if (attacker is Vile vavagrabber && maverick != null) {
						maverick.changeState(new MForceGrabbed(vavagrabber));
					attacker.changeState(new Vava1GrabState(maverick));
				}
				if (owner?.character is Kurumitos KR) {
						maverick.changeState(new MForceGrabbed(KR));
					owner.character?.changeState(new KurumaGrabState(maverick));
				}
			}



			if (projId == (int)ProjIds.newUpGrab ) {
					if (owner.character is not Vile){
					owner.character.changeState(new XUPGrabState(maverick));
					maverick.changeState(new MForceGrabbed(owner.character));
					} else {
						if (maverick.state is not MDraggedDown){
						owner.character.changeState(new XUPGrabState(maverick));
						maverick.changeState(new MDraggedDown());
						}
					}
					
				}

				if (projId == (int)ProjIds.DropSlide ) {
				
						if (maverick.state is not MDraggedDown){			
						maverick.changeState(new MDraggedDown());
						}
					
				}


			if ((projId == (int)VAVA2ProjIds.NoiseCrushVCharged || projId == (int)ProjIds.HeavyPush)) {
				maverick.changeState(new MPushedOver2(attacker.xDir), true);
			}

			


			if (projId == (int)ProjIds.GizmoGrab) {
				if (owner?.character is VAVA1 or FinalVava) {
					maverick.changeState(new MForceGrabbed(owner.character));
					owner.character?.changeState(new VavaGizmoGrabState(maverick));
				}
			}


			if (owner.character is ZeroMID zarzo && zarzo.health > 0) {
				if (zarzo.OverDrive) {
					if (zarzo.charState is not ZeroDoubleBuster and not
					ZeroSlash1State and not ZeroSlash2State
					)
						zarzo.charState.attackCtrl = true;
						zarzo.dashedInAir = 0;
				}
				if (zarzo.charState.canSpecialCancel) {
					zarzo.charState.spcCancel = true;
				}
			
				if (owner.superAmmo != owner.superMaxAmmo) {
					zarzo.addAmmo(1);
				}
			}

			
			if (projId == (int)ProjIds.ForceGrabState) {
				if (attacker != null){
					if (attacker.charState is ZainGrabStab) {
						
						attacker.changeState(new ZainGrabStabEnd());
					}
					if (attacker.charState is ZainParryStartState) {
						attacker.changeState(new ZainGrabSlash());
					}
					if (attacker.charState is ZainParryStartState) {
						attacker.changeState(new ZainGrabSlash());
					}
					if (attacker.charState is ZainUPParryStartState) {
						attacker.changeState(new ZainGrab());
					}
					if (attacker.charState is ZainDashParryState) {
						attacker.changeState(new ZainGrab());
					}

					if (attacker.charState is IrisGrabStart && attacker is Iris iris) {
						attacker.changeState(new IrisGrabEX());
						iris.GrabVictim = maverick;
					}
					if (attacker.charState is SigmaGrabStart) {
						attacker.changeState(new SigmaGrabEX());
					}
					if (attacker.charState is SigmaDashGrab) {
						attacker.changeState(new SigmaVampireGrab());
					}
					if (attacker.charState is ZeroGrabStart) {
						attacker.changeState(new ZeroGrabEX());
					}	
				}
				maverick?.changeState(new MForceGrabbed(attacker));

			}
			// Enable Wcut Combos on Mavericks



			if (Options.main.Difficulty == 0 && maverick != null && maverick.dismantleTypeDeath) {
				
				if (projId == (int)ProjIds.RollingShieldCharged || projId == (int)ProjIds.FrostShieldCharged  )
				{
					damage = damage *6;
				} else {
				damage = damage *3;
				}
			}
			if (Options.main.Difficulty == 1 && maverick != null && maverick.dismantleTypeDeath
			&& owner.weapon is not XBuster) {
				damage = damage *2;
			}
			if(owner.character?.charState is GreenEyedLampState) {
				owner.character.charState.normalCtrl = true;
				owner.character.charState.attackCtrl = true;
				owner.character.charState.useGravity = true;
			}
			if (owner.character != null) {

				if (owner.character.charState.canSpecialCancel) {
					owner.character.charState.spcCancel = true;
				}
				if (owner.superAmmo != owner.superMaxAmmo) {
						if (owner.character.charState.canGainMeter){
					owner.superAmmo += 1;
					}
				}
			}
			// Beast killer damage buff.
			if (projId == (int)ProjIds.BeastKiller || projId == (int)ProjIds.AncientGun) {
				damage *= 1.25f;
			}
			// Weakness system.
			weakness = maverick.checkWeakness(
				(WeaponIds)weaponIndex, (ProjIds)projId, out MaverickState? newState, owner.isSigma
			);
			if (weakness && damage < 1 &&
				projId is (int)ProjIds.CrystalHunter or (int)ProjIds.CSnailCrystalHunter
			) {
				damage = 1;
			}
			if (weakness && damage < 1 && (
				projId == (int)ProjIds.AcidBurst ||
				projId == (int)ProjIds.TSeahorseAcid1 ||
				projId == (int)ProjIds.TSeahorseAcid2
			)) {
				damage = 1;
			}
			if (weakness && damage < 1 && projId == (int)ProjIds.ParasiticBomb) {
				damage = 1;
			}
			// Burn [to the ground] section.
			switch ((ProjIds)projId) {
				case ProjIds.FireWave:
				case ProjIds.FlameRoundFlameProj:
				case ProjIds.FlameBurner:
				case ProjIds.QuakeBlazer:
				case ProjIds.QuakeBlazerFlame:
				case ProjIds.VelGFire:
				case ProjIds.WildHorseKick:
					maverick.addBurnDot(owner, 30);
					break;
				case ProjIds.SpeedBurner:
				case ProjIds.SpeedBurnerCharged:
				case ProjIds.FlameRoundWallProj:
				case ProjIds.FlameRoundProj:
				case ProjIds.CircleBlazeExplosion:
				case ProjIds.FlameMFireball:
				case ProjIds.FStagFireball:
				case ProjIds.DrDopplerDash:
				case ProjIds.Sigma3Fire:
					maverick.addBurnDot(owner, 60);
					break;
				case ProjIds.FireWaveCharged:
				case ProjIds.Ryuenjin:
				case ProjIds.FlameBurnerHyper:
				case ProjIds.FlameMOilFire:
				case ProjIds.FStagDash:
					maverick.addBurnDot(owner, 120);
					break;
				// Acid.
				case ProjIds.AcidBurstSmall:
					maverick.addAcidDot(owner, 1);
					break;
				case ProjIds.AcidBurst:
				case ProjIds.TSeahorseAcid1:
				case ProjIds.TSeahorseAcid2:
				case ProjIds.TSeahorseAcid3:
					maverick.addAcidDot(owner, 2);
					break;
				case ProjIds.AcidBurstCharged:
					maverick.addAcidDot(owner, 3);
					break;
				case ProjIds.HydroStormProj:
					maverick.addAcidDot(owner, 3);
					break;
				// Freeze effects	
				case ProjIds.IceGattling:
				case ProjIds.SeaDragonRage:
					maverick.addFreezeSlow(1 * 60);
					break;
				case ProjIds.HyorogaProj:
					maverick.addFreezeSlow(1.5f * 60);
					break;
				case ProjIds.IceGattlingHeadshot:
				case ProjIds.IceGattlingHyper:
				case ProjIds.Hyouretsuzan2:
				case ProjIds.VelGIce:
					maverick.addFreezeSlow(2 * 60);
					break;
				case ProjIds.Hyouretsuzan:
					maverick.addFreezeSlow(3 * 60);
					break;
				case ProjIds.BBuffaloBeam:
				case ProjIds.ShotgunIceCharged:
				case ProjIds.ChillPIceBlow:
				case ProjIds.HyorogaSwing:
					maverick.addFreezeSlow(4 * 60);
					break;
				// Oil.
				case ProjIds.FlameMOil:
					maverick.addOilTime(owner, 8 * 60);
					maverick.playSound("flamemOil");
					break;
				// Virus.
				case ProjIds.MagnaCTail:
					maverick.addVirusTime(owner, 4 * 60);
					break;
				// Would-be stuns converted to slows.
				case ProjIds.CrystalHunter:
				case ProjIds.CSnailCrystalHunter:
				case ProjIds.SpreadShot:
				case ProjIds.ElectricShock:
				case ProjIds.MK2StunShot:
				case ProjIds.HighmaxStunShot:
				case ProjIds.MorphMPowder:
					maverick.addSlowdownTime(4);
					break;
			}
			// Get flinch cooldown index.
			bool isOnFlinchCooldown = false;
			float flinchCooldownTime = 0;
			string flinchKey = $"{getFlinchKeyFromProjId(projId)}_{owner.id}";
			if (projectileFlinchCooldowns.ContainsKey(projId)) {
				flinchCooldownTime = projectileFlinchCooldowns[projId];
			}
			if (maverick.controlMode != MaverickModeId.TagTeam && flinchCooldownTime < 45 && !weakness) {
				flinchCooldownTime = 45;
			}
			if (!maverick.flinchCooldown.ContainsKey(flinchKey)) {
				maverick.flinchCooldown[flinchKey] = 0;
			}

			if (maverick.bossArmor > 0) {
				flinch = 0;
				maverick.bossArmor -= 1;
			}
			// Weakness flinch.
			if (weakness) {
				if (flinch <= 0) {
					flinchCooldownTime = 45;
					flinch = Global.miniFlinch;
				} else if (flinch < Global.halfFlinch) {
					flinch = Global.halfFlinch;
				} else if (flinch < Global.defFlinch) {
					flinch = Global.defFlinch;
				} else if (flinch < Global.defFlinch) {
					flinch = Global.superFlinch;
				}
			}
			// Weakness states and flinch weakness.
			if (newState != null && maverick.weaknessCooldown == 0) {
				maverick.weaknessCooldown = 60 * 3;
				flinch = 0;
				if (maverick.ownedByLocalPlayer) {
					maverick.changeState(newState, true);
				}
			} else {
				newState = null;
			}
			// Superarmor.
			if (maverick.state.superArmor) {
				flinch = 0;
			}
			// Set flinch cooldown if it exists.
			if (flinch > 0) {
				if (maverick.flinchCooldown[flinchKey] > 0) {
					isOnFlinchCooldown = true;
				} else {
					maverick.flinchCooldown[flinchKey] = flinchCooldownTime;
				}
			}
			// For backshield and similar stuff.
			if (!weakness) {
				// Flinch reduction.
				if (flinch > 0) {
					//if (maverick.controlMode != MaverickMode.TagTeam) {
						//flinch = 0;
					//}
					// Large mavericks
					if (maverick.armorClass == Maverick.ArmorClass.Heavy) {
						if (flinch <= Global.miniFlinch) {
							flinch = 0;
						} else {
							flinch = Global.miniFlinch;
						}
					}
					// Medium mavericks
					else if (maverick.armorClass == Maverick.ArmorClass.Medium) {
						if (flinch <= Global.miniFlinch) {
							flinch = 0;
						} else if (flinch <= Global.halfFlinch) {
							flinch = Global.miniFlinch;
						} else {
							flinch = Global.halfFlinch;
						}
					}
				}
				if (maverick is ArmoredArmadillo aa) {
					if ((hitFromBehind(maverick, damagingActor, owner, projId) ||
						maverick.sprite.name == "armoreda_roll"
						) && !aa.hasNoArmor() && !isArmorPiercing(projId)
					) {
						damage = MathF.Floor(damage * 0.5f);
						if (damage == 0) {
							flinch = 0;
							maverick.playSound("m10ding");
						}
					}
				}
				/*
				if (maverick is CrystalSnail cs) {
					if ((hitFromBehind(maverick, damagingActor, owner)) && !cs.noShell) {
						damage = 0;
						maverick.playSound("m10ding");
					}
				}
				*/
				if (maverick.sprite.name == "armoreda_block" && damage > 0 && !isArmorPiercing(projId)) {
					if (hitFromFront(maverick, damagingActor, owner, projId)) {
						if (maverick.ownedByLocalPlayer && damage > 2 &&
							damagingActor is Projectile proj && proj.shouldVortexSuck && proj.destroyOnHit
						) {
							maverick.changeState(new ArmoredAGuardChargeState(damage * 2));
						}
						flinch = 0;
						damage = 0;
						maverick.playSound("m10ding");
						//What in the.
						if (owner.ownedByLocalPlayer == true) {
							if (damagingActor is Projectile proj1 && proj1.clashTier == ClashTier.Weak) {
								proj1.startClash();
							}
						}
					}
				} 

				// For WCUT Block to work
			if ((maverick.sprite.name.Contains("block") || maverick.state is MGuard) && damage > 0 && !isArmorPiercing(projId)) {
				if (!hitFromBehind(maverick, damagingActor, owner, projId)) {
					damage = damage * 0.5f;
					flinch = 0;
					if (damage < 3) {
						damage = 0;
						maverick.playSound("m10ding");
					}
				}
			}
				// Kuwanger Parry
				if (maverick.sprite.name == "boomerk_guard" && damage > 0 && !isArmorPiercing(projId)) {
					if (hitFromFront(maverick, damagingActor, owner, projId)) {
						if (maverick.ownedByLocalPlayer && damage > 2 &&
							damagingActor is Projectile proj && proj.shouldVortexSuck && proj.destroyOnHit
						) {
							maverick.changeState(new BoomerkParrySucess(damage * 2));
						}
						flinch = 0;
						damage = 0;
						maverick.playSound("m10ding");
						if (owner.ownedByLocalPlayer == true &&
							owner.character is Zero zero &&
							!zero.hypermodeActive()
						) {
							//What in the..
							if (damagingActor is Projectile proj1 && (proj1.ShouldClang || proj1.clashTier > 0)) {
								owner.character.changeState(new ZeroClang(-owner.character.xDir));
							}
						}
					}
				}

			}
			if (damage > 0) {
				if (flinch > 0 && !isOnFlinchCooldown) {
					if (weakness) {
						victim.playSound("weakness");
					} else {
						if (maverick.gameMavs == Maverick.GameMavs.X1) {
							victim.playSound("hurt");
						} else if (maverick.gameMavs == Maverick.GameMavs.X2) {
							victim.playSound("hurtX2");
						} else if (maverick.gameMavs == Maverick.GameMavs.X3) {
							victim.playSound("hurtX3");
						}
					}
					if (newState == null && maverick.ownedByLocalPlayer) {
						int hurtDir = -maverick.xDir;
						if (!hitFromFront(maverick, damagingActor, owner, projId)) {
							hurtDir *= -1;
						}
						maverick.changeState(new MHurt(hurtDir, flinch), true);
					}
				} else {
					if (maverick.gameMavs == Maverick.GameMavs.X1) {
						victim.playSound("hit");
					} else if (maverick.gameMavs == Maverick.GameMavs.X2) {
						victim.playSound("hitX2");
					} else if (maverick.gameMavs == Maverick.GameMavs.X3) {
						victim.playSound("hitx3");
					}
				}
			}
		}
		// Misc section
		else {
			if (damage > 0) {
				victim.playSound("hit");
			}
		}

		if (damage > 0 && preCharacter?.isDarkHoldState != true) {
			victim.addRenderEffect(RenderEffectType.Hit, 3, 6);
		}

		float finalDamage = damage;
		if (weakness && damage > 0) {
			damage += 1;
		}
		finalDamage *= owner.getDamageModifier();

		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer && charState is XUPParryStartState parryState &&
			parryState.canParry() && !isDot(projId)
		) {
			parryState.counterAttack(owner, damagingActor, Math.Max(finalDamage * 2, 4));
			victim.addDamageText("Parry!!", 1);
			return true;
		}
		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			charState is SaberParryStartState parryState2
			&& parryState2.canParry(damagingActor) &&
			!isDot(projId)
		) {
			parryState2.counterAttack(owner, damagingActor, finalDamage);
			victim.addDamageText("Parry!!", 1);
			return true;
		}

		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			charState is ZainParryStartState parryState3
			&& parryState3.canParry(damagingActor) &&
			!isDot(projId)
		) {
			parryState3.counterAttack(owner, damagingActor, finalDamage);
			victim.addDamageText("Parry!!", 1);
			return true;
		}

		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			charState is ZainParryShinStartState parryState5
			&& parryState5.canParry(damagingActor) &&
			!isDot(projId)
		) {
			parryState5.counterAttack(owner, damagingActor, finalDamage);
			victim.addDamageText("Parry!!", 1);
			return true;
		}

		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			charState is ZainUPParryStartState parryState4
			&& parryState4.canParry(damagingActor) &&
			!isDot(projId)
		) {
			parryState4.counterAttack(owner, damagingActor, finalDamage);
			victim.addDamageText("Parry!!", 1);
			return true;
		}

		if ((damage > 0 || finalDamage > 0) && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			preCharacter.charState.specialId == SpecialStateIds.PZeroParry &&
			charState is PZeroParry zeroParryState &&
			zeroParryState.canParry(damagingActor, projId)
		) {
			zeroParryState.counterAttack(owner, damagingActor);
			victim.addDamageText("Parry!!", 1);
			return true;
		}

		

		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			charState is ZainDashParryState parryState6
			&& parryState6.canParry(damagingActor) &&
			!isDot(projId)
		) {
			parryState6.counterAttack(owner, damagingActor, finalDamage);
			victim.addDamageText("Parry!!", 1);
			return true;
		}


		if (finalDamage > 0 && preCharacter != null &&
			preCharacter.ownedByLocalPlayer &&
			charState is GlobalParryState parryState7
			&& parryState7.canParry(damagingActor) &&
			!isDot(projId)
		) {
			parryState7.counterAttack(owner, damagingActor, finalDamage);
			victim.addDamageText("Parry!!", 1);
			return true;
		}



		damagable?.applyDamage(finalDamage, owner, damagingActor, weaponKillFeedIndex, projId);

		return true;
	}

	public static bool isArmorPiercing(int? projId) {
		if (projId == null) {
			return false;
		}
		return (ProjIds)projId switch {
			ProjIds.PlasmaGunProj => true,
			ProjIds.SpiralMagnum => true,
			ProjIds.AssassinBullet => true,
			ProjIds.AssassinBulletQuick => true,
			ProjIds.VileMK2Grab => true,
			ProjIds.UPGrab => true,
			ProjIds.LaunchODrain => true,
			ProjIds.DistanceNeedler => true,
			ProjIds.Raijingeki => true,
			ProjIds.Raijingeki2 => true,
			ProjIds.CFlasher => true,
			ProjIds.MetteurCrash => true,
			ProjIds.AcidBurstPoison => true,
			ProjIds.SelfTrueDmg => true,
			_ => false
		};
	}

	public static bool isDot(int? projId) {
		if (projId == null) {
			return false;
		}
		return (ProjIds)projId switch {
			ProjIds.Burn => true,
			ProjIds.HexaInvolute => true,
			ProjIds.AcidBurstPoison => true,
			ProjIds.FlameRoundFlameProj => true,
			ProjIds.SelfDmg => true,
			ProjIds.GenericWCUTGrabProjID => true,
			ProjIds.ForceGrabState => true,
			ProjIds.VAVA2GRAB => true,
			ProjIds.UPGrab => true,
			_ => false
		};
	}

	public static bool isElectric(int? projId) {
		return projId switch {
			(int)ProjIds.ElectricSpark => true,
			(int)ProjIds.ElectricSparkCharged => true,
			(int)ProjIds.TriadThunder => true,
			(int)ProjIds.TriadThunderBall => true,
			(int)ProjIds.TriadThunderBeam => true,
			(int)ProjIds.TriadThunderCharged => true,
			(int)ProjIds.Raijingeki => true,
			(int)ProjIds.Raijingeki2 => true,
			(int)ProjIds.Denjin => true,
			(int)ProjIds.PeaceOutRoller => true,
			(int)ProjIds.PlasmaGunProj => true,
			(int)ProjIds.PlasmaGunBeamProj => true,
			(int)ProjIds.PlasmaGunBeamProjHyper => true,
			(int)ProjIds.VoltTornado => true,
			(int)ProjIds.VoltTornadoHyper => true,
			(int)ProjIds.SparkMSpark => true,
			(int)ProjIds.SigmaHandElecBeam => true,
			(int)ProjIds.Sigma2Ball => true,
			(int)ProjIds.Sigma2Ball2 => true,
			(int)ProjIds.WSpongeLightning => true,
			_ => false
		};
	}

	private static int getFlinchKeyFromProjId(int projId) {
		if (projId == (int)ProjIds.TriadThunder || projId == (int)ProjIds.TriadThunderBall || projId == (int)ProjIds.TriadThunderBeam) {
			projId = (int)ProjIds.TriadThunder;
		}
		return projId;
	}

	public static bool hitFromBehind(Actor actor, Actor? damager, Player? projOwner, int projId) {
		return hitFromSub(
			actor, damager,
			projOwner, projId,
			delegate (Actor actor, float deltaX) {
				if (deltaX != 0 && (
					actor.xDir == -1 && deltaX < 0 ||
					actor.xDir == 1 && deltaX > 0
				)) {
					return true;
				}
				return false;
			},
			delegate (Actor actor, Point damagePos) {
				if (actor.pos.x == damagePos.x ||
					actor.pos.x < damagePos.x + 2 && actor.xDir == -1 ||
					actor.pos.x > damagePos.x - 2 && actor.xDir == 1
				) {
					return true;
				}
				return false;
			}
		);
	}

	public static bool hitFromFront(Actor actor, Actor? damager, Player? projOwner, int projId) {
		return hitFromSub(
			actor, damager,
			projOwner, projId,
			delegate (Actor actor, float deltaX) {
				if (deltaX != 0f && (
					actor.xDir == -1 && deltaX > 0f ||
					actor.xDir == 1 && deltaX < 0f
				)) {
					return true;
				}
				return false;
			},
			delegate (Actor actor, Point damagePos) {
				if (actor.pos.x == damagePos.x ||
					actor.pos.x > damagePos.x - 2 && actor.xDir == -1 ||
					actor.pos.x < damagePos.x + 2 && actor.xDir == 1
				) {
					return true;
				}
				return false;
			}
		);
	}

	private static bool hitFromSub(
		Actor actor, Actor? damager, Player? projOwner, int projId,
		Func<Actor, float, bool> checkDelta,
		Func<Actor, Point, bool> checkPos
	) {
		if (damager == null) {
			return false;
		}
		if (projId >= 0 && (
			projId == (int)ProjIds.Burn ||
			projId == (int)ProjIds.SelfDmg ||
			projId == (int)ProjIds.RumblingBangProj ||
			projId == (int)ProjIds.FlameRoundFlameProj ||
			projId == (int)ProjIds.MaroonedTomahawk ||
			projId == (int)ProjIds.AcidBurstPoison
		)) {
			return false;
		}
		if (damager is not Projectile { isMelee: false }) {
			if (damager.deltaPos.x != 0) {
				if (checkDelta(actor, damager.deltaPos.x)) {
					return true;
				} else {
					return false;
				}
			}
		}
		// Calculate based on other values if speed is 0.
		Point damagePos = damager.pos;

		if (damager is Projectile proj) {
			if (proj.isMelee || proj.isOwnerLinked) {
				if (proj.ownerActor != null) {
					damagePos = proj.ownerActor.pos;
				} else if (projOwner?.character != null) {
					damagePos = projOwner.character.pos;
				}
			}
		}

		// Call function if pos is not null.
		return checkPos(actor, damagePos);
	}

	private static bool isVictimImmuneToQuake(Actor victim) {
		if (victim is CrackedWall) return false;
		if (!victim.grounded) return true;
		if (victim is Character chr && chr.charState is WallSlide) return true;
		return false;
	}

	public static DamagerMessage? onAcidDamage(IDamagable damagable, Player attacker, float acidTime) {
		(damagable as Character)?.addAcidTime(attacker, acidTime);
		return null;
	}

	// Count for kills and assist even if it does 0 damage.
	public static bool alwaysAssist(int? projId) {
		if (projId == null) {
			return false;
		}
		return (ProjIds)projId switch {
			ProjIds.AcidBurst => true,
			ProjIds.AcidBurstCharged => true,
			ProjIds.CrystalHunter => true,
			ProjIds.ElectricShock => true,
			//ProjIds.AirBlastProj => true,
			_ => false
		};
	}

	public static bool unassistable(int? projId) {
		if (projId == null) {
			return false;
		}
		// Never assist in any mode as they are DOT or self-damage. (Also Volt Tornado)
		bool alwaysNotAssist = (ProjIds)projId switch {
			// DOT stuff.
			ProjIds.Burn => true,
			ProjIds.AcidBurstPoison => true,
			ProjIds.FlameRoundFlameProj => true,
			ProjIds.SelfDmg => true,
			// Per-frame damage stuff.
			ProjIds.RayGunChargeBeam => true,
			ProjIds.PlasmaGunBeamProj => true,
			ProjIds.PlasmaGunBeamProjHyper => true,
			ProjIds.VoltTornado => true,
			ProjIds.VoltTornadoHyper => true,
			ProjIds.FlameBurner => true,
			ProjIds.FlameBurnerHyper => true,
			_ => false
		};
		if (alwaysNotAssist) {
			return true;
		}
		// The GM19 list now only counts for FFA mode.
		if (Global.level.gameMode is not FFADeathMatch) {
			return false;
		}
		// Can also be overdrive by custom setting.
		if (Global.level.server?.customMatchSettings?.assistBanlist == false) {
			return false;
		}
		return (ProjIds)projId switch {
			ProjIds.Tornado => true,
			ProjIds.BoomerangCharged => true,
			ProjIds.TornadoFang => true,
			ProjIds.TornadoFang2 => true,
			ProjIds.GravityWell => true,
			ProjIds.SpinWheel => true,
			ProjIds.TriadThunder => true,
			ProjIds.TriadThunderBeam => true,
			ProjIds.DistanceNeedler => true,
			ProjIds.RumblingBangProj => true,
			ProjIds.FlameRoundWallProj => true,
			ProjIds.SplashHitProj => true,
			ProjIds.CircleBlaze => true,
			ProjIds.CircleBlazeExplosion => true,
			ProjIds.BlastLauncherGrenadeSplash => true,
			ProjIds.BlastLauncherMineGrenadeProj => true,
			ProjIds.BoundBlasterRadar => true,
			_ => false
		};
	}

	public static DamagerMessage? onParasiticBombDamage(IDamagable damagable, Player attacker) {
		var chr = damagable as Character;
		if (chr != null && chr.ownedByLocalPlayer && !chr.hasParasite) {
			chr.addParasite(attacker);
			chr.playSound("parasiteBombLatch", sendRpc: true);
		}

		return null;
	}

	public static DamagerMessage? onBanzaiLatch(IDamagable damagable, Player attacker) {
		var chr = damagable as Character;
		if (chr != null && chr.ownedByLocalPlayer && !chr.hasParasite) {
			chr.addBanzai(attacker);
			chr.playSound("parasiteBombLatch", sendRpc: true);
		}

		return null;
	}


	public static bool canDamageFrostShield(int projId) {
		if (CrackedWall.canDamageCrackedWall(projId, null) != 0) {
			return true;
		}
		
		return projId switch {
			(int)ProjIds.FireWave => true,
			(int)ProjIds.FireWaveCharged => true,
			(int)ProjIds.SpeedBurner => true,
			(int)ProjIds.SpeedBurnerCharged => true,
			(int)ProjIds.FlameRoundProj => true,
			(int)ProjIds.FlameRoundFlameProj => true,
			(int)ProjIds.Ryuenjin => true,
			(int)ProjIds.FlameBurner => true,
			(int)ProjIds.FlameBurnerHyper => true,
			(int)ProjIds.CircleBlazeExplosion => true,
			(int)ProjIds.QuakeBlazer => true,
			(int)ProjIds.QuakeBlazerFlame => true,
			(int)ProjIds.FlameMFireball => true,
			(int)ProjIds.FlameMOilFire => true,
			(int)ProjIds.VelGFire => true,
			(int)ProjIds.SigmaWolfHeadFlameProj => true,
			(int)ProjIds.WildHorseKick => true,
			(int)ProjIds.Sigma3Fire => true,
			(int)ProjIds.FStagDashCharge => true,
			(int)ProjIds.FStagDash => true,
			(int)ProjIds.FStagFireball => true,
			_ => false
		};
	}

	public static bool isBoomerang(int? projId) {
		if (projId == null) return false;
		return projId switch {
			(int)ProjIds.Boomerang => true,
			(int)ProjIds.BoomerangCharged => true,
			(int)ProjIds.BoomerangKBoomerang => true,
			_ => false
		};
	}

	public static bool isSonicSlicer(int? projId) {
		if (projId == null) return false;
		return projId switch {
			(int)ProjIds.SonicSlicer => true,
			(int)ProjIds.SonicSlicerCharged => true,
			(int)ProjIds.SonicSlicerStart => true,
			(int)ProjIds.OverdriveOSonicSlicer => true,
			(int)ProjIds.OverdriveOSonicSlicerUp => true,
			_ => false
		};
	}
}
public class DamagerMessage {
	public int? flinch;
	public float? damage;
}
