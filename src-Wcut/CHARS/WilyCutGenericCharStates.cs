using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using SFML.Graphics;

namespace MMXOnline;




public class Jab1 : CharState {


	public Jab1() : base("jab_1") {
		wiffCancel = true;
		canSpecialCancel = true;
		enterSound = "punch2";
	}

	public override void update() {
		base.update();
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}

		if (character.frameIndex > 1) {
			if (player.input.isAPressed(player)) {
				character.changeState(new Jab2(), true);
		}
		}

		
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
	}
	public override void onExit(CharState? newState) {
		base.onExit(newState);

	}

}


public class Jab2 : CharState {


	public Jab2() : base("jab_2") {
		wiffCancel = true;
		canSpecialCancel = true;
		enterSound = "punch2";
	}

	public override void update() {
		base.update();
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		


	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
	}
	public override void onExit(CharState? newState) {
		base.onExit(newState);

	}

}




public class HitStop : Actor {
	public float time;
	public Player owner;
	public ShaderWrapper? timeSlowShader;
	public const int radius = 320;
	public float drawRadius = 320;
	public float drawAlpha = 100;
	public bool isSnails;
	float maxTime = 4;
	float soundTime;
	public HitStop(
		Point pos, Player owner, ushort? netId, bool ownedByLocalPlayer, 
		float? overrideTime = null, bool sendRpc = false
	) : base(
		"empty", pos, netId, ownedByLocalPlayer, false
	) {
		useGravity = false;
		this.owner = owner;
		isSnails = overrideTime != null;

		if (Options.main.enablePostProcessing) {
			timeSlowShader = owner.catfishChargeShader;
		}

		Global.level.HitStops.Add(this);

		if (isSnails) {
			if (Global.isOffline){
			maxTime = overrideTime!.Value;
			} else {
			maxTime = 0.2f;
			}
		}
		

		netOwner = owner;
		netActorCreateId = NetActorCreateId.HitStop;
		if (sendRpc) {
			createActorRpc(owner.id);
		}

		canBeLocal = false;
	}

	public override void update() {
		base.update();
		var screenCoords = new Point(pos.x - Global.level.camX, pos.y - Global.level.camY);
		var normalizedCoords = new Point(screenCoords.x / Global.viewScreenW, 1 - screenCoords.y / Global.viewScreenH);

	


		time += Global.spf;
		if (time > maxTime) {
			destroySelf(disableRpc: true);
		}
	}

	public override void onDestroy() {
		base.onDestroy();
		Global.level.HitStops.Remove(this);
		//owner.character.hitstops = null;
	}

	
}



/*
in Order for this to work as intended I added this to Damager.cs's applydamage section

			if (character.sprite.name.Contains("block") && damage > 0 && !isArmorPiercing(projId)) {
				if (!hitFromBehind(character, damagingActor, owner, projId)) {
					damage--;
					flinch = 0;
					if (damage < 3) {
						damage = 0;
						character.playSound("m10ding");
					}
				}
			}
*/


public class BlockWCUT : CharState {


	public const float maxBlockTime = 4;

	public float blockTime;


	public BlockWCUT() : base("block") {
	//	exitOnAirborne = true;
		attackCtrl = true;
		normalCtrl = true;
		immuneToWind = true;
		blockTime = maxBlockTime;
	}

	public override void update() {
		base.update();
		blockTime -= Global.spf;
		bool isHoldingGuard = (
			player.input.isL2Held(player)
		);

		character.turnToInput(player.input, player);

		if (blockTime == 0) {
			character.changeState(new BlockBreak(character.xDir), true);
		}
		if (!isHoldingGuard && !player.isAI) {
			character.changeToIdleOrFall();
			return;
		}
		if (player.isAI && stateTime > 2) {
			character.changeToIdleOrFall();
			return;
		}
		if (Global.level.gameMode.isOver) {
			if (Global.level.gameMode.playerWon(player)) {
				if (!character.sprite.name.Contains("_win")) {
					character.changeSpriteFromName("win", true);
				}
			} else {
				if (!character.sprite.name.Contains("lose")) {
					character.changeSpriteFromName("lose", true);
				}
			}
		}
	}
}




public class BossWait : CharState {



	Character? otherChar;
	public BossWait() : base("lose") {
		invincible = false;
	}

