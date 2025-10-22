
# OrderSystem (C# / ASP.NET Core 8 + EF Core + SQLite)

Учебный проект: партнёры делают заявки из нескольких товаров; стоимость заявки = сумма по позициям `количество * цена_для_партнёра` (точность до сотых, без отрицательных значений).

## Быстрый старт (Windows / VS Code / PowerShell)
1) Установите .NET SDK 8: https://dotnet.microsoft.com/download
2) В терминале VS Code выполните:
```
dotnet --version
cd OrderSystem
dotnet restore
dotnet run
```
Откройте адрес из терминала (обычно http://localhost:5000).
3) Откройте `/Orders/Create` — создайте первую заявку.

## Что внутри
- **Razor Pages** для простого UI
- **EF Core + SQLite** (файл `orders.db` создаётся автоматически)
- **Сущности**: Partner, Product, PartnerProduct, Order, OrderItem

## Кастомизация под другие варианты
- Изменяйте модели в `Models/Entities.cs` и расчёт цены в `Pages/Orders/Create.cshtml.cs` (блок unitPrice/line).
- Варианты правил цены можно быстро переключать, заменив расчёт `unitPrice` (например, `base_price * (1 - discount)`).

## Примечания
- Денежные поля `decimal(10,2)`/`decimal(12,2)`, округление `AwayFromZero`.


Вариант 1 — цена с наценкой (например, +10 %)
var basePrice = partnerPrices.TryGetValue(prod.Id, out var p) ? p : prod.BasePrice;
var unitPrice = basePrice * 1.10m; // +10%


Вариант 2 — цена со скидкой (например, 15 %)
var basePrice = partnerPrices.TryGetValue(prod.Id, out var p) ? p : prod.BasePrice;
var unitPrice = basePrice * 0.85m; // -15%

Вариант 3 — выбор логики по типу партнёра
var partner = await _db.Partners.FindAsync(partnerId);
var basePrice = partnerPrices.TryGetValue(prod.Id, out var p) ? p : prod.BasePrice;

decimal unitPrice;
if (partner.PartnerType == "Юридический")
    unitPrice = basePrice * 0.9m; // скидка 10%
else
    unitPrice = basePrice;        // без скидки

Вариант 4 — округление до целых рублей
var line = Math.Round(unitPrice * qty, 0, MidpointRounding.AwayFromZero);

Вариант 5 — если просят учесть НДС (20%)
var unitPrice = (partnerPrices.TryGetValue(prod.Id, out var p) ? p : prod.BasePrice) * 1.20m; // +20%




2. Добавить или удалить поля у таблиц / моделей
Models/Entities.cs
Пример: если добавят поле «Email» у партнёра.
public string? Email { get; set; }

dotnet ef migrations add AddEmailToPartner
dotnet ef database update

3 Изменить способ округления или проверки данных
Там же (Create.cshtml.cs):

Проверка количества:
if (qty <= 0) continue;

ожно заменить, например, на:

if (qty <= 0) throw new Exception("Количество должно быть больше нуля");

Округление итоговой суммы:
total = Math.Round(total, 2, MidpointRounding.AwayFromZero);

Меняй 2 на нужное количество знаков.


4. Изменить внешний вид формы

📁 Файл:

Pages/Orders/Create.cshtml


Примеры:

Увеличить количество строк для товаров — просто скопируй блок <tr>...</tr>.

Добавить текстовую подсказку или поле скидки:

<label>Скидка (%):
  <input type="number" name="discount" min="0" max="100" value="0" />
</label>


а потом используй в коде C#:

var discount = decimal.Parse(Request.Form["discount"]);
unitPrice *= (1 - discount / 100m);


5. Редактирование или удаление заявки

Если экзамен попросит «изменить» заявку, сделай копию страницы Details и добавь форму:

Скопируй:

Pages/Orders/Details.cshtml


→ в Pages/Orders/Edit.cshtml

В C#-файле Details.cshtml.cs добавь обработчик OnPost() — обновляй нужные поля.


6. Если нужно REST API вместо Razor

Добавь в Program.cs:

app.MapGet("/api/orders", async (AppDbContext db) =>
    await db.Orders.Include(o => o.Partner).ToListAsync());


Теперь можно открыть http://localhost:5000/api/orders
 — вернёт JSON-список заявок.