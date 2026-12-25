namespace ExplorerPatcherArabic;

public sealed record Choice(string Label, int Value);

public sealed record Setting(
    string Category,
    string Title,
    string Description,
    string KeyPath,
    string ValueName,
    int DefaultValue,
    Choice[]? Choices = null,
    bool InvertToggle = false);

public static class SettingsCatalog
{
    public const string Ep = @"Software\ExplorerPatcher";
    public const string EpSws = @"Software\ExplorerPatcher\sws";
    public const string Advanced = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
    public const string Explorer = @"Software\Microsoft\Windows\CurrentVersion\Explorer";
    public const string Search = @"Software\Microsoft\Windows\CurrentVersion\Search";
    public const string Immersive = @"Software\Microsoft\Windows\CurrentVersion\ImmersiveShell";
    public const string StartPage = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartPage";

    private static Setting T(string cat, string title, string desc, string path, string name, int def, bool invert = false)
        => new(cat, title, desc, path, name, def, null, invert);

    private static Setting C(string cat, string title, string desc, string path, string name, int def, params Choice[] choices)
        => new(cat, title, desc, path, name, def, choices);

    public static readonly string[] Categories =
    {
        "شريط المهام", "منطقة الإعلامات", "مستكشف الملفات", "قائمة ابدأ",
        "مبدّل النوافذ", "أخرى", "التحديثات", "متقدم", "حول"
    };

