using UnityEngine;
using System.Collections;

namespace Assets.Scripts
{
	public class Coin: MonoBehaviour, IInteractable
	{
		public int value = 1;
		public void Interact()
		{
			PlayerStats.Instance.coins += value;
			UIManager.Instance.UpdateCoins();
			Destroy(gameObject);
		}
	}
}