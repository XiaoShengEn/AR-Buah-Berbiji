using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vuforia {

public class DataTarget : MonoBehaviour {

        public Transform TextTargetName;
        public Transform TextDescription;
        public Transform ButtonAction;
        public Transform PanelDescription;

        public AudioSource soundTarget;
        public AudioClip clipTarget;

        // Use this for initialization
        void Start()
        {
		//add Audio Source as new game object component
            soundTarget = (AudioSource)gameObject.AddComponent<AudioSource>();
        }
        
        // Update is called once per frame
        void Update()
        {
            StateManager sm = TrackerManager.Instance.GetStateManager();
            IEnumerable<TrackableBehaviour> tbs = sm.GetActiveTrackableBehaviours();

            foreach (TrackableBehaviour tb in tbs)
            {
                string name = tb.TrackableName;
                ImageTarget it = tb.Trackable as ImageTarget;
                Vector2 size = it.GetSize();

                Debug.Log("Active image target:" + name + "  -size: " + size.x + ", " + size.y);
			
                //Evertime the target found it will show “name of target” on the TextTargetName. Button, Description and Panel will visible (active)

                TextTargetName.GetComponent<Text>().text = name;
                ButtonAction.gameObject.SetActive(true);
                TextDescription.gameObject.SetActive(true);
                PanelDescription.gameObject.SetActive(true);

                if(name == "Apel")
				{
                    TextDescription.GetComponent<Text>().text = "Buah apel berbentuk bulat dengan ukuran yang seperti bola tenis. Kulitnya halus dan mengkilap dan mempunyai 3 variasi warna yaitu merah, kuning dan hijau. Di dalamnya terdapat biji - biji kecil yang berjumlah 4 - 5 biji. (Warna apel yang biasa ditemukan sehari - hari berwarna merah).";
                }
                if(name == "Semangka")
				{
                    TextDescription.GetComponent<Text>().text = "Buah semangka berbentuk bulat dan besar. Kulitnya keras dan licin dengan warna hijau bergaris hitam. Daging dari buah semangka ada 2 yaitu merah dan kuning. Di dalamnya terdapat biji - biji kecil yang banyak jumlahnya dan berwarna hitam. (Warna daging semangka yang biasanya ditemukan sehari - hari berwarna merah)";
                }
                if(name == "Anggur")
				{
                    TextDescription.GetComponent<Text>().text = "Buah anggur berbentuk kecil dan bulat, tumbuh dalam kelompok yang disebut tandan. Kulitnya halus dan bisa berwarna hijau, merah, ungu, atau hitam. Daging buah anggur berair dan manis. Di dalamnya terdapat biji - biji kecil yang berjumlah 2 - 4 biji ";
                }
                if(name == "Ceri")
				{
                    TextDescription.GetComponent<Text>().text = "Buah ceri berbentuk kecil dan bulat, biasanya berukuran sekitar 1-2 cm. Kulitnya halus dan mengkilap, dengan warna merah terang, merah tua, atau bahkan kuning. Daging buah ceri berair dan manis, dengan rasa yang sedikit asam. Di dalamnya terdapat biji kecil yang keras.";
                }
                if(name == "Stroberi")
				{
                    TextDescription.GetComponent<Text>().text = "Buah stroberi berbentuk kecil, berbentuk sedikit menyerupai hati, dan biasanya berukuran sekitar 2-3 cm. Kulitnya berwarna merah cerah dengan bintik-bintik kecil yang merupakan biji di permukaannya. Buah stroberi memiliki daging buah yang berair dan manis, dengan rasa yang sedikit asam.";
                }
                if(name == "Labu")
				{
                    TextDescription.GetComponent<Text>().text = "Buah labu mempunyai bentuk yang bervariasi, dari bulat hingga lonjong, dengan ukuran yang bisa sangat besar. Kulitnya keras dan tebal, berwarna oranye, hijau, atau kuning, sering dengan alur yang dalam. Daging buah labu berwarna oranye cerah, lembut, dan sedikit manis. Di dalamnya terdapat biji - biji sedang yang banyak jumlahnya dan berwarna putih";
                }
                if(name == "Alpukat")
				{
                    TextDescription.GetComponent<Text>().text = "Buah alpukat berbentuk menyerupai buah pir, dengan kulit luar yang kasar dan berwarna hijau tua atau cokelat. Bagian dalam buah alpukat terdiri dari daging buah berwarna hijau muda yang lembut dan berkrim, serta biji besar berwarna cokelat di tengahnya.";
                }
                if(name == "Kiwi")
				{
                    TextDescription.GetComponent<Text>().text = "Buah kiwi adalah buah berukuran kecil yang berbentuk oval, dengan kulit luar yang berwarna cokelat dan berbulu halus. Daging buahnya berwarna hijau terang dengan pola biji-biji kecil berwarna hitam yang tersusun melingkar di tengah. Kiwi memiliki rasa yang unik—manis dan sedikit asam—serta tekstur yang lembut dan berair.";
                }

                
            }
        }
    }
}