	public override void update() {
		base.update();

		foreach (var otherPlayer in Global.level.players) {
					if (otherPlayer.character == null) continue;
					if (otherPlayer == player) continue;
					if (otherPlayer == character.parasiteDamager?.owner) continue;
					if (otherPlayer.character.isInvulnerable()) continue;
					if (Global.level.gameMode.isTeamMode && otherPlayer.alliance != player.alliance) continue;
					if (otherPlayer.character.getCenterPos().distanceTo(character.getCenterPos()) > ParasiticBomb.carryRange) continue;
					otherChar = otherPlayer.character;
					character.changeState(new BossWaitOver());
					
					break;
		}
	}


		public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.sprite.name.Contains("lose")) {
			character.changeSpriteFromName("lose", true);
		}
		
		}


		public override void onExit(CharState? newState) {
		base.onExit(newState);
		Global.level.gameMode.assignPlayerHUDPositions();
		Global.level.gameMode.hudPositionsAssigned = true;
		}


}



public class BossWaitOver : CharState {




	public BossWaitOver() : base("win") {
		attackCtrl = true;
	
	}

	public override void update() {
		base.update();
		if (character.health >= character.maxHealth) {
			
			character.changeToIdleOrFall();
			
		}

		if (stateTime > 6f) {
			character.changeToIdleOrFall();
		}
	}


		public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.addHealth(character.maxHealth);
		}


		public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.bonusHealth = character.maxHealth;
		}


}



public class GlobalParryState : CharState {
	public GlobalParryState() : base("parry_start", "", "", "") {
		superArmor = true;
		airMove = true;
	}

	public override void update() {
		base.update();

		if (player.isZain){
			character.move(new Point(character.xDir * 350, 0));
		}


		if (stateTime < 0.1f) {
			character.turnToInput(player.input, player);
		}

		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
			character.genericParryCooldown = 30;
		}
	}

	public void counterAttack(Player damagingPlayer, Actor damagingActor, float damage) {
		Actor? counterAttackTarget = null;
		if (damagingActor is GenericMeleeProj gmp) {
			counterAttackTarget = gmp.ownerActor;
		}
		if (counterAttackTarget == null) {
			counterAttackTarget = damagingPlayer?.character ?? damagingActor;
		}

		Projectile? proj = damagingActor as Projectile;
		bool stunnableParry = proj != null && proj.canBeParried();
		if (counterAttackTarget != null && character.pos.distanceTo(counterAttackTarget.pos) < 75 &&
			counterAttackTarget is Character chr && stunnableParry
		) {
			if (player.isVile){
			if (!chr.ownedByLocalPlayer) {
				RPC.actorToggle.sendRpc(chr.netId, RPCActorToggleType.ChangeToParriedState);
			} else {
				chr.changeState(new ParriedState(), true);
			}
			if (player.isVile){
		Point shootVel = new Point(1, -3);
	
		}
			character.addHealth(1);
			}

			if (player.isZain){
					if (!chr.ownedByLocalPlayer) {
				RPC.actorToggle.sendRpc(chr.netId, RPCActorToggleType.ChangeToParriedState);
			} else {
				chr.changeState(new VileMK2Grabbed(character), true);
				character.changeState(new ZainGrab(), true);
			}
			}

		}
		character.playSound("zeroParry", forcePlay: false, sendRpc: true);	

		if (Helpers.randomRange(0,5) == 5){
			character.addHealth(1);
			character.changeState(new ParriedState(), true);
		}
		if (!player.isZain){
		character.changeState(new Idle(), true);
		}
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
	}

	public bool canParry(Actor damagingActor) {
		if (damagingActor is not Projectile) {
			return false;
		}
		if (player.isVile)return character.frameIndex < 5;
		if (player.isDragoon)return character.frameIndex < 5;
		
		return character.frameIndex == 0;
	}

		public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (player.isX || player.isX) {
		character.changeSpriteFromName("unpo_parry_start", true);
		}

			if (player.isZain){
			character.changeSpriteFromName("parry_dash", true);
			character.playSound("distortion_d");
			character.playSound("GDash");
		}
		

		
		}
	
}





public class BlockBreak : CharState {
	public int hurtDir;
	public float hurtSpeed;

	public BlockBreak(int dir) : base("land") {
		hurtDir = dir;
		hurtSpeed = dir * 100;
	}

