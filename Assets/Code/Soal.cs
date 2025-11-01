using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Soal : MonoBehaviour
{
    public TextAsset assetSoal;

    private string[] soal;
    private string[,] soalBag;

    int indexSoal;
    int maxSoal;
    char kunciJ;

    public Text txtSoal, txtOpsiA, txtOpsiB, txtOpsiC, txtOpsiD;

    bool isHasil;
    private float durasi;
    public float durasiPenilaian;

    int jwbBenar, jwbSalah;
    float nilai;

    public GameObject panel;
    public GameObject imgPenilaian, imgHasil;
    public Text txtHasil;

    public Button backButton;

    public GameObject BenarObj;
    public GameObject SalahObj;

    private bool keduaKaliTampilkanSoal = true;

    // Tambahan: urutan acak soal
    private List<int> soalUrutAcak;

    void Start()
    {
        MulaiKuis();

        if (backButton != null)
        {
            backButton.onClick.AddListener(ResetKuis);
        }
    }

    private void OlahSoal()
    {
        for (int i = 0; i < soal.Length; i++)
        {
            string[] tempSoal = soal[i].Split('+');
            for (int j = 0; j < tempSoal.Length; j++)
            {
                soalBag[i, j] = tempSoal[j];
            }
        }
    }

    private void TampilkanSoal()
    {
        if (indexSoal < maxSoal)
        {
            int soalIndex = soalUrutAcak[indexSoal];

            txtSoal.text = soalBag[soalIndex, 0];
            txtOpsiA.text = soalBag[soalIndex, 1];
            txtOpsiB.text = soalBag[soalIndex, 2];
            txtOpsiC.text = soalBag[soalIndex, 3];
            txtOpsiD.text = soalBag[soalIndex, 4];
            kunciJ = soalBag[soalIndex, 5][0];

            if (!keduaKaliTampilkanSoal)
            {
                BenarObj.SetActive(true);
                SalahObj.SetActive(true);
            }
            else
            {
                keduaKaliTampilkanSoal = false;
            }
        }
    }

    public void Opsi(string opsiHuruf)
    {
        CheckJawaban(opsiHuruf[0]);

        if (indexSoal == maxSoal - 1)
        {
            isHasil = true;
        }
        else
        {
            indexSoal++;
        }

        panel.SetActive(true);
        durasiPenilaian = durasi;
    }

    private float HitungNilai()
    {
        return nilai = (float)jwbBenar / maxSoal * 100;
    }

    private void CheckJawaban(char huruf)
    {
        if (huruf.Equals(kunciJ))
        {
            BenarObj.SetActive(true);
            SalahObj.SetActive(false);
            jwbBenar++;
        }
        else
        {
            SalahObj.SetActive(true);
            BenarObj.SetActive(false);
            jwbSalah++;
        }
    }

    void Update()
    {
        if (panel.activeSelf)
        {
            durasiPenilaian -= Time.deltaTime;

            if (isHasil)
            {
                imgPenilaian.SetActive(true);
                imgHasil.SetActive(false);

                if (durasiPenilaian <= 0)
                {
                    txtHasil.text = "Jumlah benar : " + jwbBenar + "\nJumlah Salah : " + jwbSalah + "\n\nNilai : " + HitungNilai();

                    imgPenilaian.SetActive(false);
                    imgHasil.SetActive(true);
                    durasiPenilaian = 0;
                }
            }
            else
            {
                imgPenilaian.SetActive(true);
                imgHasil.SetActive(false);

                if (durasiPenilaian <= 0)
                {
                    panel.SetActive(false);
                    durasiPenilaian = durasi;

                    TampilkanSoal();
                }
            }
        }
    }

    public void MulaiKuis()
    {
        durasi = durasiPenilaian + 1;

        soal = assetSoal.ToString().Split('#');
        soalBag = new string[soal.Length, 6];
        maxSoal = soal.Length;
        OlahSoal();

        indexSoal = 0;
        jwbBenar = 0;
        jwbSalah = 0;
        nilai = 0;
        isHasil = false;

        // Buat urutan acak soal
        soalUrutAcak = new List<int>();
        for (int i = 0; i < soal.Length; i++) soalUrutAcak.Add(i);
        for (int i = 0; i < soalUrutAcak.Count; i++)
        {
            int rnd = Random.Range(i, soalUrutAcak.Count);
            int temp = soalUrutAcak[i];
            soalUrutAcak[i] = soalUrutAcak[rnd];
            soalUrutAcak[rnd] = temp;
        }

        TampilkanSoal();

        BenarObj.SetActive(false);
        SalahObj.SetActive(false);
        panel.SetActive(false);
        durasiPenilaian = durasi;
    }

    public void ResetKuis()
    {
        MulaiKuis();
        panel.SetActive(false);
    }
}
