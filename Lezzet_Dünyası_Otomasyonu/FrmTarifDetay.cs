using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Lezzet_dünyasi_otomasyonu
{
    public partial class FrmTarifDetay : Form
    {
        private readonly string _yemekAdi;
    

        public FrmTarifDetay(string yemekAdi)
        {
            InitializeComponent();
            _yemekAdi = yemekAdi;

        }
        public FrmTarifDetay(Tarif t)
        {
            InitializeComponent();

            lblYemekAdi.Text = t.Ad;
            txtMalzemeler.Text = "- " + string.Join("\r\n- ", t.Malzemeler);
            txtSure.Text = t.Sure;
            txtKisiSayi.Text = t.Kisi;
            txtKalori.Text = t.Kalori;
            txtHazirlanis.Text = t.Hazirlanis;

            picAsama1.Image = t.Asama1;
            picAsama2.Image = t.Asama2;
            picAsama3.Image = t.Asama3;

            picAsama1.SizeMode = PictureBoxSizeMode.Zoom;
            picAsama2.SizeMode = PictureBoxSizeMode.Zoom;
            picAsama3.SizeMode = PictureBoxSizeMode.Zoom;
        }

     

        private void FrmTarifDetay_Load(object sender, EventArgs e)
        {
            if (_yemekAdi != null)
            {
                lblYemekAdi.Text = _yemekAdi;

                switch (_yemekAdi)
                {
                    //1)Çorbalar
                    case "Sebzeli Tavuk Çorbası":
                        txtMalzemeler.Text =
                            "- Dolu bir kase haşlanmış tavuk\r\n" +
                            "- 3-4 kaşık zeytinyağı\r\n" +
                            "- 1 küçük soğan\r\n" +
                            "- 1 tane büyük havuç\r\n" +
                            "- 2 tane patates\r\n" +
                            "- 1 tane biber\r\n" +
                            "- 2 diş sarımsak\r\n" +
                            "- 1 kaşık un\r\n" +
                            "- 1 çay bardağına yakın şehriye(isteğe bağlı)\r\n" +
                            "- Tavuk suyu (tavuğu haşladığımız su)\r\n" +
                            "- Tuz, karabiber, kırmızı biber\r\n" +
                            "- Üzeri için dereotu\r\n" +
                            "Not: istediğiniz sebzeleri ekleyebilirsiniz.\r\n";

                        txtHazirlanis.Text =
                            "Öncelikle tavuğumuzu haşlayıp, haşlama suyunu da dökmeyip bir kenara alıyoruz.\r\n" +
                            "Tavuğu didikleyip hazır hale getiriyoruz.\r\n" +
                            "Tenceremize yağı ile yemeklik doğranmış soğanı alıp kavuruyoruz.\r\n" +
                            "Ve sırayla küp küp doğradığımız havucu, patatesi, biberi ve sarımsakları ekliyoruz.\r\n" +
                            "Bir kaç dakika da onları kavurup unumuzu ekliyoruz ve un ile de bir kaç dakika kavurduktan sonra yavaş yavaş tavuk suyunu koyuyoruz ve sebzeler yumuşamaya yakın haşlanmış tavuğu ve şehriyemizi de koyup kaynamaya bırakıyoruz.\r\n" +
                            "Bu arada baharatları da ekleyebilirsiniz.\r\nSebzelerin hepsi yumuşadıktan sonra altını kapatıyoruz ve ince kıyılmış dereotunu çorbamıza ekliyoruz\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "20dk Hazırlık, 25dk Pişirme";
                        txtKisiSayi.Text = "6-8 Kişilik";
                        txtKalori.Text = "Kase başına 220 kcal";

                        AsamaFotolariYukle("SebzeliTavukCorbasi1.jpeg", "SebzeliTavukCorbasi2.jpeg", "SebzeliTavukCorbasi3.jpeg");
                        break;

                    case "Mercimek Çorbası":
                        txtMalzemeler.Text =
                            "- 2 su bardağı kırmızı mercimek\r\n" +
                            "- 1 adet soğan\r\n" +
                            "- 2 yemek kaşığı un\r\n" +
                            "- 1 adet havuç\r\n" +
                            "- Yarım yemek kaşığı biber ya da  domates salçası (rengi kırmızı olsun isterseniz artırabilir ya da hiç kullanmayabilirsiniz)\r\n" +
                            "- 1 tatlı kaşığı tuz\r\nYarım çay kaşığı karabiber\r\n" +
                            "- 1 çay kaşığı kimyon (isteğe bağlı)\r\n" +
                            "- 2 litre sıcak su\r\n" +
                            "- 5 yemek kaşığı sıvı yağ\r\n" +
                            "-Sosu için:\r\n" +
                            "2 yemek kaşığı tereyağı\r\n" +
                            "1 tatlı kaşığı kırmızı toz biber";

                        txtHazirlanis.Text =
                            "Kırmızı mercimek çorbası için sıvı yağı tencereye alınarak yemeklik doğranan soğanlar hafif pembeleşinceye kadar kavrulur.\r\n" +
                            "Daha sonra un ilave edilerek kısık ateşte kavurmaya devam edilir.\r\n" +
                            "Salça kullanılacak ise salça ilave edilir, kavrulduktan sonra küp küp doğranmış havuç ve iyice yıkanıp suyu süzülen mercimekler ilave edilir.\r\n" +
                            "Üzerine su eklenerek karıştırılır ve tencerenin kapağı kapatılır. Çorbamız kaynayana kadar orta ateşte, kaynadıktan sonra mercimekler ve havuçlar yumuşayana kadar ara ara karıştırılarak kısık ateşte pişirilir.\r\n" +
                            "Çorba piştikten sonra el blenderı ile güzelce ezilir. Eğer blenderiniz yoksa süzgeçten de geçirebilirsiniz.\r\n" +
                            "Karabiber, tuz ve isteğe bağlı olarak kimyon eklenir ve karıştırılır. 5 dakika daha pişirilerek ocaktan alınır.\r\n" +
                            "Kıvamı koyu gelirse size, bir miktar su ilave edilerek bir taşım kaynatılır.\r\n" +
                            "Bu arada küçük bir tavaya iki yemek kaşığı tereyağı alınır, kızdırılır ve bir tatlı kaşığı kırmızı toz biber eklenerek ocaktan alınır.\r\n" +
                            "Mercimek çorbası servis kasesine alındıktan sonra üzerine kırmızı biberli sos gezdirilir ve bir dilim limon ile servis edilir.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "40-45 dk";
                        txtKisiSayi.Text = "8-10 Kişilik";
                        txtKalori.Text = "Kase başına 225 kcal";

                        AsamaFotolariYukle("MercimekCorbasi1.jpeg", "MercimekCorbasi2.jpeg", "MercimekCorbasi3.jpeg");
                        break;

                    case "Ezogelin Çorbası":
                        txtMalzemeler.Text =
                            "1 su bardağı kırmızı mercimek\r\n" +
                            "10 su bardağı su ( 2 litre)\r\n" +
                            "1 tepeleme dolu yemek kaşığı domates salçası\r\n" +
                            "1 yemek kaşığı tereyağı\r\n" +
                            "3 yemek kaşığı bulgur\r\n" +
                            "3 yemek kaşığı pirinç\r\n" +
                            "3 yemek kaşığı sıvı yağ\r\n" +
                            "1 adet kuru soğan\r\n" +
                            "1 diş sarımsak\r\n" +
                            "2 tatlı kaşığı kurunane\r\n" +
                            "1 tatlı kaşığı pulbiber\r\n" +
                            "1 tatlı kaşığı tuz (Silme)\r\n" +
                            "1 adet tavuk bulyon";

                        txtHazirlanis.Text =
                            "Düdüklü tenceremizi ocağa alalım.\r\n" +
                            "Öncelikle yağları ilave edip eritelim üzerine küçük küpler halinde yemeklik doğranmış soğan ve sarımsağı ekleyelim hafif rengi değişene kadar kavuralım.\r\n" +
                            "Salçayı ekleyip 2-3 tur çevirelim yıkanmış mercimek bulgur pirinci ekleyip 2-3 dakika kavuralım.\r\n" +
                            "Ardından üzeri suyu ezilmiş bulyonu baharatları, tuzu ilave edip karıştırdıktan sonra kapağı kapatalım orta ateşte pişirmeye bırakalım.\r\n" +
                            "Tencere fıslamaya başlayınca dakika tutup 10- 15 dakika pişirelim süre dolduktan sonra havasını aldığımız tencereye normal kapak kapatıp bu şekilde 10 dakika kadar harlı ateşte pişirildikten sonra servise hazır\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "5dk Hazırlık, 25dk Pişirme";
                        txtKisiSayi.Text = "6-8 Kişilik";
                        txtKalori.Text = "Kase başına 130-165 kcal";

                        AsamaFotolariYukle("Ezogelin1.jpeg", "Ezogelin2.jpeg", "Ezogelin3.jpeg");
                        break;

                    case "Erişteli Yeşil Mercimek Çorbası":
                        txtMalzemeler.Text =
                            "1 su bardağı yeşil mercimek\r\n" +
                            "1 su bardağı erişte\r\n" +
                            "1 adet soğan\r\n" +
                            "1,5 yemek kaşığı salça\r\n" +
                            "1,5 litre su\r\n" +
                            "Tuz, pulbiber, nane";

                        txtHazirlanis.Text =
                            "Tencereye yıkanmış mercimeği alarak üzerini biraz fazla geçecek kadar su ekleyip haşlayalım.\r\n" +
                            "Haşlanan mercimeği süzerek kara suyu gidene kadar sudan geçirelim.\r\n" +
                            "Tencereye küp doğranmış soğanı alarak kavuralım.\r\n" +
                            "Ardından salça ve baharatları ekleyerek kavurmaya devam edelim.\r\n" +
                            "Baharatı kavurursanız suyun rengi daha güzel olacaktır.\r\n" +
                            "Kavrulunca su ve mercimeği ekleyerek kaynamaya bırakalım.\r\n" +
                            "Kaynayan çorbamıza erişteyi ekleyerek kısık ateşte 10 dakika kadar pişirip özleşmesini sağlayalım.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "10dk Hazırlık, 25dk Pişirme";
                        txtKisiSayi.Text = "6-8 Kişilik";
                        txtKalori.Text = "Kase başına 140-190 kcal";

                        AsamaFotolariYukle("EristeliMercimek1.jpeg", "EristeliMercimek2.jpeg", "EristeliMercimek3.jpeg");
                        break;

                    //2)Ana Yemekler

                    case "Tepsi Kebabı":
                        txtMalzemeler.Text =
                            "Kebap için:\r\n" +
                            "- 750 gram orta yağlı dana veya kuzu kıyma\r\n" +
                            "- 2 adet orta boy kuru soğan\r\n" +
                            "- 3 adet yeşil biber\r\n" +
                            "- 2 adet kırmızı kapya biber\r\n" +
                            "- 2 diş sarımsak\r\n" +
                            "- Yarım demet maydanoz\r\n" +
                            "- 1 tatlı kaşığı tuz\r\n" +
                            "- 1 çay kaşığı karabiber\r\n" +
                            "- 1 tatlı kaşığı pul biber\r\n" +
                            "- 1 çay kaşığı kimyon\r\n" +
                            "Üzeri için:\r\n" +
                            "- 2 adet domates\r\n" +
                            "- 2 adet yeşil biber\r\n" +
                            "Sosu için:\r\n" +
                            "- 1 yemek kaşığı domates salçası\r\n" +
                            "- 1 su bardağı sıcak su\r\n" +
                            "- 1 yemek kaşığı sıvı yağ";

                        txtHazirlanis.Text =
                            "1. Sebzeleri hazırla\r\n\r\n" +
                            "Soğanları, yeşil biberleri, kapya biberleri, sarımsağı ve maydanozu çok küçük doğra. İstersen mutfak robotundan da geçirebilirsin. Fazla sulandırmamaya dikkat et.\r\n\r\n" +
                            "2. Kıymalı harcı hazırla\r\n\r\nGeniş bir kaba kıymayı al. Doğradığın sebzeleri ve baharatları ekle. Bütün malzemeler birbirine karışana kadar güzelce yoğur.\r\n\r\n" +
                            "3. Tepsiye yay\r\n\r\n" +
                            "Fırın tepsisini hafifçe yağla. Kıymalı harcı tepsiye eşit şekilde yay. Elinle bastırarak yaklaşık 1-2 cm kalınlığında düzleştir.\r\n\r\n" +
                            "4. Üzerini süsle\r\n\r\n" +
                            "Domatesleri dilimle. Yeşil biberleri de hazırlayıp kebabın üzerine yerleştir.\r\n\r\n" +
                            "5. Sosunu hazırla\r\n\r\n" +
                            "Salçayı sıcak su ve sıvı yağ ile karıştır. Hazırladığın sosu tepsinin kenarlarından ve üzerine gezdirerek dök.\r\n\r\n" +
                            "6. Fırında pişir\r\n\r\n" +
                            "Önceden ısıtılmış 200 derece fırında yaklaşık 35-45 dakika pişir. Kıymanın tamamen piştiğinden emin olduktan sonra servis için hazırla." +
                            "Afiyet olsun!";

                        txtSure.Text = "55-65dk";
                        txtKisiSayi.Text = "4-6 Kişilik";
                        txtKalori.Text = "Porsiyon başına 450 kcal";

                        AsamaFotolariYukle("TepsiKebabi1.jpeg", "TepsiKebabi2.jpeg", "TepsiKebabi3.jpeg");
                        break;

                    case "Tavuklu Mantarlı Sote":
                        txtMalzemeler.Text =
                            "1 adet tavuk göğsü(350-400gr)\r\n" +
                            "1 çay kaşığı kekik\r\n" +
                            "Yarım çay bardağı ılık su\r\n" +
                            "3 yemek kaşığı sıvı yağ\r\n" +
                            "1 adet soğan\r\n" +
                            "2 diş sarımsak\r\n" +
                            "2 adet yeşil biber\r\n" +
                            "2 adet kırmızı biber\r\n" +
                            "1 tatlı kaşığı biber salçası\r\n" +
                            "2 adet domates\r\n" +
                            "1 adet küp şeker\r\n" +
                            "600g kültür mantarı\r\n" +
                            "1 tatlı kaşığı tuz\r\n" +
                            "1 çay kaşığı karabiber\r\n" +
                            "Yarım çay kaşığı kimyon\r\n" +
                            "1 su bardağı sıcak su";

                        txtHazirlanis.Text =
                            "1- Isıttığımız tavamıza kuşbaşı doğranmış bir adet tavuk göğsünü alalım. \r\n" +
                            "2- Üzerine bir çay kaşığı kekik ve yarım çay bardağı ılık su ilave ederek karıştıralım.\r\n" +
                            "3- Tavuklarımızı ara ara karıştırarak suyunu çekinceye kadar pişmeye bırakalım. \r\n" +
                            "4- Daha sonra tavuklarımıza üç yemek kaşığı sıvı yağ ekleyerek karıştıralım. \r\n" +
                            "5- Yemeklik doğranmış bir büyük boy soğanı, minik minik doğranmış iki diş sarımsağı, ince ince doğranmış iki adet yeşil ve kırmızı biberi, bir tatlı kaşığı biber salçasını ilave edip tavukları ezmeden nazikçe karıştıralım.\r\n" +
                            "6- Kabuğunu soyup küp küp doğradığımız iki adet domatesi, bir küp şekeri, 600 gr kültür mantarını, bir tatlı kaşığı tuzu, bir çay kaşığı karabiberi, yarım çay kaşığı kimyon ve bir su bardağı sıcak suyu ekleyelim. Malzemelerimizi iyice karıştıralım. Küp şeker yerine bir çay kaşığı toz şeker de kullanılabilir veya tercihe bağlı kullanmayabilirsiniz. Burada eklemek istiyorum mantarları pişirmeden önce yıkaması pek tavsiye edilmez, yine de sizin tercihinize bağlı, nemli bir bez veya kağıt havlu ile güzelce silmenize yeterli olacaktır. Ayrıca mantarlarımızı limonlu su içerisinde bekletirseniz kararmasını önleyerek beyaz kalmasını sağlamış olursunuz. \r\n" +
                            "7- Tavamızın kapağını kapatalım. Sebzeler yumuşayıncaya kadar ara ara karıştırarak pişmeye bırakalım. Eğer tavuklu mantar sotemizi daha sulu seviyorsanız biraz daha su ilavesi yaparak pişirebilirsiniz. \r\n8- Yemeğimizin piştiğinden emin olduktan sonra ocağı kapatalım. Tavuklu mantar sotemizin üzerine isteğe bağlı maydanoz serperek servis edelim.  ";

                        txtSure.Text = "35-40 dk";
                        txtKisiSayi.Text = "4 Kişilik";
                        txtKalori.Text = "Porsiyon başına 225 kcal";

                        AsamaFotolariYukle("Tavuksote1.jpeg", "Tavuksote2.jpg", "Tavuksote3.jpg");
                        break;

                    case "Mantı":
                        txtMalzemeler.Text =
                            "Hamuru için:\r\n\r\n" +
                            "3 su bardağı un\r\n" +
                            "1 adet yumurta\r\n" +
                            "1 çay bardağı su (kontrollü ekle)\r\n" +
                            "1 tatlı kaşığı tuz\r\n" +
                            "İç harcı için:\r\n" +
                            "250 gram kıyma\r\n" +
                            "1 adet kuru soğan\r\n" +
                            "1 çay kaşığı tuz\r\n" +
                            "Yarım çay kaşığı karabiber\r\n" +
                            "Yarım çay kaşığı pul biber\r\n" +
                            "Üzeri için:\r\n\r\n" +
                            "1,5 su bardağı yoğurt\r\n" +
                            "2 diş sarımsak\r\n" +
                            "2 yemek kaşığı tereyağı\r\n" +
                            "1 yemek kaşığı salça\r\n" +
                            "Nane ve pul biber";

                        txtHazirlanis.Text =
                            "1. Hamurun hazırlanması\r\n\r\n" +
                            "Unu geniş bir kaba al. Yumurtayı, tuzu ve suyu ekle. Sert ve pürüzsüz bir hamur elde edene kadar yaklaşık 10 dakika yoğur. Üzerini kapatıp 20 dakika dinlendir.\r\n\r\n" +
                            "2. İç harcın hazırlanması\r\n" +
                            "Kıymayı bir kaba al. Rendelenmiş soğanı, tuzu, karabiberi ve pul biberi ekleyerek iyice karıştır.\r\n\r\n" +
                            "3. Hamurun açılması ve kesilmesi\r\n\r\n" +
                            "Püf Noktası\r\n" +
                            "Dinlenen hamuru bezelere ayır. Her bezeyi un serperek ince şekilde aç. Ardından küçük kareler hâlinde kes.\r\n\r\n" +
                            "4. Mantıların doldurulması ve kapatılması\r\n" +
                            "Her hamur karesinin ortasına az miktarda kıymalı harç koy. Köşelerini birleştirerek bohça şeklinde kapat. Açılmamalarına dikkat et.\r\n\r\n" +
                            "5. Mantıların pişirilmesi\r\n\r\n" +
                            "Mantının Dağılmaması İçin Ne Yapmalı?\r\n" +
                            "Bir tencerede bol su kaynat. Biraz tuz ekle. Mantıları kaynayan suya at ve yaklaşık 12-15 dakika pişir. Mantılar yumuşadığında süz.\r\n\r\n" +
                            "6. Sarımsaklı yoğurdun hazırlanması\r\n\r\n" +
                            "Yoğurdu bir kaseye al. Sarımsakları ezerek ekle ve güzelce karıştır.\r\n\r\n" +
                            "7. Salçalı sosun hazırlanması\r\n\r\n" +
                            "Sarımsaklı Yoğurtlu ve Salçalı Mantı Sosu\r\n" +
                            "Tavada tereyağını erit. Salçayı ekleyip kavur. Ardından pul biber ve nane ilave ederek karıştır.\r\n\r\n" +
                            "8. Servis zamanı!\r\n\r\n" +
                            "Mantıları tabağa al. Üzerine sarımsaklı yoğurdu dök. Son olarak hazırladığın tereyağlı salçalı sosu gezdir.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "60-80 dk";
                        txtKisiSayi.Text = "4 Kişilik";
                        txtKalori.Text = "Porsiyon başına 600 kcal";

                        AsamaFotolariYukle("Manti1.jpeg", "Manti2.jpeg", "Manti3.jpeg");
                        break;

                    case "İzmir Köfte":
                        txtMalzemeler.Text =
                            "Köftesi için:\r\n" +
                            "- 500 gram orta yağlı kıyma\r\n" +
                            "- 1 adet orta boy kuru soğan\r\n" +
                            "- 1 adet yumurta\r\n" +
                            "- 3 yemek kaşığı galeta unu\r\n" +
                            "- 1 çay kaşığı tuz\r\n" +
                            "- Yarım çay kaşığı karabiber\r\n" +
                            "- 1 çay kaşığı kimyon\r\n" +
                            "Sebzeleri için:\r\n" +
                            "- 3 adet orta boy patates\r\n" +
                            "- 2 adet yeşil biber\r\n" +
                            "- 2 adet domates\r\n" +
                            "Sosu için:\r\n" +
                            "- 1 yemek kaşığı domates salçası\r\n" +
                            "- 1,5 su bardağı sıcak su\r\n" +
                            "- 2 yemek kaşığı sıvı yağ\r\n" +
                            "- Yarım çay kaşığı tuz";

                        txtHazirlanis.Text =
                            "1. Köfte harcını hazırla\r\n\r\n" +
                            "Kıymayı geniş bir kaba al. Rendelenmiş soğanı, yumurtayı, galeta ununu, tuzu, karabiberi ve kimyonu ekle. Güzelce yoğur.\r\n\r\n" +
                            "2. Köftelere şekil ver\r\n\r\n" +
                            "Hazırladığın harçtan parçalar kopar. Uzun ve oval köfte şekli ver. Köfteleri yaklaşık 15 dakika dinlendir.\r\n\r\n" +
                            "3. Patatesleri hazırla\r\n\r\n" +
                            "Patatesleri soyup elma dilimi şeklinde doğra. İstersen hafifçe kızartabilir veya çiğ olarak kullanabilirsin.\r\n\r\n" +
                            "4. Köfteleri ve sebzeleri tepsiye diz\r\n\r\n" +
                            "Fırın tepsisine bir patates bir köfte olacak şekilde sırala. Aralarına doğranmış domatesleri ve yeşil biberleri yerleştir.\r\n\r\n" +
                            "5. Sosunu hazırla\r\n\r\n" +
                            "Bir kasede salçayı, sıcak suyu, sıvı yağı ve tuzu karıştır. Hazırladığın sosu tepsinin üzerine eşit şekilde dök.\r\n\r\n" +
                            "6. Fırında pişir\r\n\r\n" +
                            "Önceden ısıtılmış 190 derece fırında yaklaşık 35-45 dakika pişir. Patatesler yumuşayıp köfteler tamamen pişince fırından çıkar ve servis için hazırla." +
                            "Afiyet olsun!";

                        txtSure.Text = "55-65 dk";
                        txtKisiSayi.Text = "4 Kişilik";
                        txtKalori.Text = "Porsiyon başına 505 kcal";

                        AsamaFotolariYukle("IzmirKofte1.jpeg", "IzmirKofte2.jpeg", "IzmirKofte3.jpeg");
                        break;

                    //3)Tatlılar

                    case "Kaymaçina":
                        txtMalzemeler.Text =
                            "- 1 litre tam yağlı süt\r\n" +
                            "- 6 adet yumurta\r\n" +
                            "- 1,5 su bardağı toz şeker\r\n" +
                            "- 1 paket vanilin\r\n";

                        txtHazirlanis.Text =
                            "1. Yumurtaları hazırla\r\n\r\n" +
                            "Yumurtaları geniş ve derin bir kaba kır. Mikserle köpük köpük olana kadar yaklaşık 5 dakika çırp.\r\n\r\n" +
                            "2. Şekeri ekle\r\n\r\n" +
                            "Toz şekeri yumurtaların üzerine ilave et. Şeker eriyene kadar çırpmaya devam et.\r\n\r\n" +
                            "3. Sütü ilave et\r\n\r\n" +
                            "Sütü yavaş yavaş karışıma ekle. Ardından vanilini karışıma ekle. Karışımı homojen olana kadar karıştır.\r\n\r\n" +
                            "4. Fırın kabına dök\r\n\r\n" +
                            "Hazırladığın karışımı uygun büyüklükte, ısıya dayanıklı fırın kabına dök.\r\n\r\n" +
                            "5. Fırında pişir\r\n\r\n" +
                            "Önceden ısıtılmış 160 derece fırında yaklaşık 60-75 dakika pişir. Üzeri güzelce kızarıp içi koyulaşınca pişmiş demektir.\r\n\r\n" +
                            "6. Soğumaya bırak\r\n\r\n" +
                            "Fırından çıkardıktan sonra oda sıcaklığına gelmesini bekle. Ardından buzdolabında en az 3 saat dinlendir.\r\n\r\n" +
                            "7. Servis et\r\n\r\n" +
                            "Dilimleyerek veya kaşıkla porsiyonlara ayırarak soğuk servis et.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "4 - 4,5 saat";
                        txtKisiSayi.Text = "6-8 Kişilik";
                        txtKalori.Text = "Porsiyon başına 275-365 kcal";

                        AsamaFotolariYukle("Kaymacina1.jpeg", "Kaymacina2.jpeg", "Kaymacina3.jpeg");
                        break;

                    case "Künefe":
                        txtMalzemeler.Text =
                            "Künefe için:\r\n" +
                            "- 250 gram tel kadayıf\r\n" +
                            "- 200 gram künefe peyniri (yoksa tuzsuz dil peyniri)\r\n" +
                            "- 100 gram tereyağı\r\n" +
                            "- 1 yemek kaşığı pekmez\r\n" +
                            "Şerbeti için:\r\n" +
                            "- 2 su bardağı toz şeker\r\n" +
                            "- 2 su bardağı su\r\n" +
                            "- 1 tatlı kaşığı limon suyu\r\n" +
                            "Üzeri için:\r\n\r\n" +
                            "- Toz Antep fıstığı\r\n";

                        txtHazirlanis.Text =
                            "1. Şerbeti hazırla\r\n\r\n" +
                            "Şeker ve suyu tencereye koy. Kaynamaya başladıktan sonra yaklaşık 10 dakika kaynat. Limon suyunu ekleyip 2 dakika daha kaynat ve soğumaya bırak.\r\n\r\n" +
                            "2. Kadayıfları hazırla\r\n\r\n" +
                            "Tel kadayıfları elinle küçük parçalara ayır. Tereyağını eritip kadayıfların üzerine dök. Her yerine eşit şekilde yedir.\r\n\r\n" +
                            "3. Künefe tepsisini yağla\r\n\r\n" +
                            "Künefe tepsisini tereyağıyla yağla. Pekmezi az miktarda suyla karıştırıp tepsiye ince bir tabaka hâlinde sür.\r\n\r\n" +
                            "4. İlk kadayıf katını yerleştir\r\n\r\n" +
                            "Kadayıfların yarısını tepsiye yay. Elinle veya başka bir tepsiyle iyice bastırarak sıkıştır.\r\n\r\n" +
                            "5. Peyniri ekle\r\n\r\n" +
                            "Peyniri küçük parçalara ayır. Kenarlarda boşluk bırakarak kadayıfın üzerine eşit şekilde dağıt.\r\n\r\n" +
                            "6. Üst katı hazırla\r\n\r\n" +
                            "Kalan kadayıfları peynirin üzerine yerleştir. Tekrar bastırarak sıkıştır.\r\n\r\n" +
                            "7. Künefeyi pişir\r\n\r\n" +
                            "Kısık-orta ateşte alt tarafı kızarana kadar pişir. Bir tabak yardımıyla ters çevir. Diğer tarafını da altın sarısı olana kadar pişir.\r\n\r\n" +
                            "8. Şerbetini dök\r\n\r\n" +
                            "Ocaktan aldığın sıcak künefenin üzerine soğumuş şerbeti gezdir. Birkaç dakika şerbetini çekmesini bekle.\r\n\r\n" +
                            "9. Servis et\r\n\r\n" +
                            "Üzerine bolca toz Antep fıstığı serp. Sıcakken servis et.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "40-45 dk";
                        txtKisiSayi.Text = "4 Kişilik";
                        txtKalori.Text = "Porsiyon başına 830 kcal";

                        AsamaFotolariYukle("Kunefe1.jpeg", "Kunefe2.jpeg", "Kunefe3.jpeg");
                        break;

                    case "Sufle":
                        txtMalzemeler.Text =
                            "- 3 adet yumurta\r\n" +
                            "- 80 gram bitter çikolata\r\n" +
                            "- 50 gram tereyağı\r\n" +
                            "- Yarım su bardağı toz şeker\r\n" +
                            "- 3 yemek kaşığı un\r\n" +
                            "- 1 paket vanilin\r\n" +
                            "- 1 tutam tuz\r\n" +
                            "- Kapları yağlamak için biraz tereyağı\r\n" +
                            "- Üzeri için pudra şekeri\r\n";

                        txtHazirlanis.Text =
                            "1. Çikolata ve tereyağını erit\r\n\r\n" +
                            "Tereyağını küçük bir tavada erit. Bitter çikolatayı parçalara ayırıp ekle. Kısık ateşte veya benmari usulü karıştırarak erit. Biraz ılımaya bırak.\r\n\r\n" +
                            "2. Yumurta ve şekeri çırp\r\n\r\n" +
                            "Yumurtaları ve şekeri derin bir kaba al. Mikserle yaklaşık 3-4 dakika köpük köpük olana kadar çırp.\r\n\r\n" +
                            "3. Çikolatalı karışımı ekle\r\n\r\n" +
                            "Ilımış çikolata ve tereyağı karışımını yumurtalı karışıma yavaşça ekle. Karıştırarak birbirine yedir.\r\n\r\n" +
                            "4. Kuru malzemeleri ekle\r\n\r\n" +
                            "Unu, vanilini ve bir tutam tuzu ekle. Pürüzsüz bir kıvam elde edene kadar spatulayla karıştır.\r\n\r\n" +
                            "5. Sufle kaplarını hazırla\r\n\r\n" +
                            "Sufle kaplarının içini tereyağıyla yağla. İstersen biraz kakao serp. Hazırladığın karışımı kaplara paylaştır.\r\n\r\n" +
                            "6. Fırında pişir\r\n\r\n" +
                            "Önceden ısıtılmış 200 derece fırında yaklaşık 8-10 dakika pişir. Kenarları pişmiş, ortası hafif yumuşak kalmalı.\r\n\r\n" +
                            "7. Servis et\r\n\r\n" +
                            "Fırından çıkardıktan sonra 1 dakika beklet. Üzerine pudra şekeri serperek servis et.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "25 dk";
                        txtKisiSayi.Text = "4 Kişilik";
                        txtKalori.Text = "Porsiyon başına 380 kcal";

                        AsamaFotolariYukle("Sufle1.jpeg", "Sufle2.jpeg", "Sufle3.jpeg");
                        break;

                    case "Baklava":
                        txtMalzemeler.Text =
                            "- 4 su bardağı un\r\n" +
                            "- 1 adet yumurta\r\n" +
                            "- 1 çay bardağı süt\r\n" +
                            "- Yarım çay bardağı sıvı yağ\r\n" +
                            "- 1 yemek kaşığı sirke\r\n" +
                            "- Yarım çay kaşığı tuz\r\n" +
                            "- Yarım su bardağı su (kontrollü ekle)\r\n" +
                            "İç harcı için:\r\n" +
                            "- 250 gram ince çekilmiş Antep fıstığı\r\n" +
                            "- 200 gram tereyağı\r\n" +
                            "- Açmak için 1 su bardağı nişasta\r\n" +
                            "Şerbeti için:\r\n" +
                            "- 4 su bardağı toz şeker\r\n" +
                            "- 3 su bardağı su\r\n" +
                            "- 1 tatlı kaşığı limon suyu\r\n";

                        txtHazirlanis.Text =
                            "1. Hamuru hazırla\r\n\r\n" +
                            "Unu geniş bir kaba al. Yumurta, süt, sıvı yağ, sirke, tuz ve suyu ekle. Ele yapışmayan yumuşak bir hamur elde edene kadar yoğur.\r\n\r\n" +
                            "2. Hamuru dinlendir\r\n\r\n" +
                            "Hamuru 15-20 eşit bezeye ayır. Üzerini kapatıp yaklaşık 30 dakika dinlendir.\r\n\r\n" +
                            "3. Şerbeti hazırla\r\n\r\n" +
                            "Şeker ve suyu tencereye koy. Kaynadıktan sonra yaklaşık 15 dakika pişir. Limon suyunu ekleyip 2 dakika daha kaynat. Soğumaya bırak.\r\n\r\n" +
                            "4. Hamurları aç\r\n\r\n" +
                            "Bezeleri nişasta yardımıyla tepsi büyüklüğünde çok ince aç. Hamurların birbirine yapışmamasına dikkat et.\r\n\r\n" +
                            "5. İlk katları tepsiye yerleştir\r\n\r\n" +
                            "Tepsiyi tereyağıyla yağla. Açtığın hamurların yarısını tepsiye tek tek yerleştir. Aralarına eritilmiş tereyağından hafifçe sür.\r\n\r\n" +
                            "6. Fıstıkları ekle\r\n\r\n" +
                            "Çekilmiş Antep fıstığını hamurların üzerine eşit şekilde yay.\r\n\r\n" +
                            "7. Üst katları yerleştir\r\n\r\n" +
                            "Kalan hamurları da aynı şekilde üst üste diz. Katların arasına tereyağı sür.\r\n\r\n" +
                            "8. Baklavayı kes\r\n\r\n" +
                            "Baklavayı keskin bir bıçakla kare veya baklava dilimi şeklinde kes.\r\n\r\n" +
                            "9. Tereyağını dök ve pişir\r\n\r\n" +
                            "Kalan tereyağını eritip üzerinde oluşan köpüğü al. Baklavanın üzerine gezdir. Önceden ısıtılmış 170 derece fırında yaklaşık 40-50 dakika, üzeri güzelce kızarana kadar pişir.\r\n\r\n" +
                            "10. Şerbetini dök\r\n\r\n" +
                            "Fırından çıkan sıcak baklavanın üzerine soğumuş şerbeti yavaşça dök. Şerbetini çekmesi için birkaç saat dinlendir.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "Hazırlama 1-1,5 saat(Şerbet çekme için 4-4,5 saat önerilir)";
                        txtKisiSayi.Text = "12-15 Kişilik";
                        txtKalori.Text = "Dilim başına 380 kcal";

                        AsamaFotolariYukle("Baklava1.jpeg", "Baklava2.jpeg", "Baklava3.jpeg");
                        break;

                    //4)İçecekler

                    case "Şeftalili Limonlu Soğuk Çay":
                        txtMalzemeler.Text =
                            "- 2 adet olgun şeftali\r\n" +
                            "- 2 yemek kaşığı siyah çay veya 2 adet siyah çay poşeti\r\n" +
                            "- 1 litre su\r\n" +
                            "- Yarım su bardağı toz şeker (isteğe göre artırılabilir)\r\n" +
                            "- Yarım limon\r\n" +
                            "- 1 su bardağı soğuk su\r\n" +
                            "- Buz küpleri\r\n" +
                            "- Birkaç yaprak taze nane (isteğe bağlı)\r\n";

                        txtHazirlanis.Text =
                            "1. Çayı demle\r\n\r\n" +
                            "2 su bardağı suyu kaynat. Siyah çayı ekleyip 5-7 dakika demle. Ardından süz ve soğumaya bırak.\r\n\r\n" +
                            "2. Şeftalileri hazırla\r\n\r\n" +
                            "Şeftalileri yıka, çekirdeklerini çıkar ve küçük parçalar hâlinde doğra.\r\n\r\n" +
                            "3. Şeftalileri pişir\r\n\r\n" +
                            "Bir tencereye doğradığın şeftalileri, şekeri ve 1 su bardağı suyu koy. Orta ateşte yaklaşık 10 dakika pişir. Şeftaliler yumuşayınca ocaktan al.\r\n\r\n" +
                            "4. Şeftali karışımını süz\r\n\r\n" +
                            "Pişen şeftalileri süzgeçten geçir. Kaşıkla bastırarak suyunu çıkar. Böylece yoğun şeftali aroması elde edersin.\r\n\r\n" +
                            "5. Malzemeleri birleştir\r\n\r\n" +
                            "Soğuyan çayı büyük bir sürahiye al. Şeftali suyunu, limon suyunu ve kalan soğuk suyu ekle. Güzelce karıştır.\r\n\r\n" +
                            "6. Soğut\r\n\r\n" +
                            "Hazırladığın soğuk çayı buzdolabında en az 1 saat beklet.\r\n\r\n" +
                            "7. Servis et\r\n\r\n" +
                            "Bardaklara buz küpleri koy. Üzerine soğuk çayı dök. Şeftali dilimleri ve nane yapraklarıyla süsle.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "25 dk (Soğuma dahil)";
                        txtKisiSayi.Text = "4-6 Kişilik";
                        txtKalori.Text = "1 Bardağı(200ml) 120 Kcal";

                        AsamaFotolariYukle("SogukCay1.jpeg", "SogukCay2.jpeg", "SogukCay3.jpeg");
                        break;

                    case "Ayran":
                        txtMalzemeler.Text =
                            "- 2 su bardağı yoğurt\r\n" +
                            "- 2 su bardağı soğuk su\r\n" +
                            "- Yarım çay kaşığı tuz\r\n" +
                            "- 3-4 adet buz küpü (isteğe bağlı)\r\n";

                        txtHazirlanis.Text =
                            "1. Yoğurdu kaba al\r\n\r\n" +
                            "Yoğurdu derin bir kaba veya blender haznesine koy.\r\n\r\n" +
                            "2. Suyu ekle\r\n\r\n" +
                            "Soğuk suyu yoğurdun üzerine ilave et.\r\n\r\n" +
                            "3. Tuzu ekle\r\n\r\n" +
                            "Yarım çay kaşığı tuzu ekleyerek karıştır.\r\n\r\n" +
                            "4. Güzelce çırp\r\n\r\n" +
                            "Blender veya mikserle 1-2 dakika köpüklenene kadar çırp. El çırpıcısıyla da hazırlayabilirsin.\r\n\r\n" +
                            "5. Kıvamını ayarla\r\n\r\n" +
                            "Ayran koyu olduysa biraz daha soğuk su ekle. Çok sulu olduysa biraz yoğurt ilave et.\r\n\r\n" +
                            "6. Servis et\r\n\r\n" +
                            "Bardaklara dök. İstersen birkaç buz küpü ekleyerek soğuk servis et.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "5-7 dk";
                        txtKisiSayi.Text = "4 Kişilik";
                        txtKalori.Text = "1 Bardağı(200ml) 70 Kcal";

                        AsamaFotolariYukle("Ayran1.jpeg", "Ayran2.jpeg", "Ayran3.jpeg");
                        break;

                    case "Portakal Suyu":
                        txtMalzemeler.Text =
                            "- 6 adet büyük boy portakal\r\n" +
                            "- 1 adet limon (isteğe bağlı)\r\n" +
                            "- 2-3 adet buz küpü\r\n" +
                            "- 1 tatlı kaşığı bal (isteğe bağlı)\r\n";

                        txtHazirlanis.Text =
                            "1. Portakalları yıka\r\n\r\n" +
                            "Portakalları bol suyla güzelce yıka ve kurula.\r\n\r\n" +
                            "2. Portakalları kes\r\n\r\n" +
                            "Portakalları ortadan ikiye böl.\r\n\r\n" +
                            "3. Suyunu sık\r\n\r\n" +
                            "Portakal sıkacağı yardımıyla bütün portakalların suyunu çıkar.\r\n\r\n" +
                            "4. Limonu ekle\r\n\r\n" +
                            "Daha ferah bir tat istersen yarım limonun suyunu sıkıp portakal suyuna ekle.\r\n\r\n" +
                            "5. Süzme işlemi\r\n\r\n" +
                            "Posasız içmek istiyorsan portakal suyunu ince süzgeçten geçir. Posalı seviyorsan süzmene gerek yok.\r\n\r\n" +
                            "6. Servis et\r\n\r\n" +
                            "Bardaklara doldur. İstersen buz küpleri ve portakal dilimleri ekleyerek soğuk servis et.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "10 dk";
                        txtKisiSayi.Text = "3-4 kişi";
                        txtKalori.Text = "1 Bardağı(200 ml) 115 Kcal";

                        AsamaFotolariYukle("Psuyu1.jpeg", "Psuyu2.jpeg", "Psuyu3.jpeg");
                        break;

                    case "Limonata":
                        txtMalzemeler.Text =
                            "- 5 adet orta boy limon\r\n" +
                            "- 1 su bardağı toz şeker\r\n" +
                            "- 1,5 litre soğuk su\r\n" +
                            "- 1 adet portakal (isteğe bağlı)\r\n" +
                            "- Birkaç yaprak taze nane\r\n" +
                            "- Buz küpleri\r\n";

                        txtHazirlanis.Text =
                            "1. Limonları yıka\r\n\r\n" +
                            "Limonları güzelce yıka ve kurula. Kabuklarını rendele. Beyaz kısımlarını rendelememeye dikkat et.\r\n\r\n" +
                            "2. Şekerle karıştır\r\n\r\n" +
                            "Rendelediğin limon kabuklarını şekerle bir kaba al. Elinle veya kaşıkla ovalayarak limonun aromasının şekere geçmesini sağla.\r\n\r\n" +
                            "3. Limonların suyunu sık\r\n\r\n" +
                            "Limonları ortadan ikiye kes ve suyunu sık. Çekirdeklerini ayıkla. Portakal kullanacaksan onun da suyunu sık.\r\n\r\n" +
                            "4. Limonlu karışımı hazırla\r\n\r\n" +
                            "Şekerli limon kabuklarının üzerine sıktığın limon suyunu ekle. Şeker eriyene kadar karıştır.\r\n\r\n" +
                            "5. Suyu ilave et\r\n\r\n" +
                            "Karışıma soğuk suyu yavaşça ekle. Güzelce karıştır ve tadına bak. Daha tatlı istersen şeker, daha ekşi istersen limon suyu ekleyebilirsin.\r\n\r\n" +
                            "6. Süz ve soğut\r\n\r\n" +
                            "Limonata karışımını ince süzgeçten geçir. Buzdolabında yaklaşık 1 saat dinlendir.\r\n\r\n" +
                            "7. Servis et\r\n\r\n" +
                            "Bardaklara buz küpleri koy. Limonatayı doldur. Limon dilimleri ve nane yapraklarıyla süsle.\r\n" +
                            "Afiyet olsun!";

                        txtSure.Text = "15 dk (Soğutma ile 1 saat 15 dk)";
                        txtKisiSayi.Text = "6-8 Kişilik";
                        txtKalori.Text = "1 Bardağı(200 ml) 130 Kcal";

                        AsamaFotolariYukle("Limonata1.jpeg", "Limonata2.jpeg", "Limonata3.jpeg");
                        break;


                    default:
                        txtMalzemeler.Text = "Bu tarif için bilgi henüz eklenmedi.";
                        txtHazirlanis.Text = "Bu tarif için bilgi henüz eklenmedi.";
                        txtSure.Text = "-";
                        txtKisiSayi.Text = "-";
                        txtKalori.Text = "-";

                        picAsama1.Image = null;
                        picAsama2.Image = null;
                        picAsama3.Image = null;
                        break;
                }

            }
        }

        private void AsamaFotolariYukle(string foto1, string foto2, string foto3) 
        {
            string resourcesKlasoru = Path.Combine(Application.StartupPath, "Resources");

            picAsama1.SizeMode = PictureBoxSizeMode.Zoom;
            picAsama2.SizeMode = PictureBoxSizeMode.Zoom;
            picAsama3.SizeMode = PictureBoxSizeMode.Zoom;

            picAsama1.Image = Image.FromFile(Path.Combine(resourcesKlasoru, foto1));
            picAsama2.Image = Image.FromFile(Path.Combine(resourcesKlasoru, foto2));
            picAsama3.Image = Image.FromFile(Path.Combine(resourcesKlasoru, foto3));
        }

        private void txtMalzemeler_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGeriDönIcon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGeriDön(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