	public override void update() {
		base.update();
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}
		/*
		if (this.character.isAnimOver()) {
			this.character.changeToIdleOrFall();
		}
		*/
		if (hurtSpeed == 0) {
			character.changeToIdleOrFall();
		}
	}
}

public class Clang : CharState {
	public int hurtDir;
	public float hurtSpeed;

	public Clang(int dir) : base("clang") {
		hurtDir = dir;
		hurtSpeed = dir * 100;
	}

	public override void update() {
		base.update();
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}
		/*
		if (this.character.isAnimOver()) {
			this.character.changeToIdleOrFall();
		}
		*/
		if (hurtSpeed == 0) {
			character.changeToIdleOrFall();
		}
	}
}




public class HurtByEnemy : CharState {
	public int hurtDir;
	public float hurtSpeed;
	public float flinchTime;
	public HurtByEnemy(int dir) : base("hurt") {
		hurtDir = dir;
		hurtSpeed = dir * 100;
		flinchTime = 0.5f;
		enterSound = "hurt";
	//	superArmor = true;
	}

	public override bool canEnter(Character character) {
		if (character.isStatusImmune()) return false;
		if (character.charState.superArmor || character.charState.invincible) return false;
		if (character.isInvulnerable()) return false;
		if (character.vaccineTime > 0) return false;
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel.y = -100;
		//character.invulnTime = 0.3f;
	}

	public override void update() {
		base.update();
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}

		if (player.character.canCharge() && player.input.isAHeld(player)) {
			player.character.increaseCharge();
		}

		if (stateTime >= flinchTime) {
			character.changeToIdleOrFall();
			//character.invulnTime = 0.2f;
		}
	}
}




public class PushedOver : CharState {
	public int hurtDir;
	public float hurtSpeed;
	public float flinchTime;
	public PushedOver(int dir) : base("hurt") {
		hurtDir = dir;
		hurtSpeed = dir * 300;
		flinchTime = 0.5f;
	//	superArmor = true;
	}

	public override bool canEnter(Character character) {
		if (character.isStatusImmune()) return false;
		if (character.charState.superArmor || character.charState.invincible) return false;
		if (character.isInvulnerable()) return false;
		if (character.vaccineTime > 0) return false;
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel.y = -300;
	}

	public override void update() {
		base.update();
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}

		if (player.character.canCharge() && player.input.isAHeld(player)) {
			player.character.increaseCharge();
		}

		if (stateTime >= flinchTime) {
			character.changeState(new KnockedDown(-character.xDir), true);
		}
	}
}



public class PushedOver2 : CharState {
	public int hurtDir;
	public float hurtSpeed;
	public float flinchTime;
	public PushedOver2(int dir) : base("hurt") {
		hurtDir = dir;
		hurtSpeed = dir * 300;
		flinchTime = 0.6f;
	//	superArmor = true;
	}

	public override bool canEnter(Character character) {
		if (character.isStatusImmune()) return false;
		if (character.charState.superArmor || character.charState.invincible) return false;
		if (character.isInvulnerable()) return false;
		if (character.vaccineTime > 0) return false;
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel.y = -270;
	}

	public override void update() {
		base.update();
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}

		

		if (stateTime >= flinchTime) {
			character.changeState(new Idle(), true);
		}
	}
}




public class LaunchedState : CharState {
	
	//private bool once;
	public bool launched;

	Anim? anim;
	float launchTime;
	bool once;
	public LaunchedState() : base("hurt") {
	
		superArmor = true;
	}



	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity= true;
	}

	public override void update() {
		base.update();

		if (launched) {
			launchTime += Global.spf;
			if (launchTime > 0.8f) {
				character.changeToIdleOrFall();
				return;
			}

			for (int i = 1; i <= 4; i++) {
				CollideData collideData = Global.level.checkTerrainCollisionOnce(character, 0, -10 * i, autoVel: true);
				if (!character.grounded && collideData != null && collideData.gameObject is Wall wall
					&& !wall.isMoving && !wall.topWall && collideData.isCeilingHit()) {
					if (!once) {
						new DestroyNearbyWall(character.pos, 1, character, player, player.getNextActorNetId(), rpc: true);
						once = true;
						
						character.applyDamage(2, player, character, (int)WeaponIds.SpeedBurner, (int)ProjIds.SpeedBurnerRecoil);
						character.playSound("crash", sendRpc: true);
						character.shakeCamera(sendRpc: true);
								character.changeState(
							new KnockedDown(
								-character.xDir
							), true
						);
			character.angle = 0;
			
			character.shakeCamera(sendRpc: true);
			anim = new Anim(character.pos, "hitwave_wall", -character.xDir, null, true);
			anim.angle = 90;
					}
				}
			}

		}

		if (!launched) {
			launched = true;
			character.unstickFromGround();
			character.vel.y = -600;
		}
	}
}






