using UnityEngine;

public class Res : bs
{
	public AudioClip victoryWin;

	public AudioClip revenge;

	public AudioClip firstBlood;

	public AudioClip[] kill1;

	public AudioClip kill2;

	public AudioClip kill3;

	public AudioClip kill4;

	public AudioClip three;

	public AudioClip two;

	public AudioClip one;

	public AudioClip ownage;

	public AudioClip reload;

	public AudioClip[] prepare;

	public AudioClip[] item;

	public AudioClip[] pickup;

	public AudioClip checkPoint;

	public AudioClip beep;

	public AudioClip missileDetected;

	public AudioClip start;

	public AudioClip[] checkpoint2;

	public AudioClip nitro;

	public AudioClip chat;

	public AudioClip[] hitSoundBig;

	public AudioClip[] hitSound;

	public AudioClip[] damageSound;

	public AudioClip hitFeedback;

	public AudioClip[] oskolok;

	public AudioClip[] ric;

	public AudioClip[] gearChange;

	public AudioClip pushButton;

	public GUISkin necroSkin;

	public string[] Cars;

	public float volumeFactor = 0.3f;

	public GameObject explosion;

	public void Awake()
	{
		OnValidate();
	}

	public void OnValidate()
	{
		bs.res = this;
	}
}