    public static readonly Setting[] All =
    {
        C("شريط المهام", "نمط شريط المهام", "اختر شكل شريط المهام. يحتاج إعادة تشغيل مستكشف الملفات.", Ep, "OldTaskbar", 2,
            new Choice("Windows 11 (الافتراضي)", 0), new Choice("Windows 10", 1), new Choice("Windows 10 (ExplorerPatcher)", 2)),
        C("شريط المهام", "البحث", "طريقة ظهور البحث في شريط المهام.", Search, "SearchboxTaskbarMode", 1,
            new Choice("مخفي", 0), new Choice("إظهار أيقونة البحث", 1), new Choice("إظهار مربع البحث", 2)),
        T("شريط المهام", "إظهار زر عرض المهام", "إظهار زر عرض المهام في شريط المهام.", Advanced, "ShowTaskViewButton", 1),
        T("شريط المهام", "إظهار زر الأدوات", "إظهار زر الأدوات في شريط المهام.", Advanced, "TaskbarDa", 1),
        C("شريط المهام", "نمط زر ابدأ", "شكل زر ابدأ في شريط مهام Windows 10.", Ep, "OrbStyle", 0,
            new Choice("Windows 10 (الافتراضي)", 0), new Choice("Windows 11", 1)),
        C("شريط المهام", "محاذاة شريط المهام الأساسي", "موضع الأيقونات في شريط المهام الأساسي.", Ep, "OldTaskbarAl", 0,
            new Choice("عند حافة الشاشة (الافتراضي)", 0), new Choice("في المنتصف", 1),
            new Choice("في المنتصف، وعند الحافة إذا امتلأ", 5), new Choice("في المنتصف مع زر ابدأ", 3),
            new Choice("في المنتصف مع زر ابدأ، وعند الحافة إذا امتلأ", 7)),
        C("شريط المهام", "محاذاة أشرطة المهام الثانوية", "موضع الأيقونات في الشاشات الأخرى.", Ep, "MMOldTaskbarAl", 0,
            new Choice("عند حافة الشاشة (الافتراضي)", 0), new Choice("في المنتصف", 1),
            new Choice("في المنتصف، وعند الحافة إذا امتلأ", 5), new Choice("في المنتصف مع زر ابدأ", 3),
            new Choice("في المنتصف مع زر ابدأ، وعند الحافة إذا امتلأ", 7)),
        C("شريط المهام", "تجميع أيقونات شريط المهام الأساسي", "تجميع نوافذ التطبيق الواحد في أيقونة واحدة.", Advanced, "TaskbarGlomLevel", 0,
            new Choice("التجميع دائمًا (الافتراضي)", 0), new Choice("التجميع إذا امتلأ شريط المهام", 1), new Choice("عدم التجميع أبدًا", 2)),
        C("شريط المهام", "تجميع أيقونات أشرطة المهام الثانوية", "تجميع النوافذ في الشاشات الأخرى.", Advanced, "MMTaskbarGlomLevel", 0,
            new Choice("التجميع دائمًا (الافتراضي)", 0), new Choice("التجميع إذا امتلأ شريط المهام", 1), new Choice("عدم التجميع أبدًا", 2)),
        C("شريط المهام", "حجم أيقونات شريط المهام", "حجم الأيقونات في شريط مهام Windows 10.", Advanced, "TaskbarSmallIcons", 0,
            new Choice("كبيرة (الافتراضي)", 0), new Choice("صغيرة", 1)),

        T("منطقة الإعلامات", "تطبيق مظهر القوائم المنبثقة", "تطبيق مظهر ExplorerPatcher على قوائم شريط المهام ومنطقة الإعلامات.", Ep, "SkinMenus", 1),
        T("منطقة الإعلامات", "توسيط القوائم المنبثقة", "إظهار قوائم أيقونات منطقة الإعلامات في المنتصف.", Ep, "CenterMenus", 1),
        T("منطقة الإعلامات", "سلوك القوائم المنبثقة", "استخدام سلوك النوافذ المنبثقة لقوائم منطقة الإعلامات.", Ep, "FlyoutMenus", 1),
        T("منطقة الإعلامات", "إظهار الثواني في الساعة", "إظهار الثواني بجانب الوقت في شريط مهام Windows 10.", Advanced, "ShowSecondsInSystemClock", 0),
        C("منطقة الإعلامات", "زر إظهار سطح المكتب", "الزر الموجود في طرف شريط المهام.", Advanced, "TaskbarSD", 1,
            new Choice("مفعّل (الافتراضي)", 1), new Choice("معطّل", 0), new Choice("مخفي", 2)),
        T("منطقة الإعلامات", "مظهر Windows 11 لأيقونات منطقة الإعلامات", "تطبيق نمط Windows 11 على أيقونات النظام.", Ep, "SkinIcons", 1),
        C("منطقة الإعلامات", "نمط نافذة الأيقونات المخفية", "شكل نافذة الأيقونات المخفية.", Ep, "TrayOverflowStyle", 0,
            new Choice("Windows 10 (الافتراضي)", 0), new Choice("Windows 11", 1)),
        C("منطقة الإعلامات", "أيقونة الشبكة", "ما يفتح عند النقر على أيقونة الشبكة.", @"Software\Microsoft\Windows\CurrentVersion\Control Panel\Settings\Network", "ReplaceVan", 0,
            new Choice("نافذة Windows 10 (الافتراضي)", 0), new Choice("نافذة Windows 8", 2),
            new Choice("قسم الشبكة في الإعدادات", 1), new Choice("مركز التحكم", 6), new Choice("نافذة Wi-Fi في Windows 11", 5)),
        C("منطقة الإعلامات", "أيقونة الصوت", "ما يفتح عند النقر على أيقونة الصوت.", @"Software\Microsoft\Windows NT\CurrentVersion\MTCUVC", "EnableMtcUvc", 1,
            new Choice("نافذة Windows 10 (الافتراضي)", 1), new Choice("نافذة Windows 7", 0)),
        C("منطقة الإعلامات", "أيقونة الساعة", "ما يفتح عند النقر على الساعة.", Immersive, "UseWin32TrayClockExperience", 0,
            new Choice("نافذة Windows 10 (الافتراضي)", 0), new Choice("نافذة Windows 11", 2), new Choice("Windows 7", 1)),
        C("منطقة الإعلامات", "أيقونة البطارية", "ما يفتح عند النقر على أيقونة البطارية.", Immersive, "UseWin32BatteryFlyout", 0,
            new Choice("نافذة Windows 10 (الافتراضي)", 0), new Choice("Windows 7", 1)),
        C("منطقة الإعلامات", "مبدّل اللغة", "شكل مبدّل لغة الإدخال.", Ep, "IMEStyle", 0,
            new Choice("Windows 11 (الافتراضي)", 0), new Choice("Windows 10", 7),
            new Choice("Windows 10 بدون حركة", 4), new Choice("Windows 10 مع رابط تفضيلات اللغة", 1)),

        T("مستكشف الملفات", "تعطيل قائمة سياق Windows 11", "إظهار قائمة النقر بزر الماوس الأيمن الكاملة مباشرة.", Ep, "DisableWindows11ContextMenu", 0),
        T("مستكشف الملفات", "حوار نقل الملفات القديم دائمًا", "استخدام حوار النسخ والنقل القديم.", Ep, "LegacyFileTransferDialog", 0),
        T("مستكشف الملفات", "تجميع محركات الأقراص بالطريقة الكلاسيكية", "تجميع الأقراص في «هذا الكمبيوتر» بالطريقة القديمة.", Ep, "UseClassicDriveGrouping", 0),
        T("مستكشف الملفات", "تصغير ارتفاع شريط العنوان", "تقليل ارتفاع شريط العنوان في مستكشف الملفات.", Ep, "ShrinkExplorerAddressBar", 0),
        T("مستكشف الملفات", "إخفاء شريط البحث بالكامل", "إخفاء مربع البحث في مستكشف الملفات.", Ep, "HideExplorerSearchBar", 0),
        C("مستكشف الملفات", "شريط العنوان", "إظهار أيقونة النافذة وعنوانها أو إخفاؤهما.", Ep, "HideIconAndTitleInExplorer", 0,
            new Choice("إظهار الأيقونة والعنوان (الافتراضي)", 0), new Choice("إخفاء العنوان وإظهار الأيقونة", 1),
            new Choice("إخفاء الأيقونة وإظهار العنوان", 2), new Choice("إخفاء الأيقونة والعنوان", 3)),
        T("مستكشف الملفات", "تأثير Mica على شريط التنقل", "تطبيق تأثير Mica على نوافذ مستكشف Windows 7.", Ep, "MicaEffectOnTitlebar", 0),

        C("قائمة ابدأ", "نمط قائمة ابدأ", "اختر شكل قائمة ابدأ. يحتاج إعادة تشغيل مستكشف الملفات.", Advanced, "Start_ShowClassicMode", 0,
            new Choice("Windows 11 (الافتراضي)", 0), new Choice("Windows 10", 1)),
        C("قائمة ابدأ", "الموضع على الشاشة", "موضع قائمة ابدأ وأيقونات شريط المهام.", Advanced, "TaskbarAl", 1,
            new Choice("عند حافة الشاشة", 0), new Choice("في المنتصف (الافتراضي)", 1)),
        C("قائمة ابدأ", "فتح ابدأ على هذه الشاشة عند استخدام لوحة المفاتيح", "الشاشة التي تظهر عليها قائمة ابدأ عند تعدد الشاشات.", StartPage, "MonitorOverride", 1,
            new Choice("الشاشة الأساسية (الافتراضي)", 1), new Choice("الشاشة التي فيها المؤشر", 0),
            new Choice("الشاشة 2", 2), new Choice("الشاشة 3", 3), new Choice("الشاشة 4", 4)),
        T("قائمة ابدأ", "فتح «كل التطبيقات» افتراضيًا", "فتح قائمة ابدأ على صفحة كل التطبيقات.", StartPage, "MakeAllAppsDefault", 0),

        C("مبدّل النوافذ", "نمط مبدّل النوافذ Alt+Tab", "شكل مبدّل النوافذ عند الضغط على Alt+Tab.", Explorer, "AltTabSettings", 0,
            new Choice("Windows 11 (الافتراضي)", 0), new Choice("Windows 10", 3),
            new Choice("Windows NT", 1), new Choice("مبدّل النوافذ البسيط", 2)),
        T("مبدّل النوافذ", "إظهار سطح المكتب آخر نافذة", "في مبدّل النوافذ البسيط.", EpSws, "IncludeWallpaper", 1),
        T("مبدّل النوافذ", "العرض على الشاشة الأساسية دائمًا", "في مبدّل النوافذ البسيط.", EpSws, "PrimaryOnly", 0),
        T("مبدّل النوافذ", "نوافذ الشاشة التي فيها المؤشر فقط", "في مبدّل النوافذ البسيط.", EpSws, "PerMonitor", 0),
        T("مبدّل النوافذ", "تجميع نوافذ التطبيق الواحد", "في مبدّل النوافذ البسيط.", EpSws, "SwitcherIsPerApplication", 0),
        C("مبدّل النوافذ", "السمة", "سمة مبدّل النوافذ البسيط.", EpSws, "Theme", 0,
            new Choice("الافتراضية", 0), new Choice("فاتحة", 1), new Choice("داكنة", 2)),
        C("مبدّل النوافذ", "نظام الألوان", "ألوان مبدّل النوافذ البسيط.", EpSws, "ColorScheme", 0,
            new Choice("الافتراضي", 0), new Choice("فاتح", 1), new Choice("داكن", 2)),

        T("أخرى", "تذكّر آخر قسم في الخصائص", "فتح الإعدادات على آخر قسم تمت زيارته.", Ep, "LastSectionInProperties", 0),
        T("أخرى", "نافذة الساعة عند الضغط على Win+C", "فتح نافذة الساعة باختصار Win+C.", Ep, "ClockFlyoutOnWinC", 0),
        T("أخرى", "فواصل شريط الأدوات", "إظهار فواصل في أشرطة الأدوات.", Ep, "ToolbarSeparators", 0),
        T("أخرى", "إظهار الخصائص في قائمة Win+X", "إضافة «الخصائص» إلى قائمة Win+X.", Ep, "PropertiesInWinX", 0),
        T("أخرى", "تعطيل مفاتيح الاختصار في القوائم", "تعطيل الحروف المسطّرة في القوائم.", Ep, "NoMenuAccelerator", 0),
        T("أخرى", "تعطيل اختصارات Office", "تعطيل اختصارات لوحة المفاتيح الخاصة بـ Office.", Ep, "DisableOfficeHotkeys", 0),
        T("أخرى", "تعطيل اختصار Win+F", "تعطيل فتح مركز الملاحظات باختصار Win+F.", Ep, "DisableWinFHotkey", 0),
        T("أخرى", "تعطيل أرباع الإرساء", "تعطيل إرساء النوافذ في أرباع الشاشة.", Ep, "DisableAeroSnapQuadrants", 0),
        C("أخرى", "إجراء زر الطاقة في ابدأ", "الإجراء الافتراضي لزر الطاقة.", Advanced, "Start_PowerButtonAction", 2,
            new Choice("إيقاف التشغيل (الافتراضي)", 2), new Choice("إعادة التشغيل", 4),
            new Choice("السكون", 16), new Choice("الإسبات", 64), new Choice("تسجيل الخروج", 1), new Choice("التبديل بين المستخدمين", 256)),
        T("أخرى", "عدم تحويل «النظام» إلى تطبيق الإعدادات", "فتح لوحة التحكم القديمة بدل الإعدادات.", Ep, "DoNotRedirectSystemToSettingsApp", 0),
        T("أخرى", "عدم تحويل «البرامج والميزات» إلى الإعدادات", "فتح قائمة البرامج القديمة.", Ep, "DoNotRedirectProgramsAndFeaturesToSettingsApp", 0),
        T("أخرى", "عدم تحويل «التاريخ والوقت» إلى الإعدادات", "فتح نافذة التاريخ والوقت القديمة.", Ep, "DoNotRedirectDateAndTimeToSettingsApp", 0),
        T("أخرى", "عدم تحويل أيقونات الإعلامات إلى الإعدادات", "فتح نافذة أيقونات الإعلامات القديمة.", Ep, "DoNotRedirectNotificationIconsToSettingsApp", 0),

        C("التحديثات", "سياسة التحديث", "طريقة التعامل مع تحديثات ExplorerPatcher.", Ep, "UpdatePolicy", 1,
            new Choice("التحقق والإعلام (الافتراضي)", 1), new Choice("عدم التحقق", 0), new Choice("التثبيت التلقائي", 2)),
        T("التحديثات", "تفضيل إصدارات الاختبار", "استخدام قناة الإصدارات التجريبية.", Ep, "UpdatePreferStaging", 0),
        T("التحديثات", "السماح بالرجوع لإصدار أقدم", "قبول تحديث برقم إصدار أقل.", Ep, "UpdateAllowDowngrades", 0),
        T("التحديثات", "استخدام ملف تحديث محلي", "البحث عن التحديث في ملف محلي.", Ep, "UpdateUseLocal", 0),

        T("متقدم", "فتح وحدة تحكم عند البدء", "لأغراض التصحيح.", Ep, "AllocConsole", 0),
        T("متقدم", "فحص الذاكرة", "لأغراض التصحيح.", Ep, "Memcheck", 0),
        T("متقدم", "إخفاء شريط المهام بالنقر المزدوج", "إخفاء شريط المهام تلقائيًا عند النقر المزدوج عليه.", Ep, "TaskbarAutohideOnDoubleClick", 0),
        T("متقدم", "إظهار إصدار Windows على سطح المكتب", "كتابة رقم إصدار Windows على سطح المكتب.", @"Control Panel\Desktop", "PaintDesktopVersion", 0),
        T("متقدم", "معالجات السمة الكلاسيكية", "إصلاحات لاستخدام السمة الكلاسيكية.", Ep, "ClassicThemeMitigations", 0),
        T("متقدم", "إخفاء «الخصائص» من قائمة السياق", "إزالة «الخصائص» من قائمة شريط المهام.", Ep, "NoPropertiesInContextMenu", 0),
        T("متقدم", "تنزيل الرموز", "تنزيل رموز النظام اللازمة لعمل ExplorerPatcher.", Ep, "EnableSymbolDownload", 1),
        T("متقدم", "العناصر المثبّتة تعمل كتشغيل سريع", "عدم تجميع العناصر المثبّتة في شريط مهام Windows 10.", Ep, "PinnedItemsActAsQuickLaunch", 0),
        T("متقدم", "إزالة الفراغ الزائد حول العناصر المثبّتة", "تقليل المسافة حول الأيقونات المثبّتة.", Ep, "RemoveExtraGapAroundPinnedItems", 0),
    };
}