public class MLaunchedState : MaverickState {
	
	//private bool once;
	public bool launched;

	Anim? anim;
	float launchTime;
	bool once;
	public MLaunchedState() : base("hurt") {
	
		superArmor = true;
	}



	public override void onExit(MaverickState? newState) {
		base.onExit(newState);
		var character = maverick;
		character.useGravity= true;
	}

	public override void update() {
		base.update();
		var character = maverick;
		if (launched) {
			launchTime += Global.spf;
			if (launchTime > 0.8f) {
				character.changeToIdleOrFall();
				return;
			}

			for (int i = 1; i <= 4; i++) {
				CollideData collideData = Global.level.checkTerrainCollisionOnce(character, 0, -10 * i, autoVel: true);
				if (!character.grounded && collideData != null && collideData.gameObject is Wall wall
					&& !wall.isMoving && !wall.topWall && collideData.isCeilingHit()) {
					if (!once) {
						once = true;
						new DestroyNearbyWall(character.pos, 1, character, player, player.getNextActorNetId(), rpc: true);
						character.applyDamage(2, player, character, (int)WeaponIds.SpeedBurner, (int)ProjIds.SpeedBurnerRecoil);
						character.playSound("crash", sendRpc: true);
						character.shakeCamera(sendRpc: true);
								character.changeState(
							new MKnockedDown(
								-character.xDir
							), true
						);
			character.angle = 0;
			
			character.shakeCamera(sendRpc: true);
			anim = new Anim(character.pos, "hitwave_wall", -character.xDir, null, true);
			anim.angle = 90;
					}
				}
			}

		}

		if (!launched) {
			launched = true;
			character.unstickFromGround();
			character.vel.y = -600;
		}
	}

	
}





public class LaunchedStateWeak : CharState {
	
	//private bool once;
	public bool launched;
	float launchTime;
	
	public LaunchedStateWeak( ) : base("hurt") {
		
	}


	public override void update() {
		base.update();

		if (launched) {
			launchTime += Global.spf;
			if (launchTime > 0.3f) {
				character.useGravity = true;
			}


			if (launchTime > 1f || character.grounded) {
				character.changeToIdleOrFall();

			}

		}

		

		if (!launched) {
			launched = true;
			character.unstickFromGround();
			character.vel.y = -100;
		}
	}


	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.angle = 0;
		character.useGravity = true;

	}

}





public class LaunchedStateMedium : CharState {
	
	//private bool once;
	public bool launched;
	float launchTime;
	
	public LaunchedStateMedium() : base("hurt") {
		
		
	}


	public override void update() {
		base.update();

		if (launched) {
			launchTime += Global.spf;
			if (launchTime > 0.3f) {
				character.changeToIdleOrFall();
				return;
			}

		}

		if (!launched) {
			launched = true;
			character.unstickFromGround();
			character.vel.y = -200;
		}
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.angle = 0;
		character.useGravity = true;

	}

	
}




public class LaunchedFowardState : CharState {


	public bool hitonce;

	public LaunchedFowardState() : base("hurt") {
		superArmor = false;
		immuneToWind = true;
	}

	public override void update() {
		base.update();
		if (character.anyDirPressTimes > 10) {
            character.changeToIdleOrFall();
        }
		character.angle += 10;
		character.move(new Point(character.xDir * 350, 0));
		if (stateTime > 2f || stateTime > 0.2f && character.grounded) {
			character.changeState(new KnockedDown(-character.xDir), true);
			character.angle = 0;
		}


		CollideData? collideData = Global.level.checkTerrainCollisionOnce(character, character.xDir, 0);
		if (!hitonce &&collideData != null && collideData.isSideWallHit() && character.ownedByLocalPlayer) {
			hitonce = true;
			new DestroyNearbyWall(character.pos, 1, character, player, player.getNextActorNetId(), rpc: true);
			character.applyDamage(2, player, character, (int)WeaponIds.SpeedBurner, (int)ProjIds.SpeedBurnerRecoil);
					character.changeState(
							new KnockedDown(
								-character.xDir
							), true
						);
			character.angle = 0;
			character.playSound("mugenhtsnd_hit3", sendRpc: true);
			character.shakeCamera(sendRpc: true);
			new Anim(character.pos, "hitwave_wall", -character.xDir, null, true);
		} 
		

	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = true;
		character.vel.y = -character.getJumpPower() * 0.6f;
	
            character.xDir = -character.xDir;
        
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.angle = 0;

	}
}










