# Sales & Inventory API — نظام مخزون ومبيعات لمحل صغير

[![CI](https://github.com/MohamedAliGomaa/sales-inventory-api/actions/workflows/ci.yml/badge.svg)](https://github.com/MohamedAliGomaa/sales-inventory-api/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)


API بـ ASP.NET Core 10 لمحل بقالة أو مستلزمات: منتجات، موردين، عملاء، فواتير بيع، فواتير شراء، مخزون مع تنبيه للمنتجات اللي قربت تخلص، وتقارير مبيعات وأرباح.

المشروع متقسم 4 طبقات (Domain / Application / Infrastructure / WebAPI)، والكود مكتوب ببساطة ومعلّق عشان يتقرأ من أوله لآخره.

---

## الشكل العام

```mermaid
flowchart TD
    C["Client — Swagger / Postman"] -->|"HTTPS + JWT"| W["WebAPI<br/>Controllers · Middleware · Program.cs"]
    W --> A["Application<br/>Services · DTOs · Interfaces"]
    A --> D["Domain<br/>Entities · Enums · Business Rules"]
    A --> I["Infrastructure<br/>EF Core · DbContext · Repositories · Identity"]
    I --> DB[("SQL Server (LocalDB)<br/>أو SQLite")]
    T["xUnit — 10 اختبارات"] -.-> A
    T -.-> I
```

---

## 1. المشروع بيعمل إيه؟

- **المنتجات**: إضافة وتعديل وتعطيل منتج، بحث بالاسم أو الكود (SKU)، تصنيفات، وصفحات (paging).
- **المخزون**: كل حركة على المخزون بتتسجل في تاريخ (بيع، شراء، جرد)، والمخزون مستحيل يبقى بالسالب.
- **المبيعات**: البائع بيسجل فاتورة بيع بالمنتجات والكميات، والنظام بيخصم من المخزون ويحسب الربح لوحده.
- **المشتريات**: الأدمن بيسجل فاتورة شراء من مورد، فالمخزون بيزيد وسعر التكلفة بيتحدث.
- **التنبيهات**: تقرير بالمنتجات اللي الكمية بتاعتها وصلت للحد الأدنى أو أقل.
- **التقارير**: إجمالي المبيعات والتكلفة والربح في فترة، الربح لكل منتج، ومبيعات كل يوم.
- **الصلاحيات**: `Admin` بيدير المنتجات والموردين والمشتريات والتقارير، و`Seller` بيسجل مبيعات ويشوف مبيعاته هو بس.
- **تسجيل الدخول**: ASP.NET Identity + JWT.

## 2. التقنيات

| الحاجة | المستخدم |
|---|---|
| ASP.NET Core 10 Web API | الـ API نفسه |
| Entity Framework Core 10 | الوصول لقاعدة البيانات |
| SQL Server (LocalDB) | قاعدة البيانات الأساسية |
| SQLite | بديل يشتغل من غير أي إعداد، ومستخدم في الاختبارات |
| ASP.NET Identity + JWT | المستخدمين والصلاحيات |
| Swagger (Swashbuckle) | صفحة تجربة الـ API |
| xUnit | الاختبارات |
| Postman | مجموعة طلبات جاهزة |

## 3. المتطلبات

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB (بييجي مع Visual Studio) أو أي SQL Server عندك
- (اختياري) Postman لتجربة المجموعة الجاهزة

## 4. خطوات التشغيل

### الطريقة الأولى: SQL Server (الطريقة الأساسية)

1. افتح المجلد في Visual Studio أو في الـ terminal.
2. تأكد إن الـ connection string في `src/SalesInventory.WebAPI/appsettings.json` مناسب لجهازك:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SalesInventoryDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

3. من مجلد المشروع نفّذ:

   ```bash
   dotnet restore
   dotnet build
   ```

4. شغّل الـ API:

   ```bash
   dotnet run --project src/SalesInventory.WebAPI
   ```

   الـ API بيعمل migrations لوحده أول ما يقوم، وبيضيف البيانات التجريبية (Seed) لو قاعدة البيانات فاضية، فمش محتاج أي خطوة يدوية.

   ولو حبيت تعمل قاعدة البيانات بنفسك:

   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.16
   dotnet ef database update --project src/SalesInventory.Infrastructure --startup-project src/SalesInventory.WebAPI
   ```

5. افتح المتصفح على: <http://localhost:5080/swagger>

### الطريقة التانية: SQLite (من غير SQL Server خالص)

مفيدة لو بتشتغل على Linux أو Mac، أو عايز تشغّل المشروع بسرعة:

```bash
# Linux / Mac
Database__Provider=Sqlite dotnet run --project src/SalesInventory.WebAPI

# Windows PowerShell
$env:Database__Provider="Sqlite"; dotnet run --project src/SalesInventory.WebAPI
```

هيتعمل ملف `salesinventory.db` جنب المشروع وبيتبني ويتملى لوحده.

### حسابات جاهزة (من الـ Seed)

| الحساب | الباسورد | الصلاحية |
|---|---|---|
| `admin@shop.local` | `Admin@123` | Admin |
| `seller@shop.local` | `Seller@123` | Seller |

### تجربة سريعة بـ curl

```bash
# 1) خد توكن الأدمن
curl -X POST http://localhost:5080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@shop.local","password":"Admin@123"}'

# 2) استخدم التوكن (حط النص اللي رجع مكان <TOKEN>)
curl http://localhost:5080/api/products -H "Authorization: Bearer <TOKEN>"

# 3) تقرير المنتجات اللي خلصت
curl http://localhost:5080/api/reports/low-stock -H "Authorization: Bearer <TOKEN>"
```

### Postman

الملف `postman/SalesInventory.postman_collection.json` جاهز للاستيراد (Import في Postman). نفّذ أول طلبين (`Login (Admin)` و`Login (Seller)`) وهما بيحفظوا التوكن في متغيرات المجموعة تلقائيًا، وبعدها باقي الطلبات شغالة على طول.

## 5. الـ Endpoints

كل المسارات بتبدأ بـ `/api`. كل الطلبات محتاجة توكن (`Authorization: Bearer <token>`) ما عدا تسجيل الدخول.

### Auth

| Method | Path | الصلاحية | الوظيفة |
|---|---|---|---|
| POST | `/auth/login` | عام | تسجيل الدخول وإرجاع JWT |
| POST | `/auth/register` | Admin | إضافة مستخدم جديد |
| GET | `/auth/me` | أي مستخدم | بيانات المستخدم الحالي |
| GET | `/auth/users` | Admin | كل المستخدمين |

### Products / Categories

| Method | Path | الصلاحية | الوظيفة |
|---|---|---|---|
| GET | `/products` | الكل | قائمة المنتجات (`search`, `categoryId`, `onlyLowStock`, `page`, `pageSize`) |
| GET | `/products/{id}` | الكل | منتج واحد |
| POST | `/products` | Admin | إضافة منتج |
| PUT | `/products/{id}` | Admin | تعديل بيانات المنتج |
| DELETE | `/products/{id}` | Admin | تعطيل المنتج (مش حذف) |
| GET | `/categories` | الكل | التصنيفات |
| POST | `/categories` | Admin | إضافة تصنيف |

### Customers / Suppliers

| Method | Path | الصلاحية | الوظيفة |
|---|---|---|---|
| GET | `/customers` | الكل | قائمة العملاء (`search`) |
| GET | `/customers/{id}` | الكل | عميل واحد |
| POST | `/customers` | الكل | إضافة عميل |
| PUT | `/customers/{id}` | Admin | تعديل عميل |
| GET | `/suppliers` | Admin | قائمة الموردين |
| GET | `/suppliers/{id}` | Admin | مورد واحد |
| POST | `/suppliers` | Admin | إضافة مورد |
| PUT | `/suppliers/{id}` | Admin | تعديل مورد |

### Sales / Purchases

| Method | Path | الصلاحية | الوظيفة |
|---|---|---|---|
| POST | `/sales` | Admin, Seller | تسجيل فاتورة بيع |
| GET | `/sales` | الكل | فواتير البيع (`from`, `to`, `customerId`, paging). البائع بيشوف فواتيره بس |
| GET | `/sales/{id}` | الكل | فاتورة واحدة |
| POST | `/purchases` | Admin | تسجيل فاتورة شراء |
| GET | `/purchases` | Admin | فواتير الشراء (`from`, `to`, `supplierId`, paging) |
| GET | `/purchases/{id}` | Admin | فاتورة شراء واحدة |

### Stock / Reports

| Method | Path | الصلاحية | الوظيفة |
|---|---|---|---|
| GET | `/stock/movements` | الكل | تاريخ حركة المخزون (`productId`, paging) |
| POST | `/stock/{productId}/adjust` | Admin | جرد: تعديل المخزون لكمية معينة |
| GET | `/reports/low-stock` | Admin | المنتجات اللي محتاجة توريد |
| GET | `/reports/sales-summary` | Admin | إجمالي مبيعات وتكلفة وربح في فترة |
| GET | `/reports/profit-by-product` | Admin | الربح لكل منتج |
| GET | `/reports/daily-sales` | Admin | مبيعات كل يوم |

تقارير الفترة بتاخد `from` و`to` بصيغة ISO (`2026-12-01T00:00:00`)، ولو مش بعتهم بيبقى آخر 30 يوم. التواريخ كلها UTC.

## 6. شكل قاعدة البيانات

```
AspNetUsers / AspNetRoles / ...        (ASP.NET Identity)

Categories 1 ──── * Products
                     │
                     ├── * StockMovements   (تاريخ كل حركة على المخزون)
                     ├── * SaleItem     ── 1 Sale     ── * Customer?
                     └── * PurchaseItem ── 1 Purchase ── 1 Supplier
```

| الجدول | أهم الأعمدة | ملاحظات |
|---|---|---|
| `Products` | `Name`, `Sku` (unique), `PurchasePrice`, `SalePrice`, `StockQuantity`, `LowStockThreshold`, `IsActive` | المخزون الحالي |
| `Categories` | `Name` (unique) | |
| `Suppliers` | `Name`, `Phone`, `Address` | |
| `Customers` | `Name`, `Phone`, `Address` | |
| `Sales` | `SaleDate`, `TotalAmount`, `TotalCost`, `Profit`, `CustomerId`, `CreatedByUserId` | الإجماليات محفوظة وقت البيع |
| `SaleItems` | `ProductId`, `ProductName`, `Quantity`, `UnitPrice`, `UnitCost` | اسم المنتج وسعره وقت البيع |
| `Purchases` | `PurchaseDate`, `TotalAmount`, `SupplierId` | |
| `PurchaseItems` | `ProductId`, `Quantity`, `UnitCost` | |
| `StockMovements` | `ProductId`, `Quantity` (بالسالب أو الموجب), `StockAfter`, `Type`, `SaleId`/`PurchaseId`, `Note` | تاريخ المخزون |

الحقول المالية كلها `decimal(18,2)`.

## 7. إزاي بيشتغل (قرارات التصميم)

- **4 طبقات**: `Domain` فيها الكيانات فقط، `Application` فيها القواعد والخدمات وبتتكلم مع قاعدة البيانات من خلال `IApplicationDbContext`، `Infrastructure` فيها EF Core و Identity والـ JWT، و`WebAPI` فيها الـ controllers. الطبقات بتتكلم لتحت بس، والـ API مش عارف EF غير في الإعداد.
- **DTOs مش Entities**: الـ API بيرجع `ProductDto` مش `Product`، عشان منكشفش شكل الداتابيز ونقدر نغيرها بعدين من غير ما نكسر الـ clients.
- **السعر مش بييجي من العميل**: في فاتورة البيع العميل بيبعت المنتج والكمية بس. السعر والتكلفة والربح بيتحسبوا في السيرفر من بيانات المنتج، فمحدش يقدر يعدل الفاتورة من الـ request.
- **المخزون مش بالسالب**: قبل أي بيع بنشيك على الكمية، ولو مش كفاية بنرمي `BusinessRuleException` والـ middleware بيرجع 400 برسالة واضحة.
- **تاريخ للمخزون**: أي تغيير في الكمية بيتكتب في `StockMovements` بنفس الـ `SaveChanges` بتاع الفاتورة، فالفاتورة والحركة بيتحفظوا مع بعض أو ما بيتحفظوش خالص (transaction واحد).
- **الربح محفوظ مش محسوب كل مرة**: الفاتورة بتخزن `TotalCost` و`Profit` وقت البيع، عشان لو سعر الشراء اتغير بعدين الفواتير القديمة متتغيرش.
- **مفيش حذف للمنتجات**: المنتج اللي اتباع بيتعمله تعطيل (`IsActive = false`). الحذف الحقيقي هيكسر الفواتير القديمة.
- **الصلاحيات على الـ endpoints**: `[Authorize(Roles = "Admin")]` على كل حاجة بتعدل بيانات المنتجات أو الأسعار، والبائع مسموح له بالبيع فقط. والبائع لما يطلب الفواتير بيتفلتر تلقائيًا على `CreatedByUserId` بتاعه.
- **معالجة الأخطاء في مكان واحد**: `ExceptionHandlingMiddleware` بيحوّل `NotFoundException` لـ 404 و`BusinessRuleException` لـ 400 وأي حاجة تانية لـ 500 من غير ما يسرّب تفاصيل داخلية.
- **تجميع التقارير في الذاكرة**: التقارير بتجيب مبيعات الفترة وتجمعها في C#. السبب إن SQLite (اللي بتستخدمه الاختبارات) مش بيدعم `SUM` على `decimal`، وكمان الكود يبقى واحد على أي database. لمحل صغير الحجم ده مش مشكلة، ولو البيانات كبرت ينفع ينقل التجميع لـ SQL.
- **Seed**: أول تشغيل بيضيف تصنيفات ومنتجات وموردين وعملاء وفاتورتين بيع وفاتورة شراء، عشان تفتح Swagger وتلاقي بيانات حقيقية تشوف عليها التقارير.

## 8. الاختبارات

```bash
dotnet test
```

الاختبارات بتشتغل على SQLite في الذاكرة (قاعدة جديدة لكل اختبار) وبتغطي القواعد المهمة:

- البيع بيخصم من المخزون.
- البيع بكمية أكبر من المتاح بيرمي خطأ ومبيكتبش أي حاجة.
- الربح = سعر البيع − سعر الشراء.
- البيع بيكتب حركة مخزون مربوطة بالفاتورة.
- منع تكرار نفس المنتج في الفاتورة.
- الشراء بيزوّد المخزون وبيحدّث سعر التكلفة.
- تقرير النواقص بيظهر المنتج اللي كميته أقل من أو تساوي الحد الأدنى.
- تعديل المخزون لكمية سالبة مرفوض.
- إجمالي التقرير (مبيعات، تكلفة، ربح) صح.

## 9. هيكل المجلدات

```
SalesInventory/
├─ src/
│  ├─ SalesInventory.Domain/          # الكيانات
│  ├─ SalesInventory.Application/     # الخدمات والقواعد والـ DTOs
│  ├─ SalesInventory.Infrastructure/  # EF Core, Identity, JWT, Seed, Migrations
│  └─ SalesInventory.WebAPI/          # Controllers, Program.cs, Swagger
├─ tests/SalesInventory.Tests/        # xUnit
├─ docs/شرح-الكود.md                  # شرح الكود طبقة طبقة
├─ postman/                           # مجموعة Postman
└─ README.md
```

## 10. أفكار للتطوير

- إرجاع فاتورة بيع (مرتجع) وترجيع الكمية للمخزون.
- خصومات وضريبة على الفاتورة.
- تصدير التقارير لـ Excel.
- رفع صورة المنتج.
- Refresh tokens بدل توكن واحد طويل.
- واجهة Angular بسيطة فوق الـ API.
