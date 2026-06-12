using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormOgrenciKayit.Crud;

namespace WindowsFormOgrenciKayit
{
    public partial class frm_OgrenciEkle : Form
    { 
        public frm_OgrenciEkle()
        {
            InitializeComponent();
        }

        Ogrenci_CRUD _CRUD = new Ogrenci_CRUD();
        private int ID = 0;

       
        public frm_OgrenciEkle(int ID_)
        {
            this.ID = ID_;
            InitializeComponent();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frm_OgrenciEkle_Load(object sender, EventArgs e)
        {
            if(ID > 0) //Güncelle
            {
                Ogrenci ogr = _CRUD.GetOgrenci(ID);
                if (ogr != null)
                {
                    txt_Ad.Text = ogr.Ad;
                    txt_Soyad.Text = ogr.Soyad;
                    txt_Numara.Text = ogr.Numara.ToString();
                }
            }
            else
            {
                //Yeni kayıt

            }
                    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ogrenci ogrenci = new Ogrenci();
            ogrenci.Numara = Convert.ToInt32(txt_Numara.Text);
            ogrenci.Ad = txt_Ad.Text;
            ogrenci.Soyad = txt_Soyad.Text;
            ogrenci.Id = ID;
            ogrenci.DogumTarihi = date_DogumTarihi.Value;


            if (ID ==0)
                _CRUD.OgrenciEkle(ogrenci);
            else
                _CRUD.OgrenciGuncelle(ogrenci);

            this.Close();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