public class MPushedOver2 : MaverickState {
	public int hurtDir;
	public float hurtSpeed;
	public float flinchTime;
	public MPushedOver2(int dir) : base("hurt") {
		hurtDir = dir;
		hurtSpeed = dir * 300;
		flinchTime = 0.5f;
	//	superArmor = true;
	}

	public override bool canEnter(Maverick character) {
		if (character.isStatusImmune()) return false;
		if (character.state.superArmor || character.state.invincible) return false;
		if (character.isInvulnerable()) return false;
		return base.canEnter(character);
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		var character = maverick;
		character.vel.y = -300;
	}

	public override void update() {
		base.update();
		var character = maverick;
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}

		

		if (stateTime >= flinchTime) {
			character.changeState(new MIdle(), true);
		}
	}
}




public class MKnockedDown : MaverickState {
	public int hurtDir;
	public float hurtSpeed;
	public float flinchTime;
	public MKnockedDown(int dir) : base("knocked_down") {
		hurtDir = dir;
		hurtSpeed = dir * 100;
		flinchTime = 0.5f;
	}

	public override void onEnter(MaverickState oldState) {
		var character = maverick;
		base.onEnter(oldState);
		if (character.sprite.name.Contains("knocked_down")) {
			character.changeSpriteFromName("hurt", true);
			sprite = "hurt";
		}
		
		if (character.grounded){
		character.vel.y = -100;
		}
		
	}

	bool landOnce;


	public Anim? dashSpark;
	public Anim? dashSpark2;

	public override void update() {
		base.update();
		var character = maverick;

		if (!character.sprite.name.Contains("knocked_down") && stateTime > 0.1f && !once) {
			character.changeSpriteFromName("hurt", true);
			sprite = "hurt";
		}
		if (character.grounded && !landOnce && stateTime > 0.1f) {
			landOnce = true;
			dashSpark = new Anim(
			character.pos.addxy(0, 5),
			"jump_sparks", character.xDir, player.getNextActorNetId(),
			true, sendRpc: true
		);
		dashSpark2 = new Anim(
			character.pos.addxy(0, 5),
			"jump_sparks", -character.xDir, player.getNextActorNetId(),
			true, sendRpc: true
		);
		
		dashSpark.yScale = 0.5f;
		dashSpark2.yScale = 0.5f;
			character.playSound("crashX3", sendRpc: true);
			character.shakeCamera(sendRpc: true);
		}
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}

		if (stateTime > 2f) {
			character.changeState(new MFall(), true);
		}

		if (stateTime >= flinchTime) {
			
			if (player.input.isHeld(Control.Jump, player) || 
			player.isAI && Options.main.CPUAlwaysTechOnTraining && Global.level.isTraining() ||
			player.isAI && !Global.level.isTraining() ) {
                character.vel.y = -character.getJumpPower() * 0.5f;
				character.invulnTime = 0.35f;
				character.changeToIdleOrFall();
            }
		}
	}
}







public class MDraggedDown : MaverickState {
	public const float maxGrabTime = 4;
	
	public long savedZIndex;
	public MDraggedDown() : base("knocked_down") {
		
	}


	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		var character =maverick;
		character.stopMovingS();

		if (!character.sprite.name.Contains("knocked_down")) {
			character.changeSpriteFromName("hurt", true);
			sprite = "hurt";
		}
		
