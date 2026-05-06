# OOP-SekilHesaplama 📐

Bu proje, **C# Windows Forms** ortamında Nesne Yönelimli Programlama (**OOP**) prensipleri kullanılarak geliştirilmiş bir geometrik şekil hesaplama ve analiz uygulamasıdır. Kullanıcıların farklı geometrik şekiller üzerinde alan ve çevre hesaplamaları yapmasına ve bu verileri raporlamasına olanak tanır.

## 🚀 Öne Çıkan Özellikler
*   **Dinamik Arayüz:** Seçilen şekle (Dikdörtgen, Daire, Üçgen) göre giriş alanları (Label ve TextBox) çalışma zamanında otomatik olarak güncellenir.
*   **OOP Mimarisi:**
    *   **Kalıtım (Inheritance):** Tüm şekiller `Sekil` soyut sınıfından türetilmiştir.
    *   **Polimorfizm:** `AlanHesabi` ve `CevreHesabi` metotları her şekil için özel olarak geçersiz kılınmıştır (Override).
    *   **Soyutlama (Abstraction):** Temel işlevler soyut sınıfta tanımlanarak yapısal bütünlük sağlanmıştır.
*   **Analiz Raporlama:** Hesaplanan tüm veriler bir `List<string>` koleksiyonunda toplanarak analiz sekmesinde toplu halde gösterilir.
*   **Sistem Bildirimleri:** `NotifyIcon` entegrasyonu ile işlemler tamamlandığında Windows üzerinden kullanıcıya bilgi verilir.

## 🛠️ Kullanılan Teknolojiler
*   **Dil:** C#
*   **Platform:** .NET Windows Forms (WinForms)
*   **Geliştirme Ortamı:** Visual Studio 2022

## 📂 Kod Yapısı
*   `Sekil`: Temel abstract sınıf; ID, isim ve renk özelliklerini içerir.
*   `Dikdortgen`: Genişlik ve En parametreleriyle hesaplama yapar.
*   `Daire`: Çap ve açı (dilim hesabı için) parametrelerini kullanır.
*   `EskenarUcgen`: Tek bir kenar uzunluğu üzerinden hesaplama yapar.
*   `Renk`: Şekil renklerini yönetmek için kullanılan bir `Enum` yapısıdır.

## 💻 Kurulum ve Çalıştırma
1.  Depoyu bilgisayarınıza indirin:
    ```bash
    git clone [https://github.com/Eneskrcl/OOP-SekilHesaplama.git](https://github.com/Eneskrcl/OOP-SekilHesaplama.git)
    ```
2.  `WindowsFormsApp1.sln` dosyasını Visual Studio ile açın.
3.  `F5` tuşuna basarak projeyi derleyin ve çalıştırın.

## 📄 Lisans
Bu proje eğitim amaçlı geliştirilmiş olup açık kaynaklıdır.

---
**Geliştirici:** [Enes Karaçil](https://github.com/Eneskrcl)
