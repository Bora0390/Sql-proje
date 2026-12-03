using MySqlConnector;
using System.Data;



namespace Sql_proje

{
    public partial class Form1 : Form
    {
        DataTable dtKayitlar = new DataTable();
        int currentIndex = 0;
        string connectionString = "server=localhost;port=3306;database=proje;uid=root;pwd=123321;";

        public Form1()
        {
            InitializeComponent();
        }
        private void VerileriYukle()
        {
            dtKayitlar.Clear(); // Artık burada hata vermeyecektir
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM visualstudio";
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    da.Fill(dtKayitlar);
                }

                if (dtKayitlar.Rows.Count > 0)
                {
                    currentIndex = 0;
                    KaydiGoster(currentIndex);
                }
            }
        }
        private void KaydiGoster(int index)
        {
            if (dtKayitlar.Rows.Count > 0 && index >= 0 && index < dtKayitlar.Rows.Count)
            {
                textBox1.Text = dtKayitlar.Rows[index]["ad"].ToString();
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Lütfen bir isim giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            string connectionString = "server=localhost;port=3306;database=proje;uid=root;pwd=123321;";

            string girilenAd = textBox1.Text.Trim();
            string query = "INSERT INTO visualstudio (ad) VALUES (@ad)";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", girilenAd);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("İsim başarıyla kaydedildi!");
                        VerileriYukle(); 
                        textBox1.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--; // Sırayı bir geri al
                KaydiGoster(currentIndex);
            }
            else
            {
                MessageBox.Show("Zaten ilk kayıttasınız!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (currentIndex < dtKayitlar.Rows.Count - 1)
            {
                currentIndex++; // Sırayı bir ileri al
                KaydiGoster(currentIndex);
            }
            else
            {
                MessageBox.Show("Zaten en son kayıttasınız!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dtKayitlar.Rows.Count == 0) 
            {
                MessageBox.Show("Silinecek kayıt bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int silinecekId = Convert.ToInt32(dtKayitlar.Rows[currentIndex]["id"]);
            string silinecekAd = dtKayitlar.Rows[currentIndex]["ad"].ToString();

            // Kullanıcıya kimin silineceğini açıkça gösterelim
            DialogResult onay = MessageBox.Show($"'{silinecekAd}' isimli kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        // sadece o ID'ye sahip satırı siliyoruz
                        string query = "DELETE FROM visualstudio WHERE id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", silinecekId);
                            int etkilenen = cmd.ExecuteNonQuery();

                            if (etkilenen > 0)
                            {
                                MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                
                                VerileriYukle();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message);
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Güncellenecek isim boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtKayitlar.Rows.Count == 0)
            {
                MessageBox.Show("Güncellenecek kayıt bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            int guncellenecekId = Convert.ToInt32(dtKayitlar.Rows[currentIndex]["id"]);
            string yeniAd = textBox1.Text.Trim();

            // Veritabanında güncelleme sorgusu
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE visualstudio SET ad = @ad WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", yeniAd);
                        cmd.Parameters.AddWithValue("@id", guncellenecekId);

                        int etkilenen = cmd.ExecuteNonQuery();

                        if (etkilenen > 0)
                        {
                            MessageBox.Show("Kayıt başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                         
                            VerileriYukle();
                            KaydiGoster(currentIndex);
                        }
                        else
                        {
                            MessageBox.Show("Güncelleme yapılamadı.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}