		savedZIndex = character.zIndex;
		
	}

	
	public bool hitonce;


	public override void onExit(MaverickState? newState) {
		var character =maverick;
		base.onExit(newState);
		
		character.setzIndex(savedZIndex);
	}

	float smokeTime;

	bool firstHit;
	public override void update() {
		base.update();
		Helpers.decrementTime(ref smokeTime);
		var character =maverick;
		if (smokeTime == 0 && character.grounded){
			if (!firstHit) {
				firstHit = true;
				character.playSound("ggsweep_5");
				character.shakeCamera(sendRpc: true);
				character.applyDamage(2, player, character, (int)WeaponIds.SpeedBurner, (int)ProjIds.SpeedBurnerRecoil);
			}
		new Anim(
			character.pos.addxy(0, 5),
			"jump_sparks", character.xDir, player.getNextActorNetId(),
			true, sendRpc: true);
		smokeTime = 0.1f;
		}


	//	grabTime -= player.mashValue();
		if (grabTime <= 0) {
			character.changeToIdleOrFall();
		}

		character.move(new Point(character.xDir * -150, 0));
		if (stateTime > 2f && character.grounded) {
			character.changeState(new MKnockedDown(-character.xDir), true);
		}


		CollideData? collideData = Global.level.checkTerrainCollisionOnce(character, -character.xDir, 0);
		if (!hitonce &&collideData != null && collideData.isSideWallHit() && character.ownedByLocalPlayer) {
			hitonce = true;
			character.applyDamage(2, player, character, (int)WeaponIds.SpeedBurner, (int)ProjIds.SpeedBurnerRecoil);
					character.changeState(
							new MKnockedDown(
								-character.xDir
							), true
						);
			character.playSound("mugenhtsnd_hit3", sendRpc: true);
			character.shakeCamera(sendRpc: true);
			new Anim(character.pos, "hitwave_wall", -character.xDir, null, true);
		} 

	}	
}



public class MLaunchedFowardState : MaverickState {


	public bool hitonce;

	public MLaunchedFowardState() : base("hurt") {
		superArmor = false;
		
	}

	public override void update() {
		base.update();
		var character = maverick;
		
		character.angle += 10;
		character.move(new Point(character.xDir * 350, 0));
		if (stateTime > 2f || stateTime > 0.2f && character.grounded) {
			character.changeState(new MKnockedDown(-character.xDir), true);
			character.angle = 0;
		}


		CollideData? collideData = Global.level.checkTerrainCollisionOnce(character, character.xDir, 0);
		if (!hitonce &&collideData != null && collideData.isSideWallHit() && character.ownedByLocalPlayer) {
			hitonce = true;
			new DestroyNearbyWall(character.pos, 1, character, player, player.getNextActorNetId(), rpc: true);
			character.applyDamage(2, player, character, (int)WeaponIds.SpeedBurner, (int)ProjIds.SpeedBurnerRecoil);
					character.changeState(
							new MKnockedDown(
								-character.xDir
							), true
						);
			character.angle = 0;
			character.playSound("mugenhtsnd_hit3", sendRpc: true);
			character.shakeCamera(sendRpc: true);
			new Anim(character.pos, "hitwave_wall", -character.xDir, null, true);
		} 
		

	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		var character = maverick;
		character.useGravity = true;
		character.vel.y = -character.getJumpPower() * 0.6f;
	
            character.xDir = -character.xDir;
        
	}

	public override void onExit(MaverickState? newState) {
		base.onExit(newState);
		var character = maverick;
		character.angle = 0;

	}
}















public class WcutGenericDodgeF : CharState {
	public WcutGenericDodgeF() : base("dodge_f") {
		immuneToWind = true;
		enterSound = "dash";
		specialId = SpecialStateIds.AxlRoll;
	}

	public override void update() {
		base.update();
		character.move(new Point(character.xDir * 250, 0));

		if (stateTime > 0.3f || character.flag != null) {
			character.changeToIdleOrFall();
			return;
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.sprite.name.Contains("dodge_f")) {
			character.changeSpriteFromName("dash", false);
		}
		character.useGravity = true;
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
		character.slideVel = character.xDir * character.getDashSpeed() * 0.9f;
		specialId = SpecialStateIds.None;
	}
}






public class PassDoor : CharState {

	
	public PassDoor() : base("", "", "", "") {
	
	}

	public override void update() {
		base.update();
	

		if (stateTime >0.5f ) {
			if (!once){
			once = true;
				character.playSound("x4Door2");
			}
			
			character.changePos(Point.lerp(character.pos, character.pos.addxy(3 * character.xDir, 0), 0.25f));

		}

		


		if (stateTime > 1.3f) {
			character.changeToIdleOrFall();
			return;
		}

	
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
		character.stopMoving();
		character.playSound("x4Door1");
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
		character.playSound("x4Door1");
	}
}





//this is where our Hypermode gets activated

