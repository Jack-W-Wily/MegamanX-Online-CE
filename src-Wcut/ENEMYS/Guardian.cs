using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Guardian : Maverick {
	public VelGMeleeWeapon meleeWeapon = new();

	public Guardian(
		Player player, Point pos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false
	) : base(
		player, pos, xDir, netId, ownedByLocalPlayer
	) {
		stateCooldowns = new() {
			{ typeof(MShoot), new(45, true) }
		};
		canClimbWall = true;
		maxHealth = 6;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);


		spriteFrameToSounds["enemy_guardian_run/1"] = "ridewalk";
		spriteFrameToSounds["enemy_guardian_run/4"] = "ridewalk2";

		netActorCreateId = NetActorCreateId.Guardian;
		netOwner = player;
		if (sendRpc) {
			createActorRpc(player.id);
		}

		armorClass = ArmorClass.Light;
		height = 94;
	}



	
	
	public override void creditMaverickKill(Player killer, Player assister, int? weaponIndex) {
		if (killer != null && killer != player) {
			new KeyPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			if (Helpers.randomRange(0,5) == 0) {
				new SmallHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 1) {
				new LargeHealthPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			} else if (Helpers.randomRange(0,5) == 2) {
				new SmallAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}  else if (Helpers.randomRange(0,5) == 3) {
				new LargeAmmoPickup(Global.level.mainPlayer, pos, Global.level.mainPlayer.getNextActorNetId(), true, sendRpc: true);
			}    else if (Helpers.randomRange(0,5) == 4) {
				
			}  	else {
			killer.awardCurrency();
			}


			if (Global.level.gameMode is Arena) {
				killer.addKill();
			}
		}
	}

	
	public bool healthvalueOnce = false;


	public override void update() {
		base.update();


		state.superArmor = true;

		if (!healthvalueOnce) {
			healthvalueOnce = true;
			health = 32;
		}
		if (aiBehavior == MaverickAIBehavior.Control) {
			if (state is MIdle or MRun or MLand or MGuard) {
				if (shootPressed()) {
					changeState(getShootState());
				} else if (specialPressed()) {
					changeState(getShootState2());
				} else if (input.isPressed(Control.Dash, player)) {
					changeState(new VelGPounceStartState());
				}
			} else if (state is MJump || state is MFall) {
				if (input.isPressed(Control.Dash, player)) {
					changeState(new VelGPounceStartState());
				}
			}
		}
	}

	public override string getMaverickPrefix() {
		return "enemy_guardian";
	}

	public override float getRunSpeed() {
		return 135f * getRunDebuffs();
	}

	public MaverickState getShootState() {
		return new MTaunt();
	}

	public MaverickState getShootState2() {
		return new MTaunt();
	}

	public override MaverickState[] strikerStates() {
		return [
			new VelGShootFireState(),
			new VelGShootIceState(),
			new VelGPounceStartState(),
		];
	}


	public MaverickState getBonusState() {
		var mshoot = state;
		   
		if (Options.main.Difficulty > 1) {
			mshoot = new VelGShootFireState();	
		} else {
			mshoot = new MTaunt();
		}
		return mshoot;
	}

	public override MaverickState[] aiAttackStates() {
		float enemyDist = 199;
		if (target != null && attackgeneralCooldown == 0) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (attackgeneralCooldown == 0){
			if (Options.main.Difficulty == 0) {
				attackgeneralCooldown = 2;
			}
			if (Options.main.Difficulty == 1) {
				attackgeneralCooldown = 0.6f;
			}
		}
		return [
			new GenericWCUTRunStateM(),
			new GenericDashStateMaverick(),
			new KastStompState(),
			getShootState(true),
			getShootState(false),
		];
	}



	public MaverickState getShootState(bool isAI) {
		var mshoot = new MShoot((Point pos, int xDir) => {
			new TorpedoProjMech2(pos, xDir, this, player, player.getNextActorNetId(), rpc: true);


		}, "busterX2");
		if (isAI) {
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.001f);
		}
		return mshoot;
	}




	// Melee IDs for attacks.
	public enum MeleeIds {
		None = -1,
		Pounce,
	}

	// This can run on both owners and non-owners. So data used must be in sync.
	public override int getHitboxMeleeId(Collider hitbox) {
		return (int)(sprite.name switch {
			"enemy_guardian_dash" => MeleeIds.Pounce,
			_ => MeleeIds.None
		});
	}

	// This can be called from a RPC, so make sure there is no character conditionals here.
	public override Projectile? getMeleeProjById(int id, Point pos, bool addToLevel = true) {
		return (MeleeIds)id switch {
			MeleeIds.Pounce => new GenericMeleeProj(
				meleeWeapon, pos, ProjIds.BurensenEND, player,
				3, Global.defFlinch, addToLevel: addToLevel
			),
			_ => null
		};
	}

}
