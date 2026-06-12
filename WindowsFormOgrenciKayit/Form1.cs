using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormOgrenciKayit.Crud;


namespace WindowsFormOgrenciKayit
{
    public partial class Form1 : Form
    {
        Ogrenci_CRUD cRUD = new Ogrenci_CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetListe();

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            GetListe();
        }
        public void GetListe()
        {
            grid_liste.Rows.Clear();
            List<Ogrenci> ogrencis = cRUD.GetOgrenciListe();

            foreach (Ogrenci ogrenci in ogrencis)
            {
                grid_liste.Rows.Add();
                grid_liste.Rows[grid_liste.RowCount - 1].Cells["ID"].Value = ogrenci.Id;
                grid_liste.Rows[grid_liste.RowCount - 1].Cells["Ad"].Value = ogrenci.Ad;
                grid_liste.Rows[grid_liste.RowCount - 1].Cells["Soyad"].Value = ogrenci.Soyad;
                grid_liste.Rows[grid_liste.RowCount - 1].Cells["Numara"].Value = ogrenci.Numara;
                grid_liste.Rows[grid_liste.RowCount - 1].Cells["DogumTarihi"].Value = ogrenci.DogumTarihi.ToString("dd/MM/yyyy");

            }
        }

        private void btnOgrenciEkle_Click(object sender, EventArgs e)
        {
            frm_OgrenciEkle frm = new frm_OgrenciEkle();
            frm.ShowDialog();
            GetListe();

        }

        private void grid_Liste_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (grid_liste.Columns[e.ColumnIndex].Name != "btn_kayitGuncelle"  && e.ColumnIndex != 6)
                return;

            if (e.RowIndex == -1)
                return;

            int ID = Convert.ToInt32(grid_liste.Rows[e.RowIndex].Cells["ID"].Value);
            label2.Text = ID.ToString();

            if (grid_liste.Columns[e.ColumnIndex].Name == "btn_kayitGuncelle")
            {
                frm_OgrenciEkle frm = new frm_OgrenciEkle(ID);
                frm.ShowDialog();
                GetListe();
            }
            else
            {
                //Veri Silme 
                cRUD.OgrenciSil(ID);
                GetListe();
            }


        }

        private void grid_liste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}