public class OverDriveStart : CharState {

	bool fired;

	public OverDriveStart() : base("activate_od") {
		invincible = true; //grants tangible invincibility
	}

	public override void update() {
		base.update();
		if (character.frameIndex >= 3 && !fired) {
			fired = true;
			character.playSound("ching", sendRpc: true);
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		if (stateTime > 1.5f) {
			character.changeToIdleOrFall();
		}

		character.vel.y = 0;
	}
	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
		if (!character.sprite.name.Contains("activate_od")) {
			character.changeSpriteFromName("win", true);
			sprite = "win";
		}
	}
	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
	}

}



public class WcutGenericDodgeU : CharState {


	public WcutGenericDodgeU() : base("dodge_up") {
		immuneToWind = true;
		enterSound = "dash";
		specialId = SpecialStateIds.AxlRoll;
	}

	public override void update() {
		base.update();

	



		if (stateTime > 0.4f) {
			character.changeToIdleOrFall();
			return;
		}


	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel.y = -character.getJumpPower();
	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
		specialId = SpecialStateIds.None;
	}
}



public class WcutGenericDodgeB : CharState {


	public WcutGenericDodgeB() : base("dash_end") {
		immuneToWind = true;
		enterSound = "dash";
		specialId = SpecialStateIds.AxlRoll;
	}

	public override void update() {
		base.update();

		character.move(new Point(character.xDir * -250, 0));

		if (stateTime > 0.2f) {
			character.changeToIdleOrFall();
			return;
		}


	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = true;

	}

	public override void onExit(CharState? newState) {
		base.onExit(newState);
		character.useGravity = true;
		character.slideVel = character.xDir * -character.getDashSpeed() * 0.9f;
		specialId = SpecialStateIds.None;
	}
}




public class DropDown : CharState {
	public int hurtDir;
	public float hurtSpeed;
	public float flinchTime;
	public DropDown(int dir) : base("knocked_down") {
		hurtDir = dir;
		hurtSpeed = dir * 100;
		flinchTime = 0.5f;
	}

	public override bool canEnter(Character character) {
		if (character.isStatusImmune()) return false;
		if (character.isFlinchImmune()) return false;
		if (character.isInvulnerable()) return false;
		if (character.vaccineTime > 0) return false;
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.vel.y = 300;
	}

	public override void update() {
		base.update();
		if (hurtSpeed != 0) {
			hurtSpeed = Helpers.toZero(hurtSpeed, 400 * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0));
		}

		if (character.canCharge() && player.input.isAHeld(player)) {
			character.increaseCharge();
		}

		if (character is Axl axl) {
			axl.stealthRevealTime = Axl.maxStealthRevealTime;
		}

		if (stateTime >= flinchTime) {
			character.changeToIdleOrFall();
		}
	}
}




public class ForceGrabbed : GenericGrabbedState {
	public const float maxGrabTime = 4;
	public bool Teched;
	public float techTimer;
	public ForceGrabbed(Character? grabber) : base(grabber, maxGrabTime, "") {
	}


	public override void update() {
		techTimer += Global.spf;
		if (grabber != null){
			if (!Teched && techTimer > 0.2f && techTimer < 0.4f && player.input.isPressed(Control.Jump, player)) {
				character.changeToIdleOrFall();
				Teched = true;
				character.playSound("htsnd_block", true);
				character.addHealth(3);
				if (grabber is Character grabberChar) {
					grabberChar?.changeState(new ZeroClang(grabberChar.xDir), true);
				}
						Global.level.gameMode.setHUDErrorMessage(
						player, "Tech Bonus!!!!",
						playSound: false, resetCooldown: true
					);
			}

			if (player.input.isPressed(Control.Jump, player)) {
				Teched = true;
				if (techTimer < 0.1f && techTimer >0.4f ){
				character.playSound("error", true);
					Global.level.gameMode.setHUDErrorMessage(
						player, "Tech Fail.",
						playSound: false, resetCooldown: true
					);
				}
			}

			

			trySnapToGrabPoint(true);
			if (!grabber.sprite.name.Contains("gbd_b")) {
				if (grabber.sprite.name.Contains("idle") ||
				grabber.sprite.name.Contains("crouch") ||
				grabber.sprite.name.Contains("fall") ||
				grabber.sprite.name.Contains("jump") ||
				grabber.sprite.name.Contains("hurt") ||
				grabber.sprite.name.Contains("grabbed")

				) {
					character.changeToIdleOrFall();
				}
			} else {
				if (
				grabber.sprite.name.Contains("hurt") ||
				grabber.sprite.name.Contains("grabbed")
				
				) {
					character.changeToIdleOrFall();
				}
			}
		} else {
			character.changeToIdleOrFall();
		}
	}
}




