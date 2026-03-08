🗳️ Seçim İstatistik ve Analiz Sistemi (C# & SQL)
Bu proje, seçim süreçlerini dijital ortamda simüle eden, verileri merkezi bir SQL veritabanında saklayan ve bu verileri görsel grafikler (Chart & Progress Bar) üzerinden analiz eden bir Windows Form uygulamasıdır.

🚀 Özellikler
Dinamik Veri Girişi: İlçe bazlı olarak A, B, C, D ve E partilerinin oy sayılarını sisteme kaydedebilme.

SQL Veri Kalıcılığı: Girilen tüm oyların anlık olarak SQL Server veritabanına aktarılması ve oradan çekilmesi.

Merkezi İstatistik Paneli: Tüm ilçelerden gelen verilerin toplanarak genel oy dağılımının Chart kontrolü ile görselleştirilmesi.

Detaylı İlçe Analizi: ComboBox üzerinden seçilen ilçeye özel oy oranlarının Progress Bar'lar ile dinamik olarak görüntülenmesi.

🛠️ Kullanılan Teknolojiler
Programlama Dili: C# (.NET Framework)

Arayüz: Windows Forms (WinForms)

Veritabanı: MS SQL Server

Veri Erişimi: ADO.NET (SqlDataAdapter, SqlCommand)

Görselleştirme: System.Windows.Forms.DataVisualization.Charting

🗄️ Veritabanı Yapısı
Proje, verileri yönetmek için aşağıdaki tablo yapısını kullanmaktadır:

TBLILCE: İlçelerin isimlerini ve her parti için girilen oy sayılarını tutar.

ID (tinyint)

ILCEAD (varchar)

APARTI, BPARTI, CPARTI, DPARTI, EPARTI (smallint)

⚙️ Kurulum ve Yapılandırma
Repo Klonlama: git clone https://github.com/yelda-batti0/Veri_Tabanli_Grafik_Secim_Istatistik.git

Veritabanı Oluşturma: SQL Server üzerinde bir veritabanı oluşturun ve TBLILCE tablosunu hazırlayın.

Bağlantı Ayarı: Kod içerisinde yer alan SqlConnection dizesini (connection string) kendi yerel SQL Server adresinize göre güncelleyin.

Çalıştırma: Visual Studio üzerinden projeyi Start diyerek başlatın.

👨‍💻 Geliştirici
İsim: Yelda Battı - Sakarya Üniversitesi Bilişim Sistemleri Mühendisliği Öğrencisi
