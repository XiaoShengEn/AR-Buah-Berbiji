using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Loading : MonoBehaviour 
{
	public Transform masukanLoadingbar;

	[SerializeField]
	private float nilaiAwal;
	[SerializeField]
	private float nilaiSpeed;

	// Update is called once per frame
	void Update () 
	{
		if (nilaiAwal < 100) 
		{
			nilaiAwal += nilaiSpeed * Time.deltaTime;
			Debug.Log ((int)nilaiAwal);
		} 
		else 
		{
			Application.LoadLevel ("mainmenu");
		}
		masukanLoadingbar.GetComponent<Image>().fillAmount=nilaiAwal/100;
	}
		
}