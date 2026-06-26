# invalid-books.xml — Neden Doğrulama Başarısız Olur?

Bu dosya, XSD şema doğrulamasının **başarısız** senaryosunu göstermek için bilinçli olarak hatalı üretilmiştir.

`Schemas/schema.xsd` (ve `library.xsd`) kurallarına göre her `Book` kaydı şu zorunlu alanlara sahip olmalıdır:

| Alan | Beklenen tip | invalid-books.xml durumu |
|------|--------------|---------------------------|
| `Id` | Pozitif tamsayı (≥ 1) | `ABC` — geçersiz, sayı değil |
| `Title` | Boş olmayan metin | Mevcut |
| `Author` | Boş olmayan metin | **Eksik** |
| `Year` | 1000–2100 arası tamsayı | **Eksik** |
| `Category` | Boş olmayan metin | **Eksik** |

## Beklenen doğrulama çıktısı

```http
GET /api/validation/invalid-books
```

Yanıt `isValid: false` döner ve mesajlarda şunlar görülür:

- `Id` öğesinin `PositiveInteger` tipine uymadığı
- `Author`, `Year`, `Category` zorunlu öğelerinin eksik olduğu

## Rapor için kanıt

1. `GET /api/validation/books` → başarılı doğrulama (`isValid: true`)
2. `GET /api/validation/invalid-books` → başarısız doğrulama (`isValid: false` + hata mesajları)
