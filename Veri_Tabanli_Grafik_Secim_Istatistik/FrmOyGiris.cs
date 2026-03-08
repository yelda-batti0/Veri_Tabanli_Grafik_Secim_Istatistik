using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Veri_Tabanli_Grafik_Secim_Istatistik
{
    public partial class FrmOyGiris : Form
    {
        public FrmOyGiris()
        {
            InitializeComponent();
        }


        SqlConnection baglanti = new SqlConnection("Data Source=.;Initial Catalog=DbSecimProje;Integrated Security=True");
        private void btnoy_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLILCE (ILCEAD,APARTI,BPARTI,CPARTI,DPARTI,EPARTI) values (@p1,@p2,@p3,@p4,@p5,@p6)", baglanti);
            komut.Parameters.AddWithValue("@p1", txtilcead.Text);
            komut.Parameters.AddWithValue("@p2", txtaprt.Text);
            komut.Parameters.AddWithValue("@p3", txtbprt.Text);
            komut.Parameters.AddWithValue("@p4", txtcprt.Text);
            komut.Parameters.AddWithValue("@p5", txtdprt.Text);
            komut.Parameters.AddWithValue("@p6", txteprt.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Oy Girişi Yapıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btngrfk_Click(object sender, EventArgs e)
        {
            FrmGrafikler fr = new FrmGrafikler();
            fr.Show();
        }

        private void btncikis_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
