# Unity Learn — Müfredat Haritası

> Tasarım ilkeleri:
> - Hiç kodlama/Unity bilmeyen biri aşama aşama öğrenebilmeli; bir görevde İLK KEZ görünen büyük kavram sayısı 1'i geçmemeli.
> - Her kavram birden fazla farklı örnek/temayla pekiştirilir; ton keyifli ve cesaretlendirici.
> - Kod tanımlayıcıları İngilizce, anlatım Türkçe. Şablon: » KONU → » GÖREVİN → » İPUCU.
> - Doğrulama davranışsaldır; gerekirse gizli senaryo testleri (Kapı Şifresi, Hava Durumu).
>
> Durum: ✅ oyunda | 📋 planlandı

## Bölüm 0 — İlk Adımlar (konsol) — 10 görev ✅
| # | Görev | Öğrettiği |
|---|---|---|
| 1 | Merhaba Dünya | Debug.Log, ilk kod, ; ve tırnak |
| 2 | Görev Günlüğü | Satır satır çalışma, // yorumlar |
| 3 | Karakter Kartı | string / int / float, + birleştirme |
| 4 | Level Atlama | Değişkeni güncelleme, = atamadır |
| 5 | Hasar Hesabı | Aritmetik, işlem önceliği |
| 6 | Skor Tablosu | +=, *=, ++ |
| 7 | Envanter Kontrolü | bool, karşılaştırma sonucu değerdir |
| 8 | Kapı Şifresi | if / else, == vs = (gizli çift test) |
| 9 | Gizli Kapı | && ve \|\| |
| 10 | Hava Durumu Robotu | else if zinciri (gizli üçlü test) |

## Bölüm 1 — Döngüler ve Fonksiyonlar (konsol) — 7 görev ✅
| # | Görev | Öğrettiği |
|---|---|---|
| 11 | Geri Sayım | for (azalan), döngü anatomisi |
| 12 | Robot Marşı | for + if, % (mod) |
| 13 | Can Simülasyonu | while + sayaç deseni |
| 14 | Kendi Fonksiyonun | void metot + parametre |
| 15 | Hasar Fonksiyonu | return ile değer döndürme |
| 16 | Silah Dükkanı | bool döndüren fonksiyon |
| 17 | Çarpım Tablosu | BÖLÜM FİNALİ: hepsini birleştir |

## Bölüm 2 — Sahne: MonoBehaviour Dünyası — 11 görev ✅
| # | Görev | Öğrettiği |
|---|---|---|
| 18 | Küpü Döndür | MonoBehaviour, Update, Rotate, deltaTime |
| 19 | Kayan Küp | Translate, yön vektörleri |
| 20 | Nefes Alan Küp | localScale + Sin |
| 21 | Küp Ordusu | Start, for + CreatePrimitive |
| 22 | Küp Duvarı | İç içe döngü (6×4) |
| 23 | Gökkuşağı Kuleleri | GetComponent, material.color, HSV |
| 24 | Yıldız Serpme | Random.Range, Sphere |
| 25 | Süzülen Küp | Sin + Time.time ile konum animasyonu |
| 26 | Disko Küpü | Kendi bileşenine erişim, Mathf.Repeat |
| 27 | Işınlanan Küp | GetKeyDown vs GetKey, KeyCode |
| 28 | Küpü Sen Yönet | Input.GetAxis eksenleri — İLK KONTROLCÜ |

## Bölüm 3 — Fizik (başladı) — 2/7 görev
| # | Görev | Öğrettiği | Durum |
|---|---|---|---|
| 29 | Yerçekimine Bırak | Rigidbody, AddComponent | ✅ |
| 30 | Zıplayan Küp | AddForce, ForceMode.Impulse | ✅ |
| 31 | Roket Küp | Sürekli kuvvet vs ani kuvvet | 📋 |
| 32 | Çarpışma Dedektörü | OnCollisionEnter | 📋 |
| 33 | Sadece Yerdeyken Zıpla | Ground check deseni | 📋 |
| 34 | Altın Topla | Trigger, OnTriggerEnter, Destroy | 📋 |
| 35 | Altın Sayacı | Trigger + sayaç + bitiş koşulu | 📋 |

## Bölüm 4 — Final: Mini Oyun — 📋
Tam kontrolcü (hareket+zıplama) → skor sistemi → tehlike/engel → **FINAL: Coin Rush** (kendi mini oyunun).

## Bölüm 5+ — Ufuk
Diziler/listeler, foreach, kamera takibi, coroutine, Instantiate/prefab, enum,
class ve field'lar (Inspector), ses, basit AI, creative mode, EN lokalizasyon.

## Sistem yol haritası (görev dışı)
- ✅ İlerleme çubuğu + XP + görev gezinme + Çözümü Göster
- 📋 Rütbe/tag sistemi (XP eşikleri), bölüm tamamlama kutlamaları
- 📋 Ana menü + bölüm/ders seçme ekranı (dersler ayrı partlar halinde)
- 📋 Creative mode, PC build (Steam/itch.io)
