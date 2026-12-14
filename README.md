<div dir="rtl">

# Trip Planner: שרת

שרת לניהול טיולים. משתמשת נרשמת, מתחברת, צופה בטיולים, מזמינה מקומות ומבטלת הזמנה. אדמינית מנהלת את הטיולים והתגיות, וצופה בדוחות.

פרויקט גמר של מיכל ולאלי. ההחלטות והנימוקים נמצאים ב-[מסמך ההחלטות](DECISIONS.md).

**טכנולוגיות:** ASP.NET Core Web API (.NET 10), EF Core 10 (Code First), SQL Server LocalDB, BCrypt להצפנת סיסמאות, Swagger.

## איך מריצים

**צריך להתקין:** Visual Studio עם תמיכה ב-.NET 10, ו-SQL Server LocalDB (מגיע עם Visual Studio).

1. מורידים את הפרויקט:

</div>

```powershell
git clone https://github.com/MichalHeller8293/triplanner-API.git
```

<div dir="rtl">

2. פותחים את `TripPlanner-API.slnx` ב-Visual Studio.
3. פותחים את Package Manager Console (Tools, אחר כך NuGet Package Manager) ויוצרים את המסד עם נתוני ההתחלה:

</div>

```powershell
Update-Database
```

<div dir="rtl">

4. בוחרים ליד המשולש הירוק את הפרופיל `https`, ומריצים. Swagger נפתח בדפדפן, בכתובת `https://localhost:7071/swagger`.

**אם כבר היה מסד ישן עם נתוני בדיקה** ו-`Update-Database` נכשל, מריצים קודם `Drop-Database` (מוחק את המסד המקומי) ואז שוב `Update-Database`.

## משתמשות לבדיקה

לכולן אותה סיסמה: `Pass123`.

| שם משתמש | תפקיד | הערה |
|---|---|---|
| admin | Admin | |
| dana | User | 3 הזמנות, אחת מהן לטיול שעבר |
| noa | User | 3 הזמנות, אחת מהן מבוטלת |
| yael | User | בלי הזמנות |

---

# ה-API הקפוא

הנתיבים, שמות השדות, קודי התשובה ומבנה השגיאה שכאן הם מה שאנגולר מסתמך עליו. **לא משנים ולא מוחקים אותם בלי אישור של שתינו.** מותר לשנות את הקוד שבתוך הפעולות, ומותר להוסיף שדה חדש לתשובה, אחרי שמעדכנים את השנייה ואת הקובץ הזה.

## כללים לכל הפעולות

- **כתובת הבסיס:** `https://localhost:7071`. השרת מקבל פניות מאנגולר בכתובת `http://localhost:4200`.
- **שמות השדות** ב-JSON מתחילים באות קטנה: `tripName`, `totalPrice`.
- **תאריכים** נשלחים כטקסט: `"2027-03-15T08:00:00"`.
- **שגיאת עסק** (401, 404, 409, וחלק מה-400) חוזרת תמיד במבנה `{ "message": "..." }`, בעברית, ואפשר להציג אותה למשתמשת.
- **שגיאת ולידציה** (400 על שדה חסר או מחוץ לטווח) חוזרת במבנה אחר, בלי `message`: יש בה `errors`, עם רשימת הודעות לכל שדה.

## משתמשות

| פעולה | מה שולחים | מה חוזר | שגיאות |
|---|---|---|---|
| POST /api/users | name, password, firstName, lastName | 201, User | 400, 409 |
| POST /api/login | name, password | 200, User | 400, 401 |
| GET /api/users | | 200, רשימת User | |
| GET /api/users/{id} | | 200, User | 404 |
| GET /api/users/inactive | | 200, רשימת User | |
| GET /api/users/{id}/history | | 200, UserHistory | 404 |

## הזמנות

| פעולה | מה שולחים | מה חוזר | שגיאות |
|---|---|---|---|
| GET /api/bookings?userId=2 | | 200, רשימת Booking | |
| POST /api/bookings | userId, tripId, people (בין 1 ל-10) | 201, Booking | 400, 404, 409 |
| DELETE /api/bookings/{id} | | 200, Booking עם הסטטוס Cancelled | 404, 409 |

## טיולים

| פעולה | מה שולחים | מה חוזר | שגיאות |
|---|---|---|---|
| GET /api/trips | פרמטרים בכתובת, ראו למטה | 200, TripPage | 400 |
| GET /api/trips/{id} | | 200, Trip | 404 |
| GET /api/trips/available | | 200, רשימת Trip | |
| POST /api/trips | שדות הטיול, ראו למטה | 201, Trip | 400 |
| PUT /api/trips/{id} | שדות הטיול, ראו למטה | 200, Trip | 400, 404, 409 |
| DELETE /api/trips/{id} | | 204, בלי תוכן | 404, 409 |

**פרמטרים ל-GET /api/trips**, כולם רשות:

- **סינון:** `destination`, `minPrice`, `maxPrice`, `fromDate`, `toDate`
- **מיון:** `sortBy` (`date` או `price`, ברירת מחדל `date`), `sortDir` (`asc` או `desc`, ברירת מחדל `asc`)
- **עימוד:** `page` (ברירת מחדל 1), `pageSize` (ברירת מחדל 10, מקסימום 50)

**שדות ליצירה ולעדכון של טיול:**

- **חובה:** `name`, `destination`, `date`, `durationDays` (1 עד 60), `price` (0 עד 100000), `maxPeople` (1 עד 500)
- **רשות:** `description`, `imageUrl`, `tagIds` (רשימת מספרים)

## תגיות

| פעולה | מה שולחים | מה חוזר | שגיאות |
|---|---|---|---|
| GET /api/tags | | 200, רשימת Tag | |
| GET /api/tags/{id} | | 200, Tag | 404 |
| POST /api/tags | name | 201, Tag | 400, 409 |
| DELETE /api/tags/{id} | | 204, בלי תוכן | 404 |

## דוחות

| פעולה | מה חוזר: רשימה עם השדות |
|---|---|
| GET /api/stats/destinations | destination, bookingsCount, registeredPeople |
| GET /api/stats/top-trips?n=5 | tripId, name, destination, registeredPeople |
| GET /api/stats/revenue | tripId, name, destination, registeredPeople, revenue, netRevenue |

## מבנה התשובות

- **User:** id, name, fullName, role (`"User"` או `"Admin"`)
- **UserHistory:** userId, fullName, activeBookings, totalPeople, totalSpent, bookings (רשימת Booking)
- **Booking:** id, tripId, tripName, destination, tripDate, people, totalPrice, status (`"Active"` או `"Cancelled"`), createdAt
- **Trip:** id, name, destination, date, durationDays, endDate, price, maxPeople, description, imageUrl, tags (רשימת שמות), registeredCount, availableSeats, isPast
- **TripPage:** items (רשימת Trip), totalCount, page, pageSize, totalPages
- **Tag:** id, name

</div>