public class MForceGrabbed : MGrabbed {
	public const float maxGrabTime = 4;
	public bool Teched;
	public float techTimer;
	public MForceGrabbed(Character? grabber) : base(grabber, maxGrabTime, "") {
	}



	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		var character = maverick;
		if (!character.sprite.name.Contains("grabbed")) {
			character.changeSpriteFromName("hurt", true);
			sprite = "hurt";
		}
	}


	public override void update() {
		techTimer += Global.spf;
		var character = maverick;

		
		if (!Teched && techTimer > 0.2f && techTimer < 0.4f && player.input.isPressed(Control.Jump, player)) {
            character.changeToIdleOrFall();
			Teched = true;
			character.playSound("htsnd_block", true);
			
			if (grabber is Character grabberChar) {
                grabberChar?.changeState(new ZeroClang(grabberChar.xDir), true);
            }
					Global.level.gameMode.setHUDErrorMessage(
					player, "Tech Bonus!!!!",
					playSound: false, resetCooldown: true
				);
        }

		if (player.input.isPressed(Control.Jump, player)) {
            Teched = true;
			if (techTimer < 0.1f && techTimer >0.4f ){
			character.playSound("error", true);
				Global.level.gameMode.setHUDErrorMessage(
					player, "Tech Fail.",
					playSound: false, resetCooldown: true
				);
			}
        }

		

		trySnapToGrabPoint(true);
		if (!grabber.sprite.name.Contains("gbd_b")) {
			if (grabber.sprite.name.Contains("idle") ||
			grabber.sprite.name.Contains("crouch") ||
			grabber.sprite.name.Contains("run") ||
			grabber.sprite.name.Contains("fall") ||
			grabber.sprite.name.Contains("jump") ||
			grabber.sprite.name.Contains("hurt") ||
			grabber.sprite.name.Contains("grabbed")

			) {
				character.changeToIdleOrFall();
			}
		} else {
			if (
		grabber.sprite.name.Contains("hurt") ||
		grabber.sprite.name.Contains("grabbed")
		
		) {
			character.changeToIdleOrFall();
		}
		}
	}
}






public class GenericWCUTHomingAttack : MaverickState {
	
	bool isDone;
	Character otherChar;
	float moveAmount;
	float maxMoveAmount;


	public GenericWCUTHomingAttack(Character otherChar) : 
	base( "fall"
	) {
		
		this.otherChar = otherChar;
		normalCtrl = true;
		attackCtrl = true;
	}

	public string getSpriteName() {
		if (maverick is NeonTiger) {
			return "jump_slash";
		}
		if (maverick is ChillPenguin) {
			return "slide_jump";
		}
		if (maverick is ArmoredArmadillo) {
			return "roll";
		}
		if (maverick is Velguarder) {
			return "pounce";
		}
		if (maverick is FakeZero) {
			return "rising";
		}
		return "fall";
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		var character = maverick;
		character.useGravity = false;
		character.grounded = false;
		character.vel.y = 0;
		maxMoveAmount = character.getCenterPos().distanceTo(otherChar.getCenterPos()) * 1.5f;
		
		maverick.changeSpriteFromName(getSpriteName(), true);
		sprite = getSpriteName();
		MaverickState mState = maverick.getRandomAttackState();
		if (player.input.isHeld(Control.Down, player)) {
			
			maverick.changeState(mState, true);
		}
	}

	public override void onExit(MaverickState? newState) {
		base.onExit(newState);
		var character = maverick;
		character.useGravity = true;
	}

	public override void update() {
		base.update();

		
		
		var character = maverick;
		Point amount = character.getCenterPos().directionToNorm(otherChar.getCenterPos()).times(250);
		if (otherChar.pos.x < character.pos.x) {
			character.xDir = -1;
		} else {
			character.xDir = 1;
		
		
		}
		character.move(amount);

		moveAmount += amount.magnitude * Global.spf;
		if (moveAmount > maxMoveAmount) {
			character.changeToIdleOrFall();
			return;
		}
	}
}
