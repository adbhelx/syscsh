# Dashboard Charts Feature - ميزة لوحة الرسوم البيانية

## English

### Overview
A new Dashboard Charts feature has been added to the Gym Management System. This feature provides visual analytics and insights about your gym data.

### What's New?
- **New Form**: `DashboardCharts.cs` - A comprehensive dashboard with multiple charts
- **Menu Item**: Added "Dashboard" button in the Home screen menu
- **Visual Analytics**: Four different types of charts to visualize gym data

### Charts Included:

1. **Gender Distribution (Pie Chart)**
   - Shows the distribution of members by gender (Male/Female)
   - Location: Top-left of the dashboard

2. **Membership Type Distribution (Bar Chart)**
   - Displays how members are distributed across different membership durations
   - Location: Top-right of the dashboard

3. **Monthly Join Statistics (Column Chart)**
   - Shows the number of members who joined each month
   - Location: Bottom-left of the dashboard

4. **Equipment Cost (Column Chart)**
   - Displays the top 10 most expensive equipment items
   - Location: Bottom-right of the dashboard

### Features:

- **Refresh Button**: Updates all charts with the latest data from the database
- **Print Button**: Allows printing of the dashboard (preparation for future enhancement)
- **Close Button**: Closes the dashboard and returns to the main menu
- **Bilingual Labels**: All charts have Arabic and English titles

### How to Use:

1. Open the Gym Management System application
2. Click on the "Dashboard" menu item in the main menu
3. The dashboard will automatically load and display all charts
4. Use the "Refresh" button to update the data
5. Click "Close" to return to the main menu

### Technical Details:

- **Technology**: Uses `System.Windows.Forms.DataVisualization.Charting`
- **Database**: Connects to the existing SQL Server database
- **Design**: Responsive layout with color-coded charts
- **Size**: 1200x680 pixels window

### Files Added:

1. `DashboardCharts.cs` - Main form code
2. `DashboardCharts.Designer.cs` - Form designer code
3. `DashboardCharts.resx` - Form resources

### Files Modified:

1. `Home.cs` - Added dashboard menu click handler
2. `Home.Designer.cs` - Added dashboard menu item
3. `GymManagementSystem.csproj` - Added new files and references

---

## العربية

### نظرة عامة
تمت إضافة ميزة لوحة الرسوم البيانية الجديدة إلى نظام إدارة الصالة الرياضية. توفر هذه الميزة تحليلات مرئية ورؤى حول بيانات الصالة الرياضية الخاصة بك.

### ما الجديد؟
- **نموذج جديد**: `DashboardCharts.cs` - لوحة تحكم شاملة مع رسوم بيانية متعددة
- **عنصر قائمة**: تمت إضافة زر "Dashboard" في قائمة الشاشة الرئيسية
- **تحليلات مرئية**: أربعة أنواع مختلفة من الرسوم البيانية لعرض بيانات الصالة الرياضية

### الرسوم البيانية المتضمنة:

1. **توزيع الجنس (رسم بياني دائري)**
   - يعرض توزيع الأعضاء حسب الجنس (ذكر/أنثى)
   - الموقع: أعلى يسار اللوحة

2. **توزيع نوع العضوية (رسم بياني شريطي)**
   - يعرض كيفية توزيع الأعضاء عبر مدد العضوية المختلفة
   - الموقع: أعلى يمين اللوحة

3. **إحصائيات الانضمام الشهرية (رسم بياني عمودي)**
   - يعرض عدد الأعضاء الذين انضموا كل شهر
   - الموقع: أسفل يسار اللوحة

4. **تكلفة المعدات (رسم بياني عمودي)**
   - يعرض أعلى 10 معدات من حيث التكلفة
   - الموقع: أسفل يمين اللوحة

### المميزات:

- **زر التحديث**: يحدث جميع الرسوم البيانية بأحدث البيانات من قاعدة البيانات
- **زر الطباعة**: يسمح بطباعة لوحة التحكم (تحضير للتحسين المستقبلي)
- **زر الإغلاق**: يغلق لوحة التحكم ويعود إلى القائمة الرئيسية
- **تسميات ثنائية اللغة**: جميع الرسوم البيانية لها عناوين بالعربية والإنجليزية

### كيفية الاستخدام:

1. افتح تطبيق نظام إدارة الصالة الرياضية
2. انقر على عنصر القائمة "Dashboard" في القائمة الرئيسية
3. ستقوم لوحة التحكم تلقائيًا بالتحميل وعرض جميع الرسوم البيانية
4. استخدم زر "تحديث" لتحديث البيانات
5. انقر على "إغلاق" للعودة إلى القائمة الرئيسية

### التفاصيل التقنية:

- **التقنية**: يستخدم `System.Windows.Forms.DataVisualization.Charting`
- **قاعدة البيانات**: يتصل بقاعدة بيانات SQL Server الموجودة
- **التصميم**: تخطيط متجاوب مع رسوم بيانية مرمزة بالألوان
- **الحجم**: نافذة بحجم 1200×680 بكسل

### الملفات المضافة:

1. `DashboardCharts.cs` - كود النموذج الرئيسي
2. `DashboardCharts.Designer.cs` - كود مصمم النموذج
3. `DashboardCharts.resx` - موارد النموذج

### الملفات المعدلة:

1. `Home.cs` - تمت إضافة معالج نقر قائمة لوحة التحكم
2. `Home.Designer.cs` - تمت إضافة عنصر قائمة لوحة التحكم
3. `GymManagementSystem.csproj` - تمت إضافة ملفات ومراجع جديدة

---

## Important Notes - ملاحظات هامة

### Database Connection - اتصال قاعدة البيانات

**⚠️ Important**: You need to update the database connection string in `DashboardCharts.cs` (line 17) to match your SQL Server instance path.

**⚠️ مهم**: تحتاج إلى تحديث سلسلة اتصال قاعدة البيانات في `DashboardCharts.cs` (السطر 17) لتتطابق مع مسار مثيل SQL Server الخاص بك.

Current connection string:
```csharp
private string connectionString = @"Data Source=.\SQLEXPRESS;AttachDbFilename=F:\Sem.4\C# Projects\GymManagementSystem in C#\GymManagementSystem\Gym.mdf;Integrated Security=True;User Instance=True";
```

Update the `AttachDbFilename` path to point to your actual database location.

---

## Requirements - المتطلبات

- .NET Framework 4.0 or higher
- SQL Server Express or higher
- System.Windows.Forms.DataVisualization.Charting (included in .NET Framework)

---

## Future Enhancements - التحسينات المستقبلية

- Export charts as images (PNG, JPG)
- Print functionality implementation
- More chart types (Line, Area, Doughnut)
- Date range filters
- Staff statistics charts
- Revenue analytics

---

## Support - الدعم

For any issues or questions, please refer to the main project documentation.

لأي مشاكل أو أسئلة، يرجى الرجوع إلى وثائق المشروع الرئيسية.
